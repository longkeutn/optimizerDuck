using System.IO;
using Microsoft.Extensions.Logging;
using optimizerDuck.Services.System.Primitives;
using Wpf.Ui.Controls;
using CleanupItem = optimizerDuck.Domain.Optimizations.Models.Cleanup.CleanupItem;

namespace optimizerDuck.Services.UI;

public class DiskCleanupService(ILogger<DiskCleanupService> logger)
{
    private const string RecycleBinItemId = "RecycleBin";

    private static readonly string DotNetTempPath =
        Path.GetFullPath(Path.Combine(Path.GetTempPath(), ".net"))
            .TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;

    /// <summary>
    ///     Gets the available cleanup items.
    /// </summary>
    /// <returns>A list of cleanup items.</returns>
    public static List<CleanupItem> GetCleanupItems()
    {
        var windowsDir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
        var localAppData = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData
        );
        var systemDrive = Path.GetPathRoot(windowsDir) ?? "C:\\";

        return
        [
            new CleanupItem
            {
                Id = "TempFiles",
                NameKey = "DiskCleanup.Item.TempFiles",
                DescriptionKey = "DiskCleanup.Item.TempFiles.Description",
                Path = Path.GetTempPath(),
                Icon = SymbolRegular.Document24,
            },
            new CleanupItem
            {
                Id = "SystemTemp",
                NameKey = "DiskCleanup.Item.SystemTemp",
                DescriptionKey = "DiskCleanup.Item.SystemTemp.Description",
                Path = Path.Combine(windowsDir, "Temp"),
                Icon = SymbolRegular.DocumentError24,
            },
            new CleanupItem
            {
                Id = "WindowsUpdate",
                NameKey = "DiskCleanup.Item.WindowsUpdate",
                DescriptionKey = "DiskCleanup.Item.WindowsUpdate.Description",
                Path = Path.Combine(windowsDir, @"SoftwareDistribution\Download"),
                Icon = SymbolRegular.ArrowDownload24,
            },
            new CleanupItem
            {
                Id = "Prefetch",
                NameKey = "DiskCleanup.Item.Prefetch",
                DescriptionKey = "DiskCleanup.Item.Prefetch.Description",
                Path = Path.Combine(windowsDir, "Prefetch"),
                Icon = SymbolRegular.Flash24,
            },
            new CleanupItem
            {
                Id = "Thumbnails",
                NameKey = "DiskCleanup.Item.Thumbnails",
                DescriptionKey = "DiskCleanup.Item.Thumbnails.Description",
                Path = Path.Combine(localAppData, @"Microsoft\Windows\Explorer"),
                Icon = SymbolRegular.Image24,
            },
            new CleanupItem
            {
                Id = RecycleBinItemId,
                NameKey = "DiskCleanup.Item.RecycleBin",
                DescriptionKey = "DiskCleanup.Item.RecycleBin.Description",
                // Not a directory: size and emptying come from the shell Recycle Bin APIs.
                Path = string.Empty,
                Icon = SymbolRegular.Delete24,
                IsCommand = true,
            },
            new CleanupItem
            {
                Id = "ErrorReports",
                NameKey = "DiskCleanup.Item.ErrorReports",
                DescriptionKey = "DiskCleanup.Item.ErrorReports.Description",
                Path = Path.Combine(localAppData, "CrashDumps"),
                Icon = SymbolRegular.Bug24,
            },
            new CleanupItem
            {
                Id = "OldWindowsInstallation",
                NameKey = "DiskCleanup.Item.OldWindowsInstallation",
                DescriptionKey = "DiskCleanup.Item.OldWindowsInstallation.Description",
                Path = Path.Combine(systemDrive, "Windows.old"),
                Icon = SymbolRegular.Building24,
            },
        ];
    }

    /// <summary>
    ///     Scans a cleanup item to calculate its size and file count.
    /// </summary>
    /// <param name="item">The cleanup item to scan.</param>
    public async Task ScanAsync(CleanupItem item)
    {
        item.IsScanning = true;
        try
        {
            if (item.Id == RecycleBinItemId)
            {
                var totals = RecycleBinService.Query();
                item.SizeBytes = totals.SizeBytes;
                item.FileCount = totals.ItemCount;
            }
            else if (!item.IsCommand)
            {
                // Command items have no path to walk; their size stays unknown until they run.
                var metrics = await Task.Run(() => CalculateDirectoryMetrics(item.Path, item.Id));
                item.SizeBytes = metrics.Size;
                item.FileCount = metrics.Count;
            }

            item.IsScanned = true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to scan {ItemId}", item.Id);
            item.SizeBytes = 0;
            item.FileCount = 0;
            item.IsScanned = true;
        }
        finally
        {
            item.IsScanning = false;
        }
    }

    /// <summary>
    ///     Scans all cleanup items in parallel.
    /// </summary>
    /// <param name="items">The items to scan.</param>
    public async Task ScanAllAsync(IEnumerable<CleanupItem> items)
    {
        await Parallel
            .ForEachAsync(
                items,
                new ParallelOptions
                {
                    MaxDegreeOfParallelism = Math.Clamp(Environment.ProcessorCount, 2, 6),
                },
                async (item, _) =>
                {
                    await ScanAsync(item);
                }
            )
            .ConfigureAwait(false);
    }

    private (long Size, long Count) CalculateDirectoryMetrics(string path, string itemId)
    {
        var directory = new DirectoryInfo(path);
        if (!directory.Exists)
            return (0, 0);

        for (DirectoryInfo? current = directory; current is not null; current = current.Parent)
            if ((current.Attributes & FileAttributes.ReparsePoint) != 0)
                return (0, 0);

        long size = 0;
        long count = 0;

        try
        {
            var searchPattern = itemId == "Thumbnails" ? "thumbcache_*" : "*";
            var isRecursive = itemId != "Thumbnails";
            var options = new EnumerationOptions
            {
                IgnoreInaccessible = true,
                RecurseSubdirectories = isRecursive,
                ReturnSpecialDirectories = false,
                AttributesToSkip =
                    FileAttributes.Hidden | FileAttributes.System | FileAttributes.ReparsePoint,
            };

            // Pre-check: only filter .net path if the .net temp directory is a descendant of the
            // scan root
            var needsDotNetFilter =
                isRecursive
                && DotNetTempPath.StartsWith(
                    path.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar,
                    StringComparison.OrdinalIgnoreCase
                );

            foreach (var fileInfo in directory.EnumerateFiles(searchPattern, options))
                try
                {
                    if (needsDotNetFilter)
                    {
                        var fullDirPath = fileInfo.DirectoryName ?? string.Empty;
                        fullDirPath =
                            fullDirPath.TrimEnd(Path.DirectorySeparatorChar)
                            + Path.DirectorySeparatorChar;

                        if (
                            fullDirPath.StartsWith(
                                DotNetTempPath,
                                StringComparison.OrdinalIgnoreCase
                            )
                        )
                            continue;
                    }

                    // .Length is already cached from EnumerateFiles under the hood
                    // (WIN32_FIND_DATA)
                    size += fileInfo.Length;
                    count++;
                }
                catch
                {
                    // Ignore inaccessible single files
                }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Error calculating metrics for {ItemId} at {Path}", itemId, path);
        }

        return (size, count);
    }
}
