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

### How Does It Work?
Hyprvoid works by moving windows to a dedicated workspace (`special:hyprvoid`) and allows you to restore them to your current workspace.

| Command               | Description                                             | Default Keybind   |
|-----------------------|---------------------------------------------------------|------------------|
| `hyprvoid --minimize` | Minimizes the current window                            | `SUPER + B`      |
| `hyprvoid`            | Brings up the selection UI to restore minimized windows | `ALT + TAB`       |

These two options can be bound to key combinations of your choosing within your `~/.config/hyprvoid/hyprvoid.conf` file.

### Who Is This For?
This tool is designed for [Hyprland](https://hypr.land/) users who desire the familiar functionality of minimizing and restoring windows, typically found in traditional desktop environments.

## Installation

### Arch Linux
If you are running an Arch-based system, the easiest way to install Hyprvoid is through the AUR:
```bash
yay -S hyprvoid
```
Alternatively, you can install by cloning the GitHub repository.
```bash
git clone https://github.com/noahsub/hyprvoid.git
cd hyprvoid
makepkg -si
```

### Other Systems
If you are not on an Arch-based system or prefer to compile manually, you can build Hyprvoid from source following the instructions here.

## Configuration
### Copy Files
**After installing Hyprvoid, you should copy the configurations files to your `~/.config` directory. You can do this with the following command:**
```bash
cp -r /usr/share/hyprvoid ~/.config/
```

### Hyprland Integration
Since [Hyprland](https://hypr.land/) is a Wayland compositor, applications don’t have direct control over features such as window positioning or screen coordinates. Instead, this is handled by the compositor itself. To allow Hyprvoid to function and render optimally, you need to include its window rule and keybind configuration in your [Hyprland config](https://wiki.hypr.land/Configuring/Start/) config.

Append the following line to your `hyprland.conf` (typically located at `~/.config/hypr/hyprland.conf`):
```conf
source = ~/.config/hyprvoid/hyprvoid.conf
```
>Hyprvoid can run without this step, but some features (like proper window placement and keybinds) will not work as intended.

### Default Keybinds
By default, Hyprvoid uses the following keybinds:

| Key Combination | Action                                            |
|-----------------|---------------------------------------------------|
| `ALT + TAB`     | Open the Hyprvoid selection UI to restore windows |
| `SUPER + B`     | Minimize the current window                       |

### Window Rule and Keybind Customization
All keybinds and window rules are fully customizable in
```
~/.config/hyprvoid/hyprvoid.conf
```

### Source Compile Configuration
If you compiled Hyprvoid manually, you will need to copy the configuration files yourself into ~/.config.
Your directory structure should look like this:
```text
~/.config
├── hyprvoid
│   ├── hyprvoid.conf
│   ├── hyprvoid.json
│   └── themes
```

## Themes
Hyprvoid supports fully customizable user themes.
### Create a Theme
To create a theme, add a `.json` file to the themes directory (`~/.config/hyprvoid/themes/`).

You can use the default template, as shown below, as a starting point and modify it to customize nearly every aspect of the UI. Several preinstalled themes are also included in this directory for reference.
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
###  Selecting a Theme
The active theme is defined in `~/.config/hyprvoid/hyprvoid.json`.
To apply a theme, set the theme field to the file name without the `.json` extension as shown below:
```json
{
  "theme": "my-theme"
}
```

## Compiling from Source
### Install Dependencies for Build and Application 
```bash
# Instructions written for Arch Linux, please adapt for your distribution as necessary.

# Install .NET SDK >= 10.0
# Follow instructions here: https://dotnet.microsoft.com/en-us/download/dotnet/10.0
sudo pacman -S dotnet-sdk
# Install patchelf
sudo pacman -S patchelf
# Install hyprland (if not already installed)
sudo pacman -S hyprland
# Install grim
sudo pacman -S grim
```

### Generate Executable
```bash
git clone https://github.com/noahsub/hyprvoid.git
cd hyprvoid
chmod +x publish.sh
./publish
```

### Deploy Hyprvoid Executable
```bash
# Create directory for hyprvoid libraries
sudo mkdir -p /usr/lib/hyprvoid

# Copy the executable
sudo cp "bin/Release/net10.0/linux-x64/publish/hyprvoid" /usr/bin/hyprvoid
sudo chmod 755 /usr/bin/hyprvoid

# Copy the libraries
sudo cp "bin/Release/net10.0/linux-x64/publish/libHarfBuzzSharp.so" /usr/lib/hyprvoid/
sudo chmod 644 /usr/lib/hyprvoid/libHarfBuzzSharp.so
sudo cp "bin/Release/net10.0/linux-x64/publish/libSkiaSharp.so" /usr/lib/hyprvoid/
sudo chmod 644 /usr/lib/hyprvoid/libSkiaSharp.so

# Set the RPATH of the executable so that it can find the libraries
sudo patchelf --set-rpath '$ORIGIN/../lib/hyprvoid' /usr/bin/hyprvoid
```
### Configuring
See the configuration section above.

## Gallery

<p align="center">
  <img src="Assets/Images/screenshot3.png" alt="Icon">
  <img src="Assets/Images/screenshot1.png" alt="Icon">
  <img src="Assets/Images/screenshot2.png" alt="Icon">
</p>

