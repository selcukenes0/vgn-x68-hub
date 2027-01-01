# VGN X68 Hub

**VGN X68** (`VGN × Subor / 小霸王 X68`) mekanik klavye için açık kaynak Windows 10/11 kontrol uygulaması ve özel firmware paketi.

> **Türkçe** | [English](README.en.md) | [简体中文](README.zh-CN.md)

[![Son Sürüm](https://img.shields.io/github/v/release/selcukenes0/vgn-x68-hub?color=00D9B5&label=İndir)](https://github.com/selcukenes0/vgn-x68-hub/releases/latest)
[![Platform](https://img.shields.io/badge/Windows-10%2F11%20x64-1A1E26)](https://github.com/selcukenes0/vgn-x68-hub/releases/latest)
[![Lisans](https://img.shields.io/badge/Lisans-MIT-1A1E26)](LICENSE)

Resmi VGN / ATK yazılımı X68 modelini artık düzgün desteklemiyor. Bu uygulama, klavyenin **1.06" 160×96 TFT ekranını**, **RGB aydınlatmasını**, **donanım ayarlarını** ve **firmware güncellemesini** harici DLL veya ek kurulum gerektirmeden tek bir yerden yönetmenizi sağlar.

---

## Ekran Görüntüleri

![VGN X68 Hub v5.0 Genel Bakış](docs/app_dashboard_v5.png)

<p float="left">
  <img src="docs/app_rgb_gallery_v5.png" width="49%" alt="50 Canlı RGB Galerisi" />
  <img src="docs/app_pomodoro_v5.png" width="49%" alt="Pomodoro ve Odak Sekmesi" />
</p>

<details>
<summary>Örnek TFT ekranları görüntüle</summary>

![Örnek TFT Ekranlar](docs/all_160_screens.png)
![X68 Sahne ve Masa Süsü Ekranları](docs/showcase_funny_10.png)

</details>

---

## Özellikler

- **255 TFT ekran (17 kategori × 15):** Donanım sıcaklığı/kullanımı, medya & albüm kapağı (Spotify, YouTube, Netflix, VLC ve tarayıcı algılama), CoreAudio 16 bant ses ekolayzırı, saat/takvim, Open-Meteo hava durumu, Lenovo LOQ/marka temaları, retro ve eğlence ekranları. Tüm ekranlar doğrudan RAM'e yazılır (`0` flash aşınması).
- **50 canlı Hub RGB modu (`cmd 0x12`):** 3 sütunlu görsel galeriden seçilebilir. Hız, parlaklık, **kilit ışığı** (WinLock aktifken kırmızı nabız) ve `Ctrl+Alt+L` ile anında kapatma/açma destekli.
- **Dahili RGB ve donanım ayarları:** 21 dahili efekt, Mod 19 tek tuş boyama, `WinLock`, `WASD ↔ Ok tuşları`, `NKRO/6KRO`, `Win/Mac` modu, debounce ve pil yüzdesi (`cmd 0x1A`). Fiziksel tuşla yapılan değişiklikler uygulamayla çift yönlü senkronize edilir.
- **Çakışmasız durum şeridi ve bildirimler:** Ekranlarda `WIN/MAC`, `WIN:LOCK`, `CAPS`, `USB/2.4G` ve pil % ayrı bir şeritte görünür. Ses, mikrofon, kilit ve medya değişimlerinde ekrana kısa toast bildirimi çıkar.
- **Pomodoro & Odak sekmesi:** `15/3`, `25/5`, `50/10`, `90/20` hazır modları, günlük hedef sayacı, 20-20-20 göz molası hatırlatıcı, kalıcı görev listesi ve sistem tepsisi kısayolları.
- **Yatay arayüz ve çoklu dil:** Wootility/Linear düzeninden esinlenen sade koyu arayüz (`#0E1013` / `#00D9B5`), Windows 11 `Segoe UI Variable Text`, anlık **TR / EN / 中文** dil değişimi.

---

## Kurulum

1. [Releases](https://github.com/selcukenes0/vgn-x68-hub/releases/latest) sayfasından **`VGN_X68_Hub_Setup.exe`** dosyasını indirin (veya taşınabilir kullanım için **`VGN_X68_Hub.exe`**).
2. Kurulumu çalıştırın (`C:\Program Files\VGN X68 Hub\` altına kurulur, istenirse açılışta tepside başlar).
3. İlk kez canlı ekran kullanacaksanız **Ayarlar → Firmware** bölümünden klavye **`USB`** kablosuyla bağlıyken **`v13`** sürümünü yükleyin (~12 sn). Daha önce `v13` kuruluysa tekrar yüklemeniz gerekmez.

> Windows SmartScreen *"Bilinmeyen yayıncı"* uyarısı gösterirse **Ek bilgi → Yine de çalıştır** seçeneğini kullanabilirsiniz.

---

## Kısayollar

### Global Uygulama Kısayolları
| Kısayol | İşlev |
| :--- | :--- |
| `Ctrl + Alt + L` | Canlı Hub RGB Aç / Kapat |
| `Ctrl + Alt + P` | Pomodoro Başlat / Duraklat |
| `Ctrl + Alt + Shift + P` | P01 Pomodoro ekranına geç / dön |
| `Ctrl + Alt + Shift + S / A / R` | Faz atla / +5 dk / Sıfırla |
| `Ctrl + Alt + ← / →` | Önceki / Sonraki ekran |
| `Ctrl + Alt + B` | Ekranı karart |
| `Ctrl + Alt + N` | Yerleşik OSD'ye dön |
| `Ctrl + Alt + M` | Mikrofon sessize al / aç |

### Doğrulanmış Klavye `Fn` Kısayolları (`stock-v0113`)
| Tuş | Windows | macOS |
| :--- | :--- | :--- |
| `Fn + 1..0, -, =` | `F1..F12` | Parlaklık, Mission Control, Medya, Ses |
| `Fn + A` / `Fn + S` | Windows / macOS modu | Windows / macOS modu |
| `Fn + W` | `WASD ↔ Ok` | `WASD ↔ Ok` |
| `Fn + Win` | WinLock | Cmd/Win kilidi |
| `Fn + Z / X / C` | BT1 / BT2 / BT3 *(3 sn: eşleştir)* | BT1 / BT2 / BT3 *(3 sn: eşleştir)* |
| `Fn + V` *(3 sn)* | 2.4GHz eşleştirme | 2.4GHz eşleştirme |
| `Fn + Ins / Space / Tab` | Efekt değiştir / Renk / Mod 19 kaydet | Efekt değiştir / Renk / Mod 19 kaydet |
| `Fn + ↑ / ↓` | RGB parlaklık | RGB parlaklık |
| `Fn + ← / →` | RGB hız | RGB hız |
| `Fn + Del` | Dahili RGB aç/kapat | Dahili RGB aç/kapat |
| `Fn + Backspace` *(3 sn)* | Fabrika ayarlarına sıfırla | Fabrika ayarlarına sıfırla |

---

## Firmware (`v13`)

Uygulama içinde 4 doğrulanmış firmware gömülüdür. İstediğiniz zaman orijinal `stock-v0113.bin` sürümüne dönebilirsiniz.

| Dosya | Telink CRC32 | Not |
| :--- | :--- | :--- |
| **`stock-v0113-TR-v13.bin`** | `0xEE1A21CE` | RLE16 hızlı aktarım, OSD kilidi, BT/2.4G saat koruma (`PCF8563 VL`) |
| `stock-v0113-TR-v12.bin` | `0x4A1F6260` | RLE16 hızlı aktarım (stok çoklu sayfa açık) |
| `stock-v0113-TR-v11.bin` | `0x848E2B3B` | Ham canlı framebuffer |
| `stock-v0113.bin` | `0x14961BE6` | Orijinal fabrika yazılımı |

Yükleme yalnızca **USB kablolu modda** (`PID 5055 / MI_02`) çalışır; boyut, reset vektörü, başlık ve CRC32 doğrulanmadan veri gönderilmez. Kablosuza geçerken saatin sıfırlanmaması için USB kablosunu çıkarmadan **önce** sol anahtarı `2.4G` veya `BT` konumuna alın.

---

## Bilinen Notlar

- **`Fn + Del`:** `v13` firmware'de `Fn + Del` basışı `Params64` verisine yansımadığı için **Canlı Hub RGB** açıkken yazılım bunu algılayamaz. Anında kapatıp açmak için **`Ctrl + Alt + L`** veya arayüzdeki **Aç/Kapa** butonunu kullanın.
- **CPU Sıcaklığı:** Anti-cheat güvenliği ve sıfır bağımlılık için çekirdek (`Ring0`) sürücüsü gömülü değildir. CPU paket sıcaklığını görmek isterseniz [LibreHardwareMonitor](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/releases) veya [HWiNFO64](https://www.hwinfo.com/download/) (Shared Memory açık) çalıştırabilirsiniz; uygulama otomatik algılar.
- **`PING` değeri:** `1.1.1.1` (Cloudflare DNS) ICMP gecikmesini ölçer.
- **İmzasız kurulum dosyası:** Açık kaynak ücretsiz derleme olduğu için ücretli kod imzalama sertifikası içermez.

---

## Kaynaktan Derleme

Visual Studio veya NuGet gerekmez; Windows 10/11 içindeki `csc.exe` yeterlidir:

```powershell
git clone https://github.com/selcukenes0/vgn-x68-hub.git
cd vgn-x68-hub
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

Çıktılar: `dist\VGN_X68_Hub.exe` ve `dist\VGN_X68_Hub_Setup.exe`.

---

## Lisans

Bağımsız bir topluluk projesidir; VGN, ATK veya Subor ile resmi bağı yoktur. Firmware yükleme sorumluluğu kullanıcıya aittir.

[MIT Lisansı](LICENSE) — ücretsizdir, değiştirilebilir ve paylaşılabilir. Geliştirici: **Selçuk Enes Emik**.
