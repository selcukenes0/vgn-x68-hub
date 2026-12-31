using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace VgnX68Hub {
    // 45 NEW UNIQUE SCREENS (IDs 200..244) — Brings Cat T, O, G, M, K, S, H, P, R from 10 to EXACTLY 15 each!
    public static partial class LiveRenderers {
        static void RenderPart5(int mode, Graphics g, LiveState s, DateTime now) {
            switch (mode) {
                // T11-T15 (200..204)
                case 200: DrawSimpleStatCard(g, s, now, "CPU MİNİ BAR", "GHz " + s.CpuFreqGhz.ToString("F1"), s.CpuUsage, HeatColor(s.CpuTemp), FmtT(s.CpuTemp), C_CYAN); break;
                case 201: DrawDualRingCard(g, now, "CPU", s.CpuUsage, HeatColor(s.CpuTemp), FmtT(s.CpuTemp), "RAM", s.RamPct, C_PURPLE, s.RamPct + "%"); break;
                case 202: DrawDualRingCard(g, now, "GPU", s.GpuOk ? s.GpuUsage : 0, GpuHeatColor(s.GpuTemp), s.GpuTempOk ? FmtT(s.GpuTemp) : "--°", "GÜÇ", Math.Min(100, s.GpuPowerW), C_ORANGE, FmtW(s)); break;
                case 203: DrawStackBars(g, now, "ISI + YÜK", new[] { "CPU", "GPU", "RAM", "DSK" }, new[] { s.CpuTemp, s.GpuTempOk ? s.GpuTemp : 0, s.RamPct, s.DiskUsedPct }, new[] { HeatColor(s.CpuTemp), GpuHeatColor(s.GpuTemp), C_PURPLE, C_ORANGE }); break;
                case 204: DrawUptimeCard(g, s, now); break;
                // O11-O15 (205..209)
                case 205: DrawBrandPanel(g, s, now, "CORSAIR", Color.FromArgb(255, 210, 40), Color.FromArgb(14, 14, 20)); break;
                case 206: DrawBrandPanel(g, s, now, "HYPERX", Color.FromArgb(255, 52, 62), Color.FromArgb(18, 10, 14)); break;
                case 207: DrawBrandPanel(g, s, now, "LOGI G", Color.FromArgb(0, 185, 255), Color.FromArgb(8, 16, 26)); break;
                case 208: DrawBrandPanel(g, s, now, "MSI", Color.FromArgb(235, 38, 48), Color.FromArgb(16, 10, 14)); break;
                case 209: DrawBrandPanel(g, s, now, "NZXT", Color.FromArgb(175, 110, 255), Color.FromArgb(14, 10, 24)); break;
                // G11-G15 (210..214)
                case 210: DrawEsportsHud(g, s, now, "APEX", Color.FromArgb(255, 72, 42)); break;
                case 211: DrawEsportsHud(g, s, now, "DOTA 2", Color.FromArgb(225, 52, 42)); break;
                case 212: DrawEsportsHud(g, s, now, "RL", Color.FromArgb(40, 165, 255)); break;
                case 213: DrawEsportsHud(g, s, now, "OVERWATCH", Color.FromArgb(255, 160, 20)); break;
                case 214: DrawEsportsHud(g, s, now, "ELDEN", Color.FromArgb(235, 195, 75)); break;
                // M11-M15 (215..219)
                case 215: DrawMediaTheme(g, s, now, Color.FromArgb(30, 215, 96), "SPOTIFY CARD"); break;
                case 216: DrawMediaTheme(g, s, now, Color.FromArgb(255, 45, 85), "APPLE GLASS"); break;
                case 217: DrawMediaTheme(g, s, now, Color.FromArgb(255, 120, 20), "SOUNDCLOUD"); break;
                case 218: DrawMediaRibbon(g, s, now); break;
                case 219: DrawAudioRadial(g, s, now); break;
                // K11-K15 (220..224)
                case 220: DrawComboSplit(g, s, now, Color.Cyan, Color.Magenta); break;
                case 221: DrawComboSplit(g, s, now, Color.LimeGreen, Color.Orange); break;
                case 222: DrawComboSplit(g, s, now, Color.Gold, Color.DeepSkyBlue); break;
                case 223: DrawComboRibbon(g, s, now); break;
                case 224: DrawComboWeatherBar(g, s, now); break;
                // S11-S15 (225..229)
                case 225: DrawClockStyle(g, s, now, Color.FromArgb(0, 212, 255), "MINT NEON", true); break;
                case 226: DrawClockStyle(g, s, now, Color.FromArgb(255, 170, 50), "ALTIN SAAT", false); break;
                case 227: DrawClockStyle(g, s, now, Color.FromArgb(255, 90, 165), "PEMBE LED", true); break;
                case 228: DrawWordClock(g, now); break;
                case 229: DrawProgressDayClock(g, now); break;
                // H11-H15 (230..234)
                case 230: DrawWeatherCard(g, s, now, Color.FromArgb(14, 48, 86), "HAVA ÖZET"); break;
                case 231: DrawWeatherCard(g, s, now, Color.FromArgb(46, 28, 72), "AKŞAM HAVA"); break;
                case 232: DrawWeatherTempStrip(g, s, now); break;
                case 233: DrawWeatherHumidityDial(g, s, now); break;
                case 234: DrawWeatherWindCard(g, s, now); break;
                // P11-P15 (235..239)
                case 235: DrawYearProgress(g, now); break;
                case 236: DrawMonthProgress(g, now); break;
                case 237: DrawCountdownBig(g, s, now); break;
                case 238: DrawKbLayoutHero(g, s, now); break;
                case 239: DrawNoteBanner(g, s, now); break;
                // R11-R15 (240..244)
                case 240: DrawRetroTheme(g, s, now, "AMIGA 500", Color.FromArgb(255, 120, 40), Color.FromArgb(18, 22, 68)); break;
                case 241: DrawRetroTheme(g, s, now, "C64 BASIC", Color.FromArgb(145, 130, 255), Color.FromArgb(48, 38, 152)); break;
                case 242: DrawRetroTheme(g, s, now, "MS-DOS 6.2", Color.White, Color.FromArgb(0, 0, 128)); break;
                case 243: DrawRetroTheme(g, s, now, "ATARI 2600", Color.Gold, Color.FromArgb(24, 10, 10)); break;
                case 244: DrawRetroTheme(g, s, now, "SEGA CRT", Color.Cyan, Color.FromArgb(6, 12, 32)); break;
            }
        }

        static void DrawSimpleStatCard(Graphics g, LiveState s, DateTime now, string title, string sub, int pct, Color col, string big, Color barCol) {
            g.Clear(Color.FromArgb(8, 12, 20));
            DrawText(g, title, F6B, col, 8, 6); DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 152, 6);
            DrawCenter(g, big, F24, Color.White, 80, 22);
            DrawGlowingBar(g, 12, 66, 136, 8, pct, barCol);
            DrawText(g, sub, F6B, C_MUTED, 12, 80); DrawRight(g, pct + "%", F6B, barCol, 148, 80);
        }
        static void DrawDualRingCard(Graphics g, DateTime now, string l1, int p1, Color c1, string v1, string l2, int p2, Color c2, string v2) {
            g.Clear(Color.FromArgb(8, 12, 20));
            DrawMiniDial(g, 42, 48, 28, p1, c1, l1, v1);
            DrawMiniDial(g, 118, 48, 28, p2, c2, l2, v2);
            DrawCenter(g, now.ToString("HH:mm"), F55, C_MUTED, 80, 4);
        }
        static void DrawStackBars(Graphics g, DateTime now, string title, string[] lbls, int[] vals, Color[] cols) {
            g.Clear(Color.FromArgb(8, 12, 20));
            DrawText(g, title, F6B, C_CYAN, 8, 5); DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 152, 5);
            for (int i = 0; i < 4; i++) {
                int y = 22 + i * 18;
                DrawText(g, lbls[i], F6B, Color.White, 8, y);
                DrawGlowingBar(g, 40, y + 2, 84, 7, Math.Max(0, Math.Min(100, vals[i])), cols[i]);
                DrawRight(g, vals[i] + "%", F6B, cols[i], 152, y);
            }
        }
        static void DrawUptimeCard(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(8, 12, 20));
            DrawText(g, "ÇALIŞMA SÜRESİ", F6B, C_GREEN, 8, 6); DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 152, 6);
            string up = string.Format("{0}g {1:D2}:{2:D2}", (int)s.Uptime.TotalDays, s.Uptime.Hours, s.Uptime.Minutes);
            DrawCenter(g, up, F16, Color.White, 80, 32);
            DrawCenter(g, "C:" + FmtT(s.CpuTemp) + " • G:" + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°") + " • R:" + s.RamPct + "%", F6B, C_CYAN, 80, 70);
        }
        static void DrawBrandPanel(Graphics g, LiveState s, DateTime now, string brand, Color acc, Color bg) {
            g.Clear(bg);
            using (var bar = new SolidBrush(acc)) g.FillRectangle(bar, 0, 0, 160, 3);
            DrawText(g, brand, F8, acc, 8, 8); DrawRight(g, now.ToString("HH:mm"), F8, Color.White, 152, 8);
            DrawGlassCard(g, 8, 28, 68, 46, 5, Color.FromArgb(24, 30, 44), acc, 35);
            DrawCenter(g, FmtT(s.CpuTemp), F13, Color.White, 42, 34); DrawCenter(g, "CPU " + s.CpuUsage + "%", F55, acc, 42, 58);
            DrawGlassCard(g, 84, 28, 68, 46, 5, Color.FromArgb(24, 30, 44), acc, 35);
            DrawCenter(g, s.GpuTempOk ? FmtT(s.GpuTemp) : "--°", F13, Color.White, 118, 34); DrawCenter(g, "GPU " + (s.GpuOk ? s.GpuUsage : 0) + "%", F55, acc, 118, 58);
            DrawCenter(g, "RAM " + s.RamPct + "% • " + FmtW(s), F55, C_MUTED, 80, 80);
        }
        static void DrawEsportsHud(Graphics g, LiveState s, DateTime now, string tag, Color acc) {
            g.Clear(Color.FromArgb(10, 12, 18));
            using (var p = new Pen(acc, 2f)) { g.DrawLine(p, 0, 0, 40, 0); g.DrawLine(p, 120, 95, 160, 95); }
            DrawText(g, tag + " // HUD", F7, acc, 8, 6); DrawRight(g, s.PingMs >= 0 ? s.PingMs + "ms" : "--", F7, C_GREEN, 152, 6);
            DrawText(g, "GPU " + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°"), F10, Color.White, 8, 26);
            DrawText(g, "CPU " + FmtT(s.CpuTemp), F10, C_CYAN, 8, 48);
            DrawRight(g, (s.GpuOk ? s.GpuUsage : 0) + "%", F10, acc, 152, 26);
            DrawRight(g, s.CpuUsage + "%", F10, C_CYAN, 152, 48);
            DrawGlowingBar(g, 8, 72, 144, 6, s.GpuOk ? s.GpuUsage : 0, acc);
            DrawRight(g, now.ToString("HH:mm"), F55, C_MUTED, 152, 82);
        }
        static void DrawMediaTheme(Graphics g, LiveState s, DateTime now, Color acc, string label) {
            g.Clear(Color.FromArgb(10, 12, 18));
            DrawGlassCard(g, 6, 8, 148, 80, 8, Color.FromArgb(22, 26, 36), acc, 45);
            DrawText(g, s.MediaPlaying ? AppUpper(s.MediaApp) : label, F6B, acc, 14, 15); DrawRight(g, now.ToString("HH:mm"), F6B, C_MUTED, 146, 15);
            DrawText(g, ClipPx(g, s.MediaPlaying ? s.MediaTitle : "Medya Bekleniyor", F8, 132), F8, Color.White, 14, 34);
            DrawText(g, ClipPx(g, s.MediaPlaying ? s.MediaArtist : "Çalmıyor", F6B, 132), F6B, C_MUTED, 14, 52);
            DrawGlowingBar(g, 14, 72, 132, 6, s.MediaProgressPct >= 0 ? s.MediaProgressPct : 0, acc);
        }
        static void DrawMediaRibbon(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.Black);
            DrawCenter(g, now.ToString("HH:mm"), F20, Color.White, 80, 12);
            Color acc = s.MediaPlaying ? MediaCol(s) : C_CYAN;
            DrawGlassCard(g, 8, 56, 144, 28, 6, Color.FromArgb(30, acc), acc, 35);
            DrawCenter(g, ClipPx(g, s.MediaPlaying ? s.MediaTitle : "MÜZİK YOK", F7, 130), F7, Color.White, 80, 64);
        }
        static void DrawAudioRadial(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(6, 10, 18));
            int cx = 80, cy = 48;
            for (int i = 0; i < 16; i++) {
                double a = i * (Math.PI * 2.0 / 16.0);
                int h = 14 + AudioBandH(s, i, 26);
                using (var p = new Pen(i % 2 == 0 ? C_CYAN : Color.HotPink, 3f))
                    g.DrawLine(p, cx + (float)(Math.Cos(a) * 14), cy + (float)(Math.Sin(a) * 14), cx + (float)(Math.Cos(a) * h), cy + (float)(Math.Sin(a) * h));
            }
            DrawCenter(g, now.ToString("HH:mm"), F6B, Color.White, cx, cy - 5);
        }
        static void DrawComboSplit(Graphics g, LiveState s, DateTime now, Color c1, Color c2) {
            g.Clear(Color.FromArgb(8, 10, 16));
            DrawGlassCard(g, 4, 4, 74, 88, 6, C_CARD, c1, 35);
            DrawCenter(g, now.ToString("HH:mm"), F10, Color.White, 41, 16);
            DrawCenter(g, FmtWT(s), F13, c1, 41, 44);
            DrawCenter(g, ShortCity(s.WeatherCity), F55, C_MUTED, 41, 74);
            DrawGlassCard(g, 82, 4, 74, 88, 6, C_CARD, c2, 35);
            DrawCenter(g, "C:" + FmtT(s.CpuTemp), F8, Color.White, 119, 16);
            DrawCenter(g, "G:" + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°"), F8, c2, 119, 40);
            DrawCenter(g, "R:" + s.RamPct + "%", F8, C_PURPLE, 119, 64);
        }
        static void DrawComboRibbon(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(8, 12, 20));
            DrawText(g, now.ToString("HH:mm:ss"), F13, Color.White, 8, 6); DrawRight(g, FmtWT(s), F10, C_ORANGE, 152, 8);
            DrawTickerRow(g, 36, "CPU", s.CpuUsage + "%", FmtT(s.CpuTemp), C_CYAN);
            DrawTickerRow(g, 54, "GPU", (s.GpuOk ? s.GpuUsage : 0) + "%", s.GpuTempOk ? FmtT(s.GpuTemp) : "--°", C_GREEN);
            DrawTickerRow(g, 72, "AĞ", (s.PingMs >= 0 ? s.PingMs + "ms" : "--"), "R:" + s.RamPct + "%", C_PURPLE);
        }
        static void DrawComboWeatherBar(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(10, 16, 28));
            DrawText(g, now.ToString("HH:mm"), F16, Color.White, 8, 6);
            DrawRight(g, FmtWT(s), F16, C_YELLOW, 152, 6);
            DrawText(g, ShortCity(s.WeatherCity) + " • " + s.WeatherDesc, F6B, C_CYAN, 8, 44);
            DrawGlowingBar(g, 8, 64, 68, 6, s.CpuUsage, C_CYAN);
            DrawGlowingBar(g, 84, 64, 68, 6, s.GpuOk ? s.GpuUsage : 0, C_GREEN);
            DrawText(g, "CPU " + FmtT(s.CpuTemp), F55, Color.White, 8, 76);
            DrawRight(g, "GPU " + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°"), F55, Color.White, 152, 76);
        }
        static void DrawClockStyle(Graphics g, LiveState s, DateTime now, Color col, string lbl, bool sec) {
            g.Clear(Color.Black);
            DrawCenter(g, lbl, F55, col, 80, 8);
            DrawCenter(g, now.ToString(sec ? "HH:mm:ss" : "HH:mm"), sec ? F16 : F24, Color.White, 80, sec ? 30 : 22);
            using (var p = new Pen(col, 2f)) g.DrawLine(p, 28, 68, 132, 68);
            DrawCenter(g, now.ToString("dd.MM.yyyy") + " • " + TrDay(now.DayOfWeek), F6B, C_MUTED, 80, 76);
        }
        static void DrawWordClock(Graphics g, DateTime now) {
            g.Clear(Color.FromArgb(10, 12, 20));
            DrawCenter(g, "SAAT", F6B, C_CYAN, 80, 12);
            DrawCenter(g, now.ToString("HH"), F20, Color.White, 80, 26);
            DrawCenter(g, now.Minute.ToString("D2") + " GEÇİYOR", F8, C_ORANGE, 80, 62);
        }
        static void DrawProgressDayClock(Graphics g, DateTime now) {
            g.Clear(Color.FromArgb(8, 12, 20));
            int pct = (now.Hour * 60 + now.Minute) * 100 / 1440;
            DrawCenter(g, now.ToString("HH:mm"), F20, Color.White, 80, 14);
            DrawGlowingBar(g, 12, 58, 136, 10, pct, C_CYAN);
            DrawCenter(g, "GÜNÜN %" + pct + "'İ TAMAMLANDI", F6B, C_CYAN, 80, 76);
        }
        static void DrawWeatherCard(Graphics g, LiveState s, DateTime now, Color bg, string lbl) {
            g.Clear(bg);
            DrawText(g, lbl, F6B, Color.White, 8, 6); DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 152, 6);
            DrawCenter(g, FmtWT(s), F24, Color.White, 80, 22);
            DrawCenter(g, ClipPx(g, ShortCity(s.WeatherCity) + " • " + s.WeatherDesc, F6B, 144), F6B, Color.FromArgb(255, 225, 140), 80, 68);
        }
        static void DrawWeatherTempStrip(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(10, 14, 24));
            DrawText(g, ShortCity(s.WeatherCity), F7, C_CYAN, 8, 6); DrawRight(g, FmtWT(s), F13, C_ORANGE, 152, 4);
            for (int i = 0; i < 6; i++) {
                int x = 10 + i * 24;
                int v = s.HourlyTempC[i];
                int h = Math.Max(6, Math.Min(42, (v + 10) * 1));
                using (var b = new SolidBrush(C_ORANGE)) g.FillRectangle(b, x, 74 - h, 16, h);
                DrawCenter(g, v + "°", F55, Color.White, x + 8, 78);
            }
        }
        static void DrawWeatherHumidityDial(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(8, 14, 24));
            DrawMiniDial(g, 52, 50, 30, s.WeatherHumidityPct, C_CYAN, "NEM", "%" + s.WeatherHumidityPct);
            DrawText(g, FmtWT(s), F13, Color.White, 96, 24);
            DrawText(g, s.WeatherDesc, F6B, C_ORANGE, 96, 54);
            DrawText(g, now.ToString("HH:mm"), F6B, C_MUTED, 96, 70);
        }
        static void DrawWeatherWindCard(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(8, 16, 22));
            DrawText(g, "RÜZGAR", F6B, C_CYAN, 8, 6); DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 152, 6);
            DrawCenter(g, s.WeatherWindKmh + " km/s", F16, Color.White, 80, 30);
            DrawCenter(g, "BASINÇ " + s.WeatherPressureHpa + " hPa", F6B, C_GREEN, 80, 68);
        }
        static void DrawYearProgress(Graphics g, DateTime now) {
            g.Clear(Color.FromArgb(10, 14, 22));
            int pct = now.DayOfYear * 100 / 365;
            DrawText(g, now.Year + " YILI", F7, C_CYAN, 8, 8); DrawRight(g, "%" + pct, F10, C_GREEN, 152, 6);
            DrawGlowingBar(g, 10, 38, 140, 18, pct, C_CYAN);
            DrawCenter(g, now.DayOfYear + " / 365 GÜN", F7, Color.White, 80, 68);
        }
        static void DrawMonthProgress(Graphics g, DateTime now) {
            g.Clear(Color.FromArgb(10, 14, 22));
            int days = DateTime.DaysInMonth(now.Year, now.Month);
            int pct = now.Day * 100 / days;
            DrawText(g, now.ToString("MMMM").ToUpper(), F7, C_ORANGE, 8, 8); DrawRight(g, "%" + pct, F10, C_ORANGE, 152, 6);
            DrawGlowingBar(g, 10, 38, 140, 18, pct, C_ORANGE);
            DrawCenter(g, now.Day + " / " + days + " GÜN", F7, Color.White, 80, 68);
        }
        static void DrawCountdownBig(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(10, 14, 22));
            int left = Math.Max(0, (int)Math.Ceiling((s.CountdownTarget.Date - now.Date).TotalDays));
            DrawCenter(g, ClipPx(g, s.CountdownLabel.ToUpper(), F7, 140), F7, C_ORANGE, 80, 10);
            DrawCenter(g, left + " GÜN", F20, Color.White, 80, 32);
            DrawCenter(g, s.CountdownTarget.ToString("dd.MM.yyyy"), F6B, C_MUTED, 80, 74);
        }
        static void DrawKbLayoutHero(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(10, 14, 22));
            DrawCenter(g, s.KbLayoutCode, F24, C_CYAN, 80, 14);
            DrawCenter(g, (s.MacModeOn ? "macOS" : "WINDOWS") + " • " + (s.WinLockOn ? "WIN LOCK" : "WIN OK"), F6B, s.WinLockOn ? C_RED : C_GREEN, 80, 62);
            DrawCenter(g, "CAPS: " + (s.CapsLockOn ? "ON" : "OFF") + "  NUM: " + (s.NumLockOn ? "ON" : "OFF"), F55, C_MUTED, 80, 78);
        }
        static void DrawNoteBanner(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(24, 22, 12));
            DrawGlassCard(g, 6, 8, 148, 80, 6, Color.FromArgb(46, 40, 18), Color.Gold, 35);
            DrawText(g, "NOT", F6B, Color.Gold, 14, 14); DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 146, 14);
            DrawCenter(g, ClipPx(g, s.StickyNote, F8, 132), F8, Color.White, 80, 42);
        }
        static void DrawRetroTheme(Graphics g, LiveState s, DateTime now, string title, Color fg, Color bg) {
            g.Clear(bg);
            using (var p = new Pen(fg, 1.5f)) g.DrawRectangle(p, 3, 3, 153, 89);
            DrawText(g, title, F7, fg, 8, 8); DrawRight(g, now.ToString("HH:mm"), F7, fg, 152, 8);
            DrawText(g, "CPU: " + FmtT(s.CpuTemp) + " (" + s.CpuUsage + "%)", F7, fg, 8, 30);
            DrawText(g, "GPU: " + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°") + " (" + (s.GpuOk ? s.GpuUsage : 0) + "%)", F7, fg, 8, 48);
            DrawText(g, "RAM: " + s.RamPct + "%  READY.", F7, fg, 8, 66);
        }
    }
}
