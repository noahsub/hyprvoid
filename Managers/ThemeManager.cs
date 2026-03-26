////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
// ThemeManager.cs
// Manages theme validation and application.
//
// Copyright (C) 2026 noahsub <https://github.com/noahsub>
////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

using System;
using System.IO;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using hyprvoid.Entities;
using Newtonsoft.Json.Linq;

namespace hyprvoid.Managers;

public static class ThemeManager
{
    private static IResourceDictionary Resources => Application.Current!.Resources;
    private static readonly Regex ColourRegexRgb = new Regex("^#([A-Fa-f0-9]{6})$");
    private static readonly Regex ConfigNameRegex = new Regex(@"^[a-zA-Z0-9_\-\.]{1,64}$");
    private static readonly DefaultTheme DefaultTheme = new();

    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// LOAD THEME
    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    public static void Load(string? name)
    {
        // If there is no theme specified, apply the default theme and return
        if (name is null)
        {
            ApplyDefaultTheme();
            return;
        }

        // Validate the config name
        if (!ValidateConfigName(name))
            return;

        // Build the theme path
        var homeDirPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var themesDirPath = Path.Combine(homeDirPath, ".config", "hyprvoid", "themes");
        var themePath = Path.Combine(themesDirPath, name + ".json");

        // If the file does not exist
        if (!File.Exists(themePath))
        {
            ApplyDefaultTheme();
            return;
        }

        // There is no reason a simple config file should exceed 10KB in size
        if (FileManager.GetFileSize(themePath) > 10 * 1024)
            return;

        // Parse the json and apply the theme
        try
        {
            var jsonTheme = File.ReadAllText(themePath);
            var theme = JObject.Parse(jsonTheme);

            var windowTheme = theme["window"];
            var itemTheme = theme["item"];
            var imageTheme = theme["image"];

            // Apply themes, if they are not defined, then use default theme values
            ApplyWindowTheme(windowTheme ?? new JObject());
            ApplyItemTheme(itemTheme ?? new JObject());
            ApplyImageTheme(imageTheme ?? new JObject());
        }
        // If the json could not be parsed correctly apply the default theme
        catch (Exception)
        {
            ApplyDefaultTheme();
        }
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// THEME APPLICATION
    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    private static void ApplyDefaultTheme()
    {
        ApplyWindowTheme(new JObject());
        ApplyItemTheme(new JObject());
        ApplyImageTheme(new JObject());
    }

    private static void ApplyImageTheme(JToken imageConfig)
    {
        ApplySize("Image.Size", imageConfig["size"], DefaultTheme.Image.Size);
        ApplyCornerRadius("Image.Radius", imageConfig["radius"], DefaultTheme.Image.Radius);
        ApplyThickness("Image.Border", imageConfig["border"], DefaultTheme.Image.Border);
    }

    private static void ApplyItemTheme(JToken itemConfig)
    {
        ApplyColour(
            "Item.Background",
            itemConfig["background"],
            itemConfig["background_opacity"],
            DefaultTheme.Item.Background,
            DefaultTheme.Item.BackgroundOpacity
        );
        ApplyColour(
            "Item.SelectedBackground",
            itemConfig["selected_background"],
            itemConfig["selected_background_opacity"],
            DefaultTheme.Item.SelectedBackground,
            DefaultTheme.Item.SelectedBackgroundOpacity
        );
        ApplyColour(
            "Item.Foreground",
            itemConfig["foreground"],
            null,
            DefaultTheme.Item.Foreground,
            1.0
        );
        ApplyColour(
            "Item.SelectedForeground",
            itemConfig["selected_foreground"],
            null,
            DefaultTheme.Item.SelectedForeground,
            1.0
        );
        ApplySize("Item.Radius", itemConfig["radius"], DefaultTheme.Item.Radius);
        ApplySize("Item.Spacing", itemConfig["spacing"], DefaultTheme.Item.Spacing);
        ApplyFontFamily("Item.FontFamily", itemConfig["font_family"], DefaultTheme.Item.FontFamily);
        ApplySize("Item.FontSize", itemConfig["font_size"], DefaultTheme.Item.FontSize);
    }

    private static void ApplyWindowTheme(JToken windowConfig)
    {
        ApplyColour(
            "Window.Background",
            windowConfig["background"],
            windowConfig["opacity"],
            DefaultTheme.Window.Background,
            DefaultTheme.Window.Opacity
        );
        ApplySize("Window.Radius", windowConfig["radius"], DefaultTheme.Window.Radius);
        ApplyThickness("Window.Border", windowConfig["border"], DefaultTheme.Window.Border);
        ApplySize("Window.Width", windowConfig["width"], DefaultTheme.Window.Width);
        ApplySize("Window.Height", windowConfig["height"], DefaultTheme.Window.Height);
    }

    private static void ApplyColour(
        string resource,
        JToken? colour,
        JToken? opacity,
        string fallbackColour,
        double fallbackOpacity
    )
    {
        // Assertions:
        // - fallbackColour and fallbackOpacity are sourced directly from the default theme
        // - default theme contains only valid values as it is hardcoded and read only (immutable)

        bool colourValid = ValidateColour(colour);
        bool opacityValid = ValidateOpacity(opacity);

        // If both colour and opacity are valid, generate a brush combining both
        if (colourValid && opacityValid)
            Resources[resource] = GenerateBrush((string)colour!, (double)opacity!);
        // If only colour is valid, generate a brush with the colour and fallback opacity
        else if (colourValid && !opacityValid)
            Resources[resource] = GenerateBrush((string)colour!, fallbackOpacity);
        // If only opacity is valid, generate a brush with the opacity and fallback colour
        else if (!colourValid && opacityValid)
            Resources[resource] = GenerateBrush(fallbackColour, (double)opacity!);
        // Otherwise, generate a brush using the fallback colour and the fallback opacity
        else
            Resources[resource] = GenerateBrush(fallbackColour, fallbackOpacity);
    }

    private static void ApplySize(string resource, JToken? size, double fallbackSize)
    {
        // Assertions:
        // - fallbackSize is sourced directly from the default theme
        // - default theme contains only valid values as it is hardcoded and read only (immutable)

        if (ValidateSize(size))
            Resources[resource] = (double)size!;
        else
            Resources[resource] = fallbackSize;
    }

    private static void ApplyThickness(string resource, JToken? thickness, double fallbackThickness)
    {
        // Assertions:
        // - fallbackThickness is sourced directly from the default theme
        // - default theme contains only valid values as it is hardcoded and read only (immutable)

        if (ValidateSize(thickness))
            Resources[resource] = new Thickness((double)thickness!);
        else
            Resources[resource] = new Thickness(fallbackThickness);
    }

    private static void ApplyFontFamily(
        string resource,
        JToken? fontFamily,
        string fallbackFontFamily
    )
    {
        // Assertions:
        // - fallbackFontFamily is sourced directly from the default theme
        // - default theme contains only valid values as it is hardcoded and read only (immutable)

        if (ValidateFontFamily(fontFamily))
            Resources[resource] = new FontFamily((string)fontFamily!);
        else
            Resources[resource] = new FontFamily(fallbackFontFamily);
    }

    private static void ApplyCornerRadius(
        string resource,
        JToken? cornerRadius,
        double fallbackCornerRadius
    )
    {
        // Assertions:
        // - fallbackCornerRadius is sourced directly from the default theme
        // - default theme contains only valid values as it is hardcoded and read only (immutable)

        if (ValidateSize(cornerRadius))
            Resources[resource] = new CornerRadius((double)cornerRadius!);
        else
            Resources[resource] = new CornerRadius(fallbackCornerRadius);
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// VALIDATION
    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    private static bool ValidateConfigName(string name)
    {
        return ConfigNameRegex.IsMatch(name);
    }

    private static bool ValidateColour(JToken? colour)
    {
        if (colour is null)
            return false;
        if (colour.Type is not JTokenType.String)
            return false;
        var colourStr = colour.ToString();

        if (colourStr.Length != 7)
            return false;
        if (!ColourRegexRgb.IsMatch(colourStr))
            return false;
        return true;
    }

    private static bool ValidateOpacity(JToken? opacity)
    {
        if (opacity is null)
            return false;
        if (opacity.Type is not (JTokenType.Float or JTokenType.Integer))
            return false;
        var opacityNumeric = opacity.Value<double>();

        if (opacityNumeric is < 0.0 or > 1.0)
            return false;
        return true;
    }

    private static bool ValidateSize(JToken? size)
    {
        if (size is null)
            return false;
        if (size.Type is not (JTokenType.Float or JTokenType.Integer))
            return false;
        var sizeNumeric = size.Value<double>();

        if (sizeNumeric is < 0.0 or > 10000.0)
            return false;
        return true;
    }

    private static bool ValidateFontFamily(JToken? fontFamily)
    {
        if (fontFamily is null)
            return false;
        if (fontFamily.Type is not JTokenType.String)
            return false;
        var fontFamilyStr = fontFamily.ToString();

        if (fontFamilyStr.Length is < 1 or > 100)
            return false;
        return true;
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// HELPERS
    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    private static SolidColorBrush GenerateBrush(string colour, double opacity)
    {
        return new SolidColorBrush(Color.Parse(colour), opacity);
    }
}
