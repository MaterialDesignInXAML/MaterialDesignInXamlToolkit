using System.Threading;

namespace MaterialDesignThemes.UITests;

internal static class DialogHostExtensions
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(15);

    extension(IVisualElement<DialogHost> dialogHost)
    {
        public Task WaitForOpened() => dialogHost.RemoteExecute(WaitForOpenedCompletion);
        public Task WaitForClosed() => dialogHost.RemoteExecute(WaitForClosedCompletion);
    }

    private static async Task WaitForOpenedCompletion(DialogHost dialogHost)
    {
        using CancellationTokenSource cts = new(Timeout);
        await dialogHost.WaitForOpened(cts.Token);
    }

    private static async Task WaitForClosedCompletion(DialogHost dialogHost)
    {
        using CancellationTokenSource cts = new(Timeout);
        await dialogHost.WaitForClosed(cts.Token);
    }
}
