using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace VgnX68Hub {
    // ==================== PART 7: 15 VIBRANT COLOR-BACKDROP SCREENS (W01-W15, IDs 295..309) ====================
    // Designed specifically for the VGN X68 1.06" IPS/TFT panel so zero dead pure-black backlight bleed shows.
    // Also provides ApplyTftBackdropFilter() to give legacy dark screens a rich colored gradient backdrop.
    public static partial class LiveRenderers {
        public static readonly string[] TftBackdropNames = {
            "Kapalı (Orijinal Siyah)",
            "Derin İndigo & Teal (Önerilen)",
            "Sıcak Kehribar & Bordo",
            "Zümrüt Orman",
            "VGN Mint & Mor",
            "Gün Batımı Mercan"
        };

        // Fast LockBits filter: replaces dead near-black pixels (R<24, G<24, B<30) with a rich gradient backdrop
        // so backlight bleed never looks like empty washed-out blue light on the physical TFT screen.
        public static void ApplyTftBackdropFilter(Bitmap bmp, int mode) {
            if (bmp == null || mode <= 0 || mode > 5) return;
            Color c1, c2;
            switch (mode) {
                case 1: c1 = Color.FromArgb(18, 28, 62); c2 = Color.FromArgb(12, 62, 68); break;   // Indigo -> Deep Teal
                case 2: c1 = Color.FromArgb(58, 20, 32); c2 = Color.FromArgb(72, 42, 16); break;   // Burgundy -> Amber
                case 3: c1 = Color.FromArgb(10, 48, 36); c2 = Color.FromArgb(24, 72, 44); break;   // Forest Emerald
                case 4: c1 = Color.FromArgb(32, 22, 68); c2 = Color.FromArgb(16, 68, 72); break;   // VGN Purple -> Mint
                default: c1 = Color.FromArgb(66, 26, 42); c2 = Color.FromArgb(84, 42, 28); break;  // Sunset Coral
            }
            var rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
            BitmapData bd = bmp.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            try {
                int len = bd.Stride * bd.Height;
                byte[] buf = new byte[len];
                Marshal.Copy(bd.Scan0, buf, 0, len);
                int w = bd.Width, h = bd.Height, stride = bd.Stride;
                int r1 = c1.R, g1 = c1.G, b1 = c1.B;
                int dr = c2.R - r1, dg = c2.G - g1, db = c2.B - b1;
                for (int y = 0; y < h; y++) {
                    int row = y * stride;
                    int yBias = (y * 64) / Math.Max(1, h);
                    for (int x = 0; x < w; x++) {
                        int p = row + x * 3;
                        int bl = buf[p], gr = buf[p + 1], rd = buf[p + 2];
                        if (rd < 24 && gr < 24 && bl < 30) {
                            int t = Math.Min(255, ((x * 191) / Math.Max(1, w)) + yBias);
                            buf[p]     = (byte)(b1 + (db * t) / 255);
                            buf[p + 1] = (byte)(g1 + (dg * t) / 255);
                            buf[p + 2] = (byte)(r1 + (dr * t) / 255);
                        }
                    }
                }
                Marshal.Copy(buf, 0, bd.Scan0, len);
            } finally {
                bmp.UnlockBits(bd);
            }
        }

        static void FillGrad(Graphics g, Color a, Color b, float angle) {
            using (var br = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), a, b, angle))
                g.FillRectangle(br, 0, 0, 160, 96);
        }

        static GraphicsPath W_RoundPath(int x, int y, int w, int h, int r) {
            var p = new GraphicsPath();
            int d = r * 2;
            p.AddArc(x, y, d, d, 180, 90);
            p.AddArc(x + w - d, y, d, d, 270, 90);
            p.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            p.AddArc(x, y + h - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        static string W_Trunc(string str, int max) {
            if (string.IsNullOrEmpty(str)) return "";
            return str.Length <= max ? str : str.Substring(0, max - 1) + "…";
        }

        static void DrawSoftCard(Graphics g, int x, int y, int w, int h, int alpha, Color baseCol, int radius = 7) {
            using (var path = W_RoundPath(x, y, w, h, radius)) {
                using (var br = new SolidBrush(Color.FromArgb(alpha, baseCol))) g.FillPath(br, path);
                using (var pn = new Pen(Color.FromArgb(Math.Min(255, alpha + 55), 255, 255, 255), 1f)) g.DrawPath(pn, path);
            }
        }

        static void DrawVibrantFooter(Graphics g, LiveState s, Color fg) {
            string txt = string.Format("CPU {0}  •  GPU {1}  •  RAM {2}%", FmtT(s.CpuTemp), FmtT(s.GpuTemp), s.RamPct);
            DrawCenter(g, txt, F55, fg, 80, 79);
        }

        static void RenderPart7(int mode, Graphics g, LiveState s, DateTime now) {
            switch (mode) {
                case 295: DrawW01_SunsetCoral(g, s, now); break;
                case 296: DrawW02_TropicalVgn(g, s, now); break;
                case 297: DrawW03_PeachLavender(g, s, now); break;
                case 298: DrawW04_ElectricCobalt(g, s, now); break;
                case 299: DrawW05_EmeraldForest(g, s, now); break;
                case 300: DrawW06_SakuraBlossom(g, s, now); break;
                case 301: DrawW07_WarmAmberGold(g, s, now); break;
                case 302: DrawW08_CreamPaper(g, s, now); break;
                case 303: DrawW09_IceGlacier(g, s, now); break;
                case 304: DrawW10_BerryPop(g, s, now); break;
                case 305: DrawW11_Mediterranean(g, s, now); break;
                case 306: DrawW12_BauhausBlocks(g, s, now); break;
                case 307: DrawW13_CitrusEnergy(g, s, now); break;
                case 308: DrawW14_SageTerracotta(g, s, now); break;
                case 309: DrawW15_PrismGlass(g, s, now); break;
            }
        }

        // W01: Sunset Coral -> Magenta with glowing sun and layered ridge silhouette
        static void DrawW01_SunsetCoral(Graphics g, LiveState s, DateTime now) {
            FillGrad(g, Color.FromArgb(255, 112, 74), Color.FromArgb(148, 34, 98), 115f);
            using (var halo = new SolidBrush(Color.FromArgb(65, 255, 230, 140))) g.FillEllipse(halo, 94, 8, 60, 60);
            using (var sun = new SolidBrush(Color.FromArgb(255, 232, 130))) g.FillEllipse(sun, 108, 22, 32, 32);
            using (var ridge1 = new SolidBrush(Color.FromArgb(120, 48, 22, 54)))
                g.FillPolygon(ridge1, new[] { new Point(0, 96), new Point(0, 64), new Point(44, 48), new Point(92, 68), new Point(132, 52), new Point(160, 66), new Point(160, 96) });
            using (var ridge2 = new SolidBrush(Color.FromArgb(215, 58, 18, 52)))
                g.FillPolygon(ridge2, new[] { new Point(0, 96), new Point(0, 72), new Point(62, 60), new Point(116, 72), new Point(160, 60), new Point(160, 96) });
            DrawText(g, now.ToString("HH:mm"), F16, Color.White, 10, 14);
            DrawText(g, now.ToString("ddd, dd MMM"), F6B, Color.FromArgb(255, 236, 210), 12, 40);
            DrawVibrantFooter(g, s, Color.FromArgb(255, 228, 200));
        }

        // W02: VGN × Subor Signature Mint -> Teal -> Violet
        static void DrawW02_TropicalVgn(Graphics g, LiveState s, DateTime now) {
            FillGrad(g, Color.FromArgb(0, 178, 162), Color.FromArgb(98, 54, 168), 35f);
            using (var stripe = new SolidBrush(Color.FromArgb(95, 246, 86, 154)))
                g.FillPolygon(stripe, new[] { new Point(108, 0), new Point(136, 0), new Point(96, 96), new Point(68, 96) });
            using (var stripe2 = new SolidBrush(Color.FromArgb(80, 255, 218, 70)))
                g.FillPolygon(stripe2, new[] { new Point(136, 0), new Point(150, 0), new Point(110, 96), new Point(96, 96) });
            DrawSoftCard(g, 8, 10, 144, 72, 110, Color.FromArgb(14, 18, 28), 9);
            DrawCenter(g, now.ToString("HH:mm"), F16, Color.White, 80, 18);
            DrawCenter(g, "VGN × X68  •  " + (s.KbBatteryPct >= 0 ? s.KbBatteryPct + "%" : "USB"), F6B, Color.FromArgb(128, 255, 235), 80, 44);
            DrawCenter(g, string.Format("CPU {0}  GPU {1}", FmtT(s.CpuTemp), FmtT(s.GpuTemp)), F6, Color.White, 80, 62);
        }

        // W03: Soft Peach -> Lavender with frosted card
        static void DrawW03_PeachLavender(Graphics g, LiveState s, DateTime now) {
            FillGrad(g, Color.FromArgb(255, 166, 134), Color.FromArgb(156, 126, 224), 40f);
            DrawSoftCard(g, 10, 10, 140, 74, 155, Color.White, 10);
            DrawCenter(g, now.ToString("HH:mm"), F16, Color.FromArgb(42, 28, 72), 80, 18);
            DrawCenter(g, now.ToString("dd MMMM dddd"), F55, Color.FromArgb(78, 52, 116), 80, 44);
            DrawCenter(g, (s.WeatherCity ?? "—") + " " + s.WeatherTempC + "°C  •  " + FmtT(s.CpuTemp), F6B, Color.FromArgb(56, 36, 92), 80, 62);
        }

        // W04: Bright Electric Cobalt -> Sky Blue dual telemetry cards
        static void DrawW04_ElectricCobalt(Graphics g, LiveState s, DateTime now) {
            FillGrad(g, Color.FromArgb(22, 68, 178), Color.FromArgb(14, 146, 212), 140f);
            DrawText(g, now.ToString("HH:mm"), F10, Color.White, 10, 6);
            DrawRight(g, now.ToString("dd MMM"), F6B, Color.FromArgb(215, 240, 255), 150, 10);
            DrawSoftCard(g, 8, 28, 70, 56, 85, Color.FromArgb(8, 24, 58), 8);
            DrawSoftCard(g, 82, 28, 70, 56, 85, Color.FromArgb(8, 24, 58), 8);
            DrawCenter(g, "CPU", F6B, Color.FromArgb(135, 228, 255), 43, 33);
            DrawCenter(g, FmtT(s.CpuTemp), F13, Color.White, 43, 46);
            DrawCenter(g, s.CpuUsage + "%", F6, Color.FromArgb(200, 240, 255), 43, 68);
            DrawCenter(g, "GPU", F6B, Color.FromArgb(255, 224, 128), 117, 33);
            DrawCenter(g, FmtT(s.GpuTemp), F13, Color.White, 117, 46);
            DrawCenter(g, s.GpuUsage + "%", F6, Color.FromArgb(200, 240, 255), 117, 68);
        }

        // W05: Lush Emerald -> Lime Teal forest hills
        static void DrawW05_EmeraldForest(Graphics g, LiveState s, DateTime now) {
            FillGrad(g, Color.FromArgb(12, 108, 86), Color.FromArgb(42, 168, 124), 130f);
            using (var sun = new SolidBrush(Color.FromArgb(110, 225, 255, 190))) g.FillEllipse(sun, 18, 10, 28, 28);
            using (var h1 = new SolidBrush(Color.FromArgb(150, 12, 68, 56)))
                g.FillPolygon(h1, new[] { new Point(0, 96), new Point(0, 58), new Point(36, 46), new Point(84, 62), new Point(128, 44), new Point(160, 56), new Point(160, 96) });
            using (var h2 = new SolidBrush(Color.FromArgb(230, 10, 48, 42)))
                g.FillPolygon(h2, new[] { new Point(0, 96), new Point(0, 72), new Point(54, 58), new Point(106, 70), new Point(160, 58), new Point(160, 96) });
            DrawCenter(g, now.ToString("HH:mm"), F16, Color.White, 80, 16);
            DrawCenter(g, now.ToString("ddd • dd MMM"), F6B, Color.FromArgb(210, 255, 228), 80, 42);
            DrawVibrantFooter(g, s, Color.FromArgb(200, 255, 224));
        }

        // W06: Sakura Pink -> Soft Rose with floating petals
        static void DrawW06_SakuraBlossom(Graphics g, LiveState s, DateTime now) {
            FillGrad(g, Color.FromArgb(242, 134, 168), Color.FromArgb(196, 74, 134), 120f);
            int f = s.FrameCount;
            using (var pb = new SolidBrush(Color.FromArgb(170, 255, 236, 244))) {
                for (int i = 0; i < 9; i++) {
                    int px = (i * 23 + f * 2) % 156;
                    int py = (i * 15 + f) % 86;
                    g.FillEllipse(pb, px, py, 6, 4);
                }
            }
            DrawSoftCard(g, 16, 14, 128, 66, 95, Color.FromArgb(72, 18, 46), 10);
            DrawCenter(g, now.ToString("HH:mm"), F16, Color.White, 80, 22);
            DrawCenter(g, now.ToString("dd MMM • ddd"), F6B, Color.FromArgb(255, 222, 236), 80, 48);
            DrawCenter(g, "C:" + FmtT(s.CpuTemp) + "  G:" + FmtT(s.GpuTemp), F55, Color.White, 80, 64);
        }

        // W07: Warm Amber -> Deep Orange glow
        static void DrawW07_WarmAmberGold(Graphics g, LiveState s, DateTime now) {
            FillGrad(g, Color.FromArgb(238, 152, 28), Color.FromArgb(182, 58, 22), 135f);
            using (var gl = new SolidBrush(Color.FromArgb(60, 255, 248, 196))) g.FillEllipse(gl, 24, -18, 112, 112);
            DrawCenter(g, now.ToString("HH:mm"), F20, Color.White, 80, 14);
            DrawSoftCard(g, 12, 58, 136, 26, 95, Color.FromArgb(74, 24, 6), 8);
            DrawCenter(g, string.Format("CPU {0}  •  GPU {1}  •  {2}%", FmtT(s.CpuTemp), FmtT(s.GpuTemp), s.RamPct), F55, Color.FromArgb(255, 242, 200), 80, 66);
        }

        // W08: Warm Cream Paper (light theme — zero backlight bleed, crisp dark ink!)
        static void DrawW08_CreamPaper(Graphics g, LiveState s, DateTime now) {
            FillGrad(g, Color.FromArgb(245, 236, 218), Color.FromArgb(228, 212, 186), 90f);
            using (var bar = new SolidBrush(Color.FromArgb(204, 72, 48))) g.FillRectangle(bar, 0, 0, 160, 4);
            DrawText(g, now.ToString("HH:mm"), F20, Color.FromArgb(34, 30, 26), 10, 12);
            DrawRight(g, now.ToString("ddd\ndd MMM").ToUpperInvariant(), F6B, Color.FromArgb(164, 68, 42), 150, 16);
            using (var ln = new Pen(Color.FromArgb(182, 166, 138), 1f)) g.DrawLine(ln, 10, 56, 150, 56);
            DrawText(g, "CPU " + FmtT(s.CpuTemp), F8, Color.FromArgb(46, 40, 34), 12, 64);
            DrawRight(g, "GPU " + FmtT(s.GpuTemp), F8, Color.FromArgb(46, 40, 34), 148, 64);
        }

        // W09: Ice Glacier Cyan -> Periwinkle crystals
        static void DrawW09_IceGlacier(Graphics g, LiveState s, DateTime now) {
            FillGrad(g, Color.FromArgb(48, 178, 224), Color.FromArgb(88, 104, 212), 125f);
            using (var tri = new SolidBrush(Color.FromArgb(55, 255, 255, 255))) {
                g.FillPolygon(tri, new[] { new Point(0, 96), new Point(48, 26), new Point(98, 96) });
                g.FillPolygon(tri, new[] { new Point(66, 96), new Point(122, 18), new Point(160, 84), new Point(160, 96) });
            }
            DrawCenter(g, now.ToString("HH:mm"), F16, Color.White, 80, 16);
            DrawCenter(g, s.WeatherTempC + "°C  •  " + (s.WeatherCity ?? "—"), F8, Color.FromArgb(232, 252, 255), 80, 46);
            DrawVibrantFooter(g, s, Color.FromArgb(232, 250, 255));
        }

        // W10: Berry Pop Violet -> Magenta -> Indigo with live audio bar
        static void DrawW10_BerryPop(Graphics g, LiveState s, DateTime now) {
            FillGrad(g, Color.FromArgb(168, 36, 128), Color.FromArgb(62, 34, 152), 120f);
            DrawSoftCard(g, 8, 8, 144, 52, 85, Color.FromArgb(24, 10, 44), 8);
            DrawCenter(g, now.ToString("HH:mm"), F16, Color.White, 80, 14);
            string media = !string.IsNullOrEmpty(s.MediaTitle) ? W_Trunc(s.MediaTitle, 20) : ("RAM " + s.RamPct + "%  •  " + FmtT(s.CpuTemp));
            DrawCenter(g, media, F55, Color.FromArgb(255, 204, 240), 80, 42);
            for (int i = 0; i < 16; i++) {
                float lev = (s.AudioBands != null && i < s.AudioBands.Length) ? s.AudioBands[i] : (0.18f + 0.14f * (float)Math.Abs(Math.Sin(s.FrameCount * 0.25 + i)));
                int bh = Math.Max(4, Math.Min(22, (int)(lev * 24)));
                using (var br = new SolidBrush(Color.FromArgb(255, 168, 224))) g.FillRectangle(br, 10 + i * 9, 86 - bh, 6, bh);
            }
        }

        // W11: Mediterranean Azure -> Turquoise -> Warm Sand wave horizon
        static void DrawW11_Mediterranean(Graphics g, LiveState s, DateTime now) {
            FillGrad(g, Color.FromArgb(18, 128, 212), Color.FromArgb(28, 198, 194), 90f);
            using (var sand = new SolidBrush(Color.FromArgb(236, 198, 134))) g.FillRectangle(sand, 0, 68, 160, 28);
            using (var wave = new Pen(Color.FromArgb(220, 255, 255, 255), 2f)) {
                for (int x = 0; x < 160; x += 4) {
                    int y = 66 + (int)(Math.Sin(x * 0.09 + s.FrameCount * 0.25) * 3);
                    g.DrawLine(wave, x, y, x + 3, y);
                }
            }
            DrawCenter(g, now.ToString("HH:mm"), F16, Color.White, 80, 14);
            DrawCenter(g, s.WeatherTempC + "°C • " + (s.WeatherCity ?? "—"), F6B, Color.FromArgb(235, 255, 255), 80, 42);
            DrawCenter(g, string.Format("CPU {0}  •  GPU {1}", FmtT(s.CpuTemp), FmtT(s.GpuTemp)), F6B, Color.FromArgb(58, 42, 24), 80, 74);
        }

        // W12: Bauhaus geometric color-block poster
        static void DrawW12_BauhausBlocks(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(242, 234, 216));
            using (var bRed = new SolidBrush(Color.FromArgb(216, 56, 48))) g.FillRectangle(bRed, 0, 0, 56, 62);
            using (var bBlu = new SolidBrush(Color.FromArgb(32, 82, 168))) g.FillRectangle(bBlu, 108, 34, 52, 62);
            using (var bYel = new SolidBrush(Color.FromArgb(242, 196, 38))) g.FillEllipse(bYel, 98, 6, 46, 46);
            using (var bBlk = new SolidBrush(Color.FromArgb(28, 30, 36))) g.FillRectangle(bBlk, 0, 62, 108, 34);
            DrawText(g, now.ToString("HH"), F16, Color.White, 10, 6);
            DrawText(g, now.ToString("mm"), F16, Color.White, 10, 30);
            DrawText(g, now.ToString("dd MMM").ToUpperInvariant(), F8, Color.White, 10, 66);
            DrawText(g, "C:" + FmtT(s.CpuTemp) + " G:" + FmtT(s.GpuTemp), F55, Color.FromArgb(242, 196, 38), 10, 80);
            DrawCenter(g, s.RamPct + "%", F10, Color.White, 134, 58);
        }

        // W13: Citrus Energy Mandarin -> Golden Yellow
        static void DrawW13_CitrusEnergy(Graphics g, LiveState s, DateTime now) {
            FillGrad(g, Color.FromArgb(248, 128, 24), Color.FromArgb(242, 206, 48), 110f);
            DrawSoftCard(g, 8, 8, 92, 80, 125, Color.FromArgb(42, 24, 8), 10);
            DrawCenter(g, now.ToString("HH:mm"), F16, Color.White, 54, 18);
            DrawCenter(g, now.ToString("dd MMM"), F6B, Color.FromArgb(255, 232, 150), 54, 46);
            DrawCenter(g, "RAM " + s.RamPct + "%", F6B, Color.White, 54, 66);
            DrawSoftCard(g, 106, 8, 46, 38, 125, Color.FromArgb(42, 24, 8), 8);
            DrawSoftCard(g, 106, 50, 46, 38, 125, Color.FromArgb(42, 24, 8), 8);
            DrawCenter(g, "CPU", F55, Color.FromArgb(255, 226, 112), 129, 13);
            DrawCenter(g, FmtT(s.CpuTemp), F8, Color.White, 129, 25);
            DrawCenter(g, "GPU", F55, Color.FromArgb(148, 255, 192), 129, 55);
            DrawCenter(g, FmtT(s.GpuTemp), F8, Color.White, 129, 67);
        }

        // W14: Scandinavian Sage Green -> Terracotta split
        static void DrawW14_SageTerracotta(Graphics g, LiveState s, DateTime now) {
            FillGrad(g, Color.FromArgb(88, 146, 124), Color.FromArgb(212, 114, 82), 135f);
            using (var arch = new SolidBrush(Color.FromArgb(135, 246, 240, 228))) g.FillEllipse(arch, 34, 10, 92, 92);
            DrawCenter(g, now.ToString("HH:mm"), F16, Color.FromArgb(36, 46, 42), 80, 26);
            DrawCenter(g, now.ToString("ddd • dd MMM"), F6B, Color.FromArgb(92, 62, 50), 80, 52);
            DrawCenter(g, FmtT(s.CpuTemp) + " / " + FmtT(s.GpuTemp), F6B, Color.FromArgb(42, 54, 48), 80, 70);
        }

        // W15: Smooth rainbow prism gradient with dark frosted HUD card
        static void DrawW15_PrismGlass(Graphics g, LiveState s, DateTime now) {
            using (var br = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), Color.Red, Color.Violet, 20f)) {
                var cb = new ColorBlend(5) {
                    Positions = new[] { 0f, 0.25f, 0.50f, 0.75f, 1f },
                    Colors = new[] {
                        Color.FromArgb(255, 82, 126),
                        Color.FromArgb(255, 184, 56),
                        Color.FromArgb(52, 222, 162),
                        Color.FromArgb(56, 166, 255),
                        Color.FromArgb(172, 92, 255)
                    }
                };
                br.InterpolationColors = cb;
                g.FillRectangle(br, 0, 0, 160, 96);
            }
            DrawSoftCard(g, 10, 10, 140, 76, 155, Color.FromArgb(14, 18, 28), 10);
            DrawCenter(g, now.ToString("HH:mm"), F16, Color.White, 80, 18);
            DrawCenter(g, now.ToString("dd MMM yyyy"), F55, Color.FromArgb(196, 232, 255), 80, 44);
            DrawCenter(g, string.Format("CPU {0} • GPU {1} • {2}%", FmtT(s.CpuTemp), FmtT(s.GpuTemp), s.RamPct), F55, Color.FromArgb(128, 255, 224), 80, 64);
        }
    }
}
