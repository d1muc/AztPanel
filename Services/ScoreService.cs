using System.ComponentModel;

namespace AztPanel.Services;

public sealed class ScoreService : INotifyPropertyChanged
{
    private int _redScore;
    private int _blueScore;
    private string _redName = "Player 1";
    private string _blueName = "Player 2";

    public int RedScore
    {
        get => _redScore;
        private set
        {
            if (_redScore != value)
            {
                _redScore = value;
                OnPropertyChanged(nameof(RedScore));
            }
        }
    }

    public int BlueScore
    {
        get => _blueScore;
        private set
        {
            if (_blueScore != value)
            {
                _blueScore = value;
                OnPropertyChanged(nameof(BlueScore));
            }
        }
    }

    public string RedName
    {
        get => _redName;
        set
        {
            if (_redName != value)
            {
                _redName = value;
                OnPropertyChanged(nameof(RedName));
            }
        }
    }

    public string BlueName
    {
        get => _blueName;
        set
        {
            if (_blueName != value)
            {
                _blueName = value;
                OnPropertyChanged(nameof(BlueName));
            }
        }
    }

    public void AddRed(int points) => RedScore += points;
    public void AddBlue(int points) => BlueScore += points;

    public void SetRedScore(int score) => RedScore = score;
    public void SetBlueScore(int score) => BlueScore = score;

    public void Reset()
    {
        RedScore = 0;
        BlueScore = 0;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(string propertyName)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}