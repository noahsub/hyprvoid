# Configuration
Ensure that you have installed Hyprvoid using the [Quick Start](../README.md) or one of the methods described in the [Installation](Installation.md) documentation before proceeding with the steps below.

## Copy Files
If you have installed Hyprvoid from the AUR or used the PKGBUILD file from the GitHub repository, the configuration files should already be copied to `/user/share/hyprvoid`. **These files must be copied to your `~/.config` directory**. This can be done with the following command:
```bash
cp -r /usr/share/hyprvoid/. ~/.config/hyprvoid/
```
Otherwise, if you have compiled Hyprvoid from source, you will **need to copy the configuration files yourself into the `~/.config` directory**. Assuming you are in the root of the cloned repository, you can do this with the following command:
```bash
# Copy the configuration files
mkdir -p ~/.config/hyprvoid
cp Config/* ~/.config/hyprvoid/
# Copy the theme files
mkdir -p ~/.config/hyprvoid/themes
cp Themes/* ~/.config/hyprvoid/themes/
```
Regardless of your installation method, your directory structure should now look like this:
```text
~/.config
└── hyprvoid
    ├── hyprvoid.conf
    ├── hyprvoid.json
    └── themes
        ├── default.json
        └── ...
```


## Hyprland Integration
Since [Hyprland](https://hypr.land/) is a [Wayland](https://wayland.freedesktop.org/) compositor, applications don’t have direct control over features such as window positioning or screen coordinates. Instead, this is handled by the compositor itself. To allow Hyprvoid to function and render optimally, you need to include its window rule and keybind configuration in your [Hyprland config](https://wiki.hypr.land/configuring/).

Append the following line to your `hyprland.lua` (typically located at `~/.config/hypr/hyprland.lua`):
```lua
dofile("~/.config/hyprvoid/hyprvoid.lua")
```

Should you be on an older version of [Hyprland](https://hypr.land/) that supports `.conf` configuration files, append the following line to your `hyprland.conf` (typically located at `~/.config/hypr/hyprland.conf`):
```conf
source = ~/.config/hyprvoid/hyprvoid.conf
```
>Hyprvoid can run without this step, but some features (such as correct window placement and keybinds) will not work as intended.
---
<p align="justify">
  <span style="float:left"><a href="Installation.md">◄ Installation</a></span>
  <span style="float:right"><a href="Keybinds.md">Keybinds ►</a></span>
</p>
