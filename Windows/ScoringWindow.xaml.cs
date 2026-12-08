using AztPanel.ViewModels;
using System.Windows;

namespace AztPanel.Windows;

public partial class ScoringWindow : Window
{
    public ScoringWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}