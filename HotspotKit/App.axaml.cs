using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using HotspotKit.Services;
using HotspotKit.ViewModels;
using HotspotKit.Views;
using Splat;
using Application = Avalonia.Application;
using SizeToContent = Avalonia.Controls.SizeToContent;

namespace HotspotKit;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var mainWindow = new MainWindow
            {
                DataContext = Locator.Current.GetService<MainWindowViewModel>(),
                SizeToContent = SizeToContent.WidthAndHeight,
            };

            // Tear down an active hotspot on exit so we never leave adapters with
            // autoconfig disabled. Covers the window-close (X / Alt+F4) path and
            // the OS session-end path. StopHotspotIfRunning is idempotent.
            mainWindow.Closing += (_, _) => StopHotspotIfRunning();
            desktop.ShutdownRequested += (_, _) => StopHotspotIfRunning();

            desktop.MainWindow = mainWindow;
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static void StopHotspotIfRunning()
    {
        var service = Locator.Current.GetService<IWiFiAdapterService>();
        if (service is { IsRunning: true })
        {
            service.StopHotspot();
        }
    }
}