using System.Diagnostics;

namespace optimizerDuck.Common.Helpers;

internal static class WindowsSettings
{
    internal const string Storage = "ms-settings:storagesense";
    internal const string LanguageAndRegion = "ms-settings:regionlanguage";
    internal const string DateAndTime = "ms-settings:dateandtime";

    internal static void Open(string page)
    {
        using var process = Process.Start(new ProcessStartInfo(page) { UseShellExecute = true });
    }
}
