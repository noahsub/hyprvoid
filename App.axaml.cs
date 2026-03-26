////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
// App.axaml.cs
//
// Modified Avalonia boilerplate
// Copyright (C) 2026 noahsub <https://github.com/noahsub>
////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using hyprvoid.Managers;

namespace hyprvoid;

public class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        // Load Config
        ConfigManager.Load();
        // Load theme
        var theme = ConfigManager.GetTheme();
        ThemeManager.Load(theme);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var windows = HyprWindowManager.GetVoidWindows();

            // If there are no minimized window, then safely schedule application shutdown
            if (windows.Count == 0)
            {
                Avalonia.Threading.Dispatcher.UIThread.Post(
                    () =>
                    {
                        desktop.Shutdown();
                    },
                    Avalonia.Threading.DispatcherPriority.Background
                );
                return;
            }

            desktop.MainWindow = new MainWindow(windows);
        }

        base.OnFrameworkInitializationCompleted();
    }
}
