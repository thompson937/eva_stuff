using System;
using System.Collections.ObjectModel;
using System.IO;
using Avalonia.Threading;
using NonogramModel.Model;
using NonogramModel.Persistence;

namespace Nonogram.Avalonia.ViewModels
{
    public class MainViewModel : ViewModelBase, IDisposable
    {
        private readonly DispatcherTimer _gameTimer;
        private INonogram? _nonogramModel;
        private NonogramFileData? _data;

        private int _boardSize;
        private string _lives = "3";
        private string _formattedTime = "00:00";
        private bool _isPaused;
        private bool _isGameActive;

        public event EventHandler? LoadGameRequested;
        public event EventHandler? SaveGameRequested;
        public event EventHandler? ExitRequested;
        public event EventHandler<(string Title, string Message)>? MessageRequested;

        public ObservableCollection<CellViewModel> Cells { get; } = new();
        public ObservableCollection<HintViewModel> RowHints { get; } = new();
        public ObservableCollection<HintViewModel> ColumnHints { get; } = new();

        public int BoardSize
        {
            get => _boardSize;
            set
            {
                if (_boardSize != value)
                {
                    _boardSize = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Lives
        {
            get => "Lives: " + _lives;
            set
            {
                if (_lives != value)
                {
                    _lives = value;
                    OnPropertyChanged();
                }
            }
        }

        public string FormattedTime
        {
            get => "Time: " + _formattedTime;
            set
            {
                if (_formattedTime != value)
                {
                    _formattedTime = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsPaused
        {
            get => _isPaused;
            set
            {
                if (_isPaused != value)
                {
                    _isPaused = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(PlayPauseButtonText));
                }
            }
        }

        public bool IsGameActive
        {
            get => _isGameActive;
            set
            {
                if (_isGameActive != value)
                {
                    _isGameActive = value;
                    OnPropertyChanged();
                    SaveGameCommand.RaseCanExecuteChanged();
                    TogglePauseCommand.RaseCanExecuteChanged();
                }
            }
        }

        public string PlayPauseButtonText => IsPaused ? "Play" : "Pause";

        public DelegateCommand LoadGameCommand { get; }
        public DelegateCommand SaveGameCommand { get; }
        public DelegateCommand NewGamePredefinedCommand { get; }
        public DelegateCommand NewGameRandomCommand { get; }
        public DelegateCommand TogglePauseCommand { get; }
        public DelegateCommand ExitCommand { get; }

        public MainViewModel()
        {
            _gameTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _gameTimer.Tick += OnGameTimerTick;

            LoadGameCommand = new DelegateCommand(_ => LoadGameRequested?.Invoke(this, EventArgs.Empty));
            SaveGameCommand = new DelegateCommand(_ => SaveGameRequested?.Invoke(this, EventArgs.Empty), _ => IsGameActive);
            NewGamePredefinedCommand = new DelegateCommand(NewGamePredefined);
            NewGameRandomCommand = new DelegateCommand(NewGameRandom);
            TogglePauseCommand = new DelegateCommand(TogglePause, _ => IsGameActive);
            ExitCommand = new DelegateCommand(_ => ExitRequested?.Invoke(this, EventArgs.Empty));
        }

        #region Public File Operations (Called by View after StorageProvider dialog)

        public void LoadGameFromFile(string filePath)
        {
            if (Path.GetExtension(filePath) != ".ngm")
            {
                MessageRequested?.Invoke(this, ("Error", "Unsupported file format."));
                return;
            }

            try
            {
                using INonogramFileManager fm = new NonogramFileManager(filePath);
                _data = fm.Load();
                InitialiseGame(_data);
            }
            catch (Exception ex)
            {
                MessageRequested?.Invoke(this, ("Error", $"An error occurred:\n{ex.Message}"));
            }
        }

        public void SaveGameToFile(string filePath)
        {
            if (_nonogramModel == null) return;

            try
            {
                using INonogramFileManager fm = new NonogramFileManager(filePath);
                _nonogramModel.SaveGame(fm);
            }
            catch (Exception ex)
            {
                MessageRequested?.Invoke(this, ("Error", $"An error occurred:\n{ex.Message}"));
            }
        }

        #endregion

        #region Command Handlers

        private void NewGamePredefined(object? parameter)
        {
            if (parameter is not string mapName || string.IsNullOrWhiteSpace(mapName))
                return;

            try
            {
                string path = Path.Combine("Input", $"{mapName}.ngm");
                using INonogramFileManager fm = new NonogramFileManager(path);
                _data = fm.Load();
                InitialiseGame(_data);
            }
            catch (Exception ex)
            {
                MessageRequested?.Invoke(this, ("Error", $"An error occurred:\n{ex.Message}"));
            }
        }

        private void NewGameRandom(object? parameter)
        {
            if (parameter is not string sizeText || !int.TryParse(sizeText, out int boardSize) || boardSize <= 0)
                return;

            int[] randomBoard = new int[boardSize * boardSize];
            for (int i = 0; i < randomBoard.Length; i++)
            {
                randomBoard[i] = Random.Shared.Next(2);
            }

            _data = new NonogramFileData(randomBoard, 3, 0, boardSize);
            InitialiseGame(_data);
        }

        private void TogglePause(object? parameter)
        {
            IsPaused = !IsPaused;
            if (IsPaused)
                _gameTimer.Stop();
            else
                _gameTimer.Start();
        }

        #endregion

        #region Model Setup & Event Handlers

        private void InitialiseGame(NonogramFileData data)
        {
            if (_nonogramModel != null)
            {
                UnsubscribeModelEvents(_nonogramModel);
                _nonogramModel.Dispose();
                _nonogramModel = null;
            }

            _nonogramModel = new NonogramModel.Model.Nonogram(data);
            _nonogramModel.ModelReady += OnModelReady;
            _nonogramModel.CellChanged += OnCellChanged;
            _nonogramModel.LivesSet += OnLivesSet;
            _nonogramModel.LoseCondition += OnGameLost;
            _nonogramModel.WinCondition += OnGameWon;
            _nonogramModel.RowCleared += OnRowCleared;
            _nonogramModel.ColumnCleared += OnColumnCleared;

            _nonogramModel.Initialise();
        }

        private void OnModelReady(object? sender, BoardInitialArgs e)
        {
            _data = e.data;
            BoardSize = _data.BoardSize;
            Lives = _data.Lives.ToString();
            UpdateFormattedTime(_data.ElapsedTime);

            IsPaused = false;
            IsGameActive = true;
            _gameTimer.Start();

            Cells.Clear();
            RowHints.Clear();
            ColumnHints.Clear();

            for (int y = 0; y < _data.BoardSize; y++)
            {
                for (int x = 0; x < _data.BoardSize; x++)
                {
                    int i = y * _data.BoardSize + x;
                    var cell = new CellViewModel(x, y, HandleCellAction);

                    bool selected = (_data.Board[i] & 0b0010) != 0;
                    bool excluded = (_data.Board[i] & 0b0100) != 0;
                    bool incorrect = (_data.Board[i] & 0b1000) != 0;

                    if (excluded) cell.Category = CellCategory.EXCLUSION;
                    if (incorrect) cell.Category = CellCategory.PERMANENT_EXCLUSION;
                    if (selected) cell.Category = CellCategory.SELECTION;

                    Cells.Add(cell);
                }
            }

            for (int y = 0; y < _data.BoardSize; y++)
            {
                RowHints.Add(new HintViewModel { Text = e.rowStrings[y] });
            }

            for (int x = 0; x < _data.BoardSize; x++)
            {
                ColumnHints.Add(new HintViewModel { Text = e.columnStrings[x] });
            }
        }

        private void HandleCellAction(int x, int y, CellCategory category)
        {
            if (!IsGameActive || IsPaused) return;
            _nonogramModel?.SetBoard(x, y, category);
        }

        private void OnCellChanged(object? sender, CellChangeEventArgs e)
        {
            if (_data == null) return;
            int i = e.y * _data.BoardSize + e.x;
            Cells[i].Category = e.category;
        }

        private void OnLivesSet(object? sender, int lives) => Lives = lives.ToString();

        private void OnRowCleared(object? sender, int rowIndex) => RowHints[rowIndex].IsCleared = true;

        private void OnColumnCleared(object? sender, int colIndex) => ColumnHints[colIndex].IsCleared = true;

        private void OnGameLost(object? sender, EventArgs e)
        {
            EndGame();
            MessageRequested?.Invoke(this, ("Game Lost", "You have lost!"));
        }

        private void OnGameWon(object? sender, EventArgs e)
        {
            EndGame();
            MessageRequested?.Invoke(this, ("Game Won", "You've WON!"));
        }

        private void EndGame()
        {
            _gameTimer.Stop();
            IsGameActive = false;
            foreach (var cell in Cells)
            {
                cell.IsGameOver = true;
            }
        }

        private void OnGameTimerTick(object? sender, EventArgs e)
        {
            if (_data == null) return;
            _data.ElapsedTime++;
            UpdateFormattedTime(_data.ElapsedTime);
        }

        private void UpdateFormattedTime(int totalSeconds)
        {
            FormattedTime = $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
        }

        private void UnsubscribeModelEvents(INonogram model)
        {
            model.ModelReady -= OnModelReady;
            model.CellChanged -= OnCellChanged;
            model.LivesSet -= OnLivesSet;
            model.LoseCondition -= OnGameLost;
            model.WinCondition -= OnGameWon;
            model.RowCleared -= OnRowCleared;
            model.ColumnCleared -= OnColumnCleared;
        }

        public void Dispose()
        {
            _gameTimer.Stop();
            if (_nonogramModel != null)
            {
                UnsubscribeModelEvents(_nonogramModel);
                _nonogramModel.Dispose();
            }
        }

        #endregion
    }
}