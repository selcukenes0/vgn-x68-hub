using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace VgnX68Hub {
    public static partial class LiveRenderers {
        static readonly float[] _starX = new float[36];
        static readonly float[] _starY = new float[36];
        static readonly float[] _starZ = new float[36];
        static bool _starsInit = false;

        static void EnsureStars() {
            if (_starsInit) return;
            _starsInit = true;
            var r = new Random(6813);
            for (int i = 0; i < _starX.Length; i++) {
                _starX[i] = (float)(r.NextDouble() * 2.0 - 1.0);
                _starY[i] = (float)(r.NextDouble() * 2.0 - 1.0);
                _starZ[i] = (float)(r.NextDouble() * 0.9 + 0.1);
            }
        }

        static void RenderPart3(int mode, Graphics g, LiveState s, DateTime now) {
            switch (mode) {
                // Cat 12: Space, Nature & Atmosphere (110-119 — N01..N10)
                case 110: R_N01_SolarOrrery(g, s, now); break;
                case 111: R_N02_AuroraBorealis(g, s, now); break;
                case 112: R_N03_CyberRainWindow(g, s, now); break;
                case 113: R_N04_CampfireSparks(g, s, now); break;
                case 114: R_N05_OceanSonar(g, s, now); break;
                case 115: R_N06_MoonPhase(g, s, now); break;
                case 116: R_N07_StarfieldWarp(g, s, now); break;
                case 117: R_N08_VolcanoLava(g, s, now); break;
                case 118: R_N09_SakuraDrift(g, s, now); break;
                case 119: R_N10_DesertSunset(g, s, now); break;
                // Cat 13: Focus, Work & Finance (120-129 — B01..B10)
                case 120: R_B01_MarketTicker(g, s, now); break;
                case 121: R_B02_LoadCandles(g, s, now); break;
                case 122: R_B03_ResourceDonut(g, s, now); break;
                case 123: R_B04_SprintMatrix(g, s, now); break;
                case 124: R_B05_StandupTimer(g, s, now); break;
                case 125: R_B06_DeepWorkGauge(g, s, now); break;
                case 126: R_B07_KeystrokeQuota(g, s, now); break;
                case 127: R_B08_BreathingPacer(g, s, now); break;
                case 128: R_B09_HydrationTracker(g, s, now); break;
                case 129: R_B10_DailyScorecard(g, s, now); break;
                // Cat 14: Pixel Art & Arcade (130-139 — A01..A10)
                case 130: R_A01_SpaceInvaders(g, s, now); break;
                case 131: R_A02_TetrisStack(g, s, now); break;
                case 132: R_A03_PongRally(g, s, now); break;
                case 133: R_A04_SnakeAi(g, s, now); break;
                case 134: R_A05_BreakoutBricks(g, s, now); break;
                case 135: R_A06_FlappyCyber(g, s, now); break;
                case 136: R_A07_PixelAquarium(g, s, now); break;
                case 137: R_A08_DeskPet(g, s, now); break;
                case 138: R_A09_ArcadeCabinet(g, s, now); break;
                case 139: R_A10_FireplaceCat(g, s, now); break;
                // Cat 15: Hardware Diagnostics & System Pro (140-149 — D01..D10)
                case 140: R_D01_HardwarePassport(g, s, now); break;
                case 141: R_D02_ThermalHeatmap(g, s, now); break;
                case 142: R_D03_CpuGpuSplitDial(g, s, now); break;
                case 143: R_D04_MemorySlabMap(g, s, now); break;
                case 144: R_D05_DiskRadar(g, s, now); break;
                case 145: R_D06_NetWaterfall(g, s, now); break;
                case 146: R_D07_PowerFlow(g, s, now); break;
                case 147: R_D08_ActiveWindowInsp(g, s, now); break;
                case 148: R_D09_FanCurve(g, s, now); break;
                case 149: R_D10_SystemEcg(g, s, now); break;
                default: R_N01_SolarOrrery(g, s, now); break;
            }
        }

        // ==================== CAT 12: SPACE, NATURE & ATMOSPHERE (N01..N10) ====================
        static void R_N01_SolarOrrery(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(4, 6, 14));
            for (int i = 0; i < 20; i++) {
                int sx = (i * 53 + 11) % 158, sy = (i * 37 + 7) % 94;
                g.FillRectangle(Brushes.DimGray, sx, sy, 1, 1);
            }
            int cx = 80, cy = 48;
            using (var sunG = new SolidBrush(Color.FromArgb(70, 255, 170, 30))) g.FillEllipse(sunG, cx - 10, cy - 10, 20, 20);
            using (var sun = new SolidBrush(Color.FromArgb(255, 210, 60))) g.FillEllipse(sun, cx - 6, cy - 6, 12, 12);
            int[] rx = { 16, 26, 38, 52 };
            int[] ry = { 10, 16, 23, 31 };
            double[] sp = { 0.28, 0.17, 0.11, 0.065 };
            Color[] pc = { Color.Silver, Color.FromArgb(64, 180, 255), Color.OrangeRed, Color.SandyBrown };
            using (var op = new Pen(Color.FromArgb(38, 90, 130, 190), 1f)) {
                for (int i = 0; i < 4; i++) {
                    g.DrawEllipse(op, cx - rx[i], cy - ry[i], rx[i] * 2, ry[i] * 2);
                    double a = s.FrameCount * sp[i] + i * 1.4;
                    float px = cx + (float)(Math.Cos(a) * rx[i]);
                    float py = cy + (float)(Math.Sin(a) * ry[i]);
                    using (var pb = new SolidBrush(pc[i])) g.FillEllipse(pb, px - 2.5f, py - 2.5f, 5, 5);
                }
            }
            DrawText(g, "SOLAR", F6B, C_YELLOW, 6, 4);
            DrawRight(g, now.ToString("HH:mm"), F7, Color.White, 154, 4);
            DrawText(g, "C:" + FmtT(s.CpuTemp), F6B, C_CYAN, 6, 82);
            DrawRight(g, "G:" + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°"), F6B, C_GREEN, 154, 82);
        }

        static void R_N02_AuroraBorealis(Graphics g, LiveState s, DateTime now) {
            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), Color.FromArgb(4, 10, 22), Color.FromArgb(8, 28, 36), 90f))
                g.FillRectangle(bg, 0, 0, 160, 96);
            double t = s.FrameCount * 0.14;
            for (int band = 0; band < 3; band++) {
                Color col = band == 0 ? Color.FromArgb(95, 0, 255, 160) : band == 1 ? Color.FromArgb(75, 0, 210, 255) : Color.FromArgb(65, 165, 85, 255);
                var pts = new PointF[33];
                for (int i = 0; i <= 32; i++) {
                    float x = i * 5f;
                    float y = 26 + band * 10 + (float)(Math.Sin(t + i * 0.35 + band * 1.3) * 10);
                    pts[i] = new PointF(x, y);
                }
                using (var p = new Pen(col, 6f)) g.DrawLines(p, pts);
            }
            using (var mtn = new SolidBrush(Color.FromArgb(6, 10, 18))) {
                g.FillPolygon(mtn, new[] { new Point(0, 96), new Point(0, 74), new Point(32, 58), new Point(62, 72), new Point(98, 54), new Point(132, 70), new Point(160, 62), new Point(160, 96) });
            }
            DrawCenter(g, now.ToString("HH:mm"), F16, Color.White, 80, 6);
            DrawText(g, ShortCity(s.WeatherCity) + " " + FmtWT(s), F6B, Color.FromArgb(170, 255, 225), 6, 82);
            DrawRight(g, "C:" + FmtT(s.CpuTemp), F6B, Color.White, 154, 82);
        }

        static void R_N03_CyberRainWindow(Graphics g, LiveState s, DateTime now) {
            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), Color.FromArgb(10, 12, 26), Color.FromArgb(24, 16, 42), 90f))
                g.FillRectangle(bg, 0, 0, 160, 96);
            // Soft neon city bokeh lights
            Color[] bk = { Color.FromArgb(55, 255, 60, 160), Color.FromArgb(55, 0, 220, 255), Color.FromArgb(50, 255, 190, 40) };
            for (int i = 0; i < 8; i++) {
                int bx = (i * 23 + 8) % 148, by = 38 + (i * 17) % 44, sz = 10 + (i % 3) * 6;
                using (var br = new SolidBrush(bk[i % 3])) g.FillEllipse(br, bx, by, sz, sz);
            }
            // Falling rain streaks
            using (var rp = new Pen(Color.FromArgb(145, 145, 225, 255), 1f)) {
                for (int i = 0; i < 24; i++) {
                    int rx = (i * 19 + s.FrameCount) % 160;
                    int ry = (i * 29 + s.FrameCount * 5) % 104 - 8;
                    g.DrawLine(rp, rx, ry, rx - 2, ry + 7);
                }
            }
            // Window frame crosshair
            using (var fp = new Pen(Color.FromArgb(180, 14, 18, 30), 3f)) {
                g.DrawRectangle(fp, 1, 1, 158, 94);
                g.DrawLine(fp, 80, 0, 80, 96);
            }
            DrawText(g, now.ToString("HH:mm"), F13, Color.White, 8, 6);
            DrawRight(g, FmtWT(s), F10, C_CYAN, 152, 8);
            DrawText(g, "C:" + FmtT(s.CpuTemp) + " G:" + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°"), F6B, Color.White, 8, 81);
        }

        static void R_N04_CampfireSparks(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(12, 8, 10));
            using (var glow = new SolidBrush(Color.FromArgb(45, 255, 110, 20))) g.FillEllipse(glow, 42, 24, 76, 62);
            // Logs
            using (var lg = new Pen(Color.FromArgb(110, 62, 32), 6f)) {
                g.DrawLine(lg, 54, 80, 106, 68);
                g.DrawLine(lg, 54, 68, 106, 80);
            }
            int flick = (int)(Math.Sin(s.FrameCount * 0.7) * 5);
            using (var f1 = new SolidBrush(Color.FromArgb(245, 88, 18)))
                g.FillPolygon(f1, new[] { new Point(62, 72), new Point(76, 36 + flick), new Point(82, 46 - flick), new Point(98, 72) });
            using (var f2 = new SolidBrush(Color.FromArgb(255, 195, 38)))
                g.FillPolygon(f2, new[] { new Point(69, 72), new Point(80, 44 - flick / 2), new Point(91, 72) });
            // Rising embers
            for (int i = 0; i < 8; i++) {
                int ey = 66 - ((s.FrameCount * 2 + i * 11) % 58);
                int ex = 72 + ((i * 7 + (int)(Math.Sin(s.FrameCount * 0.2 + i) * 8)) % 24);
                using (var eb = new SolidBrush(i % 2 == 0 ? Color.Yellow : Color.OrangeRed)) g.FillRectangle(eb, ex, ey, 2, 2);
            }
            DrawText(g, now.ToString("HH:mm"), F8, Color.FromArgb(255, 220, 165), 6, 4);
            DrawRight(g, "C:" + FmtT(s.CpuTemp), F7, Color.Orange, 154, 5);
        }

        static void R_N05_OceanSonar(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(2, 12, 10));
            int cx = 80, cy = 48;
            using (var ring = new Pen(Color.FromArgb(70, 0, 230, 140), 1f)) {
                g.DrawEllipse(ring, cx - 16, cy - 16, 32, 32);
                g.DrawEllipse(ring, cx - 30, cy - 30, 60, 60);
                g.DrawEllipse(ring, cx - 42, cy - 42, 84, 84);
                g.DrawLine(ring, cx - 42, cy, cx + 42, cy);
                g.DrawLine(ring, cx, cy - 42, cx, cy + 42);
            }
            double ang = (s.FrameCount * 0.22) % (Math.PI * 2);
            float sx = cx + (float)(Math.Cos(ang) * 42);
            float sy = cy + (float)(Math.Sin(ang) * 42);
            using (var sp = new Pen(Color.FromArgb(220, 40, 255, 160), 2f)) g.DrawLine(sp, cx, cy, sx, sy);
            // Blip tied to ping
            using (var bp = new SolidBrush(Color.Lime)) g.FillEllipse(bp, cx + 18, cy - 14, 4, 4);
            DrawText(g, "SONAR", F6B, Color.Lime, 6, 4);
            DrawRight(g, s.PingMs >= 0 ? s.PingMs + "ms" : "--ms", F6B, Color.Lime, 154, 4);
            DrawText(g, "C:" + FmtT(s.CpuTemp), F6B, C_CYAN, 6, 82);
            DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 154, 82);
        }

        static void R_N06_MoonPhase(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(6, 8, 18));
            double days = (now - new DateTime(2000, 1, 6, 18, 14, 0)).TotalDays % 29.53058867;
            if (days < 0) days += 29.53058867;
            int pct = (int)Math.Round((1.0 - Math.Cos(days / 29.53058867 * Math.PI * 2.0)) * 50.0);
            string name = days < 1.8 ? "YENİ AY" : days < 7.4 ? "HİLAL" : days < 14.8 ? "İLK DÖRDÜN" : days < 16.6 ? "DOLUNAY" : days < 22.1 ? "SON DÖRDÜN" : "KÜÇÜLEN AY";
            int cx = 46, cy = 48, r = 28;
            using (var dk = new SolidBrush(Color.FromArgb(24, 28, 44))) g.FillEllipse(dk, cx - r, cy - r, r * 2, r * 2);
            using (var lt = new SolidBrush(Color.FromArgb(236, 240, 250))) g.FillEllipse(lt, cx - r, cy - r, r * 2, r * 2);
            int shadeOff = (int)Math.Round((days / 29.53058867 - 0.5) * r * 2.2);
            using (var sh = new SolidBrush(Color.FromArgb(6, 8, 18))) g.FillEllipse(sh, cx - r + shadeOff, cy - r - 1, r * 2, r * 2 + 2);
            DrawText(g, "AY FAZI", F6B, C_MUTED, 84, 16);
            DrawText(g, pct + "%", F16, Color.White, 84, 28);
            DrawText(g, name, F6B, C_CYAN, 84, 54);
            DrawText(g, now.ToString("HH:mm"), F8, C_YELLOW, 84, 70);
        }

        static void R_N07_StarfieldWarp(Graphics g, LiveState s, DateTime now) {
            EnsureStars();
            g.Clear(Color.Black);
            float spd = 0.025f + Math.Min(100, s.CpuUsage + s.Wpm / 2) * 0.0008f;
            for (int i = 0; i < _starX.Length; i++) {
                float pz = _starZ[i];
                _starZ[i] -= spd;
                if (_starZ[i] <= 0.05f) { _starZ[i] = 1.0f; pz = 1.0f; }
                float sx1 = 80 + _starX[i] / _starZ[i] * 78;
                float sy1 = 48 + _starY[i] / _starZ[i] * 46;
                float sx0 = 80 + _starX[i] / pz * 78;
                float sy0 = 48 + _starY[i] / pz * 46;
                if (sx1 >= 0 && sx1 <= 160 && sy1 >= 0 && sy1 <= 96) {
                    using (var p = new Pen(i % 3 == 0 ? C_CYAN : Color.White, 1.2f)) g.DrawLine(p, sx0, sy0, sx1, sy1);
                }
            }
            DrawCenter(g, now.ToString("HH:mm"), F16, Color.White, 80, 32);
            DrawCenter(g, "WARP " + s.CpuUsage + "%", F6B, C_CYAN, 80, 62);
        }

        static void R_N08_VolcanoLava(Graphics g, LiveState s, DateTime now) {
            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), Color.FromArgb(24, 6, 8), Color.FromArgb(52, 14, 6), 90f))
                g.FillRectangle(bg, 0, 0, 160, 96);
            int mx = Math.Max(s.CpuTemp, s.GpuTempOk ? s.GpuTemp : 0);
            int h = Math.Max(14, Math.Min(68, mx * 68 / 95));
            double t = s.FrameCount * 0.25;
            var pts = new PointF[18];
            pts[0] = new PointF(0, 96);
            for (int i = 0; i < 16; i++) pts[i + 1] = new PointF(i * 10.67f, 96 - h + (float)(Math.Sin(t + i * 0.7) * 4));
            pts[17] = new PointF(160, 96);
            using (var lv = new LinearGradientBrush(new Rectangle(0, 96 - h - 6, 160, h + 10), Color.FromArgb(255, 210, 40), Color.FromArgb(215, 38, 12), 90f))
                g.FillPolygon(lv, pts);
            DrawText(g, "TERMAL LAV", F6B, Color.Gold, 6, 4);
            DrawRight(g, now.ToString("HH:mm"), F7, Color.White, 154, 4);
            DrawCenter(g, FmtT(mx), F20, Color.White, 80, 18);
            DrawText(g, "C:" + FmtT(s.CpuTemp), F6B, Color.White, 6, 82);
            DrawRight(g, "G:" + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°"), F6B, Color.White, 154, 82);
        }

        static void R_N09_SakuraDrift(Graphics g, LiveState s, DateTime now) {
            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), Color.FromArgb(24, 14, 30), Color.FromArgb(52, 26, 44), 90f))
                g.FillRectangle(bg, 0, 0, 160, 96);
            for (int i = 0; i < 16; i++) {
                int px = (i * 23 + s.FrameCount * 2 + (int)(Math.Sin(s.FrameCount * 0.1 + i) * 6)) % 164 - 2;
                int py = (i * 17 + s.FrameCount) % 100 - 2;
                using (var pb = new SolidBrush(i % 2 == 0 ? Color.FromArgb(255, 175, 205) : Color.FromArgb(255, 130, 175)))
                    g.FillEllipse(pb, px, py, 5, 3);
            }
            DrawCenter(g, now.ToString("HH:mm"), F20, Color.White, 80, 26);
            DrawCenter(g, now.ToString("dd MMM") + " • " + FmtWT(s), F6B, Color.FromArgb(255, 205, 224), 80, 62);
        }

        static void R_N10_DesertSunset(Graphics g, LiveState s, DateTime now) {
            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), Color.FromArgb(46, 18, 56), Color.FromArgb(245, 128, 42), 90f))
                g.FillRectangle(bg, 0, 0, 160, 96);
            using (var sun = new SolidBrush(Color.FromArgb(255, 228, 120))) g.FillEllipse(sun, 58, 22, 44, 44);
            using (var d1 = new SolidBrush(Color.FromArgb(148, 62, 28)))
                g.FillPolygon(d1, new[] { new Point(0, 96), new Point(0, 68), new Point(55, 56), new Point(118, 70), new Point(160, 58), new Point(160, 96) });
            using (var d2 = new SolidBrush(Color.FromArgb(88, 30, 18)))
                g.FillPolygon(d2, new[] { new Point(0, 96), new Point(0, 78), new Point(88, 66), new Point(160, 80), new Point(160, 96) });
            DrawText(g, now.ToString("HH:mm"), F10, Color.White, 8, 6);
            DrawRight(g, FmtWT(s), F10, Color.White, 152, 6);
        }

        // ==================== CAT 13: FOCUS, WORK & FINANCE (B01..B10) ====================
        static void R_B01_MarketTicker(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(8, 12, 18));
            DrawText(g, "CANLI ENDEKS", F6B, C_CYAN, 6, 4); DrawRight(g, now.ToString("HH:mm:ss"), F6B, Color.White, 154, 4);
            DrawTickerRow(g, 19, "CPU", s.CpuUsage + "%", s.CpuTemp + "°C", s.CpuTemp >= 75 ? C_RED : C_GREEN);
            DrawTickerRow(g, 37, "GPU", (s.GpuOk ? s.GpuUsage : 0) + "%", s.GpuTempOk ? s.GpuTemp + "°C" : "--", s.GpuTemp >= 75 ? C_RED : C_GREEN);
            DrawTickerRow(g, 55, "RAM", s.RamPct + "%", string.Format("{0:F1}G", s.RamUsedGb), s.RamPct >= 80 ? C_ORANGE : C_CYAN);
            DrawTickerRow(g, 73, "WPM", s.Wpm.ToString(), "PK:" + s.PeakWpm, C_YELLOW);
        }
        static void DrawTickerRow(Graphics g, int y, string sym, string val, string chg, Color col) {
            DrawGlassCard(g, 5, y, 150, 15, 3, Color.FromArgb(18, 24, 34), Color.FromArgb(38, 48, 68), 30);
            DrawText(g, sym, F6B, Color.White, 10, y + 3);
            DrawCenter(g, val, F6B, col, 82, y + 3);
            DrawRight(g, chg, F6B, col, 149, y + 3);
        }

        static void R_B02_LoadCandles(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(9, 13, 20));
            DrawText(g, "YÜK MUM GRAFİK", F6B, C_GREEN, 6, 4); DrawRight(g, s.CpuUsage + "%", F6B, C_CYAN, 154, 4);
            for (int i = 0; i < 16; i++) {
                int a = s.CpuHist[Math.Min(39, i * 2 + 8)];
                int b = s.CpuHist[Math.Min(39, i * 2 + 9)];
                int hi = Math.Max(a, b) + 6, lo = Math.Max(0, Math.Min(a, b) - 4);
                int x = 10 + i * 9;
                int yHi = 84 - hi * 62 / 100, yLo = 84 - lo * 62 / 100;
                int yA = 84 - a * 62 / 100, yB = 84 - b * 62 / 100;
                Color col = b >= a ? C_GREEN : C_RED;
                using (var p = new Pen(col, 1f)) g.DrawLine(p, x + 2, yHi, x + 2, yLo);
                using (var br = new SolidBrush(col)) g.FillRectangle(br, x, Math.Min(yA, yB), 5, Math.Max(2, Math.Abs(yB - yA)));
            }
            DrawText(g, "G:" + (s.GpuOk ? s.GpuUsage : 0) + "%", F6B, C_MUTED, 6, 84);
            DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 154, 84);
        }

        static void R_B03_ResourceDonut(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(10, 14, 22));
            int cx = 44, cy = 48;
            using (var tr = new Pen(Color.FromArgb(30, 38, 56), 9f)) g.DrawEllipse(tr, cx - 26, cy - 26, 52, 52);
            float a1 = s.CpuUsage * 1.2f, a2 = (s.GpuOk ? s.GpuUsage : 0) * 1.2f, a3 = s.RamPct * 1.2f;
            using (var p1 = new Pen(C_CYAN, 9f)) g.DrawArc(p1, cx - 26, cy - 26, 52, 52, -90, Math.Max(8, a1));
            using (var p2 = new Pen(C_GREEN, 9f)) g.DrawArc(p2, cx - 26, cy - 26, 52, 52, -90 + a1, Math.Max(8, a2));
            using (var p3 = new Pen(C_PURPLE, 9f)) g.DrawArc(p3, cx - 26, cy - 26, 52, 52, -90 + a1 + a2, Math.Max(8, a3));
            DrawCenter(g, s.RamPct + "%", F10, Color.White, cx, cy - 7);
            DrawText(g, "CPU " + s.CpuUsage + "%", F7, C_CYAN, 86, 18);
            DrawText(g, "GPU " + (s.GpuOk ? s.GpuUsage : 0) + "%", F7, C_GREEN, 86, 36);
            DrawText(g, "RAM " + s.RamPct + "%", F7, C_PURPLE, 86, 54);
            DrawText(g, "DSK " + s.DiskUsedPct + "%", F7, C_ORANGE, 86, 72);
        }

        static void R_B04_SprintMatrix(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(10, 14, 22));
            Color pc = s.PomoIsBreak ? (s.PomoIsLongBreak ? C_CYAN : C_GREEN) : Color.FromArgb(255, 86, 86);
            DrawText(g, s.PomoIsBreak ? (s.PomoIsLongBreak ? "UZUN MOLA" : "MOLA") : "ODAK MATRİSİ", F7, pc, 6, 4);
            DrawRight(g, s.PomoCompletedCount + "/10", F7, C_GREEN, 154, 4);
            for (int i = 0; i < 10; i++) {
                int x = 14 + (i % 5) * 28, y = 21 + (i / 5) * 24;
                bool done = i < (s.PomoCompletedCount % 10);
                DrawGlassCard(g, x, y, 22, 19, 4, done ? Color.FromArgb(70, C_GREEN) : C_CARD, done ? C_GREEN : C_LOQ_BRD, 30);
                DrawCenter(g, (i + 1).ToString(), F7, done ? Color.White : C_MUTED, x + 11, y + 3);
            }
            DrawGlassCard(g, 14, 69, 132, 16, 4, Color.FromArgb(30, pc), pc, 0);
            DrawCenter(g, string.Format("{0:D2}:{1:D2} {2}", s.PomoSecLeft / 60, s.PomoSecLeft % 60, s.PomoRunning ? "● AKTİF" : "DURDU"), F7, Color.White, 80, 71);
        }

        static void R_B05_StandupTimer(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(10, 14, 22));
            DrawText(g, "TOPLANTI SAYACI", F6B, C_ORANGE, 6, 5); DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 154, 5);
            DrawCenter(g, string.Format("{0:D2}:{1:00.0}", (int)(s.SwElapsedSec / 60), s.SwElapsedSec % 60), F20, s.SwRunning ? C_GREEN : Color.White, 80, 26);
            DrawCenter(g, "TUR: " + s.SwLastLap, F7, C_CYAN, 80, 62);
            DrawGlowingBar(g, 12, 80, 136, 7, (int)((s.SwElapsedSec % 60) * 100 / 60), s.SwRunning ? C_GREEN : C_MUTED);
        }

        static void R_B06_DeepWorkGauge(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(8, 12, 20));
            int score = Math.Max(0, Math.Min(100, s.Wpm + (s.PomoRunning ? 35 : 0) + (s.MediaPlaying ? 10 : 0)));
            using (var tr = new Pen(Color.FromArgb(30, 40, 58), 7f)) g.DrawArc(tr, 40, 16, 80, 80, 180, 180);
            Color col = score >= 70 ? C_GREEN : score >= 35 ? C_CYAN : C_ORANGE;
            using (var fg = new Pen(col, 7f)) g.DrawArc(fg, 40, 16, 80, 80, 180, score * 1.8f);
            DrawCenter(g, score.ToString(), F20, Color.White, 80, 40);
            DrawCenter(g, "DERİN ODAK", F6B, col, 80, 74);
            DrawText(g, s.Wpm + "W", F6B, C_YELLOW, 6, 6); DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 154, 6);
        }

        static void R_B07_KeystrokeQuota(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(10, 13, 22));
            int pct = Math.Min(100, s.DailyKeys * 100 / 10000);
            DrawText(g, "GÜNLÜK TUŞ HEDEFİ", F6B, C_CYAN, 6, 6);
            DrawRight(g, pct + "%", F8, C_GREEN, 154, 5);
            DrawCenter(g, s.DailyKeys.ToString("N0"), F20, Color.White, 80, 26);
            DrawGlowingBar(g, 10, 62, 140, 12, pct, pct >= 100 ? C_GREEN : C_CYAN);
            DrawText(g, "HEDEF: 10.000", F6B, C_MUTED, 10, 80);
            DrawRight(g, "PK " + s.PeakWpm, F6B, C_YELLOW, 150, 80);
        }

        static void R_B08_BreathingPacer(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(6, 14, 22));
            int phase = (now.Second / 4) % 4; // 4-4-4-4 Box Breathing
            float p = (now.Second % 4 + now.Millisecond / 1000f) / 4f;
            float rad = phase == 0 ? (14 + p * 20) : phase == 1 ? 34 : phase == 2 ? (34 - p * 20) : 14;
            string lbl = phase == 0 ? "NEFES AL" : phase == 1 ? "TUT" : phase == 2 ? "NEFES VER" : "DİNLEN";
            Color col = phase == 0 ? C_CYAN : phase == 1 ? C_GREEN : phase == 2 ? C_PURPLE : C_MUTED;
            using (var gb = new SolidBrush(Color.FromArgb(55, col))) g.FillEllipse(gb, 80 - rad, 44 - rad, rad * 2, rad * 2);
            using (var gp = new Pen(col, 2f)) g.DrawEllipse(gp, 80 - rad, 44 - rad, rad * 2, rad * 2);
            DrawCenter(g, lbl, F7, Color.White, 80, 39);
            DrawCenter(g, now.ToString("HH:mm"), F6B, C_MUTED, 80, 82);
        }

        static void R_B09_HydrationTracker(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(6, 14, 24));
            int pct = 100 - (now.Minute * 100 / 60);
            int wh = Math.Max(8, pct * 62 / 100);
            DrawGlassCard(g, 52, 16, 56, 66, 8, Color.FromArgb(14, 22, 34), C_CYAN, 40);
            using (var wb = new SolidBrush(Color.FromArgb(175, 0, 185, 255))) FillRoundRect(g, wb, 55, 80 - wh, 50, wh, 5);
            DrawCenter(g, "SU İÇ!", F7, Color.White, 80, 40);
            DrawText(g, "SU ZAMANI", F6B, C_CYAN, 6, 4);
            DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 154, 4);
            DrawCenter(g, (60 - now.Minute) + " DK KALDI", F6B, C_MUTED, 80, 84);
        }

        static void R_B10_DailyScorecard(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(10, 14, 22));
            DrawText(g, "GÜNLÜK ÖZET", F7, C_YELLOW, 8, 5); DrawRight(g, now.ToString("dd.MM"), F7, C_MUTED, 152, 5);
            DrawTickerRow(g, 20, "TUŞ", s.DailyKeys.ToString(), "PK:" + s.PeakWpm, C_CYAN);
            DrawTickerRow(g, 38, "POMO", s.PomoCompletedCount.ToString(), s.PomoRunning ? "AKTİF" : "BEKLE", C_GREEN);
            DrawTickerRow(g, 56, "HAVA", FmtWT(s), ShortCity(s.WeatherCity), C_ORANGE);
            DrawTickerRow(g, 74, "PİL", s.KbBatteryPct >= 0 ? s.KbBatteryPct + "%" : "--", s.IsWireless24G ? "2.4G" : "USB", C_PURPLE);
        }

        // ==================== CAT 14: PIXEL ART & ARCADE (A01..A10) ====================
        static void R_A01_SpaceInvaders(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.Black);
            int offX = (int)(Math.Sin(s.FrameCount * 0.25) * 14);
            Color[] cols = { Color.Magenta, Color.Cyan, Color.Lime };
            for (int r = 0; r < 3; r++)
                for (int c = 0; c < 8; c++) {
                    int x = 22 + c * 15 + offX, y = 14 + r * 14;
                    using (var b = new SolidBrush(cols[r])) {
                        g.FillRectangle(b, x + 2, y, 6, 6);
                        g.FillRectangle(b, x, y + 2, 10, 3);
                        g.FillRectangle(b, x + 1, y + 6, 2, 2);
                        g.FillRectangle(b, x + 7, y + 6, 2, 2);
                    }
                }
            int shipX = 76 + (int)(Math.Sin(s.FrameCount * 0.35) * 44);
            using (var sb = new SolidBrush(Color.White)) { g.FillRectangle(sb, shipX, 82, 10, 5); g.FillRectangle(sb, shipX + 4, 78, 2, 4); }
            int by = 74 - ((s.FrameCount * 7) % 66);
            g.FillRectangle(Brushes.Yellow, shipX + 4, by, 2, 6);
            DrawText(g, "SCORE " + (s.DailyKeys + s.FrameCount), F55, Color.White, 4, 2);
        }

        static void R_A02_TetrisStack(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(6, 8, 16));
            g.DrawRectangle(Pens.DimGray, 44, 4, 72, 88);
            Color[] tc = { Color.Cyan, Color.Orange, Color.Yellow, Color.Magenta, Color.Lime, Color.Red };
            for (int i = 0; i < 18; i++) {
                int bx = 46 + (i % 7) * 10, by = 82 - (i / 7) * 10;
                using (var b = new SolidBrush(tc[i % tc.Length])) g.FillRectangle(b, bx, by, 9, 9);
            }
            int fy = 8 + ((s.FrameCount * 4) % 52);
            using (var fb = new SolidBrush(Color.Cyan)) { g.FillRectangle(fb, 66, fy, 9, 9); g.FillRectangle(fb, 76, fy, 9, 9); g.FillRectangle(fb, 66, fy + 10, 9, 9); g.FillRectangle(fb, 76, fy + 10, 9, 9); }
            DrawText(g, "LVL", F6B, C_MUTED, 6, 12); DrawText(g, (1 + s.CpuUsage / 10).ToString(), F10, C_CYAN, 6, 24);
            DrawText(g, now.ToString("HH:mm"), F7, Color.White, 122, 12);
        }

        static void R_A03_PongRally(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.Black);
            for (int y = 4; y < 92; y += 8) g.FillRectangle(Brushes.DimGray, 79, y, 2, 4);
            float t = s.FrameCount * 0.22f;
            int bx = 80 + (int)(Math.Sin(t) * 62);
            int by = 48 + (int)(Math.Cos(t * 1.47f) * 36);
            g.FillRectangle(Brushes.White, 6, Math.Max(4, Math.Min(70, by - 11)), 4, 22);
            g.FillRectangle(Brushes.White, 150, Math.Max(4, Math.Min(70, by - 11)), 4, 22);
            g.FillRectangle(Brushes.Cyan, bx - 3, by - 3, 6, 6);
            DrawCenter(g, s.CpuTemp + "   " + (s.GpuTempOk ? s.GpuTemp.ToString() : "--"), F10, Color.White, 80, 6);
        }

        static void R_A04_SnakeAi(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(4, 12, 8));
            g.DrawRectangle(new Pen(Color.FromArgb(45, 0, 255, 130)), 4, 4, 152, 88);
            for (int i = 0; i < 8; i++) {
                int t = s.FrameCount - i * 2;
                int sx = 80 + (int)(Math.Sin(t * 0.14) * 52);
                int sy = 48 + (int)(Math.Sin(t * 0.28) * 26);
                using (var b = new SolidBrush(i == 0 ? Color.Lime : Color.FromArgb(0, 185 - i * 16, 90)))
                    g.FillRectangle(b, sx - 3, sy - 3, 7, 7);
            }
            g.FillRectangle(Brushes.OrangeRed, 120, 24, 6, 6);
            DrawText(g, "SNAKE", F55, Color.Lime, 8, 8);
            DrawRight(g, now.ToString("HH:mm"), F55, Color.White, 152, 8);
        }

        static void R_A05_BreakoutBricks(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.Black);
            Color[] bc = { Color.Red, Color.Orange, Color.Yellow, Color.LimeGreen };
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 10; c++) {
                    if ((r + c + s.FrameCount / 18) % 11 == 0) continue;
                    using (var b = new SolidBrush(bc[r])) g.FillRectangle(b, 5 + c * 15, 10 + r * 8, 13, 6);
                }
            int px = 66 + (int)(Math.Sin(s.FrameCount * 0.26) * 48);
            g.FillRectangle(Brushes.Cyan, px, 84, 28, 4);
            int bx = px + 12, by = 78 - Math.Abs((int)(Math.Sin(s.FrameCount * 0.35) * 38));
            g.FillRectangle(Brushes.White, bx, by, 4, 4);
        }

        static void R_A06_FlappyCyber(Graphics g, LiveState s, DateTime now) {
            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), Color.FromArgb(14, 18, 44), Color.FromArgb(28, 16, 52), 90f))
                g.FillRectangle(bg, 0, 0, 160, 96);
            int px = 160 - ((s.FrameCount * 4) % 190);
            using (var pp = new SolidBrush(Color.FromArgb(0, 225, 145))) {
                g.FillRectangle(pp, px, 0, 18, 30);
                g.FillRectangle(pp, px, 66, 18, 30);
            }
            int by = 44 + (int)(Math.Sin(s.FrameCount * 0.3) * 10);
            using (var bb = new SolidBrush(Color.Gold)) g.FillEllipse(bb, 36, by, 12, 10);
            g.FillRectangle(Brushes.OrangeRed, 46, by + 4, 4, 3);
            DrawText(g, now.ToString("HH:mm"), F6B, Color.White, 6, 4);
        }

        static void R_A07_PixelAquarium(Graphics g, LiveState s, DateTime now) {
            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), Color.FromArgb(4, 34, 62), Color.FromArgb(2, 16, 36), 90f))
                g.FillRectangle(bg, 0, 0, 160, 96);
            int fx1 = (s.FrameCount * 2) % 180 - 16;
            int fx2 = 160 - ((s.FrameCount * 3 + 50) % 190);
            DrawAquaFish(g, fx1, 32, Color.Orange, true);
            DrawAquaFish(g, fx2, 62, Color.Cyan, false);
            for (int i = 0; i < 6; i++) {
                int bx = 24 + i * 24, by = 88 - ((s.FrameCount * 2 + i * 14) % 80);
                g.DrawEllipse(Pens.LightCyan, bx, by, 4, 4);
            }
            DrawText(g, now.ToString("HH:mm"), F6B, Color.White, 6, 4);
        }
        static void DrawAquaFish(Graphics g, int x, int y, Color col, bool right) {
            using (var b = new SolidBrush(col)) {
                g.FillEllipse(b, x, y, 14, 8);
                if (right) g.FillPolygon(b, new[] { new Point(x, y + 4), new Point(x - 6, y), new Point(x - 6, y + 8) });
                else g.FillPolygon(b, new[] { new Point(x + 14, y + 4), new Point(x + 20, y), new Point(x + 20, y + 8) });
            }
            g.FillRectangle(Brushes.Black, right ? x + 10 : x + 3, y + 2, 2, 2);
        }

        static void R_A08_DeskPet(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(14, 18, 28));
            string mood = s.Wpm > 40 ? "HIZLI!" : s.Wpm > 0 ? "MUTLU" : "UYKU zZ";
            int bounce = s.Wpm > 0 ? ((s.FrameCount % 2) * 3) : 0;
            using (var p = new SolidBrush(Color.FromArgb(130, 225, 255))) {
                FillRoundRect(g, p, 58, 28 - bounce, 44, 38, 12);
                g.FillPolygon(p, new[] { new Point(62, 32 - bounce), new Point(66, 16 - bounce), new Point(76, 30 - bounce) });
                g.FillPolygon(p, new[] { new Point(98, 32 - bounce), new Point(94, 16 - bounce), new Point(84, 30 - bounce) });
            }
            g.FillRectangle(Brushes.Black, 70, 42 - bounce, 4, s.Wpm > 0 ? 5 : 2);
            g.FillRectangle(Brushes.Black, 86, 42 - bounce, 4, s.Wpm > 0 ? 5 : 2);
            DrawCenter(g, mood, F7, C_YELLOW, 80, 72);
            DrawRight(g, s.Wpm + " WPM", F6B, C_CYAN, 154, 6);
        }

        static void R_A09_ArcadeCabinet(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(12, 6, 22));
            DrawGlassCard(g, 26, 4, 108, 16, 4, Color.FromArgb(65, 255, 45, 160), Color.Magenta, 60);
            DrawCenter(g, "X68 ARCADE", F7, Color.White, 80, 7);
            DrawGlassCard(g, 30, 24, 100, 56, 6, Color.Black, Color.Cyan, 50);
            int p = (s.FrameCount * 5) % 86;
            using (var b = new SolidBrush(Color.Lime)) g.FillRectangle(b, 36 + p, 48, 8, 8);
            DrawCenter(g, "INSERT COIN", F6B, (s.FrameCount / 4) % 2 == 0 ? Color.Yellow : Color.Black, 80, 82);
        }

        static void R_A10_FireplaceCat(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(14, 10, 12));
            DrawGlassCard(g, 18, 22, 62, 58, 6, Color.FromArgb(30, 14, 10), Color.FromArgb(165, 78, 32), 40);
            int fl = (int)(Math.Sin(s.FrameCount * 0.6) * 4);
            using (var f = new SolidBrush(Color.OrangeRed)) g.FillPolygon(f, new[] { new Point(32, 74), new Point(49, 40 + fl), new Point(66, 74) });
            using (var f2 = new SolidBrush(Color.Yellow)) g.FillPolygon(f2, new[] { new Point(39, 74), new Point(49, 50 - fl / 2), new Point(59, 74) });
            // Sleeping pixel cat
            using (var cat = new SolidBrush(Color.FromArgb(220, 200, 180))) {
                g.FillEllipse(cat, 96, 56, 36, 22);
                g.FillEllipse(cat, 118, 48, 18, 16);
            }
            DrawText(g, "zZ", F7, Color.LightGray, 134, 34 - (s.FrameCount % 6));
            DrawText(g, now.ToString("HH:mm"), F7, Color.White, 6, 4);
        }

        // ==================== CAT 15: HARDWARE DIAGNOSTICS & SYSTEM PRO (D01..D10) ====================
        static void R_D01_HardwarePassport(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(9, 13, 22));
            DrawText(g, "X68 PASAPORT", F6B, C_CYAN, 6, 4);
            DrawRight(g, s.MacModeOn ? "MAC" : "WIN", F6B, s.MacModeOn ? Color.Plum : C_CYAN, 154, 4);
            DrawTickerRow(g, 19, "WIN TUŞ", s.WinLockOn ? "KİLİTLİ" : "AÇIK", s.CapsLockOn ? "CAPS" : "", s.WinLockOn ? C_RED : C_GREEN);
            DrawTickerRow(g, 37, "CPU/GPU", FmtT(s.CpuTemp), s.GpuTempOk ? FmtT(s.GpuTemp) : "--°", C_CYAN);
            DrawTickerRow(g, 55, "RAM/DSK", s.RamPct + "%", s.DiskUsedPct + "%", C_PURPLE);
            DrawTickerRow(g, 73, "BAĞLANTI", s.IsWireless24G ? "2.4G" : "USB", s.KbBatteryPct >= 0 ? s.KbBatteryPct + "%" : "--", C_YELLOW);
        }

        static void R_D02_ThermalHeatmap(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(8, 10, 16));
            int baseT = Math.Max(30, Math.Max(s.CpuTemp, s.GpuTempOk ? s.GpuTemp : 30));
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 8; c++) {
                    int t = baseT + (int)(Math.Sin(s.FrameCount * 0.2 + r + c) * 10) - 8;
                    Color col = t >= 80 ? C_RED : t >= 65 ? C_ORANGE : t >= 50 ? C_YELLOW : C_CYAN;
                    using (var b = new SolidBrush(Color.FromArgb(185, col))) g.FillRectangle(b, 8 + c * 18, 18 + r * 15, 16, 13);
                }
            DrawText(g, "ISI HARİTASI", F6B, Color.White, 6, 4);
            DrawRight(g, FmtT(baseT), F7, HeatColor(baseT), 154, 4);
            DrawText(g, "C:" + FmtT(s.CpuTemp), F6B, C_CYAN, 6, 82);
            DrawRight(g, "G:" + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°"), F6B, C_GREEN, 154, 82);
        }

        static void R_D03_CpuGpuSplitDial(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(10, 14, 22));
            DrawMiniDial(g, 42, 48, 28, s.CpuUsage, HeatColor(s.CpuTemp), "CPU", FmtT(s.CpuTemp));
            DrawMiniDial(g, 118, 48, 28, s.GpuOk ? s.GpuUsage : 0, GpuHeatColor(s.GpuTemp), "GPU", s.GpuTempOk ? FmtT(s.GpuTemp) : "--°");
            DrawCenter(g, now.ToString("HH:mm"), F6B, C_MUTED, 80, 6);
        }
        static void DrawMiniDial(Graphics g, int cx, int cy, int r, int pct, Color col, string lbl, string val) {
            using (var tr = new Pen(Color.FromArgb(30, 38, 56), 5f)) g.DrawArc(tr, cx - r, cy - r, r * 2, r * 2, 135, 270);
            using (var fg = new Pen(col, 5f)) g.DrawArc(fg, cx - r, cy - r, r * 2, r * 2, 135, Math.Max(4, pct * 2.7f));
            DrawCenter(g, val, F10, Color.White, cx, cy - 6);
            DrawCenter(g, lbl, F6B, col, cx, cy + 16);
        }

        static void R_D04_MemorySlabMap(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(8, 12, 20));
            DrawText(g, "RAM " + s.RamPct + "%", F7, C_PURPLE, 6, 5);
            DrawRight(g, string.Format("{0:F1}/{1:F0}G", s.RamUsedGb, s.RamTotalGb), F6B, Color.White, 154, 6);
            int filled = s.RamPct * 40 / 100;
            for (int i = 0; i < 40; i++) {
                int x = 10 + (i % 10) * 14, y = 24 + (i / 10) * 14;
                using (var b = new SolidBrush(i < filled ? C_PURPLE : Color.FromArgb(24, 30, 46))) g.FillRectangle(b, x, y, 12, 11);
            }
            DrawText(g, "VRAM " + FmtVram(s), F6B, C_CYAN, 6, 82);
        }

        static void R_D05_DiskRadar(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(8, 12, 20));
            DrawMiniDial(g, 48, 50, 28, s.DiskUsedPct, s.DiskUsedPct >= 85 ? C_RED : C_ORANGE, s.SystemDriveLetter, s.DiskUsedPct + "%");
            DrawText(g, "BOŞ ALAN", F6B, C_MUTED, 90, 22);
            DrawText(g, string.Format("{0:F0} GB", s.DiskFreeGb), F13, Color.White, 90, 36);
            DrawText(g, "RAM " + s.RamPct + "%", F6B, C_PURPLE, 90, 62);
            DrawText(g, now.ToString("HH:mm"), F6B, C_CYAN, 90, 76);
        }

        static void R_D06_NetWaterfall(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(8, 12, 20));
            DrawText(g, string.Format("↓ {0:F1} MB/s", s.NetDownMBps), F7, C_CYAN, 6, 6);
            DrawRight(g, string.Format("↑ {0:F1}", s.NetUpMBps), F7, C_GREEN, 154, 6);
            for (int i = 0; i < 40; i++) {
                int h = Math.Min(48, Math.Max(2, s.PingHist[i] / 2));
                using (var p = new Pen(C_CYAN, 2f)) g.DrawLine(p, 10 + i * 3.6f, 76, 10 + i * 3.6f, 76 - h);
            }
            DrawText(g, "PING: " + (s.PingMs >= 0 ? s.PingMs + "ms" : "--"), F6B, C_YELLOW, 6, 82);
            DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 154, 82);
        }

        static void R_D07_PowerFlow(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(8, 12, 20));
            DrawText(g, s.OnAcPower ? "⚡ AC GÜÇ" : "PİL MODU", F7, s.OnAcPower ? C_GREEN : C_ORANGE, 6, 5);
            DrawRight(g, s.HasBattery ? s.BatteryPct + "%" : "MASAÜSTÜ", F7, Color.White, 154, 5);
            DrawGlassCard(g, 8, 28, 42, 34, 5, C_CARD, s.OnAcPower ? C_GREEN : C_MUTED, 30);
            DrawCenter(g, s.OnAcPower ? "PRİZ" : "PİL", F7, Color.White, 29, 39);
            DrawGlassCard(g, 110, 28, 42, 34, 5, C_CARD, C_CYAN, 30);
            DrawCenter(g, FmtW(s), F7, C_ORANGE, 131, 39);
            int dx = 56 + ((s.FrameCount * 4) % 46);
            using (var ln = new Pen(Color.FromArgb(55, 80, 120), 2f)) g.DrawLine(ln, 52, 45, 108, 45);
            using (var dt = new SolidBrush(C_GREEN)) g.FillEllipse(dt, dx, 42, 6, 6);
            DrawCenter(g, "C:" + FmtT(s.CpuTemp) + " • G:" + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°"), F6B, C_MUTED, 80, 76);
        }

        static void R_D08_ActiveWindowInsp(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(10, 14, 22));
            DrawText(g, "AKTİF PENCERE", F6B, C_CYAN, 6, 5);
            DrawRight(g, s.KbLayoutCode, F6B, C_YELLOW, 154, 5);
            string app = string.IsNullOrEmpty(s.ActiveProcessName) ? "Masaüstü" : s.ActiveProcessName.ToUpperInvariant();
            DrawGlassCard(g, 6, 20, 148, 28, 5, C_CARD, C_LOQ_BRD, 40);
            DrawCenter(g, ClipPx(g, app, F10, 138), F10, Color.White, 80, 26);
            DrawTickerRow(g, 54, "OS", s.MacModeOn ? "macOS" : "Windows", s.WinLockOn ? "WIN LOCK" : "WIN OK", s.WinLockOn ? C_RED : C_GREEN);
            DrawTickerRow(g, 72, "CAPS", s.CapsLockOn ? "AÇIK" : "KAPALI", s.NumLockOn ? "NUM ON" : "NUM OFF", s.CapsLockOn ? C_YELLOW : C_MUTED);
        }

        static void R_D09_FanCurve(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(8, 12, 20));
            DrawText(g, "FAN EĞRİSİ", F6B, C_CYAN, 6, 4);
            DrawRight(g, string.Format("{0}/{1}", s.Fan1Rpm, s.Fan2Rpm), F6B, C_GREEN, 154, 4);
            using (var gp = new Pen(Color.FromArgb(28, 38, 56), 1f)) {
                g.DrawRectangle(gp, 10, 20, 140, 56);
            }
            var pts = new PointF[] { new PointF(10, 74), new PointF(46, 66), new PointF(84, 50), new PointF(118, 32), new PointF(150, 22) };
            using (var p = new Pen(C_CYAN, 2f)) g.DrawLines(p, pts);
            int tx = 10 + Math.Max(0, Math.Min(140, (s.CpuTemp - 30) * 140 / 65));
            int ty = 74 - Math.Max(0, Math.Min(52, (s.CpuTemp - 30) * 52 / 65));
            using (var b = new SolidBrush(C_ORANGE)) g.FillEllipse(b, tx - 4, ty - 4, 8, 8);
            DrawText(g, "CPU " + FmtT(s.CpuTemp), F6B, HeatColor(s.CpuTemp), 8, 81);
            DrawRight(g, ShortThermal(s.ThermalMode), F6B, ThermalCol(s.ThermalMode), 152, 81);
        }

        static void R_D10_SystemEcg(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(4, 12, 10));
            DrawText(g, "SİSTEM EKG", F6B, Color.Lime, 6, 4);
            DrawRight(g, s.CpuUsage + "% • " + FmtT(s.CpuTemp), F6B, C_CYAN, 154, 4);
            using (var p = new Pen(Color.Lime, 1.8f)) {
                float px = 4, py = 54;
                for (int i = 0; i < 40; i++) {
                    float nx = 4 + i * 3.85f;
                    int v = s.CpuHist[i];
                    float spike = (i == 22 || i == 34) ? -(16 + v / 4) : (i == 23 ? 10 : 0);
                    float ny = 54 - (v - 40) * 0.25f + spike;
                    g.DrawLine(p, px, py, nx, ny);
                    px = nx; py = ny;
                }
            }
            DrawText(g, "GPU " + (s.GpuOk ? s.GpuUsage : 0) + "%", F6B, C_GREEN, 6, 82);
            DrawRight(g, now.ToString("HH:mm:ss"), F6B, Color.White, 154, 82);
        }
    }
}
