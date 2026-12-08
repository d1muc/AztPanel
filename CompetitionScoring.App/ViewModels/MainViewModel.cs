using AztPanel.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace AztPanel.ViewModels;

public sealed class MainViewModel : INotifyPropertyChanged
{
    private readonly ScoreService _scoreService;
    private readonly TimerService _timerService;

    public MainViewModel(ScoreService scoreService, TimerService timerService)
    {
        _scoreService = scoreService;
        _timerService = timerService;

        _scoreService.PropertyChanged += (_, _) => OnPropertyChanged(nameof(RedScore));
        _scoreService.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(ScoreService.RedScore) || e.PropertyName == nameof(ScoreService.BlueScore))
                OnPropertyChanged(nameof(BlueScore));
        };
        _timerService.PropertyChanged += (_, _) => OnPropertyChanged(nameof(TimerDisplay));

        AddRedCommand = new RelayCommand<int>(AddRed);
        AddBlueCommand = new RelayCommand<int>(AddBlue);
        StartTimerCommand = new RelayCommand(StartTimer);
        StopTimerCommand = new RelayCommand(StopTimer);
        ResetTimerCommand = new RelayCommand(ResetTimer);
        ResetAllCommand = new RelayCommand(ResetAll);
    }

    public int RedScore => _scoreService.RedScore;
    public int BlueScore => _scoreService.BlueScore;
    public string TimerDisplay => _timerService.ElapsedDisplay;

    public ICommand AddRedCommand { get; }
    public ICommand AddBlueCommand { get; }
    public ICommand StartTimerCommand { get; }
    public ICommand StopTimerCommand { get; }
    public ICommand ResetTimerCommand { get; }
    public ICommand ResetAllCommand { get; }

    public void AddRed(int points) => _scoreService.AddRed(points);
    public void AddBlue(int points) => _scoreService.AddBlue(points);

    public void StartTimer() => _timerService.Start();
    public void StopTimer() => _timerService.Stop();
    public void ResetTimer() => _timerService.Reset();
    public void ResetScores() => _scoreService.Reset();

    public void ResetAll()
    {
        _scoreService.Reset();
        _timerService.Reset();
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