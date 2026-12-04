using System;
using Avalonia.Media;
using NonogramModel.Model;

namespace Nonogram.Avalonia.ViewModels
{
    public class CellViewModel : ViewModelBase
    {
        private readonly Action<int, int, CellCategory> _onCellAction;
        private CellCategory _category = CellCategory.EMPTY;
        private bool _isGameOver;

        public int X { get; }
        public int Y { get; }

        public CellCategory Category
        {
            get => _category;
            set
            {
                if (_category != value)
                {
                    _category = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DisplayText));
                    OnPropertyChanged(nameof(IsSelected));
                    OnPropertyChanged(nameof(IsEnabled));
                    SelectCommand.RaseCanExecuteChanged();
                    ExcludeCommand.RaseCanExecuteChanged();
                }
            }
        }

        public bool IsGameOver
        {
            get => _isGameOver;
            set
            {
                if (_isGameOver != value)
                {
                    _isGameOver = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsEnabled));
                    SelectCommand.RaseCanExecuteChanged();
                    ExcludeCommand.RaseCanExecuteChanged();
                }
            }
        }

        public string DisplayText => Category is CellCategory.EXCLUSION or CellCategory.PERMANENT_EXCLUSION
            ? "X"
            : " ";

        public bool IsSelected => Category == CellCategory.SELECTION;

        public bool IsEnabled => !IsGameOver &&
                                 Category != CellCategory.SELECTION &&
                                 Category != CellCategory.PERMANENT_EXCLUSION;

        public DelegateCommand SelectCommand { get; }
        public DelegateCommand ExcludeCommand { get; }

        public CellViewModel(int x, int y, Action<int, int, CellCategory> onCellAction)
        {
            X = x;
            Y = y;
            _onCellAction = onCellAction ?? throw new ArgumentNullException(nameof(onCellAction));

            SelectCommand = new DelegateCommand(_ => _onCellAction(X, Y, CellCategory.SELECTION), _ => IsEnabled);
            ExcludeCommand = new DelegateCommand(_ => _onCellAction(X, Y, CellCategory.EXCLUSION), _ => IsEnabled);
        }
    }

    public class HintViewModel : ViewModelBase
    {
        private string _text = string.Empty;
        private bool _isCleared;

        public string Text
        {
            get => _text;
            set
            {
                if (_text != value)
                {
                    _text = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsCleared
        {
            get => _isCleared;
            set
            {
                if (_isCleared != value)
                {
                    _isCleared = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}