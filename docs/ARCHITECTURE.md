# Architecture

## Overview
FPS BOOST STU is a WPF application (.NET 8, `net8.0-windows`) that currently ships a complete, animated UI shell.

## Files
| File | Purpose |
|------|---------|
| `FPSBoostSTU.csproj` | Project settings, single-file self-contained publish |
| `App.xaml`, `App.xaml.cs` | Entry point (`StartupUri = MainWindow.xaml`) |
| `MainWindow.xaml` | Window layout, styles, gradient background |
| `MainWindow.xaml.cs` | Title bar logic, glass effect, tab pages, animations |
| `Icon.ico`, `Icon.png` | Application icon |
| `make-ico.ps1` | Converts `Icon.png` into `Icon.ico` |
| `tools/take-screenshots.ps1` | Captures screenshots of all tabs into `docs/screenshots` |

## Window
- `WindowStyle="None"` + `AllowsTransparency="True"` + `WindowChrome`
- Blur-behind through `SetWindowCompositionAttribute` (AccentState = 3)
- Margin compensation when maximized

## Pages
Tabs other than Home are built in code (`BuildPage`) from `ItemDef` descriptions (Toggle / Slider / Button). To add an element, add an `ItemDef` to the needed section.

## Styles
`AccentBrush`, `Card`, `TabButton`, `ToggleSwitch`, `GlassSlider`, `ActionButton`, `BoostButton`, `GlassProgress`.
