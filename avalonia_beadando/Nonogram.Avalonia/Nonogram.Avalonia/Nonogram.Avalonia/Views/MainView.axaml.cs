using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Platform.Storage;
using Nonogram.Avalonia.ViewModels;

namespace Nonogram.Avalonia.Views
{
    public partial class MainView : UserControl
    {
        public MainView()
        {
            InitializeComponent();
            DataContextChanged += OnDataContextChanged;
        }

        private void OnDataContextChanged(object? sender, EventArgs e)
        {
            if (DataContext is MainViewModel vm)
            {
                vm.LoadGameRequested += OnLoadGameRequested;
                vm.SaveGameRequested += OnSaveGameRequested;
                vm.MessageRequested += OnMessageRequested;
                vm.ExitRequested += OnExitRequested;
            }
        }

        private async void OnLoadGameRequested(object? sender, EventArgs e)
        {
            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel == null || DataContext is not MainViewModel vm) return;

            var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Open Nonogram Save",
                AllowMultiple = false,
                FileTypeFilter = new[]
                {
                    new FilePickerFileType("Nonogram Save Files") { Patterns = new[] { "*.ngm" } }
                }
            });

            if (files.Count >= 1 && files[0].TryGetLocalPath() is string path)
            {
                vm.LoadGameFromFile(path);
            }
        }

        private async void OnSaveGameRequested(object? sender, EventArgs e)
        {
            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel == null || DataContext is not MainViewModel vm) return;

            var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Save Nonogram Game",
                SuggestedFileName = "new_save.ngm",
                DefaultExtension = "ngm",
                FileTypeChoices = new[]
                {
                    new FilePickerFileType("Nonogram Save Files") { Patterns = new[] { "*.ngm" } }
                }
            });

            if (file?.TryGetLocalPath() is string path)
            {
                vm.SaveGameToFile(path);
            }
        }

        private async void OnMessageRequested(object? sender, (string Title, string Message) args)
        {
            if (TopLevel.GetTopLevel(this) is not Window owner) return;

            var dialog = new Window
            {
                Title = args.Title,
                Width = 300,
                Height = 140,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                CanResize = false
            };

            var okButton = new Button
            {
                Content = "OK",
                HorizontalAlignment = HorizontalAlignment.Center,
                Width = 80
            };
            okButton.Click += (_, _) => dialog.Close();

            dialog.Content = new StackPanel
            {
                Margin = new global::Avalonia.Thickness(16),
                Spacing = 16,
                VerticalAlignment = VerticalAlignment.Center,
                Children =
                {
                    new TextBlock { Text = args.Message, HorizontalAlignment = HorizontalAlignment.Center, TextWrapping = global::Avalonia.Media.TextWrapping.Wrap },
                    okButton
                }
            };

            await dialog.ShowDialog(owner);
        }

        private void OnExitRequested(object? sender, EventArgs e)
        {
            if (TopLevel.GetTopLevel(this) is Window window)
            {
                window.Close();
            }
        }

        private void OnCellPointerPressed(object? sender, PointerPressedEventArgs e)
        {
            HandleCellPointer(sender, e.GetCurrentPoint(this).Properties);
        }

        private void OnCellPointerEntered(object? sender, PointerEventArgs e)
        {
            HandleCellPointer(sender, e.GetCurrentPoint(this).Properties);
        }

        private static void HandleCellPointer(object? sender, PointerPointProperties props)
        {
            if (sender is not Control { DataContext: CellViewModel cell } || !cell.IsEnabled)
                return;

            if (props.IsLeftButtonPressed && cell.SelectCommand.CanExecute(null))
                cell.SelectCommand.Execute(null);
            else if (props.IsRightButtonPressed && cell.ExcludeCommand.CanExecute(null))
                cell.ExcludeCommand.Execute(null);
        }
    }
}