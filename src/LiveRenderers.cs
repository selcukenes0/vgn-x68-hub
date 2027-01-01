using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.InteropServices;

namespace VgnX68Hub {
    public class ScreenDef {
        public int Id;
        public string Code;       // T01..F10
        public string CatKey;     // cat_T .. cat_F
        public string SecCatKey;  // Optional secondary category
        public string NameTr;
        public string NameEn;
        public string Features;
        public ScreenDef(int id, string code, string catKey, string nameTr, string nameEn, string feat, string secCatKey = null) {
            Id = id; Code = code; CatKey = catKey; SecCatKey = secCatKey; NameTr = nameTr; NameEn = nameEn; Features = feat;
        }
        public string DisplayName {
            get { return Code + " • " + (Loc.Current == AppLang.TR ? NameTr : NameEn); }
        }
        public override string ToString() { return DisplayName; }
    }

    public static partial class LiveRenderers {
        public const int ScreenCount = 310; // max ID + 1 (array holds 270 unique screens: 18 categories x 15!)
        public static readonly string[] CategoryKeys = {
            "cat_all", "cat_fav",
            "cat_W", "cat_T", "cat_O", "cat_G", "cat_M", "cat_K", "cat_S", "cat_H", "cat_P", "cat_R", "cat_E", "cat_F",
            "cat_N", "cat_B", "cat_A", "cat_D", "cat_C", "cat_L"
        };

        // ==================== 255 UNIQUE SCREENS (17 CATEGORIES x 15 EACH!) ====================
        public static readonly ScreenDef[] Screens = new ScreenDef[] {
            // 01: Telemetri & Donanım Pro (T01-T10, IDs 0-9)
            new ScreenDef(0,  "T01", "cat_T", "Neon Plazma Arklar",            "Neon Plasma Arcs",            "CPU/GPU 4-katman neon ark, GHz, Watt, VRAM, RAM"),
            new ScreenDef(1,  "T02", "cat_T", "4'lü Cam Sistem Kartları",      "Quad Glass Telemetry",        "CPU, GPU, RAM GB ve GPU Watt/Saat 2×2 cam kartlar"),
            new ScreenDef(2,  "T03", "cat_T", "Canlı Çift Alan Grafiği",       "Live Dual Area Chart",        "40 sn dolgulu canlı CPU + GPU yük grafiği"),
            new ScreenDef(3,  "T04", "cat_T", "Dev Rakamlar (Uzaktan Okuma)",  "Giant Glanceable Temps",      "Dev anti-aliased CPU & GPU sıcaklığı + Watt"),
            new ScreenDef(4,  "T05", "cat_T", "Isı Spektrumu (4 Termal Bar)",  "4-Bar Thermal Spectrum",      "CPU, GPU, RAM ve VRAM parlayan termal barlar"),
            new ScreenDef(5,  "T06", "cat_T", "Dikey LED Kule Göstergesi",     "Vertical LED Towers",         "CPU, GPU, RAM ve Güç(W) dikey LED sütunları"),
            new ScreenDef(6,  "T07", "cat_T", "Termal Trafik Işığı & Kalkan",  "Thermal Safety Shield",       "SERİN/DENGELİ/YÜKTE/SICAK durumu + Fan RPM"),
            new ScreenDef(7,  "T08", "cat_T", "SSD, RAM & VRAM Depolama",      "Storage, RAM & VRAM",         "Sistem diski boş GB, RAM GB ve VRAM barları"),
            new ScreenDef(8,  "T09", "cat_T", "Ağ Hızı & Canlı Ping Grafiği",  "Network & Live Ping Graph",   "Anlık Down/Up MB/s + 40 noktalı Ping ms grafiği"),
            new ScreenDef(9,  "T10", "cat_T", "Sistem Sağlığı & Uptime",       "System Health & Uptime",      "Çalışma süresi, CPU GHz, Watt, Batarya/AC özeti"),

            // 02: OEM & Marka Kokpitleri (O01-O10, IDs 10-19)
            new ScreenDef(10, "O01", "cat_O", "Lenovo LOQ Pro Karbon",         "Lenovo LOQ Pro Carbon",       "Karbon fiber, kırmızı şerit, LOQ, i5/RTX, Fn+Q, Fan", "cat_T"),
            new ScreenDef(11, "O02", "cat_O", "Lenovo LOQ Grafik & Türbin",    "Lenovo LOQ Chart & Turbines", "Canlı CPU+GPU alan grafiği + 5 kanatlı çift türbin", "cat_T"),
            new ScreenDef(12, "O03", "cat_O", "Lenovo LOQ Fn+Q Termal Halka",  "Lenovo LOQ Fn+Q Ring",        "Fn+Q güç LED renginde neon halka + CPU/GPU/Fan"),
            new ScreenDef(13, "O04", "cat_O", "Lenovo LOQ Hyperchamber Fan",   "Lenovo LOQ Hyperchamber",     "Dönen çift türbin, RPM, GPU Watt, VRAM, Fn+Q"),
            new ScreenDef(14, "O05", "cat_O", "Lenovo LOQ Minimal OLED Saat",  "Lenovo LOQ OLED Clock",       "Saf siyah OEM saat, kırmızı çizgi, hava & CPU/GPU", "cat_S"),
            new ScreenDef(15, "O06", "cat_O", "ASUS ROG Azoth Cyber Karbon",   "ASUS ROG Azoth Cyber Carbon", "ROG kırmızı/camgöbeği karbon, CPU/GPU, Ses %, Saat", "cat_T"),
            new ScreenDef(16, "O07", "cat_O", "SteelSeries Apex OLED Pro",     "SteelSeries Apex OLED Pro",   "Yüksek kontrastlı OLED, CPU/GPU, aktif oyun/uygulama"),
            new ScreenDef(17, "O08", "cat_O", "Razer Chroma Matrix Panel",     "Razer Chroma Matrix Panel",   "Zümrüt yeşil matris, CPU/GPU, Ping ms ve WPM"),
            new ScreenDef(18, "O09", "cat_O", "VGN X68 Heritage Pro OSD",      "VGN X68 Heritage Pro OSD",    "VGN X68 rozet, USB/2.4G, CAPS/WIN, CPU/GPU & Saat"),
            new ScreenDef(19, "O10", "cat_O", "Minimalist Swiss OLED",         "Minimalist Swiss OLED",       "Saf siyah İsviçre tipografi: CPU/GPU, Saat & Hava"),

            // 03: Oyun & Espor HUD'ları (G01-G10, IDs 20-29)
            new ScreenDef(20, "G01", "cat_G", "F1 Süper Spor Dijital Kokpit",  "F1 Supercar Digital Cockpit", "12-LED vites şeridi, dev MAX °C, Watt/VRAM/Fan/Ping", "cat_T"),
            new ScreenDef(21, "G02", "cat_G", "CS2 Taktik Espor HUD",          "CS2 Tactical Esports HUD",    "Dev canlı Ping ms, CPU/GPU yük & sıcaklık, saat"),
            new ScreenDef(22, "G03", "cat_G", "Valorant Spike & Aim HUD",      "Valorant Spike & Aim HUD",    "Keskin kızıl/siyah tasarım, Ping kararlılığı, GPU/WPM"),
            new ScreenDef(23, "G04", "cat_G", "MOBA / LoL & Dota Zamanlayıcı", "MOBA / LoL Session Timer",    "Altın/lacivert çerçeve, canlı kronometre, Ping, CPU/GPU"),
            new ScreenDef(24, "G05", "cat_G", "RPG / Witcher Immersion HUD",   "RPG / Witcher Immersion HUD", "Kızıl CPU ve zümrüt GPU can barları + VRAM & Watt"),
            new ScreenDef(25, "G06", "cat_G", "Cyberpunk 2077 Night City Pro", "Cyberpunk 2077 NC Pro",       "Sarı/camgöbeği NC2077 arayüzü, CPU/GPU/VRAM/Watt"),
            new ScreenDef(26, "G07", "cat_G", "Otomobil Devir Kadranı (GT)",   "GT Racing Tachometer Dials",  "Karbon 240° kırmızı bölgeli ikili ibre kadran + Watt"),
            new ScreenDef(27, "G08", "cat_G", "Yayıncı / OBS ON AIR Paneli",   "Streamer / OBS ON AIR",       "Gerçek Mikrofon AÇIK/SESSİZ rozeti, Upload MB/s, CPU"),
            new ScreenDef(28, "G09", "cat_G", "Aktif Oyun & Performans Kartı", "Active Game Performance",     "Çalışan oyun/uygulama adı, GPU Watt, VRAM, Ping"),
            new ScreenDef(29, "G10", "cat_G", "Taktik Siber Komuta HUD",       "Tactical Cyber Command HUD",  "Nişangah çerçeveli CPU/GPU barları, Ping, Ağ & Watt"),

            // 04: Medya & Ses Görselleştirici (M01-M10, IDs 30-39)
            new ScreenDef(30, "M01", "cat_M", "Gerçek Kapaklı Medya Cam Kart", "Real-Cover Media Glass",      "Gerçek Spotify/YT kapağı, adaptif renk, süre & CPU/GPU"),
            new ScreenDef(31, "M02", "cat_M", "Dönen Vinil Plak & Kapak",      "Spinning Vinyl Record",       "Ortada gerçek kapakla dönen plak, kol ve şarkı bilgisi"),
            new ScreenDef(32, "M03", "cat_M", "Gerçek Ses Reaktif Neon EQ",    "Real Audio Neon Spectrum",    "CoreAudio 16 bant neon EQ + zemin yansıması & kapaklar"),
            new ScreenDef(33, "M04", "cat_M", "Tam Kapak Sinematik Poster",    "Full-Bleed Cover Poster",     "Tam ekran gerçek kapak üstü cam başlık & süre çubuğu"),
            new ScreenDef(34, "M05", "cat_M", "Mini Kapak + 16-Bant EQ",       "Mini Cover + 16-Band EQ",     "Küçük albüm kapağı + parça adı + canlı CoreAudio EQ"),
            new ScreenDef(35, "M06", "cat_M", "Analog Çift İbreli VU Metre",   "Vintage Analog Dual VU",      "Gerçek Sol/Sağ hoparlör sesine tepkili ikiz ibreli VU"),
            new ScreenDef(36, "M07", "cat_M", "Stereo L/R İkiz LED Barları",   "Stereo L/R Twin LED Bars",    "Yatay yeşil→sarı→kırmızı L/R dB barları + Ses %"),
            new ScreenDef(37, "M08", "cat_M", "Canlı Ses Osiloskop Dalgası",   "Live Audio Oscilloscope",     "Hoparlör sesine göre titreşen parlayan osiloskop dalgası"),
            new ScreenDef(38, "M09", "cat_M", "Ses Kontrol & Mikser Stüdyosu", "Master Volume & Mic Mixer",   "Windows Ses % halkası, Sessiz durumu, Mikrofon rozeti"),
            new ScreenDef(39, "M10", "cat_M", "YouTube & Podcast Sinema",      "YouTube & Podcast Cinema",    "Gerçek video kapağı, YT/Spotify rozeti, süre & çubuk"),

            // 05: Kombine Kokpitler (K01-K10, IDs 40-49)
            new ScreenDef(40, "K01", "cat_K", "Ultra Kapaklı Kombine Deck",    "Ultra Cover Combo Deck",      "Üstte cam CPU/GPU/RAM/Saat, altta gerçek kapaklı medya", "cat_M"),
            new ScreenDef(41, "K02", "cat_K", "Sol Kapak + Sağ Donanım",       "Left Cover + Right Hardware", "Solda gerçek kapak, sağda cam CPU/GPU/RAM/Watt kartları", "cat_M"),
            new ScreenDef(42, "K03", "cat_K", "Saat, Sıcaklık + Gerçek EQ",    "Clock, Temps + Real EQ",      "Üstte saat & CPU/GPU, altta canlı CoreAudio 16-bant EQ", "cat_M"),
            new ScreenDef(43, "K04", "cat_K", "Dev Sıcaklık + Medya Hapı",     "Giant Temps + Media Pill",    "Dev CPU/GPU sıcaklıkları + cam Spotify/YouTube şeridi", "cat_M"),
            new ScreenDef(44, "K05", "cat_K", "Medya + Saat + Hava Durumu",    "Media + Clock + Weather",     "Saat, canlı hava ikonu + altta kapaklı çalan parça", "cat_M"),
            new ScreenDef(45, "K06", "cat_K", "LOQ Termal + Medya İstasyonu",  "LOQ Thermal + Media Dock",    "LOQ Fn+Q, Fan RPM, Watt + altta gerçek kapaklı medya", "cat_O"),
            new ScreenDef(46, "K07", "cat_K", "Aktif Uygulama + Sistem+Medya", "Active App + Sys + Media",    "Öndeki aktif pencere/oyun + CPU/GPU + çalan parça"),
            new ScreenDef(47, "K08", "cat_K", "Ağ/Ping + Donanım + Saat",      "Net/Ping + Hardware + Clock", "Canlı Down/Up/Ping + CPU/GPU göstergesi + Saat & Ses %"),
            new ScreenDef(48, "K09", "cat_K", "Batarya/Güç + Sistem + Hava",   "Battery/AC + System+Weather", "Laptop Batarya % / Şarj + CPU/GPU + canlı şehir havası"),
            new ScreenDef(49, "K10", "cat_K", "4 Bölgeli Komuta Merkezi",      "4-Quadrant Command Center",   "Saat, CPU/GPU, Hava Durumu ve Medya/Ses 4 cam bölge"),

            // 06: Saat & Takvim Tasarımları (S01-S10, IDs 50-59)
            new ScreenDef(50, "S01", "cat_S", "Derin Uzay & Nebula Saat",      "Deep Space Nebula Clock",     "Yıldız alanı, yörünge nebula arkı, saat, hava & CPU/GPU"),
            new ScreenDef(51, "S02", "cat_S", "Büyük Dijital Saat & Hava",     "Big Digital Clock & Weather", "Dev pürüzsüz saat, tarih, canlı hava & batarya şeridi"),
            new ScreenDef(52, "S03", "cat_S", "Nixie Vakum Tüp Saat",          "Nixie Vacuum Tube Clock",     "Sıcak parlayan cam vakum tüpler, saniye ve tarih"),
            new ScreenDef(53, "S04", "cat_S", "Analog Kronograf Kol Saati",    "Swiss Chronograph Watch",     "60 çizgili kronograf kadran, akıcı ibre, tarih & hava"),
            new ScreenDef(54, "S05", "cat_S", "Minimalist Takvim Yaprağı",     "Tear-Off Calendar Card",      "Kırmızı başlık gün yaprağı, saat ve canlı hava durumu"),
            new ScreenDef(55, "S06", "cat_S", "Dünya Saatleri (4 Şehir)",      "World Clocks (4 Cities)",     "Yerel/LDN/NY/TKY gerçek zaman dilimi + gece/gündüz"),
            new ScreenDef(56, "S07", "cat_S", "İkili Zaman Dilimi (Dev Saat)", "Dual Timezone Big Clock",     "Yan yana Yerel Saat ve UTC/Londra büyük dijital saat"),
            new ScreenDef(57, "S08", "cat_S", "Retro Flip-Clock (Yaprak)",     "Mechanical Flip-Clock",       "Mekanik ayrık yapraklı saat kartları + tarih & hava"),
            new ScreenDef(58, "S09", "cat_S", "İkili (Binary) LED Saat",       "Binary BCD LED Clock",        "Sütun bazlı parlayan ikili LED saat + alt sayısal bilgi"),
            new ScreenDef(59, "S10", "cat_S", "Saniye Halkalı Gece Saati",     "Night Mode Amber Ring Clock", "Göz yormayan sıcak kehribar gece saati + 60 sn halka"),

            // 07: Hava Durumu & Atmosfer (H01-H10, IDs 60-69)
            new ScreenDef(60, "H01", "cat_H", "Atmosferik Canlı Hava Kartı",   "Atmospheric Live Weather",    "Gökyüzü degradeli ikon, °C, Hissedilen, Nem %, Rüzgar"),
            new ScreenDef(61, "H02", "cat_H", "3 Günlük Hava Tahmini",         "3-Day Weather Forecast",      "Open-Meteo 3 günlük gerçek tahmin + Min/Max °C & ikon"),
            new ScreenDef(62, "H03", "cat_H", "Saatlik Sıcaklık Eğrisi (12s)", "12-Hour Temperature Curve",   "Gelecek 12 saatin canlı sıcaklık eğrisi + anlık °C"),
            new ScreenDef(63, "H04", "cat_H", "Güneş Yayı & Gün Işığı",        "Solar Arc & Daylight",        "Gerçek gün doğumu/batımına göre canlı güneş/ay konumu"),
            new ScreenDef(64, "H05", "cat_H", "Rüzgar Pusulası & Nem Paneli",  "Wind Compass & Humidity",     "Gerçek rüzgar yön oku, km/s, nem barı ve hissedilen °C"),
            new ScreenDef(65, "H06", "cat_H", "Yağış İhtimali & Basınç",       "Rain Chance & Barometer",     "Yağış ihtimali %, atmosfer basıncı hPa ve bulutluluk %"),
            new ScreenDef(66, "H07", "cat_H", "Minimalist Cam Hava & Saat",    "Frosted Glass Weather+Clock", "Buzlu cam kartta büyük °C + ikon + net saat"),
            new ScreenDef(67, "H08", "cat_H", "Gündüz/Gece Gökyüzü Manzarası", "Dynamic Sky Horizon",         "Saate ve havaya göre değişen gökyüzü, yıldız/yağmur"),
            new ScreenDef(68, "H09", "cat_H", "Hava + Sistem Özet Şeridi",     "Weather + System Strip",      "Üstte canlı hava kahraman kartı, altta CPU/GPU/RAM"),
            new ScreenDef(69, "H10", "cat_H", "Kompakt Hava Radar Kartı",      "Compact Weather Radar",       "Dönen yeşil radar taraması + şehir, °C, rüzgar, nem"),

            // 08: Üretkenlik, Yazılım & Odaklanma (P01-P10, IDs 70-79)
            new ScreenDef(70, "P01", "cat_P", "Pomodoro Odaklanma Halkası",    "Pomodoro Focus Ring",         "Dairesel geri sayım halkası, odak/mola ve tur sayısı"),
            new ScreenDef(71, "P02", "cat_P", "Kronometre & Tur Sayacı",       "Stopwatch & Lap Counter",     "0.1 sn hassasiyetli kronometre, son tur & canlı durum"),
            new ScreenDef(72, "P03", "cat_P", "WPM Hız & Günlük Tuş Grafiği",  "WPM Speed & Keystroke Graph", "Türkçe Q WPM, 40 noktalı hız grafiği, rekor & günlük tuş"),
            new ScreenDef(73, "P04", "cat_P", "Yapışkan Not & Geri Sayım",     "Sticky Note & Countdown",     "Kıvrık köşeli yapışkan not + hedef tarihe kalan gün"),
            new ScreenDef(74, "P05", "cat_P", "Toplantı / Mikrofon Tabelası",  "Meeting / Mic Mute Sign",     "Gerçek CoreAudio Mikrofon AÇIK (kırmızı) / SESSİZ (yeşil)"),
            new ScreenDef(75, "P06", "cat_P", "Derin Odaklanma & Motto",       "Deep Focus & Personal Quote", "Sade saat + kişisel motivasyon sözü & odak durumu"),
            new ScreenDef(76, "P07", "cat_P", "Batarya & Güç Tasarrufu",       "Battery & Power Monitor",     "Laptop pil %, şarj simgesi, kalan süre, GHz & GPU Watt"),
            new ScreenDef(77, "P08", "cat_P", "Klavye Kilit & Dil Göstergesi", "Lock Keys & Layout HUD",      "Büyük CAPS / NUM / SCRL / TR-EN rozetleri & bağlantı"),
            new ScreenDef(78, "P09", "cat_P", "Canlı Tuş Nabzı & Rekor WPM",   "Live Key Pulse & Peak WPM",   "Tuş bastıkça parlayan aktivite çubuğu, anlık/rekor WPM"),
            new ScreenDef(79, "P10", "cat_P", "Geliştirici (Dev) Konsolu",     "Developer System Console",    "Terminal stili: aktif IDE, CPU/RAM/Disk, Ping & Uptime"),

            // 09: Retro, Bilim-Kurgu & Estetik (R01-R10, IDs 80-89)
            new ScreenDef(80, "R01", "cat_R", "Synthwave Outrun Gün Batımı",   "Synthwave Outrun Sunset",     "80'ler neon güneş, akan perspektif ızgara, krom saat", "cat_S"),
            new ScreenDef(81, "R02", "cat_R", "Matrix Dijital Yağmur",         "Matrix Digital Rain",         "16 sütunlu parlak yeşil Matrix yağmuru + cam saat"),
            new ScreenDef(82, "R03", "cat_R", "GameBoy DMG Yeşil Ekran",       "GameBoy DMG Classic LCD",     "4 tonlu zeytin yeşili retro LCD, pil LED, CPU/GPU/Saat"),
            new ScreenDef(83, "R04", "cat_R", "Fallout Pip-Boy Terminali",     "Pip-Boy Green Terminal",      "Fosfor yeşil CRT tarama çizgileri, CPU/GPU/RAM barları"),
            new ScreenDef(84, "R05", "cat_R", "Star Trek LCARS Bilgisayar",    "Star Trek LCARS Console",     "Kehribar/lavanta LCARS köşe blokları + canlı sistem"),
            new ScreenDef(85, "R06", "cat_R", "Retro CRT Kehribar Terminal",   "Retro CRT Amber Monitor",     "Sıcak kehribar fosfor terminal: CPU, GPU, Ağ, Uptime"),
            new ScreenDef(86, "R07", "cat_R", "Vaporwave Pastel Pencere",      "Vaporwave 95 Aesthetic",      "Pembe/turkuaz retro pencere, canlı saat & hava/medya"),
            new ScreenDef(87, "R08", "cat_R", "Klasik BIOS / POST Ekranı",     "Classic BIOS POST Screen",    "Gerçek CPU/GPU modeli, RAM GB ve sıcaklık BIOS görünümü"),
            new ScreenDef(88, "R09", "cat_R", "Tokyo Siber Katana Neon",       "Tokyo Cyber Neon Frame",      "İndigo/kızıl/camgöbeği geometrik çerçeve, saat & sistem"),
            new ScreenDef(89, "R10", "cat_R", "Kuzey Işıkları (Aurora)",       "Aurora Borealis Ribbons",     "Akıcı zümrüt/mor kuzey ışıkları + net saat & hava"),

            // 10: Eğlence, Animasyon & Yerleşik OSD (E01-E10, IDs 90-99)
            new ScreenDef(90, "E01", "cat_E", "Piksel Bongo Cat (Tepkili)",    "Pixel Bongo Cat (Reactive)",  "Tuş bastıkça masaya vuran kedi + canlı WPM & tuş sayısı"),
            new ScreenDef(91, "E02", "cat_E", "Piksel Akvaryum (Canlı)",       "Pixel Aquarium Tank",         "Çoklu renkli balıklar, baloncuklar, yosunlar & saat"),
            new ScreenDef(92, "E03", "cat_E", "Retro Pong Saat",               "Retro Pong Clock",            "Canlı saati skor olarak oynayan klasik Pong oyunu"),
            new ScreenDef(93, "E04", "cat_E", "Piksel Siber Köpek (Luna)",     "Pixel Cyber Dog (Luna)",      "Boşta uyuyan, yazdıkça WPM hızında koşan piksel köpek"),
            new ScreenDef(94, "E05", "cat_E", "Piksel Şömine (Cozy Ateş)",     "Cozy Pixel Fireplace",        "Çıtırdayan ateş, yükselen kıvılcımlar + sıcak saat/hava"),
            new ScreenDef(95, "E06", "cat_E", "Yıldız Savaşı (Warp Hızı)",     "Warp Speed Starfield",        "CPU yüküne veya WPM'ye göre hızlanan 3D yıldız tüneli"),
            new ScreenDef(96, "E07", "cat_E", "Ses Reaktif Plazma Çemberi",    "Audio-Reactive Plasma Orb",   "CoreAudio hoparlör sesine göre nefes alan plazma halka"),
            new ScreenDef(97, "E08", "cat_E", "Canlı 68-Tuş Klavye Matrisi",   "Mini 68-Key Live Matrix",     "Tuş bastıkça parlayan mini VGN X68 şeması + canlı WPM"),
            new ScreenDef(98, "E09", "cat_E", "Sıcaklık Tepkili Plazma Alevi", "Temp-Reactive Plasma Flame",  "CPU/GPU sıcaklığına göre buz mavisinden kızıla dönen alev"),
            new ScreenDef(99, "E10", "cat_E", "Klavye Yerleşik Türkçe OSD",    "Keyboard Native Firmware OSD","Canlı yayını durdurur, klavyenin yerleşik OSD'sini açar"),

            // 11: Komik & Eğlenceli (F01-F10, IDs 100-109 — Pure Desk-Toy & Meme Fun!)
            new ScreenDef(100,"F01", "cat_F", "Zıplayan DVD Logosu (Köşe!)",   "Bouncing DVD Logo",           "Ekran köşelerinde zıplayan renkli DVD — köşeye değerse kutlama!"),
            new ScreenDef(101,"F02", "cat_F", "Nyan Cat Gökkuşağı Uzayda",     "Nyan Cat Rainbow Space",      "Yıldızların arasında dalgalı gökkuşağı bırakan piksel kedi"),
            new ScreenDef(102,"F03", "cat_F", "İnce Belli Çay & Buhar",        "Turkish Tea & Steam",         "Tavşan kanı ince belli çay bardağı, tüten buhar & 'ÇAY HAZIR'"),
            new ScreenDef(103,"F04", "cat_F", "\"Sorun Yok\" Ateş İçinde Köpek","\"This Is Fine\" Dog",       "Alevler arasında kahvesini yudumlayan sakin piksel köpek"),
            new ScreenDef(104,"F05", "cat_F", "Disko Kurbağa Dansı",           "Disco Frog Vibe",             "Müzik notaları ve disko ışıkları eşliğinde zıplayan kurbağa"),
            new ScreenDef(105,"F06", "cat_F", "Pac-Man Hayalet Kovalamaca",    "Pac-Man Ghost Chase",         "Neon labirentte yem yiyen Pac-Man ve peşindeki hayaletler"),
            new ScreenDef(106,"F07", "cat_F", "404 Beyin Bulunamadı (BSOD)",   "Mini BSOD 404 Brain Error",   "Komik mini Windows mavi ekran şakası: :( 404_BRAIN_NOT_FOUND"),
            new ScreenDef(107,"F08", "cat_F", "Sonsuz %99 Yükleniyor Şakası",  "Infinite 99.9% Loading",      "Asla %100 olmayan retro yükleme çubuğu ('Az kaldı... söz!')"),
            new ScreenDef(108,"F09", "cat_F", "Chrome Piksel T-Rex Koşusu",    "Chrome Pixel T-Rex Runner",   "Kaktüslerin üstünden otomatik atlayan sonsuz T-Rex koşusu"),
            new ScreenDef(109,"F10", "cat_F", "UFO İnek Kaçırma Operasyonu",   "UFO Cow Abduction",           "Yeşil çekim ışınıyla şaşkın ineği yukarı çeken piksel UFO"),

            // 12: Uzay, Doğa & Atmosfer (8 unique — duplicate Aurora & Warp removed!)
            new ScreenDef(110,"N01", "cat_N", "Güneş Sistemi Yörünge",         "Solar System Orrery",         "Dönen gezegen yörüngeleri, CPU/GPU sıcaklığı ve saat"),
            new ScreenDef(112,"N03", "cat_N", "Yağmurlu Siber Pencere",        "Rainy Cyberpunk Window",      "Neon şehir ışıkları arkasında canlı yağmur çizgileri"),
            new ScreenDef(113,"N04", "cat_N", "Kamp Ateşi & Kıvılcımlar",      "Campfire Sparks",             "Sıcak kamp ateşi animasyonu, yükselen kıvılcımlar ve ısı"),
            new ScreenDef(114,"N05", "cat_N", "Derin Okyanus Sonar",           "Deep Ocean Sonar",            "Dönen yeşil sonar ekranı ve canlı Ping ms göstergesi"),
            new ScreenDef(115,"N06", "cat_N", "Canlı Ay Fazı Gözlemevi",       "Moon Phase Observatory",      "Gerçek astronomik hesapla güncel ay evresi ve yüzde"),
            new ScreenDef(117,"N08", "cat_N", "Volkan Lav Termometresi",       "Volcano Lava Telemetry",      "Sıcaklığa göre yükselen dalgalı lav seviyesi"),
            new ScreenDef(118,"N09", "cat_N", "Sakura Çiçek Yağmuru",          "Sakura Blossom Drift",        "Süzülen pembe kiraz çiçekleri, saat ve hava durumu"),
            new ScreenDef(119,"N10", "cat_N", "Çöl Kumulları Günbatımı",       "Desert Dunes Sunset",         "Sıcak günbatımı gradyanı ve katmanlı kumul silüetleri"),

            // 13: Odak, İş & Finans (9 unique — duplicate Stopwatch removed!)
            new ScreenDef(120,"B01", "cat_B", "Canlı Sistem Endeks Tablosu",   "System Market Ticker",        "Borsa ekranı tarzında CPU, GPU, RAM ve WPM satırları"),
            new ScreenDef(121,"B02", "cat_B", "Yük Mum Grafiği (OHLC)",        "Load Candlestick Chart",      "Son CPU yük değişimlerini mum grafik olarak çizer"),
            new ScreenDef(122,"B03", "cat_B", "Kaynak Portföy Halkası",        "Resource Portfolio Ring",     "CPU, GPU, RAM ve Disk paylaşımını halka grafikte gösterir"),
            new ScreenDef(123,"B04", "cat_B", "Pomodoro Sprint Matrisi",       "Pomodoro Sprint Matrix",      "10'lu tamamlanan odak oturumu noktaları ve canlı sayaç"),
            new ScreenDef(125,"B06", "cat_B", "Derin Odak (Flow) İbresi",      "Deep Work Flow Gauge",        "WPM ve odak durumuna göre 0–100 canlı akış puanı"),
            new ScreenDef(126,"B07", "cat_B", "Günlük Tuş Hedefi (10K)",       "Daily Keystroke Quota",       "Günlük 10.000 tuş hedefine ilerleme çubuğu ve rekor WPM"),
            new ScreenDef(127,"B08", "cat_B", "4-4-4 Kutu Nefes Egzersizi",    "Box Breathing Pacer",         "Göz dinlendiren nefes al / tut / ver / dinlen rehberi"),
            new ScreenDef(128,"B09", "cat_B", "Su İçme Hatırlatıcısı",         "Desk Hydration Tracker",      "Saatlik animasyonlu su seviyesi ve kalan dakika"),
            new ScreenDef(129,"B10", "cat_B", "Günlük Verimlilik Özeti",       "Daily Productivity Score",    "Tuş, Pomodoro, hava ve klavye pilini tek kartta özetler"),

            // 14: Piksel Sanat & Arcade (7 unique — duplicate Pong/Aquarium/Fireplace removed!)
            new ScreenDef(130,"A01", "cat_A", "Space Invaders Dalgası",        "Space Invaders Wave",         "Klasik uzaylı dizilimi, lazer atışı ve canlı skor"),
            new ScreenDef(131,"A02", "cat_A", "Tetris Blok Yığını",            "Tetris Falling Blocks",       "Düşen neon bloklar, CPU tabanlı seviye ve saat"),
            new ScreenDef(133,"A04", "cat_A", "Yılan (Snake AI)",              "Snake AI Runner",             "Neon çerçevede kendi kendine dolaşan piksel yılan"),
            new ScreenDef(134,"A05", "cat_A", "Breakout Tuğla Kırma",          "Breakout Brick Smash",        "Renkli tuğlaları kıran retro top ve raket animasyonu"),
            new ScreenDef(135,"A06", "cat_A", "Flappy Siber Kuş",              "Flappy Cyber Bird",           "Neon boruların arasından süzülen piksel kuş"),
            new ScreenDef(137,"A08", "cat_A", "Masaüstü Evcil Dost (Pet)",     "Tamagotchi Desk Pet",         "Yazma hızına göre uyuyan, sevinen veya koşan dost"),
            new ScreenDef(138,"A09", "cat_A", "Retro Arcade Kabini",           "Retro Arcade Cabinet",        "Neon X68 Arcade tabelası ve yanıp sönen INSERT COIN"),

            // 15: Donanım Teşhis & Sistem Pro (9 unique — duplicate Net/Ping removed!)
            new ScreenDef(140,"D01", "cat_D", "X68 Tam Donanım Pasaportu",     "Full Hardware Passport",      "WIN/MAC, WinLock, CPU/GPU, RAM/Disk, Bağlantı ve Pil"),
            new ScreenDef(141,"D02", "cat_D", "Termal Isı Haritası",           "Thermal Heatmap Matrix",      "Sıcaklığa göre renk değiştiren 8×4 canlı ısı matrisi"),
            new ScreenDef(142,"D03", "cat_D", "CPU vs GPU Çift Kadran",        "CPU vs GPU Split Dial",       "Yan yana dairesel CPU ve GPU sıcaklık/yük kadranları"),
            new ScreenDef(143,"D04", "cat_D", "Bellek Blok Haritası",          "Memory Slab Allocator",       "RAM doluluk oranını 40 hücreli blok haritada gösterir"),
            new ScreenDef(144,"D05", "cat_D", "Disk Alan Radarı",              "Disk Storage Radar",          "Sistem diski yüzdesi, boş GB alanı ve saat"),
            new ScreenDef(146,"D07", "cat_D", "Güç & Batarya Akış Şeması",     "Battery & Power Flow",        "AC/Pil durumu, watt tüketimi ve akan enerji noktası"),
            new ScreenDef(147,"D08", "cat_D", "Aktif Pencere & Kilit Analizi", "Active Window Inspector",     "Öndeki uygulama, klavye dili, OS, WinLock, Caps/Num"),
            new ScreenDef(148,"D09", "cat_D", "Fan Eğrisi & Termal Nokta",     "Fan Curve Telemetry",         "Canlı fan RPM, sıcaklık eğrisi ve mevcut termal mod"),
            new ScreenDef(149,"D10", "cat_D", "Sistem Vital EKG",              "System Vital ECG",            "Canlı CPU yüküne göre atan kalp ritmi EKG çizgisi"),

            // 16: Sinematik & Cyber HUD (8 unique — duplicate Terminal & Oscilloscope removed!)
            new ScreenDef(150,"C01", "cat_C", "Blade Runner Yağmur HUD",       "Blade Runner 2049 Rain",      "Neon yağmur, pembe/camgöbeği HUD ve CPU/GPU kartı"),
            new ScreenDef(151,"C02", "cat_C", "Tron Işık İzleri",              "Tron Light Trails",           "Perspektif neon ızgara üzerinde akan ışık izleri"),
            new ScreenDef(152,"C03", "cat_C", "Ark Reaktör Çekirdeği",         "Arc Reactor Core",            "Dönen enerji çekirdeği, CPU yükü ve sıcaklık"),
            new ScreenDef(154,"C05", "cat_C", "Hologram Tel Küre",             "Hologram Wireframe Globe",    "Dönen 3D görünümlü tel küre, saat ve şehir havası"),
            new ScreenDef(156,"C07", "cat_C", "Uzay Gemisi Köprüsü",           "Starship Bridge HUD",         "Fütüristik kokpit çerçevesi, saat, kalkan ve güç"),
            new ScreenDef(157,"C08", "cat_C", "Neon Sinyal Kulesi",            "Neon Signal Tower",           "Yayılan radyo halkaları ve canlı Ping ms değeri"),
            new ScreenDef(158,"C09", "cat_C", "Kuantum Dalga Girişimi",        "Quantum Wave Interference",   "Üç renkli girişim dalgaları ve canlı saat"),
            new ScreenDef(159,"C10", "cat_C", "Cyberpunk Barkod Saat",         "Cyberpunk Barcode Clock",     "Sarı dijital saat, dinamik barkod ve CPU ısısı"),

            // 17: Yaşam Tarzı & Estetik (7 unique — duplicate Vinyl, Winter Window & Ripples removed!)
            new ScreenDef(160,"L01", "cat_L", "Kahve Buharı & Saat",           "Coffee Steam Clock",          "Tüten kahve fincanı, sıcak saat ve 'MOLA VAKTİ'"),
            new ScreenDef(161,"L02", "cat_L", "Lofi Gece Masası",              "Lofi Night Desk",             "Ay ışığı, masa lambası, saat ve çalan müzik"),
            new ScreenDef(162,"L03", "cat_L", "Minimalist Zen Dalgaları",      "Minimalist Zen Ripples",      "Huzurlu genişleyen su halkaları ve sade saat"),
            new ScreenDef(164,"L05", "cat_L", "İstanbul Boğaz Silüeti",        "Bosphorus Skyline",           "Altın ışıklı Boğaz köprüsü silüeti ve saat"),
            new ScreenDef(165,"L06", "cat_L", "Karlı Dağ Evi",                 "Snowy Mountain Cabin",        "Yağan kar, ışıklı dağ evi, saat ve hava derecesi"),
            new ScreenDef(168,"L09", "cat_L", "Gün Doğumu Gradyan Saat",       "Sunrise Gradient Clock",      "Sıcak gün doğumu renk geçişi üzerinde dev saat"),
            new ScreenDef(169,"L10", "cat_L", "Bauhaus Geometrik Sanat",       "Bauhaus Geometric Art",       "Krem zemin üzerinde klasik Bauhaus sanat saati"),
            new ScreenDef(170,"C11", "cat_C", "Retro Kaset Çalar (Mixtape)",   "Retro Cassette Mixtape",      "Dönen çift makaralı kaset, çalan şarkı ve ilerleme çubuğu"),
            new ScreenDef(171,"L11", "cat_L", "Minimalist Yörünge Saat",       "Minimalist Orbit Clock",      "VGN Mint & Pembe yörünge halkasında saniye noktası ve hava"),

            // === EQUALIZATION PACK: +95 UNIQUE SCREENS SO EVERY SINGLE ONE OF THE 17 CATEGORIES HAS EXACTLY 15! ===
            // T11-T15 (200..204)
            new ScreenDef(200,"T11", "cat_T", "CPU Dev Sıcaklık & Bar",        "CPU Hero Temp Bar",           "Büyük CPU sıcaklığı, GHz ve yük barı"),
            new ScreenDef(201,"T12", "cat_T", "CPU + RAM Çift Kadran",         "CPU + RAM Dual Rings",        "Yan yana CPU ve RAM halka göstergesi"),
            new ScreenDef(202,"T13", "cat_T", "GPU + Watt Çift Kadran",        "GPU + Watt Dual Rings",       "Yan yana GPU sıcaklığı ve Watt halkası"),
            new ScreenDef(203,"T14", "cat_T", "4'lü Isı & Yük Çubukları",      "4-Row Load & Heat Bars",      "CPU, GPU, RAM ve Disk yatay çubuk özeti"),
            new ScreenDef(204,"T15", "cat_T", "Sistem Çalışma Süresi",         "System Uptime Card",          "PC'nin açık kaldığı süre ve anlık özet"),
            // O11-O15 (205..209)
            new ScreenDef(205,"O11", "cat_O", "Corsair iCUE Altın Panel",      "Corsair iCUE Gold Panel",     "Sarı/siyah Corsair temalı CPU/GPU kartları"),
            new ScreenDef(206,"O12", "cat_O", "HyperX Kızıl Panel",            "HyperX Crimson Panel",        "Kırmızı/siyah HyperX temalı sistem paneli"),
            new ScreenDef(207,"O13", "cat_O", "Logitech G Buz Mavisi",         "Logitech G Ice Blue",         "Mavi/siyah Logitech G temalı sistem paneli"),
            new ScreenDef(208,"O14", "cat_O", "MSI Dragon Kırmızı",            "MSI Dragon Red",              "Kırmızı/koyu MSI temalı sistem paneli"),
            new ScreenDef(209,"O15", "cat_O", "NZXT CAM Mor Panel",            "NZXT CAM Purple",             "Mor/siyah minimalist NZXT temalı panel"),
            // G11-G15 (210..214)
            new ScreenDef(210,"G11", "cat_G", "Apex Legends HUD",              "Apex Legends HUD",            "Turuncu Apex temalı GPU/CPU & Ping"),
            new ScreenDef(211,"G12", "cat_G", "Dota 2 Savaş HUD",              "Dota 2 Battle HUD",           "Kızıl Dota 2 temalı performans kartı"),
            new ScreenDef(212,"G13", "cat_G", "Rocket League Boost HUD",       "Rocket League Boost HUD",     "Mavi Rocket League temalı GPU/Ping"),
            new ScreenDef(213,"G14", "cat_G", "Overwatch Turuncu HUD",         "Overwatch Orange HUD",        "Parlak turuncu espor performans HUD'ı"),
            new ScreenDef(214,"G15", "cat_G", "Elden Ring Altın HUD",          "Elden Ring Gold HUD",         "Koyu altın temalı RPG sistem HUD'ı"),
            // M11-M15 (215..219)
            new ScreenDef(215,"M11", "cat_M", "Spotify Yeşil Minimal",         "Spotify Minimal Card",        "Yeşil vurgulu sade şarkı ve süre kartı"),
            new ScreenDef(216,"M12", "cat_M", "Apple Music Cam Kart",          "Apple Music Glass Card",      "Pembe/kırmızı cam efektli müzik kartı"),
            new ScreenDef(217,"M13", "cat_M", "SoundCloud Turuncu Kart",       "SoundCloud Orange Card",      "Turuncu vurgulu müzik ve ilerleme kartı"),
            new ScreenDef(218,"M14", "cat_M", "Sade Saat + Müzik Şeridi",      "Minimal Clock + Music Pill",  "Büyük saat ve altında aktif şarkı şeridi"),
            new ScreenDef(219,"M15", "cat_M", "Dairesel Ses Spektrumu",        "Radial Audio Spectrum",       "16 kollu merkezden açılan ses spektrumu"),
            // K11-K15 (220..224)
            new ScreenDef(220,"K11", "cat_K", "Bölünmüş Neon Hava & Sistem",   "Split Neon Weather + Sys",    "Sol hava & saat, sağ CPU/GPU/RAM"),
            new ScreenDef(221,"K12", "cat_K", "Yeşil/Turuncu İkili Kokpit",    "Lime/Orange Split Cockpit",   "Sol hava & saat, sağ sistem özeti"),
            new ScreenDef(222,"K13", "cat_K", "Altın/Mavi İkili Kokpit",       "Gold/Blue Split Cockpit",     "Sol hava & saat, sağ sistem özeti"),
            new ScreenDef(223,"K14", "cat_K", "Saat + 3 Satır Sistem",         "Clock + 3-Row Telemetry",     "Saat, hava ve CPU/GPU/Ağ satırları"),
            new ScreenDef(224,"K15", "cat_K", "Hava + Çift Yük Çubuğu",        "Weather + Dual Load Bars",    "Büyük saat/hava + CPU/GPU çubukları"),
            // S11-S15 (225..229)
            new ScreenDef(225,"S11", "cat_S", "Mint Neon Dijital Saat",        "Mint Neon Digital Clock",     "Saniyeli camgöbeği minimalist saat"),
            new ScreenDef(226,"S12", "cat_S", "Altın Büyük Saat",              "Gold Giant Clock",            "Sıcak altın büyük OLED saat"),
            new ScreenDef(227,"S13", "cat_S", "Pembe LED Saniyeli Saat",       "Pink LED Clock",                "Pembe vurgulu net saniyeli saat"),
            new ScreenDef(228,"S14", "cat_S", "Türkçe Kelime Saati",           "Turkish Word Clock",          "Saati 'XX GEÇİYOR' şeklinde gösterir"),
            new ScreenDef(229,"S15", "cat_S", "Günün Yüzdesi Saati",           "Day Progress Clock",          "Günün yüzde kaçının bittiğini gösterir"),
            // H11-H15 (230..234)
            new ScreenDef(230,"H11", "cat_H", "Mavi Hava Özet Kartı",          "Blue Weather Hero",           "Koyu mavi zeminde dev °C ve şehir"),
            new ScreenDef(231,"H12", "cat_H", "Akşam Moru Hava Kartı",         "Evening Violet Weather",      "Mor akşam temalı büyük sıcaklık"),
            new ScreenDef(232,"H13", "cat_H", "6 Saatlik Sıcaklık Barları",    "6-Hour Temp Bars",            "Yaklaşan 6 saatin dikey ısı barları"),
            new ScreenDef(233,"H14", "cat_H", "Nem Kadranı & Sıcaklık",        "Humidity Dial + Temp",        "Büyük nem yüzdesi halkası ve °C"),
            new ScreenDef(234,"H15", "cat_H", "Rüzgar & Basınç Kartı",         "Wind & Pressure Card",        "km/s rüzgar hızı ve hPa basınç"),
            // P11-P15 (235..239)
            new ScreenDef(235,"P11", "cat_P", "Yıl İlerleme Çubuğu",           "Year Progress Bar",           "Yılın kaçıncı gününde olduğunu gösterir"),
            new ScreenDef(236,"P12", "cat_P", "Ay İlerleme Çubuğu",            "Month Progress Bar",          "Ayın tamamlanma yüzdesi ve gün"),
            new ScreenDef(237,"P13", "cat_P", "Büyük Gün Geri Sayımı",         "Big Days Countdown",          "Hedef tarihe kalan gün sayacı"),
            new ScreenDef(238,"P14", "cat_P", "Büyük Klavye Dil & OS Kartı",   "Large Layout & OS Card",      "TR/EN, Win/Mac, WinLock, Caps/Num"),
            new ScreenDef(239,"P15", "cat_P", "Altın Not Tabelası",            "Gold Sticky Note Banner",     "Kişisel notunuzu şık kartta gösterir"),
            // R11-R15 (240..244)
            new ScreenDef(240,"R11", "cat_R", "Amiga 500 Workbench",           "Amiga 500 Retro",             "Turuncu/lacivert Amiga sistem ekranı"),
            new ScreenDef(241,"R12", "cat_R", "Commodore 64 BASIC",            "Commodore 64 BASIC",          "Klasik C64 mavi/mor sistem ekranı"),
            new ScreenDef(242,"R13", "cat_R", "MS-DOS 6.2 Mavi Ekran",         "MS-DOS 6.2 Classic",          "Retro koyu mavi DOS sistem özeti"),
            new ScreenDef(243,"R14", "cat_R", "Atari 2600 Altın",              "Atari 2600 Retro",            "Sıcak altın/koyu Atari temalı ekran"),
            new ScreenDef(244,"R15", "cat_R", "Sega CRT Mavi",                 "Sega CRT Blue",               "Klasik Sega mavi çerçeveli CRT"),
            // E11-E15 (245..249)
            new ScreenDef(245,"E11", "cat_E", "Gökkuşağı Dalga Animasyon",     "Rainbow Wave Demo",           "Akıcı canlı gökkuşağı dalga ve saat"),
            new ScreenDef(246,"E12", "cat_E", "Ateş Nefesi Animasyon",         "Fire Breath Wave",            "Sıcak turuncu/kızıl dalgalı animasyon"),
            new ScreenDef(247,"E13", "cat_E", "Buz Dalgası Animasyon",         "Ice Wave Demo",               "Soğuk mavi/camgöbeği dalga animasyonu"),
            new ScreenDef(248,"E14", "cat_E", "Nefes Alan Mint Küre",          "Pulsing Mint Orb",            "VGN Mint renginde nefes alan küre"),
            new ScreenDef(249,"E15", "cat_E", "Nefes Alan Pembe Küre",         "Pulsing Pink Orb",            "VGN Pembe renginde nefes alan küre"),
            // F11-F15 (250..254)
            new ScreenDef(250,"F11", "cat_F", "Kahve Lazım! (0% Enerji)",      "Need Coffee Meme",            "Komik düşük enerji kahve uyarısı"),
            new ScreenDef(251,"F12", "cat_F", "ALT+F4? Emin misin?",           "ALT+F4 Confirm Meme",         "Komik sahte kapatma şakası"),
            new ScreenDef(252,"F13", "cat_F", "Bug Yok, Özellik!",             "Not a Bug Feature",           "Yazılımcı klasik espri kartı"),
            new ScreenDef(253,"F14", "cat_F", "Uyku Modu (5 dk daha)",         "Sleep Mode Meme",             "Uykulu esprili masa kartı"),
            new ScreenDef(254,"F15", "cat_F", "CTRL+S Kaydetmeyi Unutma!",     "Dont Forget Ctrl+S",          "Kayıt hatırlatma espri kartı"),
            // N11-N17 (255..261)
            new ScreenDef(255,"N11", "cat_N", "Deniz Feneri Gecesi",           "Lighthouse Night",            "Altın parıltılı gece deniz feneri"),
            new ScreenDef(256,"N12", "cat_N", "Gece Ormanı Ateşböceği",        "Night Forest Fireflies",      "Yeşil parıltılı gece ormanı manzarası"),
            new ScreenDef(257,"N13", "cat_N", "Kızıl Şafak Tepeleri",          "Crimson Dawn Hills",          "Sıcak kızıl-turuncu şafak manzarası"),
            new ScreenDef(258,"N14", "cat_N", "Buzul Mağara Işığı",            "Ice Cave Glow",               "Camgöbeği buzul mağara atmosferi"),
            new ScreenDef(259,"N15", "cat_N", "Ay Tutulması Gecesi",           "Lunar Eclipse Night",         "Kızıl ay tutulması atmosferi"),
            new ScreenDef(260,"N16", "cat_N", "Meteor Yağmuru",                "Meteor Shower Sky",           "Gece gökyüzünde akan beyaz ışıklar"),
            new ScreenDef(261,"N17", "cat_N", "Gökkuşağı Sisi",                "Neon Mist Horizon",           "Pembe-mor mistik sis manzarası"),
            // B11-B16 (262..267)
            new ScreenDef(262,"B11", "cat_B", "Hedef Odak Kartı",              "Goal Focus Card",             "WPM ve sıcaklık eşliğinde odak rozeti"),
            new ScreenDef(263,"B12", "cat_B", "E-Posta Saati Hatırlatıcı",     "Email Batch Reminder",        "Günde 2× mail kuralı hatırlatıcısı"),
            new ScreenDef(264,"B13", "cat_B", "20-20-20 Göz Dinlendirme",      "20-20-20 Eye Break",          "Göz sağlığı hatırlatma kartı"),
            new ScreenDef(265,"B14", "cat_B", "Dik Otur Hatırlatıcısı",        "Posture Reminder",            "Ergonomik oturuş hatırlatma kartı"),
            new ScreenDef(266,"B15", "cat_B", "Kod Derleme Modu",              "Clean Code Mode",             "Geliştirici odak rozeti"),
            new ScreenDef(267,"B16", "cat_B", "Tamamlanan Görev Özeti",        "Completed Tasks Badge",       "Günlük Pomodoro tamamlama özeti"),
            // A11-A18 (268..275)
            new ScreenDef(268,"A11", "cat_A", "8-Bit Kızıl Kalp",              "8-Bit Crimson Heart",         "Zıplayan piksel kızıl kalp ikonu"),
            new ScreenDef(269,"A12", "cat_A", "8-Bit Buz Kılıcı",              "8-Bit Ice Blade",             "Zıplayan piksel camgöbeği blok"),
            new ScreenDef(270,"A13", "cat_A", "8-Bit Altın Yıldız",            "8-Bit Gold Star",             "Parlayan retro altın piksel yıldız"),
            new ScreenDef(271,"A14", "cat_A", "8-Bit Mor İksir",               "8-Bit Purple Potion",         "Retro RPG mor mana iksiri kartı"),
            new ScreenDef(272,"A15", "cat_A", "8-Bit Mavi Kalkan",             "8-Bit Blue Shield",           "Retro savunma kalkanı piksel kartı"),
            new ScreenDef(273,"A16", "cat_A", "8-Bit Turuncu Roket",           "8-Bit Orange Rocket",         "Retro uzay roketi piksel kartı"),
            new ScreenDef(274,"A17", "cat_A", "8-Bit Sarı Altın",              "8-Bit Yellow Coin",           "Retro arcade jeton piksel kartı"),
            new ScreenDef(275,"A18", "cat_A", "8-Bit Yeşil Mantar",            "8-Bit Green 1UP",             "Retro 1UP piksel enerji kartı"),
            // D11-D16 (276..281)
            new ScreenDef(276,"D11", "cat_D", "CPU Anlık Frekans (GHz)",       "CPU Clock GHz Card",          "Büyük GHz göstergesi ve yük barı"),
            new ScreenDef(277,"D12", "cat_D", "GPU Güç Tüketimi (Watt)",       "GPU Power Watt Card",         "Büyük Watt göstergesi ve bar"),
            new ScreenDef(278,"D13", "cat_D", "VRAM Bellek Doluluğu",          "VRAM Usage Card",             "Kullanılan / Toplam VRAM ve bar"),
            new ScreenDef(279,"D14", "cat_D", "Klavye Pil Yüzdesi",            "Keyboard Battery Card",       "Gerçek VGN X68 pil % ve bar"),
            new ScreenDef(280,"D15", "cat_D", "Ping Gecikme Teşhisi",          "Ping Latency Card",           "Büyük ms gecikme değeri ve bar"),
            new ScreenDef(281,"D16", "cat_D", "Termal Mod Teşhis Kartı",       "Thermal Mode Card",           "Aktif termal mod ve CPU sıcaklık barı"),
            // C12-C17 (282..287)
            new ScreenDef(282,"C12", "cat_C", "Neon Kapı HUD",                 "Neon Gate HUD",               "Camgöbeği siber çerçeveli sistem HUD"),
            new ScreenDef(283,"C13", "cat_C", "Plazma Hat HUD",                "Plasma Line HUD",             "Pembe neon çerçeveli sistem HUD"),
            new ScreenDef(284,"C14", "cat_C", "Siber Kök HUD",                 "Cyber Root HUD",              "Zümrüt yeşil siber çerçeve HUD"),
            new ScreenDef(285,"C15", "cat_C", "Vapor Çizgi HUD",               "Vapor Line HUD",              "Mor vaporwave çerçeveli HUD"),
            new ScreenDef(286,"C16", "cat_C", "Solar HUD",                     "Solar Yellow HUD",            "Altın sarı fütüristik çerçeve HUD"),
            new ScreenDef(287,"C17", "cat_C", "Kristal Ağ HUD",                "Crystal Grid HUD",            "Mavi kristal çerçeveli sistem HUD"),
            // L12-L18 (288..294)
            new ScreenDef(288,"L12", "cat_L", "Kapadokya Akşamı",              "Cappadocia Dusk",             "Mor-turuncu sıcak Kapadokya gradyanı"),
            new ScreenDef(289,"L13", "cat_L", "Sahil Esintisi",                "Coastal Breeze",              "Deniz mavisi ve Mint huzurlu saat"),
            new ScreenDef(290,"L14", "cat_L", "Kahve Dükkanı",                 "Coffee Shop Warmth",          "Sıcak kahve tonlarında minimalist saat"),
            new ScreenDef(291,"L15", "cat_L", "Gece Kütüphanesi",              "Midnight Library",            "Altın/koyu sakin çalışma saati"),
            new ScreenDef(292,"L16", "cat_L", "Gece Treni",                    "Night Train Glow",            "Pembe/lacivert yolculuk temalı saat"),
            new ScreenDef(293,"L17", "cat_L", "Yıldızlı Çadır Kampı",          "Starry Tent Camp",            "Yeşil/lacivert kamp gecesi saati"),
            new ScreenDef(294,"L18", "cat_L", "Sonbahar Parkı",                "Autumn Park Breeze",          "Sıcak sonbahar tonlarında saat"),

            // 18: Canlı Renkli Zemin (W01-W15, IDs 295..309) — Backlight sızmasını gizleyen doygun gradyan TFT ekranlar!
            new ScreenDef(295,"W01", "cat_W", "Gün Batımı Mercan",             "Sunset Coral Ridge",          "Sıcak mercan-magenta gradyan, güneş diski, saat & sistem"),
            new ScreenDef(296,"W02", "cat_W", "Tropikal VGN Mint & Mor",       "Tropical VGN Mint & Violet",  "VGN imza mint/mor/pembe şeritler, cam kart, pil & saat"),
            new ScreenDef(297,"W03", "cat_W", "Şeftali & Lavanta Cam",         "Peach & Lavender Glass",      "Pastel gradyan, buzlu beyaz kart, hava & saat"),
            new ScreenDef(298,"W04", "cat_W", "Elektrik Kobalt İkili",         "Electric Cobalt Dual",        "Canlı kobalt-gökyüzü gradyan, çift CPU/GPU kartı"),
            new ScreenDef(299,"W05", "cat_W", "Zümrüt Orman Tepeleri",         "Emerald Forest Hills",        "Parlak zümrüt-yeşil dağ silüeti, saat & sıcaklık"),
            new ScreenDef(300,"W06", "cat_W", "Kiraz Çiçeği (Sakura)",         "Sakura Blossom Drift",        "Canlı pembe-gül gradyan, süzülen yapraklar & saat"),
            new ScreenDef(301,"W07", "cat_W", "Kehribar & Altın Parıltı",      "Warm Amber & Gold Glow",      "Sıcak kehribar-turuncu gradyan, dev saat & özet"),
            new ScreenDef(302,"W08", "cat_W", "Sıcak Krem Kağıt (Açık)",       "Warm Cream Paper Light",      "Açık krem e-ink benzeri zemin, koyu mürekkep tipografi"),
            new ScreenDef(303,"W09", "cat_W", "Kutup Buzulu Kristal",          "Ice Glacier Crystals",        "Buz mavisi-lavanta gradyan, kristal üçgenler & hava"),
            new ScreenDef(304,"W10", "cat_W", "Berry Pop & Canlı EQ",          "Berry Pop & Audio EQ",        "Canlı fuşya-mor gradyan, medya başlığı & 16-bant EQ"),
            new ScreenDef(305,"W11", "cat_W", "Akdeniz Sahil Dalgası",         "Mediterranean Wave",          "Turkuaz-kum ufku, hareketli dalga çizgisi & hava"),
            new ScreenDef(306,"W12", "cat_W", "Bauhaus Renk Blokları",         "Bauhaus Color Blocks",        "Kırmızı/mavi/sarı/krem tasarım posteri, saat & RAM"),
            new ScreenDef(307,"W13", "cat_W", "Narenciye Enerji Kartı",        "Citrus Energy Cards",         "Mandalina-altın gradyan, saat ve CPU/GPU kartları"),
            new ScreenDef(308,"W14", "cat_W", "Adaçayı & Terra (İskandinav)",  "Sage & Terracotta Arch",      "Yumuşak adaçayı-kiremit gradyan, minimal kemer saat"),
            new ScreenDef(309,"W15", "cat_W", "Prizma Gökkuşağı Cam",          "Prism Rainbow Glass",         "Tam gökkuşağı prizma gradyanı üstü koyu buzlu cam HUD")
        };

        public static bool IsNativeMode(int mode) { return mode == 99; }
        public static bool IsFastAnimMode(int mode) {
            return mode == 11 || mode == 13 || mode == 20 || mode == 31 || mode == 32 ||
                   mode == 34 || mode == 35 || mode == 36 || mode == 37 || mode == 42 ||
                   mode == 50 || mode == 69 || mode == 80 || mode == 81 || mode == 89 ||
                   (mode >= 90 && mode <= 98) || (mode >= 100 && mode <= 119) ||
                   mode == 127 || (mode >= 130 && mode <= 139) || mode == 141 || mode == 146 || mode == 149 ||
                   (mode >= 150 && mode <= 159) || mode == 162 || mode == 165 || mode == 166 || mode == 167 || mode == 170 || mode == 171;
        }
        public static ScreenDef FindById(int id) {
            if (id >= 0 && id < Screens.Length && Screens[id].Id == id) return Screens[id];
            foreach (var s in Screens) if (s.Id == id) return s;
            return Screens[0];
        }

        // Cached fonts (zero per-frame allocations!)
        static readonly Font F55 = new Font("Consolas", 6.0f, FontStyle.Regular);
        static readonly Font F6  = new Font("Consolas", 6.5f, FontStyle.Regular);
        static readonly Font F6B = new Font("Consolas", 6.5f, FontStyle.Bold);
        static readonly Font F7  = new Font("Consolas", 7.2f, FontStyle.Bold);
        static readonly Font F8  = new Font("Consolas", 8.2f, FontStyle.Bold);
        static readonly Font F9  = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        static readonly Font F10 = new Font("Consolas", 10.5f, FontStyle.Bold);
        static readonly Font F13 = new Font("Consolas", 13.5f, FontStyle.Bold);
        static readonly Font F16 = new Font("Consolas", 16.5f, FontStyle.Bold);
        static readonly Font F20 = new Font("Consolas", 20f, FontStyle.Bold);
        static readonly Font F24 = new Font("Consolas", 23f, FontStyle.Bold);

        static readonly Bitmap _carbonBg = BuildCarbonBg();
        static Bitmap BuildCarbonBg() {
            var b = new Bitmap(160, 96, PixelFormat.Format24bppRgb);
            for (int y = 0; y < 96; y++)
                for (int x = 0; x < 160; x++) {
                    int m = (x + y) & 3;
                    bool hi = (m == 0) || (m == 1 && ((y & 1) == 0));
                    int r = hi ? 21 : 12, g = hi ? 26 : 15, bl = hi ? 36 : 21;
                    if (x < 8 || x > 152 || y < 5 || y > 90) { r = r * 82 / 100; g = g * 82 / 100; bl = bl * 82 / 100; }
                    b.SetPixel(x, y, Color.FromArgb(r, g, bl));
                }
            return b;
        }

        // Shared Palette
        static readonly Color C_BG      = Color.FromArgb(8, 10, 16);
        static readonly Color C_CARD    = Color.FromArgb(20, 25, 36);
        static readonly Color C_LOQ_BG  = Color.FromArgb(14, 17, 24);
        static readonly Color C_LOQ_CRD = Color.FromArgb(26, 32, 46);
        static readonly Color C_LOQ_BRD = Color.FromArgb(50, 62, 82);
        static readonly Color C_LOQ_RED = Color.FromArgb(226, 35, 26);
        static readonly Color C_LOQ_ICE = Color.FromArgb(0, 212, 255);
        static readonly Color C_CYAN    = Color.FromArgb(0, 225, 255);
        static readonly Color C_GREEN   = Color.FromArgb(30, 215, 96);
        static readonly Color C_ORANGE  = Color.FromArgb(255, 165, 30);
        static readonly Color C_RED     = Color.FromArgb(255, 55, 65);
        static readonly Color C_PURPLE  = Color.FromArgb(180, 90, 255);
        static readonly Color C_YELLOW  = Color.FromArgb(250, 225, 45);
        static readonly Color C_MUTED   = Color.FromArgb(145, 158, 180);

        // Zero-fake-data formatters
        static string FmtT(int t) { return t > 0 ? t + "°" : "--°"; }
        static string FmtTC(int t) { return t > 0 ? t + "°C" : "--°C"; }
        static string FmtWT(LiveState s) { return s.WeatherLoaded ? s.WeatherTempC + "°C" : "--°C"; }
        static string FmtW(LiveState s) { return s.GpuOk && s.GpuPowerOk ? s.GpuPowerW + "W" : "--W"; }
        static string FmtVram(LiveState s) { return (s.GpuOk && s.GpuVramTotalGb > 0.1) ? string.Format("{0:F1}/{1:F0}G", s.GpuVramUsedGb, s.GpuVramTotalGb) : "--"; }
        static string FmtSpd(double v) { return v >= 10.0 ? string.Format("{0:F0}", v) : string.Format("{0:F1}", v); }
        static string ShortCity(string city) {
            if (string.IsNullOrWhiteSpace(city)) return "Şehir";
            int c = city.IndexOf(',');
            string s = (c > 0 ? city.Substring(0, c) : city).Trim();
            return s.Length > 0 ? s : "Şehir";
        }
        static string AppUpper(string app) { return string.IsNullOrEmpty(app) ? "MEDYA" : app.ToUpperInvariant(); }
        static Color ThermalCol(string mode) {
            if (mode == "Sessiz") return Color.FromArgb(41, 182, 246);
            if (mode == "Dengeli") return Color.FromArgb(236, 239, 244);
            if (mode == "Performans") return C_LOQ_RED;
            if (mode == "Ekstrem") return Color.FromArgb(255, 61, 0);
            if (mode == "Özel") return Color.FromArgb(179, 102, 255);
            return C_LOQ_ICE;
        }
        static string ShortThermal(string mode) {
            if (mode == "Performans") return "PERF";
            if (mode == "Dengeli") return "DENG";
            if (mode == "Sessiz") return "SESSİZ";
            if (mode == "Ekstrem") return "EKST";
            if (mode == "Özel") return "ÖZEL";
            return "OTO";
        }
        static Color MediaCol(LiveState s) {
            if (!s.MediaPlaying) return C_MUTED;
            string a = s.MediaApp ?? "";
            if (a.IndexOf("Spotify", StringComparison.OrdinalIgnoreCase) >= 0) return C_GREEN;
            if (a.IndexOf("YouTube", StringComparison.OrdinalIgnoreCase) >= 0) return C_RED;
            return C_CYAN;
        }
        static string MediaIcon(LiveState s) {
            if (!s.MediaPlaying) return "II";
            string a = s.MediaApp ?? "";
            return a.IndexOf("Spotify", StringComparison.OrdinalIgnoreCase) >= 0 ? "♫" : "▶";
        }
        static Color HeatColor(int temp) {
            if (temp <= 0) return C_MUTED;
            if (temp >= 82) return C_RED;
            if (temp >= 68) return C_ORANGE;
            if (temp >= 52) return C_CYAN;
            return C_GREEN;
        }
        static Color GpuHeatColor(int temp) {
            if (temp <= 0) return C_MUTED;
            if (temp >= 82) return C_RED;
            if (temp >= 74) return C_ORANGE;
            return C_GREEN;
        }
        static Color MixCol(Color a, Color b, float t) {
            return Color.FromArgb((int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
        }
        static Color AdaptiveBackdrop(Color dom, Color fallback) {
            Color src = dom.IsEmpty ? fallback : dom;
            return MixCol(Color.FromArgb(14, 18, 28), src, 0.44f);
        }
        static Color AdaptiveAccent(Color dom, Color fallback) {
            if (dom.IsEmpty) return fallback;
            double lum = 0.299 * dom.R + 0.587 * dom.G + 0.114 * dom.B;
            int sat = Math.Max(dom.R, Math.Max(dom.G, dom.B)) - Math.Min(dom.R, Math.Min(dom.G, dom.B));
            return (lum < 95 || sat < 35) ? fallback : dom;
        }
        static string TrDay(DayOfWeek d) {
            switch (d) {
                case DayOfWeek.Monday: return "PZT"; case DayOfWeek.Tuesday: return "SAL";
                case DayOfWeek.Wednesday: return "ÇAR"; case DayOfWeek.Thursday: return "PER";
                case DayOfWeek.Friday: return "CUM"; case DayOfWeek.Saturday: return "CMT";
                default: return "PAZ";
            }
        }
        static string TrMonth(int m) {
            string[] ms = { "", "OCAK", "ŞUBAT", "MART", "NİSAN", "MAYIS", "HAZİRAN", "TEMMUZ", "AĞUSTOS", "EYLÜL", "EKİM", "KASIM", "ARALIK" };
            return (m >= 1 && m <= 12) ? ms[m] : "";
        }
        static double ParseHmHours(string hm, double defVal) {
            if (string.IsNullOrEmpty(hm) || hm.Length < 5 || hm[2] != ':') return defVal;
            int h, m;
            return (int.TryParse(hm.Substring(0, 2), out h) && int.TryParse(hm.Substring(3, 2), out m)) ? (h + m / 60.0) : defVal;
        }

        // ==================== HYBRID AA TEXT & GLASS/NEON PRIMITIVES ====================
        static void SetHint(Graphics g, Font f) {
            g.TextRenderingHint = (f.Size >= 12f) ? TextRenderingHint.AntiAliasGridFit : TextRenderingHint.SingleBitPerPixelGridFit;
        }
        static string ClipPx(Graphics g, string text, Font f, int maxPx) {
            if (string.IsNullOrEmpty(text)) return "";
            if (g.MeasureString(text, f, 1000, StringFormat.GenericTypographic).Width <= maxPx) return text;
            string s = text;
            while (s.Length > 1 && g.MeasureString(s + "…", f, 1000, StringFormat.GenericTypographic).Width > maxPx)
                s = s.Substring(0, s.Length - 1);
            return s + "…";
        }
        static void DrawText(Graphics g, string text, Font f, Color c, int x, int y) {
            SetHint(g, f);
            using (var b = new SolidBrush(c)) g.DrawString(text, f, b, x, y, StringFormat.GenericTypographic);
        }
        static void DrawRight(Graphics g, string text, Font f, Color c, int rightX, int y) {
            SetHint(g, f);
            float w = g.MeasureString(text, f, 1000, StringFormat.GenericTypographic).Width;
            using (var b = new SolidBrush(c)) g.DrawString(text, f, b, rightX - w, y, StringFormat.GenericTypographic);
        }
        static void DrawCenter(Graphics g, string text, Font f, Color c, int cx, int y) {
            SetHint(g, f);
            float w = g.MeasureString(text, f, 1000, StringFormat.GenericTypographic).Width;
            using (var b = new SolidBrush(c)) g.DrawString(text, f, b, cx - w / 2f, y, StringFormat.GenericTypographic);
        }
        static GraphicsPath MakeRoundPath(int x, int y, int w, int h, int r) {
            var gp = new GraphicsPath();
            int d = Math.Min(r * 2, Math.Min(w, h));
            if (d <= 0) { gp.AddRectangle(new Rectangle(x, y, w, h)); return gp; }
            gp.AddArc(x, y, d, d, 180, 90);
            gp.AddArc(x + w - d, y, d, d, 270, 90);
            gp.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            gp.AddArc(x, y + h - d, d, d, 90, 90);
            gp.CloseFigure();
            return gp;
        }
        static void FillRoundRect(Graphics g, Brush b, int x, int y, int w, int h, int r) {
            using (var gp = MakeRoundPath(x, y, w, h, r)) g.FillPath(b, gp);
        }
        static void DrawRoundRect(Graphics g, Pen p, int x, int y, int w, int h, int r) {
            using (var gp = MakeRoundPath(x, y, w, h, r)) g.DrawPath(p, gp);
        }
        static void DrawGlassCard(Graphics g, int x, int y, int w, int h, int r, Color fill, Color border, int topSpecAlpha = 55) {
            using (var b = new SolidBrush(fill)) FillRoundRect(g, b, x, y, w, h, r);
            using (var p = new Pen(border, 1f)) DrawRoundRect(g, p, x, y, w, h, r);
            if (topSpecAlpha > 0 && w > r * 2 + 2)
                using (var sp = new Pen(Color.FromArgb(topSpecAlpha, 255, 255, 255), 1f))
                    g.DrawLine(sp, x + r, y + 1, x + w - r, y + 1);
        }
        static void DrawNeonArc(Graphics g, int cx, int cy, int r, float startDeg, float sweepDeg, float coreW, Color col) {
            if (sweepDeg <= 0.5f) return;
            var rect = new Rectangle(cx - r, cy - r, r * 2, r * 2);
            using (var p1 = new Pen(Color.FromArgb(38, col), coreW + 6f) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawArc(p1, rect, startDeg, sweepDeg);
            using (var p2 = new Pen(Color.FromArgb(95, col), coreW + 2.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawArc(p2, rect, startDeg, sweepDeg);
            using (var p3 = new Pen(col, coreW) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawArc(p3, rect, startDeg, sweepDeg);
            using (var p4 = new Pen(Color.FromArgb(145, 255, 255, 255), 1f) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawArc(p4, rect, startDeg, sweepDeg);
        }
        static void DrawGlowingBar(Graphics g, int x, int y, int w, int h, int pct, Color col) {
            pct = Math.Max(0, Math.Min(100, pct));
            using (var bg = new SolidBrush(Color.FromArgb(28, 34, 48))) FillRoundRect(g, bg, x, y, w, h, Math.Min(2, h / 2));
            int fw = (int)Math.Round(w * pct / 100.0);
            if (fw >= 2) {
                using (var lg = new LinearGradientBrush(new Rectangle(x, y, Math.Max(2, fw), Math.Max(2, h)), MixCol(col, Color.Black, 0.45f), col, 0f))
                    FillRoundRect(g, lg, x, y, fw, h, Math.Min(2, h / 2));
                using (var tip = new SolidBrush(Color.FromArgb(215, 255, 255, 255)))
                    g.FillRectangle(tip, x + fw - 2, y, 2, h);
            }
        }
        static void DrawBar(Graphics g, int x, int y, int w, int h, int pct, Color col) {
            pct = Math.Max(0, Math.Min(100, pct));
            using (var bg = new SolidBrush(Color.FromArgb(36, 42, 56))) g.FillRectangle(bg, x, y, w, h);
            int fw = (int)Math.Round(w * pct / 100.0);
            if (fw > 0) using (var fg = new SolidBrush(col)) g.FillRectangle(fg, x, y, fw, h);
        }
        static void DrawDonut(Graphics g, int cx, int cy, int r, int thick, int pct, Color col) {
            pct = Math.Max(0, Math.Min(100, pct));
            var rect = new Rectangle(cx - r, cy - r, r * 2, r * 2);
            using (var pBg = new Pen(Color.FromArgb(38, 44, 58), thick)) g.DrawArc(pBg, rect, 0, 360);
            if (pct > 0) using (var pFg = new Pen(col, thick) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawArc(pFg, rect, -90, (float)(360.0 * pct / 100.0));
        }
        static void DrawRoundedCover(Graphics g, Image art, int x, int y, int w, int h, int r, Color fallbackCol, string fallbackGlyph) {
            var state = g.Save();
            using (var clip = MakeRoundPath(x, y, w, h, r)) {
                g.SetClip(clip);
                if (art != null) {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    int sw = art.Width, sh = art.Height, srcY = 0, srcH = sh;
                    var bmp = art as Bitmap;
                    if (bmp != null && sw >= 32 && sh >= 32) {
                        int maxTrim = sh * 22 / 100, topTrim = 0, botTrim = 0;
                        for (int ry = 0; ry < maxTrim; ry++) {
                            bool dark = true;
                            for (int k = 1; k <= 5; k++) { Color px = bmp.GetPixel(sw * k / 6, ry); if (px.R + px.G + px.B > 36) { dark = false; break; } }
                            if (dark) topTrim = ry + 1; else break;
                        }
                        for (int ry = 0; ry < maxTrim; ry++) {
                            bool dark = true;
                            for (int k = 1; k <= 5; k++) { Color px = bmp.GetPixel(sw * k / 6, sh - 1 - ry); if (px.R + px.G + px.B > 36) { dark = false; break; } }
                            if (dark) botTrim = ry + 1; else break;
                        }
                        if (topTrim >= 4 && botTrim >= 4) { srcY = topTrim; srcH = sh - topTrim - botTrim; }
                    }
                    if (srcY == 0 && sw > sh && Math.Abs((double)sw / sh - 4.0 / 3.0) < 0.06) { srcH = (int)(sh * 0.74); srcY = (sh - srcH) / 2; }
                    int crop = Math.Min(sw, srcH);
                    g.DrawImage(art, new Rectangle(x, y, w, h), new Rectangle((sw - crop) / 2, srcY + (srcH - crop) / 2, crop, crop), GraphicsUnit.Pixel);
                } else {
                    using (var lg = new LinearGradientBrush(new Rectangle(x, y, w, h), MixCol(fallbackCol, Color.Black, 0.22f), MixCol(fallbackCol, Color.Black, 0.72f), 135f))
                        g.FillRectangle(lg, x, y, w, h);
                    using (var rp = new Pen(Color.FromArgb(55, 255, 255, 255), 1.2f)) g.DrawEllipse(rp, x + 6, y + 6, w - 12, h - 12);
                    DrawCenter(g, fallbackGlyph, w >= 46 ? F16 : (w >= 26 ? F10 : F7), Color.White, x + w / 2, y + (w >= 46 ? (h - 24) / 2 : (w >= 26 ? (h - 15) / 2 : (h - 10) / 2)));
                }
            }
            g.Restore(state);
            using (var rim = new Pen(Color.FromArgb(78, 255, 255, 255), 1f)) DrawRoundRect(g, rim, x, y, w, h, r);
        }
        static void DrawTurbineFan(Graphics g, int cx, int cy, int r, double ang, Color col) {
            using (var bg = new SolidBrush(Color.FromArgb(14, 18, 26))) g.FillEllipse(bg, cx - r, cy - r, r * 2, r * 2);
            using (var bz = new Pen(Color.FromArgb(66, 78, 100), 1.4f)) g.DrawEllipse(bz, cx - r, cy - r, r * 2, r * 2);
            for (int b = 0; b < 5; b++) {
                double a0 = ang + b * (2.0 * Math.PI / 5.0), aMid = a0 + 0.34, aTip = a0 + 0.62;
                var p0 = new PointF(cx + (float)(2.2 * Math.Cos(a0)), cy + (float)(2.2 * Math.Sin(a0)));
                var pm = new PointF(cx + (float)((r * 0.56) * Math.Cos(aMid)), cy + (float)((r * 0.56) * Math.Sin(aMid)));
                var pt = new PointF(cx + (float)((r - 1.8) * Math.Cos(aTip)), cy + (float)((r - 1.8) * Math.Sin(aTip)));
                using (var pen = new Pen(col, r >= 14 ? 2.1f : 1.7f) { EndCap = LineCap.Round }) g.DrawCurve(pen, new[] { p0, pm, pt }, 0.6f);
            }
            using (var h = new SolidBrush(Color.FromArgb(46, 56, 74))) g.FillEllipse(h, cx - 3, cy - 3, 6, 6);
            using (var c = new SolidBrush(Color.White)) g.FillEllipse(c, cx - 1, cy - 1, 2, 2);
        }
        static void DrawRichWeatherIcon(Graphics g, int code, bool isNight, int x, int y) {
            if (code >= 0 && code <= 1) {
                if (isNight) {
                    using (var gl = new SolidBrush(Color.FromArgb(45, 145, 200, 255))) g.FillEllipse(gl, x + 5, y + 5, 30, 30);
                    using (var m = new SolidBrush(Color.FromArgb(205, 230, 255))) g.FillEllipse(m, x + 9, y + 9, 22, 22);
                    using (var cut = new SolidBrush(Color.FromArgb(10, 16, 40))) g.FillEllipse(cut, x + 16, y + 6, 18, 18);
                } else {
                    using (var gl = new SolidBrush(Color.FromArgb(55, 255, 210, 40))) g.FillEllipse(gl, x + 3, y + 3, 34, 34);
                    using (var lg = new LinearGradientBrush(new Rectangle(x + 8, y + 8, 24, 24), Color.FromArgb(255, 245, 110), Color.FromArgb(255, 165, 20), 135f))
                        g.FillEllipse(lg, x + 8, y + 8, 24, 24);
                }
            } else if (code == 2) {
                if (!isNight) using (var s = new SolidBrush(C_YELLOW)) g.FillEllipse(s, x + 4, y + 4, 18, 18);
                else using (var m = new SolidBrush(Color.FromArgb(180, 210, 250))) g.FillEllipse(m, x + 5, y + 5, 16, 16);
                using (var c1 = new SolidBrush(Color.FromArgb(185, 202, 224))) { g.FillEllipse(c1, x + 10, y + 16, 16, 14); g.FillEllipse(c1, x + 18, y + 13, 18, 17); }
                using (var c2 = new SolidBrush(Color.FromArgb(228, 238, 250))) { g.FillEllipse(c2, x + 12, y + 18, 14, 11); g.FillEllipse(c2, x + 20, y + 15, 15, 14); g.FillRectangle(c2, x + 15, y + 22, 16, 8); }
            } else if ((code >= 71 && code <= 77) || (code >= 85 && code <= 86)) {
                using (var c = new SolidBrush(Color.FromArgb(190, 210, 235))) { g.FillEllipse(c, x + 6, y + 7, 18, 14); g.FillEllipse(c, x + 16, y + 4, 20, 17); }
                using (var sn = new SolidBrush(Color.White)) { g.FillEllipse(sn, x + 10, y + 26, 4, 4); g.FillEllipse(sn, x + 20, y + 30, 4, 4); g.FillEllipse(sn, x + 29, y + 25, 4, 4); }
            } else if (code >= 51 && code <= 82) {
                using (var c = new SolidBrush(Color.FromArgb(150, 168, 195))) { g.FillEllipse(c, x + 6, y + 7, 18, 14); g.FillEllipse(c, x + 16, y + 4, 20, 17); g.FillRectangle(c, x + 11, y + 14, 20, 7); }
                using (var p = new Pen(C_CYAN, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round }) {
                    g.DrawLine(p, x + 12, y + 24, x + 9, y + 34); g.DrawLine(p, x + 21, y + 24, x + 18, y + 36); g.DrawLine(p, x + 30, y + 24, x + 27, y + 34);
                }
            } else if (code >= 95) {
                using (var c = new SolidBrush(Color.FromArgb(115, 128, 152))) { g.FillEllipse(c, x + 6, y + 6, 18, 14); g.FillEllipse(c, x + 16, y + 4, 20, 16); }
                using (var bolt = new Pen(C_YELLOW, 2.2f)) g.DrawLines(bolt, new[] { new Point(x + 22, y + 19), new Point(x + 17, y + 28), new Point(x + 23, y + 28), new Point(x + 18, y + 38) });
            } else {
                using (var c1 = new SolidBrush(Color.FromArgb(155, 172, 198))) { g.FillEllipse(c1, x + 6, y + 13, 18, 15); g.FillEllipse(c1, x + 16, y + 9, 20, 19); }
                using (var c2 = new SolidBrush(Color.FromArgb(208, 222, 240))) { g.FillEllipse(c2, x + 9, y + 15, 15, 12); g.FillEllipse(c2, x + 19, y + 12, 16, 15); g.FillRectangle(c2, x + 12, y + 20, 18, 8); }
            }
        }
        static void DrawMiniWeatherIcon(Graphics g, int code, int cx, int cy) {
            if (code >= 0 && code <= 1) using (var b = new SolidBrush(C_YELLOW)) g.FillEllipse(b, cx - 5, cy - 5, 10, 10);
            else if (code >= 51 && code <= 82) {
                using (var c = new SolidBrush(Color.LightSteelBlue)) g.FillEllipse(c, cx - 6, cy - 5, 12, 7);
                using (var p = new Pen(C_CYAN, 1.5f)) { g.DrawLine(p, cx - 3, cy + 3, cx - 4, cy + 7); g.DrawLine(p, cx + 2, cy + 3, cx + 1, cy + 7); }
            } else if ((code >= 71 && code <= 77) || (code >= 85 && code <= 86)) {
                using (var c = new SolidBrush(Color.White)) { g.FillEllipse(c, cx - 6, cy - 5, 12, 7); g.FillEllipse(c, cx - 3, cy + 4, 2, 2); g.FillEllipse(c, cx + 2, cy + 4, 2, 2); }
            } else {
                using (var c = new SolidBrush(Color.FromArgb(200, 215, 235))) { g.FillEllipse(c, cx - 6, cy - 4, 9, 7); g.FillEllipse(c, cx - 1, cy - 6, 9, 9); }
            }
        }
        // Classic Lenovo LOQ geometric vector wordmark (crisp solid white L-O-Q, zero blurry glow on 160x96 TFT)
        static void DrawLoqBadge(Graphics g, int x, int y) {
            var oldSm = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float fy = y + 1.5f;
            float h = 8.4f;
            float t = 2.0f;
            using (var wb = new SolidBrush(Color.White)) {
                // Classic geometric 'L'
                g.FillRectangle(wb, x, fy, t, h);
                g.FillRectangle(wb, x, fy + h - t, 6.4f, t);

                // Classic bold 'O' (rounded-square outer minus inner counter for razor-sharp edges)
                using (var gpO = new GraphicsPath(FillMode.Alternate)) {
                    gpO.AddArc(x + 8.0f, fy, 4.2f, 4.2f, 180, 90);
                    gpO.AddArc(x + 12.6f, fy, 4.2f, 4.2f, 270, 90);
                    gpO.AddArc(x + 12.6f, fy + h - 4.2f, 4.2f, 4.2f, 0, 90);
                    gpO.AddArc(x + 8.0f, fy + h - 4.2f, 4.2f, 4.2f, 90, 90);
                    gpO.CloseFigure();
                    gpO.AddArc(x + 8.0f + t, fy + t, 2.2f, 2.2f, 180, 90);
                    gpO.AddArc(x + 12.6f + 2.0f - t, fy + t, 2.2f, 2.2f, 270, 90);
                    gpO.AddArc(x + 12.6f + 2.0f - t, fy + h - t - 2.2f, 2.2f, 2.2f, 0, 90);
                    gpO.AddArc(x + 8.0f + t, fy + h - t - 2.2f, 2.2f, 2.2f, 90, 90);
                    gpO.CloseFigure();
                    g.FillPath(wb, gpO);
                }

                // Classic bold 'Q' (matching squircle + crisp diagonal tail)
                using (var gpQ = new GraphicsPath(FillMode.Alternate)) {
                    float qx = x + 18.6f;
                    gpQ.AddArc(qx, fy, 4.2f, 4.2f, 180, 90);
                    gpQ.AddArc(qx + 4.6f, fy, 4.2f, 4.2f, 270, 90);
                    gpQ.AddArc(qx + 4.6f, fy + h - 4.2f, 4.2f, 4.2f, 0, 90);
                    gpQ.AddArc(qx, fy + h - 4.2f, 4.2f, 4.2f, 90, 90);
                    gpQ.CloseFigure();
                    gpQ.AddArc(qx + t, fy + t, 2.2f, 2.2f, 180, 90);
                    gpQ.AddArc(qx + 4.6f + 2.0f - t, fy + t, 2.2f, 2.2f, 270, 90);
                    gpQ.AddArc(qx + 4.6f + 2.0f - t, fy + h - t - 2.2f, 2.2f, 2.2f, 0, 90);
                    gpQ.AddArc(qx + t, fy + h - t - 2.2f, 2.2f, 2.2f, 90, 90);
                    gpQ.CloseFigure();
                    g.FillPath(wb, gpQ);

                    PointF[] tail = {
                        new PointF(qx + 5.0f, fy + h - 3.3f),
                        new PointF(qx + 6.5f, fy + h - 4.0f),
                        new PointF(qx + 9.4f, fy + h + 0.5f),
                        new PointF(qx + 7.6f, fy + h + 1.0f)
                    };
                    g.FillPolygon(wb, tail);
                }
            }
            g.SmoothingMode = oldSm;
        }
        static int AudioBandH(LiveState s, int i, int maxH) {
            float v = (s.AudioBands != null && i < s.AudioBands.Length) ? s.AudioBands[i] : 0f;
            return v <= 0.004f ? 2 : Math.Max(3, Math.Min(maxH, (int)Math.Round(v * maxH)));
        }
        static int AudioCapH(LiveState s, int i, int maxH) {
            float v = (s.AudioPeakCaps != null && i < s.AudioPeakCaps.Length) ? s.AudioPeakCaps[i] : 0f;
            return v <= 0.004f ? 0 : Math.Max(2, Math.Min(maxH, (int)Math.Round(v * maxH)));
        }

        public static byte[] BitmapToRgb565Be(Bitmap bmp, int brightnessPct = 100) {
            byte[] outBuf = new byte[160 * 96 * 2];
            int scale = Math.Max(20, Math.Min(100, brightnessPct));
            var bd = bmp.LockBits(new Rectangle(0, 0, 160, 96), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            try {
                int stride = bd.Stride;
                byte[] raw = new byte[stride * 96];
                Marshal.Copy(bd.Scan0, raw, 0, raw.Length);
                int oi = 0;
                for (int y = 0; y < 96; y++) {
                    int row = y * stride;
                    for (int x = 0; x < 160; x++) {
                        int p = row + x * 3;
                        int bl = raw[p], gr = raw[p + 1], rd = raw[p + 2];
                        if (scale < 100) { bl = bl * scale / 100; gr = gr * scale / 100; rd = rd * scale / 100; }
                        ushort v = (ushort)(((rd & 0xF8) << 8) | ((gr & 0xFC) << 3) | (bl >> 3));
                        outBuf[oi++] = (byte)(v >> 8);
                        outBuf[oi++] = (byte)(v & 0xFF);
                    }
                }
            } finally { bmp.UnlockBits(bd); }
            return outBuf;
        }

        static Bitmap _contentBuf = new Bitmap(160, 96, PixelFormat.Format24bppRgb);
        static readonly object _renderBufLock = new object();

        // ==================== MASTER RENDER DISPATCHER (ALL SCREENS + ZERO-OVERLAP WIN/MAC/WINLOCK BAR + TOASTS!) ====================
        public static void Render(int mode, LiveState s, Bitmap bmp) {
            if (s.ScreenBlanked) {
                using (var g = Graphics.FromImage(bmp)) g.Clear(Color.Black);
                return;
            }
            DateTime now = DateTime.Now;
            bool showBar = s.ShowStatusBar && !IsNativeMode(mode);

            if (showBar) {
                lock (_renderBufLock) {
                    using (var cg = Graphics.FromImage(_contentBuf)) {
                        cg.SmoothingMode = SmoothingMode.AntiAlias;
                        cg.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;
                        cg.Clear(C_BG);
                        DispatchScreen(mode, cg, s, now);
                    }
                    if (s.TftBackdropMode > 0 && mode < 295 && !IsNativeMode(mode))
                        ApplyTftBackdropFilter(_contentBuf, s.TftBackdropMode);
                    using (var g = Graphics.FromImage(bmp)) {
                        g.Clear(Color.FromArgb(7, 10, 16));
                        g.InterpolationMode = InterpolationMode.Bilinear;
                        g.PixelOffsetMode = PixelOffsetMode.Half;
                        int barH = 10;
                        int contentY = s.StatusBarTop ? barH : 0;
                        g.DrawImage(_contentBuf, new Rectangle(0, contentY, 160, 96 - barH), new Rectangle(0, 0, 160, 96), GraphicsUnit.Pixel);
                        g.SmoothingMode = SmoothingMode.AntiAlias;
                        g.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;
                        RenderHardwareStatusBar(g, s, s.StatusBarTop ? 0 : (96 - barH), barH);
                        if (DateTime.UtcNow < s.ToastUntilUtc && !string.IsNullOrEmpty(s.ToastTitle))
                            RenderToastOverlay(g, s);
                    }
                }
            } else {
                using (var g = Graphics.FromImage(bmp)) {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;
                    g.Clear(C_BG);
                    DispatchScreen(mode, g, s, now);
                    if (s.TftBackdropMode > 0 && mode < 295 && !IsNativeMode(mode))
                        ApplyTftBackdropFilter(bmp, s.TftBackdropMode);
                    if (DateTime.UtcNow < s.ToastUntilUtc && !string.IsNullOrEmpty(s.ToastTitle))
                        RenderToastOverlay(g, s);
                }
            }
        }

        static void DispatchScreen(int mode, Graphics g, LiveState s, DateTime now) {
            if (mode < 50) RenderPart1(mode, g, s, now);
            else if (mode < 110) RenderPart2(mode, g, s, now);
            else if (mode < 150) RenderPart3(mode, g, s, now);
            else if (mode < 200) RenderPart4(mode, g, s, now);
            else if (mode < 245) RenderPart5(mode, g, s, now);
            else if (mode < 295) RenderPart6(mode, g, s, now);
            else RenderPart7(mode, g, s, now);
        }

        static void RenderHardwareStatusBar(Graphics g, LiveState s, int y, int h) {
            using (var bg = new SolidBrush(Color.FromArgb(8, 11, 18))) g.FillRectangle(bg, 0, y, 160, h);
            using (var ln = new Pen(Color.FromArgb(34, 46, 68), 1f)) {
                int ly = (y == 0) ? (h - 1) : y;
                g.DrawLine(ln, 0, ly, 160, ly);
            }
            int ty = (y == 0) ? 0 : (y + 1);
            // 1. OS Mode badge: WIN (blue) or MAC (violet)
            Color osCol = s.MacModeOn ? Color.FromArgb(196, 132, 252) : Color.FromArgb(56, 189, 248);
            using (var ob = new SolidBrush(Color.FromArgb(46, osCol))) g.FillRectangle(ob, 2, ty, 24, 9);
            DrawCenter(g, s.MacModeOn ? "MAC" : "WIN", F55, osCol, 14, ty);

            // 2. WinLock badge: WIN ON (green) vs WIN LOCK (bright red alert!)
            if (s.WinLockOn) {
                using (var wb = new SolidBrush(Color.FromArgb(205, 42, 42))) g.FillRectangle(wb, 28, ty, 46, 9);
                DrawCenter(g, "WIN:LOCK", F55, Color.White, 51, ty);
            } else {
                using (var wb = new SolidBrush(Color.FromArgb(28, 34, 197, 94))) g.FillRectangle(wb, 28, ty, 38, 9);
                DrawCenter(g, "WIN:ON", F55, Color.FromArgb(74, 222, 128), 47, ty);
            }

            // 3. CapsLock badge (only highlighted when ON)
            if (s.CapsLockOn) {
                using (var cb = new SolidBrush(Color.FromArgb(215, 158, 12))) g.FillRectangle(cb, 77, ty, 26, 9);
                DrawCenter(g, "CAPS", F55, Color.Black, 90, ty);
            }

            // 4. Connection + KB Battery on right
            string link = s.IsConnected ? (s.IsWireless24G ? "2.4G" : "USB") : "OFF";
            string bat = s.KbBatteryPct >= 0 ? (" " + s.KbBatteryPct + "%") : "";
            Color lkCol = s.IsConnected ? (s.IsWireless24G ? Color.FromArgb(251, 191, 36) : Color.FromArgb(74, 222, 128)) : Color.FromArgb(148, 163, 184);
            DrawRight(g, link + bat, F55, lkCol, 158, ty);
        }

        static void RenderToastOverlay(Graphics g, LiveState s) {
            int y = s.ToastBottomDock ? 60 : 30;
            DrawGlassCard(g, 5, y, 150, 32, 6, Color.FromArgb(236, 11, 15, 24), s.ToastColor, 85);
            using (var acc = new SolidBrush(s.ToastColor)) FillRoundRect(g, acc, 8, y + 5, 3, 22, 1);
            if (s.ToastBarPct >= 0) {
                DrawText(g, ClipPx(g, s.ToastTitle, F7, 102), F7, Color.White, 16, y + 4);
                DrawRight(g, s.ToastSubtitle, F7, s.ToastColor, 148, y + 4);
                DrawGlowingBar(g, 16, y + 19, 132, 7, s.ToastBarPct, s.ToastColor);
            } else {
                DrawText(g, ClipPx(g, s.ToastTitle, F8, 134), F8, Color.White, 16, y + 4);
                DrawText(g, ClipPx(g, s.ToastSubtitle, F6B, 134), F6B, s.ToastColor, 16, y + 18);
            }
        }

        static void RenderPart1(int mode, Graphics g, LiveState s, DateTime now) {
            switch (mode) {
                // Cat 1: Telemetry Pro (0-9)
                case 0:  R_T01_NeonPlasma(g, s, now); break;
                case 1:  R_T02_QuadGlass(g, s, now); break;
                case 2:  R_T03_DualAreaChart(g, s, now); break;
                case 3:  R_T04_GiantDigits(g, s, now); break;
                case 4:  R_T05_HeatSpectrum4(g, s, now); break;
                case 5:  R_T06_LedTowers(g, s, now); break;
                case 6:  R_T07_ThermalShield(g, s, now); break;
                case 7:  R_T08_StorageRamVram(g, s, now); break;
                case 8:  R_T09_NetPingSpark(g, s, now); break;
                case 9:  R_T10_SystemHealth(g, s, now); break;
                // Cat 2: OEM & Brand Cockpits (10-19)
                case 10: R_O01_LoqCarbon(g, s, now); break;
                case 11: R_O02_LoqChartTurbine(g, s, now); break;
                case 12: R_O03_LoqThermalRing(g, s, now); break;
                case 13: R_O04_LoqHyperchamber(g, s, now); break;
                case 14: R_O05_LoqOledClock(g, s, now); break;
                case 15: R_O06_RogAzothCarbon(g, s, now); break;
                case 16: R_O07_SteelSeriesOled(g, s, now); break;
                case 17: R_O08_RazerMatrix(g, s, now); break;
                case 18: R_O09_VgnHeritage(g, s, now); break;
                case 19: R_O10_SwissOled(g, s, now); break;
                // Cat 3: Gaming & Esports (20-29)
                case 20: R_G01_F1Cockpit(g, s, now); break;
                case 21: R_G02_Cs2Tactical(g, s, now); break;
                case 22: R_G03_ValorantSpike(g, s, now); break;
                case 23: R_G04_MobaTimer(g, s, now); break;
                case 24: R_G05_RpgWitcher(g, s, now); break;
                case 25: R_G06_CyberpunkPro(g, s, now); break;
                case 26: R_G07_GtTachometers(g, s, now); break;
                case 27: R_G08_ObsOnAir(g, s, now); break;
                case 28: R_G09_ActiveGameCard(g, s, now); break;
                case 29: R_G10_CyberCommand(g, s, now); break;
                // Cat 4: Media & Audio (30-39)
                case 30: R_M01_RealCoverGlass(g, s, now); break;
                case 31: R_M02_VinylRecord(g, s, now); break;
                case 32: R_M03_NeonAudioEq(g, s, now); break;
                case 33: R_M04_FullCoverPoster(g, s, now); break;
                case 34: R_M05_MiniCoverEq(g, s, now); break;
                case 35: R_M06_AnalogDualVu(g, s, now); break;
                case 36: R_M07_StereoTwinBars(g, s, now); break;
                case 37: R_M08_AudioOscilloscope(g, s, now); break;
                case 38: R_M09_MasterVolMixer(g, s, now); break;
                case 39: R_M10_YoutubeCinema(g, s, now); break;
                // Cat 5: Combined Cockpits (40-49)
                case 40: R_K01_UltraComboDeck(g, s, now); break;
                case 41: R_K02_LeftArtRightTel(g, s, now); break;
                case 42: R_K03_ClockTempEq(g, s, now); break;
                case 43: R_K04_GiantTelMediaPill(g, s, now); break;
                case 44: R_K05_MediaClockWeather(g, s, now); break;
                case 45: R_K06_LoqThermalMedia(g, s, now); break;
                case 46: R_K07_ActiveAppSysMedia(g, s, now); break;
                case 47: R_K08_NetHardwareClock(g, s, now); break;
                case 48: R_K09_BatSystemWeather(g, s, now); break;
                case 49: R_K10_FourQuadCommand(g, s, now); break;
                default: R_T01_NeonPlasma(g, s, now); break;
            }
        }

        // ==================== CAT 1: TELEMETRY PRO (T01..T10) ====================
        static void R_T01_NeonPlasma(Graphics g, LiveState s, DateTime now) {
            using (var lg = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), Color.FromArgb(12, 16, 30), Color.FromArgb(6, 7, 13), 90f)) g.FillRectangle(lg, 0, 0, 160, 96);
            Color cpuCol = s.CpuTemp >= 82 ? C_RED : s.CpuTemp >= 68 ? Color.FromArgb(255, 50, 155) : C_CYAN;
            Color gpuCol = s.GpuOk ? GpuHeatColor(s.GpuTemp) : C_GREEN;
            DrawGlassCard(g, 4, 4, 74, 68, 7, Color.FromArgb(220, 16, 21, 34), Color.FromArgb(75, cpuCol), 55);
            using (var tr = new Pen(Color.FromArgb(36, 46, 68), 4.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawArc(tr, 41 - 21, 34 - 21, 42, 42, 135, 270);
            DrawNeonArc(g, 41, 34, 21, 135, (float)(270.0 * Math.Max(0, Math.Min(100, s.CpuUsage)) / 100.0), 3.2f, cpuCol);
            DrawCenter(g, "CPU", F55, C_MUTED, 41, 18); DrawCenter(g, FmtT(s.CpuTemp), F13, Color.White, 41, 26);
            DrawCenter(g, s.CpuUsage + "%", F6B, cpuCol, 41, 46);
            DrawCenter(g, s.CpuFreqGhz > 0.2 ? string.Format("{0:F2}GHz", s.CpuFreqGhz) : "RAM " + s.RamPct + "%", F55, C_CYAN, 41, 59);

            DrawGlassCard(g, 82, 4, 74, 68, 7, Color.FromArgb(220, 16, 21, 34), Color.FromArgb(75, gpuCol), 55);
            using (var tr = new Pen(Color.FromArgb(36, 46, 68), 4.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawArc(tr, 119 - 21, 34 - 21, 42, 42, 135, 270);
            DrawNeonArc(g, 119, 34, 21, 135, (float)(270.0 * Math.Max(0, Math.Min(100, s.GpuOk ? s.GpuUsage : 0)) / 100.0), 3.2f, gpuCol);
            DrawCenter(g, "GPU", F55, C_MUTED, 119, 18); DrawCenter(g, s.GpuTempOk ? FmtT(s.GpuTemp) : (s.GpuOk ? s.GpuUsage + "%" : "--°"), F13, Color.White, 119, 26);
            DrawCenter(g, s.GpuOk ? s.GpuUsage + "%" : "--", F6B, gpuCol, 119, 46);
            DrawCenter(g, FmtW(s), F55, C_ORANGE, 119, 59);

            DrawGlassCard(g, 4, 76, 152, 16, 5, Color.FromArgb(225, 16, 20, 32), Color.FromArgb(48, 60, 84), 35);
            DrawText(g, "VRAM " + FmtVram(s), F55, C_PURPLE, 10, 80); DrawCenter(g, "RAM " + s.RamPct + "%", F55, C_CYAN, 94, 80);
            DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 150, 79);
        }

        static void R_T02_QuadGlass(Graphics g, LiveState s, DateTime now) {
            DrawGlassCard(g, 4, 4, 74, 42, 5, C_CARD, Color.FromArgb(65, C_CYAN), 45);
            DrawText(g, "CPU", F55, C_CYAN, 9, 7); DrawRight(g, s.CpuUsage + "%", F6B, Color.White, 73, 7);
            DrawText(g, FmtT(s.CpuTemp), F13, HeatColor(s.CpuTemp), 9, 17); DrawGlowingBar(g, 9, 38, 64, 4, s.CpuUsage, C_CYAN);

            DrawGlassCard(g, 82, 4, 74, 42, 5, C_CARD, Color.FromArgb(65, C_GREEN), 45);
            DrawText(g, "GPU", F55, C_GREEN, 87, 7); DrawRight(g, s.GpuOk ? s.GpuUsage + "%" : "--", F6B, Color.White, 151, 7);
            DrawText(g, s.GpuTempOk ? FmtT(s.GpuTemp) : "--°", F13, GpuHeatColor(s.GpuTemp), 87, 17); DrawGlowingBar(g, 87, 38, 64, 4, s.GpuOk ? s.GpuUsage : 0, C_GREEN);

            DrawGlassCard(g, 4, 50, 74, 42, 5, C_CARD, Color.FromArgb(65, C_PURPLE), 45);
            DrawText(g, "RAM", F55, C_PURPLE, 9, 53); DrawRight(g, s.RamPct + "%", F6B, Color.White, 73, 53);
            DrawText(g, string.Format("{0:F1}G", s.RamUsedGb), F10, Color.White, 9, 65); DrawGlowingBar(g, 9, 84, 64, 4, s.RamPct, C_PURPLE);

            DrawGlassCard(g, 82, 50, 74, 42, 5, C_CARD, Color.FromArgb(65, C_ORANGE), 45);
            DrawText(g, "GÜÇ", F55, C_ORANGE, 87, 53); DrawRight(g, now.ToString("HH:mm"), F6B, C_MUTED, 151, 53);
            DrawText(g, FmtW(s), F10, C_ORANGE, 87, 65); DrawText(g, "VRAM " + FmtVram(s), F55, C_MUTED, 87, 81);
        }

        static void R_T03_DualAreaChart(Graphics g, LiveState s, DateTime now) {
            DrawText(g, "CPU " + FmtT(s.CpuTemp) + " " + s.CpuUsage + "%", F6B, C_CYAN, 5, 3);
            DrawRight(g, "GPU " + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°") + " " + (s.GpuOk ? s.GpuUsage + "%" : "--"), F6B, C_GREEN, 155, 3);
            DrawGlassCard(g, 4, 16, 152, 64, 5, Color.FromArgb(14, 18, 28), C_LOQ_BRD, 40);
            int gx = 8, gy = 20, gw = 144, gh = 56;
            using (var gp = new Pen(Color.FromArgb(30, 38, 54)))
                for (int r = 1; r <= 3; r++) g.DrawLine(gp, gx, gy + gh * r / 4, gx + gw, gy + gh * r / 4);
            var ptsC = new PointF[40]; var ptsG = new PointF[40];
            var polyC = new PointF[42]; var polyG = new PointF[42];
            for (int i = 0; i < 40; i++) {
                float px = gx + i * (gw / 39f);
                ptsC[i] = new PointF(px, gy + gh - (s.CpuHist[i] * gh / 100f));
                ptsG[i] = new PointF(px, gy + gh - (s.GpuHist[i] * gh / 100f));
                polyC[i] = ptsC[i]; polyG[i] = ptsG[i];
            }
            polyC[40] = new PointF(gx + gw, gy + gh); polyC[41] = new PointF(gx, gy + gh);
            polyG[40] = new PointF(gx + gw, gy + gh); polyG[41] = new PointF(gx, gy + gh);
            using (var lgC = new LinearGradientBrush(new Rectangle(gx, gy, gw, gh), Color.FromArgb(85, C_CYAN), Color.FromArgb(5, C_CYAN), 90f)) g.FillPolygon(lgC, polyC);
            using (var lgG = new LinearGradientBrush(new Rectangle(gx, gy, gw, gh), Color.FromArgb(75, C_GREEN), Color.FromArgb(5, C_GREEN), 90f)) g.FillPolygon(lgG, polyG);
            using (var pC = new Pen(C_CYAN, 1.8f)) g.DrawLines(pC, ptsC);
            using (var pG = new Pen(C_GREEN, 1.8f)) g.DrawLines(pG, ptsG);
            DrawText(g, "RAM " + s.RamPct + "%  " + FmtW(s), F55, C_MUTED, 6, 83);
            DrawRight(g, now.ToString("HH:mm:ss"), F55, Color.White, 154, 83);
        }

        static void R_T04_GiantDigits(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.Black);
            DrawText(g, "CPU", F7, C_CYAN, 6, 8);
            DrawText(g, FmtT(s.CpuTemp), F24, HeatColor(s.CpuTemp), 36, 2);
            DrawRight(g, s.CpuUsage + "%", F10, Color.White, 154, 14);
            DrawGlowingBar(g, 6, 39, 148, 3, s.CpuTemp, HeatColor(s.CpuTemp));

            DrawText(g, "GPU", F7, C_GREEN, 6, 52);
            DrawText(g, s.GpuTempOk ? FmtT(s.GpuTemp) : "--°", F24, GpuHeatColor(s.GpuTemp), 36, 46);
            DrawRight(g, s.GpuOk ? s.GpuUsage + "%" : "--", F10, Color.White, 154, 58);
            DrawText(g, FmtW(s) + " | RAM " + s.RamPct + "%", F55, C_MUTED, 6, 84);
            DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 154, 83);
        }

        static void R_T05_HeatSpectrum4(Graphics g, LiveState s, DateTime now) {
            DrawText(g, "ISI SPEKTRUMU", F7, C_CYAN, 6, 4); DrawRight(g, now.ToString("HH:mm"), F7, Color.White, 154, 4);
            int vPct = (s.GpuOk && s.GpuVramTotalGb > 0.1) ? (int)Math.Round(s.GpuVramUsedGb * 100.0 / s.GpuVramTotalGb) : 0;
            DrawText(g, "CPU  " + FmtTC(s.CpuTemp), F6B, Color.White, 6, 19); DrawRight(g, s.CpuUsage + "%", F6B, HeatColor(s.CpuTemp), 154, 19);
            DrawGlowingBar(g, 6, 30, 148, 6, Math.Max(s.CpuTemp, s.CpuUsage), HeatColor(s.CpuTemp));
            DrawText(g, "GPU  " + (s.GpuTempOk ? FmtTC(s.GpuTemp) : "--°C"), F6B, Color.White, 6, 40); DrawRight(g, s.GpuOk ? s.GpuUsage + "%" : "--", F6B, GpuHeatColor(s.GpuTemp), 154, 40);
            DrawGlowingBar(g, 6, 51, 148, 6, s.GpuOk ? Math.Max(s.GpuTemp, s.GpuUsage) : 0, GpuHeatColor(s.GpuTemp));
            DrawText(g, "RAM  " + string.Format("{0:F1}/{1:F0}G", s.RamUsedGb, s.RamTotalGb), F6, C_PURPLE, 6, 61); DrawRight(g, s.RamPct + "%", F6, C_PURPLE, 154, 61);
            DrawGlowingBar(g, 6, 71, 148, 5, s.RamPct, C_PURPLE);
            DrawText(g, "VRAM " + FmtVram(s), F55, C_ORANGE, 6, 80); DrawGlowingBar(g, 74, 82, 80, 5, vPct, C_ORANGE);
        }

        static void R_T06_LedTowers(Graphics g, LiveState s, DateTime now) {
            DrawText(g, "KULE MONİTÖR", F7, C_CYAN, 6, 3); DrawRight(g, now.ToString("HH:mm"), F7, Color.White, 154, 3);
            string[] lbls = { "CPU", "GPU", "RAM", "GÜÇ" };
            int[] vals = { s.CpuUsage, s.GpuOk ? s.GpuUsage : 0, s.RamPct, s.GpuPowerOk ? Math.Min(100, s.GpuPowerW) : 0 };
            string[] tops = { FmtT(s.CpuTemp), s.GpuTempOk ? FmtT(s.GpuTemp) : "--°", s.RamPct + "%", FmtW(s) };
            Color[] cols = { C_CYAN, C_GREEN, C_PURPLE, C_ORANGE };
            for (int i = 0; i < 4; i++) {
                int x = 10 + i * 37;
                DrawCenter(g, tops[i], F6B, cols[i], x + 13, 17);
                int segs = 10, lit = (int)Math.Round(vals[i] * segs / 100.0);
                for (int k = 0; k < segs; k++) {
                    int sy = 74 - k * 5;
                    Color sc = (k < lit) ? (k >= 8 ? C_RED : cols[i]) : Color.FromArgb(26, 32, 46);
                    using (var b = new SolidBrush(sc)) FillRoundRect(g, b, x, sy, 26, 3, 1);
                }
                DrawCenter(g, lbls[i], F6B, C_MUTED, x + 13, 82);
            }
        }

        static void R_T07_ThermalShield(Graphics g, LiveState s, DateTime now) {
            int mx = Math.Max(s.CpuTemp, s.GpuTempOk ? s.GpuTemp : 0);
            string st = mx <= 0 ? "HAZIR" : mx >= 85 ? "KRİTİK" : mx >= 74 ? "SICAK" : mx >= 58 ? "YÜKTE" : "SERİN";
            Color sc = mx <= 0 ? C_MUTED : mx >= 85 ? C_RED : mx >= 74 ? C_ORANGE : mx >= 58 ? C_CYAN : C_GREEN;
            DrawGlassCard(g, 5, 4, 150, 22, 5, Color.FromArgb(40, sc), sc, 40);
            DrawText(g, "TERMAL KALKAN", F6B, Color.White, 11, 10); DrawRight(g, st, F8, sc, 149, 8);
            DrawText(g, "CPU " + FmtTC(s.CpuTemp), F8, HeatColor(s.CpuTemp), 6, 32); DrawGlowingBar(g, 68, 35, 86, 7, s.CpuTemp, HeatColor(s.CpuTemp));
            DrawText(g, "GPU " + (s.GpuTempOk ? FmtTC(s.GpuTemp) : "--°C"), F8, GpuHeatColor(s.GpuTemp), 6, 52); DrawGlowingBar(g, 68, 55, 86, 7, s.GpuTemp, GpuHeatColor(s.GpuTemp));
            DrawGlassCard(g, 5, 73, 150, 18, 4, C_CARD, C_LOQ_BRD, 25);
            DrawText(g, (s.Fan1Rpm > 0 ? "FAN " + s.Fan1Rpm + "/" + s.Fan2Rpm : "FAN OTO"), F55, C_CYAN, 10, 78);
            DrawRight(g, FmtW(s) + " | " + now.ToString("HH:mm"), F55, C_ORANGE, 150, 78);
        }

        static void R_T08_StorageRamVram(Graphics g, LiveState s, DateTime now) {
            DrawText(g, "DEPOLAMA & BELLEK", F7, C_CYAN, 6, 4); DrawRight(g, now.ToString("HH:mm"), F7, Color.White, 154, 4);
            DrawGlassCard(g, 5, 18, 150, 22, 4, C_CARD, C_LOQ_BRD, 30);
            DrawText(g, string.Format("{0} %{1} ({2:F0}G boş)", s.SystemDriveLetter, s.DiskUsedPct, s.DiskFreeGb), F6B, Color.White, 10, 21);
            DrawGlowingBar(g, 10, 32, 140, 4, s.DiskUsedPct, s.DiskUsedPct > 85 ? C_RED : C_CYAN);

            DrawGlassCard(g, 5, 44, 150, 22, 4, C_CARD, C_LOQ_BRD, 30);
            DrawText(g, string.Format("RAM {0:F1}/{1:F0} GB", s.RamUsedGb, s.RamTotalGb), F6B, Color.White, 10, 47); DrawRight(g, s.RamPct + "%", F6B, C_PURPLE, 150, 47);
            DrawGlowingBar(g, 10, 58, 140, 4, s.RamPct, C_PURPLE);

            int vp = (s.GpuOk && s.GpuVramTotalGb > 0.1) ? (int)Math.Round(s.GpuVramUsedGb * 100.0 / s.GpuVramTotalGb) : 0;
            DrawGlassCard(g, 5, 70, 150, 22, 4, C_CARD, C_LOQ_BRD, 30);
            DrawText(g, "VRAM " + FmtVram(s), F6B, Color.White, 10, 73); DrawRight(g, vp + "%", F6B, C_GREEN, 150, 73);
            DrawGlowingBar(g, 10, 84, 140, 4, vp, C_GREEN);
        }

        static void R_T09_NetPingSpark(Graphics g, LiveState s, DateTime now) {
            DrawText(g, "AĞ & PİNG MONİTÖR", F7, C_CYAN, 5, 3);
            Color pc = s.PingMs < 0 ? C_MUTED : s.PingMs < 45 ? C_GREEN : s.PingMs < 90 ? C_ORANGE : C_RED;
            DrawRight(g, s.PingMs >= 0 ? s.PingMs + " ms" : "-- ms", F8, pc, 155, 2);

            DrawGlassCard(g, 5, 17, 150, 34, 4, Color.FromArgb(14, 18, 28), Color.FromArgb(65, pc), 30);
            var pts = new PointF[40];
            for (int i = 0; i < 40; i++) {
                int v = Math.Min(150, Math.Max(0, s.PingHist[i]));
                pts[i] = new PointF(9 + i * (142f / 39f), 47 - (v * 24f / 150f));
            }
            using (var pen = new Pen(pc, 1.7f)) g.DrawLines(pen, pts);
            DrawText(g, "40sn Ping", F55, C_MUTED, 9, 20);

            DrawGlassCard(g, 5, 55, 73, 36, 4, C_CARD, Color.FromArgb(60, C_CYAN), 35);
            DrawText(g, "↓ İNDİRME", F55, C_MUTED, 10, 58); DrawText(g, FmtSpd(s.NetDownMBps) + " MB/s", F8, C_CYAN, 10, 71);
            DrawGlassCard(g, 82, 55, 73, 36, 4, C_CARD, Color.FromArgb(60, C_GREEN), 35);
            DrawText(g, "↑ YÜKLEME", F55, C_MUTED, 87, 58); DrawText(g, FmtSpd(s.NetUpMBps) + " MB/s", F8, C_GREEN, 87, 71);
        }

        static void R_T10_SystemHealth(Graphics g, LiveState s, DateTime now) {
            DrawText(g, string.Format("AÇIK: {0}sa {1}dk", (int)s.Uptime.TotalHours, s.Uptime.Minutes), F7, C_CYAN, 5, 4);
            DrawRight(g, now.ToString("HH:mm"), F7, Color.White, 155, 4);
            DrawGlassCard(g, 5, 18, 150, 44, 5, C_CARD, C_LOQ_BRD, 40);
            DrawText(g, ClipPx(g, s.CpuModel, F6B, 84), F6B, C_CYAN, 10, 22);
            DrawRight(g, s.CpuFreqGhz > 0.2 ? string.Format("{0:F2} GHz", s.CpuFreqGhz) : "-- GHz", F6B, C_YELLOW, 150, 22);
            DrawText(g, string.Format("CPU {0} {1}%  |  GPU {2} {3}", FmtT(s.CpuTemp), s.CpuUsage, s.GpuTempOk ? FmtT(s.GpuTemp) : "--°", FmtW(s)), F55, Color.White, 10, 37);
            DrawText(g, string.Format("RAM {0:F1}/{1:F0}G  |  VRAM {2}", s.RamUsedGb, s.RamTotalGb, FmtVram(s)), F55, C_PURPLE, 10, 50);

            DrawGlassCard(g, 5, 66, 150, 25, 5, Color.FromArgb(16, 22, 34), Color.FromArgb(65, C_GREEN), 30);
            string pwr = s.HasBattery ? string.Format("PİL %{0} ({1})", s.BatteryPct, s.OnAcPower ? "AC" : "PİL") : "MASAÜSTÜ AC GÜÇ";
            DrawText(g, pwr, F6B, C_GREEN, 10, 73);
            DrawRight(g, "KAYNAK: " + ClipPx(g, s.CpuSource, F55, 56), F55, C_MUTED, 150, 75);
        }

        // ==================== CAT 2: OEM & BRAND COCKPITS (O01..O10) ====================
        static void R_O01_LoqCarbon(Graphics g, LiveState s, DateTime now) {
            g.DrawImageUnscaled(_carbonBg, 0, 0);
            using (var rg = new LinearGradientBrush(new Rectangle(0, 0, 3, 96), Color.FromArgb(248, 42, 32), Color.FromArgb(148, 16, 12), 90f)) g.FillRectangle(rg, 0, 0, 3, 96);
            using (var gb = new SolidBrush(Color.FromArgb(42, 226, 35, 26))) g.FillRectangle(gb, 3, 0, 2, 96);
            DrawLoqBadge(g, 8, 4); DrawText(g, "PRO", F55, C_MUTED, 40, 6);
            Color tc = ThermalCol(s.ThermalMode);
            DrawGlassCard(g, 98, 4, 57, 13, 6, Color.FromArgb(215, 18, 22, 32), Color.FromArgb(125, tc), 0);
            using (var h = new SolidBrush(Color.FromArgb(75, tc))) g.FillEllipse(h, 102, 6, 9, 9);
            using (var d = new SolidBrush(tc)) g.FillEllipse(d, 104, 8, 5, 5);
            DrawRight(g, ShortThermal(s.ThermalMode), F55, tc, 151, 6);

            DrawGlassCard(g, 8, 20, 71, 55, 5, Color.FromArgb(215, 23, 29, 42), Color.FromArgb(52, 64, 86), 50);
            using (var b = new SolidBrush(C_LOQ_ICE)) g.FillRectangle(b, 12, 20, 22, 2);
            DrawText(g, ClipPx(g, s.CpuModel, F55, 62), F55, C_LOQ_ICE, 12, 24);
            DrawText(g, FmtT(s.CpuTemp), F13, HeatColor(s.CpuTemp), 12, 34); DrawRight(g, s.CpuUsage + "%", F6B, Color.White, 75, 41);
            DrawGlowingBar(g, 12, 56, 63, 4, s.CpuUsage, C_LOQ_ICE);
            DrawText(g, s.CpuFreqGhz > 0.2 ? string.Format("{0:F1}GHz", s.CpuFreqGhz) : "CPU", F55, C_MUTED, 12, 64);
            DrawRight(g, "R" + s.RamPct + "%", F55, C_PURPLE, 75, 64);

            DrawGlassCard(g, 84, 20, 71, 55, 5, Color.FromArgb(215, 23, 29, 42), Color.FromArgb(52, 64, 86), 50);
            using (var b = new SolidBrush(C_GREEN)) g.FillRectangle(b, 88, 20, 22, 2);
            DrawText(g, ClipPx(g, s.GpuModel, F55, 62), F55, C_GREEN, 88, 24);
            DrawText(g, s.GpuTempOk ? FmtT(s.GpuTemp) : "--°", F13, GpuHeatColor(s.GpuTemp), 88, 34); DrawRight(g, s.GpuOk ? s.GpuUsage + "%" : "--", F6B, Color.White, 151, 41);
            DrawGlowingBar(g, 88, 56, 63, 4, s.GpuOk ? s.GpuUsage : 0, GpuHeatColor(s.GpuTemp));
            DrawText(g, FmtW(s), F55, C_ORANGE, 88, 64); DrawRight(g, FmtVram(s), F55, C_MUTED, 151, 64);

            using (var fb = new SolidBrush(Color.FromArgb(205, 16, 20, 30))) FillRoundRect(g, fb, 8, 79, 147, 14, 3);
            string fTxt = (s.Fan1Rpm > 0 || s.Fan2Rpm > 0) ? string.Format("FAN {0}/{1}", s.Fan1Rpm, s.Fan2Rpm) : ShortCity(s.WeatherCity) + " " + FmtWT(s);
            DrawText(g, ClipPx(g, fTxt, F55, 108), F55, Color.FromArgb(195, 212, 235), 12, 82); DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 152, 81);
        }

        static void R_O02_LoqChartTurbine(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(11, 14, 21));
            using (var r = new SolidBrush(C_LOQ_RED)) g.FillRectangle(r, 0, 0, 2, 96);
            DrawLoqBadge(g, 6, 3); Color tc = ThermalCol(s.ThermalMode);
            DrawGlassCard(g, 44, 3, 40, 12, 5, Color.FromArgb(45, tc), tc, 0); DrawCenter(g, ShortThermal(s.ThermalMode), F55, tc, 64, 5);
            DrawRight(g, FmtW(s), F6B, C_ORANGE, 122, 4); DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 156, 4);
            DrawGlassCard(g, 6, 19, 102, 72, 5, Color.FromArgb(16, 21, 32), C_LOQ_BRD, 45);
            int gx = 10, gy = 24, gw = 94, gh = 52;
            var ptsC = new PointF[40]; var ptsG = new PointF[40]; var polyC = new PointF[42]; var polyG = new PointF[42];
            for (int i = 0; i < 40; i++) {
                float px = gx + i * (gw / 39f);
                ptsC[i] = new PointF(px, gy + gh - (s.CpuHist[i] * gh / 100f)); ptsG[i] = new PointF(px, gy + gh - (s.GpuHist[i] * gh / 100f));
                polyC[i] = ptsC[i]; polyG[i] = ptsG[i];
            }
            polyC[40] = new PointF(gx + gw, gy + gh); polyC[41] = new PointF(gx, gy + gh);
            polyG[40] = new PointF(gx + gw, gy + gh); polyG[41] = new PointF(gx, gy + gh);
            using (var lgC = new LinearGradientBrush(new Rectangle(gx, gy, gw, gh), Color.FromArgb(95, C_LOQ_ICE), Color.FromArgb(8, C_LOQ_ICE), 90f)) g.FillPolygon(lgC, polyC);
            using (var lgG = new LinearGradientBrush(new Rectangle(gx, gy, gw, gh), Color.FromArgb(85, C_GREEN), Color.FromArgb(8, C_GREEN), 90f)) g.FillPolygon(lgG, polyG);
            using (var pC = new Pen(C_LOQ_ICE, 1.7f)) g.DrawLines(pC, ptsC);
            using (var pG = new Pen(C_GREEN, 1.7f)) g.DrawLines(pG, ptsG);
            DrawText(g, string.Format("C:{0} {1}%", FmtT(s.CpuTemp), s.CpuUsage), F55, C_LOQ_ICE, 10, 80);
            DrawRight(g, string.Format("G:{0} {1}%", s.GpuTempOk ? FmtT(s.GpuTemp) : "--°", s.GpuOk ? s.GpuUsage : 0), F55, C_GREEN, 104, 80);

            double sp1 = s.Fan1Rpm > 0 ? (0.35 + s.Fan1Rpm / 3200.0) : 0.4, sp2 = s.Fan2Rpm > 0 ? (0.35 + s.Fan2Rpm / 3200.0) : 0.4;
            DrawGlassCard(g, 112, 19, 44, 34, 4, Color.FromArgb(18, 24, 36), C_LOQ_BRD, 40);
            DrawTurbineFan(g, 134, 31, 10, s.FrameCount * sp1, C_LOQ_ICE); DrawCenter(g, s.Fan1Rpm > 0 ? s.Fan1Rpm.ToString() : "FAN1", F55, C_LOQ_ICE, 134, 43);
            DrawGlassCard(g, 112, 57, 44, 34, 4, Color.FromArgb(18, 24, 36), C_LOQ_BRD, 40);
            DrawTurbineFan(g, 134, 69, 10, -s.FrameCount * sp2, C_GREEN); DrawCenter(g, s.Fan2Rpm > 0 ? s.Fan2Rpm.ToString() : "FAN2", F55, C_GREEN, 134, 81);
        }

        static void R_O03_LoqThermalRing(Graphics g, LiveState s, DateTime now) {
            g.Clear(C_LOQ_BG); Color tc = ThermalCol(s.ThermalMode);
            int mx = Math.Max(s.CpuTemp, s.GpuTempOk ? s.GpuTemp : 0);
            using (var tr = new Pen(Color.FromArgb(35, 44, 62), 5f)) g.DrawArc(tr, 44 - 30, 49 - 30, 60, 60, 0, 360);
            DrawNeonArc(g, 44, 49, 30, -90, (float)(360.0 * Math.Min(100, Math.Max(15, mx)) / 100.0), 4f, tc);
            DrawCenter(g, FmtT(mx), F16, Color.White, 44, 36); DrawCenter(g, ShortThermal(s.ThermalMode), F6B, tc, 44, 59);
            DrawLoqBadge(g, 88, 6); DrawRight(g, now.ToString("HH:mm"), F7, Color.White, 155, 7);
            DrawText(g, "CPU", F6, C_MUTED, 88, 26); DrawRight(g, FmtTC(s.CpuTemp), F7, HeatColor(s.CpuTemp), 155, 25);
            DrawText(g, "GPU", F6, C_MUTED, 88, 42); DrawRight(g, s.GpuTempOk ? FmtTC(s.GpuTemp) : "--°C", F7, GpuHeatColor(s.GpuTemp), 155, 41);
            DrawText(g, "GÜÇ", F6, C_MUTED, 88, 58); DrawRight(g, FmtW(s), F7, C_ORANGE, 155, 57);
            DrawText(g, "FAN", F6, C_MUTED, 88, 74); DrawRight(g, s.Fan1Rpm > 0 ? s.Fan1Rpm + "/" + s.Fan2Rpm : "OTO", F6, C_LOQ_ICE, 155, 75);
        }

        static void R_O04_LoqHyperchamber(Graphics g, LiveState s, DateTime now) {
            g.Clear(C_LOQ_BG); using (var r = new SolidBrush(C_LOQ_RED)) g.FillRectangle(r, 0, 0, 160, 2);
            DrawLoqBadge(g, 6, 5); DrawCenter(g, "HYPERCHAMBER", F55, C_MUTED, 84, 7); DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 155, 6);
            double sp1 = s.Fan1Rpm > 0 ? (0.35 + s.Fan1Rpm / 3000.0) : 0.4, sp2 = s.Fan2Rpm > 0 ? (0.35 + s.Fan2Rpm / 3000.0) : 0.4;
            DrawTurbineFan(g, 28, 48, 17, s.FrameCount * sp1, C_LOQ_ICE); DrawCenter(g, s.Fan1Rpm > 0 ? s.Fan1Rpm.ToString() : "FAN1", F55, C_LOQ_ICE, 28, 69);
            DrawTurbineFan(g, 132, 48, 17, -s.FrameCount * sp2, C_GREEN); DrawCenter(g, s.Fan2Rpm > 0 ? s.Fan2Rpm.ToString() : "FAN2", F55, C_GREEN, 132, 69);
            DrawGlassCard(g, 52, 24, 56, 50, 5, C_LOQ_CRD, C_LOQ_BRD, 35);
            DrawCenter(g, FmtW(s), F10, C_ORANGE, 80, 29); DrawCenter(g, FmtVram(s), F55, C_PURPLE, 80, 47);
            DrawCenter(g, ShortThermal(s.ThermalMode), F6B, ThermalCol(s.ThermalMode), 80, 60);
            DrawText(g, "CPU " + FmtT(s.CpuTemp), F6B, HeatColor(s.CpuTemp), 6, 82);
            DrawRight(g, "GPU " + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°"), F6B, GpuHeatColor(s.GpuTemp), 154, 82);
        }

        static void R_O05_LoqOledClock(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.Black); DrawLoqBadge(g, 6, 5);
            DrawRight(g, ShortCity(s.WeatherCity) + " " + FmtWT(s), F6, C_MUTED, 154, 7);
            DrawCenter(g, now.ToString("HH:mm"), F24, Color.White, 80, 22);
            using (var p = new Pen(ThermalCol(s.ThermalMode), 2f)) g.DrawLine(p, 26, 62, 134, 62);
            DrawCenter(g, string.Format("CPU {0} • GPU {1} • {2}", FmtT(s.CpuTemp), s.GpuTempOk ? FmtT(s.GpuTemp) : "--°", now.ToString("dd.MM")), F6, C_MUTED, 80, 72);
        }

        static void R_O06_RogAzothCarbon(Graphics g, LiveState s, DateTime now) {
            g.DrawImageUnscaled(_carbonBg, 0, 0);
            // Cyber diagonal ROG slash
            using (var sp = new Pen(Color.FromArgb(180, 255, 36, 66), 2.5f)) g.DrawLine(sp, 0, 20, 38, 0);
            using (var sp2 = new Pen(Color.FromArgb(140, 0, 212, 255), 1.5f)) g.DrawLine(sp2, 122, 96, 160, 76);
            DrawText(g, "ROG // X68", F7, Color.FromArgb(255, 46, 84), 6, 4);
            DrawRight(g, now.ToString("HH:mm"), F8, Color.White, 154, 3);
            DrawGlassCard(g, 6, 20, 72, 46, 4, Color.FromArgb(215, 16, 18, 28), Color.FromArgb(130, 255, 46, 84), 45);
            DrawText(g, "CPU", F55, Color.FromArgb(255, 70, 100), 11, 24); DrawRight(g, s.CpuUsage + "%", F6B, Color.White, 73, 24);
            DrawText(g, FmtT(s.CpuTemp), F16, Color.White, 11, 36);
            DrawGlassCard(g, 82, 20, 72, 46, 4, Color.FromArgb(215, 16, 18, 28), Color.FromArgb(130, 0, 212, 255), 45);
            DrawText(g, "GPU", F55, C_CYAN, 87, 24); DrawRight(g, s.GpuOk ? s.GpuUsage + "%" : "--", F6B, Color.White, 149, 24);
            DrawText(g, s.GpuTempOk ? FmtT(s.GpuTemp) : "--°", F16, Color.White, 87, 36);
            DrawGlassCard(g, 6, 72, 148, 19, 4, Color.FromArgb(215, 14, 16, 24), C_LOQ_BRD, 25);
            DrawText(g, "SES " + (s.VolumeMuted ? "MUTE" : s.VolumePct + "%"), F6B, C_CYAN, 11, 77);
            DrawRight(g, FmtW(s) + " | RAM " + s.RamPct + "%", F6, C_MUTED, 149, 77);
        }

        static void R_O07_SteelSeriesOled(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.Black);
            using (var b = new SolidBrush(Color.White)) g.FillRectangle(b, 0, 0, 160, 14);
            DrawText(g, "APEX OLED", F7, Color.Black, 5, 2); DrawRight(g, now.ToString("HH:mm"), F7, Color.Black, 155, 2);
            DrawText(g, "CPU", F7, C_CYAN, 6, 20); DrawText(g, FmtTC(s.CpuTemp), F10, Color.White, 34, 17); DrawRight(g, s.CpuUsage + "%", F8, C_CYAN, 154, 19);
            DrawBar(g, 6, 35, 148, 4, s.CpuUsage, C_CYAN);
            DrawText(g, "GPU", F7, C_ORANGE, 6, 44); DrawText(g, s.GpuTempOk ? FmtTC(s.GpuTemp) : "--°C", F10, Color.White, 34, 41); DrawRight(g, s.GpuOk ? s.GpuUsage + "%" : "--", F8, C_ORANGE, 154, 43);
            DrawBar(g, 6, 59, 148, 4, s.GpuOk ? s.GpuUsage : 0, C_ORANGE);
            string app = !string.IsNullOrEmpty(s.ActiveProcessName) ? s.ActiveProcessName.ToUpperInvariant() : "MASAÜSTÜ";
            DrawText(g, "AKTİF: " + ClipPx(g, app, F7, 110), F7, Color.White, 6, 72);
            DrawText(g, "RAM " + s.RamPct + "% | PING " + (s.PingMs >= 0 ? s.PingMs + "ms" : "--"), F55, C_MUTED, 6, 84);
        }

        static void R_O08_RazerMatrix(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(4, 10, 6));
            Color rz = Color.FromArgb(0, 255, 85);
            using (var p = new Pen(Color.FromArgb(24, 0, 255, 85)))
                for (int x = 0; x < 160; x += 16) g.DrawLine(p, x, 0, x, 96);
            using (var p = new Pen(rz, 1.5f)) g.DrawRectangle(p, 2, 2, 155, 91);
            DrawText(g, "CHROMA // MATRIX", F7, rz, 8, 6); DrawRight(g, now.ToString("HH:mm"), F7, Color.White, 152, 6);
            DrawText(g, "CPU " + FmtT(s.CpuTemp) + " " + s.CpuUsage + "%", F8, Color.White, 8, 24); DrawGlowingBar(g, 8, 37, 144, 5, s.CpuUsage, rz);
            DrawText(g, "GPU " + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°") + " " + (s.GpuOk ? s.GpuUsage + "%" : "--"), F8, Color.White, 8, 48); DrawGlowingBar(g, 8, 61, 144, 5, s.GpuOk ? s.GpuUsage : 0, rz);
            DrawText(g, "PING " + (s.PingMs >= 0 ? s.PingMs + "ms" : "--"), F6B, rz, 8, 76);
            DrawRight(g, "WPM " + s.Wpm + " | " + FmtW(s), F6B, Color.White, 152, 76);
        }

        static void R_O09_VgnHeritage(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(10, 13, 20));
            DrawGlassCard(g, 4, 4, 152, 18, 4, Color.FromArgb(22, 28, 42), Color.FromArgb(80, C_CYAN), 40);
            DrawText(g, "VGN X68", F7, C_CYAN, 9, 8);
            DrawCenter(g, s.IsWireless24G ? "2.4G" : "USB", F6B, C_GREEN, 86, 8);
            DrawRight(g, (s.CapsLockOn ? "CAPS " : "") + s.KbLayoutCode, F6B, s.CapsLockOn ? C_YELLOW : C_MUTED, 150, 8);
            DrawText(g, string.Format("CPU {0} {1}%", FmtT(s.CpuTemp), s.CpuUsage), F8, HeatColor(s.CpuTemp), 6, 27);
            DrawRight(g, string.Format("GPU {0} {1}%", s.GpuTempOk ? FmtT(s.GpuTemp) : "--°", s.GpuOk ? s.GpuUsage : 0), F8, GpuHeatColor(s.GpuTemp), 154, 27);
            DrawCenter(g, now.ToString("HH:mm:ss"), F16, Color.White, 80, 46);
            DrawCenter(g, now.ToString("dd.MM.yyyy") + " " + TrDay(now.DayOfWeek), F6B, C_MUTED, 80, 77);
        }

        static void R_O10_SwissOled(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.Black);
            DrawText(g, "CPU", F6, C_MUTED, 10, 8); DrawText(g, FmtT(s.CpuTemp), F20, Color.White, 8, 20); DrawText(g, s.CpuUsage + "%", F7, C_CYAN, 10, 54);
            using (var p = new Pen(Color.FromArgb(42, 48, 62))) g.DrawLine(p, 80, 10, 80, 66);
            DrawText(g, "GPU", F6, C_MUTED, 90, 8); DrawText(g, s.GpuTempOk ? FmtT(s.GpuTemp) : "--°", F20, Color.White, 88, 20); DrawText(g, s.GpuOk ? s.GpuUsage + "%" : "--", F7, C_GREEN, 90, 54);
            using (var p = new Pen(Color.FromArgb(42, 48, 62))) g.DrawLine(p, 10, 72, 150, 72);
            DrawText(g, now.ToString("HH:mm"), F7, Color.White, 10, 78);
            DrawRight(g, ShortCity(s.WeatherCity) + " " + FmtWT(s), F7, C_MUTED, 150, 78);
        }

        // ==================== CAT 3: GAMING & ESPORTS (G01..G10) ====================
        static void R_G01_F1Cockpit(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(10, 12, 16));
            using (var bg = new SolidBrush(Color.FromArgb(18, 22, 30))) FillRoundRect(g, bg, 6, 3, 148, 12, 4);
            int rpm = Math.Max(s.CpuUsage, s.GpuOk ? s.GpuUsage : 0), lit = (int)Math.Round(rpm * 12.0 / 100.0);
            bool redPulse = (rpm >= 92 && (s.FrameCount % 2 == 1));
            for (int i = 0; i < 12; i++) {
                int lx = 11 + i * 12;
                Color col = (i < 4) ? Color.FromArgb(0, 235, 95) : (i < 8) ? Color.FromArgb(255, 220, 0) : (i < 10) ? Color.FromArgb(255, 35, 45) : (redPulse ? Color.FromArgb(0, 195, 255) : Color.FromArgb(255, 35, 45));
                if (i < lit) { using (var hl = new SolidBrush(Color.FromArgb(55, col))) FillRoundRect(g, hl, lx - 1, 5, 10, 8, 2); using (var lb = new SolidBrush(col)) FillRoundRect(g, lb, lx, 6, 8, 6, 2); }
                else using (var ub = new SolidBrush(Color.FromArgb(32, 36, 46))) FillRoundRect(g, ub, lx, 6, 8, 6, 2);
            }
            DrawGlassCard(g, 49, 19, 62, 58, 5, Color.FromArgb(16, 19, 26), Color.FromArgb(56, 64, 82), 0);
            using (var rp = new Pen(C_LOQ_RED, 1.5f)) { g.DrawLine(rp, 55, 19, 105, 19); g.DrawLine(rp, 55, 76, 105, 76); }
            int maxT = Math.Max(s.CpuTemp, s.GpuTempOk ? s.GpuTemp : 0);
            DrawCenter(g, "MAX °C", F55, C_MUTED, 80, 21); DrawCenter(g, FmtT(maxT), F20, HeatColor(maxT), 80, 29); DrawCenter(g, "YÜK " + rpm + "%", F6B, rpm >= 90 ? C_RED : C_YELLOW, 80, 62);
            DrawGlassCard(g, 4, 19, 41, 27, 4, Color.FromArgb(20, 24, 34), Color.FromArgb(48, 56, 74), 35); DrawText(g, "CPU", F55, C_CYAN, 8, 21); DrawText(g, FmtT(s.CpuTemp), F8, HeatColor(s.CpuTemp), 8, 32);
            DrawGlassCard(g, 4, 50, 41, 27, 4, Color.FromArgb(20, 24, 34), Color.FromArgb(48, 56, 74), 35); DrawText(g, "GÜÇ", F55, C_ORANGE, 8, 52); DrawText(g, FmtW(s), F7, Color.White, 8, 63);
            DrawGlassCard(g, 115, 19, 41, 27, 4, Color.FromArgb(20, 24, 34), Color.FromArgb(48, 56, 74), 35); DrawText(g, "GPU", F55, C_GREEN, 119, 21); DrawText(g, s.GpuTempOk ? FmtT(s.GpuTemp) : "--°", F8, GpuHeatColor(s.GpuTemp), 119, 32);
            DrawGlassCard(g, 115, 50, 41, 27, 4, Color.FromArgb(20, 24, 34), Color.FromArgb(48, 56, 74), 35); DrawText(g, "VRAM", F55, C_PURPLE, 119, 52); DrawText(g, s.GpuOk ? string.Format("{0:F1}G", s.GpuVramUsedGb) : "--", F7, Color.White, 119, 63);
            using (var pb = new SolidBrush(Color.FromArgb(18, 22, 30))) FillRoundRect(g, pb, 4, 80, 152, 13, 3);
            DrawText(g, "FAN " + (s.Fan1Rpm > 0 ? (s.Fan1Rpm + "/" + s.Fan2Rpm) : "OTO"), F55, C_CYAN, 8, 82);
            DrawCenter(g, "PING " + (s.PingMs >= 0 ? s.PingMs + "ms" : "--"), F55, s.PingMs >= 0 && s.PingMs < 60 ? C_GREEN : C_ORANGE, 94, 82);
            DrawRight(g, now.ToString("HH:mm"), F55, Color.White, 152, 82);
        }

        static void R_G02_Cs2Tactical(Graphics g, LiveState s, DateTime now) {
            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), Color.FromArgb(26, 20, 10), Color.FromArgb(10, 12, 16), 90f)) g.FillRectangle(bg, 0, 0, 160, 96);
            Color cs = Color.FromArgb(245, 168, 28);
            using (var b = new SolidBrush(cs)) g.FillRectangle(b, 0, 0, 160, 3);
            DrawText(g, "CS2 // TACTICAL", F7, cs, 6, 7); DrawRight(g, now.ToString("HH:mm"), F7, Color.White, 154, 7);
            Color pc = s.PingMs < 0 ? C_MUTED : s.PingMs < 45 ? C_GREEN : s.PingMs < 85 ? cs : C_RED;
            DrawGlassCard(g, 6, 22, 74, 48, 4, Color.FromArgb(20, 24, 34), Color.FromArgb(110, pc), 35);
            DrawCenter(g, "PING MS", F55, C_MUTED, 43, 25); DrawCenter(g, s.PingMs >= 0 ? s.PingMs.ToString() : "--", F20, pc, 43, 34);
            DrawGlassCard(g, 84, 22, 70, 22, 4, C_CARD, Color.FromArgb(70, C_CYAN), 30);
            DrawText(g, "CPU", F55, C_CYAN, 89, 25); DrawRight(g, FmtT(s.CpuTemp) + " " + s.CpuUsage + "%", F6B, Color.White, 149, 28);
            DrawGlassCard(g, 84, 48, 70, 22, 4, C_CARD, Color.FromArgb(70, C_GREEN), 30);
            DrawText(g, "GPU", F55, C_GREEN, 89, 51); DrawRight(g, (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°") + " " + (s.GpuOk ? s.GpuUsage + "%" : "--"), F6B, Color.White, 149, 54);
            DrawText(g, "GÜÇ " + FmtW(s) + " | RAM " + s.RamPct + "%", F55, C_MUTED, 6, 78);
            DrawRight(g, "SES " + s.VolumePct + "%", F6B, cs, 154, 77);
        }

        static void R_G03_ValorantSpike(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(15, 22, 32));
            Color vr = Color.FromArgb(255, 70, 85);
            using (var b = new SolidBrush(vr)) { g.FillRectangle(b, 0, 0, 4, 96); g.FillPolygon(b, new[] { new Point(144, 0), new Point(160, 0), new Point(160, 16) }); }
            DrawText(g, "VALORANT // HUD", F7, vr, 10, 5); DrawRight(g, now.ToString("HH:mm"), F7, Color.White, 142, 5);
            Color pc = s.PingMs < 0 ? C_MUTED : s.PingMs < 40 ? C_CYAN : s.PingMs < 80 ? C_YELLOW : vr;
            DrawText(g, "PING", F55, C_MUTED, 10, 22); DrawText(g, s.PingMs >= 0 ? s.PingMs + "ms" : "--", F13, pc, 10, 32);
            DrawRight(g, "GPU " + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°"), F10, Color.White, 152, 24);
            DrawRight(g, "CPU " + FmtT(s.CpuTemp) + " " + s.CpuUsage + "%", F7, C_CYAN, 152, 43);
            DrawGlowingBar(g, 10, 60, 142, 6, s.GpuOk ? s.GpuUsage : s.CpuUsage, vr);
            DrawText(g, "WPM " + s.Wpm + " | " + FmtW(s), F6B, Color.White, 10, 75);
            DrawRight(g, "MİK " + (s.MicMuted ? "SESSİZ" : "AÇIK"), F6B, s.MicMuted ? C_GREEN : vr, 152, 75);
        }

        static void R_G04_MobaTimer(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(9, 18, 30));
            Color gold = Color.FromArgb(208, 168, 92);
            using (var p = new Pen(gold, 1.5f)) g.DrawRectangle(p, 3, 3, 153, 89);
            DrawText(g, "MOBA // ARENA", F6B, gold, 8, 7); DrawRight(g, "PING " + (s.PingMs >= 0 ? s.PingMs + "ms" : "--"), F6B, C_CYAN, 151, 7);
            int m = (int)(s.SwElapsedSec / 60), sec = (int)(s.SwElapsedSec % 60);
            DrawCenter(g, s.SwElapsedSec > 0.1 ? string.Format("{0:D2}:{1:D2}", m, sec) : now.ToString("HH:mm"), F20, Color.White, 80, 22);
            DrawCenter(g, s.SwRunning ? "MAÇ SÜRESİ AKTİF" : "SAAT / KRONOMETRE", F55, gold, 80, 56);
            DrawText(g, "CPU " + FmtT(s.CpuTemp) + " " + s.CpuUsage + "%", F6B, C_CYAN, 8, 74);
            DrawRight(g, "GPU " + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°") + " " + FmtW(s), F6B, C_GREEN, 151, 74);
        }

        static void R_G05_RpgWitcher(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(14, 12, 14));
            using (var p = new Pen(Color.FromArgb(120, 96, 62), 1.5f)) g.DrawRectangle(p, 3, 3, 153, 89);
            DrawText(g, "RPG // VİTALİTE", F7, Color.FromArgb(220, 180, 95), 8, 6); DrawRight(g, now.ToString("HH:mm"), F7, Color.White, 151, 6);
            DrawText(g, "CPU  " + FmtTC(s.CpuTemp) + "  " + s.CpuUsage + "%", F7, C_RED, 8, 22);
            DrawGlowingBar(g, 8, 34, 144, 8, Math.Max(s.CpuUsage, s.CpuTemp), C_RED);
            DrawText(g, "GPU  " + (s.GpuTempOk ? FmtTC(s.GpuTemp) : "--°C") + "  " + (s.GpuOk ? s.GpuUsage + "%" : "--"), F7, C_GREEN, 8, 48);
            DrawGlowingBar(g, 8, 60, 144, 8, s.GpuOk ? s.GpuUsage : 0, C_GREEN);
            DrawText(g, "VRAM " + FmtVram(s), F6, C_PURPLE, 8, 76); DrawRight(g, FmtW(s) + " | RAM " + s.RamPct + "%", F6, C_ORANGE, 151, 76);
        }

        static void R_G06_CyberpunkPro(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(12, 10, 18));
            using (var b = new SolidBrush(C_YELLOW)) g.FillPolygon(b, new[] { new Point(0, 0), new Point(160, 0), new Point(160, 14), new Point(146, 14), new Point(140, 18), new Point(0, 18) });
            DrawText(g, "NC//2077 VGN-X68", F7, Color.Black, 6, 3); DrawRight(g, now.ToString("HH:mm"), F7, Color.Black, 154, 2);
            DrawText(g, "CPU // " + FmtTC(s.CpuTemp), F8, C_CYAN, 6, 24); DrawRight(g, s.CpuUsage + "%", F8, C_YELLOW, 154, 24);
            DrawText(g, "GPU // " + (s.GpuTempOk ? FmtTC(s.GpuTemp) : "--°C"), F8, C_CYAN, 6, 41); DrawRight(g, s.GpuOk ? s.GpuUsage + "%" : "--", F8, C_YELLOW, 154, 41);
            DrawText(g, "VRAM " + FmtVram(s), F7, Color.FromArgb(255, 60, 140), 6, 60); DrawRight(g, FmtW(s), F7, C_ORANGE, 154, 60);
            DrawGlowingBar(g, 6, 78, 148, 8, s.RamPct, C_CYAN); DrawRight(g, "RAM " + s.RamPct + "%", F55, Color.White, 148, 78);
        }

        static void R_G07_GtTachometers(Graphics g, LiveState s, DateTime now) {
            g.DrawImageUnscaled(_carbonBg, 0, 0);
            DrawCenter(g, now.ToString("HH:mm:ss"), F7, C_YELLOW, 80, 3);
            DrawDial(g, 40, 54, 29, s.CpuUsage, HeatColor(s.CpuTemp), "CPU", FmtT(s.CpuTemp));
            DrawDial(g, 120, 54, 29, s.GpuOk ? s.GpuUsage : 0, GpuHeatColor(s.GpuTemp), "GPU", s.GpuTempOk ? FmtT(s.GpuTemp) : "--°");
            DrawCenter(g, FmtW(s), F55, C_ORANGE, 80, 82);
        }
        static void DrawDial(Graphics g, int cx, int cy, int r, int pct, Color col, string lbl, string val) {
            var rect = new Rectangle(cx - r, cy - r, r * 2, r * 2);
            using (var bg = new Pen(Color.FromArgb(44, 52, 68), 4.5f)) g.DrawArc(bg, rect, 150, 240);
            using (var red = new Pen(C_RED, 4.5f)) g.DrawArc(red, rect, 330, 60);
            using (var fg = new Pen(col, 4.5f)) g.DrawArc(fg, rect, 150, (float)(240.0 * Math.Max(0, Math.Min(100, pct)) / 100.0));
            double ang = (150 + 240.0 * Math.Max(0, Math.Min(100, pct)) / 100.0) * Math.PI / 180.0;
            using (var np = new Pen(Color.White, 2f)) g.DrawLine(np, cx, cy, cx + (float)((r - 6) * Math.Cos(ang)), cy + (float)((r - 6) * Math.Sin(ang)));
            using (var b = new SolidBrush(col)) g.FillEllipse(b, cx - 3, cy - 3, 6, 6);
            DrawCenter(g, val, F7, Color.White, cx, cy + 12); DrawCenter(g, lbl, F55, C_MUTED, cx, cy + 25);
        }

        static void R_G08_ObsOnAir(Graphics g, LiveState s, DateTime now) {
            bool live = !s.MicMuted;
            Color c = live ? C_RED : C_GREEN;
            DrawGlassCard(g, 5, 5, 150, 34, 6, Color.FromArgb(55, c), c, 55);
            if (live && (s.FrameCount % 2 == 0)) using (var d = new SolidBrush(C_RED)) g.FillEllipse(d, 14, 15, 12, 12);
            DrawCenter(g, live ? "MİKROFON AÇIK" : "MİKROFON SESSİZ", F10, Color.White, live ? 88 : 80, 14);
            DrawGlassCard(g, 5, 44, 150, 47, 5, C_CARD, C_LOQ_BRD, 35);
            DrawText(g, "↑ UPLOAD: " + FmtSpd(s.NetUpMBps) + " MB/s", F7, C_CYAN, 11, 50);
            DrawText(g, string.Format("CPU {0}% ({1}) | GPU {2}%", s.CpuUsage, FmtT(s.CpuTemp), s.GpuOk ? s.GpuUsage : 0), F6B, Color.White, 11, 65);
            DrawText(g, "PING " + (s.PingMs >= 0 ? s.PingMs + "ms" : "--"), F55, C_GREEN, 11, 78);
            DrawRight(g, now.ToString("HH:mm:ss"), F6B, C_MUTED, 149, 77);
        }

        static void R_G09_ActiveGameCard(Graphics g, LiveState s, DateTime now) {
            string app = !string.IsNullOrEmpty(s.ActiveProcessName) ? s.ActiveProcessName.ToUpperInvariant() : "MASAÜSTÜ";
            DrawGlassCard(g, 4, 4, 152, 22, 5, Color.FromArgb(24, 34, 54), C_CYAN, 50);
            DrawText(g, "▶ " + ClipPx(g, app, F7, 104), F7, Color.White, 9, 9); DrawRight(g, now.ToString("HH:mm"), F7, C_CYAN, 150, 9);
            DrawGlassCard(g, 4, 30, 74, 36, 4, C_CARD, C_LOQ_BRD, 30);
            DrawText(g, "GPU " + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°"), F8, GpuHeatColor(s.GpuTemp), 9, 34);
            DrawText(g, (s.GpuOk ? s.GpuUsage + "% • " : "") + FmtW(s), F6, C_ORANGE, 9, 50);
            DrawGlassCard(g, 82, 30, 74, 36, 4, C_CARD, C_LOQ_BRD, 30);
            DrawText(g, "CPU " + FmtT(s.CpuTemp), F8, HeatColor(s.CpuTemp), 87, 34);
            DrawText(g, ClipPx(g, s.CpuUsage + "% R:" + s.RamPct + "%", F55, 64), F55, C_CYAN, 87, 51);
            DrawGlassCard(g, 4, 70, 152, 22, 4, C_CARD, C_LOQ_BRD, 25);
            DrawText(g, "VRAM " + FmtVram(s), F6B, C_PURPLE, 9, 76);
            DrawRight(g, "PING " + (s.PingMs >= 0 ? s.PingMs + "ms" : "--"), F6B, s.PingMs >= 0 && s.PingMs < 60 ? C_GREEN : C_ORANGE, 150, 76);
        }

        static void R_G10_CyberCommand(Graphics g, LiveState s, DateTime now) {
            using (var p = new Pen(C_CYAN, 1f)) {
                g.DrawLine(p, 2, 2, 16, 2); g.DrawLine(p, 2, 2, 2, 14);
                g.DrawLine(p, 144, 2, 157, 2); g.DrawLine(p, 157, 2, 157, 14);
                g.DrawLine(p, 2, 93, 16, 93); g.DrawLine(p, 2, 81, 2, 93);
                g.DrawLine(p, 144, 93, 157, 93); g.DrawLine(p, 157, 81, 157, 93);
            }
            DrawText(g, "SYS//CMD", F7, C_CYAN, 8, 5); DrawRight(g, now.ToString("HH:mm:ss"), F7, C_YELLOW, 152, 5);
            DrawText(g, "CPU " + FmtTC(s.CpuTemp), F8, Color.White, 8, 22); DrawRight(g, "[" + s.CpuUsage + "%]", F8, C_CYAN, 152, 22);
            DrawGlowingBar(g, 8, 36, 144, 5, s.CpuUsage, C_CYAN);
            DrawText(g, "GPU " + (s.GpuTempOk ? FmtTC(s.GpuTemp) : "--°C"), F8, Color.White, 8, 46); DrawRight(g, "[" + (s.GpuOk ? s.GpuUsage : 0) + "%]", F8, C_GREEN, 152, 46);
            DrawGlowingBar(g, 8, 60, 144, 5, s.GpuOk ? s.GpuUsage : 0, C_GREEN);
            DrawText(g, string.Format("PING:{0}ms  {1}  ↓{2}", s.PingMs >= 0 ? s.PingMs.ToString() : "--", FmtW(s), FmtSpd(s.NetDownMBps)), F55, C_MUTED, 8, 76);
        }

        // ==================== CAT 4: MEDIA & AUDIO VISUALIZERS (M01..M10) ====================
        static void R_M01_RealCoverGlass(Graphics g, LiveState s, DateTime now) {
            Color mc = MediaCol(s), acc = s.MediaPlaying ? AdaptiveAccent(s.MediaDominantColor, mc) : C_LOQ_ICE;
            Color topBg = s.MediaPlaying ? AdaptiveBackdrop(s.MediaDominantColor, mc) : Color.FromArgb(16, 26, 46);
            using (var lg = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), topBg, Color.FromArgb(8, 10, 16), 135f)) g.FillRectangle(lg, 0, 0, 160, 96);
            DrawGlassCard(g, 5, 5, 150, 86, 8, Color.FromArgb(172, 14, 18, 26), Color.FromArgb(85, 255, 255, 255), 72);
            using (var sh = new SolidBrush(Color.FromArgb(120, 0, 0, 0))) FillRoundRect(g, sh, 12, 14, 54, 54, 7);
            DrawRoundedCover(g, s.MediaPlaying ? s.MediaArt : null, 11, 12, 54, 54, 7, s.MediaPlaying ? acc : Color.FromArgb(46, 58, 78), MediaIcon(s));
            if (s.MediaPlaying) {
                DrawText(g, MediaIcon(s) + " " + AppUpper(s.MediaApp), F55, acc, 71, 11); DrawRight(g, now.ToString("HH:mm"), F55, C_MUTED, 149, 11);
                SetHint(g, F9);
                using (var sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter }) using (var wb = new SolidBrush(Color.White))
                    g.DrawString(s.MediaTitle, F9, wb, new RectangleF(71, 21, 77, 28), sf);
                DrawText(g, ClipPx(g, !string.IsNullOrEmpty(s.MediaArtist) ? s.MediaArtist : s.MediaApp, F6B, 58), F6B, acc, 71, 52);
                for (int i = 0; i < 4; i++) { int mh = AudioBandH(s, i * 4, 8); using (var mb = new SolidBrush(acc)) g.FillRectangle(mb, 134 + i * 4, 64 - mh, 2, mh); }
                int pct = s.MediaProgressPct >= 0 ? s.MediaProgressPct : 100;
                DrawGlowingBar(g, 11, 71, 138, 4, pct, acc);
                if (s.MediaProgressPct >= 0) { int dx = 11 + (int)Math.Round(138.0 * pct / 100.0); using (var pb = new SolidBrush(Color.White)) g.FillEllipse(pb, Math.Max(11, Math.Min(144, dx - 2)), 70, 5, 5); }
                DrawText(g, !string.IsNullOrEmpty(s.MediaTimeStr) ? s.MediaTimeStr : "CANLI", F55, C_MUTED, 11, 79);
            } else {
                DrawText(g, "MEDYA", F55, C_LOQ_ICE, 71, 11); DrawRight(g, now.ToString("HH:mm"), F55, C_MUTED, 149, 11);
                DrawText(g, "Bekleniyor", F8, Color.White, 71, 26); DrawText(g, "Spotify / YT", F6B, C_MUTED, 71, 41);
                DrawText(g, ShortCity(s.WeatherCity) + " " + FmtWT(s), F6, C_ORANGE, 71, 55);
                DrawBar(g, 11, 71, 138, 3, 0, C_MUTED); DrawText(g, "DURAKLATILDI", F55, C_MUTED, 11, 79);
            }
            DrawRight(g, string.Format("C:{0} G:{1}", FmtT(s.CpuTemp), s.GpuTempOk ? FmtT(s.GpuTemp) : "--°"), F55, C_CYAN, 149, 79);
        }

        static void R_M02_VinylRecord(Graphics g, LiveState s, DateTime now) {
            Color mc = MediaCol(s), acc = s.MediaPlaying ? AdaptiveAccent(s.MediaDominantColor, mc) : C_MUTED;
            int cx = 36, cy = 48;
            using (var v = new SolidBrush(Color.FromArgb(24, 24, 30))) g.FillEllipse(v, cx - 32, cy - 32, 64, 64);
            using (var gr = new Pen(Color.FromArgb(46, 48, 60))) { g.DrawEllipse(gr, cx - 26, cy - 26, 52, 52); g.DrawEllipse(gr, cx - 20, cy - 20, 40, 40); }
            if (s.MediaPlaying && s.MediaArt != null) DrawRoundedCover(g, s.MediaArt, cx - 13, cy - 13, 26, 26, 13, acc, "♫");
            else using (var lb = new SolidBrush(acc)) g.FillEllipse(lb, cx - 12, cy - 12, 24, 24);
            using (var hl = new SolidBrush(Color.Black)) g.FillEllipse(hl, cx - 3, cy - 3, 6, 6);
            double ang = s.MediaPlaying ? (s.FrameCount * 0.55) : 0;
            using (var sp = new Pen(Color.FromArgb(140, Color.White), 1.4f)) g.DrawLine(sp, cx + (float)(16 * Math.Cos(ang)), cy + (float)(16 * Math.Sin(ang)), cx + (float)(27 * Math.Cos(ang)), cy + (float)(27 * Math.Sin(ang)));
            // Tonearm
            using (var arm = new Pen(Color.Silver, 1.6f)) { g.DrawLine(arm, 66, 12, 62, 34); g.DrawLine(arm, 62, 34, 52, 46); }
            DrawText(g, s.MediaPlaying ? AppUpper(s.MediaApp) : "VİNİL", F6B, acc, 74, 14);
            DrawText(g, ClipPx(g, s.MediaPlaying ? s.MediaTitle : "Müzik Yok", F8, 82), F8, Color.White, 74, 30);
            DrawText(g, ClipPx(g, s.MediaPlaying ? s.MediaArtist : ShortCity(s.WeatherCity) + " " + FmtWT(s), F6, 82), F6, C_MUTED, 74, 48);
            DrawText(g, now.ToString("HH:mm:ss"), F8, C_CYAN, 74, 70);
        }

        static void R_M03_NeonAudioEq(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(6, 8, 14));
            bool activeAudio = s.AudioPeak > 0.005f;
            string head = s.MediaPlaying ? (MediaIcon(s) + " " + s.MediaTitle) : (activeAudio ? "● CANLI SES AKIŞI" : "● SES BEKLENİYOR");
            DrawText(g, ClipPx(g, head, F7, 114), F7, s.MediaPlaying ? Color.White : (activeAudio ? C_CYAN : C_MUTED), 6, 4);
            DrawRight(g, now.ToString("HH:mm"), F7, C_CYAN, 154, 4);
            using (var lp = new Pen(Color.FromArgb(50, 0, 225, 255))) g.DrawLine(lp, 6, 18, 154, 18);
            Color botCol = s.MediaPlaying ? AdaptiveAccent(s.MediaDominantColor, C_CYAN) : C_CYAN;
            using (var grad = new LinearGradientBrush(new Rectangle(0, 22, 160, 52), Color.FromArgb(255, 45, 115), botCol, 90f)) {
                grad.InterpolationColors = new ColorBlend(3) { Colors = new[] { Color.FromArgb(255, 45, 115), Color.FromArgb(185, 65, 255), botCol }, Positions = new[] { 0f, 0.48f, 1f } };
                for (int i = 0; i < 16; i++) {
                    int bx = 9 + i * 9, h = AudioBandH(s, i, 52);
                    if (h > 3) using (var halo = new SolidBrush(Color.FromArgb(34, botCol))) g.FillRectangle(halo, bx - 1, 74 - h, 9, h);
                    g.FillRectangle(grad, bx, 74 - h, 7, h);
                    using (var cut = new Pen(Color.FromArgb(90, 6, 8, 14), 1f)) for (int sy = 70; sy > 74 - h; sy -= 4) g.DrawLine(cut, bx, sy, bx + 7, sy);
                    int ch = AudioCapH(s, i, 52);
                    if (ch > 2) using (var cap = new SolidBrush(Color.White)) g.FillRectangle(cap, bx, Math.Max(20, 74 - ch - 2), 7, 2);
                    int rh = Math.Min(16, Math.Max(2, h / 3));
                    using (var rg = new LinearGradientBrush(new Rectangle(bx, 76, 7, rh + 1), Color.FromArgb(80, botCol), Color.FromArgb(0, 6, 8, 14), 90f)) g.FillRectangle(rg, bx, 76, 7, rh);
                }
            }
            using (var hp = new Pen(Color.FromArgb(72, 160, 225, 255))) g.DrawLine(hp, 6, 75, 154, 75);
        }

        static void R_M04_FullCoverPoster(Graphics g, LiveState s, DateTime now) {
            Color mc = MediaCol(s), acc = s.MediaPlaying ? AdaptiveAccent(s.MediaDominantColor, mc) : C_CYAN;
            if (s.MediaPlaying && s.MediaArt != null) {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                // Center-crop square cover to 160:96 aspect ratio (never stretch/squish!)
                int sw = s.MediaArt.Width, sh = s.MediaArt.Height;
                float targetAsp = 160f / 96f, srcAsp = (float)sw / Math.Max(1, sh);
                Rectangle srcR = srcAsp < targetAsp
                    ? new Rectangle(0, Math.Max(0, (sh - (int)(sw / targetAsp)) / 2), sw, Math.Max(1, (int)(sw / targetAsp)))
                    : new Rectangle(Math.Max(0, (sw - (int)(sh * targetAsp)) / 2), 0, Math.Max(1, (int)(sh * targetAsp)), sh);
                g.DrawImage(s.MediaArt, new Rectangle(0, 0, 160, 96), srcR, GraphicsUnit.Pixel);
                using (var ov = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), Color.FromArgb(115, 6, 8, 14), Color.FromArgb(228, 6, 8, 14), 90f))
                    g.FillRectangle(ov, 0, 0, 160, 96);
            } else {
                using (var bg = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), AdaptiveBackdrop(s.MediaDominantColor, acc), C_BG, 135f))
                    g.FillRectangle(bg, 0, 0, 160, 96);
            }
            DrawGlassCard(g, 6, 6, 148, 16, 4, Color.FromArgb(150, 10, 14, 22), Color.FromArgb(80, acc), 0);
            DrawText(g, MediaIcon(s) + " " + AppUpper(s.MediaApp), F6B, acc, 11, 9); DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 149, 9);
            DrawCenter(g, ClipPx(g, s.MediaPlaying ? s.MediaTitle : "Medya Bekleniyor", F9, 144), F9, Color.White, 80, 40);
            DrawCenter(g, ClipPx(g, s.MediaPlaying ? s.MediaArtist : ShortCity(s.WeatherCity) + " " + FmtWT(s), F6B, 144), F6B, acc, 80, 58);
            DrawGlowingBar(g, 10, 76, 140, 5, s.MediaProgressPct >= 0 ? s.MediaProgressPct : 0, acc);
            DrawCenter(g, !string.IsNullOrEmpty(s.MediaTimeStr) ? s.MediaTimeStr : now.ToString("dd.MM.yyyy"), F55, C_MUTED, 80, 84);
        }

        static void R_M05_MiniCoverEq(Graphics g, LiveState s, DateTime now) {
            Color acc = s.MediaPlaying ? AdaptiveAccent(s.MediaDominantColor, MediaCol(s)) : C_CYAN;
            DrawRoundedCover(g, s.MediaPlaying ? s.MediaArt : null, 5, 4, 24, 24, 4, acc, MediaIcon(s));
            DrawText(g, ClipPx(g, s.MediaPlaying ? s.MediaTitle : "Müzik / Video Bekleniyor", F7, 94), F7, Color.White, 34, 4);
            DrawRight(g, now.ToString("HH:mm"), F6B, C_MUTED, 155, 5);
            DrawText(g, ClipPx(g, s.MediaPlaying ? s.MediaArtist : "CoreAudio Canlı EQ", F6, 118), F6, acc, 34, 17);
            for (int i = 0; i < 16; i++) {
                int bx = 8 + i * 9, h = AudioBandH(s, i, 56), ch = AudioCapH(s, i, 56);
                using (var b = new SolidBrush(MixCol(acc, C_CYAN, i / 15f))) g.FillRectangle(b, bx, 91 - h, 7, h);
                if (ch > 2) using (var cp = new SolidBrush(Color.White)) g.FillRectangle(cp, bx, Math.Max(32, 91 - ch - 2), 7, 2);
            }
        }

        static float _vuSmoothL = 0f, _vuSmoothR = 0f;
        static void R_M06_AnalogDualVu(Graphics g, LiveState s, DateTime now) {
            // Ballistic VU smoothing: fast attack, warm analog release
            _vuSmoothL = s.AudioPeakL > _vuSmoothL ? (_vuSmoothL * 0.35f + s.AudioPeakL * 0.65f) : (_vuSmoothL * 0.78f + s.AudioPeakL * 0.22f);
            _vuSmoothR = s.AudioPeakR > _vuSmoothR ? (_vuSmoothR * 0.35f + s.AudioPeakR * 0.65f) : (_vuSmoothR * 0.78f + s.AudioPeakR * 0.22f);
            g.Clear(Color.FromArgb(16, 13, 10));
            DrawText(g, "ANALOG VU METRE", F6B, Color.FromArgb(245, 195, 110), 6, 3); DrawRight(g, now.ToString("HH:mm"), F6B, C_MUTED, 154, 3);
            DrawVuDial(g, 4, 16, 74, 74, "SOL (L)", _vuSmoothL);
            DrawVuDial(g, 82, 16, 74, 74, "SAĞ (R)", _vuSmoothR);
        }
        static void DrawVuDial(Graphics g, int x, int y, int w, int h, string lbl, float lvl) {
            using (var bg = new LinearGradientBrush(new Rectangle(x, y, w, h), Color.FromArgb(245, 224, 175), Color.FromArgb(215, 182, 120), 90f))
                FillRoundRect(g, bg, x, y, w, h, 6);
            using (var p = new Pen(Color.FromArgb(70, 52, 34), 1.5f)) DrawRoundRect(g, p, x, y, w, h, 6);
            int cx = x + w / 2, cy = y + h - 8, r = 46;
            using (var arc = new Pen(Color.FromArgb(65, 50, 35), 1.5f)) g.DrawArc(arc, cx - r, cy - r, r * 2, r * 2, 225, 65);
            using (var red = new Pen(C_RED, 2.2f)) g.DrawArc(red, cx - r, cy - r, r * 2, r * 2, 290, 25);
            double ang = (225.0 + Math.Max(0f, Math.Min(1f, lvl)) * 90.0) * Math.PI / 180.0;
            using (var nd = new Pen(Color.FromArgb(30, 20, 15), 2f)) g.DrawLine(nd, cx, cy, cx + (float)((r - 4) * Math.Cos(ang)), cy + (float)((r - 4) * Math.Sin(ang)));
            using (var piv = new SolidBrush(Color.FromArgb(40, 30, 25))) g.FillEllipse(piv, cx - 5, cy - 5, 10, 10);
            DrawCenter(g, lbl, F55, Color.FromArgb(55, 40, 25), cx, y + 6);
            DrawCenter(g, "VU", F7, Color.FromArgb(140, 50, 30), cx, y + 36);
        }

        static void R_M07_StereoTwinBars(Graphics g, LiveState s, DateTime now) {
            DrawText(g, "STEREO L/R SEVİYE", F7, C_CYAN, 6, 4); DrawRight(g, s.VolumeMuted ? "SESSİZ" : "SES %" + s.VolumePct, F7, s.VolumeMuted ? C_RED : C_GREEN, 154, 4);
            DrawLedRow(g, "L", 22, s.AudioPeakL);
            DrawLedRow(g, "R", 46, s.AudioPeakR);
            DrawGlassCard(g, 5, 70, 150, 21, 4, C_CARD, C_LOQ_BRD, 25);
            DrawText(g, ClipPx(g, s.MediaPlaying ? (MediaIcon(s) + " " + s.MediaTitle) : "Hoparlör Canlı İzleme", F6B, 112), F6B, Color.White, 10, 75);
            DrawRight(g, now.ToString("HH:mm"), F6B, C_CYAN, 150, 75);
        }
        static void DrawLedRow(Graphics g, string ch, int y, float lvl) {
            DrawText(g, ch, F8, Color.White, 6, y + 2);
            int segs = 20, lit = (int)Math.Round(Math.Max(0f, Math.Min(1f, lvl)) * segs);
            for (int i = 0; i < segs; i++) {
                Color col = i < 12 ? C_GREEN : i < 16 ? C_YELLOW : C_RED;
                using (var b = new SolidBrush(i < lit ? col : Color.FromArgb(26, 32, 44))) g.FillRectangle(b, 22 + i * 6 + i / 2, y + 1, 5, 14);
            }
        }

        static void R_M08_AudioOscilloscope(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(6, 10, 16));
            using (var gp = new Pen(Color.FromArgb(20, 0, 225, 255))) { g.DrawLine(gp, 0, 48, 160, 48); g.DrawLine(gp, 80, 16, 80, 80); }
            DrawText(g, ClipPx(g, s.MediaPlaying ? s.MediaTitle : "OSİLOSKOP", F6B, 114), F6B, C_CYAN, 6, 4); DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 154, 4);
            var pts = new PointF[48];
            float amp = Math.Max(0.02f, s.AudioPeak) * 28f;
            for (int i = 0; i < 48; i++) {
                float t = i / 47f;
                float env = (float)Math.Sin(t * Math.PI);
                float wave = (float)(Math.Sin(t * 14.0 + s.FrameCount * 0.8) * 0.65 + Math.Sin(t * 29.0 - s.FrameCount * 1.3) * 0.35);
                pts[i] = new PointF(6 + t * 148f, 50f + wave * amp * env);
            }
            using (var gl = new Pen(Color.FromArgb(75, C_CYAN), 4.5f)) g.DrawLines(gl, pts);
            using (var cr = new Pen(Color.White, 1.5f)) g.DrawLines(cr, pts);
            DrawText(g, string.Format("PEAK %{0}", (int)(s.AudioPeak * 100)), F55, C_MUTED, 6, 82);
            DrawRight(g, "SES %" + s.VolumePct, F55, C_GREEN, 154, 82);
        }

        static void R_M09_MasterVolMixer(Graphics g, LiveState s, DateTime now) {
            Color vc = s.VolumeMuted ? C_RED : C_CYAN;
            DrawNeonArc(g, 46, 50, 31, 135, (float)(270.0 * s.VolumePct / 100.0), 4.2f, vc);
            DrawCenter(g, s.VolumeMuted ? "MUTE" : s.VolumePct + "%", F13, Color.White, 46, 39);
            DrawCenter(g, "SES", F55, vc, 46, 62);
            DrawText(g, "MİKSER", F7, C_CYAN, 90, 8); DrawRight(g, now.ToString("HH:mm"), F7, Color.White, 154, 8);
            DrawGlassCard(g, 88, 25, 67, 26, 4, C_CARD, s.MicMuted ? C_GREEN : C_RED, 30);
            DrawCenter(g, "MİKROFON", F55, C_MUTED, 121, 28);
            DrawCenter(g, s.MicMuted ? "SESSİZ" : "AÇIK", F7, s.MicMuted ? C_GREEN : C_RED, 121, 38);
            DrawGlassCard(g, 88, 56, 67, 30, 4, C_CARD, C_LOQ_BRD, 25);
            DrawCenter(g, "ÇIKIŞ", F55, C_MUTED, 121, 60);
            DrawGlowingBar(g, 94, 73, 55, 6, (int)(s.AudioPeak * 100), C_GREEN);
        }

        static void R_M10_YoutubeCinema(Graphics g, LiveState s, DateTime now) {
            Color bc = MediaCol(s);
            DrawGlassCard(g, 4, 4, 152, 88, 6, Color.FromArgb(16, 18, 26), Color.FromArgb(90, bc), 40);
            using (var pill = new SolidBrush(bc)) FillRoundRect(g, pill, 10, 9, 64, 14, 3);
            DrawCenter(g, MediaIcon(s) + " " + AppUpper(s.MediaApp), F6B, Color.White, 42, 11);
            DrawRight(g, now.ToString("HH:mm"), F6B, C_MUTED, 149, 11);
            DrawRoundedCover(g, s.MediaPlaying ? s.MediaArt : null, 10, 28, 44, 44, 5, bc, MediaIcon(s));
            SetHint(g, F8);
            using (var sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter }) using (var wb = new SolidBrush(Color.White))
                g.DrawString(s.MediaPlaying ? s.MediaTitle : "Video / Müzik Bekleniyor", F8, wb, new RectangleF(60, 28, 90, 28), sf);
            DrawText(g, ClipPx(g, s.MediaPlaying ? s.MediaArtist : "YouTube / Spotify", F6, 56), F6, bc, 60, 58);
            DrawGlowingBar(g, 10, 78, 140, 5, s.MediaProgressPct >= 0 ? s.MediaProgressPct : 0, bc);
            DrawRight(g, !string.IsNullOrEmpty(s.MediaTimeStr) ? s.MediaTimeStr : "", F55, C_MUTED, 150, 67);
        }

        // ==================== CAT 5: COMBINED COCKPITS (K01..K10) ====================
        static void R_K01_UltraComboDeck(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(8, 10, 16));
            DrawGlassCard(g, 4, 4, 152, 35, 6, Color.FromArgb(20, 26, 38), Color.FromArgb(52, 66, 92), 60);
            DrawText(g, "CPU", F6, C_MUTED, 10, 8); DrawText(g, FmtT(s.CpuTemp), F7, HeatColor(s.CpuTemp), 30, 7); DrawText(g, s.CpuUsage + "%", F6, C_CYAN, 58, 8); DrawRight(g, now.ToString("HH:mm"), F8, Color.White, 150, 7);
            DrawText(g, "GPU", F6, C_MUTED, 10, 23); DrawText(g, s.GpuTempOk ? FmtT(s.GpuTemp) : "--°", F7, GpuHeatColor(s.GpuTemp), 30, 22); DrawText(g, s.GpuOk ? s.GpuUsage + "%" : "--", F6, C_GREEN, 58, 23); DrawRight(g, "RAM " + s.RamPct + "%", F6B, C_PURPLE, 150, 23);
            Color mc = MediaCol(s), acc = s.MediaPlaying ? AdaptiveAccent(s.MediaDominantColor, mc) : C_LOQ_ICE;
            Color tint = s.MediaPlaying ? AdaptiveBackdrop(s.MediaDominantColor, mc) : Color.FromArgb(16, 26, 44);
            using (var lg = new LinearGradientBrush(new Rectangle(4, 43, 152, 49), tint, Color.FromArgb(14, 18, 28), 0f)) FillRoundRect(g, lg, 4, 43, 152, 49, 6);
            using (var bp = new Pen(Color.FromArgb(105, acc), 1f)) DrawRoundRect(g, bp, 4, 43, 152, 49, 6);
            if (s.MediaPlaying) {
                DrawRoundedCover(g, s.MediaArt, 10, 49, 36, 36, 5, acc, MediaIcon(s));
                DrawText(g, ClipPx(g, s.MediaTitle, F8, 92), F8, Color.White, 52, 48);
                DrawText(g, ClipPx(g, !string.IsNullOrEmpty(s.MediaArtist) ? s.MediaArtist : AppUpper(s.MediaApp), F6B, 92), F6B, acc, 52, 62);
                DrawGlowingBar(g, 52, 79, 98, 4, s.MediaProgressPct >= 0 ? s.MediaProgressPct : 100, acc);
            } else {
                double sr = ParseHmHours(s.Sunrise, 7.0), ss = ParseHmHours(s.Sunset, 17.5), cur = now.Hour + now.Minute / 60.0;
                DrawRichWeatherIcon(g, s.WeatherCode, cur < sr || cur > ss, 8, 47);
                DrawText(g, ClipPx(g, ShortCity(s.WeatherCity) + " " + FmtWT(s), F8, 96), F8, C_CYAN, 52, 49);
                DrawText(g, ClipPx(g, s.WeatherDesc + (s.WeatherLoaded ? " • %" + s.WeatherHumidityPct : ""), F6B, 96), F6B, C_ORANGE, 52, 64);
                DrawText(g, now.ToString("dd.MM.yyyy") + " " + TrDay(now.DayOfWeek), F55, C_MUTED, 52, 78);
            }
        }

        static void R_K02_LeftArtRightTel(Graphics g, LiveState s, DateTime now) {
            Color acc = s.MediaPlaying ? AdaptiveAccent(s.MediaDominantColor, MediaCol(s)) : C_CYAN;
            DrawGlassCard(g, 4, 4, 62, 88, 6, AdaptiveBackdrop(s.MediaDominantColor, acc), Color.FromArgb(95, acc), 40);
            DrawRoundedCover(g, s.MediaPlaying ? s.MediaArt : null, 9, 9, 52, 52, 5, acc, MediaIcon(s));
            DrawCenter(g, ClipPx(g, s.MediaPlaying ? s.MediaTitle : ShortCity(s.WeatherCity), F6B, 54), F6B, Color.White, 35, 65);
            DrawCenter(g, ClipPx(g, s.MediaPlaying ? AppUpper(s.MediaApp) : FmtWT(s), F55, 54), F55, acc, 35, 78);

            DrawGlassCard(g, 70, 4, 86, 26, 4, C_CARD, Color.FromArgb(65, C_CYAN), 30);
            DrawText(g, "CPU " + FmtT(s.CpuTemp), F7, HeatColor(s.CpuTemp), 75, 7); DrawRight(g, s.CpuUsage + "%", F6B, Color.White, 151, 8); DrawGlowingBar(g, 75, 21, 76, 4, s.CpuUsage, C_CYAN);
            DrawGlassCard(g, 70, 34, 86, 26, 4, C_CARD, Color.FromArgb(65, C_GREEN), 30);
            DrawText(g, "GPU " + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°"), F7, GpuHeatColor(s.GpuTemp), 75, 37); DrawRight(g, s.GpuOk ? s.GpuUsage + "%" : "--", F6B, Color.White, 151, 38); DrawGlowingBar(g, 75, 51, 76, 4, s.GpuOk ? s.GpuUsage : 0, C_GREEN);
            DrawGlassCard(g, 70, 64, 86, 28, 4, C_CARD, C_LOQ_BRD, 25);
            DrawText(g, "RAM " + s.RamPct + "%", F6B, C_PURPLE, 75, 68); DrawRight(g, FmtW(s), F6B, C_ORANGE, 151, 68);
            DrawCenter(g, now.ToString("HH:mm"), F6B, Color.White, 113, 80);
        }

        static void R_K03_ClockTempEq(Graphics g, LiveState s, DateTime now) {
            DrawText(g, now.ToString("HH:mm"), F16, Color.White, 6, 4);
            DrawRight(g, string.Format("C:{0} {1}%", FmtT(s.CpuTemp), s.CpuUsage), F7, C_CYAN, 154, 5);
            DrawRight(g, string.Format("G:{0} {1}%", s.GpuTempOk ? FmtT(s.GpuTemp) : "--°", s.GpuOk ? s.GpuUsage : 0), F7, C_GREEN, 154, 20);
            DrawText(g, ClipPx(g, s.MediaPlaying ? (MediaIcon(s) + " " + s.MediaTitle) : (ShortCity(s.WeatherCity) + " " + FmtWT(s)), F6B, 148), F6B, C_CYAN, 6, 38);
            for (int i = 0; i < 16; i++) {
                int bx = 8 + i * 9, h = AudioBandH(s, i, 38), ch = AudioCapH(s, i, 38);
                using (var b = new SolidBrush(MixCol(C_CYAN, C_GREEN, i / 15f))) g.FillRectangle(b, bx, 91 - h, 7, h);
                if (ch > 2) using (var cp = new SolidBrush(Color.White)) g.FillRectangle(cp, bx, Math.Max(50, 91 - ch - 2), 7, 2);
            }
        }

        static void R_K04_GiantTelMediaPill(Graphics g, LiveState s, DateTime now) {
            DrawText(g, "CPU " + s.CpuUsage + "%", F6B, C_CYAN, 8, 5); DrawText(g, FmtT(s.CpuTemp), F20, HeatColor(s.CpuTemp), 8, 17);
            DrawText(g, "GPU " + (s.GpuOk ? s.GpuUsage + "%" : "--"), F6B, C_GREEN, 86, 5); DrawText(g, s.GpuTempOk ? FmtT(s.GpuTemp) : "--°", F20, GpuHeatColor(s.GpuTemp), 86, 17);
            Color acc = s.MediaPlaying ? AdaptiveAccent(s.MediaDominantColor, MediaCol(s)) : C_CYAN;
            DrawGlassCard(g, 5, 62, 150, 28, 7, Color.FromArgb(42, acc), acc, 50);
            DrawText(g, ClipPx(g, s.MediaPlaying ? (MediaIcon(s) + " " + s.MediaTitle) : (ShortCity(s.WeatherCity) + " " + FmtWT(s) + " • " + now.ToString("HH:mm")), F7, 138), F7, Color.White, 11, 70);
        }

        static void R_K05_MediaClockWeather(Graphics g, LiveState s, DateTime now) {
            DrawText(g, now.ToString("HH:mm"), F16, Color.White, 6, 5);
            DrawMiniWeatherIcon(g, s.WeatherCode, 94, 16);
            DrawRight(g, FmtWT(s), F10, C_ORANGE, 154, 7);
            DrawRight(g, ClipPx(g, ShortCity(s.WeatherCity), F55, 48), F55, C_MUTED, 154, 26);
            Color acc = s.MediaPlaying ? AdaptiveAccent(s.MediaDominantColor, MediaCol(s)) : C_CYAN;
            DrawGlassCard(g, 5, 40, 150, 51, 6, C_CARD, Color.FromArgb(85, acc), 45);
            DrawRoundedCover(g, s.MediaPlaying ? s.MediaArt : null, 10, 46, 38, 38, 5, acc, MediaIcon(s));
            DrawText(g, ClipPx(g, s.MediaPlaying ? s.MediaTitle : "Medya Bekleniyor", F7, 94), F7, Color.White, 54, 46);
            DrawText(g, ClipPx(g, s.MediaPlaying ? s.MediaArtist : s.WeatherDesc, F6, 94), F6, acc, 54, 61);
            DrawGlowingBar(g, 54, 77, 94, 4, s.MediaProgressPct >= 0 ? s.MediaProgressPct : 0, acc);
        }

        static void R_K06_LoqThermalMedia(Graphics g, LiveState s, DateTime now) {
            g.Clear(C_LOQ_BG); using (var r = new SolidBrush(C_LOQ_RED)) g.FillRectangle(r, 0, 0, 3, 44);
            DrawLoqBadge(g, 7, 3); DrawCenter(g, ShortThermal(s.ThermalMode), F6B, ThermalCol(s.ThermalMode), 84, 5); DrawRight(g, now.ToString("HH:mm"), F7, Color.White, 155, 4);
            DrawGlassCard(g, 6, 19, 47, 25, 3, C_LOQ_CRD, C_LOQ_BRD, 35); DrawCenter(g, "CPU", F55, C_LOQ_ICE, 29, 20); DrawCenter(g, FmtT(s.CpuTemp), F8, HeatColor(s.CpuTemp), 29, 31);
            DrawGlassCard(g, 56, 19, 47, 25, 3, C_LOQ_CRD, C_LOQ_BRD, 35); DrawCenter(g, "GPU", F55, C_GREEN, 79, 20); DrawCenter(g, s.GpuTempOk ? FmtT(s.GpuTemp) : "--°", F8, GpuHeatColor(s.GpuTemp), 79, 31);
            DrawGlassCard(g, 106, 19, 49, 25, 3, C_LOQ_CRD, C_LOQ_BRD, 35); DrawCenter(g, "GÜÇ", F55, C_ORANGE, 130, 20); DrawCenter(g, FmtW(s), F8, Color.White, 130, 31);
            Color mc = s.MediaPlaying ? AdaptiveAccent(s.MediaDominantColor, MediaCol(s)) : C_LOQ_ICE;
            DrawGlassCard(g, 6, 48, 149, 44, 5, C_LOQ_CRD, Color.FromArgb(90, mc), 45);
            if (s.MediaPlaying) {
                DrawRoundedCover(g, s.MediaArt, 11, 53, 34, 34, 4, mc, MediaIcon(s));
                DrawText(g, ClipPx(g, s.MediaTitle, F7, 98), F7, Color.White, 50, 52);
                DrawText(g, ClipPx(g, !string.IsNullOrEmpty(s.MediaArtist) ? s.MediaArtist : AppUpper(s.MediaApp), F6, 98), F6, mc, 50, 65);
                DrawGlowingBar(g, 50, 81, 98, 4, s.MediaProgressPct >= 0 ? s.MediaProgressPct : 100, mc);
            } else {
                DrawText(g, ClipPx(g, "FAN " + (s.Fan1Rpm > 0 ? s.Fan1Rpm + "/" + s.Fan2Rpm : "OTO") + " • " + ShortCity(s.WeatherCity) + " " + FmtWT(s), F6B, 138), F6B, C_LOQ_ICE, 12, 55);
                DrawText(g, now.ToString("dd.MM.yyyy") + " " + TrDay(now.DayOfWeek) + " | RAM %" + s.RamPct, F6, C_MUTED, 12, 72);
            }
        }

        static void R_K07_ActiveAppSysMedia(Graphics g, LiveState s, DateTime now) {
            string app = !string.IsNullOrEmpty(s.ActiveProcessName) ? s.ActiveProcessName : "Masaüstü";
            DrawGlassCard(g, 4, 4, 152, 20, 4, Color.FromArgb(24, 30, 46), C_CYAN, 35);
            DrawText(g, ClipPx(g, "◆ " + app, F7, 108), F7, Color.White, 9, 8); DrawRight(g, now.ToString("HH:mm"), F6B, C_CYAN, 150, 8);
            DrawText(g, string.Format("CPU {0} {1}%", FmtT(s.CpuTemp), s.CpuUsage), F7, HeatColor(s.CpuTemp), 6, 29);
            DrawRight(g, string.Format("GPU {0} {1}%", s.GpuTempOk ? FmtT(s.GpuTemp) : "--°", s.GpuOk ? s.GpuUsage : 0), F7, GpuHeatColor(s.GpuTemp), 154, 29);
            DrawGlowingBar(g, 6, 44, 70, 4, s.CpuUsage, C_CYAN); DrawGlowingBar(g, 84, 44, 70, 4, s.GpuOk ? s.GpuUsage : 0, C_GREEN);
            Color acc = s.MediaPlaying ? MediaCol(s) : C_MUTED;
            DrawGlassCard(g, 4, 54, 152, 37, 5, C_CARD, Color.FromArgb(75, acc), 30);
            DrawText(g, ClipPx(g, s.MediaPlaying ? (MediaIcon(s) + " " + s.MediaTitle) : "Medya Çalmıyor", F7, 140), F7, Color.White, 10, 59);
            DrawText(g, ClipPx(g, s.MediaPlaying ? s.MediaArtist : ("RAM %" + s.RamPct + " • " + ShortCity(s.WeatherCity) + " " + FmtWT(s)), F6, 140), F6, acc, 10, 74);
        }

        static void R_K08_NetHardwareClock(Graphics g, LiveState s, DateTime now) {
            DrawGlassCard(g, 4, 4, 152, 22, 4, C_CARD, C_LOQ_BRD, 30);
            DrawText(g, "↓" + FmtSpd(s.NetDownMBps) + " ↑" + FmtSpd(s.NetUpMBps), F6B, C_CYAN, 9, 10);
            DrawRight(g, "PING " + (s.PingMs >= 0 ? s.PingMs + "ms" : "--"), F6B, s.PingMs >= 0 && s.PingMs < 60 ? C_GREEN : C_ORANGE, 150, 10);
            DrawText(g, "CPU " + FmtT(s.CpuTemp), F10, HeatColor(s.CpuTemp), 6, 32); DrawText(g, s.CpuUsage + "%", F7, C_MUTED, 6, 52);
            DrawRight(g, "GPU " + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°"), F10, GpuHeatColor(s.GpuTemp), 154, 32); DrawRight(g, s.GpuOk ? s.GpuUsage + "%" : "--", F7, C_MUTED, 154, 52);
            DrawGlassCard(g, 4, 70, 152, 21, 4, Color.FromArgb(18, 24, 36), C_LOQ_BRD, 25);
            DrawText(g, now.ToString("HH:mm:ss"), F7, Color.White, 10, 75); DrawRight(g, "SES %" + s.VolumePct + " | RAM %" + s.RamPct, F6, C_PURPLE, 150, 76);
        }

        static void R_K09_BatSystemWeather(Graphics g, LiveState s, DateTime now) {
            Color bc = s.BatteryPct <= 20 ? C_RED : s.OnAcPower ? C_GREEN : C_CYAN;
            DrawGlassCard(g, 4, 4, 152, 26, 5, C_CARD, bc, 35);
            DrawText(g, s.HasBattery ? string.Format("PİL %{0} {1}", s.BatteryPct, s.BatteryCharging ? "⚡ŞARJ" : (s.OnAcPower ? "AC" : "")) : "AC GÜÇ", F7, bc, 10, 8);
            DrawRight(g, now.ToString("HH:mm"), F8, Color.White, 150, 7);
            DrawGlowingBar(g, 10, 22, 140, 4, s.BatteryPct, bc);
            DrawText(g, "CPU " + FmtTC(s.CpuTemp) + " " + s.CpuUsage + "%", F7, HeatColor(s.CpuTemp), 6, 36);
            DrawText(g, "GPU " + (s.GpuTempOk ? FmtTC(s.GpuTemp) : "--°C") + " " + FmtW(s), F7, GpuHeatColor(s.GpuTemp), 6, 51);
            DrawGlassCard(g, 4, 67, 152, 24, 4, Color.FromArgb(16, 28, 48), C_LOQ_BRD, 25);
            DrawMiniWeatherIcon(g, s.WeatherCode, 18, 79);
            DrawText(g, ClipPx(g, ShortCity(s.WeatherCity) + " " + FmtWT(s) + " " + s.WeatherDesc, F6B, 120), F6B, Color.White, 30, 74);
        }

        static void R_K10_FourQuadCommand(Graphics g, LiveState s, DateTime now) {
            DrawGlassCard(g, 3, 3, 75, 43, 4, C_CARD, C_CYAN, 35);
            DrawCenter(g, now.ToString("HH:mm"), F13, Color.White, 40, 8); DrawCenter(g, now.ToString("dd.MM") + " " + TrDay(now.DayOfWeek), F55, C_CYAN, 40, 32);
            DrawGlassCard(g, 82, 3, 75, 43, 4, C_CARD, C_GREEN, 35);
            DrawText(g, "C:" + FmtT(s.CpuTemp), F7, HeatColor(s.CpuTemp), 87, 8); DrawRight(g, s.CpuUsage + "%", F6, C_MUTED, 153, 9);
            DrawText(g, "G:" + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°"), F7, GpuHeatColor(s.GpuTemp), 87, 24); DrawRight(g, s.GpuOk ? s.GpuUsage + "%" : "--", F6, C_MUTED, 153, 25);
            DrawGlassCard(g, 3, 50, 75, 43, 4, C_CARD, C_ORANGE, 35);
            DrawText(g, ClipPx(g, ShortCity(s.WeatherCity), F55, 65), F55, C_MUTED, 8, 54); DrawText(g, FmtWT(s), F10, C_ORANGE, 8, 66); DrawText(g, "%" + s.WeatherHumidityPct, F55, C_CYAN, 52, 72);
            DrawGlassCard(g, 82, 50, 75, 43, 4, C_CARD, C_PURPLE, 35);
            DrawText(g, s.MediaPlaying ? AppUpper(s.MediaApp) : "SES / RAM", F55, C_PURPLE, 87, 54);
            DrawText(g, ClipPx(g, s.MediaPlaying ? s.MediaTitle : ("SES %" + s.VolumePct), F6B, 65), F6B, Color.White, 87, 66);
            DrawText(g, "RAM %" + s.RamPct, F55, C_MUTED, 87, 79);
        }
    }
}
