using AztPanel.Services;
using AztPanel.ViewModels;
using AztPanel.Windows;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace AztPanel;

public partial class App : Application
{
    private readonly IServiceProvider _serviceProvider;
    private ScoringWindow? _scoringWindow;
    private DisplayWindow? _displayWindow;

    public App()
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        _serviceProvider = services.BuildServiceProvider();
    }

    private void ConfigureServices(ServiceCollection services)
    {
        services.AddSingleton<ScoreService>();
        services.AddSingleton<TimerService>();
        services.AddSingleton<FightService>();
        services.AddSingleton<MainViewModel>();
        services.AddSingleton<DisplayViewModel>();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var mainViewModel = _serviceProvider.GetRequiredService<MainViewModel>();
        var displayViewModel = _serviceProvider.GetRequiredService<DisplayViewModel>();

        _scoringWindow = new ScoringWindow(mainViewModel);
        _displayWindow = new DisplayWindow(displayViewModel);

        _scoringWindow.Show();
        _displayWindow.Show();

        _scoringWindow.Loaded += (_, _) =>
        {
            _scoringWindow!.Left = 50;
            _scoringWindow.Top = 50;

            if (_displayWindow != null)
            {
                _displayWindow.Left = _scoringWindow.Left + _scoringWindow.Width + 50;
                _displayWindow.Top = 50;
            }
        };

        _scoringWindow.Closed += (_, _) => Shutdown();
        _displayWindow.Closed += (_, _) => Shutdown();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (_serviceProvider is IDisposable disposable)
            disposable.Dispose();
        base.OnExit(e);
    }
}