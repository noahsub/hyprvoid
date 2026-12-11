<p align="center">
  <img src="Assets/hyprvoid_low_res.png" alt="Icon" WIDTH="256" height="256">
</p>

<p align="center">
    <a href="https://dotnet.microsoft.com/"><img src="https://img.shields.io/badge/.NET-090D11?style=for-the-badge&logo=dotnet&logoColor=104f74"></a>
    <a href="https://learn.microsoft.com/en-us/dotnet/csharp/tour-of-csharp/"><img src="https://img.shields.io/badge/C%23-090D11?style=for-the-badge&logo=c%2B%2B&logoColor=104f74"></a>
    <a href="https://avaloniaui.net/"><img src="https://img.shields.io/badge/avalonia-090D11?style=for-the-badge&logo=data:image/svg+xml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAzNSAzNSI+CiAgICA8cGF0aCBkPSJNMzAuNDY2LDM0LjkyOEwzMC42NzYsMzQuOTI4QzMyLjgyMywzNC45MyAzNC42NTIsMzMuMzA3IDM0LjkwNiwzMS4xNzVMMzQuOTM2LDE2Ljk5NUMzNC42ODYsNy41NjcgMjYuOTY1LDAgMTcuNDc2LDBDNy44MzIsMCAwLjAxNCw3LjgyIDAuMDE0LDE3LjQ2M0MwLjAxNCwyNy4wMDUgNy42NjYsMzQuNzYzIDE3LjE2OSwzNC45MjdMMzAuNDY2LDM0LjkyN0wzMC40NjYsMzQuOTI4WiIgc3R5bGU9ImZpbGwtcnVsZTogbm9uemVybzsgZmlsbDogcmdiKDE2LCA3OSwgMTE2KTsiLz4KICAgIDxwYXRoIGQ9Ik0xNy41MjQsNS45NDhDMTIuMDI3LDUuOTQ4IDcuNDMsOS44MDEgNi4yODYsMTQuOTU0QzcuNDA0LDE1LjI3IDguMTgxLDE2LjI5NyA4LjE4MSwxNy40NTlDOC4xODEsMTguNjIxIDcuNDA0LDE5LjY0OCA2LjI4NiwxOS45NjRDNy40MywyNS4xMTggMTIuMDI2LDI4Ljk3MSAxNy41MjQsMjguOTcxQzE5LjUyNSwyOC45NzEgMjEuNDA3LDI4LjQ2MSAyMy4wNDYsMjcuNTYyTDIzLjA0NiwyOC44OTJMMjkuMDM2LDI4Ljg5MkwyOS4wMzYsMTcuOTM4QzI5LjA0MSwxNy43OTIgMjkuMDM2LDE3LjYwOCAyOS4wMzYsMTcuNDYxQzI5LjAzNiwxMS4xMDMgMjMuODgyLDUuOTUgMTcuNTI0LDUuOTVMMTcuNTI0LDUuOTQ4Wk0xMi4wMSwxNy40NTlDMTIuMDEsMTQuNDM0IDE0LjQ5OSwxMS45NDUgMTcuNTI0LDExLjk0NUMyMC41NDksMTEuOTQ1IDIzLjAzOCwxNC40MzQgMjMuMDM4LDE3LjQ1OUMyMy4wMzgsMjAuNDg0IDIwLjU0OSwyMi45NzMgMTcuNTI0LDIyLjk3M0MxNC40OTksMjIuOTczIDEyLjAxLDIwLjQ4NCAxMi4wMSwxNy40NTlaIiBzdHlsZT0iZmlsbDpyZ2IoMzQsMzQsMzQpOyIvPgogICAgPHBhdGggZD0iTTcuMzY4LDE3LjQ1MkM3LjM2OCwxOC40NjIgNi41MzYsMTkuMjk0IDUuNTI2LDE5LjI5NEM0LjUxNiwxOS4yOTQgMy42ODQsMTguNDYyIDMuNjg0LDE3LjQ1MkMzLjY4NCwxNi40NDIgNC41MTYsMTUuNjEgNS41MjYsMTUuNjFDNi41MzYsMTUuNjEgNy4zNjgsMTYuNDQyIDcuMzY4LDE3LjQ1MloiIHN0eWxlPSJmaWxsOnJnYigzNCwzNCwzNCk7ZmlsbC1ydWxlOm5vbnplcm87Ii8+Cjwvc3ZnPg==&logoColor=104f74"></a>
</p>

<p align="center">
    <a href="https://github.com/belav/csharpier"><img src="https://img.shields.io/badge/code_style-csharpier-104f74.svg?style=for-the-badge" alt="csharpier" style="width: auto; height: 20px;"></a>
    <a href="https://github.com/Xavalon/XamlStyler"><img src="https://img.shields.io/badge/code_style-xaml styler-104f74.svg?style=for-the-badge" alt="xamlstyler" style="width: auto; height: 20px;"></a>
</p>

<h1 align="center">Hyprvoid</h1>

<p align="center">
A highly customizable window minimization manager built for Hyprland. Quickly minimize windows by sending them to the void and restore them when needed.
</p>

## Quick Start
Install Hyprvoid from the AUR if you are on Arch Linux.
```bash
yay -S hyprvoid
```
Copy the configuration files to your home `.config` directory.
```bash
cp -r /usr/share/hyprvoid/. ~/.config/hyprvoid/
```
Append the following line to your `hyprland.lua` (typically located at `~/.config/hypr/hyprland.lua`):
```lua
dofile("/home/noahsub/.config/hyprvoid/hyprvoid.lua")
```
Should you be on an older version of [Hyprland](https://hypr.land/) that supports `.conf` configuration files, append the following line to your `hyprland.conf` (typically located at `~/.config/hypr/hyprland.conf`):
```conf
source = ~/.config/hyprvoid/hyprvoid.conf
```
_If the Hyprvoid configuration isn't properly imported in the [Hyprland](https://hypr.land/) configuration, it may not render as expected._

Hyprvoid should now be up and running. The default keybinds to minimize and restore windows are listed below:

| Keybind     | Action                                                       | Command               |
|-------------|--------------------------------------------------------------|------------------------|
| SUPER + B   | Minimize the focused window                                  | `hyprctl --minimize`  |
| ALT + TAB   | Bring up the selection UI to restore minimized windows       | `hyprctl`             |

## Documentation
Further documentation describing installation, customization, and usage can be found below:
- [Installation](Docs/Installation.md)
- [Configuration](Docs/Configuration.md)
    - [Keybinds](Docs/Keybinds.md)
    - [Themes](Docs/Themes.md)
    - [Window Rules](Docs/WindowRules.md)
- [Contributing](Docs/Contributing.md)
- [Reporting Issues](Docs/ReportingIssues.md)

## Gallery

<p align="center">
  <img src="Assets/Images/screenshot3.png" alt="Icon">
  <img src="Assets/Images/screenshot1.png" alt="Icon">
  <img src="Assets/Images/screenshot2.png" alt="Icon">
</p>
