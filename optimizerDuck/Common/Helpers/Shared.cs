using System.Diagnostics;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;

namespace optimizerDuck.Common.Helpers;

/// <summary>
///     Constants, links, install paths and the AppX package sets used by the bloatware scan.
/// </summary>
public static class Shared
{
    /// <summary>The ASCII-art logo shown in the startup log banner.</summary>
    public const string RawLogo = """
                      _   _           _              _____             _
                     | | (_)         (_)            |  __ \           | |
           ___  _ __ | |_ _ _ __ ___  _ _______ _ __| |  | |_   _  ___| | __
          / _ \| '_ \| __| | '_ ` _ \| |_  / _ \ '__| |  | | | | |/ __| |/ /
         | (_) | |_) | |_| | | | | | | |/ /  __/ |  | |__| | |_| | (__|   <
          \___/| .__/ \__|_|_| |_| |_|_/___\___|_|  |_____/ \__,_|\___|_|\_\
               | |
               |_|
        """;

    /// <summary>The invite link to the project's Discord server.</summary>
    public const string DiscordInviteURL = "https://discord.gg/tDUBDCYw9Q";

    /// <summary>The project documentation site.</summary>
    public const string WebsiteURL = "https://optimizerduck.app/";

    /// <summary>The project's GitHub repository.</summary>
    public const string GitHubRepoURL = "https://github.com/itsfatduck/optimizerDuck";

    /// <summary>The community page on the documentation site.</summary>
    public const string CommunityURL = "https://optimizerduck.app/docs/community";

    /// <summary>The contribution guide on the documentation site.</summary>
    public const string ContributeURL = "https://optimizerduck.app/docs/contribute/overview";

    /// <summary>The third-party notices file on GitHub.</summary>
    public const string AcknowledgementsURL =
        "https://github.com/itsfatduck/optimizerDuck/blob/master/THIRD-PARTY-NOTICES.md";

    /// <summary>The name given to the restore point created before an apply.</summary>
    public const string RestorePointName = "optimizerDuck Restore Point";

    /// <summary>The GUID the bundled power plan is installed under.</summary>
    public const string PowerPlanGUID = "8ae61178-2c55-43f2-afb2-f83725823657";

    /// <summary>The full path of the running executable.</summary>
    public static readonly string ExePath = Environment.ProcessPath!;

    /// <summary>The directory that contains the running executable.</summary>
    public static readonly string ExeDir = Path.GetDirectoryName(ExePath)!;

    /// <summary>The file name of the running executable.</summary>
    public static readonly string ExeName = Path.GetFileName(ExePath);

    /// <summary>The file version of the running application.</summary>
    public static readonly string FileVersion = typeof(Shared).Assembly.GetName().Version is { } ver
        ? ver.Build >= 0
            ? $"{ver.Major}.{ver.Minor}.{ver.Build}"
            : $"{ver.Major}.{ver.Minor}"
        : (FileVersionInfo.GetVersionInfo(ExePath).FileVersion ?? "1.0.0");

    /// <summary>AppX package names the bloatware scan marks as safe to remove.</summary>
    public static readonly HashSet<string> SafeApps = new()
    {
        // Bing / MSN / News
        "Microsoft.BingWeather",
        "Microsoft.BingNews",
        "Microsoft.News",
        "MicrosoftStart",
        "Microsoft.BingFinance",
        "Microsoft.BingSports",
        "Microsoft.BingFoodAndDrink",
        "Microsoft.BingHealthAndFitness",
        "Microsoft.BingTravel",
        "Microsoft.BingTranslator", // Win10
        // Help, Tips & Feedback
        "Microsoft.GetStarted",
        "Microsoft.WindowsTips",
        "Microsoft.WindowsFeedbackHub",
        // Communications (Legacy/Discontinued)
        "Microsoft.Messaging",
        "Microsoft.OneConnect",
        "Microsoft.People",
        "Microsoft.SkypeApp",
        "MicrosoftTeams", // Old Teams (personal)
        "MSTeams", // New Teams
        // Office (Web Wrappers & Legacy)
        "Microsoft.OneNote",
        "Microsoft.Todos",
        "Microsoft.MicrosoftOfficeHub",
        "Microsoft.Office.OneNote",
        "Microsoft.Office.Sway",
        "Microsoft.MicrosoftJournal",
        "Microsoft.MicrosoftPowerBIForWindows",
        // Social & Wallet (Legacy)
        "Microsoft.Wallet",
        "Microsoft.MSWallet",
        // Mixed Reality & 3D (Legacy, not in Win11 images)
        "Microsoft.Microsoft3DViewer",
        "Microsoft.MixedReality.Portal",
        "Microsoft.Print3D",
        "Microsoft.3DBuilder",
        "Microsoft.Paint3D",
        // Multimedia & Entertainment
        "Microsoft.ZuneVideo",
        "Microsoft.WindowsSoundRecorder",
        "Microsoft.StickyNotes",
        "Microsoft.MicrosoftStickyNotes",
        "Microsoft.MicrosoftSolitaireCollection",
        "Microsoft.WindowsAlarms",
        "Microsoft.549981C3F5F10", // Cortana
        // Legacy & Redundant Utilities
        "Microsoft.Windows.DevHome",
        "Microsoft.WindowsMaps",
        "Microsoft.XboxApp", // Old Xbox Console Companion (Discontinued)
        "Microsoft.Windows.AIHub", // Copilot+ AI Hub (Copilot+ PCs)
        "Microsoft.MinecraftUWP", // Minecraft (Win10 consumer images)
        "Microsoft.NetworkSpeedTest", // Win10
        "Drawboard.DrawboardPDF",
        // Third-party (commonly pre-installed on OEM machines)
        "SpotifyAB.SpotifyMusic",
        "Clipchamp.Clipchamp",
        "Disney.37853FC22B2CE",
        "Amazon.com.Amazon",
        "4DF9E0F8.Netflix",
        "BytedancePte.Ltd.TikTok",
        "king.com.CandyCrushSaga",
        "king.com.CandyCrushSodaSaga",
        "king.com.BubbleWitch3Saga",
        "AmazonVideo.PrimeVideo",
        "Facebook.Instagram",
        "FACEBOOK.FACEBOOK",
        "7EE7776C.LinkedInforWindows",
        "Flipboard",
        "iHeartRadio",
        "PandoraMediaInc",
        "TuneInRadio",
        "Duolingo-LearnLanguagesforFree",
        "PicsArt-PhotoStudio",
        "WinZipUniversal",
        "AdobeSystemsIncorporated.AdobePhotoshopExpress",
        "OneCalendar",
        "NYTCrossword",
        "MarchofEmpires",
        "flaregamesGmbH.RoyalRevolt",
        "Asphalt8Airborne",
        "FarmVille2CountryEscape",
        "HiddenCity",
        "CaesarsSlotsFreeCasino",
        "COOKINGFEVER",
        "DisneyMagicKingdoms",
        "PhototasticCollage",
        "AutodeskSketchBook",
        "PolarrPhotoEditorAcademicEdition",
        "Sidia.LiveWallpaper",
        "HULULLC.HULUPLUS",
        "SlingTV",
        "DolbyLaboratories.DolbyAccess", // OEM audio app
    };

    /// <summary>AppX package names the bloatware scan marks as risky to remove.</summary>
    public static readonly HashSet<string> CautionApps = new()
    {
        // Core Utilities (default handlers for common file types)
        "Microsoft.WindowsCalculator",
        "Microsoft.WindowsPhotos",
        "Microsoft.MSPaint",
        "Microsoft.Paint",
        "Microsoft.WindowsNotepad",
        "Microsoft.WindowsCamera",
        "Microsoft.ScreenSketch", // Snipping Tool
        // Default browser (tied to WebView2-based apps and Windows features)
        "Microsoft.MicrosoftEdge",
        "Microsoft.MicrosoftEdge.Stable",
        // System Tools
        "Microsoft.WindowsStore",
        "Microsoft.StorePurchaseApp",
        "Microsoft.DesktopAppInstaller", // winget
        "Microsoft.WindowsTerminal",
        "Microsoft.WindowsTerminalPreview",
        "Microsoft.RemoteDesktop",
        "Microsoft.PowerAutomateDesktop",
        // Communication & Collaboration
        "Microsoft.WindowsCommunicationsApps", // Mail & Calendar
        "Microsoft.OutlookForWindows", // New Outlook
        "Microsoft.YourPhone", // Phone Link
        "MicrosoftWindows.CrossDevice", // Phone Link features in Explorer
        // Widgets & Search integration
        "Microsoft.StartExperiencesApp",
        "MicrosoftWindows.Client.WebExperience",
        "Microsoft.WidgetsPlatformRuntime",
        "Microsoft.BingSearch",
        // Default media handler
        "Microsoft.ZuneMusic", // Media Player
        // Security, Family & Support
        "MicrosoftCorporationII.MicrosoftFamily", // parental controls
        "MicrosoftCorporationII.MicrosoftSupportDiagnosticTool",
        "MicrosoftCorporationII.QuickAssist",
        "Microsoft.GetHelp", // Required by some Windows 11 Troubleshooters
        // Cloud & Productivity
        "Microsoft.OneDrive",
        "Microsoft.Whiteboard",
        "Microsoft.M365Companions",
        // Media Extensions (Essential for file format support)
        "Microsoft.HEIFImageExtension",
        "Microsoft.WebMediaExtensions",
        "Microsoft.WebpImageExtension",
        "Microsoft.RawImageExtension",
        "Microsoft.VP9VideoExtensions",
        "Microsoft.AV1VideoExtension",
        "Microsoft.HEVCVideoExtension",
        "Microsoft.MPEG2VideoExtension",
        // Xbox / Gaming Services
        "Microsoft.XboxIdentityProvider",
        "Microsoft.XboxSpeechToTextOverlay",
        "Microsoft.XboxGameOverlay",
        "Microsoft.XboxGamingOverlay",
        "Microsoft.Xbox.TCUI",
        "Microsoft.GamingApp",
        // OEM Software (drivers, updates & support from the hardware vendor)
        "AD2F1837.HPAIExperienceCenter",
        "AD2F1837.HPConnectedMusic",
        "AD2F1837.HPConnectedPhotopoweredbySnapfish",
        "AD2F1837.HPDesktopSupportUtilities",
        "AD2F1837.HPEasyClean",
        "AD2F1837.HPFileViewer",
        "AD2F1837.HPJumpStarts",
        "AD2F1837.HPPCHardwareDiagnosticsWindows",
        "AD2F1837.HPPowerManager",
        "AD2F1837.HPPrinterControl",
        "AD2F1837.HPPrivacySettings",
        "AD2F1837.HPQuickDrop",
        "AD2F1837.HPQuickTouch",
        "AD2F1837.HPRegistration",
        "AD2F1837.HPSupportAssistant",
        "AD2F1837.HPSureShieldAI",
        "AD2F1837.HPSystemInformation",
        "AD2F1837.HPWelcome",
        "AD2F1837.HPWorkWell",
        "AD2F1837.myHP",
        "DellInc.DellSupportAssistforPCs",
        "DellInc.DellDigitalDelivery",
        "DellInc.DellMobileConnect",
        "E046963F.LenovoCompanion",
        "LenovoCompanyLimited.LenovoVantageService",
        "LGElectronics.LGMonitorApp",
        "EclipseManager", // Dell OEM
        "ACGMediaPlayer", // OEM media player
        "ActiproSoftwareLLC", // OEM-bundled UI components
        "CyberLinkMediaSuiteEssentials", // OEM media suite
    };

    /// <summary>The per-user data directory under LocalApplicationData.</summary>
    public static string RootDirectory =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "optimizerDuck"
        );

    /// <summary>The directory that holds downloaded and bundled resources.</summary>
    public static string ResourcesDirectory => Path.Combine(RootDirectory, "Resources");

    /// <summary>The directory that holds downloaded resources.</summary>
    public static string DownloadsDirectory => Path.Combine(ResourcesDirectory, "Downloads");

    /// <summary>The directory that holds bundled assets.</summary>
    public static string AssetsDirectory => Path.Combine(ResourcesDirectory, "Assets");

    private static readonly Lazy<string> PrivilegedStateRoot = new(CreatePrivilegedStateRoot);

    /// <summary>The legacy backup location, kept for manual review only.</summary>
    public static string LegacyRevertDirectory => Path.Combine(RootDirectory, "Revert");

    /// <summary>The protected directory that holds one revert file per applied item.</summary>
    public static string RevertDirectory => Path.Combine(PrivilegedStateRoot.Value, "Revert");

    /// <summary>
    ///     Where what an apply did is recorded, one file per item. Separate from the revert data,
    ///     so a report outlives the revert file it describes.
    /// </summary>
    public static string HistoryDirectory => Path.Combine(PrivilegedStateRoot.Value, "History");

    private static string CreatePrivilegedStateRoot()
    {
        using var identity = WindowsIdentity.GetCurrent();
        var user = identity.User ?? throw new InvalidOperationException("Missing Windows user SID.");
        var programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
        if (string.IsNullOrEmpty(programFiles))
            throw new InvalidOperationException("Program Files is unavailable.");

        var administrators = new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null);
        var system = new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null);
        // Owner Rights suppresses implicit WRITE_DAC on files created by a split-token admin.
        var ownerRights = new SecurityIdentifier("S-1-3-4");
        const FileSystemRights ownerAccess = FileSystemRights.ReadPermissions | FileSystemRights.Synchronize;
        const InheritanceFlags inherit = InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit;
        var expected = new Dictionary<SecurityIdentifier, FileSystemRights>
        {
            [administrators] = FileSystemRights.FullControl,
            [system] = FileSystemRights.FullControl,
            [ownerRights] = ownerAccess,
        };
        var security = new DirectorySecurity();
        security.SetOwner(administrators);
        security.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
        foreach (var (principal, rights) in expected)
            security.AddAccessRule(
                new FileSystemAccessRule(
                    principal,
                    rights,
                    inherit,
                    PropagationFlags.None,
                    AccessControlType.Allow
                )
            );

        // Create directly under the protected OS directory. The SID keeps backups from
        // different technician accounts separate.
        var directory = security.CreateDirectory(
            Path.Combine(programFiles, $"optimizerDuck-State-{user.Value}")
        );
        if ((directory.Attributes & FileAttributes.ReparsePoint) != 0)
            throw new UnauthorizedAccessException("The protected state directory is redirected.");

        var current = directory.GetAccessControl(
            AccessControlSections.Access | AccessControlSections.Owner
        );
        var owner = current.GetOwner(typeof(SecurityIdentifier));
        var rules = current
            .GetAccessRules(includeExplicit: true, includeInherited: true, typeof(SecurityIdentifier))
            .Cast<FileSystemAccessRule>()
            .ToArray();
        if (
            (!administrators.Equals(owner) && !system.Equals(owner))
            || !current.AreAccessRulesProtected
            || rules.Length != expected.Count
            || expected.Any(entry =>
                !rules.Any(rule =>
                    entry.Key.Equals(rule.IdentityReference)
                    && rule.AccessControlType == AccessControlType.Allow
                    && rule.FileSystemRights == entry.Value
                    && rule.InheritanceFlags == inherit
                    && rule.PropagationFlags == PropagationFlags.None
                )
            )
        )
            throw new UnauthorizedAccessException("The state directory permissions could not be verified.");

        return directory.FullName;
    }

    /// <summary>
    ///     Gets a value that indicates whether the OS is Windows 10 version 1803 (build 17134) or later.
    /// </summary>
    public static bool IsWindows10_1803OrGreater =>
        OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17134);

    /// <summary>
    ///     Gets a value that indicates whether the OS is Windows 10 version 2004 (build 19041) or later.
    /// </summary>
    public static bool IsWindows10_2004OrGreater =>
        OperatingSystem.IsWindowsVersionAtLeast(10, 0, 19041);

    /// <summary>Gets a value that indicates whether the OS is Windows 11 or later.</summary>
    public static bool IsWindows11OrGreater =>
        OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000);

    /// <summary>Gets a value that indicates whether the OS is Windows 11 26H2 or later.</summary>
    public static bool IsWindows11_26H2OrGreater =>
        OperatingSystem.IsWindowsVersionAtLeast(10, 0, 26300);
}
