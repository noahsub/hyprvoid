pkgname=hyprvoid
pkgver=1.0.0
pkgrel=1
pkgdesc="A highly customizable window minimization manager built for Hyprland."
arch=('x86_64')
url="https://github.com/noahsub/hyprvoid"
license=('BSD 3-Clause License')

depends=('hyprland' 'grim')
makedepends=('dotnet-sdk' 'patchelf')

source=("git+https://github.com/noahsub/hyprvoid.git")
sha256sums=('SKIP')

build() {
  cd "$srcdir/hyprvoid"

  dotnet publish -c Release -r linux-x64 --self-contained true /p:PublishAot=true /p:StripSymbols=true /p:OptimizationPreference=Size /p:PublishSingleFile=true
}

package() {
  cd "$srcdir/hyprvoid"

  install -Dm755 "bin/Release/net10.0/linux-x64/publish/hyprvoid" "$pkgdir/usr/bin/hyprvoid"

  install -Dm644 "bin/Release/net10.0/linux-x64/publish/libHarfBuzzSharp.so" "$pkgdir/usr/lib/hyprvoid/libHarfBuzzSharp.so"
  install -Dm644 "bin/Release/net10.0/linux-x64/publish/libSkiaSharp.so" "$pkgdir/usr/lib/hyprvoid/libSkiaSharp.so"
  
  patchelf --set-rpath '$ORIGIN/../lib/hyprvoid' "$pkgdir/usr/bin/hyprvoid"
}