# Security Policy

## Scope & Anti-Cheat Safety
- **No kernel driver (`Ring0`)**: VGN X68 Hub runs strictly in user mode using standard Windows HID APIs. It does not inject into games, hook processes, or load unsigned drivers.
- **Open-source builds**: Compiled directly from source using Windows' built-in `csc.exe` via `build.ps1` and [GitHub Actions](https://github.com/selcukenes0/vgn-x68-hub/actions).
- **Unsigned installer**: Open-source releases do not include a paid EV/OV code-signing certificate, so Windows SmartScreen may show an *Unknown publisher* warning. Always verify SHA-256 checksums against the release notes.

## Firmware Safety & Recovery
- OTA flashing is restricted to **USB Wired mode** (`PID 5055 / MI_02`).
- Size (`236,916 B`), reset vector, header (`KNLT`), VID/PID, and Telink CRC32 are validated before sending packets.
- The untouched factory image **`stock-v0113.bin`** (CRC32 `0x14961BE6`) is embedded in the app for rollback.

## Reporting a Vulnerability
Please report security issues or reproducible firmware bugs by opening a GitHub Issue (without posting private tokens or personal data).
