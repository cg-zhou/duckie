using Duckie.Services;
using Xunit.Runner.InProc.SystemConsole;

namespace Duckie.Tests;

internal static class Program
{
    public static async Task<int> Main(string[] args)
    {
        // Let the process test exercise the real startup acknowledgement without launching the WPF UI.
        if (args.Length == 2 && args[0] == "--update-ready")
        {
            UpdateService.SignalReady(args);
            return 0;
        }
        return await ConsoleRunner.Run(args);
    }
}
