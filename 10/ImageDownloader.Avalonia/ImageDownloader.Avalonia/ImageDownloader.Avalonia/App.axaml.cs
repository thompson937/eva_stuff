using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using ImageDownloader.Avalonia.ViewModels;
using ImageDownloader.Avalonia.Views;
using MsBox.Avalonia;
using System;

namespace ImageDownloader.Avalonia;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
#if DEBUG
        this.AttachDeveloperTools();
#endif
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var mainViewModel = new MainViewModel();
        mainViewModel.ErrorOccured += OnErrorOccured;

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = mainViewModel
            };
        }
        else if (ApplicationLifetime is IActivityApplicationLifetime singleViewFactoryApplicationLifetime)
        {
            SetMainView(() => new MainView{ DataContext = mainViewModel });
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            SetMainView(() => new MainView{ DataContext = mainViewModel });
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void SetMainView(Func<Control> value)
    {
        if (ApplicationLifetime is IActivityApplicationLifetime activityApplicationLifetime)
        {
            activityApplicationLifetime.MainViewFactory = value;
        }

        if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            singleViewPlatform.MainView = value();
        }
    }

    private async void OnErrorOccured(object? sender, string e)
    {
        await MessageBoxManager.GetMessageBoxStandard("Image Downloader", e, MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error).ShowAsync();
    }

}