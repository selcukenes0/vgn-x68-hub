using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace VgnX68Hub {
    public static partial class LiveRenderers {
        static void RenderPart4(int mode, Graphics g, LiveState s, DateTime now) {
            switch (mode) {
                // Cat 16: Cinematic & Cyber HUD (150-159 — C01..C10)
                case 150: R_C01_BladeRunnerRain(g, s, now); break;
                case 151: R_C02_TronLightTrails(g, s, now); break;
                case 152: R_C03_ArcReactorCore(g, s, now); break;
                case 153: R_C04_HackerTerminal(g, s, now); break;
                case 154: R_C05_HoloWireGlobe(g, s, now); break;
                case 155: R_C06_CrtOscilloscope(g, s, now); break;
                case 156: R_C07_StarshipBridge(g, s, now); break;
                case 157: R_C08_NeonSignalTower(g, s, now); break;
                case 158: R_C09_QuantumWaves(g, s, now); break;
                case 159: R_C10_CyberBarcode(g, s, now); break;
                // Cat 17: Lifestyle & Aesthetic (160-169 — L01..L10)
                case 160: R_L01_CoffeeSteamClock(g, s, now); break;
                case 161: R_L02_LofiNightDesk(g, s, now); break;
                case 162: R_L03_ZenRipples(g, s, now); break;
                case 163: R_L04_CafeVinyl(g, s, now); break;
                case 164: R_L05_BosphorusSkyline(g, s, now); break;
                case 165: R_L06_SnowyCabin(g, s, now); break;
                case 166: R_L07_WinterWindow(g, s, now); break;
                case 167: R_L08_RainDropRipple(g, s, now); break;
                case 168: R_L09_SunriseGradient(g, s, now); break;
                case 169: R_L10_BauhausArt(g, s, now); break;
                case 170: R_C11_RetroCassette(g, s, now); break;
                case 171: R_L11_MinimalOrbitClock(g, s, now); break;
                default: R_C01_BladeRunnerRain(g, s, now); break;
            }
        }

        // ==================== CAT 16: CINEMATIC & CYBER HUD (C01..C10) ====================
        static void R_C01_BladeRunnerRain(Graphics g, LiveState s, DateTime now) {
            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), Color.FromArgb(6, 12, 26), Color.FromArgb(32, 10, 38), 90f))
                g.FillRectangle(bg, 0, 0, 160, 96);
            using (var rp = new Pen(Color.FromArgb(115, 0, 225, 255), 1f)) {
                for (int i = 0; i < 20; i++) {
                    int rx = (i * 17 + s.FrameCount * 2) % 160, ry = (i * 23 + s.FrameCount * 6) % 100 - 4;
                    g.DrawLine(rp, rx, ry, rx - 3, ry + 8);
                }
            }
            DrawText(g, "2049 // X68", F6B, Color.FromArgb(255, 65, 160), 6, 5);
            DrawRight(g, now.ToString("HH:mm"), F13, C_CYAN, 154, 4);
            DrawGlassCard(g, 6, 62, 148, 28, 4, Color.FromArgb(175, 10, 14, 26), Color.FromArgb(120, 255, 65, 160), 30);
            DrawText(g, "CPU " + FmtT(s.CpuTemp) + " " + s.CpuUsage + "%", F6B, C_CYAN, 12, 71);
            DrawRight(g, "GPU " + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°"), F6B, Color.HotPink, 148, 71);
        }

        static void R_C02_TronLightTrails(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(4, 6, 14));
            using (var gp = new Pen(Color.FromArgb(32, 0, 180, 255), 1f)) {
                for (int x = 0; x <= 160; x += 20) g.DrawLine(gp, x, 54, 80 + (x - 80) * 2, 96);
                for (int y = 54; y <= 96; y += 10) g.DrawLine(gp, 0, y, 160, y);
            }
            int tx1 = (s.FrameCount * 6) % 160;
            using (var p1 = new Pen(C_CYAN, 2.5f)) g.DrawLine(p1, Math.Max(0, tx1 - 36), 44, tx1, 44);
            using (var p2 = new Pen(C_ORANGE, 2.5f)) g.DrawLine(p2, 160 - tx1, 28, Math.Min(160, 196 - tx1), 28);
            DrawCenter(g, now.ToString("HH:mm"), F16, Color.White, 80, 6);
            DrawCenter(g, "TRON // GRID", F6B, C_CYAN, 80, 74);
        }

        static void R_C03_ArcReactorCore(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(4, 10, 18));
            int cx = 80, cy = 48;
            using (var g1 = new SolidBrush(Color.FromArgb(55, 0, 212, 255))) g.FillEllipse(g1, cx - 38, cy - 38, 76, 76);
            using (var p1 = new Pen(C_CYAN, 3f)) g.DrawEllipse(p1, cx - 30, cy - 30, 60, 60);
            for (int i = 0; i < 8; i++) {
                double a = (i * 45 + s.FrameCount * 6) * Math.PI / 180.0;
                using (var sp = new Pen(Color.White, 2f))
                    g.DrawLine(sp, cx + (float)(Math.Cos(a) * 16), cy + (float)(Math.Sin(a) * 16), cx + (float)(Math.Cos(a) * 28), cy + (float)(Math.Sin(a) * 28));
            }
            using (var core = new SolidBrush(Color.FromArgb(220, 250, 255))) g.FillEllipse(core, cx - 10, cy - 10, 20, 20);
            DrawText(g, "MK-85", F6B, C_CYAN, 6, 4);
            DrawRight(g, s.CpuUsage + "%", F7, Color.White, 154, 4);
            DrawText(g, FmtT(s.CpuTemp), F7, C_CYAN, 6, 80);
            DrawRight(g, now.ToString("HH:mm"), F7, Color.White, 154, 80);
        }

        static void R_C04_HackerTerminal(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(3, 10, 5));
            DrawText(g, "root@x68:~$ sysmon", F6B, Color.Lime, 6, 5);
            DrawText(g, "> cpu : " + s.CpuUsage + "%  " + FmtT(s.CpuTemp), F6B, Color.FromArgb(110, 255, 130), 6, 22);
            DrawText(g, "> gpu : " + (s.GpuOk ? s.GpuUsage : 0) + "%  " + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--"), F6B, Color.FromArgb(110, 255, 130), 6, 36);
            DrawText(g, "> ram : " + s.RamPct + "%  " + string.Format("{0:F1}G", s.RamUsedGb), F6B, Color.FromArgb(110, 255, 130), 6, 50);
            DrawText(g, "> net : " + (s.PingMs >= 0 ? s.PingMs + "ms" : "offline"), F6B, Color.FromArgb(110, 255, 130), 6, 64);
            DrawText(g, "> " + now.ToString("HH:mm:ss") + (s.FrameCount % 2 == 0 ? " _" : ""), F6B, Color.Lime, 6, 78);
        }

        static void R_C05_HoloWireGlobe(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(5, 12, 22));
            int cx = 48, cy = 48, r = 30;
            using (var p = new Pen(Color.FromArgb(170, 0, 220, 255), 1.2f)) {
                g.DrawEllipse(p, cx - r, cy - r, r * 2, r * 2);
                g.DrawEllipse(p, cx - r, cy - 12, r * 2, 24);
                int w = Math.Max(4, (int)(Math.Abs(Math.Cos(s.FrameCount * 0.14)) * r * 2));
                g.DrawEllipse(p, cx - w / 2, cy - r, w, r * 2);
            }
            DrawText(g, "HOLOGRAM", F6B, C_CYAN, 88, 16);
            DrawText(g, now.ToString("HH:mm"), F13, Color.White, 88, 30);
            DrawText(g, ShortCity(s.WeatherCity), F6B, C_MUTED, 88, 56);
            DrawText(g, FmtWT(s), F8, C_ORANGE, 88, 70);
        }

        static void R_C06_CrtOscilloscope(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(4, 16, 10));
            using (var gp = new Pen(Color.FromArgb(26, 0, 255, 120), 1f)) {
                for (int x = 0; x < 160; x += 16) g.DrawLine(gp, x, 0, x, 96);
                for (int y = 0; y < 96; y += 16) g.DrawLine(gp, 0, y, 160, y);
            }
            var pts = new PointF[40];
            float amp = 10f + s.AudioPeak * 28f;
            for (int i = 0; i < 40; i++) pts[i] = new PointF(i * 4.1f, 48 + (float)(Math.Sin(i * 0.45 + s.FrameCount * 0.5) * amp));
            using (var p = new Pen(Color.Lime, 2f)) g.DrawLines(p, pts);
            DrawText(g, "OSC 30Hz", F6B, Color.Lime, 6, 4);
            DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 154, 4);
        }

        static void R_C07_StarshipBridge(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(8, 10, 18));
            using (var p = new Pen(Color.FromArgb(80, 0, 212, 255), 1.5f)) {
                g.DrawPolygon(p, new[] { new Point(6, 18), new Point(44, 18), new Point(54, 6), new Point(106, 6), new Point(116, 18), new Point(154, 18), new Point(154, 88), new Point(6, 88) });
            }
            DrawCenter(g, now.ToString("HH:mm"), F16, Color.White, 80, 20);
            DrawText(g, "KALKAN " + (100 - s.CpuUsage) + "%", F6B, C_CYAN, 14, 66);
            DrawRight(g, "GÜÇ " + FmtW(s), F6B, C_ORANGE, 146, 66);
        }

        static void R_C08_NeonSignalTower(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(10, 8, 22));
            for (int i = 0; i < 4; i++) {
                int r = 12 + i * 10 + (s.FrameCount % 6);
                using (var p = new Pen(Color.FromArgb(Math.Max(20, 190 - i * 40), 0, 235, 255), 1.6f))
                    g.DrawArc(p, 80 - r, 48 - r, r * 2, r * 2, 215, 110);
            }
            using (var tb = new SolidBrush(Color.HotPink)) g.FillPolygon(tb, new[] { new Point(80, 44), new Point(70, 92), new Point(90, 92) });
            DrawText(g, "PING 1.1.1.1", F55, C_MUTED, 8, 8); DrawText(g, s.PingMs >= 0 ? s.PingMs + "ms" : "--", F10, C_GREEN, 8, 22);
            DrawRight(g, now.ToString("HH:mm"), F8, Color.White, 152, 8);
        }

        static void R_C09_QuantumWaves(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(6, 8, 20));
            for (int w = 0; w < 3; w++) {
                var pts = new PointF[40];
                Color col = w == 0 ? C_CYAN : w == 1 ? Color.Magenta : C_GREEN;
                for (int i = 0; i < 40; i++) pts[i] = new PointF(i * 4.1f, 48 + (float)(Math.Sin(i * 0.25 + s.FrameCount * 0.25 + w * 2.1) * (18 - w * 4)));
                using (var p = new Pen(col, 1.8f)) g.DrawLines(p, pts);
            }
            DrawText(g, "KUANTUM", F6B, C_CYAN, 6, 4); DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 154, 4);
        }

        static void R_C10_CyberBarcode(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(14, 16, 22));
            DrawText(g, now.ToString("HH:mm:ss"), F20, Color.FromArgb(255, 225, 35), 6, 10);
            for (int x = 8; x < 152; x += 4) {
                int w = ((x * 7 + now.Minute) % 3 == 0) ? 3 : 1;
                g.FillRectangle(Brushes.White, x, 58, w, 24);
            }
            DrawCenter(g, "VGN // X68 // " + FmtT(s.CpuTemp), F6B, C_CYAN, 80, 84);
        }

        // ==================== CAT 17: LIFESTYLE & AESTHETIC (L01..L10) ====================
        static void R_L01_CoffeeSteamClock(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(20, 14, 12));
            using (var cup = new SolidBrush(Color.FromArgb(230, 220, 205))) FillRoundRect(g, cup, 26, 44, 38, 34, 6);
            using (var hnd = new Pen(Color.FromArgb(230, 220, 205), 3f)) g.DrawArc(hnd, 56, 50, 14, 18, -90, 180);
            using (var st = new Pen(Color.FromArgb(135, 255, 245, 235), 1.6f)) {
                int off = s.FrameCount % 8;
                g.DrawLine(st, 38, 38 - off, 40, 24 - off);
                g.DrawLine(st, 50, 40 - off, 48, 26 - off);
            }
            DrawText(g, now.ToString("HH:mm"), F16, Color.FromArgb(255, 225, 185), 76, 26);
            DrawText(g, "MOLA VAKTİ", F6B, C_ORANGE, 76, 58);
        }

        static void R_L02_LofiNightDesk(Graphics g, LiveState s, DateTime now) {
            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), Color.FromArgb(22, 16, 42), Color.FromArgb(56, 28, 62), 90f))
                g.FillRectangle(bg, 0, 0, 160, 96);
            using (var moon = new SolidBrush(Color.FromArgb(255, 235, 175))) g.FillEllipse(moon, 114, 12, 26, 26);
            using (var desk = new SolidBrush(Color.FromArgb(24, 16, 28))) g.FillRectangle(desk, 0, 66, 160, 30);
            using (var lamp = new SolidBrush(Color.FromArgb(255, 185, 95))) g.FillPolygon(lamp, new[] { new Point(22, 34), new Point(38, 34), new Point(44, 48), new Point(16, 48) });
            DrawText(g, now.ToString("HH:mm"), F16, Color.White, 54, 24);
            DrawText(g, s.MediaPlaying ? ClipPx(g, s.MediaTitle, F6B, 140) : "lofi beats...", F6B, Color.FromArgb(255, 190, 220), 10, 76);
        }

        static void R_L03_ZenRipples(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(8, 16, 20));
            for (int i = 0; i < 4; i++) {
                int r = (s.FrameCount * 2 + i * 16) % 64;
                using (var p = new Pen(Color.FromArgb(Math.Max(15, 180 - r * 2), 110, 225, 215), 1.5f))
                    g.DrawEllipse(p, 80 - r, 48 - r * 0.6f, r * 2, r * 1.2f);
            }
            DrawCenter(g, now.ToString("HH:mm"), F16, Color.White, 80, 33);
        }

        static void R_L04_CafeVinyl(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(20, 14, 18));
            int cx = 44, cy = 48;
            using (var v = new SolidBrush(Color.FromArgb(14, 14, 18))) g.FillEllipse(v, cx - 32, cy - 32, 64, 64);
            using (var g1 = new Pen(Color.FromArgb(55, 55, 70), 1f)) { g.DrawEllipse(g1, cx - 24, cy - 24, 48, 48); g.DrawEllipse(g1, cx - 18, cy - 18, 36, 36); }
            using (var lbl = new SolidBrush(Color.FromArgb(230, 120, 65))) g.FillEllipse(lbl, cx - 11, cy - 11, 22, 22);
            DrawText(g, now.ToString("HH:mm"), F13, Color.White, 84, 24);
            DrawText(g, ClipPx(g, s.MediaPlaying ? s.MediaTitle : "PLAK ÇALAR", F6B, 72), F6B, C_ORANGE, 84, 52);
        }

        static void R_L05_BosphorusSkyline(Graphics g, LiveState s, DateTime now) {
            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, 160, 68), Color.FromArgb(10, 16, 48), Color.FromArgb(72, 34, 78), 90f))
                g.FillRectangle(bg, 0, 0, 160, 68);
            using (var sea = new SolidBrush(Color.FromArgb(8, 22, 52))) g.FillRectangle(sea, 0, 68, 160, 28);
            // Bosphorus bridge suspension silhouette
            using (var br = new Pen(Color.FromArgb(245, 210, 120), 1.6f)) {
                g.DrawLine(br, 32, 38, 32, 68); g.DrawLine(br, 128, 38, 128, 68);
                g.DrawLine(br, 0, 56, 160, 56);
                g.DrawArc(br, 32, 20, 96, 36, 0, 180);
            }
            DrawCenter(g, now.ToString("HH:mm"), F13, Color.White, 80, 6);
            DrawCenter(g, "İSTANBUL", F55, Color.Gold, 80, 78);
        }

        static void R_L06_SnowyCabin(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(10, 18, 34));
            using (var gnd = new SolidBrush(Color.FromArgb(220, 232, 245))) g.FillRectangle(gnd, 0, 74, 160, 22);
            using (var cb = new SolidBrush(Color.FromArgb(95, 58, 36))) g.FillRectangle(cb, 58, 50, 44, 26);
            using (var rf = new SolidBrush(Color.White)) g.FillPolygon(rf, new[] { new Point(52, 52), new Point(80, 32), new Point(108, 52) });
            g.FillRectangle(Brushes.Gold, 74, 58, 12, 10);
            for (int i = 0; i < 18; i++) g.FillRectangle(Brushes.White, (i * 23 + s.FrameCount) % 160, (i * 19 + s.FrameCount * 2) % 78, 2, 2);
            DrawText(g, now.ToString("HH:mm"), F8, Color.White, 6, 6);
            DrawRight(g, FmtWT(s), F8, C_CYAN, 154, 6);
        }

        static void R_L07_WinterWindow(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(14, 24, 48));
            for (int i = 0; i < 20; i++) g.FillEllipse(Brushes.White, (i * 19 + s.FrameCount) % 160, (i * 13 + s.FrameCount * 2) % 96, 2, 2);
            using (var fp = new Pen(Color.FromArgb(22, 16, 24), 5f)) { g.DrawRectangle(fp, 2, 2, 156, 92); g.DrawLine(fp, 80, 0, 80, 96); g.DrawLine(fp, 0, 48, 160, 48); }
            DrawCenter(g, now.ToString("HH:mm"), F16, Color.White, 80, 14);
        }

        static void R_L08_RainDropRipple(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(6, 18, 30));
            for (int i = 0; i < 3; i++) {
                int cx = 36 + i * 44, cy = 48 + (i % 2) * 10;
                int r = (s.FrameCount * 3 + i * 14) % 36;
                using (var p = new Pen(Color.FromArgb(Math.Max(15, 200 - r * 5), 115, 215, 255), 1.4f)) g.DrawEllipse(p, cx - r, cy - r * 0.5f, r * 2, r);
            }
            DrawCenter(g, now.ToString("HH:mm"), F13, Color.White, 80, 6);
        }

        static void R_L09_SunriseGradient(Graphics g, LiveState s, DateTime now) {
            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), Color.FromArgb(255, 195, 110), Color.FromArgb(145, 58, 128), 90f))
                g.FillRectangle(bg, 0, 0, 160, 96);
            DrawCenter(g, now.ToString("HH:mm"), F24, Color.White, 80, 22);
            DrawCenter(g, now.ToString("dd.MM.yyyy"), F6B, Color.White, 80, 68);
        }

        static void R_L10_BauhausArt(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(242, 236, 222));
            using (var r = new SolidBrush(Color.FromArgb(215, 48, 38))) g.FillEllipse(r, 12, 12, 54, 54);
            using (var b = new SolidBrush(Color.FromArgb(28, 76, 168))) g.FillRectangle(b, 82, 12, 66, 36);
            using (var y = new SolidBrush(Color.FromArgb(245, 195, 25))) g.FillPolygon(y, new[] { new Point(82, 86), new Point(116, 52), new Point(148, 86) });
            DrawText(g, now.ToString("HH:mm"), F13, Color.FromArgb(24, 24, 28), 12, 68);
        }

        static void R_C11_RetroCassette(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(14, 12, 20));
            DrawGlassCard(g, 10, 10, 140, 74, 8, Color.FromArgb(28, 26, 42), Color.FromArgb(246, 86, 154), 50);
            using (var lbl = new SolidBrush(Color.FromArgb(242, 236, 220))) FillRoundRect(g, lbl, 18, 16, 124, 20, 4);
            DrawCenter(g, ClipPx(g, s.MediaPlaying ? s.MediaTitle : "X68 MIXTAPE", F6B, 114), F6B, Color.FromArgb(30, 26, 46), 80, 21);
            // Twin spinning tape reels
            int[] rx = { 50, 110 };
            double ang = s.MediaPlaying ? (s.FrameCount * 0.35) : 0.4;
            for (int r = 0; r < 2; r++) {
                using (var rb = new SolidBrush(Color.FromArgb(12, 12, 18))) g.FillEllipse(rb, rx[r] - 14, 42, 28, 28);
                using (var rp = new Pen(Color.FromArgb(116, 236, 228), 2f)) g.DrawEllipse(rp, rx[r] - 10, 46, 20, 20);
                for (int sp = 0; sp < 3; sp++) {
                    double a = ang + sp * 2.094;
                    using (var spP = new Pen(Color.White, 1.5f))
                        g.DrawLine(spP, rx[r], 56, rx[r] + (float)(Math.Cos(a) * 8), 56 + (float)(Math.Sin(a) * 8));
                }
            }
            DrawGlowingBar(g, 24, 76, 112, 4, s.MediaProgressPct >= 0 ? s.MediaProgressPct : 50, Color.FromArgb(116, 236, 228));
            DrawRight(g, now.ToString("HH:mm"), F55, Color.White, 152, 86);
        }

        static void R_L11_MinimalOrbitClock(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(6, 9, 16));
            int cx = 80, cy = 48, r = 36;
            using (var ring = new Pen(Color.FromArgb(34, 48, 72), 2.2f)) g.DrawEllipse(ring, cx - r, cy - r, r * 2, r * 2);
            double a = (now.Second * 6.0 - 90.0) * Math.PI / 180.0;
            float ox = cx + (float)(Math.Cos(a) * r), oy = cy + (float)(Math.Sin(a) * r);
            using (var gl = new SolidBrush(Color.FromArgb(95, 116, 236, 228))) g.FillEllipse(gl, ox - 6, oy - 6, 12, 12);
            using (var dt = new SolidBrush(Color.FromArgb(246, 86, 154))) g.FillEllipse(dt, ox - 3, oy - 3, 6, 6);
            DrawCenter(g, now.ToString("HH:mm"), F16, Color.White, cx, cy - 15);
            DrawCenter(g, FmtWT(s) + " • " + now.ToString("dd.MM"), F6B, Color.FromArgb(116, 236, 228), cx, cy + 12);
        }
    }
}
