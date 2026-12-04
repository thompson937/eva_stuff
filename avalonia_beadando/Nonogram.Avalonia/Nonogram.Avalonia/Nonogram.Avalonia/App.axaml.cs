using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Nonogram.Avalonia.ViewModels;
using Nonogram.Avalonia.Views;
using System;

namespace Nonogram.Avalonia;

public partial class App : Application
{
    public static Func<Control>? CreateView { get; set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
#if DEBUG
        this.AttachDeveloperTools();
#endif
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var vm = new MainViewModel();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new Window
            {
                Title = "Nonogram",
                Width = 700,
                Height = 750,
                Content = CreateView?.Invoke(),
                DataContext = vm
            };
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleView)
        {
            var view = CreateView?.Invoke();
            if (view != null) view.DataContext = vm;
            singleView.MainView = view;
        }

        base.OnFrameworkInitializationCompleted();
    }
}