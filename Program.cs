using Avalonia;
using System;
using HyprVoid.Entities;
using HyprVoid.Managers;

namespace HyprVoid;

class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        // If the program is called with the minimize flag, then minimize the current window
        if (args.Contains("--minimize"))
        {
            var title = HyprWindowManager.GetWindowTitle();
            var address = HyprWindowManager.GetWindowAddress();
            var thumbnail = HyprWindowManager.GetWindowThumbnail(address);
            var window = new HyprWindow(address, title, thumbnail);
            HyprWindowManager.Minimize(window);
        }

        // Start the application window selection UI
        else
        {
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}