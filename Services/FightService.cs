using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using AztPanel.Models;

namespace AztPanel.Services;

public sealed class FightService : INotifyPropertyChanged, IDisposable
{
    private readonly string _dataFilePath;
    private readonly ObservableCollection<Fight> _fights = [];
    private int _currentIndex = -1;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new TimeSpanConverter() }
    };

    public ObservableCollection<Fight> Fights => _fights;

    public int CurrentIndex
    {
        get => _currentIndex;
        private set
        {
            if (_currentIndex != value)
            {
                _currentIndex = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CurrentFight));
                OnPropertyChanged(nameof(CanGoPrevious));
                OnPropertyChanged(nameof(CanGoNext));
            }
        }
    }

    public Fight? CurrentFight => _currentIndex >= 0 && _currentIndex < _fights.Count ? _fights[_currentIndex] : null;

    public bool CanGoPrevious => _currentIndex > 0;
    public bool CanGoNext => _currentIndex >= 0 && _currentIndex < _fights.Count - 1;

    public FightService()
    {
        var exeDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? "";
        var dataDir = Path.Combine(exeDir, "Data");
        Directory.CreateDirectory(dataDir);
        _dataFilePath = Path.Combine(dataDir, "fights.json");

        LoadFights();
    }

    public void AddFight(Fight fight)
    {
        _fights.Add(fight);
        if (_currentIndex == -1)
            CurrentIndex = 0;
        SaveFights();
    }

    public void RemoveFight(int index)
    {
        if (index >= 0 && index < _fights.Count)
        {
            _fights.RemoveAt(index);
            if (_currentIndex >= _fights.Count)
                CurrentIndex = _fights.Count - 1;
            SaveFights();
        }
    }

    public void GoToPrevious()
    {
        if (CanGoPrevious)
            CurrentIndex--;
    }

    public void GoToNext()
    {
        if (CanGoNext)
            CurrentIndex++;
    }

    public void GoToFight(int fightNumber)
    {
        var index = _fights.ToList().FindIndex(f => f.Number == fightNumber);
        if (index >= 0)
            CurrentIndex = index;
    }

    public Fight CreateNewFight()
    {
        var nextNumber = _fights.Count > 0 ? _fights.Max(f => f.Number) + 1 : 1;
        var fight = new Fight
        {
            Number = nextNumber,
            Red = new Participant { Name = "Red", TimeLimit = TimeSpan.FromMinutes(3) },
            Blue = new Participant { Name = "Blue", TimeLimit = TimeSpan.FromMinutes(3) }
        };
        AddFight(fight);
        return fight;
    }

    private void LoadFights()
    {
        if (File.Exists(_dataFilePath))
        {
            try
            {
                var json = File.ReadAllText(_dataFilePath);
                var fights = JsonSerializer.Deserialize<List<Fight>>(json, _jsonOptions);
                if (fights != null)
                {
                    foreach (var fight in fights)
                        _fights.Add(fight);
                    if (_fights.Count > 0)
                        CurrentIndex = 0;
                }
            }
            catch
            {
                _fights.Clear();
                _currentIndex = -1;
            }
        }
        else
        {
            CreateNewFight();
        }
    }

    private void SaveFights()
    {
        try
        {
            var json = JsonSerializer.Serialize(_fights.ToList(), _jsonOptions);
            File.WriteAllText(_dataFilePath, json);
        }
        catch
        {
            // Ignore save errors
        }
    }

    public void Save()
    {
        SaveFights();
    }

    public void Dispose()
    {
        SaveFights();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    private sealed class TimeSpanConverter : JsonConverter<TimeSpan>
    {
        public override TimeSpan Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var str = reader.GetString();
            return TimeSpan.TryParse(str, out var ts) ? ts : TimeSpan.Zero;
        }

        public override void Write(Utf8JsonWriter writer, TimeSpan value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString(@"hh\:mm\:ss"));
        }
    }
}