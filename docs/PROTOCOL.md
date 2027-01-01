# VGN X68 HID & Firmware Protocol Notes

Technical reference for developers, OpenRGB/QMK contributors, and Linux/macOS port authors researching the **VGN X68** (`VGN × Subor / 小霸王 X68`, Telink `TLSR921x`).

## USB & Wireless Identifiers
- **Vendor ID:** `0x320F`
- **USB Wired PID:** `0x5055` (firmware OTA interface: `MI_02`)
- **2.4GHz Receiver PID:** `0x5088`
- **Display:** 1.06-inch `160×96` RGB565 TFT

## Key Vendor Commands
- **`cmd 0x81`** — Live TFT RAM framebuffer packet (with RLE16 compression on `v12`/`v13`; volatile SRAM, 0 flash wear)
- **`cmd 0x12`** — Live per-key RGB stream (volatile SRAM, 0 flash wear)
- **`cmd 0x13`** — Exit live per-key RAM override (return to hardware RGB effect)
- **`cmd 0x0B`** — Persist Mode 19 per-key RGB map to flash
- **`cmd 0x1A`** — Read keyboard battery percentage and charge state (USB & 2.4GHz)

## Firmware Binaries & Checksums
| File | Size | Telink CRC32 | SHA-256 |
| :--- | :--- | :--- | :--- |
| `stock-v0113-TR-v13.bin` | `236,916 B` | `0xEE1A21CE` | `9AB643F20D803BAB6D90C09CCD36561821DB5F8EE1868112C5EB0063C2258951` |
| `stock-v0113-TR-v12.bin` | `236,916 B` | `0x4A1F6260` | `ED36C4E6AF31A92FE0E7EFEDA386A83B1AE010FACA1D6CF4FA27E2EB0D9C38FD` |
| `stock-v0113-TR-v11.bin` | `236,916 B` | `0x848E2B3B` | `11DA3A10A5852582CF3132A3712DD53C72008503A0E36A88D2807F6FFF090F1C` |
| `stock-v0113.bin` | `236,916 B` | `0x14961BE6` | `791AE619FB2D7DBE44203192BD42B07073029701AD9AD6363032176559136273` |

## Known Hardware Behavior
- **RTC (`PCF8563`):** The X68 does not have a dedicated coin cell. Slide the left-side mode switch from `USB` to `2.4G` or `BT` **before** unplugging the USB-C cable so the RTC keeps time across the transition.
- **`Fn + Del` on `v13`:** Does not change any byte in `Params64` on live reads, so host software cannot detect the toggle while `cmd 0x12` Live RGB is streaming.
- Full implementation: [`src/X68Protocol.cs`](../src/X68Protocol.cs).
