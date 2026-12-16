using System.Runtime.InteropServices;
using System.Threading;

namespace ZCompression.App;

internal static class DropDestinationSelection
{
    internal static async Task<string?> ResolveOrChooseAsync(
        Func<CancellationToken, Task<ShellDropResolution>> resolve,
        Func<ShellDropResolution, string?> choose,
        CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        ShellDropResolution result;
        try { result = await resolve(token); }
        catch (Exception error) when (error is TimeoutException or COMException or InvalidOperationException or UnauthorizedAccessException or Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
        {
            result = new(null, null);
        }
        token.ThrowIfCancellationRequested();
        if (result.Destination is not null) return result.Destination;
        var destination = choose(result);
        token.ThrowIfCancellationRequested();
        return destination;
    }
}
