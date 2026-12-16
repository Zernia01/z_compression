using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Cryptography;
using System.Threading;
using System.Windows.Threading;
using ZCompression.App;
using ZCompression.Core.Archives;

internal static class Program
{
    [STAThread]
    private static int Main()
    {
        var dispatcher = Dispatcher.CurrentDispatcher;
        SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(dispatcher));
        var exit = 1;
        _ = RunAsync().ContinueWith(task => dispatcher.BeginInvoke(new Action(() =>
        {
            if (task.IsCompletedSuccessfully) exit = 0;
            else Console.Error.WriteLine(task.Exception?.GetBaseException());
            dispatcher.BeginInvokeShutdown(DispatcherPriority.Normal);
        })), TaskScheduler.Default);
        Dispatcher.Run();
        return exit;
    }

    private static async Task RunAsync()
    {
        VerifyAppOwnedDrop();
        await VerifyDestinationFallbackAsync();
        Marshal.ThrowExceptionForHR(OleInitialize(IntPtr.Zero));
        VerifyAccessibleInterop();
        VerifyDestinationMatching();
        var probe = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        var probeThread = new Thread(() =>
        {
            var initialized = OleInitialize(IntPtr.Zero);
            try { Marshal.ThrowExceptionForHR(initialized); probe.TrySetResult(ShellDropDestination.ProbeShellViews()); }
            catch (Exception error) { probe.TrySetException(error); }
            finally { if (initialized >= 0) OleUninitialize(); }
        }) { IsBackground = true };
        probeThread.SetApartmentState(ApartmentState.STA);
        probeThread.Start();
        try { Console.WriteLine($"PASS: read-only Explorer view protocol probe, available views={await probe.Task.WaitAsync(TimeSpan.FromSeconds(3))}."); }
        catch (TimeoutException) { Console.WriteLine("INFO: the optional live Explorer probe timed out; deterministic native/fallback checks continue."); }
        var root = Path.Combine(Path.GetTempPath(), "z-compression-virtual-drag-smoke", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        var heartbeat = 0;
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(15) };
        timer.Tick += (_, _) => heartbeat++;
        VirtualArchiveTransfer? transfer = null;
        try
        {
            var uiThread = Environment.CurrentManagedThreadId;
            var original = RandomNumberGenerator.GetBytes(256 * 1024);
            var source = Path.Combine(root, "payload.bin");
            await File.WriteAllBytesAsync(source, original);
            var archive = Path.Combine(root, "payload.zip");
            var engine = new SharpCompressArchiveEngine();
            await engine.CompressAsync(new CompressionRequest([source], archive, ArchiveFormat.Zip));
            var entries = new ArchiveExportEntry[] { new("folder", "", true, 0, null), new("folder\\empty", "", true, 0, null), new("folder\\한글.bin", "payload.bin", false, original.Length, null) };
            var opens = 0;
            var reports = new List<ArchiveProgress>();
            var progress = new Progress<ArchiveProgress>(value =>
            {
                if (Environment.CurrentManagedThreadId != uiThread) throw new InvalidOperationException("Progress ran outside the UI thread.");
                reports.Add(value);
            });
            transfer = await VirtualArchiveTransfer.CreateAsync(entries, archive, null, (entry, token) =>
            {
                if (Environment.CurrentManagedThreadId == uiThread) throw new InvalidOperationException("Decompression ran on the UI thread.");
                Interlocked.Increment(ref opens);
                return new SlowReadStream(engine.OpenEntryReadStream(archive, entry.ArchivePath, cancellationToken: token));
            }, progress);
            var dataId = new Guid("0000010E-0000-0000-C000-000000000046");
            Marshal.ThrowExceptionForHR(CoMarshalInterThreadInterfaceInStream(ref dataId, transfer.NativeDataPointer, out var marshaled));
            var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var copied = new TaskCompletionSource<byte[]>(TaskCreationOptions.RunContinuationsAsynchronously);
            var worker = new Thread(() => ReadOnTargetThread(marshaled, started, copied, () => Volatile.Read(ref opens))) { IsBackground = true };
            worker.SetApartmentState(ApartmentState.MTA);
            timer.Start();
            worker.Start();
            await started.Task.WaitAsync(TimeSpan.FromSeconds(10));
            transfer.FinishDrag(1); // Simulate DoDragDrop returning while Explorer's worker reads.
            var received = await copied.Task.WaitAsync(TimeSpan.FromSeconds(20));
            await transfer.Completion.WaitAsync(TimeSpan.FromSeconds(10));
            if (!SHA256.HashData(original).SequenceEqual(SHA256.HashData(received))) throw new InvalidOperationException("Content was truncated or changed.");
            if (heartbeat < 5) throw new InvalidOperationException("UI message processing stopped during slow native stream reads.");
            if (opens != 1 || Directory.GetFiles(root, "*", SearchOption.AllDirectories).Length != 2) throw new InvalidOperationException("Export used eager or temporary extraction.");
            if (reports.Count < 2 || reports[^1].Percent != 100 || reports[^1].CompletedFiles != 1 || reports[^1].ProcessedBytes != original.Length) throw new InvalidOperationException("Live transfer progress was incomplete.");
            Console.WriteLine($"PASS: native async QI, folder/Unicode descriptors, deferred stream reads, exact bytes, live UI progress, no extracted temporary files, UI heartbeats={heartbeat}.");
        }
        finally { timer.Stop(); transfer?.Cancel(); transfer?.FinishDrag(0); Directory.Delete(root, true); OleUninitialize(); }
    }

    private static void VerifyAppOwnedDrop()
    {
        var longPath = "root\\" + string.Join("\\", Enumerable.Repeat("a-long-nested-folder-name", 15)) + "\\日本語.txt";
        var preview = ArchiveDestinationDrag.CreatePreview([
            new ArchiveExportEntry("root", "", true, 0, null),
            new ArchiveExportEntry(longPath, longPath, false, 3, null),
            new ArchiveExportEntry("中文.txt", "中文.txt", false, 2, null)]);
        if (preview.Count != 2 || VirtualArchiveDataObject.CreateDescriptors(preview).Length != 4 + 592 * 2)
            throw new InvalidOperationException("Destination drag must not encode long nested paths in Windows descriptors.");
        var captures = 0;
        var expected = new ShellDropLocation(1, 2, new IntPtr(3), new IntPtr(4), true);
        var source = new DestinationDropSource(() => { captures++; return expected; });
        var pointer = Marshal.GetComInterfaceForObject(source, typeof(IArchiveDropSource));
        try
        {
            var query = Method<QueryContinue>(pointer, 3);
            if (query(pointer, false, 1) != 0 || captures != 0) throw new InvalidOperationException("Drag captured a destination before release.");
            if (query(pointer, true, 0) != 0x00040101 || captures != 0) throw new InvalidOperationException("Escape did not cancel without extraction.");
            if (query(pointer, false, 0) != 0x00040101 || captures != 1 || source.Location != expected) throw new InvalidOperationException("Mouse release must cancel the shell copy and capture the app destination.");
            Console.WriteLine("PASS: native drop source cancels Explorer copying before app extraction; Escape never starts extraction.");
        }
        finally { Marshal.Release(pointer); }
    }

    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int QueryContinue(IntPtr self, [MarshalAs(UnmanagedType.Bool)] bool escape, uint keys);

    private static void VerifyAccessibleInterop()
    {
        var handle = CreateWindowEx(0, "STATIC", "z_compression protocol probe", 0x80000000, 0, 0, 1, 1, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
        if (handle == IntPtr.Zero) throw new InvalidOperationException("Could not create a hidden protocol test window.");
        IAccessibleHit? accessible = null;
        try
        {
            var id = new Guid("618736E0-3C3D-11CF-810C-00AA00389B71");
            Marshal.ThrowExceptionForHR(AccessibleObjectFromWindow(handle, 0, in id, out accessible));
            if (accessible.GetRole(0) is not int role || role != 9 || accessible.GetName(0) != "z_compression protocol probe") throw new InvalidOperationException("IAccessible vtable layout is incorrect.");
            Console.WriteLine("PASS: native folder hit-test accessibility interface layout.");
        }
        finally { if (accessible is not null) Marshal.ReleaseComObject(accessible); DestroyWindow(handle); }
    }

    private static void VerifyDestinationMatching()
    {
        if (!ShellDropDestination.DisplayNameMatches("日本語 폴더", "日本語 폴더", @"C:\日本語 폴더") ||
            !ShellDropDestination.DisplayNameMatches("日本語 폴더\n수정한 날짜: 2026-12-16", "日本語 폴더", @"C:\日本語 폴더") ||
            !ShellDropDestination.DisplayNameMatches("이름: 日本語 폴더\r\n파일 폴더", "日本語 폴더", @"C:\日本語 폴더") ||
            !ShellDropDestination.DisplayNameMatches(@"C:\日本語 폴더", "日本語 폴더", @"C:\日本語 폴더") ||
            ShellDropDestination.DisplayNameMatches("folder 2", "folder", @"C:\folder"))
            throw new InvalidOperationException("Explorer accessibility labels were matched incorrectly.");

        var parent = CreateWindowEx(0, "STATIC", "view", 0x80000000, 0, 0, 1, 1, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
        var child = CreateWindowEx(0, "STATIC", "content", 0x40000000, 0, 0, 1, 1, parent, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
        var sibling = CreateWindowEx(0, "STATIC", "other tab", 0x40000000, 0, 0, 1, 1, parent, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
        try
        {
            if (parent == IntPtr.Zero || child == IntPtr.Zero || sibling == IntPtr.Zero) throw new InvalidOperationException("Could not create destination test windows.");
            if (!ShellDropDestination.ViewMatches(parent, child) || !ShellDropDestination.ViewMatches(child, parent) ||
                ShellDropDestination.ViewMatches(child, sibling) || ShellDropDestination.ViewMatches(IntPtr.Zero, IntPtr.Zero))
                throw new InvalidOperationException("Folder view matching accepted another tab or rejected a nested content view.");
        }
        finally { DestroyWindow(child); DestroyWindow(sibling); DestroyWindow(parent); }
        Console.WriteLine("PASS: modern Explorer accessibility labels, nested folder views and rejection of sibling tabs.");
    }

    private static async Task VerifyDestinationFallbackAsync()
    {
        var chosen = 0;
        var automatic = await DropDestinationSelection.ResolveOrChooseAsync(_ => Task.FromResult(new ShellDropResolution("automatic", null)), _ => throw new Exception("An automatic drop unexpectedly opened a picker."), CancellationToken.None);
        if (automatic != "automatic") throw new Exception("The confirmed destination was lost.");
        var fallback = await DropDestinationSelection.ResolveOrChooseAsync(_ => Task.FromResult(new ShellDropResolution(null, "initial folder")), result =>
        {
            if (result.InitialDirectory != "initial folder") throw new Exception("The picker lost the captured folder.");
            chosen++; return "chosen folder";
        }, CancellationToken.None);
        if (fallback != "chosen folder" || chosen != 1) throw new Exception("Unresolved drops did not use the chosen folder.");
        var canceled = await DropDestinationSelection.ResolveOrChooseAsync(_ => Task.FromException<ShellDropResolution>(new TimeoutException()), _ => null, CancellationToken.None);
        if (canceled is not null) throw new Exception("Canceled folder picking selected an extraction destination.");
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        try
        {
            await DropDestinationSelection.ResolveOrChooseAsync(_ => throw new Exception("Canceled resolving started."), _ => throw new Exception("Canceled resolving opened a picker."), cancellation.Token);
            throw new Exception("Cancellation was ignored.");
        }
        catch (OperationCanceledException) { }
        Console.WriteLine("PASS: automatic destinations, unresolved/timeout picker fallback and cancellation without extraction.");
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern IntPtr CreateWindowEx(uint extended, string className, string title, uint style, int x, int y, int width, int height, IntPtr parent, IntPtr menu, IntPtr instance, IntPtr param);
    [DllImport("user32.dll")] private static extern bool DestroyWindow(IntPtr window);
    [DllImport("oleacc.dll")] private static extern int AccessibleObjectFromWindow(IntPtr window, uint objectId, in Guid id, [MarshalAs(UnmanagedType.Interface)] out IAccessibleHit accessible);

    private static void ReadOnTargetThread(IntPtr marshaled, TaskCompletionSource started, TaskCompletionSource<byte[]> copied, Func<int> opens)
    {
        var data = IntPtr.Zero;
        var async = IntPtr.Zero;
        var initialized = CoInitializeEx(IntPtr.Zero, 0);
        var result = unchecked((int)0x80004004);
        try
        {
            Marshal.ThrowExceptionForHR(initialized);
            var dataId = new Guid("0000010E-0000-0000-C000-000000000046");
            Marshal.ThrowExceptionForHR(CoGetInterfaceAndReleaseStream(marshaled, ref dataId, out data));
            var asyncId = new Guid("3D8B0590-F691-11D2-8EA9-006097DF5BD4");
            Marshal.ThrowExceptionForHR(Method<QueryInterface>(data, 0)(data, ref asyncId, out async));
            Marshal.ThrowExceptionForHR(Method<GetAsyncMode>(async, 4)(async, out var enabled));
            if (!enabled) throw new InvalidOperationException("Async capability was lost during marshaling.");
            var descriptor = Format("FileGroupDescriptorW", -1, TYMED.TYMED_HGLOBAL);
            Marshal.ThrowExceptionForHR(Method<GetData>(data, 3)(data, ref descriptor, out var group));
            try
            {
                var pointer = VirtualArchiveDataObject.GlobalLock(group.unionmember);
                try
                {
                    if (Marshal.ReadInt32(pointer) != 3 || Marshal.PtrToStringUni(IntPtr.Add(pointer, 4 + 2 * 592 + 72)) != "folder\\한글.bin") throw new InvalidOperationException("File descriptors have the wrong layout.");
                }
                finally { VirtualArchiveDataObject.GlobalUnlock(group.unionmember); }
            }
            finally { VirtualArchiveDataObject.ReleaseStgMedium(ref group); }
            if (opens() != 0) throw new InvalidOperationException("Descriptor retrieval decompressed contents.");
            Marshal.ThrowExceptionForHR(Method<StartOperation>(async, 5)(async, IntPtr.Zero));
            started.SetResult();
            var contents = Format("FileContents", 2, TYMED.TYMED_ISTREAM);
            Marshal.ThrowExceptionForHR(Method<GetData>(data, 3)(data, ref contents, out var medium));
            try
            {
                if (opens() != 0) throw new InvalidOperationException("GetData eagerly read archive contents.");
                using var output = new MemoryStream();
                var buffer = new byte[64 * 1024];
                var count = Marshal.AllocCoTaskMem(4);
                try
                {
                    while (true)
                    {
                        Marshal.ThrowExceptionForHR(Method<Read>(medium.unionmember, 3)(medium.unionmember, buffer, buffer.Length, count));
                        var bytes = Marshal.ReadInt32(count);
                        if (bytes == 0) break;
                        output.Write(buffer, 0, bytes);
                    }
                }
                finally { Marshal.FreeCoTaskMem(count); }
                copied.SetResult(output.ToArray());
                result = 0;
            }
            finally { VirtualArchiveDataObject.ReleaseStgMedium(ref medium); }
        }
        catch (Exception error) { started.TrySetException(error); copied.TrySetException(error); }
        finally
        {
            if (async != IntPtr.Zero) { Method<EndOperation>(async, 7)(async, result, IntPtr.Zero, result == 0 ? 1u : 0u); Marshal.Release(async); }
            if (data != IntPtr.Zero) Marshal.Release(data);
            if (initialized >= 0) CoUninitialize();
        }
    }

    private static FORMATETC Format(string name, int index, TYMED medium) => new() { cfFormat = (short)VirtualArchiveDataObject.RegisterClipboardFormat(name), dwAspect = DVASPECT.DVASPECT_CONTENT, lindex = index, tymed = medium };
    private static T Method<T>(IntPtr instance, int index) where T : Delegate => Marshal.GetDelegateForFunctionPointer<T>(Marshal.ReadIntPtr(Marshal.ReadIntPtr(instance), index * IntPtr.Size));
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int QueryInterface(IntPtr self, ref Guid id, out IntPtr value);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int GetData(IntPtr self, ref FORMATETC format, out STGMEDIUM medium);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int GetAsyncMode(IntPtr self, [MarshalAs(UnmanagedType.Bool)] out bool enabled);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int StartOperation(IntPtr self, IntPtr context);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int EndOperation(IntPtr self, int result, IntPtr context, uint effects);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int Read(IntPtr self, [Out, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] byte[] buffer, int count, IntPtr read);
    [DllImport("ole32.dll")] private static extern int OleInitialize(IntPtr reserved);
    [DllImport("ole32.dll")] private static extern void OleUninitialize();
    [DllImport("ole32.dll")] private static extern int CoInitializeEx(IntPtr reserved, uint mode);
    [DllImport("ole32.dll")] private static extern void CoUninitialize();
    [DllImport("ole32.dll")] private static extern int CoMarshalInterThreadInterfaceInStream(ref Guid id, IntPtr data, out IntPtr stream);
    [DllImport("ole32.dll")] private static extern int CoGetInterfaceAndReleaseStream(IntPtr stream, ref Guid id, out IntPtr data);

    private sealed class SlowReadStream(Stream input) : Stream
    {
        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public override int Read(byte[] buffer, int offset, int count) { Thread.Sleep(150); return input.Read(buffer, offset, count); }
        public override void Flush() { }
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        protected override void Dispose(bool disposing) { if (disposing) input.Dispose(); base.Dispose(disposing); }
    }
}
