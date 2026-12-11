using Microsoft.Extensions.Logging.Abstractions;
using optimizerDuck.Domain.Optimizations.Models.Cleanup;
using optimizerDuck.Services.UI;
using optimizerDuck.UI.ViewModels.Pages;
using Wpf.Ui;
using Wpf.Ui.Controls;

namespace optimizerDuck.Test.UI.ViewModels;

public class DiskCleanupViewModelTests
{
    [Fact]
    public async Task RefreshItemCommand_UpdatesSpaceEstimateWithoutChangingFiles()
    {
        var root = Path.Combine(Path.GetTempPath(), $"optimizerDuck_ScanVm_{Guid.NewGuid():N}");
        Directory.CreateDirectory(root);
        var file = Path.Combine(root, "report.txt");
        var cancellationToken = TestContext.Current.CancellationToken;

        try
        {
            await File.WriteAllTextAsync(file, "123456", cancellationToken);
            var viewModel = new DiskCleanupViewModel(
                new DiskCleanupService(NullLogger<DiskCleanupService>.Instance),
                new StubSnackbarService(),
                NullLogger<DiskCleanupViewModel>.Instance
            );
            var item = new CleanupItem
            {
                Id = "TempFiles",
                Path = root,
                Icon = SymbolRegular.Document24,
            };
            viewModel.CleanupItems.Add(item);

            await viewModel.RefreshItemCommand.ExecuteAsync(item);

            Assert.True(item.IsScanned);
            Assert.Equal("6 B", viewModel.TotalSizeFormatted);
            Assert.Equal("123456", await File.ReadAllTextAsync(file, cancellationToken));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private sealed class StubSnackbarService : ISnackbarService
    {
        public List<(string Title, string Message)> Shown { get; } = [];
        public TimeSpan DefaultTimeOut { get; set; } = TimeSpan.FromSeconds(3);

        public SnackbarPresenter? GetSnackbarPresenter() => null;

        public void SetSnackbarPresenter(SnackbarPresenter presenter) { }

        public void Show(
            string title,
            string message,
            ControlAppearance appearance,
            IconElement? icon,
            TimeSpan timeout
        ) => Shown.Add((title, message));
    }

}
