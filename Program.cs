////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
// Program.cs
// Application entry point
//
// Modified Avalonia template
// Copyright (C) 2026 noahsub <https://github.com/noahsub>
////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

using System;
using System.Reflection;
using Avalonia;
using hyprvoid.Entities;
using hyprvoid.Managers;

namespace hyprvoid;

class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        // If the program is called with the minimize flag, then minimize the current window
        if (args.Contains("--minimize") || args.Contains("-m"))
        {
            var title = HyprWindowManager.GetWindowTitle();
            var address = HyprWindowManager.GetWindowAddress();
            var thumbnail = HyprWindowManager.GetWindowThumbnail(address);
            var window = new HyprWindow(address, title, thumbnail);
            HyprWindowManager.Minimize(window);
        }
        // Show usage
        else if (args.Contains("--help") || args.Contains("-h"))
        {
            Console.WriteLine(
                """
                Usage: hyprvoid [OPTIONS]

                Options:
                  -h, --help        Show this help message
                  -v, --version     Show version information
                  -m, --minimize    Move the current window to the hyprvoid workspace
                """
            );
        }
        // Show version
        else if (args.Contains("--version") || args.Contains("-v"))
        {
            var version = typeof(Program)
                .Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()
                ?.InformationalVersion;
            version = version?.Split('+')[0];
            Console.WriteLine($"hyprvoid version {version}");
        }
        // Start the application window selection UI
        else
        {
            // If no other instance of Hyprvoid's UI is running we can start the application, otherwise exit
            var tempDirPath = System.IO.Path.GetTempPath();
            var lockFilePath = System.IO.Path.Combine(tempDirPath, "hyprvoid.lock");
            if (!FileManager.FileLocked(lockFilePath))
            {
                BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
            }
            System.Environment.Exit(0);
        }
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont().LogToTrace();
}
