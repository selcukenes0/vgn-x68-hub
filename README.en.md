# VGN X68 Hub v5.0 & Custom Firmware v13

## What's New in v5.0.0
- **Horizontal Studio UI (Wootility / Linear-inspired):** Replaced the old left sidebar with a clean top tab bar and bottom mini-TFT + live telemetry dock (`Matte Carbon #0E1013` + `VGN Teal #00D9B5`, native Windows 11 `Segoe UI Variable Text` with `Segoe UI` fallback).
- **255 Unique TFT Screens (`17 Categories × 15`):** Visual thumbnail gallery with instant 1-click selection.
- **50 `[NEW]` Live Hub RGB Modes (`cmd 0x12`, 0 flash wear):** Inline 3-column visual RGB gallery, custom `FlatSlider` controls, and high-contrast pulsing red WinLock alert (adjacent Ctrl/Alt dimmed for instant visibility).
- **Dedicated `Pomodoro & Focus` Tab:** Daily goal tracker, `15/3 • 25/5 • 50/10 • 90/20` presets, 20-20-20 eye-break reminder, persistent To-Do list, tray menu & global hotkeys.
- **Global Hotkeys:** `Ctrl+Alt+L` (Live RGB On/Off), `Ctrl+Alt+P` (Pomodoro Toggle), `Ctrl+Alt+Shift+P/S/A/R` (P01 / Skip / +5m / Reset).
- **Known Notes:** `Fn+Del` is not exposed in `Params64` on `v13` firmware (use `Ctrl+Alt+L` or the On/Off button). CPU package temps require a Ring0 driver (omitted for anti-cheat safety; optional LibreHardwareMonitor / HWiNFO64). `PING` targets `1.1.1.1` (Cloudflare DNS). Setup is unsigned (open-source build; click *More info → Run anyway* if SmartScreen prompts).

> [Türkçe (README.md)](README.md) | **English** | [简体中文 (README.zh-CN.md)](README.zh-CN.md)

[![Release](https://img.shields.io/github/v/release/selcukenes0/vgn-x68-hub?color=00D4FF&label=Download%20Latest)](https://github.com/selcukenes0/vgn-x68-hub/releases/latest)
[![License: MIT](https://img.shields.io/badge/License-MIT-brightgreen.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-blue.svg)](#installation-1-click-installer)
[![Keyboard](https://img.shields.io/badge/Keyboard-VGN%20%C3%97%20Subor%20X68-FF4D92.svg)](#about-the-vgn-x68-keyboard)

**Looking for working software, driver, or VGN Hub alternative for the VGN X68 (VGN × Subor / 小霸王 X68) mechanical keyboard?**  
**VGN X68 Hub v5.0** is a **100% free, open-source, modern all-in-one control center and custom firmware suite** built specifically for the **VGN X68** — designed so **anyone on any Windows 10/11 PC** can download, install, and enjoy it in 30 seconds with **zero coding, zero accounts, and zero external dependencies**.

---

## Why This Project Exists

The **VGN X68 (VGN × Subor / 小霸王 X68)** is a beloved 65% gasket-mount tri-mode mechanical keyboard equipped with a sharp **1.06-inch 160×96 TFT color display**, hot-swap PCB, per-key RGB, and Telink `TLSR921x` wireless MCU (`VID 320F` / `PID 5055` USB, `PID 5088` 2.4GHz).

Unfortunately, official **VGN Hub / ATK Hub** dropped support for the X68, leaving owners stuck with an outdated, buggy Chinese-only legacy tool that offers almost no screen customization, no live PC telemetry, broken clock syncing, and poor UX.

**VGN X68 Hub v5.0** replaces that legacy driver completely — turning your VGN X68's 1.06" TFT screen into a real-time **CPU/GPU hardware monitor, Spotify/YouTube album-art & audio visualizer, world clock, weather station, Pomodoro timer, gaming HUD, and desk toy**, while giving you full visual control over **21 RGB effects, Per-Key Mode 19 painting, Fn shortcuts, and hardware keyboard settings**.

> **Free & Open for Everyone:** Anyone who owns a **VGN X68** can freely use, share, or modify this software under the [MIT License](LICENSE). It works on **every Windows 10/11 64-bit desktop or laptop** — Intel or AMD CPUs, NVIDIA GeForce / AMD Radeon / Intel Arc & iGPU, and any brand (ASUS, MSI, Gigabyte, Lenovo, Dell, HP, Acer, custom builds).

---

## Showcase

### All 160 Unique Live TFT Screens (11 Categories × 10)
Rendered live on your PC and streamed directly to keyboard RAM (**0 Flash wear — completely safe for 24/7 use!**):

![All 160 Unique Live TFT Screens](docs/all_160_screens.png)

### Authentic VGN × Subor X68 Interactive Stage, Live Toast Pop-ups & 10 Funny Desk Toys
![Real VGN x Subor X68 Stage & 10 Funny Screens](docs/showcase_funny_10.png)

---

## Complete Feature Overview

### 1. 110 Polished Live TFT Screens (`11 Categories × 10`)
Switch screens in 1 click without ever re-flashing firmware, mark favorites, search by keyword, or enable automatic slideshow rotation:
- **`T01–T10` Telemetry & Hardware Pro:** Dual neon plasma rings, 4-card glass system deck, dual live CPU/GPU sparklines, oversized high-legibility gauges, 5-bar thermal spectrum, vertical LED tower, thermal graph, SSD/RAM/VRAM bars, live network speed & ping graph, uptime & system health.
- **`O01–O10` OEM & Brand Cockpits:** Lenovo LOQ, VGN X68 Heritage, Razer Chroma Matrix, SteelSeries OLED, ROG-style Cyber, Minimalist Swiss, and more.
- **`G01–G10` Gaming & Esports HUDs:** F1 Pit Board, CS2 Tactical, Valorant Spike, MOBA/LoL Arena, RPG Vitality, Cyberpunk NC2077, GT Tachometers, OBS/Streamer On-Air Mic Alert, Active Game Card, Cyber Command.
- **`M01–M10` Media & Audio Visualizers:** Works automatically with **Spotify, Netflix, Prime Video, Disney+, Twitch, YouTube (plus real browser names), Apple Music, Tidal, VLC**, and any Windows 11 SMTC media player! Fetches **real album cover art**, extracts adaptive accent colors, and drives a real **16-band CoreAudio WASAPI speaker equalizer**, vinyl spinner, analog dual VU meters, oscilloscope, and volume/mic mixer.
- **`K01–K10` Combined Cockpits:** Telemetry + Media + Weather + Active App + Clock + Battery all on one screen.
- **`S01–S10` Clocks & Calendars:** Deep neon clock, big digital date, Nixie tubes, analog chronograph, minimalist calendar, 4-city world clock, dual timezone, retro flip clock, binary LED clock, seconds ring.
- **`H01–H10` Worldwide Weather & Atmosphere:** Keyless Open-Meteo global city search (type any city in the world!), 3-day forecast, 12-hour temperature curve (city local timezone!), sunrise/sunset arc, wind & pressure, rain/humidity, day/night radar.
- **`P01–P10` Productivity & Dev Tools:** Live Pomodoro timer, stopwatch with laps, live WPM typing speed & daily keystrokes, custom sticky note, meeting mic monitor, focus quote, PC & keyboard battery, Caps/Num/Layout HUD, key rhythm, developer console.
- **`R01–R10` Retro, Sci-Fi & Aesthetic:** Synthwave Outrun, Matrix rain, GameBoy DMG, Fallout Pip-Boy, Star Trek LCARS, CRT terminal, Vaporwave, MS-DOS BIOS POST, Tokyo cyberpunk, fireworks.
- **`E01–E10` Interactive & Native OSD:** Bongo Cat (reacts to your typing!), pixel aquarium, retro Pong, cyber pet, cozy fireplace, Star Wars warp, audio plasma orb, live key matrix, thermal plasma flame, and **`E10` Native OSD** (pauses live stream cleanly).
- **`F01–F10` 10 Funny / Meme Desk Toys:** Bouncing DVD logo, Nyan Cat rainbow, Turkish Tea ("Çay Hazır!"), "This Is Fine" fire dog, Disco Frog, Pac-Man chase, 404 Brain Not Found BSOD, Infinite 99.9% Loading, Chrome Pixel T-Rex Dino, UFO Cow Abduction.

### 2. Authentic 1:1 VGN × Subor X68 Keyboard, RGB & Fn-Layer Studio
- **Exact Physical Layout:** Built 1:1 from the real VGN × Subor X68 (`INS/PGUP` Row 0, `DEL/PGDN` Row 1, **1.06" TFT Display on Row 2 next to Enter**, left-edge 3-mode hardware switch, and 3 live status LEDs).
- **4 Selectable Colorways:** **VGN × Subor (Original Mint/Purple/Pink/Yellow)**, **Retro Cream**, **Obsidian Dark**, and **Polar White**.
- **21 Hardware RGB Effects + Mode 19 Per-Key RGB Painter:** Paint individual keys directly on the keyboard graphic — streamed live to RAM (`cmd 0x12`, **0 Flash wear**) with instant preview, and saved persistently (`cmd 0x0B`) when you're happy. Switching back to any standard RGB effect cleanly exits live RAM override (`cmd 0x13`).
- **Interactive Fn-Layer Explorer:** Toggle **Show Fn Layer** (`Win` / `Mac`) to highlight and inspect every verified hardware shortcut directly on the keys.
- **Independent Hardware `Params64` Controls:** `WinLock (P[21])`, `WASD ↔ Arrows (P[19])`, `NKRO / 6KRO (P[20])`, `Windows / macOS Mode (P[27])`, `Debounce (P[44])`, and real keyboard battery percentage (`cmd 0x1A` over both USB & 2.4GHz).

### 3. Plug-and-Play Universal PC Hardware Monitor (Works on Any PC)
- **Zero-Config Automatic Mode:** Shows 3 clean status tiles (**CPU**, **GPU**, **RAM / Ping / Keyboard Battery**) right out of the box.
- **Universal CPU Sources:** HWiNFO64 Shared Memory (v1/v2), LibreHardwareMonitor WMI, OpenHardwareMonitor WMI, Lenovo BIOS WMI (auto-gated to Lenovo hardware), and individual ACPI Thermal Zones — plus a collapsible **Advanced Sensor List** for power users.
- **Universal GPU Sources:** NVIDIA NVML v2 + HWiNFO/LHM + Windows DXGI/English PDH (automatically prioritizes discrete RTX/Radeon/Arc GPUs over shared-memory iGPUs!).
- **Beginner-Friendly Setup Helper:** If Windows restricts Ring-0 CPU temperature access on your motherboard, the app provides 1-click download links to free **LibreHardwareMonitor** or **HWiNFO64** and auto-detects them immediately.

### 4. Game Auto-Profiles, Live TFT Toast Pop-ups & Full Feature Toggles
- **Game Auto-Profiles:** Automatically switch the TFT screen (and optionally keyboard RGB + WinLock) when launching games/apps (`cs2`, `valorant`, `league of legends`, `cyberpunk2077`, `witcher3`, `vscode`, or add any running `.exe`). Includes a **4.5s Alt+Tab grace period** so quick Alt+Tabs never wear keyboard Flash.
- **VGN X68 Live TFT Toast Notifications:** Sleek translucent pop-ups on the keyboard screen for Volume, Mic Mute, Caps/Num Lock, Game Profile switches, Thermal Mode, and Battery/AC changes — with configurable duration (`1.5s–5.0s`) and top/bottom dock position.
- **Every Feature Individually Toggleable:** Turn any feature ON or OFF with clear descriptions in **Features & Hotkeys**, customize **6 full-app Accent Themes**, switch between **Türkçe / English / 简体中文** live, use in-game global hotkeys (`Ctrl+Alt+←/→/B/N/P/M`), and export/import `.x68profile` backups.

---

## Verified Hardware `Fn` Shortcuts (VGN × Subor X68)

Verified directly against the official `stock-v0113.bin` firmware keymap table (`f:0x38ED4`):

### Physical Left-Side Mode Switch
| Switch Position | Connection Mode |
| :--- | :--- |
| **Top / BT** | Bluetooth Wireless (`Fn + Z / X / C` for channels 1 / 2 / 3) |
| **Center / USB** | USB-C Wired Mode (required for firmware OTA flashing) |
| **Bottom / 2.4G** | 2.4 GHz Low-Latency Wireless Dongle (`Fn + V` to pair) |

### Key Combinations (`Fn + Key`)
| Combination | Windows Mode | macOS Mode |
| :--- | :--- | :--- |
| `Fn + Esc` | `` ` `` / `~` | `` ` `` / `~` |
| `Fn + 1` .. `Fn + 0`, `-`, `=` | `F1` .. `F12` | `1/2`: Brightness -/+ · `3`: Mission Control · `4`: Launchpad · `5/6`: F5/F6 · `7/8/9`: Prev / Play-Pause / Next · `0/-/+`: Mute / Vol - / Vol + |
| `Fn + Backspace` *(Hold 3s)* | **Factory Reset Settings** | **Factory Reset Settings** |
| `Fn + Z` / `X` / `C` | Switch BT1 / BT2 / BT3 *(Hold 3s to pair)* | Switch BT1 / BT2 / BT3 *(Hold 3s to pair)* |
| `Fn + V` *(Hold 3s)* | **Pair 2.4 GHz Receiver** | **Pair 2.4 GHz Receiver** |
| `Fn + A` / `Fn + S` | Switch to **Windows** / **macOS** Mode | Switch to **Windows** / **macOS** Mode |
| `Fn + W` | Swap **WASD ↔ Arrow Keys** | Swap **WASD ↔ Arrow Keys** |
| `Fn + Win` | Toggle **WinLock** | Toggle **Cmd/Win Lock** |
| `Fn + Tab` | Save **Mode 19 Per-Key RGB** | Save **Mode 19 Per-Key RGB** |
| `Fn + Space` | Interactive **RGB Color Palette Picker** | Interactive **RGB Color Palette Picker** |
| `Fn + Ins` | Cycle **21 RGB Effects** | Cycle **21 RGB Effects** |
| `Fn + Del` | Toggle **RGB Backlight ON / OFF** | Toggle **RGB Backlight ON / OFF** |
| `Fn + ↑` / `Fn + ↓` | **RGB Brightness** `+` / `-` | **RGB Brightness** `+` / `-` |
| `Fn + ←` / `Fn + →` | **RGB Effect Speed** `-` / `+` | **RGB Effect Speed** `-` / `+` |
| `Fn + PgUp` / `Fn + PgDn` | Stock: Prev/Next Screen · **v13 Pro: Locked to OSD** | Stock: Prev/Next Screen · **v13 Pro: Locked to OSD** |

---

## Custom Firmware v13 Pro (`stock-v0113-TR-v13.bin`) & Anti-Brick Safety

**VGN X68 Hub v5.0** embeds **4 verified firmwares** (including the untouched official factory stock `stock-v0113.bin` for 1-click restoration at any time):

| Firmware Binary | Telink CRC32 | Recommended Use & Key Improvements |
| :--- | :--- | :--- |
| **`stock-v0113-TR-v13.bin`** *(Recommended)* | `0xEE1A21CE` | **RLE16 Turbo (4.7×–24.4× faster live streaming)** + **OSD-Only Lock** (removes glitchy secondary screens & `Fn+PgUp/PgDn` conflicts) + **BT/2.4GHz RTC Clock Reset Guard** (`PCF8563 VL` bit check) + 12s live TTL + 0 Flash wear |
| `stock-v0113-TR-v12.bin` | `0x4A1F6260` | RLE16 Turbo live streaming (keeps stock multi-page cycling) |
| `stock-v0113-TR-v11.bin` | `0x848E2B3B` | Raw live framebuffer streaming |
| `stock-v0113.bin` *(Factory Stock)* | `0x14961BE6` | 100% unmodified official VGN v0113 factory firmware (1-click restore) |

### Built-In 5-Layer Anti-Brick Protection
1. **USB Wired Only (`PID 5055 / MI_02`)** — Flashing over 2.4GHz or Bluetooth is strictly blocked in code.
2. **Pre-Flash 5-Point Hard Verification** — Validates exact size (`236,916 B`), reset vector (`c.j 0x20000028`), `KNLT` magic header, VGN X68 `VID 320F / PID 5055`, and Telink CRC32 before sending a single packet.
3. **Guided Pre-Flight Checklist Dialog** — Clearly shows current vs target firmware, verified CRC32, what changes, warns if you already have the same version installed, and requires explicit confirmation before flashing.
4. **Exclusive OTA Lock** — Automatically pauses all live TFT, RGB, battery, and clock HID traffic during the ~12-second update.
5. **1-Click Factory Stock Recovery** — Official `stock-v0113.bin` is always embedded inside the app.

### Hardware Tip: Keeping Clock Accurate When Switching to 2.4GHz / Bluetooth
VGN X68's `PCF8563` RTC chip has no separate coin battery; the center `USB` switch disconnects the internal battery. To preserve time to the second when unplugging:
1. **First slide the left-side switch from `USB` to `2.4G` or `BT`** while USB-C is still plugged in.
2. **Then unplug the USB-C cable.**
3. With **Firmware v13 Pro**, cold boot checks the `VL` flag so valid RTC time is never overwritten, and the Hub automatically syncs time on every USB/2.4GHz connection.

---

## Installation (1-Click Installer)

1. Download **`VGN_X68_Hub_Setup.exe`** from the [**Latest Release**](https://github.com/selcukenes0/vgn-x68-hub/releases/latest) (Windows 10/11 64-bit).
2. Run the installer — it installs cleanly to `C:\Program Files\VGN X68 Hub\`, configures elevated system-tray auto-start (works on battery too), and creates Desktop & Start Menu shortcuts.
3. *(First time only)* Open the **Firmware & Settings** tab → connect VGN X68 via USB-C cable with left switch on **`USB`** → select **`v13 Pro`** → follow the 4-step guided checklist (~12 seconds).
4. Done! Now switch between all **160 unique live screens** anytime over **USB Wired** or **2.4GHz Wireless** with zero reflashing.

> **Note:** On **v4.2 PRO**, if you already have `Firmware v13 Pro` installed, you do **not** need to re-flash the keyboard — just update the PC app!

---

## FAQ & Troubleshooting

- **Why is my CPU temperature showing `--°C`?**  
  Modern Windows blocks direct Ring-0 CPU sensor reads without a signed kernel driver. Simply install and run free [**LibreHardwareMonitor**](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/releases) or [**HWiNFO64**](https://www.hwinfo.com/download/) *(enable Shared Memory Support in HWiNFO settings)* — VGN X68 Hub detects them automatically on **any Intel or AMD PC**!
- **Does it work over 2.4GHz Wireless?**  
  **Yes!** Live TFT screens, RLE16 Turbo compression, RGB control, keyboard battery (`cmd 0x1A`), and clock sync all work seamlessly over both **USB Wired** and **2.4GHz Wireless**. *(Bluetooth HID does not expose VGN's vendor screen interface, and Firmware OTA requires USB Wired for safety.)*
- **Does live screen streaming wear out the keyboard's Flash memory?**  
  **No — 0 Flash wear!** Every live screen frame (`cmd 0x81`) and live Per-Key RGB brush stroke (`cmd 0x12`) writes strictly to volatile SRAM.

---

## Building from Source (Zero External Tools Required!)

Windows 10/11 already includes the 64-bit `.NET Framework 4.x` C# compiler (`csc.exe`) — **no Visual Studio or NuGet needed**:

```powershell
git clone https://github.com/selcukenes0/vgn-x68-hub.git
cd vgn-x68-hub
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

Outputs `dist\VGN_X68_Hub.exe` and `dist\VGN_X68_Hub_Setup.exe` in ~3 seconds.

---

## Disclaimer & License

> This is an independent open-source community project and is not affiliated with VGN, ATK, or Subor. While Firmware v13 Pro has been RV32-simulated, independently safety-audited, and CRC32-verified, flashing custom firmware is always performed at your own risk.

Designed & built with care by **Selçuk Enes Emik** — Free for everyone under the [MIT License](LICENSE).  
If this brought your **VGN X68** back to life, consider giving the repo a ⭐ Star!
