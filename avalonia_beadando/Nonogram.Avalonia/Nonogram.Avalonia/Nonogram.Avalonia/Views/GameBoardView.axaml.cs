using Avalonia.Controls;
using Avalonia.Input;
using Nonogram.Avalonia.ViewModels;

namespace Nonogram.Avalonia.Views
{
    public partial class GameBoardView : UserControl
    {
        public GameBoardView()
        {
            InitializeComponent();
        }

        private void OnCellPointerPressed(object? sender, PointerPressedEventArgs e)
        {
            e.Pointer.Capture(null);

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
            {
                cell.SelectCommand.Execute(null);
            }
            else if (props.IsRightButtonPressed && cell.ExcludeCommand.CanExecute(null))
            {
                cell.ExcludeCommand.Execute(null);
            }
        }
    }
}