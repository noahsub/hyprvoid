# Installation

## Arch Linux
If you are running an Arch-based system, the easiest way to install Hyprvoid is through the AUR:
```bash
yay -S hyprvoid
```
Alternatively, you can install it by cloning the GitHub repository and building the package manually:
```bash
git clone https://github.com/noahsub/hyprvoid.git
cd hyprvoid
makepkg -si
```

## Compiling from Source
First, you need to ensure that the dependencies required for building and running Hyprvoid are installed on your system.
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

Next, clone the repository and build the executable using the provided publish script.
```bash
git clone https://github.com/noahsub/hyprvoid.git
cd hyprvoid
chmod +x publish.sh
./publish
```

Finally, copy the executable and its dependencies to the appropriate system directories and set the RPATH of the executable so that it can find the libraries.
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

# Set the RPATH of the executable so that it can find the libraries it depends on
sudo patchelf --set-rpath '$ORIGIN/../lib/hyprvoid' /usr/bin/hyprvoid
```
---
<p align="justify">
  <a href="../README.md">◄ README</a>
  <span style="float:right"><a href="Configuration.md">Configuration ►</a></span>
</p>