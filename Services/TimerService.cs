using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AztPanel.Services;

public sealed class TimerService : INotifyPropertyChanged, IDisposable
{
    private readonly System.Timers.Timer _timer;
    private TimeSpan _remaining;
    private TimeSpan _timeLimit;
    private bool _isRunning;

    public TimeSpan Remaining
    {
        get => _remaining;
        private set
        {
            if (_remaining != value)
            {
                _remaining = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(RemainingDisplay));
                OnPropertyChanged(nameof(Progress));
            }
        }
    }

    public TimeSpan TimeLimit
    {
        get => _timeLimit;
        set
        {
            if (_timeLimit != value)
            {
                _timeLimit = value;
                if (!IsRunning)
                {
                    Remaining = value;
                }
                OnPropertyChanged();
                OnPropertyChanged(nameof(Progress));
            }
        }
    }

    public string RemainingDisplay => _remaining.ToString(@"mm\:ss\.ff");

    public double Progress => _timeLimit > TimeSpan.Zero
        ? 1.0 - (_remaining.TotalSeconds / _timeLimit.TotalSeconds)
        : 0.0;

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
        _timeLimit = TimeSpan.FromMinutes(3);
        _remaining = _timeLimit;
    }

    public void Start()
    {
        if (!IsRunning && Remaining > TimeSpan.Zero)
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
        Remaining = TimeLimit;
    }

    public void SetTimeLimit(TimeSpan timeLimit)
    {
        TimeLimit = timeLimit;
    }

    private void OnTimerElapsed(object? sender, System.Timers.ElapsedEventArgs e)
    {
        var newRemaining = Remaining - TimeSpan.FromMilliseconds(10);
        if (newRemaining <= TimeSpan.Zero)
        {
            Remaining = TimeSpan.Zero;
            Stop();
        }
        else
        {
            Remaining = newRemaining;
        }
    }

    public void Dispose()
    {
        _timer.Dispose();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}