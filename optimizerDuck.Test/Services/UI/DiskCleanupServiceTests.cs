using Microsoft.Extensions.Logging.Abstractions;
using optimizerDuck.Domain.Optimizations.Models.Cleanup;
using optimizerDuck.Services.System.Primitives;
using optimizerDuck.Services.UI;
using Wpf.Ui.Controls;

namespace optimizerDuck.Test.Services.UI;

public class DiskCleanupServiceTests
{
    private static DiskCleanupService NewService() => new(NullLogger<DiskCleanupService>.Instance);

    [Fact]
    public async Task ScanAsync_SkipsLinkedDirectoriesAndLinkedRoots()
    {
        var root = Path.Combine(Path.GetTempPath(), $"optimizerDuck_ScanLink_{Guid.NewGuid():N}");
        var scanRoot = Path.Combine(root, "scan");
        var otherRoot = Path.Combine(root, "other");
        var link = Path.Combine(scanRoot, "linked");
        var cancellationToken = TestContext.Current.CancellationToken;
        Directory.CreateDirectory(scanRoot);
        Directory.CreateDirectory(otherRoot);

        try
        {
            Directory.CreateSymbolicLink(link, otherRoot);
            await File.WriteAllTextAsync(Path.Combine(scanRoot, "report.txt"), "1234", cancellationToken);
            await File.WriteAllTextAsync(Path.Combine(otherRoot, "other.txt"), "123456", cancellationToken);

            var service = NewService();
            var item = NewScanItem(scanRoot);
            await service.ScanAsync(item);

            Assert.Equal(1, item.FileCount);
            Assert.Equal(4, item.SizeBytes);

            var linkedItem = NewScanItem(link);
            await service.ScanAsync(linkedItem);
            Assert.Equal(0, linkedItem.FileCount);
            Assert.Equal(0, linkedItem.SizeBytes);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static CleanupItem NewScanItem(string path) =>
        new()
        {
            Id = "TempFiles",
            Path = path,
            Icon = SymbolRegular.Document24,
        };

    [Fact]
    public async Task ScanAsync_CalculatesCorrectMetrics()
    {
        var tempRoot = Path.Combine(
            Path.GetTempPath(),
            $"optimizerDuck_ScanTest_{Guid.NewGuid():N}"
        );
        var cancellationToken = TestContext.Current.CancellationToken;
        Directory.CreateDirectory(tempRoot);
        var file1 = Path.Combine(tempRoot, "file1.txt");
        var file2 = Path.Combine(tempRoot, "file2.txt");

        await File.WriteAllTextAsync(file1, "12345", cancellationToken);
        await File.WriteAllTextAsync(file2, "12345", cancellationToken);

        try
        {
            var service = NewService();
            var item = new CleanupItem
            {
                Id = "TempFiles",
                NameKey = "Temp Files",
                DescriptionKey = "Temp Description",
                Path = tempRoot,
                Icon = SymbolRegular.Document24,
            };

            await service.ScanAsync(item);

            Assert.True(item.IsScanned);
            Assert.Equal(2, item.FileCount);
            Assert.Equal(10, item.SizeBytes);
        }
        finally
        {
            if (Directory.Exists(tempRoot))
            {
                try
                {
                    Directory.Delete(tempRoot, true);
                }
                catch { }
            }
        }
    }

    [Fact]
    public void GetCleanupItems_RecycleBinItem_HasNoCommandPath()
    {
        var item = DiskCleanupService.GetCleanupItems().Single(i => i.Id == "RecycleBin");

        // Still flagged as "not a directory", but the PowerShell command is gone: size and
        // emptying now come from the shell Recycle Bin APIs.
        Assert.True(item.IsCommand);
        Assert.Empty(item.Path);
        Assert.False(item.CanOpenFolder);
    }
}
