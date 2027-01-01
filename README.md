# VGN X68 Hub

Open-source Windows 10/11 control app and custom firmware suite for the **VGN X68** (`VGN × Subor / 小霸王 X68`) mechanical keyboard.

> **English** | [Türkçe](README.tr.md) | [简体中文](README.zh-CN.md)

[![Latest Release](https://img.shields.io/github/v/release/selcukenes0/vgn-x68-hub?color=00D9B5&label=Download)](https://github.com/selcukenes0/vgn-x68-hub/releases/latest)
[![Build](https://github.com/selcukenes0/vgn-x68-hub/actions/workflows/build.yml/badge.svg)](https://github.com/selcukenes0/vgn-x68-hub/actions/workflows/build.yml)
[![Platform](https://img.shields.io/badge/Windows-10%2F11%20x64-1A1E26)](https://github.com/selcukenes0/vgn-x68-hub/releases/latest)
[![License](https://img.shields.io/badge/License-MIT-1A1E26)](LICENSE)

Official VGN / ATK software no longer properly supports the X68. This tool replaces it with a single standalone app — no external DLLs, no account, no runtime installers — to manage the **1.06" 160×96 TFT screen**, **RGB lighting**, **hardware flags**, and **firmware updates**.

Website & quick overview: **https://selcukenes0.github.io/vgn-x68-hub/**

---

## Screenshots

![VGN X68 Hub v5.1 Windows control app dashboard showing interactive keyboard layout and live telemetry](docs/app_dashboard_v5.png)

<p float="left">
  <img src="docs/app_rgb_gallery_v5.png" width="49%" alt="VGN X68 50 live RGB lighting modes visual gallery with pulsing WinLock alert" />
  <img src="docs/app_pomodoro_v5.png" width="49%" alt="VGN X68 Hub Pomodoro and Focus timer tab with global hotkeys and task list" />
</p>

![VGN X68 15 new vibrant color-backdrop TFT themes W01-W15](docs/w_15_colorful_v51.png)

<details>
<summary>View sample TFT display themes</summary>

![VGN X68 1.06 inch 160x96 TFT display custom themes overview](docs/all_160_screens.png)
![VGN x Subor X68 interactive stage and desk toy TFT screens](docs/showcase_funny_10.png)

</details>

---

## Features

- **270 TFT screens (18 categories × 15):** Includes **15 new vibrant color-backdrop themes (`W01–W15`)** plus a **TFT Backdrop Tint** filter that replaces dead pure-black pixels on legacy screens to eliminate IPS backlight bleed. Hardware telemetry, media & album art (Spotify, YouTube, Netflix, VLC, and browser detection), 16-band CoreAudio visualizer, clocks, Open-Meteo weather, brand/LOQ themes, retro displays, and desk toys. Streamed straight to RAM (`0` flash wear).
- **50 Live Hub RGB modes (`cmd 0x12`):** Inline 3-column visual gallery with speed, brightness, **lock indicator** (pulsing red WinLock key with dimmed neighbors), and instant `Ctrl+Alt+L` toggle.
- **Hardware RGB & `Params64` sync:** 21 built-in effects, Mode 19 per-key painting, `WinLock`, `WASD ↔ Arrows`, `NKRO/6KRO`, `Win/Mac` mode, debounce, and battery readout (`cmd 0x1A`). Physical key changes stay synced with the UI.
- **Non-overlapping status strip & toast pop-ups:** Dedicated 10px bar showing `WIN/MAC`, `WIN:LOCK`, `CAPS`, `USB/2.4G`, and battery %. On-screen pop-ups for volume, mic mute, locks, and media switches.
- **Pomodoro & Focus tab:** `15/3`, `25/5`, `50/10`, `90/20` presets, daily goal tracker, 20-20-20 eye-break reminder, persistent To-Do list, and tray menu controls.
- **Horizontal studio UI & languages:** Dark layout (`#0E1013` / `#00D9B5`) using Windows 11 `Segoe UI Variable Text`, with live **EN / TR / 中文** switching.

---

## Installation

1. Download **`VGN_X68_Hub_Setup.exe`** (or portable **`VGN_X68_Hub.exe`**) from [Releases](https://github.com/selcukenes0/vgn-x68-hub/releases/latest).
2. Run the installer (installs to `C:\Program Files\VGN X68 Hub\` with optional tray auto-start).
3. *(First time only)* Open **Settings → Firmware**, connect via **`USB`** cable, and flash **`v13`** (~12s). If `v13` is already installed, you do not need to re-flash.

> If Windows SmartScreen warns about an *"Unknown publisher"*, click **More info → Run anyway**. Every release is built from the open source via [GitHub Actions](https://github.com/selcukenes0/vgn-x68-hub/actions) with SHA-256 checksums published in the release notes.

---

## Troubleshooting & FAQ

- **VGN X68 driver not working / VGN HUB X68 not detected?**  
  Legacy VGN / ATK Hub clients often fail to detect the X68 on Windows 10/11. VGN X68 Hub connects directly over USB (`VID 320F / PID 5055`) and 2.4GHz (`PID 5088`) HID interfaces with no extra drivers required.
- **Looking for VGN X68 GIF / TFT screen software?**  
  This app replaces the stock screen uploader with 270 live, RAM-streamed 160×96 TFT themes (including 15 vibrant color-backdrop themes) that run 24/7 with **0 flash wear**.
- **Does it support Subor X68 firmware (`stock-v0113.bin`) recovery?**  
  Yes. Four verified firmware binaries are embedded inside the app, including the untouched official `stock-v0113.bin` for 1-click rollback over USB Wired mode.
- **Why does `Fn + Del` not turn off Live Hub RGB?**  
  On `v13` firmware, `Fn + Del` is not exposed in `Params64`, so the app cannot detect it while Live Hub RGB is active. Use **`Ctrl + Alt + L`** or the **On/Off** button in the RGB tab.
- **Why is CPU temperature showing `--°C`?**  
  No kernel (`Ring0`) driver is bundled for anti-cheat safety. Run [LibreHardwareMonitor](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/releases) or [HWiNFO64](https://www.hwinfo.com/download/) (with Shared Memory enabled) and the app detects it automatically.
- **What does `PING` measure?**  
  ICMP latency to `1.1.1.1` (Cloudflare DNS).
- **Türkçe arayanlar için (VGN X68 sürücü çalışmıyor / VGN X68 ekran GIF ayarlama):**  
  Detaylı Türkçe rehber, kurulum ve kısayollar için [README.tr.md](README.tr.md) dosyasına göz atabilirsiniz.

---

## Hotkeys

### Global App Hotkeys
| Shortcut | Action |
| :--- | :--- |
| `Ctrl + Alt + L` | Toggle Live Hub RGB on / off |
| `Ctrl + Alt + P` | Start / pause Pomodoro |
| `Ctrl + Alt + Shift + P` | Switch to / from P01 Pomodoro screen |
| `Ctrl + Alt + Shift + S / A / R` | Skip phase / +5 min / Reset |
| `Ctrl + Alt + ← / →` | Previous / next screen |
| `Ctrl + Alt + B` | Dim screen |
| `Ctrl + Alt + N` | Native OSD |
| `Ctrl + Alt + M` | Toggle mic mute |

### Verified Keyboard `Fn` Shortcuts (`stock-v0113`)
| Keys | Windows | macOS |
| :--- | :--- | :--- |
| `Fn + 1..0, -, =` | `F1..F12` | Brightness, Mission Control, Media, Volume |
| `Fn + A` / `Fn + S` | Windows / macOS mode | Windows / macOS mode |
| `Fn + W` | `WASD ↔ Arrows` | `WASD ↔ Arrows` |
| `Fn + Win` | WinLock | Cmd/Win lock |
| `Fn + Z / X / C` | BT1 / BT2 / BT3 *(hold 3s: pair)* | BT1 / BT2 / BT3 *(hold 3s: pair)* |
| `Fn + V` *(hold 3s)* | 2.4GHz pairing | 2.4GHz pairing |
| `Fn + Ins / Space / Tab` | Cycle effect / Color / Save Mode 19 | Cycle effect / Color / Save Mode 19 |
| `Fn + ↑ / ↓` | RGB brightness | RGB brightness |
| `Fn + ← / →` | RGB speed | RGB speed |
| `Fn + Del` | Hardware RGB on/off | Hardware RGB on/off |
| `Fn + Backspace` *(hold 3s)* | Factory reset | Factory reset |

---

## Firmware (`v13`) & Checksums

Flashing is restricted to **USB Wired** (`PID 5055 / MI_02`) with size, reset vector, header, and CRC32 checks before sending data. To keep the clock accurate when unplugging, slide the left switch to `2.4G` or `BT` **before** removing the USB-C cable.

| File | Telink CRC32 | SHA-256 | Notes |
| :--- | :--- | :--- | :--- |
| **`stock-v0113-TR-v13.bin`** | `0xEE1A21CE` | `9AB643F20D803BAB6D90C09CCD36561821DB5F8EE1868112C5EB0063C2258951` | RLE16 fast streaming, OSD lock, BT/2.4G RTC clock guard |
| `stock-v0113-TR-v12.bin` | `0x4A1F6260` | `ED36C4E6AF31A92FE0E7EFEDA386A83B1AE010FACA1D6CF4FA27E2EB0D9C38FD` | RLE16 fast streaming (keeps stock multi-page cycle) |
| `stock-v0113-TR-v11.bin` | `0x848E2B3B` | `11DA3A10A5852582CF3132A3712DD53C72008503A0E36A88D2807F6FFF090F1C` | Raw live framebuffer |
| `stock-v0113.bin` | `0x14961BE6` | `791AE619FB2D7DBE44203192BD42B07073029701AD9AD6363032176559136273` | Original factory stock firmware |

---

## Build from Source

No Visual Studio or NuGet required — Windows 10/11 ships `csc.exe`:

```powershell
git clone https://github.com/selcukenes0/vgn-x68-hub.git
cd vgn-x68-hub
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

Outputs `dist\VGN_X68_Hub.exe` and `dist\VGN_X68_Hub_Setup.exe`.

---

## License

Independent community project; not affiliated with VGN, ATK, or Subor. Flashing custom firmware is at your own risk.

[MIT License](LICENSE) — free to use, modify, and share. Created by **Selçuk Enes Emik**.
