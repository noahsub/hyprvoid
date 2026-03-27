# Themes
Ensure that you have configured Hyprvoid by either following the [Quick Start](../README.md) or the steps outlined in the [Configuration](Configuration.md) documentation before proceeding with the steps below.

Hyprvoid supports fully customizable user themes.

## Create a Theme
To create a theme, add a `.json` file to the themes directory (`~/.config/hyprvoid/themes`).

You can use the default template, as shown below, as a starting point and modify it to customize nearly every aspect of the UI. Several pre-installed themes are also included in this directory for reference.

```json
{
  "window": {
    "background": "#1a1b1f",
    "opacity": 1.0,
    "radius": 10.0,
    "border": 20.0,
    "width": 500.0,
    "height": 600.0
  },
  "item": {
    "background": "#24252b",
    "background_opacity": 1.0,
    "selected_background": "#2f3138",
    "selected_background_opacity": 1.0,
    "foreground": "#ffffff",
    "selected_foreground": "#c0c0ff",
    "radius": 10.0,
    "spacing": 10.0,
    "font_family": "",
    "font_size": 14
  },
  "image": {
    "size": 75,
    "radius": 10.0,
    "border": 10.0
  }
}
```

##  Selecting a Theme
The active theme is defined in `~/.config/hyprvoid/hyprvoid.json`.
To apply a theme, set the `theme` field to the file name without the `.json` extension as shown below:
```json
{
  "theme": "my-theme"
}
```
---
<p align="justify">
  <span style="float:left"><a href="Configuration.md">◄ Configuration</a></span>
  <span style="float:right"><a href="WindowRules.md">Window Rules ►</a></span>
</p>