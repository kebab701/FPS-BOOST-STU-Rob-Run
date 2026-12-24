<div align="center">

<img src="assets/logo.png" alt="FPS BOOST STU logo" width="140"/>

# <img src="assets/icons/bolt.svg" width="34" align="absmiddle" alt=""/> FPS BOOST STU

### Glass-style FPS booster interface for **Rob Run**

<p>
  <img src="https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 8"/>
  <img src="https://img.shields.io/badge/WPF-Desktop-9B59FF?style=for-the-badge&logo=windows&logoColor=white" alt="WPF"/>
  <img src="https://img.shields.io/badge/Platform-Windows-0078D6?style=for-the-badge&logo=windows11&logoColor=white" alt="Windows"/>
  <img src="https://img.shields.io/badge/License-MIT-2ea44f?style=for-the-badge" alt="MIT"/>
</p>

<p>
  <a href="https://github.com/slavicNoCheater2/FPS-BOOST-STU/releases/latest"><img src="https://img.shields.io/github/v/release/slavicNoCheater2/FPS-BOOST-STU?style=for-the-badge&color=7C4DFF&label=latest%20release" alt="Latest release"/></a>
  <img src="https://img.shields.io/github/stars/slavicNoCheater2/FPS-BOOST-STU?style=for-the-badge&color=FFC107" alt="Stars"/>
  <img src="https://img.shields.io/github/last-commit/slavicNoCheater2/FPS-BOOST-STU?style=for-the-badge&color=00BCD4" alt="Last commit"/>
</p>

<a href="https://github.com/slavicNoCheater2/FPS-BOOST-STU/releases/latest"><img src="assets/icons/download.svg" width="18" align="absmiddle" alt=""/> <b>Download</b></a>
&nbsp;·&nbsp;
<a href="#features"><img src="assets/icons/sparkles.svg" width="18" align="absmiddle" alt=""/> <b>Features</b></a>
&nbsp;·&nbsp;
<a href="#screenshots"><img src="assets/icons/image.svg" width="18" align="absmiddle" alt=""/> <b>Screenshots</b></a>
&nbsp;·&nbsp;
<a href="#build-from-source"><img src="assets/icons/wrench.svg" width="18" align="absmiddle" alt=""/> <b>Build</b></a>

</div>

---

## <img src="assets/icons/info.svg" width="26" align="absmiddle" alt=""/> About

**FPS BOOST STU** is a modern desktop app with a stunning frameless glass window, a violet gradient theme, a blurred background and smooth animations everywhere.

> <img src="assets/icons/warning.svg" width="18" align="absmiddle" alt=""/> **Current state:** this is a UI shell. All controls are decorative (fake) and do not change anything in your system yet.

<div align="center">
  <img src="docs/screenshots/home.png" alt="Home screen" width="860"/>
</div>

---

<a id="features"></a>
## <img src="assets/icons/sparkles.svg" width="26" align="absmiddle" alt=""/> Features

| | Feature | Description |
|---|---|---|
| <img src="assets/icons/window.svg" width="22" alt=""/> | **Glass window** | Frameless window with blur-behind effect and a custom title bar |
| <img src="assets/icons/rocket.svg" width="22" alt=""/> | **BOOST button** | Big animated button with rotating ring, pulse and fake progress |
| <img src="assets/icons/chart.svg" width="22" alt=""/> | **Live stats** | Smooth count-up for FPS / CPU / Temperature cards |
| <img src="assets/icons/sliders.svg" width="22" alt=""/> | **Controls** | Animated toggles, sliders and action buttons |
| <img src="assets/icons/film.svg" width="22" alt=""/> | **Animations** | Window fade-in, cascade element appearance on every tab switch |
| <img src="assets/icons/compass.svg" width="22" alt=""/> | **6 tabs** | Home, Graphics, CPU, Memory, Network, Advanced |
| <img src="assets/icons/package.svg" width="22" alt=""/> | **Portable** | Single `.exe`, no .NET installation required |

---

<a id="screenshots"></a>
## <img src="assets/icons/image.svg" width="26" align="absmiddle" alt=""/> Screenshots

<table>
  <tr>
    <td align="center"><img src="assets/icons/home.svg" width="18" align="absmiddle" alt=""/> <b>Home</b><br/><img src="docs/screenshots/home.png" width="420"/></td>
    <td align="center"><img src="assets/icons/gamepad.svg" width="18" align="absmiddle" alt=""/> <b>Graphics</b><br/><img src="docs/screenshots/graphics.png" width="420"/></td>
  </tr>
  <tr>
    <td align="center"><img src="assets/icons/cpu.svg" width="18" align="absmiddle" alt=""/> <b>CPU</b><br/><img src="docs/screenshots/cpu.png" width="420"/></td>
    <td align="center"><img src="assets/icons/memory.svg" width="18" align="absmiddle" alt=""/> <b>Memory</b><br/><img src="docs/screenshots/memory.png" width="420"/></td>
  </tr>
  <tr>
    <td align="center"><img src="assets/icons/network.svg" width="18" align="absmiddle" alt=""/> <b>Network</b><br/><img src="docs/screenshots/network.png" width="420"/></td>
    <td align="center"><img src="assets/icons/settings.svg" width="18" align="absmiddle" alt=""/> <b>Advanced</b><br/><img src="docs/screenshots/advanced.png" width="420"/></td>
  </tr>
</table>

---

## <img src="assets/icons/download.svg" width="26" align="absmiddle" alt=""/> Installation

1. Open the **[Releases](https://github.com/slavicNoCheater2/FPS-BOOST-STU/releases/latest)** page
2. Download `FPS-BOOST-STU-v1.0.0-win-x64.zip`
3. Unpack it and run **`FPS BOOST STU.exe`**

**Requirements:** Windows 10 / 11 (64-bit).

---

<a id="build-from-source"></a>
## <img src="assets/icons/wrench.svg" width="26" align="absmiddle" alt=""/> Build from source

```bash
git clone https://github.com/slavicNoCheater2/FPS-BOOST-STU.git
cd FPS-BOOST-STU

dotnet run                             # run in development
dotnet publish -c Release -o publish   # single-file exe
```

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0). More details in [docs/BUILD.md](docs/BUILD.md).

---

## <img src="assets/icons/folder.svg" width="26" align="absmiddle" alt=""/> Project structure

```text
FPS-BOOST-STU/
├── assets/                 # logo and SVG icons
├── docs/
│   ├── screenshots/        # UI screenshots (one per tab)
│   ├── ARCHITECTURE.md     # how the app is built
│   └── BUILD.md            # build & publish guide
├── tools/
│   └── take-screenshots.ps1  # auto screenshots of every tab
├── .github/
│   └── ISSUE_TEMPLATE/     # bug & feature templates
├── App.xaml / App.xaml.cs
├── MainWindow.xaml         # layout, styles, gradient
├── MainWindow.xaml.cs      # window logic, pages, animations
├── FPSBoostSTU.csproj
├── CHANGELOG.md
├── CONTRIBUTING.md
└── LICENSE
```

---

## <img src="assets/icons/map.svg" width="26" align="absmiddle" alt=""/> Roadmap

- [x] Glass UI shell with animations
- [x] Six tabs with toggles, sliders and buttons
- [x] Single-file release build
- [ ] Real system monitoring (FPS / CPU / temperature)
- [ ] Working optimization tweaks
- [ ] Settings and profiles

---

## <img src="assets/icons/users.svg" width="26" align="absmiddle" alt=""/> Contributing

Pull requests are welcome! Please read [CONTRIBUTING.md](CONTRIBUTING.md) first.

## <img src="assets/icons/file-text.svg" width="26" align="absmiddle" alt=""/> License

Distributed under the **MIT** license. See [LICENSE](LICENSE).

<div align="center">

Made with <img src="assets/icons/heart.svg" width="16" align="absmiddle" alt=""/> by [slavicNoCheater2](https://github.com/slavicNoCheater2)

<img src="assets/icons/star.svg" width="16" align="absmiddle" alt=""/> Star the repo if you like it!

</div>
