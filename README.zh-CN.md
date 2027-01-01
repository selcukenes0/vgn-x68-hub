# VGN X68 Hub

面向 **VGN X68**（`VGN × 小霸王 X68`）机械键盘的开源 Windows 10/11 控制中心与定制固件套装。

> [Türkçe](README.md) | [English](README.en.md) | **简体中文**

[![最新版本](https://img.shields.io/github/v/release/selcukenes0/vgn-x68-hub?color=00D9B5&label=下载)](https://github.com/selcukenes0/vgn-x68-hub/releases/latest)
[![平台](https://img.shields.io/badge/Windows-10%2F11%20x64-1A1E26)](https://github.com/selcukenes0/vgn-x68-hub/releases/latest)
[![协议](https://img.shields.io/badge/License-MIT-1A1E26)](LICENSE)

官方 VGN / ATK 客户端已不再完整支持 X68。本项目提供单个独立程序（无外部 DLL、无需账号、零运行库依赖），集中管理 **1.06" 160×96 TFT 小屏**、**RGB 灯效**、**硬件参数**与**固件升级**。

---

## 界面预览

![VGN X68 Hub v5.0 主界面](docs/app_dashboard_v5.png)

<p float="left">
  <img src="docs/app_rgb_gallery_v5.png" width="49%" alt="50 种动态 RGB 图库" />
  <img src="docs/app_pomodoro_v5.png" width="49%" alt="番茄钟与专注标签页" />
</p>

<details>
<summary>查看 TFT 屏幕示例</summary>

![TFT 屏幕示例](docs/all_160_screens.png)
![X68 舞台与桌面玩具屏](docs/showcase_funny_10.png)

</details>

---

## 功能概览

- **255 款 TFT 屏幕（17 分类 × 15）：** 硬件监控、媒体专辑封面（Spotify / YouTube / Netflix / VLC 及浏览器识别）、16 段 CoreAudio 实时频谱、时钟、Open-Meteo 天气、品牌主题、复古与桌面小游戏。直写 RAM（`0` 闪存损耗）。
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

## 快捷键

### 全局应用快捷键
| 快捷键 | 功能 |
| :--- | :--- |
| `Ctrl + Alt + L` | 动态 Hub RGB 开关 |
| `Ctrl + Alt + P` | 番茄钟 开始 / 暂停 |
| `Ctrl + Alt + Shift + P` | 切换 / 返回 P01 番茄钟屏 |
| `Ctrl + Alt + Shift + S / A / R` | 跳过阶段 / +5 分钟 / 重置 |
| `Ctrl + Alt + ← / →` | 上一屏 / 下一屏 |
| `Ctrl + Alt + B` | 屏幕变暗 |
| `Ctrl + Alt + N` | 原生 OSD |
| `Ctrl + Alt + M` | 麦克风静音开关 |

### 经固件核对的 `Fn` 快捷键（`stock-v0113`）
| 组合键 | Windows | macOS |
| :--- | :--- | :--- |
| `Fn + 1..0, -, =` | `F1..F12` | 亮度、调度中心、媒体、音量 |
| `Fn + A` / `Fn + S` | Windows / macOS 模式 | Windows / macOS 模式 |
| `Fn + W` | `WASD ↔ 方向键` | `WASD ↔ 方向键` |
| `Fn + Win` | WinLock | Cmd/Win 锁定 |
| `Fn + Z / X / C` | BT1 / BT2 / BT3 *（长按 3 秒配对）* | BT1 / BT2 / BT3 *（长按 3 秒配对）* |
| `Fn + V` *（长按 3 秒）* | 2.4GHz 配对 | 2.4GHz 配对 |
| `Fn + Ins / Space / Tab` | 切灯效 / 颜色 / 保存模式 19 | 切灯效 / 颜色 / 保存模式 19 |
| `Fn + ↑ / ↓` | RGB 亮度 | RGB 亮度 |
| `Fn + ← / →` | RGB 速度 | RGB 速度 |
| `Fn + Del` | 内置 RGB 开关 | 内置 RGB 开关 |
| `Fn + Backspace` *（长按 3 秒）* | 恢复出厂设置 | 恢复出厂设置 |

---

## 固件（`v13`）

程序内置 4 个已校验固件，可随时刷回原厂 `stock-v0113.bin`。

| 文件 | Telink CRC32 | 说明 |
| :--- | :--- | :--- |
| **`stock-v0113-TR-v13.bin`** | `0xEE1A21CE` | RLE16 快速传输、纯 OSD 锁定、蓝牙/2.4G 时钟保护 (`PCF8563 VL`) |
| `stock-v0113-TR-v12.bin` | `0x4A1F6260` | RLE16 快速传输（保留多页切屏） |
| `stock-v0113-TR-v11.bin` | `0x848E2B3B` | 基础实时帧缓冲 |
| `stock-v0113.bin` | `0x14961BE6` | 原厂官方固件 |

刷写仅限 **USB 有线模式** (`PID 5055 / MI_02`)，发送前会校验文件大小、复位向量、头部与 CRC32。拔线前**先**将左侧开关拨到 `2.4G` 或 `BT` 可保持时钟准确。

---

## 已知说明

- **`Fn + Del`：** `v13` 固件不会将 `Fn + Del` 状态写入 `Params64`，动态 Hub RGB 开启时软件无法检测该按键。请使用 **`Ctrl + Alt + L`** 或界面上的**开关按钮**。
- **CPU 温度：** 为保证反作弊安全，不内置内核 (`Ring0`) 驱动。如需显示 CPU 封装温度，可运行 [LibreHardwareMonitor](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/releases) 或 [HWiNFO64](https://www.hwinfo.com/download/)（开启 Shared Memory），程序会自动识别。
- **`PING` 指标：** 测量至 `1.1.1.1`（Cloudflare DNS）的 ICMP 延迟。
- **未签名安装包：** 开源构建不含商业代码签名证书。

---

## 从源码编译

无需 Visual Studio 或 NuGet，直接使用 Windows 10/11 自带的 `csc.exe`：

```powershell
git clone https://github.com/selcukenes0/vgn-x68-hub.git
cd vgn-x68-hub
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

输出文件：`dist\VGN_X68_Hub.exe` 与 `dist\VGN_X68_Hub_Setup.exe`。

---

## 协议

独立社区项目，与 VGN / ATK / 小霸王官方无关。刷写定制固件需自行承担风险。

[MIT 协议](LICENSE) — 免费使用、修改与分发。作者：**Selçuk Enes Emik**。
