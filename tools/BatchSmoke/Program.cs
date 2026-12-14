using System.IO;
using System.Windows.Threading;
using ZCompression.App;
using ZCompression.Core.Archives;
using ZCompression.Core.Localization;
using ZCompression.Core.Settings;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        if (args.FirstOrDefault() == "--send")
        {
            try { return ShellSelectionCollector.CollectAsync("compress", [args[2], "one"], args[1]).GetAwaiter().GetResult() is null ? 0 : 2; }
            catch (Exception exception) { Console.Error.WriteLine(exception); return 1; }
        }
        var app = new App { ShutdownMode = System.Windows.ShutdownMode.OnExplicitShutdown };
        app.InitializeComponent();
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
        var pipe = "z-compression-test-" + Guid.NewGuid().ToString("N");
        var owner = ShellSelectionCollector.CollectAsync("compress", ["한글 folder", "one"], pipe);
        var clients = Enumerable.Range(0, 5).Select(index =>
        {
            var start = new System.Diagnostics.ProcessStartInfo(Environment.ProcessPath!) { UseShellExecute = false, CreateNoWindow = true };
            start.ArgumentList.Add("--send"); start.ArgumentList.Add(pipe); start.ArgumentList.Add("item " + index);
            return System.Diagnostics.Process.Start(start)!;
        }).ToArray();
        await Task.WhenAll(clients.Select(client => client.WaitForExitAsync()));
        if (clients.Any(client => client.ExitCode != 0)) throw new Exception("A secondary shell process failed or started an operation.");
        foreach (var client in clients) client.Dispose();
        var collected = await owner;
        if (collected?.Length != 7 || !collected.Contains("한글 folder")) throw new Exception("Shell selection grouping lost or duplicated paths.");
        var next = await ShellSelectionCollector.CollectAsync("compress", ["next operation"], pipe);
        if (next?.Single() != "next operation") throw new Exception("Collector was not released after the batch.");

        var root = Path.Combine(Path.GetTempPath(), "z-compression-batch-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var engine = new SharpCompressArchiveEngine();
            var archives = new List<string>();
            foreach (var format in new[] { ArchiveFormat.Zip, ArchiveFormat.SevenZip, ArchiveFormat.TarGZip })
            {
                var folder = Directory.CreateDirectory(Path.Combine(root, format.ToString())).FullName;
                var source = Path.Combine(folder, "한글.txt");
                await File.WriteAllTextAsync(source, format.ToString());
                archives.Add(await new QuickArchiveService(engine).CompressAsync([source], format));
            }
            var localization = new JsonLocalizationService(Path.Combine(AppContext.BaseDirectory, "Localization"), "ko-KR");
            LocalizationManager.Instance.Initialize(localization);
            foreach (var archive in archives)
                if (((Microsoft.Win32.OpenFolderDialog)typeof(MainWindow).GetMethod("CreateExtractionFolderDialog", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)!.Invoke(null, [archive])!).InitialDirectory != Path.GetDirectoryName(archive))
                    throw new Exception("Extraction defaults to a recent folder instead of the archive's own directory.");
            var vm = new MainViewModel(engine, localization, new JsonSettingsService(Path.Combine(root, "settings.json")), new AppSettings());
            var legacyDirectory = Directory.CreateDirectory(Path.Combine(root, "legacy-shortcut")).FullName;
            var legacyArchive = Path.Combine(legacyDirectory, "legacy.zip");
            var japanese = ZCompression.Core.Encoding.LegacyEncodingService.Choices.Single(choice => choice.Id == "cp932").Encoding!;
            using (var zip = new System.IO.Compression.ZipArchive(File.Create(legacyArchive), System.IO.Compression.ZipArchiveMode.Create, false, japanese))
            using (var writer = new StreamWriter(zip.CreateEntry("ソフトウェア/設定を登録.reg").Open())) writer.Write("filename test");
            await vm.OpenArchiveAsync(legacyArchive);
            if (vm.Entries.Single().Path != "ソフトウェア/設定を登録.reg") throw new Exception("Archive UI did not auto-detect filename encoding.");
            var normalOutput = Path.Combine(legacyDirectory, "normal");
            await vm.ExtractAsync(legacyArchive, normalOutput);
            await vm.QuickExtractAsync(legacyArchive);
            await vm.ExtractManyAsync([legacyArchive]);
            foreach (var folder in new[] { normalOutput, Path.Combine(legacyDirectory, "legacy"), Path.Combine(legacyDirectory, "legacy (2)") })
                if (await File.ReadAllTextAsync(Path.Combine(folder, "ソフトウェア", "設定を登録.reg")) != "filename test")
                    throw new Exception("Normal, shortcut or batch extraction changed filename encoding or destination.");
            var destination = Directory.CreateDirectory(Path.Combine(root, "output")).FullName;
            await vm.ExtractManyAsync([.. archives, archives[0]], destination);
            foreach (var format in new[] { ArchiveFormat.Zip, ArchiveFormat.SevenZip, ArchiveFormat.TarGZip })
            {
                var output = Path.Combine(destination, "한글", "한글.txt");
                if (format == ArchiveFormat.SevenZip) output = Path.Combine(destination, "한글 (2)", "한글.txt");
                if (format == ArchiveFormat.TarGZip) output = Path.Combine(destination, "한글 (3)", "한글.txt");
                if (await File.ReadAllTextAsync(output) != format.ToString()) throw new Exception("Batch extraction lost content or overwrote a result.");
            }
            if (vm.IsBusy || vm.ProgressPercent != 100 || Directory.GetDirectories(destination).Length != 3) throw new Exception("Batch completion or deduplication failed.");
            await vm.ExtractManyAsync(archives);
            foreach (var archive in archives)
                if (!Directory.Exists(Path.Combine(Path.GetDirectoryName(archive)!, "한글"))) throw new Exception("Shell batch did not extract beside each archive.");
            var splitSource = Path.Combine(root, "split-source.bin");
            var splitBytes = new byte[1_500_000]; new Random(22).NextBytes(splitBytes);
            await File.WriteAllBytesAsync(splitSource, splitBytes);
            var splitDestination = Path.Combine(root, "split.zip");
            await vm.CompressAsync([splitSource], splitDestination, ArchiveFormat.Zip, volumeSize: 1024 * 1024);
            if (vm.CurrentArchivePath != splitDestination + ".001" || vm.CanModifyCurrentArchive) throw new Exception("Split archive did not open correctly or enabled archive updates.");
            var splitOutput = Path.Combine(root, "split-output");
            await vm.ExtractManyAsync([splitDestination + ".001", splitDestination + ".002"], splitOutput);
            if (Directory.GetDirectories(splitOutput).Length != 1 || !(await File.ReadAllBytesAsync(Path.Combine(splitOutput, "split", "split-source.bin"))).SequenceEqual(splitBytes)) throw new Exception("Split volumes were not deduplicated or did not extract correctly.");
            var splitDialog = new NewArchiveWindow([splitSource], new AppSettings());
            if (splitDialog.SelectedVolumeSize is not null || ((System.Windows.Controls.CheckBox)splitDialog.FindName("SplitEnabled")).IsChecked == true) throw new Exception("Split creation must be opt-in.");
            splitDialog.Close();
            var preferences = new AppSettings { AvoidDuplicateExtractionFolder = true, CompressSeparatelyShortcut = "Ctrl+I" };
            var preferencesService = new JsonSettingsService(Path.Combine(root, "new-preferences.json"));
            await preferencesService.SaveAsync(preferences);
            var restored = await preferencesService.LoadAsync();
            if (!restored.AvoidDuplicateExtractionFolder || restored.CompressSeparatelyShortcut != "Ctrl+I") throw new Exception("New preferences were not persisted.");
            var encryptedVm = new MainViewModel(engine, localization, preferencesService, restored);
            var passwordPrompts = 0;
            encryptedVm.RequestArchivePassword = _ => { passwordPrompts++; return "common-password"; };
            var encryptedArchives = new List<string>();
            var independentSources = new List<string>();
            for (var number = 0; number < 2; number++)
            {
                var folder = Directory.CreateDirectory(Path.Combine(root, "root" + number)).FullName;
                await File.WriteAllBytesAsync(Path.Combine(folder, "日本語.bin"), splitBytes);
                independentSources.Add(folder);
                var request = new CompressionRequest([folder], Path.Combine(root, "encrypted" + number + ".zip"), ArchiveFormat.Zip, Password: "common-password");
                if (number == 0)
                {
                    await new SplitArchiveService(engine).CompressAsync(request, 1024 * 1024);
                    encryptedArchives.Add(request.Destination + ".001");
                    encryptedArchives.Add(request.Destination + ".002");
                }
                else
                {
                    await engine.CompressAsync(request);
                    encryptedArchives.Add(request.Destination);
                }
            }
            var encryptedOutput = Path.Combine(root, "shared-password-output");
            await encryptedVm.ExtractManyAsync(encryptedArchives, encryptedOutput, "wrong-password");
            if (passwordPrompts != 1 || Directory.GetDirectories(encryptedOutput).Length != 2) throw new Exception("A shared password was not retried once and reused, or split volumes were repeated.");
            foreach (var number in new[] { 0, 1 })
                if (!(await File.ReadAllBytesAsync(Path.Combine(encryptedOutput, "root" + number, "日本語.bin"))).SequenceEqual(splitBytes)) throw new Exception("Single-root extraction added a duplicate folder or lost data.");
            await encryptedVm.ExtractManyAsync(encryptedArchives, Path.Combine(root, "no-password-prompts"), "common-password");
            if (passwordPrompts != 1) throw new Exception("A supplied common password still prompted.");
            encryptedVm.SetUseSharedPasswordForExtraction(true);
            await encryptedVm.SaveSettingsAsync();
            if (!(await preferencesService.LoadAsync()).UseSharedPasswordForExtraction) throw new Exception("Shortcut password preference did not persist.");
            encryptedVm = new MainViewModel(engine, localization, preferencesService, await preferencesService.LoadAsync());
            var sharedPrompts = 0;
            encryptedVm.RequestArchivePassword = title =>
            {
                if (title != localization["ExtractSharedPassword"]) throw new Exception("Shortcut did not request a shared password.");
                sharedPrompts++;
                return "common-password";
            };
            await encryptedVm.ExtractManyAsync([archives[0], .. encryptedArchives, archives[1]], Path.Combine(root, "configured-shortcut-password"));
            if (sharedPrompts != 1) throw new Exception("Shortcut extraction did not ask exactly once for grouped encrypted volumes.");
            await encryptedVm.ExtractManyAsync(encryptedArchives, Path.Combine(root, "explicit-shared-password"), "common-password");
            if (sharedPrompts != 1) throw new Exception("An explicit password prompted twice when the setting was enabled.");
            var singleVm = new MainViewModel(engine, localization, preferencesService, await preferencesService.LoadAsync()) { RequestArchivePassword = encryptedVm.RequestArchivePassword };
            await singleVm.ExtractAsync(encryptedArchives[^1], Path.Combine(root, "configured-single-extraction"));
            if (sharedPrompts != 2) throw new Exception("The app extraction shortcut ignored the shared-password setting.");
            var canceledVm = new MainViewModel(engine, localization, preferencesService, await preferencesService.LoadAsync()) { RequestArchivePassword = _ => null };
            var canceledPasswordOutput = Path.Combine(root, "canceled-password");
            try { await canceledVm.ExtractManyAsync(encryptedArchives, canceledPasswordOutput); throw new Exception("Canceled password was ignored."); }
            catch (OperationCanceledException) { }
            if (canceledVm.IsBusy || (Directory.Exists(canceledPasswordOutput) && Directory.EnumerateFileSystemEntries(canceledPasswordOutput).Any())) throw new Exception("Canceled password left extracted files or the UI busy.");
            var plainVm = new MainViewModel(engine, localization, preferencesService, await preferencesService.LoadAsync())
            {
                RequestArchivePassword = _ => throw new Exception("An unencrypted archive requested a password."),
            };
            await plainVm.ExtractAsync(archives[0], Path.Combine(root, "plain-normal"));
            await plainVm.QuickExtractAsync(archives[1]);
            await plainVm.ExtractManyAsync(archives, Path.Combine(root, "plain-batch"));
            var ordinaryVm = new MainViewModel(engine, localization, preferencesService, preferences);
            var ordinaryPrompts = 0;
            ordinaryVm.RequestArchivePassword = _ => { ordinaryPrompts++; return "common-password"; };
            await ordinaryVm.ExtractManyAsync(encryptedArchives, Path.Combine(root, "ordinary-passwords"));
            if (ordinaryPrompts != 2) throw new Exception("Disabling the setting changed per-archive password prompts.");
            var separateOutput = Path.Combine(root, "separate-archives");
            await encryptedVm.CompressSeparatelyAsync(independentSources, separateOutput, ArchiveFormat.Zip, password: "common-password");
            var separateArchives = Directory.GetFiles(separateOutput, "*.zip");
            if (separateArchives.Length != 2) throw new Exception("Separate compression did not produce one archive per source.");
            foreach (var archive in separateArchives)
                if ((await engine.ListAsync(archive)).Count(entry => !entry.IsDirectory) != 1) throw new Exception("Separate compression combined unrelated sources.");
            var combined = await new QuickArchiveService(engine).CompressAsync(independentSources, destinationDirectory: Path.Combine(root, "combined-archive"));
            if (Path.GetFileName(combined) != Path.GetFileName(root) + ".zip") throw new Exception("Combined compression did not use the containing folder name.");
            if ((await engine.ListAsync(combined)).Count(entry => !entry.IsDirectory) != 2) throw new Exception("Combined compression lost selected sources.");
            var passwordDialog = new NewArchiveWindow(independentSources, preferences, separate: true);
            if (((System.Windows.Controls.CheckBox)passwordDialog.FindName("SeparateEnabled")).IsChecked != true ||
                ((System.Windows.Controls.CheckBox)passwordDialog.FindName("PasswordEnabled")).IsChecked == true ||
                ((System.Windows.Controls.PasswordBox)passwordDialog.FindName("PasswordBox")).IsEnabled)
                throw new Exception("Compression mode or password checkbox initialization failed.");
            passwordDialog.Close();
            var namingDialog = new NewArchiveWindow(independentSources, preferences);
            if (((System.Windows.Controls.TextBox)namingDialog.FindName("FileNameBox")).Text != Path.GetFileName(root) + ".zip")
                throw new Exception("The new archive dialog did not use the source folder name.");
            namingDialog.Close();
            vm.PropertyChanged += (_, e) => { if (e.PropertyName == "Status" && vm.Status.Contains("(2/3)", StringComparison.Ordinal)) vm.Cancel(); };
            var canceled = Path.Combine(root, "canceled");
            try { await vm.ExtractManyAsync(archives, canceled); throw new Exception("Batch cancellation was ignored."); }
            catch (OperationCanceledException) { }
            if (vm.IsBusy || Directory.GetDirectories(canceled).Length != 1) throw new Exception("Canceled batch continued or left partial output.");
            if (Directory.GetFileSystemEntries(canceled, ".z-compression-*").Length != 0) throw new Exception("Canceled batch left staging output.");
            Console.WriteLine("PASS: simultaneous shell selection grouping, deduplication, next batch, ZIP/7Z/TAR.GZ batch extraction, name collision preservation, chosen destination and per-archive destinations.");
        }
        finally { Directory.Delete(root, true); }
    }
}
