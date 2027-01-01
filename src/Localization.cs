using System;
using System.Collections.Generic;

namespace VgnX68Hub {
    // ==================== 3-LANGUAGE LOCALIZATION ENGINE (TR / EN / ZH) ====================
    public enum AppLang { TR = 0, EN = 1, ZH = 2 }

    public static class Loc {
        public static AppLang Current = AppLang.TR;

        static readonly Dictionary<string, string[]> Table = new Dictionary<string, string[]>(StringComparer.Ordinal) {
            // App & Navigation
            { "app_title", new[] { AppMeta.FullTitle + " — " + AppMeta.ScreenTotal + " Ekran (" + AppMeta.CategoryCount + "×" + AppMeta.PerCategory + ") • " + AppMeta.LiveRgbCount + " Canlı RGB", AppMeta.FullTitle + " — " + AppMeta.ScreenTotal + " Screens (" + AppMeta.CategoryCount + "×" + AppMeta.PerCategory + ") • " + AppMeta.LiveRgbCount + " Live RGB", AppMeta.FullTitle + " — " + AppMeta.ScreenTotal + "个屏幕 (" + AppMeta.CategoryCount + "×" + AppMeta.PerCategory + ") • " + AppMeta.LiveRgbCount + "种动态RGB" } },
            { "nav_dashboard", new[] { "Genel Bakış", "Dashboard", "总览面板" } },
            { "nav_screens", new[] { "Ekran Galerisi (" + AppMeta.ScreenTotal + ")", "Screen Gallery (" + AppMeta.ScreenTotal + ")", "屏幕图库 (" + AppMeta.ScreenTotal + ")" } },
            { "nav_rgb", new[] { "Klavye, RGB & Fn", "Keyboard, RGB & Fn", "键盘、RGB 与 Fn" } },
            { "nav_pomodoro", new[] { "Pomodoro & Odak", "Pomodoro & Focus", "番茄钟与专注" } },
            { "nav_sensors", new[] { "Sensörler & Hava", "Sensors & Weather", "传感器与天气" } },
            { "nav_features", new[] { "Özellikler & Kısayol", "Features & Hotkeys", "功能与快捷键" } },
            { "nav_firmware", new[] { "Firmware & Ayarlar", "Firmware & Settings", "固件与设置" } },
            { "designed_by", new[] { "TASARIM & GELİŞTİRME", "DESIGNED & BUILT BY", "设计与开发" } },
            { "open_github", new[] { "GitHub Deposunu Aç", "Open GitHub Repo", "打开 GitHub 仓库" } },

            // Connection & Top Header
            { "conn_wait", new[] { "Klavye bekleniyor...", "Waiting for keyboard...", "等待连接键盘..." } },
            { "conn_sleep", new[] { "2.4G Uyku / Kapalı — Bekleniyor", "2.4G Sleep / Off — Waiting", "2.4G 休眠 / 关机 — 等待唤醒" } },
            { "conn_usb", new[] { "USB Kablolu • Bağlı", "USB Wired • Connected", "USB 有线 • 已连接" } },
            { "conn_24g", new[] { "2.4G Kablosuz • Bağlı", "2.4G Wireless • Connected", "2.4G 无线 • 已连接" } },
            { "conn_bt", new[] { "Bluetooth • Bağlı", "Bluetooth • Connected", "蓝牙 • 已连接" } },
            { "conn_lost", new[] { "Bağlantı koptu, aranıyor...", "Disconnected, searching...", "连接断开，重新搜索..." } },
            { "btn_sync_clock", new[] { "Saat Eşitle", "Sync Clock", "同步时间" } },
            { "btn_admin", new[] { "Yönetici Aç", "Run Admin", "管理员运行" } },
            { "btn_refresh", new[] { "Yenile", "Refresh", "刷新" } },
            { "btn_apply", new[] { "Uygula", "Apply", "应用" } },
            { "btn_save", new[] { "Kaydet", "Save", "保存" } },
            { "btn_reset", new[] { "Sıfırla", "Reset", "重置" } },

            // Dashboard
            { "dash_stage", new[] { "VGN X68 CANLI DONANIM SAHNESİ (Ekrana veya Tuşlara Tıklayın)", "VGN X68 LIVE HARDWARE STAGE (Click Screen or Keys)", "VGN X68 实时硬件舞台（点击屏幕或按键）" } },
            { "dash_quick_ctrl", new[] { "HIZLI KONTROL & AÇ/KAPAT ANAHTARLARI", "QUICK CONTROLS & TOGGLES", "快捷开关控制" } },
            { "dash_status", new[] { "AKTİF PROFİL & AKIŞ DURUMU", "ACTIVE PROFILE & STREAM STATUS", "当前配置与传输状态" } },
            { "dash_open_screens", new[] { AppMeta.ScreenTotal + " Ekran Galerisi →", AppMeta.ScreenTotal + " Screen Gallery →", AppMeta.ScreenTotal + " 屏幕图库 →" } },
            { "dash_open_rgb", new[] { "RGB & Fn Stüdyosu →", "RGB & Fn Studio →", "RGB 与 Fn 工作室 →" } },

            // Screen Categories (AppMeta.CategoryCount x AppMeta.PerCategory = AppMeta.ScreenTotal unique screens!)
            { "cat_all", new[] { "Tümü (" + AppMeta.ScreenTotal + " Ekran • " + AppMeta.CategoryCount + "×" + AppMeta.PerCategory + ")", "All (" + AppMeta.ScreenTotal + " Screens • " + AppMeta.CategoryCount + "×" + AppMeta.PerCategory + ")", "全部 (" + AppMeta.ScreenTotal + " 个屏幕 • " + AppMeta.CategoryCount + "×" + AppMeta.PerCategory + ")" } },
            { "cat_fav", new[] { "★ Favoriler", "★ Favorites", "★ 收藏夹" } },
            { "cat_T", new[] { "01 • Telemetri & Donanım Pro", "01 • Telemetry & Hardware Pro", "01 • 专业硬件遥测" } },
            { "cat_O", new[] { "02 • OEM & Marka Kokpitleri", "02 • OEM & Brand Cockpits", "02 • 品牌联名座舱" } },
            { "cat_G", new[] { "03 • Oyun & Espor HUD'ları", "03 • Gaming & Esports HUDs", "03 • 游戏与电竞 HUD" } },
            { "cat_M", new[] { "04 • Medya & Ses Görselleştirici", "04 • Media & Audio Visualizers", "04 • 媒体与音频可视化" } },
            { "cat_K", new[] { "05 • Kombine Kokpitler", "05 • Combined Dashboards", "05 • 综合仪表盘" } },
            { "cat_S", new[] { "06 • Saat & Takvim Tasarımları", "06 • Clocks & Calendars", "06 • 时钟与日历" } },
            { "cat_H", new[] { "07 • Hava Durumu & Atmosfer", "07 • Weather & Atmosphere", "07 • 天气与气象" } },
            { "cat_P", new[] { "08 • Üretkenlik & Yazılım", "08 • Productivity & Dev Tools", "08 • 效率与开发工具" } },
            { "cat_R", new[] { "09 • Retro, Bilim-Kurgu & Estetik", "09 • Retro, Sci-Fi & Aesthetic", "09 • 复古科幻与美学" } },
            { "cat_E", new[] { "10 • Eğlence, Animasyon & OSD", "10 • Interactive & Native OSD", "10 • 互动动画与原生 OSD" } },
            { "cat_F", new[] { "11 • Komik & Eğlenceli (Meme)", "11 • Funny & Desk Toys (Meme)", "11 • 趣味搞笑动画" } },
            { "cat_N", new[] { "12 • Uzay, Doğa & Atmosfer", "12 • Space, Nature & Atmosphere", "12 • 宇宙自然与氛围" } },
            { "cat_B", new[] { "13 • Odak, İş & Finans", "13 • Focus, Work & Finance", "13 • 专注办公与数据" } },
            { "cat_A", new[] { "14 • Piksel Sanat & Arcade", "14 • Pixel Art & Arcade", "14 • 像素艺术与街机" } },
            { "cat_D", new[] { "15 • Donanım Teşhis & Sistem Pro", "15 • Hardware Diagnostics Pro", "15 • 硬件诊断与系统专业" } },
            { "cat_C", new[] { "16 • Sinematik & Cyber HUD", "16 • Cinematic & Cyber HUD", "16 • 电影感与赛博 HUD" } },
            { "cat_L", new[] { "17 • Yaşam Tarzı & Estetik", "17 • Lifestyle & Aesthetic", "17 • 生活方式与美学" } },
            { "cat_W", new[] { "18 • Canlı Renkli Zemin (TFT)", "18 • Vibrant Backdrops (TFT)", "18 • 绚丽彩色背景 (TFT)" } },

            // Screens Page
            { "scr_search", new[] { "Ekran ara (ör. T01, spotify, ping, dvd)...", "Search screens (e.g. T01, spotify, ping, dvd)...", "搜索屏幕 (例如 T01, spotify, ping, dvd)..." } },
            { "scr_bright", new[] { "Parlaklık", "Brightness", "亮度" } },
            { "scr_speed", new[] { "Yenileme Hızı", "Refresh Rate", "刷新率" } },
            { "scr_spd_eco", new[] { "Ekonomik (Düşük CPU)", "Eco (Low CPU)", "节能（低CPU）" } },
            { "scr_spd_bal", new[] { "Dengeli (Önerilen)", "Balanced (Recommended)", "均衡（推荐）" } },
            { "scr_spd_fast", new[] { "Akıcı (Yüksek FPS)", "Smooth (High FPS)", "流畅（高帧率）" } },
            { "scr_fav_add", new[] { "☆ Favori Ekle", "☆ Add Favorite", "☆ 添加收藏" } },
            { "scr_fav_rem", new[] { "★ Favorilerden Çıkar", "★ Remove Favorite", "★ 取消收藏" } },
            { "scr_rand", new[] { "↻ Rastgele", "↻ Random", "↻ 随机" } },
            { "scr_media_mode", new[] { "Medya Ekranı:", "Media Screen:", "媒体屏幕:" } },

            // RGB & Fn Studio
            { "rgb_mode_19_hint", new[] { "Tuş Bazlı Boyama (Mod 19): Tuşlara tıklayın veya sürükleyin", "Per-Key Painting (Mode 19): Click or drag across keys", "单键自定义涂色（模式19）：点击或拖动按键" } },
            { "rgb_fn_toggle", new[] { "Fn Katmanını Göster", "Show Fn Layer", "显示 Fn 组合键层" } },
            { "rgb_read_kb", new[] { "Klavyeden Oku", "Read from KB", "从键盘读取" } },
            { "rgb_apply_kb", new[] { "Klavyeye Uygula", "Apply to KB", "应用到键盘" } },
            { "rgb_apply_perkey", new[] { "Tek Tuş Haritasını Yaz", "Write Per-Key RGB", "写入单键灯效" } },
            { "rgb_hw_settings", new[] { "KLAVYE DONANIM AYARLARI", "HARDWARE KEYBOARD SETTINGS", "键盘硬件设置" } },
            { "rgb_effect", new[] { "RGB Efekti (21 Mod):", "RGB Effect (21 Modes):", "RGB 灯效（21种模式）：" } },
            { "rgb_dir", new[] { "Efekt Yönü:", "Effect Direction:", "灯效方向：" } },
            { "rgb_rainbow", new[] { "Gökkuşağı / Çoklu Renk", "Rainbow / Multi-Color", "彩虹 / 多色循环" } },
            { "rgb_custom_col", new[] { "Özel Renk...", "Custom Color...", "自定义颜色..." } },

            // Sensors & Weather
            { "sens_title", new[] { "EVRENSEL PC SENSÖR KAYNAĞI SEÇİCİ (Intel / AMD / NVIDIA / Radeon / Laptop)", "UNIVERSAL PC SENSOR SOURCE PICKER (Intel / AMD / NVIDIA / Radeon / Laptop)", "通用 PC 传感器源选择器（Intel / AMD / NVIDIA / Radeon / 笔记本）" } },
            { "sens_cpu_src", new[] { "CPU Sıcaklık Kaynağı:", "CPU Temp Source:", "CPU 温度来源：" } },
            { "sens_gpu_src", new[] { "GPU Veri Kaynağı:", "GPU Data Source:", "GPU 数据来源：" } },
            { "sens_rescan", new[] { "Tüm Kaynakları Tara", "Rescan All Sources", "重新扫描所有传感器" } },
            { "sens_hint", new[] { "Neden ek uygulama? Windows, çekirdek (Ring0) sürücüsü olmadan CPU çekirdek sıcaklığını vermez. Anti-cheat güvenliği ve sıfır bağımlılık için sürücü gömülmez; isterseniz LibreHardwareMonitor veya HWiNFO64 (Shared Memory) açmanız yeterlidir.", "Why a helper app? Windows does not expose raw CPU package temps without a Ring0 kernel driver. To stay anti-cheat safe and zero-dependency, no driver is bundled; optionally run LibreHardwareMonitor or HWiNFO64 (Shared Memory).", "为何需辅助工具？Windows 在无内核驱动时不会暴露 CPU 核心温度。为确保反作弊安全与零依赖，本程序不内置驱动；可选运行 LibreHardwareMonitor 或 HWiNFO64（共享内存）。" } },
            { "wea_title", new[] { "DÜNYA ÇAPINDA HAVA DURUMU (Open-Meteo — API Anahtarsız)", "WORLDWIDE WEATHER SEARCH (Open-Meteo — No API Key)", "全球天气城市搜索（Open-Meteo — 无需 API 密钥）" } },
            { "wea_search_btn", new[] { "Şehir Ara", "Search City", "搜索城市" } },
            { "tools_title", new[] { "ÜRETKENLİK & EKRAN ARAÇLARI", "PRODUCTIVITY & SCREEN TOOLS", "效率与屏幕小工具" } },

            // Features & Toggles (Every Extra Feature with Toggle + Detailed Description!)
            { "feat_header", new[] { "TÜM ÖZELLİKLER — AÇ / KAPAT KONTROLLERİ & AÇIKLAMALARI", "ALL FEATURES — ON / OFF SWITCHES & DESCRIPTIONS", "全部功能开关与详细说明" } },
            { "feat_toast_master", new[] { "VGN X68 Canlı TFT Anlık Bildirimleri (Toast Pop-up)", "VGN X68 Live TFT Toast Notifications", "VGN X68 屏幕即时弹窗通知" } },
            { "feat_toast_desc", new[] { "Sistem olayları (ses, mikrofon, CapsLock, profil) değiştiğinde aktif ekranın üzerinde 2.5 sn şeffaf cam bildirim kartı gösterir.", "Shows a sleek frosted-glass popup card over any live screen for 2.5s whenever system events occur.", "当系统事件触发时，在当前屏幕上方显示 2.5 秒半透明磨砂玻璃弹窗。" } },
            { "feat_toast_vol", new[] { "Ses Seviyesi & Sessiz Bildirimi", "Volume & Mute Popup", "音量与静音弹窗" } },
            { "feat_toast_vol_d", new[] { "Windows sesini açıp kıstığınızda veya susturduğunuzda klavye ekranında canlı ses çubuğu çıkarır.", "Displays a live volume bar on the keyboard TFT whenever Windows volume or mute changes.", "调节 Windows 音量或静音时，在键盘屏幕上显示实时音量条。" } },
            { "feat_toast_mic", new[] { "Mikrofon Sessiz / Açık Bildirimi", "Microphone Mute / Live Alert", "麦克风静音 / 开启提醒" } },
            { "feat_toast_mic_d", new[] { "Toplantı veya yayın sırasında mikrofon durumu değiştiğinde anında kırmızı/yeşil uyarı gösterir.", "Flashes an instant red/green mic alert for meetings & streaming whenever mic mute toggles.", "会议或直播中切换麦克风静音时立即弹出红/绿提示。" } },
            { "feat_toast_lock", new[] { "CapsLock & NumLock Bildirimi", "CapsLock & NumLock Popup", "大小写与数字锁定弹窗" } },
            { "feat_toast_lock_d", new[] { "CapsLock veya NumLock tuşuna bastığınızda ekranda büyük durum etiketi gösterir.", "Shows a crisp status badge on the TFT whenever CapsLock or NumLock toggles.", "按下 CapsLock 或 NumLock 时在屏幕显示清晰状态标签。" } },
            { "feat_toast_prof", new[] { "Medya Ekranı Geçiş Bildirimi", "Media Screen Switch Popup", "媒体屏幕切换弹窗" } },
            { "feat_toast_prof_d", new[] { "Otomatik medya ekranına geçildiğinde kısa bilgi kartı gösterir.", "Briefly announces when an automatic media screen activates.", "自动切换到媒体屏幕时弹出简短提示。" } },
            { "feat_toast_pwr", new[] { "Şarj & Düşük Batarya Uyarısı", "Charger & Low Battery Alert", "充电与低电量提醒" } },
            { "feat_toast_pwr_d", new[] { "Laptop şarjı takılıp çıkarıldığında veya pil %20 altına düştüğünde ekranda uyarır.", "Notifies on AC plug/unplug or when laptop battery drops below 20%.", "插拔电源适配器或笔记本电量低于 20% 时弹出提醒。" } },

            { "feat_auto_media", new[] { "Otomatik Spotify / YouTube Ekran Geçişi", "Auto Spotify / YouTube Media Switch", "自动切换 Spotify / YouTube 媒体屏幕" } },
            { "feat_auto_media_d", new[] { "Müzik veya video oynatıldığında seçili medya ekranına otomatik geçer, duraklatınca eski ekrana döner.", "Automatically switches to your chosen media screen during playback and reverts when paused.", "播放音乐或视频时自动切至媒体屏幕，暂停后自动恢复。" } },
            { "feat_media_art", new[] { "Gerçek Albüm Kapağı & Baskın Renk Çıkarma", "Real Album Cover & Vibrant Accent Extraction", "真实专辑封面与主题色提取" } },
            { "feat_media_art_d", new[] { "Win11 SMTC üzerinden gerçek Spotify/YouTube kapaklarını indirir ve ekran temasını kapağa uydurur.", "Fetches real Spotify/YouTube thumbnails via Win11 SMTC and adapts screen accent colors.", "通过 Win11 SMTC 获取真实封面图并自动匹配屏幕主题色。" } },
            { "feat_coreaudio", new[] { "Gerçek Hoparlör Sesi CoreAudio EQ Okuma", "Real CoreAudio Speaker Spectrum Polling", "真实 CoreAudio 扬声器音频频谱" } },
            { "feat_coreaudio_d", new[] { "Sistem hoparlör sesini 30Hz okuyarak EQ/VU ekranlarını canlı oynatır (kapatılırsa CPU kullanımı en aza iner).", "Polls real speaker output at 30Hz to drive EQ/VU screens (disable for minimum background CPU).", "以 30Hz 读取系统音频驱动 EQ/VU 屏幕（关闭可进一步降低后台占用）。" } },
            { "feat_slideshow", new[] { "Favoriler Otomatik Slayt Döngüsü", "Favorites Auto Slideshow", "收藏屏幕自动轮播" } },
            { "feat_slideshow_d", new[] { "Favori ekranlarınız arasında belirlenen saniyede bir otomatik geçiş yapar.", "Automatically rotates through your favorite screens at the chosen interval.", "按设定秒数在收藏夹屏幕之间自动轮播。" } },
            { "feat_rle16", new[] { "v12/v13 RLE16 Turbo Sıkıştırma (5× Hız)", "v12/v13 RLE16 Turbo Compression (5× Speed)", "v12/v13 RLE16 极速压缩（5倍提速）" } },
            { "feat_rle16_d", new[] { "v12/v13 firmware'de ekran verisini %80+ sıkıştırarak USB ve 2.4G'de çok daha akıcı FPS sağlar.", "Compresses TFT frames by 80%+ on v12/v13 firmware for silky-smooth FPS over USB & 2.4G.", "在 v12/v13 固件上压缩 80%+ 帧数据，实现 USB 与 2.4G 高帧率刷新。" } },
            { "feat_clk_sync", new[] { "Bağlantıda & 15 Dk'da Bir Otomatik Saat Eşitleme", "Instant Reconnect & 15-Min Auto Clock Sync", "重连即刻同步 & 每15分钟自动校时" } },
            { "feat_clk_sync_d", new[] { "Klavye USB/2.4G/BT ile her bağlandığında ve 15 dakikada bir saati sıfırlanmadan otomatik eşitler.", "Immediately syncs PC time on every reconnect/mode switch and every 15 minutes so clock stays accurate.", "每次重连或切换模式及每 15 分钟自动同步电脑时间，防止时钟归零。" } },
            { "feat_hotkeys", new[] { "Global Klavye Kısayolları (Oyun İçi Çalışır)", "Global Keyboard Hotkeys (Works In-Game)", "全局快捷键（游戏内可用）" } },
            { "feat_hotkeys_d", new[] { "Ctrl+Alt+Sağ/Sol (Ekran), Ctrl+Alt+B (Karart), Ctrl+Alt+N (Native OSD), Ctrl+Alt+M (Mikrofon), Ctrl+Alt+L (Canlı RGB Aç/Kapat), Ctrl+Alt+P (Pomodoro Başlat/Dur), Ctrl+Alt+Shift+P/R/S/A (P01 Ekran / Sıfırla / Atla / +5 dk).", "Ctrl+Alt+Right/Left (Screen), Ctrl+Alt+B (Blank), Ctrl+Alt+N (Native OSD), Ctrl+Alt+M (Mic Mute), Ctrl+Alt+L (Live RGB On/Off), Ctrl+Alt+P (Pomodoro Toggle), Ctrl+Alt+Shift+P/R/S/A (P01 / Reset / Skip / +5m).", "Ctrl+Alt+左右(切屏)、Ctrl+Alt+B(熄屏)、Ctrl+Alt+N(原生OSD)、Ctrl+Alt+M(麦克风)、Ctrl+Alt+L(动态RGB开关)、Ctrl+Alt+P(番茄钟开关)、Ctrl+Alt+Shift+P/R/S/A(P01/重置/跳过/+5分)。" } },
            { "feat_idle_dim", new[] { "Boşta Otomatik Ekran Kısma / Koruma", "Auto Idle Screen Dimming / Saver", "空闲自动降亮 / 护屏模式" } },
            { "feat_idle_dim_d", new[] { "Bilgisayarda belirlenen süre hareket olmazsa TFT parlaklığını %25'e düşürür, tuşa basınca anında açar.", "Dims the keyboard TFT to 25% when PC is idle and wakes instantly on any keypress or mouse move.", "电脑空闲超过设定时间自动将屏幕亮度降至 25%，按键或移动鼠标立即唤醒。" } },
            { "feat_statusbar", new[] { "Tüm Ekranlarda Win/Mac & WinLock Durum Şeridi (Çakışmasız)", "Win/Mac & WinLock Status Strip on All Screens (Zero Overlap)", "所有屏幕显示 Win/Mac 与 WinLock 状态栏（无遮挡）" } },
            { "feat_statusbar_d", new[] { AppMeta.ScreenTotal + " ekranın tamamında ayrı bir 10px güvenlik şeridi açar: WIN/MAC modu, Win tuşu açık/kilitli, CAPS ve bağlantı durumunu hiç üst üste binmeden gösterir.", "Reserves a dedicated 10px safe strip across all " + AppMeta.ScreenTotal + " screens to show WIN/MAC mode, WinLock ON/OFF, CAPS & link status with zero overlap.", "在全部 " + AppMeta.ScreenTotal + " 个屏幕预留独立 10px 安全状态栏，无遮挡实时显示 WIN/MAC、Win 键锁定、大小写与连接状态。" } },
            { "feat_toast_hw", new[] { "WinLock & Win/Mac Modu Değişim Bildirimi", "WinLock & Win/Mac Mode Change Popup", "Win 键锁与 Win/Mac 切换弹窗" } },
            { "feat_toast_hw_d", new[] { "Fn+Win, Fn+A, Fn+S veya uygulamadan mod değiştiğinde ekranda 2.5 sn net bildirim gösterir.", "Flashes a crisp 2.5s popup on the TFT whenever WinLock or Win/Mac OS mode changes.", "当 WinLock 或 Win/Mac 系统模式切换时在屏幕弹出 2.5 秒清晰提示。" } },

            // Firmware & Settings
            { "fw_title", new[] { "GÜVENLİ USB OTA FİRMWARE MERKEZİ (Çift Bank + CRC32 Korumalı)", "SAFE USB OTA FIRMWARE CENTER (Dual-Bank + CRC32 Protected)", "安全 USB OTA 固件中心（双分区 + CRC32 校验防变砖）" } },
            { "fw_flash_btn", new[] { "SEÇİLİ FİRMWARE'İ KLAVYEYE YÜKLE (SADECE USB KABLOLU)", "FLASH SELECTED FIRMWARE TO KEYBOARD (USB WIRED ONLY)", "刷入所选固件至键盘（仅限 USB 有线模式）" } },
            { "fw_safety_note", new[] { "Güvenlik: Sadece USB kablolu (PID 5055) modda çalışır. Reset vektörü, VGN X68 VID/PID, KNLT başlığı ve Telink CRC32 doğrulanmadan yükleme başlamaz. Orijinal Stok v0113 her zaman içindedir.", "Safety: USB wired (PID 5055) only. Verifies reset vector, VGN X68 VID/PID, KNLT header & Telink CRC32 before flashing. Original Stock v0113 is always embedded for 1-click restore.", "安全保护：仅支持 USB 有线模式（PID 5055）。刷写前强制验证复位向量、VID/PID、KNLT 头部与 CRC32，内置原厂 v0113 固件可随时一键还原。" } },
            { "set_lang", new[] { "Uygulama Dili:", "App Language:", "界面语言：" } },
            { "set_theme", new[] { "Vurgu Rengi Teması:", "Accent Color Theme:", "主题强调色：" } },
            { "kb_colorway", new[] { "Klavye Rengi:", "Keyboard Colorway:", "键盘配色：" } },
            { "set_export", new[] { "Profili Dışa Aktar", "Export Profile", "导出配置" } },
            { "set_import", new[] { "Profili İçe Aktar", "Import Profile", "导入配置" } }
        };

        public static string T(string key) {
            string[] arr;
            if (Table.TryGetValue(key, out arr)) {
                int i = (int)Current;
                if (i >= 0 && i < arr.Length) return arr[i];
                return arr[0];
            }
            return key;
        }

        public static string LangCode(AppLang l) {
            return l == AppLang.EN ? "en" : (l == AppLang.ZH ? "zh" : "tr");
        }

        public static AppLang ParseLang(string s) {
            if (string.Equals(s, "en", StringComparison.OrdinalIgnoreCase)) return AppLang.EN;
            if (string.Equals(s, "zh", StringComparison.OrdinalIgnoreCase)) return AppLang.ZH;
            return AppLang.TR;
        }
    }
}
