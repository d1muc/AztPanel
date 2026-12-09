using AztPanel.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AztPanel.ViewModels;

public sealed class DisplayViewModel : INotifyPropertyChanged
{
    private readonly ScoreService _scoreService;
    private readonly TimerService _timerService;

    public DisplayViewModel(ScoreService scoreService, TimerService timerService)
    {
        _scoreService = scoreService;
        _timerService = timerService;

        _scoreService.PropertyChanged += (_, _) => OnPropertyChanged(nameof(RedScore));
        _scoreService.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(ScoreService.RedScore) || e.PropertyName == nameof(ScoreService.BlueScore))
                OnPropertyChanged(nameof(BlueScore));
        };
        _scoreService.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(ScoreService.RedName) || e.PropertyName == nameof(ScoreService.BlueName))
                OnPropertyChanged(e.PropertyName!);
        };
        _timerService.PropertyChanged += (_, _) => OnPropertyChanged(nameof(TimerDisplay));
    }

    public int RedScore => _scoreService.RedScore;
    public int BlueScore => _scoreService.BlueScore;
    public string RedName => _scoreService.RedName;
    public string BlueName => _scoreService.BlueName;
    public string TimerDisplay => _timerService.RemainingDisplay;

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}