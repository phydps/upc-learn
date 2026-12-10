using Avalonia;
using System;

namespace UpcMonitor;

class Program
{
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .With(new AvaloniaNativePlatformOptions { OverlayPopups = true })
#if DEBUG
            // .WithDeveloperTools()
#endif
            .WithInterFont()
            .LogToTrace();
}
