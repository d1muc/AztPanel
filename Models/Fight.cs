using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AztPanel.Models;

public sealed class Participant : INotifyPropertyChanged
{
    private string _name = "";
    private int _score;
    private TimeSpan _timeLimit;

    public string Name
    {
        get => _name;
        set
        {
            if (_name != value)
            {
                _name = value;
                OnPropertyChanged();
            }
        }
    }

    public int Score
    {
        get => _score;
        set
        {
            if (_score != value)
            {
                _score = value;
                OnPropertyChanged();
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
                OnPropertyChanged();
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public sealed class Fight : INotifyPropertyChanged
{
    private int _number;
    private Participant _red = new();
    private Participant _blue = new();

    public int Number
    {
        get => _number;
        set
        {
            if (_number != value)
            {
                _number = value;
                OnPropertyChanged();
            }
        }
    }

    public Participant Red
    {
        get => _red;
        set
        {
            if (_red != value)
            {
                _red = value;
                OnPropertyChanged();
            }
        }
    }

    public Participant Blue
    {
        get => _blue;
        set
        {
            if (_blue != value)
            {
                _blue = value;
                OnPropertyChanged();
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}