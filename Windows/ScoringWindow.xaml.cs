using AztPanel.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AztPanel.Windows;

public partial class ScoringWindow : Window
{
    private readonly MainViewModel _viewModel;

    public ScoringWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = viewModel;
    }

    private void GoToFightInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && sender is TextBox textBox)
        {
            if (int.TryParse(textBox.Text, out var fightNumber))
            {
                _viewModel.GoToFight(fightNumber);
            }
            textBox.Clear();
            Keyboard.ClearFocus();
        }
    }

    private void TimeLimitInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            SetTimeLimit();
        }
    }

    private void SetTimeLimit_Click(object sender, RoutedEventArgs e)
    {
        SetTimeLimit();
    }

    private void SetTimeLimit()
    {
        if (int.TryParse(MinutesInput.Text, out var minutes) &&
            int.TryParse(SecondsInput.Text, out var seconds))
        {
            var timeLimit = TimeSpan.FromMinutes(minutes).Add(TimeSpan.FromSeconds(seconds));
            _viewModel.SetTimeLimit(timeLimit);
        }
    }

    private void RedNameInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && sender is TextBox textBox)
        {
            textBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            Keyboard.ClearFocus();
        }
    }

    private void BlueNameInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && sender is TextBox textBox)
        {
            textBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            Keyboard.ClearFocus();
        }
    }
}