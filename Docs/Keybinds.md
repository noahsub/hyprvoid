# Keybinds
Ensure that you have configured Hyprvoid by either following the [Quick Start](../README.md) or the steps outlined in the [Configuration](Configuration.md) documentation before proceeding with the steps below.

## Default Keybinds
By default, Hyprvoid uses the following keybinds:

| Keybind     | Action                                                       | Command               |
|-------------|--------------------------------------------------------------|------------------------|
| SUPER + B   | Minimize the focused window                                  | `hyprctl --minimize`  |
| ALT + TAB   | Bring up the selection UI to restore minimized windows       | `hyprctl`             |

## Keybind Customization
All keybinds and window rules are fully customizable in:
```
~/.config/hyprvoid/hyprvoid.lua
```

Or on older versions of [Hyprland](https://hypr.land/) in:
```
~/.config/hyprvoid/hyprvoid.conf
```

Below you can see the configuration section for the default keybinds found within the `hyprvoid.lua` file.
```lua
-- Open Hyprvoid selection UI to restore windows that have been minimized
hl.bind("ALT + TAB", hl.dsp.exec_cmd("hyprvoid"))
-- Minimize the currently focused window
hl.bind(local_var_mainMod .. " + " .. "B", hl.dsp.exec_cmd("hyprvoid --minimize"))
```


And on older versions of [Hyprland](https://hypr.land/), the `hyprvoid.conf` file contains the following default keybinds:
```conf
# Open Hyprvoid selection UI to restore windows that have been minimized
bind = ALT, TAB, exec, hyprvoid
# Minimize the currently focused window
bind = $mainMod, B, exec, hyprvoid --minimize
```
To customize the keybinds, please review the [Hyprland Binds](https://wiki.hypr.land/0.41.0/configuring/binds/) documentation and make the necessary edits to the `hyprvoid.lua` file (`hyprland.conf` on older versions of [Hyprland](https://hypr.land/)). The changes should take effect immediately after saving the file. If, for some reason, the changes do not take effect, you can try reloading [Hyprland](https://hypr.land/) with the following command:
```bash
hyprctl reload
```
---
<p align="justify">
  <span style="float:left"><a href="Configuration.md">◄ Configuration</a></span>
  <span style="float:right"><a href="Themes.md">Themes ►</a></span>
</p>