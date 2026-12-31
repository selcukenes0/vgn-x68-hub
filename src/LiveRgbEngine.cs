using System;

namespace VgnX68Hub {
    // ==================== ADVANCED MULTI-LAYER LIVE RGB ENGINE (20 COMPLEX MODES • CMD 0x12 • 0 FLASH WEAR) ====================
    public static class LiveRgbEngine {
        public static readonly string[] ModeNames = {
            "Kapalı (Klavyenin Kendi RGB'si)",
            "1  • Kuzey Işıkları Pro (Çok Katmanlı Aurora)",
            "2  • Siber Şehir (Cyberpunk Neon + Yıldırım)",
            "3  • Volkanik Lav & Kıvılcımlar (Magma)",
            "4  • Stüdyo Spektrum EQ (Peak Cap + Gerçek Ses)",
            "5  • Akıcı Yazma Ateşi (Canlı WPM Enerjisi)",
            "6  • Dijital Matrix Yağmuru (Çok Hızlı Damla)",
            "7  • Miami Synthwave 84 (Güneş & Izgara)",
            "8  • Buz & Lav Çarpışması (Alevli Sınır)",
            "9  • CPU Termal Çekirdek (Radyal Isı Halkası)",
            "10 • Ay-Yıldız Dinamik (Canlı Parıltılı)",
            "11 • Süpernova Spiral Gökkuşağı",
            "12 • Elektrik Fırtınası (Çakan Şimşekler)",
            "13 • Okyanus Biyolüminesans (Derin Dalga)",
            "14 • Kızıl Sakura Rüzgârı (Süzülen Yaprak)",
            "15 • Kozmik Galaksi (Nebula + Yıldızlar)",
            "16 • Siren / Acil Çakar (Kırmızı-Mavi-Beyaz)",
            "17 • Çift Prizma Nefes (Ters Dönen Renk)",
            "18 • Neon Şeker Elmasları (Parıltılı)",
            "19 • Kızgın Demir (Körükten Isınan Çelik)",
            "20 • Gece Radarı (360° Dönen Sonar)",
            "21 • ★ Tepkisel Tuş Dalgası (Canlı Ripple)"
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
                    case 1: { // Kuzey Işıkları Pro (3-ribbon aurora + twinkling stars)
                        double r1 = 0.5 + 0.5 * Math.Sin(nx * 5.2 - t * 1.6 + Math.Sin(ny * 2.8 + t * 0.7));
                        double r2 = 0.5 + 0.5 * Math.Cos(nx * 3.8 + ny * 3.2 - t * 1.1);
                        double mix = r1 * 0.65 + r2 * 0.35;
                        if (mix < 0.45) col = Lerp(12, 36, 130, 0, 235, 165, mix / 0.45, br);
                        else if (mix < 0.8) col = Lerp(0, 235, 165, 0, 215, 255, (mix - 0.45) / 0.35, br);
                        else col = Lerp(0, 215, 255, 175, 70, 255, (mix - 0.8) / 0.2, br);
                        if (_sparkAge[i] > 0.25f) col = AddColor(col, Rgb(140, 210, 220, _sparkAge[i] * br));
                        break;
                    }
                    case 2: { // Cyberpunk 2077 (neon magenta/cyan scan + yellow accent pulse)
                        double scan = (nx * 0.85 + ny * 0.2 - t * 0.55) % 1.0;
                        if (scan < 0) scan += 1.0;
                        if (scan < 0.14) col = Rgb(255, 225, 20, br); // Sharp electric yellow laser bar
                        else {
                            double w = 0.5 + 0.5 * Math.Sin(nx * 6.0 - ny * 2.5 - t * 2.4);
                            col = Lerp(255, 0, 145, 0, 238, 255, w, 0.92 * br);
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
                    case 4: { // Stüdyo Spektrum EQ (Peak Cap + CoreAudio)
                        int band = Math.Max(0, Math.Min(15, (int)(nx * 15.99)));
                        float amp = (audioBands != null && band < audioBands.Length) ? audioBands[band] : 0f;
                        double pk = _peakEq[band];
                        double rowH = 1.0 - ny; // bottom=0, top=1
                        if (Math.Abs(rowH - pk) < 0.14 && pk > 0.12) col = Rgb(255, 255, 255, br); // Crisp white peak cap
                        else if (rowH <= amp * 1.25) {
                            double hue = 205.0 - rowH * 195.0; // Blue -> Cyan -> Green -> Orange -> Red
                            col = Hsv(hue, 1.0, br);
                        } else {
                            col = Lerp(12, 16, 48, 36, 12, 68, nx, 0.75 * br);
                        }
                        break;
                    }
                    case 5: { // Akıcı Yazma Ateşi (WPM-reactive energy wave)
                        double nW = Clamp01(wpm / 95.0);
                        double wave = 0.5 + 0.5 * Math.Sin(dist * 4.5 - t * (2.2 + nW * 5.0));
                        double hue = 195.0 - nW * 180.0 + wave * 32.0;
                        col = Hsv(hue, 0.96, (0.55 + 0.45 * Math.Max(wave, nW)) * br);
                        break;
                    }
                    case 6: { // Dijital Matrix Yağmuru (true per-column speed + white heads)
                        int ci = Math.Max(0, Math.Min(17, (int)Math.Round(k.X)));
                        double d = _dropPos[ci] - ny;
                        if (d >= 0 && d < 0.22) col = Rgb(215, 255, 225, br);
                        else if (d >= 0.22 && d < 0.95) col = Rgb(0, 255, 78, (1.0 - (d - 0.22) / 0.73) * br);
                        else col = Rgb(0, 32, 14, br);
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
                    case 9: { // CPU Termal Çekirdek (radial rings from center, real CPU temp)
                        double tn = Clamp01((cpuTemp - 35.0) / 50.0);
                        double ring = 0.5 + 0.5 * Math.Sin(dist * 6.5 - t * (1.8 + tn * 5.0));
                        double hue = 205.0 - tn * 205.0; // Ice blue -> green -> amber -> red
                        col = Hsv(hue, 1.0, (0.55 + 0.45 * ring) * br);
                        break;
                    }
                    case 10: { // Ay-Yıldız Dinamik (vivid crimson silk + crisp crescent & star)
                        double cx = (nx - 0.36) * 1.9, cy = (ny - 0.50);
                        double d1 = Math.Sqrt(cx * cx + cy * cy);
                        double d2 = Math.Sqrt((cx - 0.075) * (cx - 0.075) + cy * cy);
                        bool crescent = (d1 < 0.34 && d2 > 0.25 && cx < 0.14);
                        bool star = (Math.Abs(nx - 0.51) < 0.058 && Math.Abs(ny - 0.50) < 0.22);
                        double silk = 0.84 + 0.16 * Math.Sin(nx * 7.0 - t * 2.2 + ny * 2.0);
                        col = (crescent || star) ? Rgb(255, 255, 255, br) : Rgb(238, 12, 22, silk * br);
                        break;
                    }
                    case 11: { // Süpernova Spiral Gökkuşağı
                        double hue = (ang * 180.0 / Math.PI) * 1.0 + dist * 165.0 - t * 145.0;
                        double core = dist < 0.28 ? 0.25 : 0.0;
                        col = Hsv(hue, Math.Max(0.25, 1.0 - core), br);
                        break;
                    }
                    case 12: { // Elektrik Fırtınası (dark storm + crackling vertical bolt)
                        double age = t - _lastBoltT;
                        if (age >= 0 && age < 0.24 && Math.Abs(k.X - _boltCol + Math.Sin(k.Y * 2.1) * 0.8) < 1.15) {
                            double flash = 1.0 - age / 0.24;
                            col = Lerp(80, 180, 255, 255, 255, 255, flash, br);
                        } else {
                            double cl = 0.5 + 0.5 * Math.Sin(nx * 5.0 + t * 0.8) * Math.Cos(ny * 3.0 - t * 0.6);
                            col = Lerp(12, 18, 52, 48, 82, 185, cl, 0.90 * br);
                        }
                        break;
                    }
                    case 13: { // Okyanus Biyolüminesans
                        double w1 = 0.5 + 0.5 * Math.Sin(nx * 6.0 - t * 1.5 + Math.Cos(ny * 4.0 + t));
                        double w2 = 0.5 + 0.5 * Math.Sin(nx * 9.0 + ny * 2.0 + t * 2.0);
                        if (ny < 0.22 && w2 > 0.68) col = Rgb(175, 255, 250, br); // Glowing seafoam crest
                        else col = Lerp(4, 34, 125, 0, 235, 215, w1, br);
                        break;
                    }
                    case 14: { // Kızıl Sakura Rüzgârı
                        double drift = 0.5 + 0.5 * Math.Sin((nx * 1.2 + ny * 0.6) * 6.5 - t * 1.8);
                        if (drift > 0.78) col = Rgb(255, 225, 238, br);
                        else if (drift > 0.42) col = Lerp(235, 72, 142, 255, 165, 200, (drift - 0.42) / 0.36, br);
                        else col = Lerp(48, 16, 46, 165, 38, 92, drift / 0.42, br);
                        break;
                    }
                    case 15: { // Kozmik Galaksi (Nebula + twinkling stars)
                        double n1 = 0.5 + 0.5 * Math.Sin(nx * 4.0 + t * 0.8) * Math.Cos(ny * 3.5 - t * 0.6);
                        double n2 = 0.5 + 0.5 * Math.Sin(dist * 5.0 - t * 1.2);
                        col = Lerp(45, 12, 120, 235, 38, 195, n1 * 0.6 + n2 * 0.4, 0.90 * br);
                        if (n2 > 0.78) col = AddColor(col, Rgb(0, 120, 180, br));
                        if (_sparkAge[i] > 0.15f) col = AddColor(col, Rgb(210, 210, 255, _sparkAge[i] * br));
                        break;
                    }
                    case 16: { // Siren / Acil Çakar
                        bool phase = ((int)(t * 4.2) % 2) == 0;
                        bool strobe = Math.Sin(t * 26.0) > 0.0;
                        if (Math.Abs(dx) < 0.16 && strobe) col = Rgb(255, 255, 255, br);
                        else if (dx < 0) col = phase ? Rgb(255, 16, 16, br) : Rgb(35, 4, 8, br);
                        else col = !phase ? Rgb(20, 95, 255, br) : Rgb(6, 12, 42, br);
                        break;
                    }
                    case 17: { // Çift Prizma Nefes (counter-rotating dual hues)
                        double hue = dx < 0 ? (t * 65.0 + dist * 95.0) : (-t * 65.0 + 180.0 + dist * 95.0);
                        double pulse = 0.65 + 0.35 * Math.Sin(t * 2.2);
                        col = Hsv(hue, 0.95, pulse * br);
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
                    case 19: { // Kızgın Demir (forged steel radiating heat)
                        double core = Clamp01(1.0 - Math.Abs(dy) * 0.65 - dist * 0.35 + 0.2 * Math.Sin(t * 2.5));
                        if (core > 0.72) col = Lerp(255, 195, 45, 255, 250, 210, (core - 0.72) / 0.28, br);
                        else if (core > 0.38) col = Lerp(220, 42, 8, 255, 195, 45, (core - 0.38) / 0.34, br);
                        else col = Lerp(26, 8, 8, 220, 42, 8, core / 0.38, br);
                        break;
                    }
                    case 20: { // 20: Gece Radarı (360° rotating sweep beam — bright emerald base!)
                        double beamAng = (t * 2.2) % (Math.PI * 2.0) - Math.PI;
                        double diff = ang - beamAng;
                        while (diff > Math.PI) diff -= Math.PI * 2.0;
                        while (diff < -Math.PI) diff += Math.PI * 2.0;
                        if (diff > -0.55 && diff < 0.12) col = Rgb(140, 255, 175, br);
                        else if (diff >= -1.65 && diff <= -0.55) col = Rgb(0, 225, 85, (1.0 - (-0.55 - diff) / 1.1) * br);
                        else col = Rgb(0, 62, 24, br);
                        break;
                    }
                    default: { // 21: Tepkisel Tuş Dalgası (Host-Side Multi-Ripple!)
                        double baseWave = 0.5 + 0.5 * Math.Sin(nx * 4.0 + t * 0.8);
                        col = Lerp(16, 12, 48, 8, 36, 72, baseWave, 0.72 * br);
                        for (int r = 0; r < _ripples.Length; r++) {
                            double age = _ripples[r].Age;
                            if (age >= 1.65) continue;
                            double radius = age * 11.5;
                            double rx = (k.X + k.W * 0.5) - _ripples[r].X;
                            double ry = (k.Y - _ripples[r].Y) * 1.45;
                            double kd = Math.Sqrt(rx * rx + ry * ry);
                            double band = Math.Abs(kd - radius);
                            if (band < 2.2) {
                                double fade = (1.0 - age / 1.65) * (1.0 - band / 2.2);
                                double sat = age < 0.18 ? 0.25 : 0.96; // Crisp white-hot core on keypress!
                                col = AddColor(col, Hsv(_ripples[r].Hue + kd * 8.0, sat, fade * br));
                            }
                        }
                        break;
                    }
                }
                out68[i] = col;
            }

            // Practical Status Overlay: WIN key glows bright RED when WinLock is ON, CAPS key glows crisp WHITE when CapsLock is ON!
            if (statusOverlay) {
                if (winLockOn) out68[59] = 0xFF1414u;   // WIN key -> vivid red alert
                if (capsLockOn) out68[30] = 0xFFFFFFu;  // CAPS key -> crisp pure white
            }
        }
    }
}
