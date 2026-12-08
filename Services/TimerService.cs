using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AztPanel.Services;

public sealed class TimerService : INotifyPropertyChanged, IDisposable
{
    private readonly System.Timers.Timer _timer;
    private TimeSpan _elapsed;
    private bool _isRunning;

    public TimeSpan Elapsed
    {
        get => _elapsed;
        private set
        {
            if (_elapsed != value)
            {
                _elapsed = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ElapsedDisplay));
            }
        }
    }

    public string ElapsedDisplay => _elapsed.ToString(@"mm\:ss\.ff");

    public bool IsRunning
    {
        get => _isRunning;
        private set
        {
            if (_isRunning != value)
            {
                _isRunning = value;
                OnPropertyChanged();
            }
        }
    }

    public TimerService()
    {
        _timer = new System.Timers.Timer(10);
        _timer.Elapsed += OnTimerElapsed;
        _timer.AutoReset = true;
    }

    public void Start()
    {
        if (!IsRunning)
        {
            IsRunning = true;
            _timer.Start();
        }
    }

    public void Stop()
    {
        if (IsRunning)
        {
            IsRunning = false;
            _timer.Stop();
        }
    }

    public void Reset()
    {
        Stop();
        Elapsed = TimeSpan.Zero;
    }

    private void OnTimerElapsed(object? sender, System.Timers.ElapsedEventArgs e)
    {
        Elapsed = Elapsed.Add(TimeSpan.FromMilliseconds(10));
    }

    public void Dispose()
    {
        _timer.Dispose();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}