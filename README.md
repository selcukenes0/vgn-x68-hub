# VGN X68 Hub v4.0 PRO & Custom Firmware v13

> **English** | [Türkçe (README.tr.md)](README.tr.md) | [简体中文 (README.zh-CN.md)](README.zh-CN.md)

**A modern, zero-dependency, open-source control center and custom firmware suite for the VGN X68 mechanical keyboard (Telink TLSR921x, VID `320F` / PID `5055`).**

Replaces the limited legacy VGN driver with **110 live TFT screens**, an **interactive 68-key VGN X68 RGB & Fn-Layer Studio**, **universal PC hardware sensor support**, **per-game automatic screen/RGB profiles**, **live TFT toast notifications**, and **Firmware v13 Pro** (RLE16 5×–24× faster streaming, OSD-only screen lock, and BT/2.4GHz RTC clock reset protection) — all in a single native 64-bit Windows executable with **0 external DLLs** and **0 Flash wear**.

![All 110 Live OSD Screens](docs/all_110_screens.png)

---

## Highlights

- **110 Systematic Live TFT Screens (`11 Categories × 10 Screens`)** — rendered live on PC and streamed directly to RAM (`0 Flash wear`):
  - `T01–T10` Telemetry & Hardware Pro (CPU/GPU rings, dual sparklines, heat spectrum, fan/power, network/ping)
  - `O01–O10` OEM & Brand Cockpits (Lenovo LOQ, VGN X68 Heritage, Razer Chroma, SteelSeries, Corsair, Minimalist)
  - `G01–G10` Gaming & Esports HUDs (F1 Pit, CS2 Tactical, Valorant Spike, MOBA Timer, RPG/Cyberpunk, Streamer Mic)
  - `M01–M10` Media & Audio Visualizers (Spotify / YouTube / Chrome real album cover + 16-band CoreAudio WASAPI EQ + VU meters)
  - `K01–K10` Combined Cockpits (Telemetry + Media + Weather + Active App + Clock)
  - `S01–S10` Clocks & Calendars (Nixie tubes, Analog Chrono, World Clocks, Flip Clock, Binary LED)
  - `H01–H10` Weather & Atmosphere (Worldwide Open-Meteo city search, 3-day forecast, 12-hour curve, sun arc, wind/rain)
  - `P01–P10` Productivity & Dev Tools (Pomodoro, Stopwatch, Live WPM, Sticky Note, Countdown, Lock Keys, Dev Terminal)
  - `R01–R10` Retro, Sci-Fi & Aesthetic (Synthwave, Matrix, GameBoy, Pip-Boy, Star Trek LCARS, Vaporwave, MS-DOS)
  - `E01–E10` Interactive & Live Animation (Bongo Cat, Aquarium, Pong, Cyber Dog, Fireplace, Live 68-Key Heatmap, Native OSD)
  - `F01–F10` **10 Funny / Meme Desk Toys** (DVD Bounce, Nyan Cat, Turkish Tea, "This Is Fine", Disco Frog, Pac-Man, 404 BSOD, Infinite 99.9% Loading, Chrome Dino, UFO Cow Abduction)
- **Interactive 68-Key VGN X68 RGB & Fn-Layer Studio**
  - Hardware-accurate 68-key VGN X68 layout with live 21-mode RGB preview & embedded live TFT mirror.
  - **Mode 19 Per-Key RGB Painter:** paint individual keys live in RAM (`cmd 0x12`, 0 Flash wear) and save to keyboard (`cmd 0x0B`).
  - **Interactive Fn-Layer Explorer:** toggle `Fn` / `Win` / `Mac` preview to see every verified hardware shortcut on the keyboard.
  - **Full Hardware `Params64` Controls:** `WinLock`, `WASD ↔ Arrows`, `NKRO / 6KRO`, `Win / Mac OS Mode`, `Debounce`, RGB brightness/speed/direction, and real keyboard battery readout (`cmd 0x1A`).
- **Universal PC Sensor Selector (Works on ANY Windows 10/11 PC)**
  - Auto-discovers and lets users manually pick their preferred CPU/GPU sensor source: **HWiNFO64 Shared Memory (v1/v2)**, **LibreHardwareMonitor WMI**, **OpenHardwareMonitor WMI**, **Lenovo WMI** (auto-gated to Lenovo hardware), **ACPI Thermal Zones**, **NVIDIA NVML v2**, and **DXGI + English PDH** (AMD Radeon, Intel Arc/iGPU, NVIDIA).
- **VGN X68 Live TFT Toast Notifications & Game Auto-Profiles**
  - Instant pop-up banners on the keyboard TFT for Volume, Mic Mute, Caps/Num Lock, Game Profile switches, Thermal Mode, and Battery/AC changes.
  - Automatic screen & RGB switching per running game/app (`cs2`, `valorant`, `league of legends`, `cyberpunk2077`, `witcher3`, `vscode`, etc. + custom rules).
- **Every Feature Has Its Own ON/OFF Toggle + Description** in the **Features & Toggles** page, plus 3-language UI (**Türkçe / English / 简体中文**), 6 accent themes, global hotkeys, idle dimming, and profile export/import.

![10 Funny Desk Toys & Interactive 68-Key Stage](docs/showcase_funny_10.png)

---

## Firmware v13 Pro (`stock-v0113-TR-v13.bin`) & Brick Safety

`VGN_X68_Hub.exe` embeds **4 verified firmwares** (including factory original `stock-v0113.bin` for 1-click restore):

| Firmware | CRC32 (Telink) | Key Changes |
| :--- | :--- | :--- |
| **`stock-v0113-TR-v13.bin`** *(Recommended)* | `0xEE1A21CE` | **RLE16 Turbo (4.7×–24.4× faster)** + **OSD-Only Lock** (removes broken secondary screens & `Fn+PgUp/PgDn` conflicts) + **BT/2.4GHz RTC Clock Reset Guard** (`PCF8563 VL` bit check) + Turkish native OSD + 12s live TTL |
| `stock-v0113-TR-v12.bin` | `0x4A1F6260` | RLE16 Turbo + Turkish native OSD (keeps multi-page cycling) |
| `stock-v0113-TR-v11.bin` | `0x848E2B3B` | Raw live framebuffer + Turkish native OSD |
| `stock-v0113.bin` *(Factory Stock)* | `0x14961BE6` | Unmodified official VGN v0113 factory firmware (1-click restore) |

### Anti-Brick Protections Built Into the Flasher
1. **USB Wired Only (`PID 5055 / MI_02`)** — wireless/2.4GHz flashing is hard-blocked.
2. **Pre-Flash 5-Point Verification** — strictly validates exact size (`236,916 B`), reset vector (`c.j 0x20000028`), `KNLT` header magic, VGN X68 `VID 320F / PID 5055`, and Telink CRC32 before sending a single OTA packet.
3. **Exclusive OTA Mutex** — automatically pauses all live screen/RGB/clock HID traffic during flashing.
4. **Hardware Clock Tip (BT / 2.4GHz Switch):** VGN X68's `PCF8563` RTC has no separate coin cell; the center `USB` switch position disconnects the internal battery. To keep time to the second when going wireless, **slide the switch from `USB` to `2.4G` or `BT` BEFORE unplugging the USB-C cable**. On Firmware v13, the RTC guard prevents false clock wipes on reboot, and the Hub auto-syncs the clock instantly on every USB/2.4GHz connection.

---

## Verified Hardware `Fn` Shortcuts (VGN X68)

| Combination | Action | Combination | Action |
| :--- | :--- | :--- | :--- |
| `Fn + 1 / 2 / 3` | Bluetooth 1 / 2 / 3 (hold 3s to pair) | `Fn + \` | Cycle 21 RGB Modes |
| `Fn + 4` | 2.4 GHz Wireless Mode | `Fn + Tab` | Cycle RGB Color / Rainbow |
| `Fn + 5` | USB Wired Mode | `Fn + ↑ / ↓` | RGB Brightness +/- |
| `Fn + Win` | Toggle WinLock | `Fn + ← / →` | RGB Speed / Direction |
| `Fn + W` | Swap WASD ↔ Arrow Keys | `Fn + A / S` | Windows / macOS Layout |
| `Fn + Space` (3s) | Factory Reset Settings | `Fn + Esc` | `~` / `` ` `` |

---

## Installation & Building from Source

### Option 1: Single-File Installer (Recommended)
1. Download and run **`dist/VGN_X68_Hub_Setup.exe`** (Windows 10/11 x64).
2. Installs to `C:\Program Files\VGN X68 Hub\`, registers elevated auto-start in system tray (for accurate CPU sensor reading), and creates Start Menu / Desktop shortcuts.
3. Open **Firmware & Settings** tab → connect VGN X68 via USB-C cable → flash **`v13 Pro`** (1-click, ~15 seconds).

### Option 2: Build Yourself (0 External Tools Needed!)
Windows 10/11 already includes the `.NET Framework 4.x x64` C# compiler:
```powershell
git clone https://github.com/selcukenes0/vgn-x68-hub.git
cd vgn-x68-hub
.\build.ps1
```

---

## Disclaimer & License

> This is an independent community open-source project and is not affiliated with VGN / VXE. While Firmware v13 has been RV32-simulated, independently safety-audited, and CRC-verified, flashing custom firmware is always performed at your own risk.

Created by **Selçuk Enes Emik** — Released under the [MIT License](LICENSE).
