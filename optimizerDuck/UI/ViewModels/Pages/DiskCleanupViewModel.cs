using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using optimizerDuck.Common.Helpers;
using optimizerDuck.Services.Configuration;
using optimizerDuck.Services.UI;
using Wpf.Ui;
using Wpf.Ui.Controls;
using CleanupItem = optimizerDuck.Domain.Optimizations.Models.Cleanup.CleanupItem;

namespace optimizerDuck.UI.ViewModels.Pages;

public partial class DiskCleanupViewModel(
    DiskCleanupService diskCleanupService,
    ISnackbarService snackbarService,
    ILogger<DiskCleanupViewModel> logger
) : ViewModel
{
    [ObservableProperty]
    private ObservableCollection<CleanupItem> _cleanupItems = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasData))]
    private bool _isLoading;

    [ObservableProperty]
    private bool _isScanning;

    private List<CleanupItem> _originalOrder = [];

    [ObservableProperty]
    private int _selectedSortByIndex; // 0=Size, 1=Name, 2=Path

    public bool HasData => CleanupItems.Count > 0 && !IsLoading;
    public bool IsAllScanned => CleanupItems.Count > 0 && CleanupItems.All(i => i.IsScanned);
    public string TotalSizeFormatted => CleanupItem.FormatBytes(CleanupItems.Sum(i => i.SizeBytes));

    partial void OnSelectedSortByIndexChanged(int value)
    {
        ApplySort();
    }

    protected override Task InitializeOnceAsync()
    {
        IsLoading = true;
        try
        {
            var items = DiskCleanupService.GetCleanupItems();
            CleanupItems = new ObservableCollection<CleanupItem>(items.ToArray());
            _originalOrder = [.. items];
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to load cleanup items");
        }
        finally
        {
            IsLoading = false;
            UpdateProperties();
        }
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public override async Task OnNavigatedToAsync()
    {
        await base.OnNavigatedToAsync();

        if (!IsAllScanned && !IsScanning)
            await ScanAsync();

        ApplySort();

        UpdateProperties();
    }

    [RelayCommand]
    private async Task ScanAsync()
    {
        if (IsScanning)
            return;

        IsScanning = true;
        try
        {
            await diskCleanupService.ScanAllAsync(CleanupItems);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to scan cleanup items");
        }
        finally
        {
            IsScanning = false;
            UpdateProperties();
            ApplySort();
        }
    }

    [RelayCommand]
    private async Task RefreshItemAsync(CleanupItem? item)
    {
        if (item is null || IsScanning || item.IsScanning)
            return;

        await diskCleanupService.ScanAsync(item);
        UpdateProperties();
        ApplySort();
    }

    [RelayCommand]
    private void OpenStorageSettings()
    {
        try
        {
            WindowsSettings.Open(WindowsSettings.Storage);
        }
        catch (Exception ex)
        {
            ShowOpenError(ex, WindowsSettings.Storage);
        }
    }

    [RelayCommand]
    private void OpenFolder(CleanupItem item)
    {
        if (item?.CanOpenFolder != true)
            return;

        try
        {
            Process.Start(new ProcessStartInfo { FileName = item.Path, UseShellExecute = true });
            logger.LogInformation("Opened folder: {Path}", item.Path);
        }
        catch (Exception ex)
        {
            ShowOpenError(ex, item.Path);
        }
    }

    private void ShowOpenError(Exception ex, string target)
    {
        logger.LogError(ex, "Failed to open {Target}", target);
        snackbarService.Show(
            Loc.Instance["Snackbar.OpenFailed.Title"],
            Loc.Instance["Snackbar.OpenFailed.Message"],
            ControlAppearance.Danger,
            new SymbolIcon { Symbol = SymbolRegular.ErrorCircle24, Filled = true },
            TimeSpan.FromSeconds(3)
        );
    }

    private void ApplySort()
    {
        var sorted = SelectedSortByIndex switch
        {
            0 => CleanupItems.OrderByDescending(i => i.SizeBytes).ToList(),
            1 => CleanupItems.OrderBy(i => i.Name).ToList(),
            2 => CleanupItems.OrderBy(i => i.Path).ToList(),
            _ => _originalOrder.ToList(),
        };

        for (var i = 0; i < sorted.Count; i++)
        {
            var currentIndex = CleanupItems.IndexOf(sorted[i]);
            if (currentIndex != i)
                CleanupItems.Move(currentIndex, i);
        }
    }

    private void UpdateProperties()
    {
        OnPropertyChanged(nameof(HasData));
        OnPropertyChanged(nameof(IsAllScanned));
        OnPropertyChanged(nameof(TotalSizeFormatted));
    }
}
