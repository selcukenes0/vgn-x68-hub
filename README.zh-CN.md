# VGN X68 Hub

面向 **VGN X68**（`VGN × 小霸王 X68`）机械键盘的开源 Windows 10/11 控制中心与定制固件套装。

> [English](README.md) | [Türkçe](README.tr.md) | **简体中文**

[![最新版本](https://img.shields.io/github/v/release/selcukenes0/vgn-x68-hub?color=00D9B5&label=下载)](https://github.com/selcukenes0/vgn-x68-hub/releases/latest)
[![Build](https://github.com/selcukenes0/vgn-x68-hub/actions/workflows/build.yml/badge.svg)](https://github.com/selcukenes0/vgn-x68-hub/actions/workflows/build.yml)
[![平台](https://img.shields.io/badge/Windows-10%2F11%20x64-1A1E26)](https://github.com/selcukenes0/vgn-x68-hub/releases/latest)
[![协议](https://img.shields.io/badge/License-MIT-1A1E26)](LICENSE)

官方 VGN / ATK 客户端已不再完整支持 X68。本项目提供单个独立程序（无外部 DLL、无需账号、零运行库依赖），集中管理 **1.06" 160×96 TFT 小屏**、**RGB 灯效**、**硬件参数**与**固件升级**。

---

## 界面预览

![VGN X68 Hub v5.1 Windows 控制软件主界面与键盘实时布局](docs/app_dashboard_v5.png)

<p float="left">
  <img src="docs/app_rgb_gallery_v5.png" width="49%" alt="VGN X68 50 种动态 RGB 灯效图库与 WinLock 红色脉冲提示" />
  <img src="docs/app_pomodoro_v5.png" width="49%" alt="VGN X68 Hub 番茄钟与专注页全局快捷键与任务清单" />
</p>

<details>
<summary>查看 TFT 屏幕主题示例</summary>

![VGN X68 1.06 寸 160x96 TFT 小屏自定义主题总览](docs/all_160_screens.png)
![VGN x 小霸王 X68 交互界面与桌面玩具屏](docs/showcase_funny_10.png)

</details>

---

## 功能概览

- **270 款 TFT 屏幕（18 分类 × 15）：** 新增 **15 款绚丽彩色背景主题（`W01–W15`）** 及 **TFT 背景色调**滤镜，将旧屏幕纯黑背景转为柔和渐变，避免 TFT 漏光发蓝。支持硬件监控、媒体专辑封面、16 段 CoreAudio 实时频谱、时钟、Open-Meteo 天气、品牌主题与桌面小游戏。直写 RAM（`0` 闪存损耗）。
- **50 种动态 Hub RGB 灯效（`cmd 0x12`）：** 内嵌 3 列可视化图库，支持速度、亮度、**锁定键提示**（WinLock 时红灯脉冲，邻键调暗）与 `Ctrl+Alt+L` 一键开关。
- **内置 RGB 与硬件同步：** 21 种内置灯效、模式 19 单键涂色、`WinLock`、`WASD ↔ 方向键`、`NKRO/6KRO`、`Win/Mac` 模式、防抖及电量读取 (`cmd 0x1A`)。实体按键改动与界面双向同步。
- **独立状态栏与弹窗通知：** 独立 10px 状态条显示 `WIN/MAC`、`WIN:LOCK`、`CAPS`、`USB/2.4G` 与电量；音量、静音、锁定键与切歌时弹出提示。
- **番茄钟与专注页：** `15/3`、`25/5`、`50/10`、`90/20` 预设、每日目标、20-20-20 护眼提醒、持久化待办列表与托盘菜单。
- **水平深色界面与多语言：** 深色布局 (`#0E1013` / `#00D9B5`)，使用 Windows 11 `Segoe UI Variable Text`，支持 **中文 / EN / TR** 实时切换。

---

## 安装

1. 前往 [Releases](https://github.com/selcukenes0/vgn-x68-hub/releases/latest) 下载 **`VGN_X68_Hub_Setup.exe`**（或便携版 **`VGN_X68_Hub.exe`**）。
2. 运行安装程序（默认安装至 `C:\Program Files\VGN X68 Hub\`，可选开机托盘自启）。
3. *（仅首次）* 在 **设置 → 固件** 中通过 **`USB`** 有线连接刷入 **`v13`**（约 12 秒）。已安装 `v13` 无需重复刷写。

> 若 Windows SmartScreen 提示“未知发布者”，点击 **更多信息 → 仍要运行** 即可。

---

## 常见问题

- **VGN X68 驱动无法使用 / VGN Hub 无法识别小霸王 X68？**  
  本软件直接通过 USB (`VID 320F / PID 5055`) 和 2.4GHz (`PID 5088`) HID 接口通信，无需安装旧版 VGN / ATK 客户端。
- **可以随时刷回原厂 `stock-v0113.bin` 固件吗？**  
  可以。程序内置未修改的官方 `stock-v0113.bin`，USB 有线模式下支持一键恢复。
- **动态 Hub RGB 开启时 `Fn + Del` 无反应怎么办？**  
  `v13` 固件不会将 `Fn + Del` 状态写入 `Params64`，请使用 **`Ctrl + Alt + L`** 或界面上的**开关按钮**。
- **CPU 温度显示 `--°C` 怎么办？**  
  为反作弊安全不内置内核 (`Ring0`) 驱动；运行 [LibreHardwareMonitor](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/releases) 或 [HWiNFO64](https://www.hwinfo.com/download/)（开启 Shared Memory）即可自动识别。
- **`PING` 指标测量什么？**  
  至 `1.1.1.1`（Cloudflare DNS）的 ICMP 延迟。

---

## 固件（`v13`）与校验值

刷写仅限 **USB 有线模式** (`PID 5055 / MI_02`)。拔线前**先**将左侧开关拨到 `2.4G` 或 `BT` 可保持时钟准确。

| 文件 | Telink CRC32 | SHA-256 | 说明 |
| :--- | :--- | :--- | :--- |
| **`stock-v0113-TR-v13.bin`** | `0xEE1A21CE` | `9AB643F20D803BAB6D90C09CCD36561821DB5F8EE1868112C5EB0063C2258951` | RLE16 快速传输、纯 OSD 锁定、蓝牙/2.4G 时钟保护 |
| `stock-v0113-TR-v12.bin` | `0x4A1F6260` | `ED36C4E6AF31A92FE0E7EFEDA386A83B1AE010FACA1D6CF4FA27E2EB0D9C38FD` | RLE16 快速传输（保留多页切屏） |
| `stock-v0113-TR-v11.bin` | `0x848E2B3B` | `11DA3A10A5852582CF3132A3712DD53C72008503A0E36A88D2807F6FFF090F1C` | 基础实时帧缓冲 |
| `stock-v0113.bin` | `0x14961BE6` | `791AE619FB2D7DBE44203192BD42B07073029701AD9AD6363032176559136273` | 原厂官方固件 |

---

## 从源码编译

```powershell
git clone https://github.com/selcukenes0/vgn-x68-hub.git
cd vgn-x68-hub
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

---

## 协议

独立社区项目，与 VGN / ATK / 小霸王官方无关。刷写定制固件需自行承担风险。[MIT 协议](LICENSE) — 作者：**Selçuk Enes Emik**。
