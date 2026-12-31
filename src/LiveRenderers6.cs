using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace VgnX68Hub {
    // 50 NEW UNIQUE SCREENS (IDs 245..294) — Brings Cat E, F, N, B, A, D, C, L to EXACTLY 15 each! (17 x 15 = 255 total!)
    public static partial class LiveRenderers {
        static void RenderPart6(int mode, Graphics g, LiveState s, DateTime now) {
            switch (mode) {
                // E11-E15 (245..249)
                case 245: DrawColorWaveDemo(g, s, now, "GÖKKUŞAĞI DALGA", 0); break;
                case 246: DrawColorWaveDemo(g, s, now, "ATEŞ NEFESİ", 1); break;
                case 247: DrawColorWaveDemo(g, s, now, "BUZ DALGASI", 2); break;
                case 248: DrawPulsingOrb(g, s, now, Color.FromArgb(116, 236, 228), "MİNT KÜRE"); break;
                case 249: DrawPulsingOrb(g, s, now, Color.FromArgb(246, 86, 154), "PEMBE KÜRE"); break;
                // F11-F15 (250..254)
                case 250: DrawMemeCard(g, now, "KAHVE LAZIM", "☕", Color.FromArgb(255, 195, 90), "0% ENERJİ"); break;
                case 251: DrawMemeCard(g, now, "ALT+F4?", "⚠", Color.OrangeRed, "EMİN MİSİN?"); break;
                case 252: DrawMemeCard(g, now, "BUG YOK!", "✓", Color.LimeGreen, "BU BİR ÖZELLİK"); break;
                case 253: DrawMemeCard(g, now, "UYKU MODU", "zZ", Color.Cyan, "5 DK DAHA..."); break;
                case 254: DrawMemeCard(g, now, "KAYDET!", "💾", Color.Gold, "CTRL + S UNUTMA"); break;
                // N11-N17 (255..261 — 8+7=15!)
                case 255: DrawNatureScene(g, s, now, "DENİZ FENERİ", Color.FromArgb(10, 26, 48), Color.Gold); break;
                case 256: DrawNatureScene(g, s, now, "GECE ORMANI", Color.FromArgb(6, 22, 16), Color.LimeGreen); break;
                case 257: DrawNatureScene(g, s, now, "KIZIL ŞAFAK", Color.FromArgb(52, 16, 24), Color.Orange); break;
                case 258: DrawNatureScene(g, s, now, "BUZUL MAĞARA", Color.FromArgb(8, 32, 52), Color.Cyan); break;
                case 259: DrawNatureScene(g, s, now, "AY TUTULMASI", Color.FromArgb(14, 6, 18), Color.OrangeRed); break;
                case 260: DrawNatureScene(g, s, now, "METEOR YAĞMURU", Color.FromArgb(4, 8, 22), Color.White); break;
                case 261: DrawNatureScene(g, s, now, "GÖKKUŞAĞI SİS", Color.FromArgb(22, 14, 38), Color.HotPink); break;
                // B11-B16 (262..267 — 9+6=15!)
                case 262: DrawFocusBadge(g, s, now, "HEDEF MODU", "ODAKLAN", C_CYAN); break;
                case 263: DrawFocusBadge(g, s, now, "MAİL KONTROL", "SADECE 2×/GÜN", C_ORANGE); break;
                case 264: DrawFocusBadge(g, s, now, "GÖZ DİNLEN", "20-20-20 KURAL", C_GREEN); break;
                case 265: DrawFocusBadge(g, s, now, "DİK OTUR!", "OMUZLAR RAHAT", C_PURPLE); break;
                case 266: DrawFocusBadge(g, s, now, "KOD DERLE", "TEMİZ MİMARİ", Color.Gold); break;
                case 267: DrawFocusBadge(g, s, now, "YAPILACAK", s.PomoCompletedCount + " TAMAM", C_CYAN); break;
                // A11-A18 (268..275 — 7+8=15!)
                case 268: DrawPixelBarArt(g, s, now, "8-BIT KALP", Color.Crimson); break;
                case 269: DrawPixelBarArt(g, s, now, "8-BIT KILIÇ", Color.Cyan); break;
                case 270: DrawPixelBarArt(g, s, now, "8-BIT YILDIZ", Color.Gold); break;
                case 271: DrawPixelBarArt(g, s, now, "8-BIT İKSİR", Color.MediumPurple); break;
                case 272: DrawPixelBarArt(g, s, now, "8-BIT KALKAN", Color.DeepSkyBlue); break;
                case 273: DrawPixelBarArt(g, s, now, "8-BIT ROKET", Color.Orange); break;
                case 274: DrawPixelBarArt(g, s, now, "8-BIT ALTIN", Color.Yellow); break;
                case 275: DrawPixelBarArt(g, s, now, "8-BIT MANTAR", Color.LimeGreen); break;
                // D11-D16 (276..281 — 9+6=15!)
                case 276: DrawDiagMetric(g, now, "CPU SAAT", string.Format("{0:F2} GHz", s.CpuFreqGhz), s.CpuUsage, C_CYAN); break;
                case 277: DrawDiagMetric(g, now, "GPU GÜÇ", FmtW(s), Math.Min(100, s.GpuPowerW), C_ORANGE); break;
                case 278: DrawDiagMetric(g, now, "VRAM KULL.", FmtVram(s), s.GpuVramTotalGb > 0 ? (int)(s.GpuVramUsedGb * 100 / s.GpuVramTotalGb) : 0, C_PURPLE); break;
                case 279: DrawDiagMetric(g, now, "KLAVYE PİL", s.KbBatteryPct >= 0 ? s.KbBatteryPct + "%" : "--", Math.Max(0, s.KbBatteryPct), C_GREEN); break;
                case 280: DrawDiagMetric(g, now, "PING (1.1.1.1)", s.PingMs >= 0 ? s.PingMs + " ms" : "--", Math.Min(100, Math.Max(0, s.PingMs)), s.PingMs < 50 ? C_GREEN : C_ORANGE); break;
                case 281: DrawDiagMetric(g, now, "TERMAL MOD", ShortThermal(s.ThermalMode), Math.Min(100, s.CpuTemp), ThermalCol(s.ThermalMode)); break;
                // C12-C17 (282..287 — 9+6=15!)
                case 282: DrawCyberCard(g, s, now, "NEON KAPI", Color.FromArgb(0, 225, 255)); break;
                case 283: DrawCyberCard(g, s, now, "PLAZMA HAT", Color.FromArgb(255, 50, 175)); break;
                case 284: DrawCyberCard(g, s, now, "SİBER KÖK", Color.FromArgb(0, 255, 130)); break;
                case 285: DrawCyberCard(g, s, now, "VAPOR ÇİZGİ", Color.FromArgb(180, 90, 255)); break;
                case 286: DrawCyberCard(g, s, now, "SOLAR HUD", Color.FromArgb(255, 200, 40)); break;
                case 287: DrawCyberCard(g, s, now, "KRİSTAL AĞ", Color.FromArgb(90, 180, 255)); break;
                // L12-L18 (288..294 — 8+7=15!)
                case 288: DrawLifestyleMin(g, s, now, "KAPADOKYA", Color.FromArgb(46, 22, 42), Color.Orange); break;
                case 289: DrawLifestyleMin(g, s, now, "SAHİL ESİNTİ", Color.FromArgb(8, 38, 66), Color.FromArgb(116, 236, 228)); break;
                case 290: DrawLifestyleMin(g, s, now, "KAHVE DÜKKANI", Color.FromArgb(28, 18, 14), Color.SandyBrown); break;
                case 291: DrawLifestyleMin(g, s, now, "KÜTÜPHANE", Color.FromArgb(22, 18, 24), Color.Gold); break;
                case 292: DrawLifestyleMin(g, s, now, "GECE TRENİ", Color.FromArgb(10, 12, 26), Color.HotPink); break;
                case 293: DrawLifestyleMin(g, s, now, "YILDIZLI ÇADIR", Color.FromArgb(6, 12, 24), Color.LimeGreen); break;
                case 294: DrawLifestyleMin(g, s, now, "SONBAHAR PARK", Color.FromArgb(34, 18, 12), Color.OrangeRed); break;
            }
        }

        static void DrawColorWaveDemo(Graphics g, LiveState s, DateTime now, string title, int kind) {
            g.Clear(Color.Black);
            for (int x = 0; x < 160; x += 8) {
                int y = 48 + (int)(Math.Sin(x * 0.08 + s.FrameCount * 0.3) * 20);
                Color col = kind == 0 ? Color.FromArgb(255, (x * 2) % 255, 255 - (x * 2) % 255)
                          : kind == 1 ? Color.FromArgb(255, 80 + (x % 150), 20)
                          : Color.FromArgb(40, 180 + (x % 70), 255);
                using (var b = new SolidBrush(col)) g.FillRectangle(b, x, y - 10, 6, 20);
            }
            DrawCenter(g, now.ToString("HH:mm"), F16, Color.White, 80, 30);
            DrawCenter(g, title, F55, Color.White, 80, 82);
        }
        static void DrawPulsingOrb(Graphics g, LiveState s, DateTime now, Color col, string title) {
            g.Clear(Color.FromArgb(6, 8, 16));
            int r = 20 + (int)(Math.Abs(Math.Sin(s.FrameCount * 0.2)) * 16);
            using (var gl = new SolidBrush(Color.FromArgb(55, col))) g.FillEllipse(gl, 80 - r - 6, 48 - r - 6, (r + 6) * 2, (r + 6) * 2);
            using (var b = new SolidBrush(col)) g.FillEllipse(b, 80 - r / 2, 48 - r / 2, r, r);
            DrawCenter(g, now.ToString("HH:mm"), F10, Color.White, 80, 41);
            DrawCenter(g, title, F55, col, 80, 82);
        }
        static void DrawMemeCard(Graphics g, DateTime now, string head, string sym, Color col, string sub) {
            g.Clear(Color.FromArgb(12, 14, 22));
            DrawGlassCard(g, 8, 8, 144, 80, 8, Color.FromArgb(26, 30, 44), col, 45);
            DrawCenter(g, head, F8, col, 80, 16);
            DrawCenter(g, sym, F16, Color.White, 80, 36);
            DrawCenter(g, sub, F6B, C_MUTED, 80, 70);
        }
        static void DrawNatureScene(Graphics g, LiveState s, DateTime now, string title, Color bg, Color acc) {
            g.Clear(bg);
            for (int i = 0; i < 12; i++) using (var b = new SolidBrush(Color.FromArgb(120, acc))) g.FillEllipse(b, (i * 29 + s.FrameCount) % 156, (i * 19) % 60 + 8, 3, 3);
            using (var hill = new SolidBrush(Color.FromArgb(14, 18, 28))) g.FillPolygon(hill, new[] { new Point(0, 96), new Point(0, 70), new Point(52, 54), new Point(108, 66), new Point(160, 52), new Point(160, 96) });
            DrawCenter(g, now.ToString("HH:mm"), F16, Color.White, 80, 18);
            DrawCenter(g, title, F6B, acc, 80, 76);
        }
        static void DrawFocusBadge(Graphics g, LiveState s, DateTime now, string head, string body, Color col) {
            g.Clear(Color.FromArgb(10, 14, 22));
            DrawGlassCard(g, 6, 8, 148, 80, 8, Color.FromArgb(24, 30, 42), col, 40);
            DrawText(g, head, F6B, col, 14, 16); DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 146, 16);
            DrawCenter(g, body, F10, Color.White, 80, 40);
            DrawCenter(g, "WPM " + s.Wpm + " • C:" + FmtT(s.CpuTemp), F55, C_MUTED, 80, 70);
        }
        static void DrawPixelBarArt(Graphics g, LiveState s, DateTime now, string title, Color col) {
            g.Clear(Color.FromArgb(8, 10, 18));
            int bob = (s.FrameCount % 2) * 3;
            using (var b = new SolidBrush(col)) {
                g.FillRectangle(b, 62, 24 - bob, 36, 36);
                g.FillRectangle(Brushes.White, 68, 30 - bob, 8, 8);
            }
            DrawCenter(g, title, F6B, col, 80, 70);
            DrawRight(g, now.ToString("HH:mm"), F55, C_MUTED, 152, 6);
        }
        static void DrawDiagMetric(Graphics g, DateTime now, string title, string val, int pct, Color col) {
            g.Clear(Color.FromArgb(8, 12, 20));
            DrawText(g, title, F6B, col, 8, 6); DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 152, 6);
            DrawCenter(g, val, F16, Color.White, 80, 28);
            DrawGlowingBar(g, 12, 66, 136, 10, Math.Max(0, Math.Min(100, pct)), col);
        }
        static void DrawCyberCard(Graphics g, LiveState s, DateTime now, string title, Color col) {
            g.Clear(Color.FromArgb(6, 8, 16));
            using (var p = new Pen(col, 1.8f)) { g.DrawRectangle(p, 5, 5, 149, 85); g.DrawLine(p, 5, 24, 154, 24); }
            DrawText(g, title, F6B, col, 10, 10); DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 150, 10);
            DrawCenter(g, "C:" + FmtT(s.CpuTemp) + " • G:" + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°"), F8, Color.White, 80, 42);
            DrawCenter(g, "RAM " + s.RamPct + "% • " + s.CpuUsage + "%", F6B, col, 80, 68);
        }
        static void DrawLifestyleMin(Graphics g, LiveState s, DateTime now, string title, Color bg, Color acc) {
            using (var lg = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), bg, Color.FromArgb(8, 10, 16), 90f)) g.FillRectangle(lg, 0, 0, 160, 96);
            DrawCenter(g, now.ToString("HH:mm"), F20, Color.White, 80, 18);
            using (var p = new Pen(acc, 2f)) g.DrawLine(p, 36, 62, 124, 62);
            DrawCenter(g, title + " • " + FmtWT(s), F6B, acc, 80, 72);
        }
    }
}
