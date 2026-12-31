# VGN X68 Hub v5.0 与定制固件 v13

## v5.0.0 更新内容
- **水平工作室界面（Wootility / Linear 风格）：** 移除旧左侧栏，采用顶部标签栏 + 底部实时副屏/遥测坞（`#0E1013` + `#00D9B5`，原生 Windows 11 `Segoe UI Variable Text` 字体并自动回退至 `Segoe UI`）。
- **255 个精选 TFT 屏幕（`17 分类 × 15`）：** 可视化缩略图图库一键切换。
- **50 种 `[新]` 动态 Hub RGB 灯效（`cmd 0x12`，零闪存损耗）：** 内嵌 3 列大尺寸可视化 RGB 图库、自定义滑块与高对比度红色脉冲 WinLock 键提醒。
- **独立 `番茄钟与专注` 标签页：** 每日目标、预设模式、20-20-20 护眼提醒、持久化待办列表、托盘快捷菜单及全局快捷键。
- **全局快捷键：** `Ctrl+Alt+L`（动态 RGB 开关）、`Ctrl+Alt+P`（番茄钟开关）、`Ctrl+Alt+Shift+P/S/A/R`（P01 / 跳过 / +5分 / 重置）。
- **已知说明：** `v13` 固件下 `Fn+Del` 不写入 `Params64`（请使用 `Ctrl+Alt+L` 或开关按钮）；为反作弊安全不内置 Ring0 驱动（可选 LibreHardwareMonitor / HWiNFO64）；`PING` 测试 `1.1.1.1`；安装包未购商业代码签名证书。

> [Türkçe (README.md)](README.md) | [English (README.en.md)](README.en.md) | **简体中文**

[![Release](https://img.shields.io/github/v/release/selcukenes0/vgn-x68-hub?color=00D4FF&label=%E4%B8%8B%E8%BD%BD%E6%9C%80%E6%96%B0%E7%89%88)](https://github.com/selcukenes0/vgn-x68-hub/releases/latest)
[![License: MIT](https://img.shields.io/badge/License-MIT-brightgreen.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-blue.svg)](#一键安装指南)
[![Keyboard](https://img.shields.io/badge/Keyboard-VGN%20%C3%97%20%E5%B0%8F%E9%9C%B8%E7%8E%8B%20X68-FF4D92.svg)](#项目初衷)

**正在为 VGN X68（VGN × 小霸王 X68）机械键盘寻找好用的现代驱动、小屏幕监控软件或 VGN Hub 替代工具吗？**  
**VGN X68 Hub v5.0** 是专为 **VGN X68** 打造的 **100% 免费、开源、零依赖**全能控制中心与定制固件套装。**任何拥有 VGN X68 的玩家**都可以在任意 Windows 10/11 电脑上 30 秒完成安装使用，无需账号、无需编程、无外部运行库依赖。

---

## 项目初衷

**VGN X68（VGN × 小霸王 X68）** 是一款经典的 65% Gasket 结构三模机械键盘，配备清晰的 **1.06 英寸 160×96 彩色 TFT 小屏**、全键热插拔、单键 RGB 与泰凌微 `TLSR921x` 主控（USB `VID 320F / PID 5055`，2.4GHz `PID 5088`）。

由于新版官方 **VGN Hub / ATK Hub** 未完整支持老款 X68，玩家长期受限于功能单一、缺乏实时硬件监控、切无线后时钟归零的旧版客户端。

**VGN X68 Hub v5.0** 彻底取代旧版驱动：把你的 1.06 寸小屏升级为**实时 CPU/GPU 温度监控仪、Spotify/YouTube/浏览器专辑封面与音频频谱仪、世界时钟、全球天气站、番茄钟、电竞 HUD 与趣味整活桌面玩具**，同时提供 1:1 真实布局的 **21 种 RGB 灯效、模式 19 单键涂色、Fn 层快捷键视图与硬件参数控制**。

> **面向所有玩家免费开源：** 基于 [MIT 协议](LICENSE) 发布，任何人都可以免费使用、分享与二次开发。全面兼容 **所有 Windows 10/11 64 位台式机与笔记本**（Intel / AMD 处理器，NVIDIA / AMD Radeon / Intel Arc 与核显，不限电脑品牌）。

---

## 效果展示

### 160 款精选不重复实时 TFT 屏幕（17 大分类）
PC 端实时渲染直写键盘 RAM（**零闪存写入损耗，7×24 小时安全运行**）：

![160 款精选实时屏幕总览](docs/all_160_screens.png)

### 1:1 真实 VGN × 小霸王 X68 交互界面、弹窗通知与 10 款趣味整活屏
![VGN x 小霸王 X68 与 10 款趣味屏](docs/showcase_funny_10.png)

---

## 核心功能详解

- **160 款不重复实时 TFT 屏幕（`17 大分类`）：**
  - `T01–T10` 专业硬件遥测 · `O01–O10` 品牌联名座舱 · `G01–G10` 游戏电竞 HUD · `M01–M10` 媒体封面与 16 段 CoreAudio 实时频谱（Spotify / YouTube / 浏览器自动适配） · `K01–K10` 综合信息座舱 · `S01–S10` 辉光管/机械表/世界时钟 · `H01–H10` 全球 Open-Meteo 天气（支持任意城市搜索与当地时区曲线） · `P01–P10` 番茄钟/秒表/实时 WPM/便签/倒计时/开发终端 · `R01–R10` 蒸汽波/黑客帝国/GameBoy/Pip-Boy/LCARS · `E01–E10` Bongo Cat/水族箱/乒乓/原生 OSD · **`F01–F10` 10 款趣味整活屏**（弹跳 DVD、彩虹猫、土耳其红茶、"没事"火海狗、蹦迪青蛙、吃豆人、404 蓝屏、无限 99.9% 加载、Chrome 小恐龙、UFO 抓牛）。
- **1:1 真实 VGN × 小霸王 X68 交互工作室：**
  - 精准还原物理布局：**第 1 行右上 `INS / PGUP`**、**第 2 行 `DEL / PGDN`**、**第 3 行回车右侧为 1.06" TFT 小屏**、左侧三模拨动开关与 3 颗状态 LED。
  - 内置 **4 款配色**：**VGN × 小霸王原版（薄荷/紫/粉/黄）**、**复古奶白**、**曜石黑**、**极地白**。
  - **21 种 RGB 灯效 + 模式 19 单键涂色：** 涂色时走 `cmd 0x12` 实时写入 RAM（0 闪存损耗），满意后 `cmd 0x0B` 保存；切回普通灯效自动发送 `cmd 0x13` 退出单键覆盖。
  - **完整硬件参数 (`Params64`)：** `WinLock`、`WASD ↔ 方向键`、`NKRO/6KRO`、`Win/Mac 模式`、`防抖设置` 与真实键盘电量读取 (`cmd 0x1A`，USB & 2.4G 均支持)。
- **即插即用全平台传感器监控：**
  - 简洁 3 卡片状态视图（CPU / GPU / RAM 与键盘电量），默认全自动识别，高级用户可展开"高级传感器列表"手动点选；兼容 **HWiNFO64、LibreHardwareMonitor、OpenHardwareMonitor、Lenovo WMI、ACPI、NVIDIA NVML、DXGI+PDH**（自动优先独显）。
- **游戏自动配置、Toast 即时弹窗与全功能开关：**
  - 支持游戏自动切屏与灯效（含 4.5 秒 Alt+Tab 防抖保护）；音量/麦克风静音/大小写/游戏切换/电源变动即时弹出屏幕 Toast；每项功能均带独立开关与说明，支持 **TR / EN / 简体中文** 实时切换与 6 套全界面主题色。

---

## 经原厂固件验证的 VGN × 小霸王 X68 `Fn` 快捷键

以下组合键直接根据官方 `stock-v0113.bin` 固件矩阵（`f:0x38ED4`）实测核对：

### 左侧三模物理开关
| 开关位置 | 模式 |
| :--- | :--- |
| **上档 / BT** | 蓝牙无线模式（`Fn + Z / X / C` 切换通道 1 / 2 / 3） |
| **中档 / USB** | USB-C 有线模式（刷写固件必须处于此档位） |
| **下档 / 2.4G** | 2.4GHz 低延迟无线接收器（`Fn + V` 配对） |

### 组合键列表（`Fn + 按键`）
| 组合键 | Windows 模式 | macOS 模式 |
| :--- | :--- | :--- |
| `Fn + Esc` | `` ` `` / `~` | `` ` `` / `~` |
| `Fn + 1` .. `0`, `-`, `=` | `F1` .. `F12` | `1/2` 亮度 -/+ · `3` 调度中心 · `4` 启动台 · `5/6` F5/F6 · `7/8/9` 上一曲/播放暂停/下一曲 · `0/-/+` 静音/音量 -/+ |
| `Fn + Backspace` *(长按 3 秒)* | **恢复出厂设置** | **恢复出厂设置** |
| `Fn + Z` / `X` / `C` | 切换 BT1 / BT2 / BT3 *(长按 3 秒配对)* | 切换 BT1 / BT2 / BT3 *(长按 3 秒配对)* |
| `Fn + V` *(长按 3 秒)* | **2.4GHz 接收器配对** | **2.4GHz 接收器配对** |
| `Fn + A` / `Fn + S` | 切换 **Windows** / **macOS** 模式 | 切换 **Windows** / **macOS** 模式 |
| `Fn + W` | **WASD ↔ 方向键** 互换 | **WASD ↔ 方向键** 互换 |
| `Fn + Win` | **锁定 / 解锁 Win 键** | **锁定 / 解锁 Cmd 键** |
| `Fn + Tab` | **保存模式 19 单键 RGB** | **保存模式 19 单键 RGB** |
| `Fn + Space` | **交互式 RGB 调色板** | **交互式 RGB 调色板** |
| `Fn + Ins` | **循环切换 21 种 RGB 灯效** | **循环切换 21 种 RGB 灯效** |
| `Fn + Del` | **开关 RGB 背光** | **开关 RGB 背光** |
| `Fn + ↑` / `Fn + ↓` | **RGB 亮度** `+` / `-` | **RGB 亮度** `+` / `-` |
| `Fn + ←` / `Fn + →` | **RGB 灯效速度** `-` / `+` | **RGB 灯效速度** `-` / `+` |
| `Fn + PgUp` / `Fn + PgDn` | 原厂：切屏 · **v13 Pro：锁定纯 OSD** | 原厂：切屏 · **v13 Pro：锁定纯 OSD** |

---

## 定制固件 v13 Pro (`stock-v0113-TR-v13.bin`) 与防变砖保障

应用内置 **4 个完整校验固件**（随时一键刷回原厂 `stock-v0113.bin`）：

| 固件 | Telink CRC32 | 特性说明 |
| :--- | :--- | :--- |
| **`stock-v0113-TR-v13.bin`** *(推荐)* | `0xEE1A21CE` | **RLE16 极速传输 (4.7×–24.4× 提速)** + **纯 OSD 单屏锁定** + **蓝牙/2.4G 时钟防归零保护** (`PCF8563 VL`) + 12 秒 TTL + 0 闪存损耗 |
| `stock-v0113-TR-v12.bin` | `0x4A1F6260` | RLE16 极速传输（保留多页切屏） |
| `stock-v0113-TR-v11.bin` | `0x848E2B3B` | 基础实时帧缓冲版本 |
| `stock-v0113.bin` *(原厂固件)* | `0x14961BE6` | 未修改的官方 VGN v0113 原厂固件（一键还原） |

### 五重防变砖与引导式刷写
1. **仅限 USB 有线 (`PID 5055 / MI_02`)** — 禁止在无线模式下误刷。
2. **刷前五项强校验** — 严格校验文件大小 (`236,916 B`)、复位向量、`KNLT` 头部、`VID/PID` 与 Telink CRC32。
3. **引导式安全确认窗口** — 刷写前展示四步操作指南与三项安全确认勾选项，若键盘已是同版本会主动提醒无需重复刷写。
4. **切无线保持时间技巧：** 拔掉 USB-C 线前，**先将左侧开关从 `USB` 拨至 `2.4G` 或 `BT` 再拔线**，即可精准保持时钟不归零。

---

## 一键安装指南 & 源码编译

1. 前往 [**Releases 最新版本**](https://github.com/selcukenes0/vgn-x68-hub/releases/latest) 下载 **`VGN_X68_Hub_Setup.exe`**（Windows 10/11 64 位）。
2. 运行安装程序，自动安装至 `C:\Program Files\VGN X68 Hub\` 并配置开机托盘自启。
3. *(首次使用)* 进入 **固件与设置** → USB-C 有线连接且左侧开关拨至 **`USB`** → 选择 **`v13 Pro`** 按引导完成约 12 秒升级即可畅享 110 款实时屏幕。

### 零依赖源码编译
```powershell
git clone https://github.com/selcukenes0/vgn-x68-hub.git
cd vgn-x68-hub
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

---

## 免责声明与开源协议

> 本项目为独立社区开源作品，与 VGN / ATK / 小霸王官方无关。v13 Pro 固件已通过 RV32 模拟与独立安全审计，但刷写第三方固件仍需用户自行承担风险。

作者：**Selçuk Enes Emik** — 基于 [MIT 协议](LICENSE) 免费向所有 VGN X68 玩家开源。如果帮到了你，欢迎点个 ⭐ Star！
