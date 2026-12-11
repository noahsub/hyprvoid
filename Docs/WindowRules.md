# Window Rules
Ensure that you have configured Hyprvoid by either following the [Quick Start](../README.md) or the steps outlined in the [Configuration](Configuration.md) documentation before proceeding with the steps below.

As mentioned in [Configuration](Configuration.md), setting the window rule correctly is a key step to ensure that Hyprvoid functions and renders as intended, however the default window rule configuration may not be to your liking, hence this documentation page.

## Customize Window Rules
The window rule for Hyprvoid is defined in the `~/.config/hyprvoid/hyprvoid.lua` file as shown below:
```lua
hl.window_rule({
    name  = "hyprvoid-window",
    match = {
        class = "^(hyprvoid)$",
    },
    float = true,
    center = true,
    pin = true,
    stay_focused = true,
    dim_around = true,
    focus_on_activate = true,
})
```

On older versions of [Hyprland](https://hypr.land/) that support `.conf` files, the windows rules are defined in `~/.config/hyprvoid/hyprvoid.conf` as follows:
```conf
windowrule {
    name = hyprvoid-window
    match:class = ^(hyprvoid)$
    float = true                            # Force the window to be floating
    center = true                           # Automatically center the window on the screen
    pin = true                              # Keep the window on top of other windows
    stay_focused = on                       # Prevent focus from switching to other windows when the window appears
    no_follow_mouse = on                    # Do not change focus when the mouse is moved to other windows
    dim_around = on                         # Dim the background when the window is active
    focus_on_activate = on                  # Focus this window automatically when it appears
}
```


To customize the window rule, please review the [Hyprland Window Rules](https://wiki.hypr.land/configuring/core/rules/window-rules/) documentation and make the necessary edits to the `hyprvoid.lua` file (`hyprvoid.conf` in older versions of [Hyprland](https://hypr.land/)). The changes should take effect immediately after saving the file. If, for some reason, the changes do not take effect, you can try reloading [Hyprland](https://hypr.land/) with the following command:
```bash
hyprctl reload
```
---
<p align="justify">
  <span style="float:left"><a href="Configuration.md">◄ Configuration</a></span>
</p>