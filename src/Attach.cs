using System.Diagnostics;

namespace TeamFortress2Cheat.Loader;

internal static class Attach
{
    private const string Process = "team";

    internal static bool Probe() => Process.GetProcessesByName(Process).Length > 0;
    internal static void Hold() { /* overlay host loop lives here */ }
}
