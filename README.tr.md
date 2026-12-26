# VGN X68 Hub v4.0 PRO & Özel Firmware v13

> [English (README.md)](README.md) | **Türkçe** | [简体中文 (README.zh-CN.md)](README.zh-CN.md)

**VGN X68 mekanik klavye (Telink TLSR921x, VID `320F` / PID `5055`) için sıfır bağımlılıklı, modern ve açık kaynaklı kontrol merkezi ve özel firmware paketi.**

Eski ve kısıtlı VGN uygulamasının yerine **110 canlı TFT ekranı**, **etkileşimli 68 tuşlu VGN X68 RGB & Fn Katmanı Stüdyosu**, **evrensel PC donanım sensör seçici**, **oyunlara göre otomatik profil değiştirme**, **canlı TFT anlık bildirimleri (Toast)** ve **Firmware v13 Pro** (RLE16 5×–24× hızlanma, Sadece OSD ekran kilidi, BT/2.4GHz saat sıfırlanma koruması) sunar. Tek bir 64-bit Windows uygulamasında **0 harici DLL** ve **0 Flash yıpranması** ile çalışır.

![110 Canlı OSD Ekranı](docs/all_110_screens.png)

---

## Öne Çıkan Özellikler

- **110 Sistematik Canlı TFT Ekranı (`11 Kategori × 10 Ekran`)** — PC'de canlı çizilir ve doğrudan klavye RAM'ine aktarılır (`0 Flash yıpranması`):
  - `T01–T10` Telemetri & Donanım Pro (CPU/GPU halkaları, çift grafik, ısı spektrumu, fan/güç, ağ/ping)
  - `O01–O10` OEM & Marka Kokpitleri (Lenovo LOQ, VGN X68 Heritage, Razer Chroma, SteelSeries, Corsair, Minimalist)
  - `G01–G10` Oyun & E-Spor HUD'ları (F1 Pit, CS2 Taktik, Valorant Spike, MOBA Süre, RPG/Cyberpunk, Yayıncı Mikrofon)
  - `M01–M10` Medya & Ses Görselleştiriciler (Spotify / YouTube / Chrome gerçek albüm kapağı + 16 bant CoreAudio EQ + VU metre)
  - `K01–K10` Kombine Kokpitler (Telemetri + Medya + Hava Durumu + Aktif Uygulama + Saat)
  - `S01–S10` Saat & Takvim Tasarımları (Nixie tüp, Analog kronograf, Dünya saatleri, Flip Clock, İkili LED)
  - `H01–H10` Hava Durumu & Atmosfer (Dünya geneli Open-Meteo şehir arama, 3 günlük tahmin, 12 saatlik eğri, gün doğumu/batımı)
  - `P01–P10` Üretkenlik & Geliştirici (Pomodoro, Kronometre, Canlı WPM, Yapışkan Not, Geri Sayım, Caps/Num/TR, Dev Terminal)
  - `R01–R10` Retro, Bilim-Kurgu & Estetik (Synthwave, Matrix, GameBoy, Pip-Boy, Star Trek LCARS, Vaporwave, MS-DOS)
  - `E01–E10` Etkileşimli & Canlı Animasyon (Bongo Cat, Akvaryum, Pong, Siber Köpek, Şömine, 68 Tuş Isı Haritası, Yerleşik OSD)
  - `F01–F10` **10 Komik & Eğlenceli Masa Süsü** (Zıplayan DVD, Nyan Cat, İnce Belli Çay, "Sorun Yok" Ateş Köpeği, Disko Kurbağa, Pac-Man, 404 BSOD, Sonsuz %99.9 Yükleniyor, Chrome T-Rex, UFO İnek Kaçırma)
- **Etkileşimli 68 Tuşlu VGN X68 RGB & Fn Katmanı Stüdyosu**
  - Fiziksel VGN X68 tuş dizilimine birebir uygun klavye görseli, canlı 21 RGB efekt önizlemesi ve gömülü canlı TFT ekran.
  - **Mod 19 Tek Tuş RGB Boyama:** Fırça ile tuşları tek tek RAM üzerinde anlık boyayın (`cmd 0x12`, Flash yıpranması 0) ve klavyeye kaydedin (`cmd 0x0B`).
  - **Etkileşimli Fn Katmanı Rehberi:** `Fn` ve `Win/Mac` anahtarlarıyla klavyedeki tüm donanım kısayollarını doğrudan tuşların üzerinde görün.
  - **Tam Donanım (`Params64`) Kontrolü:** `WinLock`, `WASD ↔ Ok Tuşları`, `NKRO / 6KRO`, `Win / Mac Modu`, `Debounce`, RGB parlaklık/hız/yön ve gerçek klavye batarya yüzdesi (`cmd 0x1A`).
- **Evrensel PC Sensör Seçici (Her Windows 10/11 Bilgisayarda Çalışır)**
  - Sadece tek bir markaya bağlı değildir! Kullanıcılar **HWiNFO64 Shared Memory (v1/v2)**, **LibreHardwareMonitor**, **OpenHardwareMonitor**, **Lenovo WMI** (yalnızca Lenovo cihazlarda otomatik aktif), **ACPI Termal Bölgeleri**, **NVIDIA NVML v2** ve **DXGI + PDH** (AMD Radeon / Intel Arc / iGPU / NVIDIA) kaynakları arasından dilediğini seçebilir.
- **Canlı TFT Anlık Bildirimler (Toast) & Oyun Profilleri**
  - Ses seviyesi, mikrofon sessize alma, Caps/Num Lock, oyun profili değişimi ve şarj/pil değişiminde klavye ekranında anlık bildirim çıkar.
  - Oyun açıldığında ekranı ve isteğe bağlı RGB efektini otomatik değiştirir (`cs2`, `valorant`, `lol`, `cyberpunk2077`, `witcher3`, `vscode` + kendi oyununuzu ekleme).
- **Her Özelliğe Özel Aç/Kapa Anahtarı ve Detaylı Açıklama:** Uygulama içindeki **Özellikler & Anahtarlar** sekmesinden her fonksiyonun ne yaptığını okuyup tek tıkla açıp kapatabilirsiniz. **TR / EN / 中文** anlık dil değişimi mevcuttur.

![10 Komik Ekran ve 68 Tuşlu VGN X68 Sahnesi](docs/showcase_funny_10.png)

---

## Firmware v13 Pro (`stock-v0113-TR-v13.bin`) & Brick Koruması

Uygulamanın içinde **4 adet doğrulanmış firmware** gömülüdür (tek tıkla orijinal stok sürüme dönülebilir):

| Firmware | Telink CRC32 | Özellikler |
| :--- | :--- | :--- |
| **`stock-v0113-TR-v13.bin`** *(Önerilen)* | `0xEE1A21CE` | **RLE16 Turbo (4.7×–24.4× hızlı)** + **Sadece OSD Kilidi** (bozuk ek ekranları ve `Fn+PgUp/PgDn` çakışmasını kökten kaldırır) + **BT/2.4GHz Saat Sıfırlanma Koruması** (`PCF8563 VL` biti kontrolü) + Türkçe OSD + 12sn TTL |
| `stock-v0113-TR-v12.bin` | `0x4A1F6260` | RLE16 Turbo + Türkçe OSD (çoklu ekran döngüsü açık) |
| `stock-v0113-TR-v11.bin` | `0x848E2B3B` | Ham canlı ekran + Türkçe OSD |
| `stock-v0113.bin` *(Orijinal Stok)* | `0x14961BE6` | Hiç değiştirilmemiş orijinal VGN v0113 fabrika firmware'i |

### Brick Önleme Güvenlik Katmanları
1. **Sadece USB Kablolu Mod (`PID 5055 / MI_02`)** — Kablosuz (2.4GHz/BT) üzerinden yanlışlıkla yükleme yapılması engellenmiştir.
2. **5 Aşamalı Ön Doğrulama** — Tek bir paket bile gönderilmeden önce tam dosya boyutu (`236.916 B`), reset vektörü (`c.j 0x20000028`), `KNLT` başlığı, VGN X68 `VID 320F / PID 5055` ve Telink CRC32 doğrulanır.
3. **Özel OTA Kilidi** — Yükleme sırasında canlı ekran, RGB ve saat akışı otomatik durdurulur.
4. **BT / 2.4GHz Saat Koruma İpucu:** VGN X68'in `PCF8563` saat çipinde ayrı bir saat pili yoktur; ortadaki `USB` anahtarı bataryayı keser. Kablosuza geçerken saatin saniyesi saniyesine korunması için **USB-C kablosunu çıkarmadan ÖNCE anahtarı `2.4G` veya `BT` konumuna alın**. Firmware v13 açılışta saati sıfırlamaz ve uygulama her USB/2.4G bağlantısında saati anında senkronize eder.

---

## Kurulum & Kaynaktan Derleme

### Tek Dosya Kurulum (Önerilen)
1. **`dist/VGN_X68_Hub_Setup.exe`** dosyasını çalıştırın (Windows 10/11 64-bit).
2. `C:\Program Files\VGN X68 Hub\` klasörüne kurulur, PC açılışında sağ alt tepside (yönetici haklarıyla, doğru CPU sıcaklığı için) otomatik başlar.
3. **Firmware & Ayarlar** sekmesine girin → Klavyeyi USB-C kablo ile bağlayın → **`v13 Pro`** yükleyin (~15 saniye).

### Kaynak Koddan Derleme (Harici Program Gerekmez)
```powershell
git clone https://github.com/selcukenes0/vgn-x68-hub.git
cd vgn-x68-hub
.\build.ps1
```

---

## Sorumluluk Reddi & Lisans

> Bu proje bağımsız, açık kaynaklı bir topluluk çalışmasıdır ve VGN / VXE ile resmi bağı yoktur. Firmware v13 RV32 simülatörüyle test edilmiş ve bağımsız güvenlik denetiminden geçirilmiş olsa da özel firmware yükleme sorumluluğu kullanıcıya aittir.

Geliştirici: **Selçuk Enes Emik** — [MIT Lisansı](LICENSE) altında yayınlanmıştır.
