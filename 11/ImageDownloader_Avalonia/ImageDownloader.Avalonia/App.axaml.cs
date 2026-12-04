using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using System;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using ELTE.ImageDownloader.Avalonia.ViewModels;
using ELTE.ImageDownloader.Avalonia.Views;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;

namespace ELTE.ImageDownloader.Avalonia;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
#if DEBUG
        this.AttachDeveloperTools();
#endif
    }

    private Control? _currentView;
    public TopLevel? Toplevel
    {
        get
        {
            return ApplicationLifetime switch
            {
                IClassicDesktopStyleApplicationLifetime desktop => TopLevel.GetTopLevel(desktop.MainWindow),
                _ => TopLevel.GetTopLevel(_currentView)
            };
        }
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var mainViewModel = new MainViewModel();
        mainViewModel.ImageSelected += ImageSelected;
        mainViewModel.ErrorOccured += OnErrorOccured;

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = mainViewModel
            };
        }
        else if (ApplicationLifetime is IActivityApplicationLifetime or ISingleViewApplicationLifetime)
        {
            SetMainView(() => 
            {
                _currentView = new MainView 
                {
                    DataContext = mainViewModel
                };
                return _currentView;
            });
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void ImageSelected(object? sender, Bitmap e)
    {
        ImageViewModel viewModel = new ImageViewModel(e);
        viewModel.SaveImage += SaveImage;

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            ImageWindow window = new ImageWindow()
            {
                DataContext = viewModel
            };

            window.Show(desktop.MainWindow!);
        }
        else if (Toplevel is { } tl)
        {
            var mainView = _currentView;
            viewModel.Close += (sender, e) =>
            {
                Toplevel.Content = mainView;
                _currentView = mainView;
            };

            _currentView = new ImageView
            {
                DataContext = viewModel
            };

            Toplevel.Content = _currentView;
        }
    }

    private async void SaveImage(object? sender, Bitmap e)
    {
        if (Toplevel == null) return;

        var file = await Toplevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions()
        {
            Title="Save image",
            SuggestedFileName = "download.png",
            FileTypeChoices = new[] {FilePickerFileTypes.ImagePng, FilePickerFileTypes.ImageJpg}
        });

        if (file != null)
        {
            await using var fileStream = await file.OpenWriteAsync();
            if (file.Name.EndsWith(".jpg"))
            {
                e.Save(fileStream, JpegBitmapEncoderOptions.Default);
            }
            else
            {
                e.Save(fileStream, PngBitmapEncoderOptions.Default);
            }
        }
    }

    private async void OnErrorOccured(object? sender, string e)
    {
        await MessageBoxManager.GetMessageBoxStandard("Image Downloader", e, ButtonEnum.Ok, Icon.Error).ShowAsync();
    }

    /// <summary>
    /// Beállítja a fő nézetet mobil környezetben.
    /// Androidon (IActivityApplicationLifetime) a rendszer minden Activity indításakor új nézetet kér,
    /// iOS / böngésző esetén (ISingleViewApplicationLifetime) egyetlen példány kerül beállításra.
    /// </summary>
    private void SetMainView(Func<Control> viewFactory)
    {
        if (ApplicationLifetime is IActivityApplicationLifetime activityLifetime)
            activityLifetime.MainViewFactory = viewFactory;
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
            singleViewPlatform.MainView = viewFactory();
    }
}
