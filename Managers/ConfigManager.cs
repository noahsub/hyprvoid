////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
// ConfigManager.cs
// Manages application configuration
//
// Copyright (C) 2026 noahsub <https://github.com/noahsub>
////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

using System;
using System.IO;
using Newtonsoft.Json.Linq;

namespace HyprVoid.Managers;

public class ConfigManager
{
    public static string? Theme;
    
    public static void Load()
    {
        // Build the config path
        var homeDirPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var configDirPath = Path.Combine(homeDirPath, ".config", "hyprvoid");
        var configPath = Path.Combine(configDirPath, "hyprvoid.json");
        
        // There is no reason a simple config file should exceed 10KB in size
        if (FileManager.GetFileSize(configPath) > 10 * 1024) return;
        
        var jsonConfig = File.ReadAllText(configPath);
        var config = JObject.Parse(jsonConfig);
        
        var selectedTheme = config["theme"];
        // Only need to check if it's a string here, validation of the theme name is done in the ThemeManager's load function
        if (selectedTheme is null || selectedTheme.Type is not JTokenType.String) return;
        
        // Set the theme and remove the .json extension, theme should be defined without file extension
        var themeName = selectedTheme.Value<string>();
        if (themeName.EndsWith(".json"))
        {
            Theme = themeName[..^5];
        }

        else
        {
            Theme = themeName;
        }
    }

    public static string? GetTheme()
    {
        return Theme;
    }
}