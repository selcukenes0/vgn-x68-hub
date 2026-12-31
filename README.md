# VGN X68 Hub v4.3 PRO

**VGN X68** mekanik klavye için açık kaynak, sıfır harici DLL'li, anti-cheat güvenli Windows kontrol merkezi.

## v4.3.0 PRO Yenilikleri
- **Yatay Stüdyo Arayüzü (Wootility / Linear tarzı):** Eski sol menü kaldırıldı; üstte temiz yatay sekme barı, altta canlı mini-TFT ve telemetri dock çubuğu. (`Mat Carbon #0E1013` + `VGN Teal #00D9B5`, `Google Sans` / `Segoe UI` otomatik fallback.)
- **255 Benzersiz TFT Ekran (`17 Kategori × 15 Eşit`):** Görsel küçük resimli ekran galerisiyle tek tıkla seçim.
- **50 `[YENİ]` Canlı Hub RGB Modu (`cmd 0x12`, 0 Flash aşınması):** Gömülü 3 sütunlu büyük görsel RGB galerisi + özel `FlatSlider` kaydırıcılar + yüksek kontrastlı **nabız atan kırmızı WinLock tuşu** (komşu `Ctrl`/`Alt` kontrast için kısılır).
- **Yeni `Pomodoro & Odak` Sekmesi:** Günlük hedef takibi, `15/3 • 25/5 • 50/10 • 90/20` hazır modları, 20-20-20 göz molası, kalıcı görev listesi (To-Do), sağ tık tepsi menüsü ve global kısayollar.
- **Global Kısayollar:** `Ctrl+Alt+L` (Canlı RGB Aç/Kapat), `Ctrl+Alt+P` (Pomodoro Başlat/Dur), `Ctrl+Alt+Shift+P/S/A/R` (P01 Ekran / Atla / +5 dk / Sıfırla), `Ctrl+Alt+Sağ/Sol` (Ekran), `Ctrl+Alt+B` (Karart), `Ctrl+Alt+N` (Native OSD), `Ctrl+Alt+M` (Mikrofon).
- **Çift Yönlü Donanım Senkronu & Güvenilir Medya Tespiti:** `Params64` yalnızca fiziksel tuşla gerçekten değiştiğinde arayüzü günceller; bilinmeyen medya kaynaklarında gerçek tarayıcı adı yazılır.
- **Bilinen Sınırlamalar & Notlar:**
  - **`Fn + Del`:** VGN X68 `v13` firmware içinde `Fn + Del` basışı `Params64` verisine yansımadığı için Canlı Hub RGB açıkken yazılım tarafından okunamaz; anında kapatıp açmak için **`Ctrl + Alt + L`** veya **`Aç/Kapa`** butonunu kullanın.
  - **CPU Sıcaklığı:** Anti-cheat güvenliği ve sıfır bağımlılık için çekirdek (`Ring0`) sürücüsü gömülmez; isteğe bağlı [LibreHardwareMonitor](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/releases) veya [HWiNFO64](https://www.hwinfo.com/download/) (Shared Memory) açabilirsiniz.
  - **`PING`:** `1.1.1.1` (Cloudflare DNS) ICMP gecikmesini ölçer.
  - **İmzasız Setup:** Açık kaynak ücretsiz derleme olduğu için ücretli EV/OV kod imzalama sertifikası içermez; SmartScreen çıkarsa *Ek bilgi → Yine de çalıştır* seçebilirsiniz.
 & Özel Firmware v13

> **Türkçe** | [English (README.en.md)](README.en.md) | [简体中文 (README.zh-CN.md)](README.zh-CN.md)

[![Release](https://img.shields.io/github/v/release/selcukenes0/vgn-x68-hub?color=00D4FF&label=Son%20S%C3%BCr%C3%BCm%C3%BC%20%C4%B0ndir)](https://github.com/selcukenes0/vgn-x68-hub/releases/latest)
[![License: MIT](https://img.shields.io/badge/Lisans-MIT-brightgreen.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-blue.svg)](#kurulum-tek-tık-kurulum)
[![Keyboard](https://img.shields.io/badge/Klavye-VGN%20%C3%97%20Subor%20X68-FF4D92.svg)](#neden-bu-proje-yapıldı)

**VGN X68 (VGN × Subor / 小霸王 X68) mekanik klavyeniz için modern, sorunsuz bir uygulama, sürücü veya VGN Hub alternatifi mi arıyorsunuz?**  
**VGN X68 Hub v4.2 PRO**, doğrudan **VGN X68** klavyesi için geliştirilmiş **%100 ücretsiz, açık kaynaklı ve sıfır bağımlılıklı** yeni nesil kontrol merkezi ve özel firmware paketidir. **İsteyen herkes** hiçbir teknik bilgiye, hesaba veya ek programa ihtiyaç duymadan **herhangi bir Windows 10/11 bilgisayarda** 30 saniyede indirip kurabilir ve özgürce kullanabilir.

---

## Neden Bu Proje Yapıldı?

**VGN X68 (VGN × Subor / 小霸王 X68)**; **1.06 inç 160×96 renkli TFT ekranı**, gasket-mount yapısı, hot-swap PCB'si, tek tuş RGB'si ve Telink `TLSR921x` üç modlu (USB / 2.4GHz / Bluetooth) donanımıyla harika bir %65 mekanik klavyedir (`VID 320F / PID 5055` USB, `PID 5088` 2.4GHz).

Ancak resmi **VGN Hub / ATK Hub** bu modele desteği kesti ve kullanıcılar kısıtlı, bozuk, Çince ağırlıklı eski yazılıma mahkûm kaldı.

**VGN X68 Hub v4.2 PRO**, o kısıtlı eski uygulamanın tamamen yerini alır: klavyenizin 1.06" ekranını **canlı CPU/GPU sıcaklık monitörü, Spotify/Netflix/Prime/YouTube albüm kapaklı medya & ses ekolayzırı, dünya saati, hava durumu, Pomodoro sayacı ve eğlenceli masa süsüne** dönüştürür; aynı zamanda **21 canlı Hub RGB modu (+ Tepkisel Tuş Dalgası Ripple), 21 dahili RGB efekti, Mod 19 tek tuş boyama, çakışmasız `WIN/MAC & WIN:LOCK` durum şeridi ve donanım ayarlarını** gerçek VGN × Subor X68 görseli üzerinden kontrol etmenizi sağlar.

> **Herkes İçin Ücretsiz ve Evrensel:** [MIT Lisansı](LICENSE) altında tamamen ücretsizdir; **VGN X68** sahibi herkes indirip kullanabilir, paylaşabilir veya geliştirebilir. **Marka/model fark etmeksizin tüm Windows 10/11 64-bit masaüstü ve laptoplarda çalışır** (Intel/AMD işlemciler, NVIDIA GeForce / AMD Radeon / Intel Arc & dahili GPU, ASUS/MSI/Gigabyte/Lenovo/Dell/HP/Acer/toplama PC).

---

## Ekran Görüntüleri

### 160 Benzersiz Canlı TFT Ekranı (17 Kategori)
PC'de canlı çizilir ve doğrudan klavye RAM'ine aktarılır (**0 Flash yıpranması — 7/24 kullanım için tamamen güvenli!**). Tüm ekranlarda ayrı **10px çakışmasız `WIN/MAC`, `WIN:ON/WIN:LOCK`, `CAPS`, `USB/2.4G` ve pil % durum şeridi** bulunur.

![160 Benzersiz Canlı TFT Ekranı](docs/all_160_screens.png)

### Birebir VGN × Subor X68 Etkileşimli Sahne, Canlı Toast Bildirimleri ve 10 Komik Ekran
![Gerçek VGN x Subor X68 ve 10 Komik Ekran](docs/showcase_funny_10.png)

---

## Tüm Özellikler (Detaylı)

### 1. 160 Benzersiz Canlı TFT Ekranı (`17 Kategori` — kopyalar temizlendi)
Bir kez kurulumdan sonra bir daha firmware yüklemeden tek tıkla 160 benzersiz ekran arasında geçiş yapın, favori listesi oluşturun, arama yapın veya otomatik slayt açın:
- **`T01–T10` Telemetri & Donanım Pro:** Çift neon CPU/GPU halkası, 4'lü cam sistem kartı, canlı çift grafik, büyük okunaklı sıcaklıklar, 5'li ısı spektrumu, LED bar, SSD/RAM/VRAM, canlı ağ hızı & ping grafiği, sistem sağlığı.
- **`O01–O10` OEM & Marka Kokpitleri:** Lenovo LOQ, VGN X68 Heritage, Razer Chroma, SteelSeries OLED, Minimalist Swiss vb.
- **`G01–G10` Oyun & E-Spor HUD'ları:** F1 Pit, CS2 Taktik, Valorant Spike, MOBA/LoL, RPG, Cyberpunk NC2077, GT Devir Saati, OBS/Yayıncı Mikrofon Uyarısı, Aktif Oyun Kartı, Siber Komuta.
- **`M01–M10` Medya & Ses Görselleştiriciler:** **Spotify, Netflix, Prime Video, Disney+, Twitch, YouTube, Apple Music, VLC** ve tüm Win11 medya oynatıcılarıyla otomatik çalışır ve sağlayıcı/tarayıcı adını doğru gösterir! **Gerçek albüm kapağı** çeker, baskın renge göre ekranı uyarlar ve gerçek **16 bant CoreAudio hoparlör ekolayzırı**, dönen plak, analog çift VU metre, osiloskop ve ses/mikrofon mikseri sunar.
- **`K01–K10` Kombine Kokpitler:** Donanım + Medya + Hava Durumu + Aktif Uygulama + Saat bir arada.
- **`S01–S10` Saat & Takvim:** Neon saat, büyük tarih, Nixie tüp, analog kronograf, 4 şehir dünya saati, çift saat dilimi, retro flip saat, ikili LED saat.
- **`H01–H10` Dünya Geneli Hava Durumu:** API anahtarsız Open-Meteo şehir arama (dünyadaki herhangi bir şehri yazın!), 3 günlük tahmin, şehrin yerel saatine göre 12 saatlik sıcaklık eğrisi, gün doğumu/batımı, rüzgar, basınç ve yağış ihtimali.
- **`P01–P10` Üretkenlik & Geliştirici:** Pomodoro sayacı, turlu kronometre, canlı yazma hızı (WPM) & günlük tuş sayacı, yapışkan not, toplantı mikrofon uyarısı, geri sayım, motivasyon sözü, PC & klavye pili, Caps/Num/TR göstergesi, geliştirici terminali.
- **`R01–R10` Retro, Bilim-Kurgu & Estetik:** Synthwave, Matrix yağmuru, GameBoy, Fallout Pip-Boy, Star Trek LCARS, CRT terminal, Vaporwave, MS-DOS BIOS, Tokyo siber, havai fişek.
- **`E01–E10` Etkileşimli & Yerleşik OSD:** Tuş vuruşunuza tepki veren Bongo Cat, piksel akvaryum, Pong, siber köpek, şömine, Star Wars, ses küresi, canlı tuş matrisi, ısı alevi ve **`E10` Yerleşik OSD**.
- **`F01–F10` 10 Komik Masa Süsü:** Zıplayan DVD logosu, Nyan Cat gökkuşağı, İnce Belli Çay ("ÇAY HAZIR!"), "Sorun Yok :)" ateş köpeği, Disko Kurbağa, Pac-Man, 404 Beyin Bulunamadı mavi ekranı, Sonsuz %99.9 Yükleniyor, Chrome T-Rex Dinozoru, UFO İnek Kaçırma.

### 2. Birebir VGN × Subor X68 Etkileşimli Klavye, RGB & Fn Stüdyosu
- **Gerçek Fiziksel Yerleşim:** Gerçek VGN × Subor X68 ile 1:1 uyumlu (`INS/PGUP` 1. satır, `DEL/PGDN` 2. satır, **1.06" TFT Ekran 3. satırda `ENTER` yanında**, sol yan 3 konumlu mod anahtarı ve 3 canlı durum LED'i).
- **4 Klavye Renk Şeması:** **VGN × Subor (Orijinal Mint/Mor/Pembe/Sarı)**, **Retro Cream**, **Obsidian Dark** ve **Polar White**.
- **21 RGB Efekti + Mod 19 Tek Tuş Boyama:** Klavye görseli üstünde tuşlara tıklayarak/sürükleyerek boyayın — boyarken doğrudan RAM'de canlı önizlenir (`cmd 0x12`, **0 Flash yıpranması**), kaydettiğinizde klavyeye yazılır (`cmd 0x0B`). Normal RGB efektlerine dönünce RAM geçersiz kılma (`cmd 0x13`) otomatik kapatılır.
- **Etkileşimli Fn Katmanı Haritası:** **Fn Katmanını Göster** (`Win / Mac`) anahtarıyla tüm donanım kısayollarını doğrudan tuşların üzerinde görün.
- **Bağımsız Donanım (`Params64`) Kontrolleri:** `WinLock`, `WASD ↔ Ok Tuşları`, `NKRO / 6KRO`, `Win / Mac Modu`, `Debounce` ve gerçek klavye batarya yüzdesi (`cmd 0x1A` — hem USB hem 2.4GHz'de).

### 3. Tak-Çalıştır Evrensel PC Donanım İzleme (Sade & Herkese Uygun)
- **Varsayılan Otomatik Mod:** Karmaşık teknik listeler gizlidir; açılışta herkesin anlayacağı **3 sade durum kartı** (**CPU**, **GPU**, **RAM / Ping / Klavye Pili**) görünür. İsteyenler **"Gelişmiş Liste ▾"** ile tüm sensörleri tek tek seçebilir.
- **Evrensel Destek:** **HWiNFO64**, **LibreHardwareMonitor**, **OpenHardwareMonitor**, **Lenovo BIOS WMI** (yalnızca Lenovo'da otomatik), **ACPI**, **NVIDIA NVML** ve **DXGI + PDH** (harici RTX/Radeon/Arc ekran kartlarını iGPU'ya tercih eder).
- **Yeni Başlayan Rehberi:** Windows çekirdek koruması yüzünden CPU sıcaklığı okunamayan bilgisayarlarda uygulama içinden tek tıkla ücretsiz **LibreHardwareMonitor** veya **HWiNFO64** indirip açmanız yeterlidir — uygulama otomatik algılar.

### 4. 21 Canlı Hub RGB Modu, Durum Şeridi & Canlı Toast Bildirimleri
- **21 Karmaşık Canlı Hub RGB Modu (0 Flash Aşınması):** `cmd 0x12` RAM yayını ile Kuzey Işıkları Pro, Cyberpunk, Volkanik Lav, Stüdyo EQ, Matrix, Buz & Lav, CPU Termal Çekirdek, Ay-Yıldız, Elektrik Fırtınası ve **Tepkisel Tuş Dalgası (Ripple)** — hız, parlaklık ve **Kilit Işığı (`WinLock=Kırmızı`, `Caps=Beyaz`)** destekli.
- **Tüm Ekranlarda Çakışmasız `WIN/MAC & WIN:LOCK` Şeridi:** Alt/üst konumlandırılabilir 10px güvenlik şeridiyle Windows/macOS modu, WinLock durumu, CapsLock ve klavye pil %'sini her zaman tek bakışta görün.
- **Canlı TFT Toast Bildirimleri:** Ses, mikrofon sessiz/canlı, Caps/Num Lock, WinLock, Win/Mac modu, medya geçişi ve şarj/pil değişiminde klavye ekranında şeffaf bildirim kartı (süre ve üst/alt konum ayarlanabilir).
- **Her Özelliğe Özel Aç/Kapa Anahtarı:** **Özellikler & Kısayol** sayfasında her özellik açıklayıcı metniyle açılıp kapatılabilir. **6 gerçek vurgu teması**, anlık **TR / EN / 中文** dil değişimi, global kısayollar (`Ctrl+Alt+←/→/B/N/P/M`) ve `.x68profile` yedekleme/geri yükleme dahildir.

---

## Doğrulanmış VGN × Subor X68 Donanım `Fn` Kısayolları

Orijinal `stock-v0113.bin` firmware tuş haritasından (`f:0x38ED4`) birebir doğrulanmıştır:

### Sol Yan Fiziksel 3 Konumlu Mod Anahtarı
| Anahtar Konumu | Bağlantı Modu |
| :--- | :--- |
| **Üst / BT** | Bluetooth Kablosuz (`Fn + Z / X / C` ile 1 / 2 / 3. cihaz) |
| **Orta / USB** | USB-C Kablolu Mod *(Firmware yüklemek için bu konum gerekir)* |
| **Alt / 2.4G** | 2.4 GHz Düşük Gecikmeli Alıcı (`Fn + V` ile eşleştirme) |

### Klavye Kombinasyonları (`Fn + Tuş`)
| Kombinasyon | Windows Modu | macOS Modu |
| :--- | :--- | :--- |
| `Fn + Esc` | `` ` `` / `~` | `` ` `` / `~` |
| `Fn + 1` .. `Fn + 0`, `-`, `=` | `F1` .. `F12` | `1/2`: Ekran Parlaklığı -/+ · `3`: Mission Control · `4`: Launchpad · `5/6`: F5/F6 · `7/8/9`: Önceki / Oynat-Duraklat / Sonraki · `0/-/+`: Sessiz / Ses - / Ses + |
| `Fn + Backspace` *(3 sn basılı)* | **Fabrika Ayarlarına Sıfırla** | **Fabrika Ayarlarına Sıfırla** |
| `Fn + Z` / `X` / `C` | BT1 / BT2 / BT3 Geçiş *(3 sn: Eşleştir)* | BT1 / BT2 / BT3 Geçiş *(3 sn: Eşleştir)* |
| `Fn + V` *(3 sn basılı)* | **2.4 GHz Alıcı Eşleştir** | **2.4 GHz Alıcı Eşleştir** |
| `Fn + A` / `Fn + S` | **Windows** / **macOS** Moduna Geç | **Windows** / **macOS** Moduna Geç |
| `Fn + W` | **WASD ↔ Ok Tuşları** Değiştir | **WASD ↔ Ok Tuşları** Değiştir |
| `Fn + Win` | **Win Tuşu Kilidi (WinLock)** | **Cmd/Win Kilidi** |
| `Fn + Tab` | **Mod 19 Tek Tuş RGB Kaydet** | **Mod 19 Tek Tuş RGB Kaydet** |
| `Fn + Space` | Etkileşimli **RGB Renk Paleti Seçici** | Etkileşimli **RGB Renk Paleti Seçici** |
| `Fn + Ins` | **21 RGB Efekti** Arasında Geç | **21 RGB Efekti** Arasında Geç |
| `Fn + Del` | **RGB Arka Işığı Aç / Kapat** | **RGB Arka Işığı Aç / Kapat** |
| `Fn + ↑` / `Fn + ↓` | **RGB Parlaklık** Artır (`+`) / Azalt (`-`) | **RGB Parlaklık** Artır (`+`) / Azalt (`-`) |
| `Fn + ←` / `Fn + →` | **RGB Efekt Hızı** Yavaşlat (`-`) / Hızlandır (`+`) | **RGB Efekt Hızı** Yavaşlat (`-`) / Hızlandır (`+`) |
| `Fn + PgUp` / `Fn + PgDn` | Stok: Ekran Değiştir · **v13 Pro: OSD Kilitli** | Stok: Ekran Değiştir · **v13 Pro: OSD Kilitli** |

---

## Özel Firmware v13 Pro (`stock-v0113-TR-v13.bin`) & Brick Koruması

Uygulamanın içinde **4 adet doğrulanmış firmware** gömülüdür (orijinal `stock-v0113.bin` ile tek tıkla fabrika haline dönebilirsiniz):

| Firmware | Telink CRC32 | Özellikler |
| :--- | :--- | :--- |
| **`stock-v0113-TR-v13.bin`** *(Önerilen)* | `0xEE1A21CE` | **RLE16 Turbo (4.7×–24.4× hız)** + **Sadece OSD Kilidi** (bozuk ek sayfalar ve `Fn+PgUp/PgDn` çakışması kaldırılır) + **BT/2.4GHz Saat Koruması** (`PCF8563 VL`) + 12sn TTL + 0 Flash yıpranması |
| `stock-v0113-TR-v12.bin` | `0x4A1F6260` | RLE16 Turbo (stok çoklu sayfa döngüsü açık) |
| `stock-v0113-TR-v11.bin` | `0x848E2B3B` | Ham canlı framebuffer |
| `stock-v0113.bin` *(Orijinal Stok)* | `0x14961BE6` | Hiç değiştirilmemiş resmi VGN v0113 fabrika yazılımı (1-tık geri dönüş) |

### 5 Katmanlı Brick Önleme & Rehberli Yükleyici
1. **Sadece USB Kablolu Mod (`PID 5055 / MI_02`)** — 2.4GHz veya Bluetooth üzerinden yükleme kod seviyesinde engellenmiştir.
2. **5 Aşamalı Ön Doğrulama** — Dosya boyutu (`236.916 B`), reset vektörü (`c.j 0x20000028`), `KNLT` başlığı, VGN X68 `VID 320F / PID 5055` ve Telink CRC32 doğrulanmadan tek paket gönderilmez.
3. **Rehberli Ön Kontrol Penceresi** — Hedef dosyayı, CRC32'yi, değişecek özellikleri gösterir; zaten aynı sürüm yüklüyse uyarır ve 3 güvenlik kutusu onaylanmadan başlamaz.
4. **Özel OTA Kilidi** — ~12 saniyelik yükleme boyunca tüm ekran/RGB/saat trafiği otomatik durdurulur.
5. **BT / 2.4GHz Saat Koruma İpucu:** Kablosuza geçerken saatin saniyesi saniyesine korunması için **USB-C kablosunu çıkarmadan ÖNCE sol yan anahtarı `2.4G` veya `BT` konumuna alın**.

---

## Kurulum (Tek Tık Kurulum)

1. [**Son Sürüm (Releases)**](https://github.com/selcukenes0/vgn-x68-hub/releases/latest) sayfasından **`VGN_X68_Hub_Setup.exe`** dosyasını indirin (Windows 10/11 64-bit).
2. Çalıştırın — `C:\Program Files\VGN X68 Hub\` klasörüne kurulur, PC açılışında sağ alt tepside otomatik başlar (pilde de çalışır).
3. *(Sadece ilk kurulumda)* **Firmware & Ayarlar** sekmesine girin → Klavyeyi USB-C kablo ile bağlayıp sol anahtarı **`USB`** yapın → **`v13 Pro`** seçip 4 adımlı rehberi takip edin (~12 sn).
4. Bitti! Artık hem **USB** hem **2.4GHz Kablosuz** modda **160 benzersiz canlı ekranı** ve **21 canlı Hub RGB modunu** dilediğiniz gibi kullanabilirsiniz.

### Kaynaktan Derleme (Harici Program Gerekmez)
```powershell
git clone https://github.com/selcukenes0/vgn-x68-hub.git
cd vgn-x68-hub
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

---

## Sorumluluk Reddi & Lisans

> Bu proje bağımsız, açık kaynaklı bir topluluk çalışmasıdır; VGN, ATK veya Subor ile resmi bağı yoktur. Firmware v13 Pro RV32 simülatörüyle test edilmiş ve bağımsız güvenlik denetiminden geçirilmiş olsa da özel firmware yükleme sorumluluğu kullanıcıya aittir.

Geliştirici: **Selçuk Enes Emik** — [MIT Lisansı](LICENSE) altında herkesin kullanımına ücretsiz ve açıktır. Beğendiyseniz ⭐ Star vererek diğer VGN X68 kullanıcılarının da bulmasına yardımcı olabilirsiniz!
