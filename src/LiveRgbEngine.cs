using System;

namespace VgnX68Hub {
    // ==================== ADVANCED MULTI-LAYER LIVE RGB ENGINE (50 COMPLEX MODES • CMD 0x12 • 0 FLASH WEAR) ====================
    public static class LiveRgbEngine {
        public static readonly string[] ModeNames = {
            "Kapalı (Klavyenin Kendi RGB'si)",
            "1  • [YENİ] Kuzey Işıkları Pro (Aurora)",
            "2  • [YENİ] Siber Şehir (Cyberpunk + Yıldırım)",
            "3  • [YENİ] Volkanik Lav & Kıvılcımlar",
            "4  • [YENİ] Stüdyo Spektrum EQ (Peak Cap)",
            "5  • [YENİ] Yazma Hızı Spektrumu (Canlı WPM)",
            "6  • [YENİ] Dijital Matrix Yağmuru",
            "7  • [YENİ] Miami Synthwave 84",
            "8  • [YENİ] Buz & Lav Çarpışması",
            "9  • [YENİ] CPU Termal Çekirdek (Canlı Isı)",
            "10 • [YENİ] Kızıl & Beyaz İpek Dalga",
            "11 • [YENİ] Süpernova Spiral Gökkuşağı",
            "12 • [YENİ] Elektrik Fırtınası (Şimşek)",
            "13 • [YENİ] Okyanus Biyolüminesans",
            "14 • [YENİ] Kızıl Sakura Rüzgârı",
            "15 • [YENİ] Kozmik Galaksi (Nebula)",
            "16 • [YENİ] Siren / Acil Çakar",
            "17 • [YENİ] Çift Prizma Nefes",
            "18 • [YENİ] Neon Şeker Elmasları",
            "19 • [YENİ] Kızgın Demir (Körük Çelik)",
            "20 • [YENİ] Gece Radarı (360° Sonar)",
            "21 • [YENİ] ★ Tepkisel Tuş Dalgası (Ripple)",
            "22 • [YENİ] Plazma Enerji Küresi",
            "23 • [YENİ] Zümrüt & Altın Lüks Dalga",
            "24 • [YENİ] Çift Lazer Tarama (Kesişen)",
            "25 • [YENİ] Tropikal Gün Batımı",
            "26 • [YENİ] Kutup Buzulu (Kristal)",
            "27 • [YENİ] Retro Ateş (8-Bit Alev)",
            "28 • [YENİ] Biyonik Nabız (Kalp Atışı)",
            "29 • [YENİ] Gökkuşağı Şerit Dalga (Ultra)",
            "30 • [YENİ] Yıldız Yağmuru (Meteor)",
            "31 • [YENİ] Neon Tokyo Yağmuru",
            "32 • [YENİ] Altın Şafak (Güneş Doğuşu)",
            "33 • [YENİ] Mor Şimşek Fırtınası",
            "34 • [YENİ] Turkuaz Dalga Havuzu",
            "35 • [YENİ] Lava Lambası (Neon Turuncu)",
            "36 • [YENİ] RGB Dalga Çarpışması (Merkez)",
            "37 • [YENİ] Pembe & Mavi Pamuk Şeker",
            "38 • [YENİ] Elektrik Yeşil Lazer",
            "39 • [YENİ] Galaktik Kırmızı Dev",
            "40 • [YENİ] Buzul Prizması (Çift Ton)",
            "41 • [YENİ] Gökkuşağı Nefes (Tam Doygun)",
            "42 • [YENİ] Hipnoz Spirali (Neon)",
            "43 • [YENİ] Şehir Işıkları (Gece Bokeh)",
            "44 • [YENİ] Kanlı Ay Tutulması",
            "45 • [YENİ] Asit Limon & Cyan",
            "46 • [YENİ] Retro Arcade (Pac-Neon)",
            "47 • [YENİ] Şampanya Köpükleri (Altın)",
            "48 • [YENİ] Siber Matris (Mavi-Mor)",
            "49 • [YENİ] Süper İyon Kalkanı",
            "50 • [YENİ] Ultra Spektrum Tufanı"
        };

        // Host-side Reactive Ripple ring buffer (up to 6 simultaneous overlapping ripples — zero hooks!)
        struct RippleWave { public double X, Y, Age, Hue; }
        static readonly RippleWave[] _ripples = new RippleWave[6];
        static int _rippleHead = 0;
        static double _rippleHueCycle = 185.0;

        public static void TriggerKeyRipple(int vkCode) {
            int keyIdx = MapVkToKeyIndex(vkCode);
            if (keyIdx < 0 || keyIdx >= 68) keyIdx = 61; // Fallback to Spacebar center
            var k = VgnX68Layout.Keys[keyIdx];
            _ripples[_rippleHead] = new RippleWave {
                X = k.X + k.W * 0.5,
                Y = k.Y,
                Age = 0.0,
                Hue = _rippleHueCycle
            };
            _rippleHead = (_rippleHead + 1) % _ripples.Length;
            _rippleHueCycle = (_rippleHueCycle + 42.0) % 360.0;
        }

        static int MapVkToKeyIndex(int vk) {
            switch (vk) {
                case 0x1B: return 0;  // ESC
                case 0x31: return 1;  case 0x32: return 2;  case 0x33: return 3;  case 0x34: return 4;
                case 0x35: return 5;  case 0x36: return 6;  case 0x37: return 7;  case 0x38: return 8;
                case 0x39: return 9;  case 0x30: return 10; case 0xBD: return 11; case 0xBB: return 12;
                case 0x08: return 13; // Backspace
                case 0x09: return 14; // Tab
                case 0x51: return 15; case 0x57: return 16; case 0x45: return 17; case 0x52: return 18;
                case 0x54: return 19; case 0x59: return 20; case 0x55: return 21; case 0x49: return 22;
                case 0x4F: return 23; case 0x50: return 24; case 0xDB: return 25; case 0xDD: return 26;
                case 0xDC: return 27; // Backslash
                case 0x2D: return 28; case 0x21: return 29; // INS / PGUP
                case 0x41: return 31; case 0x53: return 32; case 0x44: return 33; case 0x46: return 34;
                case 0x47: return 35; case 0x48: return 36; case 0x4A: return 37; case 0x4B: return 38;
                case 0x4C: return 39; case 0xBA: return 40; case 0xDE: return 41; case 0x0D: return 42;
                case 0x2E: return 43; case 0x22: return 44; // DEL / PGDN
                case 0x5A: return 46; case 0x58: return 47; case 0x43: return 48; case 0x56: return 49;
                case 0x42: return 50; case 0x4E: return 51; case 0x4D: return 52; case 0xBC: return 53;
                case 0xBE: return 54; case 0xBF: return 55;
                case 0x26: return 57; // Up
                case 0x20: return 61; // Space
                case 0x25: return 65; case 0x28: return 66; case 0x27: return 67; // Arrows
                default: return -1;
            }
        }

        // Per-column state for Matrix Rain, sparks, and peak caps (zero GC alloc per frame!)
        static readonly double[] _dropPos = new double[18];
        static readonly double[] _dropSpd = new double[18];
        static readonly double[] _peakEq = new double[16];
        static readonly float[] _sparkAge = new float[68];
        static readonly uint[] _sparkCol = new uint[68];
        static readonly Random _rng = new Random(6842);
        static bool _init = false;
        static double _lastBoltT = -10;
        static int _boltCol = 8;

        static void EnsureInit() {
            if (_init) return;
            _init = true;
            for (int i = 0; i < _dropPos.Length; i++) {
                _dropPos[i] = _rng.NextDouble() * 2.2;
                _dropSpd[i] = 0.75 + _rng.NextDouble() * 1.15;
            }
        }

        static double Clamp01(double v) { return v < 0 ? 0 : (v > 1 ? 1 : v); }

        // Gamma-boosted vivid HSV->RGB so LEDs pop with rich contrast and never look washed-out or dim
        static uint Hsv(double h, double s, double v) {
            h = ((h % 360.0) + 360.0) % 360.0;
            s = Clamp01(s);
            v = Clamp01(v);
            double c = v * s, x = c * (1.0 - Math.Abs((h / 60.0) % 2.0 - 1.0)), m = v - c;
            double r = 0, g = 0, b = 0;
            if (h < 60) { r = c; g = x; }
            else if (h < 120) { r = x; g = c; }
            else if (h < 180) { g = c; b = x; }
            else if (h < 240) { x = c * (1.0 - Math.Abs((h / 60.0) % 2.0 - 1.0)); g = x; b = c; }
            else if (h < 300) { r = x; b = c; }
            else { r = c; b = x; }
            return Pack((int)((r + m) * 255.0), (int)((g + m) * 255.0), (int)((b + m) * 255.0));
        }

        static uint Pack(int r, int g, int b) {
            byte ri = (byte)(r < 0 ? 0 : (r > 255 ? 255 : r));
            byte gi = (byte)(g < 0 ? 0 : (g > 255 ? 255 : g));
            byte bi = (byte)(b < 0 ? 0 : (b > 255 ? 255 : b));
            return (uint)((ri << 16) | (gi << 8) | bi);
        }

        static uint Rgb(int r, int g, int b, double br) {
            return Pack((int)(r * br), (int)(g * br), (int)(b * br));
        }

        static uint Lerp(int r1, int g1, int b1, int r2, int g2, int b2, double t, double br) {
            t = Clamp01(t);
            return Rgb((int)(r1 + (r2 - r1) * t), (int)(g1 + (g2 - g1) * t), (int)(b1 + (b2 - b1) * t), br);
        }

        static uint AddColor(uint a, uint b) {
            int r = Math.Min(255, (int)((a >> 16) & 0xFF) + (int)((b >> 16) & 0xFF));
            int g = Math.Min(255, (int)((a >> 8) & 0xFF) + (int)((b >> 8) & 0xFF));
            int bl = Math.Min(255, (int)(a & 0xFF) + (int)(b & 0xFF));
            return (uint)((r << 16) | (g << 8) | bl);
        }

        public static void RenderFrame(
            int mode, double t, double brightness, bool statusOverlay,
            bool winLockOn, bool capsLockOn, int cpuTemp, int wpm,
            float[] audioBands, uint[] out68) {

            if (out68 == null || out68.Length < 68) return;
            EnsureInit();
            double br = Math.Max(0.25, Math.Min(1.0, brightness));

            // Advance active key ripples
            if (mode == 21) {
                for (int r = 0; r < _ripples.Length; r++) {
                    if (_ripples[r].Age < 2.2) _ripples[r].Age += 0.085;
                }
            }

            // Advance subtle per-column rain drops & sparks
            if (mode == 6) {
                for (int c = 0; c < _dropPos.Length; c++) {
                    _dropPos[c] += 0.095 * _dropSpd[c];
                    if (_dropPos[c] > 2.2) { _dropPos[c] = -_rng.NextDouble() * 0.4; _dropSpd[c] = 0.7 + _rng.NextDouble() * 1.2; }
                }
            }
            if (mode == 4 && audioBands != null) {
                for (int b = 0; b < 16 && b < audioBands.Length; b++) {
                    if (audioBands[b] > _peakEq[b]) _peakEq[b] = audioBands[b];
                    else _peakEq[b] = Math.Max(0, _peakEq[b] - 0.032);
                }
            }
            if (mode == 12 && (t - _lastBoltT) > 0.95 + _rng.NextDouble() * 1.1) {
                _lastBoltT = t;
                _boltCol = _rng.Next(1, 16);
            }
            // Occasional glowing sparks for lava / nebula / candy
            for (int i = 0; i < 68; i++) if (_sparkAge[i] > 0) _sparkAge[i] = Math.Max(0f, _sparkAge[i] - 0.09f);
            if ((mode == 3 || mode == 15 || mode == 18 || mode == 1) && _rng.NextDouble() < 0.35) {
                int idx = _rng.Next(68);
                _sparkAge[idx] = 1.0f;
                _sparkCol[idx] = mode == 3 ? 0xFFEE88u : mode == 15 ? 0xFFFFFFu : mode == 1 ? 0xCCFFFFu : 0xFFFFFFu;
            }

            for (int i = 0; i < 68; i++) {
                var k = VgnX68Layout.Keys[i];
                double nx = k.X / 17.25;     // 0..1
                double ny = k.Y / 4.0;       // 0..1
                double dx = (nx - 0.5) * 2.0; // -1..1
                double dy = (ny - 0.5) * 2.0; // -1..1
                double dist = Math.Sqrt(dx * dx + dy * dy);
                double ang = Math.Atan2(dy, dx); // -PI..PI
                uint col = 0xFFFFFFu;

                switch (mode) {
                    case 1: { // Kuzey Işıkları Pro (3-ribbon emerald / electric cyan / deep violet contrast)
                        double r1 = 0.5 + 0.5 * Math.Sin(nx * 5.2 - t * 1.6 + Math.Sin(ny * 3.0 + t * 0.8));
                        double r2 = 0.5 + 0.5 * Math.Cos(nx * 4.5 + ny * 3.6 - t * 1.3);
                        double mix = r1 * 0.55 + r2 * 0.45;
                        if (mix < 0.36) col = Lerp(140, 20, 255, 0, 145, 255, mix / 0.36, br);
                        else if (mix < 0.72) col = Lerp(0, 145, 255, 0, 255, 165, (mix - 0.36) / 0.36, br);
                        else col = Lerp(0, 255, 165, 255, 65, 220, (mix - 0.72) / 0.28, br);
                        if (_sparkAge[i] > 0.25f) col = AddColor(col, Rgb(140, 210, 220, _sparkAge[i] * br));
                        break;
                    }
                    case 2: { // Siber Şehir (pure HSV magenta <-> cyan, ZERO muddy gray midpoint + yellow laser!)
                        double scan = (nx * 0.85 + ny * 0.2 - t * 0.55) % 1.0;
                        if (scan < 0) scan += 1.0;
                        if (scan < 0.14) col = Rgb(255, 228, 12, br);
                        else {
                            double w = 0.5 + 0.5 * Math.Sin(nx * 6.0 - ny * 2.5 - t * 2.4);
                            double hue = 325.0 - w * 135.0; // Vivid Neon Pink -> Violet -> Electric Cyan!
                            col = Hsv(hue, 1.0, 0.96 * br);
                        }
                        break;
                    }
                    case 3: { // Volkanik Lav & Kıvılcımlar (multi-octave magma + embers)
                        double m1 = Math.Sin(nx * 6.0 + t * 1.3) * Math.Cos(ny * 4.5 - t * 1.1);
                        double m2 = Math.Sin((nx + ny) * 8.0 - t * 2.1) * 0.45;
                        double w = Clamp01(0.5 + 0.45 * (m1 + m2));
                        if (w < 0.35) col = Lerp(65, 4, 4, 215, 25, 5, w / 0.35, br);
                        else if (w < 0.72) col = Lerp(215, 25, 5, 255, 125, 0, (w - 0.35) / 0.37, br);
                        else col = Lerp(255, 125, 0, 255, 235, 60, (w - 0.72) / 0.28, br);
                        if (_sparkAge[i] > 0) col = AddColor(col, Rgb(255, 200, 70, _sparkAge[i] * br));
                        break;
                    }
                    case 4: { // Stüdyo Spektrum EQ (tight crisp peak cap + CoreAudio)
                        int band = Math.Max(0, Math.Min(15, (int)(nx * 15.99)));
                        float amp = (audioBands != null && band < audioBands.Length) ? audioBands[band] : 0f;
                        double pk = _peakEq[band];
                        double rowH = 1.0 - ny; // bottom=0, top=1
                        if (Math.Abs(rowH - pk) < 0.09 && pk > 0.14) col = Rgb(255, 255, 255, br);
                        else if (rowH <= amp * 1.18) {
                            double hue = 205.0 - rowH * 200.0; // Blue -> Cyan -> Green -> Orange -> Red
                            col = Hsv(hue, 1.0, br);
                        } else {
                            col = Lerp(14, 18, 56, 46, 14, 82, nx, 0.78 * br);
                        }
                        break;
                    }
                    case 5: { // Akıcı Yazma Ateşi (vivid multi-hue wave across keyboard driven by WPM!)
                        double nW = Clamp01(wpm / 95.0);
                        double wave = 0.5 + 0.5 * Math.Sin(dist * 5.2 - t * (2.4 + nW * 5.0));
                        double hue = 220.0 - nW * 120.0 + nx * 135.0 + wave * 45.0;
                        col = Hsv(hue, 1.0, (0.62 + 0.38 * wave) * br);
                        break;
                    }
                    case 6: { // Dijital Matrix Yağmuru (vivid emerald floor + crisp white droplet heads)
                        int ci = Math.Max(0, Math.Min(17, (int)Math.Round(k.X)));
                        double d = _dropPos[ci] - ny;
                        if (d >= 0 && d < 0.24) col = Rgb(215, 255, 225, br);
                        else if (d >= 0.24 && d < 1.05) col = Rgb(0, 255, 82, (1.0 - (d - 0.24) / 0.81) * br);
                        else col = Rgb(0, 72, 28, br);
                        break;
                    }
                    case 7: { // Miami Synthwave 84 (sunset disc + pink grid + violet bottom)
                        double sunD = Math.Sqrt((nx - 0.5) * (nx - 0.5) * 4.0 + (ny - 0.25) * (ny - 0.25));
                        if (sunD < 0.26) col = Lerp(255, 238, 60, 255, 95, 20, sunD / 0.26, br);
                        else if (ny < 0.55) col = Lerp(255, 55, 165, 95, 20, 175, ny / 0.55, br);
                        else {
                            double grid = 0.5 + 0.5 * Math.Sin(nx * 14.0 - t * 2.5);
                            col = Lerp(65, 12, 130, 0, 225, 255, grid > 0.78 ? 1.0 : 0.15, br);
                        }
                        break;
                    }
                    case 8: { // Buz & Lav Çarpışması (crackling white-hot seam)
                        double seam = 0.5 + 0.15 * Math.Sin(t * 1.4 + dy * 2.0);
                        double dSeam = nx - seam;
                        if (Math.Abs(dSeam) < 0.055) col = Rgb(255, 250, 230, br); // White-hot clash!
                        else if (dSeam < 0) col = Lerp(0, 95, 255, 0, 240, 255, 0.5 + 0.5 * Math.Sin(nx * 8.0 + t * 2.2), br);
                        else col = Lerp(220, 18, 8, 255, 155, 0, 0.5 + 0.5 * Math.Cos(nx * 8.0 - t * 2.4), br);
                        break;
                    }
                    case 9: { // CPU Termal Çekirdek (dramatic glowing core + radiating thermal halo!)
                        double tn = Clamp01((cpuTemp - 35.0) / 50.0);
                        double coreHue = 200.0 - tn * 200.0; // Ice Blue -> Emerald -> Amber -> Red
                        double edgeHue = coreHue + 65.0;
                        double ring = Clamp01(1.0 - dist * 0.85 + 0.25 * Math.Sin(dist * 7.0 - t * (2.0 + tn * 4.0)));
                        double hue = edgeHue + (coreHue - edgeHue) * ring;
                        double sat = ring > 0.88 ? 0.35 : 1.0; // Bright glowing center core!
                        col = Hsv(hue, sat, (0.48 + 0.52 * ring) * br);
                        break;
                    }
                    case 10: { // Kızıl & Beyaz İpek Dalga (sleek flowing crimson + crisp white silk ribbon!)
                        double wave = 0.5 + 0.5 * Math.Sin((nx * 1.15 - ny * 0.45) * 6.8 - t * 2.2);
                        if (wave > 0.82) col = Rgb(255, 255, 255, br);
                        else if (wave > 0.48) col = Lerp(235, 16, 28, 255, 130, 145, (wave - 0.48) / 0.34, br);
                        else col = Lerp(125, 4, 12, 235, 16, 28, wave / 0.48, br);
                        break;
                    }
                    case 11: { // Süpernova Spiral Gökkuşağı
                        double hue = (ang * 180.0 / Math.PI) * 1.0 + dist * 165.0 - t * 145.0;
                        double core = dist < 0.28 ? 0.25 : 0.0;
                        col = Hsv(hue, Math.Max(0.25, 1.0 - core), br);
                        break;
                    }
                    case 12: { // Elektrik Fırtınası (vivid electric indigo-cyan sky + crackling white bolt!)
                        double age = t - _lastBoltT;
                        if (age >= 0 && age < 0.28 && Math.Abs(k.X - _boltCol + Math.Sin(k.Y * 2.1) * 0.8) < 1.25) {
                            double flash = 1.0 - age / 0.28;
                            col = Lerp(0, 215, 255, 255, 255, 255, flash, br);
                        } else {
                            double cl = 0.5 + 0.5 * Math.Sin(nx * 5.0 + t * 0.9) * Math.Cos(ny * 3.0 - t * 0.7);
                            col = Hsv(228.0 - cl * 38.0, 1.0, (0.58 + 0.34 * cl) * br);
                        }
                        break;
                    }
                    case 13: { // Okyanus Biyolüminesans (vivid electric cyan / aqua / emerald currents!)
                        double w1 = 0.5 + 0.5 * Math.Sin(nx * 6.5 - t * 1.9 + Math.Cos(ny * 4.5 + t * 1.1));
                        double w2 = 0.5 + 0.5 * Math.Sin(nx * 9.5 - ny * 3.0 + t * 2.4);
                        if (w1 > 0.80 || (ny < 0.28 && w2 > 0.62)) col = Rgb(185, 255, 255, br); // Bright seafoam!
                        else if (w1 > 0.45) col = Lerp(0, 145, 255, 0, 255, 200, (w1 - 0.45) / 0.35, br);
                        else col = Lerp(0, 48, 175, 0, 145, 255, w1 / 0.45, br);
                        break;
                    }
                    case 14: { // Kızıl Sakura Rüzgârı (vibrant magenta-violet twilight + bright pink/white petals!)
                        double drift = 0.5 + 0.5 * Math.Sin((nx * 1.3 + ny * 0.55) * 7.0 - t * 2.0);
                        if (drift > 0.82) col = Rgb(255, 240, 248, br);
                        else if (drift > 0.48) col = Lerp(255, 55, 165, 255, 165, 215, (drift - 0.48) / 0.34, br);
                        else col = Lerp(120, 20, 155, 255, 55, 165, drift / 0.48, br);
                        break;
                    }
                    case 15: { // Kozmik Galaksi (swirling high-contrast magenta / cyan / indigo nebula + bright stars!)
                        double n1 = 0.5 + 0.5 * Math.Sin(nx * 4.8 + t * 1.0 + Math.Cos(ny * 4.0 - t * 0.8));
                        double n2 = 0.5 + 0.5 * Math.Cos(dist * 6.0 - t * 1.6);
                        if (n1 > 0.72) col = Lerp(255, 35, 195, 0, 238, 255, (n1 - 0.72) / 0.28, br);
                        else if (n1 > 0.38) col = Lerp(105, 18, 215, 255, 35, 195, (n1 - 0.38) / 0.34, br);
                        else col = Lerp(28, 12, 135, 105, 18, 215, n1 / 0.38, br);
                        if (_sparkAge[i] > 0.15f) col = AddColor(col, Rgb(255, 250, 220, _sparkAge[i] * br));
                        else if (n2 > 0.90) col = Rgb(245, 250, 255, br);
                        break;
                    }
                    case 16: { // Siren / Acil Çakar (richer crimson off-state glow)
                        bool phase = ((int)(t * 4.2) % 2) == 0;
                        bool strobe = Math.Sin(t * 26.0) > 0.0;
                        if (Math.Abs(dx) < 0.14 && strobe) col = Rgb(255, 255, 255, br);
                        else if (dx < 0) col = phase ? Rgb(255, 18, 18, br) : Rgb(88, 6, 16, br);
                        else col = !phase ? Rgb(22, 105, 255, br) : Rgb(12, 22, 82, br);
                        break;
                    }
                    case 17: { // Çift Prizma Nefes (vivid contrasting dual-prism left/right!)
                        double hue = dx < 0 ? (290.0 + t * 55.0 + dist * 95.0) : (120.0 - t * 55.0 + dist * 95.0);
                        double pulse = 0.72 + 0.28 * Math.Sin(t * 2.4 + dist * 3.0);
                        col = Hsv(hue, 1.0, pulse * br);
                        break;
                    }
                    case 18: { // Neon Şeker Elmasları
                        double dia = Math.Abs(Math.Sin((nx * 4.5 - t * 0.8) * Math.PI)) + Math.Abs(Math.Sin((ny * 2.2 + t * 0.6) * Math.PI));
                        double mix = Clamp01(dia * 0.55);
                        if (mix < 0.5) col = Lerp(255, 70, 190, 165, 95, 255, mix * 2.0, br);
                        else col = Lerp(165, 95, 255, 0, 228, 255, (mix - 0.5) * 2.0, br);
                        if (_sparkAge[i] > 0.3f) col = AddColor(col, Rgb(160, 160, 180, _sparkAge[i] * br));
                        break;
                    }
                    case 19: { // Kızgın Demir (brighter glowing forged steel)
                        double core = Clamp01(1.0 - Math.Abs(dy) * 0.55 - dist * 0.28 + 0.22 * Math.Sin(t * 2.5));
                        if (core > 0.70) col = Lerp(255, 200, 35, 255, 250, 165, (core - 0.70) / 0.30, br);
                        else if (core > 0.35) col = Lerp(235, 50, 6, 255, 200, 35, (core - 0.35) / 0.35, br);
                        else col = Lerp(95, 14, 6, 235, 50, 6, core / 0.35, br);
                        break;
                    }
                    case 20: { // 20: Gece Radarı (vivid emerald floor + bright white-mint rotating beam!)
                        double beamAng = (t * 2.2) % (Math.PI * 2.0) - Math.PI;
                        double diff = ang - beamAng;
                        while (diff > Math.PI) diff -= Math.PI * 2.0;
                        while (diff < -Math.PI) diff += Math.PI * 2.0;
                        if (diff > -0.40 && diff < 0.16) col = Rgb(185, 255, 215, br);
                        else if (diff >= -1.85 && diff <= -0.40) col = Rgb(0, 250, 95, (1.0 - (-0.40 - diff) / 1.45) * br);
                        else col = Rgb(0, 108, 42, br);
                        break;
                    }
                    case 21: { // 21: Tepkisel Tuş Dalgası (100% saturated neon multi-ripple!)
                        double baseWave = 0.5 + 0.5 * Math.Sin(nx * 4.5 + t * 0.9);
                        col = Hsv(255.0 - baseWave * 45.0, 1.0, (0.38 + 0.18 * baseWave) * br);
                        for (int r = 0; r < _ripples.Length; r++) {
                            double age = _ripples[r].Age;
                            if (age >= 1.65) continue;
                            double radius = age * 11.5;
                            double rx = (k.X + k.W * 0.5) - _ripples[r].X;
                            double ry = (k.Y - _ripples[r].Y) * 1.45;
                            double kd = Math.Sqrt(rx * rx + ry * ry);
                            double band = Math.Abs(kd - radius);
                            if (band < 2.6) {
                                double fade = (1.0 - age / 1.65) * (1.0 - band / 2.6);
                                double sat = age < 0.08 ? 0.35 : 1.0;
                                col = AddColor(col, Hsv(_ripples[r].Hue + kd * 14.0, sat, Math.Min(1.0, fade * 1.45) * br));
                            }
                        }
                        break;
                    }
                    case 22: { // Plazma Enerji Küresi (vivid electric violet/magenta/cyan interference)
                        double v = Math.Sin(nx * 6.0 + t * 2.2) + Math.Sin(ny * 5.0 - t * 1.8) + Math.Sin((nx + ny) * 4.5 + t * 1.6) + Math.Sin(dist * 6.0 - t * 2.6);
                        double nv = Clamp01((v + 4.0) / 8.0);
                        col = Hsv(185.0 + nv * 165.0 + t * 25.0, 1.0, (0.68 + 0.32 * nv) * br);
                        break;
                    }
                    case 23: { // Zümrüt & Altın Lüks Dalga
                        double w = 0.5 + 0.5 * Math.Sin(nx * 5.2 - ny * 2.6 + t * 1.9);
                        if (w > 0.72) col = Lerp(0, 215, 110, 255, 205, 42, (w - 0.72) / 0.28, br);
                        else if (w > 0.35) col = Lerp(0, 115, 62, 0, 225, 120, (w - 0.35) / 0.37, br);
                        else col = Lerp(0, 62, 34, 0, 115, 62, w / 0.35, br);
                        if (_sparkAge[i] > 0.25f) col = AddColor(col, Rgb(255, 225, 95, _sparkAge[i] * br));
                        break;
                    }
                    case 24: { // Çift Lazer Tarama (Kesişen)
                        double b1 = (t * 0.52) % 1.4 - 0.2;
                        double b2 = 1.2 - ((t * 0.44 + 0.35) % 1.4);
                        double d1 = Math.Abs(nx - b1);
                        double d2 = Math.Abs(nx - b2);
                        col = Rgb(18, 12, 42, br);
                        if (d1 < 0.14) col = AddColor(col, Lerp(0, 255, 255, 255, 255, 255, 1.0 - d1 / 0.14, br));
                        if (d2 < 0.14) col = AddColor(col, Lerp(255, 25, 165, 255, 255, 255, 1.0 - d2 / 0.14, br));
                        break;
                    }
                    case 25: { // Tropikal Gün Batımı (coral orange -> magenta -> deep violet)
                        double sw = Clamp01(ny * 0.75 + 0.15 * Math.Sin(nx * 5.0 + t * 1.4) + 0.12 * Math.Cos(t * 0.9));
                        if (sw < 0.45) col = Lerp(255, 175, 25, 255, 55, 85, sw / 0.45, br);
                        else if (sw < 0.78) col = Lerp(255, 55, 85, 185, 28, 220, (sw - 0.45) / 0.33, br);
                        else col = Lerp(185, 28, 220, 62, 18, 148, (sw - 0.78) / 0.22, br);
                        break;
                    }
                    case 26: { // Kutup Buzulu (Kristal)
                        double ice = 0.5 + 0.5 * Math.Sin(nx * 6.5 + ny * 3.0 - t * 1.5);
                        if (ice > 0.78) col = Lerp(0, 210, 255, 215, 250, 255, (ice - 0.78) / 0.22, br);
                        else if (ice > 0.35) col = Lerp(12, 78, 215, 0, 210, 255, (ice - 0.35) / 0.43, br);
                        else col = Lerp(10, 34, 132, 12, 78, 215, ice / 0.35, br);
                        if (_sparkAge[i] > 0.2f) col = AddColor(col, Rgb(245, 255, 255, _sparkAge[i] * br));
                        break;
                    }
                    case 27: { // Retro Ateş (8-Bit Alev)
                        double flame = Clamp01((1.0 - ny) * 1.15 + 0.26 * Math.Sin(nx * 14.0 + t * 5.2) + 0.14 * Math.Cos(nx * 23.0 - t * 7.5));
                        if (flame > 0.78) col = Rgb(255, 240, 40, br);
                        else if (flame > 0.52) col = Rgb(255, 115, 10, br);
                        else if (flame > 0.28) col = Rgb(230, 24, 12, br);
                        else col = Rgb(88, 6, 12, br);
                        break;
                    }
                    case 28: { // Biyonik Nabız (Kalp Atışı)
                        double cyc = (t * 0.95) % 1.0;
                        double beat = Math.Exp(-Math.Pow((cyc - 0.16) * 11.0, 2)) + 0.72 * Math.Exp(-Math.Pow((cyc - 0.34) * 12.0, 2));
                        double ring = Math.Max(0.0, 1.0 - Math.Abs(dist - beat * 0.95) * 2.2);
                        double glow = Clamp01(0.28 + beat * 0.52 + ring * 0.75);
                        col = Lerp(95, 8, 24, 255, 24, 68, glow, br);
                        if (ring > 0.65 && beat > 0.55) col = Lerp(255, 24, 68, 255, 190, 205, (ring - 0.65) / 0.35, br);
                        break;
                    }
                    case 29: { // Gökkuşağı Şerit Dalga (Ultra)
                        double stripe = ((nx * 1.15 + ny * 0.55 - t * 0.42) * 3.0);
                        double hue = Math.Floor(stripe * 2.0) * 30.0;
                        col = Hsv(hue, 1.0, br);
                        break;
                    }
                    case 30: { // 30: Yıldız Yağmuru (Meteor)
                        col = Rgb(16, 18, 72, br);
                        for (int m = 0; m < 3; m++) {
                            double prog = ((t * (0.62 + m * 0.16) + m * 0.37) % 1.55) - 0.25;
                            double my = 0.18 + m * 0.32;
                            double dxm = nx - prog;
                            double dym = Math.Abs(ny - my);
                            if (dym < 0.20 && dxm <= 0.04 && dxm > -0.34) {
                                double tail = 1.0 - Math.Abs(dxm) / 0.34;
                                uint mc = (m == 1) ? Rgb(255, 210, 45, tail * br) : (m == 2 ? Rgb(255, 70, 210, tail * br) : Rgb(0, 238, 255, tail * br));
                                if (dxm > -0.04) mc = Rgb(255, 255, 255, br);
                                col = AddColor(col, mc);
                            }
                        }
                        if (_sparkAge[i] > 0.35f) col = AddColor(col, Rgb(220, 235, 255, _sparkAge[i] * br));
                        break;
                    }
                    case 31: { // Neon Tokyo Yağmuru
                        int cIdx = Math.Max(0, Math.Min(17, (int)(nx * 17.0)));
                        double drop = (ny - ((t * _dropSpd[cIdx] * 0.9 + _dropPos[cIdx]) % 1.65) + 0.30);
                        col = Rgb(28, 12, 68, br);
                        if (drop > -0.18 && drop < 0.06) col = Rgb(255, 235, 255, br);
                        else if (drop >= 0.06 && drop < 0.65) col = Hsv((cIdx % 2 == 0) ? 318.0 : 186.0, 1.0, (1.0 - drop / 0.65) * br);
                        break;
                    }
                    case 32: { // Altın Şafak (Güneş Doğuşu)
                        double g = Clamp01(ny * 0.85 + 0.12 * Math.Sin(nx * 4.0 + t * 1.1));
                        if (g < 0.45) col = Lerp(255, 235, 75, 255, 130, 20, g / 0.45, br);
                        else col = Lerp(255, 130, 20, 145, 20, 62, (g - 0.45) / 0.55, br);
                        break;
                    }
                    case 33: { // Mor Şimşek Fırtınası
                        bool flash = (t - _lastBoltT) < 0.18;
                        double sky = 0.5 + 0.5 * Math.Sin(nx * 5.0 - ny * 2.5 + t * 2.0);
                        col = Lerp(72, 12, 165, 195, 38, 255, sky, br);
                        if (flash && Math.Abs(nx * 16 - _boltCol) < 1.8) col = Rgb(255, 245, 255, br);
                        break;
                    }
                    case 34: { // Turkuaz Dalga Havuzu
                        double w = 0.5 + 0.5 * Math.Sin(nx * 7.0 + t * 2.4) * Math.Cos(ny * 4.5 - t * 1.7);
                        col = Lerp(0, 88, 175, 0, 255, 225, w, br);
                        if (w > 0.82) col = Lerp(0, 255, 225, 220, 255, 255, (w - 0.82) / 0.18, br);
                        break;
                    }
                    case 35: { // Lava Lambası (Neon Turuncu)
                        double b1 = Math.Exp(-Math.Pow((nx - (0.3 + 0.2 * Math.Sin(t * 0.9))) * 3.5, 2) - Math.Pow((ny - (0.5 + 0.3 * Math.Cos(t * 1.1))) * 3.0, 2));
                        double b2 = Math.Exp(-Math.Pow((nx - (0.7 + 0.2 * Math.Cos(t * 0.7))) * 3.5, 2) - Math.Pow((ny - (0.4 + 0.35 * Math.Sin(t * 1.3))) * 3.0, 2));
                        double lv = Clamp01((b1 + b2) * 1.25);
                        col = Lerp(95, 12, 52, 255, 140, 12, lv, br);
                        if (lv > 0.75) col = Lerp(255, 140, 12, 255, 240, 80, (lv - 0.75) / 0.25, br);
                        break;
                    }
                    case 36: { // RGB Dalga Çarpışması (Merkez)
                        double wave = Math.Abs(Math.Sin(Math.Abs(dx) * 8.0 - t * 4.5));
                        col = Hsv((dx < 0 ? 185.0 : 320.0) + wave * 65.0 + t * 35.0, 1.0, (0.55 + 0.45 * wave) * br);
                        break;
                    }
                    case 37: { // Pembe & Mavi Pamuk Şeker
                        double w = 0.5 + 0.5 * Math.Sin((nx * 3.8 + ny * 2.2) - t * 1.9);
                        col = Lerp(255, 65, 185, 35, 185, 255, w, br);
                        break;
                    }
                    case 38: { // Elektrik Yeşil Lazer
                        double beam = (t * 0.65) % 1.4 - 0.2;
                        double d = Math.Abs(nx - beam);
                        col = Rgb(10, 42, 18, br);
                        if (d < 0.20) col = Lerp(0, 255, 95, 220, 255, 210, 1.0 - d / 0.20, br);
                        break;
                    }
                    case 39: { // Galaktik Kırmızı Dev
                        double core = Clamp01(1.0 - dist * 0.75 + 0.2 * Math.Sin(t * 2.8));
                        if (core > 0.68) col = Lerp(255, 140, 15, 255, 240, 120, (core - 0.68) / 0.32, br);
                        else col = Lerp(110, 8, 22, 255, 55, 12, core / 0.68, br);
                        break;
                    }
                    case 40: { // Buzul Prizması (Çift Ton)
                        double side = dx < 0 ? (0.5 + 0.5 * Math.Sin(ny * 5.0 + t * 2.2)) : (0.5 + 0.5 * Math.Cos(ny * 5.0 - t * 2.2));
                        col = dx < 0 ? Lerp(0, 140, 255, 145, 250, 255, side, br) : Lerp(145, 55, 255, 255, 105, 225, side, br);
                        break;
                    }
                    case 41: { // Gökkuşağı Nefes (Tam Doygun)
                        double pulse = 0.55 + 0.45 * Math.Sin(t * 2.6);
                        col = Hsv(t * 58.0 + nx * 18.0, 1.0, pulse * br);
                        break;
                    }
                    case 42: { // Hipnoz Spirali (Neon)
                        double spiral = (ang / (Math.PI * 2.0)) * 360.0 + dist * 240.0 - t * 140.0;
                        double ring = 0.5 + 0.5 * Math.Sin(dist * 14.0 - t * 4.5);
                        col = Hsv(spiral, 1.0, (0.55 + 0.45 * ring) * br);
                        break;
                    }
                    case 43: { // Şehir Işıkları (Gece Bokeh)
                        double v = 0.5 + 0.5 * Math.Sin(nx * 11.0 + i * 1.7 + t * 1.8) * Math.Cos(ny * 7.0 - i * 0.9 + t * 1.4);
                        double hue = ((i * 53.0 + t * 18.0) % 360.0);
                        col = Hsv(hue, 0.95, (0.35 + 0.65 * v) * br);
                        break;
                    }
                    case 44: { // Kanlı Ay Tutulması
                        double moon = Math.Abs(dist - 0.52);
                        col = Rgb(62, 6, 12, br);
                        if (moon < 0.22) col = Lerp(255, 32, 18, 255, 185, 65, 1.0 - moon / 0.22, br);
                        break;
                    }
                    case 45: { // Asit Limon & Cyan
                        double w = 0.5 + 0.5 * Math.Sin((nx * 5.5 - ny * 2.5) + t * 2.4);
                        col = Lerp(165, 255, 18, 0, 232, 255, w, br);
                        break;
                    }
                    case 46: { // Retro Arcade (Pac-Neon)
                        int step = (int)(nx * 6.0 + t * 2.8) % 4;
                        col = (step == 0) ? Rgb(255, 230, 0, br) : (step == 1 ? Rgb(255, 55, 120, br) : (step == 2 ? Rgb(0, 240, 255, br) : Rgb(45, 70, 255, br)));
                        break;
                    }
                    case 47: { // Şampanya Köpükleri (Altın)
                        double bubble = 0.5 + 0.5 * Math.Sin(nx * 12.0 + ny * 9.0 + t * 3.2 + i);
                        col = Lerp(155, 105, 18, 255, 228, 92, bubble, br);
                        if (bubble > 0.88) col = Rgb(255, 250, 215, br);
                        break;
                    }
                    case 48: { // Siber Matris (Mavi-Mor)
                        int cIdx = Math.Max(0, Math.Min(17, (int)(nx * 17.0)));
                        double drop = (ny - ((t * _dropSpd[cIdx] * 0.85 + _dropPos[cIdx]) % 1.65) + 0.30);
                        col = Rgb(22, 16, 78, br);
                        if (drop > -0.16 && drop < 0.06) col = Rgb(220, 245, 255, br);
                        else if (drop >= 0.06 && drop < 0.65) col = Lerp(165, 45, 255, 0, 220, 255, 1.0 - drop / 0.65, br);
                        break;
                    }
                    case 49: { // Süper İyon Kalkanı
                        double shield = 0.5 + 0.5 * Math.Cos(dist * 10.0 - t * 3.8);
                        col = Lerp(0, 120, 255, 0, 255, 200, shield, br);
                        if (dist > 0.65) col = AddColor(col, Rgb(65, 195, 255, 0.45 * br));
                        break;
                    }
                    default: { // 50: Ultra Spektrum Tufanı
                        double hue = (nx * 180.0 + ny * 110.0 + dist * 95.0 - t * 115.0);
                        col = Hsv(hue, 1.0, br);
                        break;
                    }
                }
                out68[i] = col;
            }

            // High-visibility Status Overlay: WIN key glows unmistakable bright RED (adjacent CTRL/ALT dimmed for contrast!), CAPS glows pure WHITE
            if (statusOverlay) {
                if (winLockOn) {
                    bool pulse = Math.Sin(t * 9.0) > -0.35;
                    out68[58] = DimColor(out68[58], 0.18); // Left CTRL dimmed for unmistakable contrast
                    out68[60] = DimColor(out68[60], 0.18); // Left ALT dimmed for unmistakable contrast
                    out68[59] = pulse ? 0xFF0000u : 0xFF3A00u; // WIN key -> blazing pure red pulse
                }
                if (capsLockOn) out68[30] = 0xFFFFFFu; // CAPS key -> crisp pure white
            }
        }
        static uint DimColor(uint rgb, double f) {
            int r = (int)(((rgb >> 16) & 0xFF) * f);
            int g = (int)(((rgb >> 8) & 0xFF) * f);
            int b = (int)((rgb & 0xFF) * f);
            return Pack(r, g, b);
        }
    }
}
