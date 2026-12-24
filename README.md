<div align="center">

<img src="assets/logo.png" alt="FPS BOOST STU logo" width="140"/>

# ⚡ FPS BOOST STU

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

**[⬇️ Download](https://github.com/slavicNoCheater2/FPS-BOOST-STU/releases/latest)** · **[✨ Features](#-features)** · **[🖼 Screenshots](#-screenshots)** · **[🛠 Build](#-build-from-source)**

</div>

---

## 🌌 About

**FPS BOOST STU** is a modern desktop app with a stunning frameless glass window, a violet gradient theme, a blurred background and smooth animations everywhere.

> ⚠️ **Current state:** this is a UI shell. All controls are decorative (fake) and do not change anything in your system yet.

<div align="center">
  <img src="docs/screenshots/home.png" alt="Home screen" width="860"/>
</div>

---

## ✨ Features

| | Feature | Description |
|---|---|---|
| 🪟 | **Glass window** | Frameless window with blur-behind effect and a custom title bar |
| 🚀 | **BOOST button** | Big animated button with rotating ring, pulse and fake progress |
| 📊 | **Live stats** | Smooth count-up for FPS / CPU / Temperature cards |
| 🎛 | **Controls** | Animated toggles, sliders and action buttons |
| 🎞 | **Animations** | Window fade-in, cascade element appearance on every tab switch |
| 🧭 | **6 tabs** | Home, Graphics, CPU, Memory, Network, Advanced |
| 📦 | **Portable** | Single `.exe`, no .NET installation required |

---

## 🖼 Screenshots

<table>
  <tr>
    <td align="center"><b>🏠 Home</b><br/><img src="docs/screenshots/home.png" width="420"/></td>
    <td align="center"><b>🎮 Graphics</b><br/><img src="docs/screenshots/graphics.png" width="420"/></td>
  </tr>
  <tr>
    <td align="center"><b>🧠 CPU</b><br/><img src="docs/screenshots/cpu.png" width="420"/></td>
    <td align="center"><b>💾 Memory</b><br/><img src="docs/screenshots/memory.png" width="420"/></td>
  </tr>
  <tr>
    <td align="center"><b>🌐 Network</b><br/><img src="docs/screenshots/network.png" width="420"/></td>
    <td align="center"><b>⚙️ Advanced</b><br/><img src="docs/screenshots/advanced.png" width="420"/></td>
  </tr>
</table>

---

## 📥 Installation

1. Open the **[Releases](https://github.com/slavicNoCheater2/FPS-BOOST-STU/releases/latest)** page
2. Download `FPS-BOOST-STU-v1.0.0-win-x64.zip`
3. Unpack it and run **`FPS BOOST STU.exe`**

**Requirements:** Windows 10 / 11 (64-bit).

---

## 🛠 Build from source

```bash
git clone https://github.com/slavicNoCheater2/FPS-BOOST-STU.git
cd FPS-BOOST-STU

dotnet run                       # run in development
dotnet publish -c Release -o publish   # single-file exe
```

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0). More details in [docs/BUILD.md](docs/BUILD.md).

---

## 🗂 Project structure

```text
FPS-BOOST-STU/
├── assets/                 # logo and images
├── docs/
│   ├── screenshots/        # UI screenshots (one per tab)
│   ├── ARCHITECTURE.md     # how the app is built
│   └── BUILD.md            # build & publish guide
├── tools/
│   └── take-screenshots.ps1  # auto screenshots of every tab
├── .github/
│   ├── workflows/build.yml # CI build on every push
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

## 🗺 Roadmap

- [x] Glass UI shell with animations
- [x] Six tabs with toggles, sliders and buttons
- [x] Single-file release build
- [ ] Real system monitoring (FPS / CPU / temperature)
- [ ] Working optimization tweaks
- [ ] Settings and profiles

---

## 🤝 Contributing

Pull requests are welcome! Please read [CONTRIBUTING.md](CONTRIBUTING.md) first.

## 📄 License

Distributed under the **MIT** license. See [LICENSE](LICENSE).

<div align="center">

Made with 💜 by [slavicNoCheater2](https://github.com/slavicNoCheater2)

⭐ Star the repo if you like it!

</div>
