using AztPanel.Models;
using AztPanel.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace AztPanel.ViewModels;

public sealed class MainViewModel : INotifyPropertyChanged
{
    private readonly ScoreService _scoreService;
    private readonly TimerService _timerService;
    private readonly FightService _fightService;
    private bool _suppressNameSync;

    public MainViewModel(ScoreService scoreService, TimerService timerService, FightService fightService)
    {
        _scoreService = scoreService;
        _timerService = timerService;
        _fightService = fightService;

        _scoreService.PropertyChanged += (_, _) => OnPropertyChanged(nameof(RedScore));
        _scoreService.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(ScoreService.RedScore) || e.PropertyName == nameof(ScoreService.BlueScore))
                OnPropertyChanged(nameof(BlueScore));
            if (!_suppressNameSync && (e.PropertyName == nameof(ScoreService.RedName) || e.PropertyName == nameof(ScoreService.BlueName)))
                SyncNamesToCurrentFight();
            if (e.PropertyName == nameof(ScoreService.RedName))
                OnPropertyChanged(nameof(RedName));
            if (e.PropertyName == nameof(ScoreService.BlueName))
                OnPropertyChanged(nameof(BlueName));
        };
        _timerService.PropertyChanged += (_, _) => OnPropertyChanged(nameof(TimerDisplay));
        _fightService.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(FightService.CurrentIndex) ||
                e.PropertyName == nameof(FightService.CurrentFight) ||
                e.PropertyName == nameof(FightService.CanGoPrevious) ||
                e.PropertyName == nameof(FightService.CanGoNext))
            {
                OnPropertyChanged(nameof(CurrentFightNumber));
                OnPropertyChanged(nameof(CanGoPrevious));
                OnPropertyChanged(nameof(CanGoNext));
                OnPropertyChanged(nameof(FightCount));
                SyncFromCurrentFight();
            }
        };

        AddRedCommand = new RelayCommand<int>(AddRed);
        AddBlueCommand = new RelayCommand<int>(AddBlue);
        StartTimerCommand = new RelayCommand(StartTimer);
        StopTimerCommand = new RelayCommand(StopTimer);
        ResetTimerCommand = new RelayCommand(ResetTimer);
        ResetScoresCommand = new RelayCommand(ResetScores);
        ResetAllCommand = new RelayCommand(ResetAll);
        PreviousFightCommand = new RelayCommand(PreviousFight, () => CanGoPrevious);
        NextFightCommand = new RelayCommand(NextFight, () => CanGoNext);
        GoToFightCommand = new RelayCommand<int>(GoToFight);
        NewFightCommand = new RelayCommand(NewFight);
        DeleteFightCommand = new RelayCommand(DeleteFight, () => _fightService.Fights.Count > 1);
        SetTimeLimitCommand = new RelayCommand(SetTimeLimitFromInput);

        SyncFromCurrentFight();
    }

    public int RedScore => _scoreService.RedScore;
    public int BlueScore => _scoreService.BlueScore;
    public string TimerDisplay => _timerService.RemainingDisplay;

    public string RedName
    {
        get => _scoreService.RedName;
        set => _scoreService.RedName = value;
    }

    public string BlueName
    {
        get => _scoreService.BlueName;
        set => _scoreService.BlueName = value;
    }
    public int CurrentFightNumber => _fightService.CurrentFight?.Number ?? 0;
    public int FightCount => _fightService.Fights.Count;
    public bool CanGoPrevious => _fightService.CanGoPrevious;
    public bool CanGoNext => _fightService.CanGoNext;

    public ICommand AddRedCommand { get; }
    public ICommand AddBlueCommand { get; }
    public ICommand StartTimerCommand { get; }
    public ICommand StopTimerCommand { get; }
    public ICommand ResetTimerCommand { get; }
    public ICommand ResetScoresCommand { get; }
    public ICommand ResetAllCommand { get; }
    public ICommand PreviousFightCommand { get; }
    public ICommand NextFightCommand { get; }
    public ICommand GoToFightCommand { get; }
    public ICommand NewFightCommand { get; }
    public ICommand DeleteFightCommand { get; }
    public ICommand SetTimeLimitCommand { get; }

    public void AddRed(int points) => _scoreService.AddRed(points);
    public void AddBlue(int points) => _scoreService.AddBlue(points);

    public void StartTimer() => _timerService.Start();
    public void StopTimer() => _timerService.Stop();
    public void ResetTimer() => _timerService.Reset();

    public void ResetScores()
    {
        _scoreService.Reset();
        SyncToCurrentFight();
    }

    public void ResetAll()
    {
        _scoreService.Reset();
        _timerService.Reset();
        SyncToCurrentFight();
    }

    public void PreviousFight()
    {
        SyncToCurrentFight();
        _fightService.GoToPrevious();
    }

    public void NextFight()
    {
        SyncToCurrentFight();
        _fightService.GoToNext();
    }

    public void GoToFight(int fightNumber)
    {
        SyncToCurrentFight();
        _fightService.GoToFight(fightNumber);
    }

    public void NewFight()
    {
        SyncToCurrentFight();
        _fightService.CreateNewFight();
    }

    public void DeleteFight()
    {
        var currentIndex = _fightService.CurrentIndex;
        if (currentIndex >= 0 && _fightService.Fights.Count > 1)
        {
            _fightService.RemoveFight(currentIndex);
        }
    }

    public void SetTimeLimitFromInput()
    {
        // This is called from UI click handler which parses the input
    }

    internal void SetTimeLimit(TimeSpan timeLimit)
    {
        _timerService.SetTimeLimit(timeLimit);
        SyncToCurrentFight();
    }

    private void SyncFromCurrentFight()
    {
        var fight = _fightService.CurrentFight;
        if (fight != null)
        {
            _suppressNameSync = true;
            _scoreService.RedName = fight.Red.Name;
            _scoreService.BlueName = fight.Blue.Name;
            _suppressNameSync = false;
            _scoreService.SetRedScore(fight.Red.Score);
            _scoreService.SetBlueScore(fight.Blue.Score);
            _timerService.SetTimeLimit(fight.Red.TimeLimit);
        }
    }

    private void SyncToCurrentFight()
    {
        var fight = _fightService.CurrentFight;
        if (fight != null)
        {
            fight.Red.Name = _scoreService.RedName;
            fight.Blue.Name = _scoreService.BlueName;
            fight.Red.Score = _scoreService.RedScore;
            fight.Blue.Score = _scoreService.BlueScore;
            fight.Red.TimeLimit = _timerService.TimeLimit;
        }
    }

    private void SyncNamesToCurrentFight()
    {
        var fight = _fightService.CurrentFight;
        if (fight != null)
        {
            fight.Red.Name = _scoreService.RedName;
            fight.Blue.Name = _scoreService.BlueName;
            _fightService.Save();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

internal sealed class RelayCommand : ICommand
{
    private readonly Action _execute;
    private readonly Func<bool>? _canExecute;

    public RelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

    public void Execute(object? parameter) => _execute();

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }
}

internal sealed class RelayCommand<T> : ICommand
{
    private readonly Action<T> _execute;
    private readonly Func<T, bool>? _canExecute;

    public RelayCommand(Action<T> execute, Func<T, bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public bool CanExecute(object? parameter)
    {
        if (parameter is T value)
            return _canExecute?.Invoke(value) ?? true;
        if (parameter is string s && typeof(T) == typeof(int) && int.TryParse(s, out var intVal))
            return _canExecute?.Invoke((T)(object)intVal) ?? true;
        return false;
    }

    public void Execute(object? parameter)
    {
        if (parameter is T value)
        {
            _execute(value);
            return;
        }
        if (parameter is string s && typeof(T) == typeof(int) && int.TryParse(s, out var intVal))
        {
            _execute((T)(object)intVal);
        }
    }

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }
}