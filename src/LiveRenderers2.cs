using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace VgnX68Hub {
    public static partial class LiveRenderers {
        // Bouncing DVD state (for F01)
        static float _dvdX = 24, _dvdY = 18, _dvdVx = 3.1f, _dvdVy = 2.3f;
        static int _dvdColIdx = 0, _dvdCornerFlash = 0;
        static readonly Color[] DvdCols = { Color.Cyan, Color.Magenta, Color.Lime, Color.Yellow, Color.Orange, Color.DeepSkyBlue };

        static void RenderPart2(int mode, Graphics g, LiveState s, DateTime now) {
            switch (mode) {
                // Cat 6: Clocks & Calendars (50-59)
                case 50: R_S01_DeepSpaceNebula(g, s, now); break;
                case 51: R_S02_BigDigitalClock(g, s, now); break;
                case 52: R_S03_NixieTubes(g, s, now); break;
                case 53: R_S04_ChronographWatch(g, s, now); break;
                case 54: R_S05_CalendarCard(g, s, now); break;
                case 55: R_S06_WorldClocks4(g, s, now); break;
                case 56: R_S07_DualTimezoneBig(g, s, now); break;
                case 57: R_S08_FlipClock(g, s, now); break;
                case 58: R_S09_BinaryLedClock(g, s, now); break;
                case 59: R_S10_NightAmberRing(g, s, now); break;
                // Cat 7: Weather & Atmosphere (60-69)
                case 60: R_H01_AtmosphericWeather(g, s, now); break;
                case 61: R_H02_Forecast3Day(g, s, now); break;
                case 62: R_H03_HourlyTempCurve(g, s, now); break;
                case 63: R_H04_SolarArc(g, s, now); break;
                case 64: R_H05_WindCompass(g, s, now); break;
                case 65: R_H06_RainBarometer(g, s, now); break;
                case 66: R_H07_FrostedWeatherClock(g, s, now); break;
                case 67: R_H08_SkyHorizon(g, s, now); break;
                case 68: R_H09_WeatherSysStrip(g, s, now); break;
                case 69: R_H10_WeatherRadar(g, s, now); break;
                // Cat 8: Productivity & Dev Tools (70-79)
                case 70: R_P01_PomodoroRing(g, s, now); break;
                case 71: R_P02_StopwatchPro(g, s, now); break;
                case 72: R_P03_WpmSparkline(g, s, now); break;
                case 73: R_P04_StickyCountdown(g, s, now); break;
                case 74: R_P05_MeetingMicSign(g, s, now); break;
                case 75: R_P06_DeepFocusQuote(g, s, now); break;
                case 76: R_P07_BatteryPower(g, s, now); break;
                case 77: R_P08_LockKeysLayout(g, s, now); break;
                case 78: R_P09_LiveKeyPulse(g, s, now); break;
                case 79: R_P10_DevConsole(g, s, now); break;
                // Cat 9: Retro, Sci-Fi & Aesthetic (80-89)
                case 80: R_R01_SynthwaveOutrun(g, s, now); break;
                case 81: R_R02_MatrixRain(g, s, now); break;
                case 82: R_R03_GameBoyDmg(g, s, now); break;
                case 83: R_R04_PipBoyTerminal(g, s, now); break;
                case 84: R_R05_StarTrekLcars(g, s, now); break;
                case 85: R_R06_RetroCrtAmber(g, s, now); break;
                case 86: R_R07_Vaporwave95(g, s, now); break;
                case 87: R_R08_BiosPost(g, s, now); break;
                case 88: R_R09_TokyoCyber(g, s, now); break;
                case 89: R_R10_AuroraBorealis(g, s, now); break;
                // Cat 10: Interactive, Animation & Native OSD (90-99)
                case 90: R_E01_BongoCat(g, s, now); break;
                case 91: R_E02_PixelAquarium(g, s, now); break;
                case 92: R_E03_RetroPong(g, s, now); break;
                case 93: R_E04_LunaCyberDog(g, s, now); break;
                case 94: R_E05_CozyFireplace(g, s, now); break;
                case 95: R_E06_WarpStarfield(g, s, now); break;
                case 96: R_E07_AudioPlasmaOrb(g, s, now); break;
                case 97: R_E08_MiniKeyMatrix(g, s, now); break;
                case 98: R_E09_TempPlasmaFlame(g, s, now); break;
                case 99: R_E10_NativePlaceholder(g, s, now); break;
                // Cat 11: Funny & Desk Toys (100-109 — F01..F10!)
                case 100: R_F01_BouncingDvd(g, s); break;
                case 101: R_F02_NyanCat(g, s); break;
                case 102: R_F03_TurkishTea(g, s); break;
                case 103: R_F04_ThisIsFine(g, s); break;
                case 104: R_F05_DiscoFrog(g, s); break;
                case 105: R_F06_PacManChase(g, s); break;
                case 106: R_F07_MiniBsod(g, s); break;
                case 107: R_F08_Infinite99Loading(g, s); break;
                case 108: R_F09_ChromeDino(g, s); break;
                case 109: R_F10_UfoCowAbduction(g, s); break;
                default: R_S01_DeepSpaceNebula(g, s, now); break;
            }
        }

        // ==================== CAT 6: CLOCKS & CALENDARS (S01..S10) ====================
        static void R_S01_DeepSpaceNebula(Graphics g, LiveState s, DateTime now) {
            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), Color.FromArgb(5, 6, 18), Color.FromArgb(14, 8, 32), 135f)) g.FillRectangle(bg, 0, 0, 160, 96);
            using (var n1 = new SolidBrush(Color.FromArgb(36, 140, 45, 255))) g.FillEllipse(n1, 18, -10, 110, 68);
            using (var n2 = new SolidBrush(Color.FromArgb(28, 0, 195, 255))) g.FillEllipse(n2, 55, 22, 105, 60);
            for (int i = 0; i < 24; i++) {
                int alpha = 85 + (int)(Math.Abs(Math.Sin(s.FrameCount * 0.25 + i * 1.7)) * 165);
                using (var sb = new SolidBrush(Color.FromArgb(alpha, 235, 245, 255))) g.FillRectangle(sb, (i * 43 + 9) % 156, (i * 23 + 4) % 66, (i % 6 == 0) ? 2 : 1, (i % 6 == 0) ? 2 : 1);
            }
            using (var p1 = new Pen(Color.FromArgb(55, 145, 55, 255), 3.5f)) g.DrawArc(p1, 10, 8, 140, 64, 195, 150);
            using (var p2 = new Pen(Color.FromArgb(160, 0, 220, 255), 1.2f)) g.DrawArc(p2, 10, 8, 140, 64, 195, 150);
            double orbA = (195.0 + ((s.FrameCount * 4.5) % 150.0)) * Math.PI / 180.0;
            int ox = 80 + (int)(70 * Math.Cos(orbA)), oy = 40 + (int)(32 * Math.Sin(orbA));
            using (var og = new SolidBrush(Color.FromArgb(95, 0, 225, 255))) g.FillEllipse(og, ox - 4, oy - 4, 8, 8);
            using (var oc = new SolidBrush(Color.White)) g.FillEllipse(oc, ox - 2, oy - 2, 4, 4);
            string hm = now.ToString("HH:mm");
            DrawCenter(g, hm, F24, Color.FromArgb(75, 0, 220, 255), 80, 18); DrawCenter(g, hm, F24, Color.White, 80, 17);
            DrawCenter(g, now.ToString("dd") + " " + TrMonth(now.Month) + " " + TrDay(now.DayOfWeek), F6B, Color.FromArgb(175, 200, 240), 80, 54);
            DrawGlassCard(g, 5, 71, 54, 20, 6, Color.FromArgb(190, 16, 18, 36), Color.FromArgb(70, 150, 175, 255), 40);
            DrawCenter(g, ClipPx(g, ShortCity(s.WeatherCity), F55, 48), F55, C_MUTED, 32, 72); DrawCenter(g, FmtWT(s), F6B, C_ORANGE, 32, 81);
            DrawGlassCard(g, 63, 71, 44, 20, 6, Color.FromArgb(190, 16, 18, 36), Color.FromArgb(70, 0, 220, 255), 40);
            DrawCenter(g, "CPU", F55, C_CYAN, 85, 72); DrawCenter(g, FmtT(s.CpuTemp), F6B, HeatColor(s.CpuTemp), 85, 81);
            DrawGlassCard(g, 111, 71, 44, 20, 6, Color.FromArgb(190, 16, 18, 36), Color.FromArgb(70, 30, 215, 96), 40);
            DrawCenter(g, "GPU", F55, C_GREEN, 133, 72); DrawCenter(g, s.GpuTempOk ? FmtT(s.GpuTemp) : "--°", F6B, GpuHeatColor(s.GpuTemp), 133, 81);
        }

        static void R_S02_BigDigitalClock(Graphics g, LiveState s, DateTime now) {
            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), Color.FromArgb(14, 18, 32), Color.Black, 90f)) g.FillRectangle(bg, 0, 0, 160, 96);
            DrawCenter(g, now.ToString("HH:mm"), F24, Color.FromArgb(65, C_CYAN), 80, 11);
            DrawCenter(g, now.ToString("HH:mm"), F24, Color.White, 80, 10);
            DrawCenter(g, now.ToString("dd") + " " + TrMonth(now.Month) + " " + TrDay(now.DayOfWeek), F8, C_CYAN, 80, 50);
            DrawGlassCard(g, 6, 70, 148, 21, 5, C_CARD, C_LOQ_BRD, 30);
            DrawCenter(g, ClipPx(g, ShortCity(s.WeatherCity) + " " + FmtWT(s) + " • " + s.WeatherDesc, F6B, 140), F6B, C_ORANGE, 80, 75);
        }

        static void R_S03_NixieTubes(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(12, 8, 6));
            string hm = now.ToString("HHmm");
            int[] xs = { 7, 42, 85, 120 };
            for (int i = 0; i < 4; i++) {
                using (var gl = new SolidBrush(Color.FromArgb(38, 255, 110, 20))) FillRoundRect(g, gl, xs[i] - 2, 12, 34, 56, 7);
                DrawGlassCard(g, xs[i], 14, 30, 52, 6, Color.FromArgb(26, 14, 8), Color.FromArgb(140, 255, 120, 30), 65);
                DrawCenter(g, hm[i].ToString(), F20, Color.FromArgb(100, 255, 90, 10), xs[i] + 15, 22);
                DrawCenter(g, hm[i].ToString(), F20, Color.FromArgb(255, 175, 55), xs[i] + 15, 21);
            }
            if (now.Second % 2 == 0) using (var b = new SolidBrush(Color.FromArgb(255, 155, 45))) { g.FillEllipse(b, 77, 30, 5, 5); g.FillEllipse(b, 77, 48, 5, 5); }
            DrawCenter(g, now.ToString("ss") + " sn  |  " + now.ToString("dd.MM.yyyy"), F7, Color.FromArgb(215, 130, 55), 80, 76);
        }

        static void R_S04_ChronographWatch(Graphics g, LiveState s, DateTime now) {
            int cx = 48, cy = 48, r = 40;
            using (var bg = new SolidBrush(Color.FromArgb(16, 20, 30))) g.FillEllipse(bg, cx - r, cy - r, r * 2, r * 2);
            using (var bz = new Pen(C_CYAN, 2f)) g.DrawEllipse(bz, cx - r, cy - r, r * 2, r * 2);
            for (int i = 0; i < 60; i++) {
                double a = i * Math.PI / 30.0 - Math.PI / 2.0;
                int len = (i % 5 == 0) ? 6 : 2;
                using (var p = new Pen((i % 15 == 0) ? Color.White : C_MUTED, (i % 5 == 0) ? 1.5f : 1f))
                    g.DrawLine(p, cx + (float)((r - len) * Math.Cos(a)), cy + (float)((r - len) * Math.Sin(a)), cx + (float)((r - 1) * Math.Cos(a)), cy + (float)((r - 1) * Math.Sin(a)));
            }
            double ah = ((now.Hour % 12) + now.Minute / 60.0) * Math.PI / 6.0 - Math.PI / 2.0;
            double am = (now.Minute + now.Second / 60.0) * Math.PI / 30.0 - Math.PI / 2.0;
            double asec = now.Second * Math.PI / 30.0 - Math.PI / 2.0;
            using (var ph = new Pen(Color.White, 2.8f) { EndCap = LineCap.Round }) g.DrawLine(ph, cx, cy, cx + (float)(20 * Math.Cos(ah)), cy + (float)(20 * Math.Sin(ah)));
            using (var pm = new Pen(C_CYAN, 2f) { EndCap = LineCap.Round }) g.DrawLine(pm, cx, cy, cx + (float)(30 * Math.Cos(am)), cy + (float)(30 * Math.Sin(am)));
            using (var ps = new Pen(C_RED, 1.2f)) g.DrawLine(ps, cx, cy, cx + (float)(33 * Math.Cos(asec)), cy + (float)(33 * Math.Sin(asec)));
            using (var c = new SolidBrush(Color.White)) g.FillEllipse(c, cx - 2, cy - 2, 5, 5);
            DrawText(g, TrDay(now.DayOfWeek), F8, C_CYAN, 98, 16);
            DrawText(g, now.ToString("dd.MM"), F10, Color.White, 98, 34);
            DrawText(g, FmtWT(s), F10, C_ORANGE, 98, 56);
            DrawText(g, ClipPx(g, ShortCity(s.WeatherCity), F55, 58), F55, C_MUTED, 98, 76);
        }

        static void R_S05_CalendarCard(Graphics g, LiveState s, DateTime now) {
            DrawGlassCard(g, 8, 8, 62, 80, 7, Color.FromArgb(22, 28, 42), C_LOQ_BRD, 40);
            using (var top = new SolidBrush(C_RED)) FillRoundRect(g, top, 8, 8, 62, 20, 6);
            DrawCenter(g, TrMonth(now.Month), F7, Color.White, 39, 12);
            DrawCenter(g, now.ToString("dd"), F24, Color.White, 39, 30);
            DrawCenter(g, TrDay(now.DayOfWeek), F7, C_CYAN, 39, 71);
            DrawText(g, now.ToString("HH:mm"), F16, Color.White, 78, 12);
            DrawText(g, ClipPx(g, ShortCity(s.WeatherCity), F7, 76), F7, C_CYAN, 78, 44);
            DrawText(g, FmtWT(s), F13, C_ORANGE, 78, 58);
            DrawText(g, ClipPx(g, s.WeatherDesc, F6, 76), F6, C_MUTED, 78, 80);
        }

        static void R_S06_WorldClocks4(Graphics g, LiveState s, DateTime now) {
            DrawText(g, "DÜNYA SAATLERİ", F7, C_CYAN, 6, 3);
            DateTime utc = DateTime.UtcNow;
            var zones = new[] {
                Tuple.Create(ShortCity(s.WeatherCity).ToUpper(), now),
                Tuple.Create("LONDRA", SafeTz(utc, "GMT Standard Time", 0)),
                Tuple.Create("NEW YORK", SafeTz(utc, "Eastern Standard Time", -5)),
                Tuple.Create("TOKYO", SafeTz(utc, "Tokyo Standard Time", 9))
            };
            for (int i = 0; i < 4; i++) {
                int y = 18 + i * 19;
                bool day = zones[i].Item2.Hour >= 6 && zones[i].Item2.Hour < 19;
                DrawGlassCard(g, 5, y, 150, 16, 3, i == 0 ? Color.FromArgb(24, 34, 52) : C_CARD, i == 0 ? C_CYAN : C_LOQ_BRD, 0);
                using (var d = new SolidBrush(day ? C_YELLOW : Color.LightSteelBlue)) g.FillEllipse(d, 10, y + 5, 5, 5);
                DrawText(g, ClipPx(g, zones[i].Item1, F6B, 84), F6B, i == 0 ? Color.White : C_MUTED, 19, y + 3);
                DrawRight(g, zones[i].Item2.ToString("HH:mm"), F7, i == 0 ? C_CYAN : Color.White, 150, y + 2);
            }
        }
        static DateTime SafeTz(DateTime utc, string id, int fallbackHrs) {
            try { return TimeZoneInfo.ConvertTimeFromUtc(utc, TimeZoneInfo.FindSystemTimeZoneById(id)); }
            catch { return utc.AddHours(fallbackHrs); }
        }

        static void R_S07_DualTimezoneBig(Graphics g, LiveState s, DateTime now) {
            DateTime utc = DateTime.UtcNow;
            DrawGlassCard(g, 4, 6, 74, 84, 6, C_CARD, C_CYAN, 45);
            DrawCenter(g, "YEREL", F6B, C_CYAN, 41, 12);
            DrawCenter(g, now.ToString("HH"), F20, Color.White, 41, 21);
            DrawCenter(g, now.ToString("mm"), F20, C_CYAN, 41, 55);
            DrawGlassCard(g, 82, 6, 74, 84, 6, C_CARD, C_ORANGE, 45);
            DrawCenter(g, "UTC / GMT", F6B, C_ORANGE, 119, 12);
            DrawCenter(g, utc.ToString("HH"), F20, Color.White, 119, 21);
            DrawCenter(g, utc.ToString("mm"), F20, C_ORANGE, 119, 55);
        }

        static void R_S08_FlipClock(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(10, 12, 16));
            DrawFlipCard(g, 8, 8, 66, 62, now.ToString("HH"));
            DrawFlipCard(g, 86, 8, 66, 62, now.ToString("mm"));
            if (now.Second % 2 == 0) using (var b = new SolidBrush(C_MUTED)) { g.FillEllipse(b, 77, 29, 5, 5); g.FillEllipse(b, 77, 45, 5, 5); }
            DrawCenter(g, now.ToString("dd.MM.yyyy") + " " + TrDay(now.DayOfWeek) + " • " + FmtWT(s), F6B, C_MUTED, 80, 77);
        }
        static void DrawFlipCard(Graphics g, int x, int y, int w, int h, string val) {
            using (var bg = new LinearGradientBrush(new Rectangle(x, y, w, h), Color.FromArgb(44, 50, 66), Color.FromArgb(24, 28, 38), 90f)) FillRoundRect(g, bg, x, y, w, h, 7);
            using (var p = new Pen(Color.FromArgb(72, 82, 104))) DrawRoundRect(g, p, x, y, w, h, 7);
            DrawCenter(g, val, F24, Color.White, x + w / 2, y + 14);
            using (var cut = new Pen(Color.FromArgb(180, 8, 10, 14), 2f)) g.DrawLine(cut, x + 1, y + h / 2, x + w - 1, y + h / 2);
        }

        static void R_S09_BinaryLedClock(Graphics g, LiveState s, DateTime now) {
            DrawText(g, "BINARY BCD SAAT", F6B, C_CYAN, 6, 4); DrawRight(g, now.ToString("HH:mm:ss"), F6B, Color.White, 154, 4);
            int[] digs = { now.Hour / 10, now.Hour % 10, now.Minute / 10, now.Minute % 10, now.Second / 10, now.Second % 10 };
            Color[] cols = { C_CYAN, C_CYAN, C_GREEN, C_GREEN, C_ORANGE, C_ORANGE };
            for (int c = 0; c < 6; c++) {
                int x = 14 + c * 22 + (c / 2) * 4;
                for (int bit = 0; bit < 4; bit++) {
                    bool on = ((digs[c] >> bit) & 1) != 0;
                    int y = 66 - bit * 15;
                    if (on) using (var gl = new SolidBrush(Color.FromArgb(65, cols[c]))) g.FillEllipse(gl, x - 2, y - 2, 14, 14);
                    using (var b = new SolidBrush(on ? cols[c] : Color.FromArgb(24, 30, 42))) g.FillEllipse(b, x, y, 10, 10);
                }
                DrawCenter(g, digs[c].ToString(), F55, C_MUTED, x + 5, 81);
            }
        }

        static void R_S10_NightAmberRing(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.Black);
            Color amb = Color.FromArgb(220, 95, 25);
            using (var bg = new Pen(Color.FromArgb(32, 18, 10), 4f)) g.DrawEllipse(bg, 40, 8, 80, 80);
            DrawNeonArc(g, 80, 48, 40, -90, now.Second * 6f, 3f, amb);
            DrawCenter(g, now.ToString("HH:mm"), F16, Color.FromArgb(255, 160, 75), 80, 34);
            DrawCenter(g, now.ToString("dd.MM"), F6, Color.FromArgb(140, 75, 35), 80, 58);
        }

        // ==================== CAT 7: WEATHER & ATMOSPHERE (H01..H10) ====================
        static void R_H01_AtmosphericWeather(Graphics g, LiveState s, DateTime now) {
            double sr = ParseHmHours(s.Sunrise, 7.0), ss = ParseHmHours(s.Sunset, 17.5), cur = now.Hour + now.Minute / 60.0;
            bool isNight = cur < sr - 0.5 || cur > ss + 0.5;
            Color top = isNight ? Color.FromArgb(8, 14, 42) : (s.WeatherCode >= 51 ? Color.FromArgb(30, 44, 68) : Color.FromArgb(16, 86, 176));
            Color bot = isNight ? Color.FromArgb(5, 8, 20) : Color.FromArgb(12, 32, 72);
            using (var lg = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), top, bot, 90f)) g.FillRectangle(lg, 0, 0, 160, 96);
            string city = ShortCity(s.WeatherCity).ToUpper();
            DrawText(g, ClipPx(g, city, F7, 108), F7, Color.White, 7, 4); DrawRight(g, now.ToString("HH:mm"), F8, Color.White, 153, 4);
            DrawRichWeatherIcon(g, s.WeatherCode, isNight, 8, 20);
            DrawText(g, FmtWT(s), F24, Color.White, 58, 15);
            DrawText(g, ClipPx(g, s.WeatherDesc, F7, 96), F7, Color.FromArgb(255, 228, 135), 58, 54);
            DrawGlassCard(g, 5, 69, 150, 23, 5, Color.FromArgb(182, 10, 15, 26), Color.FromArgb(75, 255, 255, 255), 50);
            using (var dv = new Pen(Color.FromArgb(45, 255, 255, 255))) { g.DrawLine(dv, 55, 73, 55, 88); g.DrawLine(dv, 105, 73, 105, 88); }
            DrawCenter(g, "HİSS", F55, C_MUTED, 30, 71); DrawCenter(g, s.WeatherLoaded ? s.WeatherFeelsLikeC + "°C" : "--", F6B, C_ORANGE, 30, 81);
            DrawCenter(g, "NEM", F55, C_MUTED, 80, 71); DrawCenter(g, s.WeatherLoaded ? "%" + s.WeatherHumidityPct : "--", F6B, C_CYAN, 80, 81);
            DrawCenter(g, "RÜZGAR", F55, C_MUTED, 130, 71); DrawCenter(g, s.WeatherLoaded ? s.WeatherWindKmh + "km" : "--", F6B, C_GREEN, 130, 81);
        }

        static void R_H02_Forecast3Day(Graphics g, LiveState s, DateTime now) {
            DrawText(g, ClipPx(g, ShortCity(s.WeatherCity).ToUpper() + " 3 GÜN", F7, 114), F7, C_CYAN, 6, 4); DrawRight(g, now.ToString("HH:mm"), F7, Color.White, 154, 4);
            for (int i = 0; i < 3; i++) {
                int x = 5 + i * 51;
                DrawGlassCard(g, x, 19, 48, 72, 5, C_CARD, i == 0 ? C_CYAN : C_LOQ_BRD, 35);
                string dl = i == 0 ? "BUGÜN" : TrDay(now.AddDays(i).DayOfWeek);
                DrawCenter(g, dl, F6B, i == 0 ? C_CYAN : C_MUTED, x + 24, 24);
                DrawMiniWeatherIcon(g, s.WeatherLoaded ? s.ForecastCode[i] : s.WeatherCode, x + 24, 46);
                DrawCenter(g, s.WeatherLoaded ? s.ForecastMaxC[i] + "°" : "--°", F8, C_ORANGE, x + 24, 60);
                DrawCenter(g, s.WeatherLoaded ? s.ForecastMinC[i] + "°" : "--°", F6, C_CYAN, x + 24, 76);
            }
        }

        static void R_H03_HourlyTempCurve(Graphics g, LiveState s, DateTime now) {
            DrawText(g, ClipPx(g, ShortCity(s.WeatherCity) + " 12 SAAT", F7, 110), F7, C_CYAN, 6, 4); DrawRight(g, FmtWT(s), F8, C_ORANGE, 154, 3);
            DrawGlassCard(g, 5, 19, 150, 56, 5, Color.FromArgb(14, 20, 34), C_LOQ_BRD, 35);
            int mn = 99, mx = -99;
            for (int i = 0; i < 12; i++) { int v = s.HourlyTempC[i]; if (v < mn) mn = v; if (v > mx) mx = v; }
            if (mx <= mn) { mx = mn + 4; }
            var pts = new PointF[12];
            for (int i = 0; i < 12; i++) {
                float px = 12 + i * (136f / 11f);
                float py = 58 - (float)((s.HourlyTempC[i] - mn) * 24.0 / (mx - mn));
                pts[i] = new PointF(px, py);
            }
            using (var pen = new Pen(C_ORANGE, 2f)) g.DrawLines(pen, pts);
            for (int i = 0; i < 12; i += 3) using (var b = new SolidBrush(Color.White)) g.FillEllipse(b, pts[i].X - 2, pts[i].Y - 2, 4, 4);
            DrawText(g, "Min " + mn + "°", F55, C_CYAN, 10, 63); DrawRight(g, "Max " + mx + "°", F55, C_ORANGE, 150, 21);
            DrawText(g, s.WeatherDesc, F6B, Color.White, 6, 80); DrawRight(g, now.ToString("HH:mm"), F6B, C_MUTED, 154, 80);
        }

        static void R_H04_SolarArc(Graphics g, LiveState s, DateTime now) {
            DrawText(g, ClipPx(g, ShortCity(s.WeatherCity) + " " + FmtWT(s), F7, 114), F7, C_YELLOW, 6, 4); DrawRight(g, now.ToString("HH:mm"), F7, Color.White, 154, 4);
            using (var p = new Pen(Color.FromArgb(55, 70, 95)) { DashStyle = DashStyle.Dot }) g.DrawArc(p, 16, 24, 128, 96, 180, 180);
            using (var h = new Pen(Color.FromArgb(60, 75, 100))) g.DrawLine(h, 8, 72, 152, 72);
            double sr = ParseHmHours(s.Sunrise, 7.0), ss = ParseHmHours(s.Sunset, 17.5), cur = now.Hour + now.Minute / 60.0;
            double t = Math.Max(0, Math.Min(1, (cur - sr) / Math.Max(1.0, ss - sr)));
            double ang = Math.PI + t * Math.PI;
            int sx = 80 + (int)(64 * Math.Cos(ang)), sy = 72 + (int)(48 * Math.Sin(ang));
            bool day = cur >= sr && cur <= ss;
            using (var gl = new SolidBrush(Color.FromArgb(65, day ? C_YELLOW : C_CYAN))) g.FillEllipse(gl, sx - 8, sy - 8, 16, 16);
            using (var sb = new SolidBrush(day ? C_YELLOW : Color.LightSteelBlue)) g.FillEllipse(sb, sx - 5, sy - 5, 10, 10);
            DrawText(g, "☀ " + s.Sunrise, F6B, C_ORANGE, 6, 78); DrawRight(g, "☾ " + s.Sunset, F6B, C_CYAN, 154, 78);
        }

        static void R_H05_WindCompass(Graphics g, LiveState s, DateTime now) {
            int cx = 42, cy = 50, r = 32;
            using (var p = new Pen(C_CYAN, 1.5f)) g.DrawEllipse(p, cx - r, cy - r, r * 2, r * 2);
            DrawCenter(g, "K", F55, C_RED, cx, cy - r + 2); DrawCenter(g, "G", F55, C_MUTED, cx, cy + r - 10);
            double a = (s.WeatherWindDeg - 90) * Math.PI / 180.0;
            using (var ap = new Pen(C_CYAN, 2.5f) { EndCap = LineCap.ArrowAnchor }) g.DrawLine(ap, cx, cy, cx + (float)(22 * Math.Cos(a)), cy + (float)(22 * Math.Sin(a)));
            DrawText(g, "RÜZGAR", F6B, C_CYAN, 86, 8); DrawText(g, s.WeatherWindKmh + " km/s", F10, Color.White, 86, 20);
            DrawText(g, "NEM %" + s.WeatherHumidityPct, F7, C_CYAN, 86, 44); DrawGlowingBar(g, 86, 57, 68, 5, s.WeatherHumidityPct, C_CYAN);
            DrawText(g, "HİSS " + s.WeatherFeelsLikeC + "°C", F7, C_ORANGE, 86, 70);
        }

        static void R_H06_RainBarometer(Graphics g, LiveState s, DateTime now) {
            DrawText(g, "ATMOSFER & YAĞIŞ", F7, C_CYAN, 6, 4); DrawRight(g, now.ToString("HH:mm"), F7, Color.White, 154, 4);
            DrawGlassCard(g, 5, 19, 73, 44, 5, C_CARD, C_CYAN, 35);
            DrawCenter(g, "YAĞIŞ", F55, C_MUTED, 41, 23); DrawCenter(g, "%" + s.WeatherPrecipProb, F16, C_CYAN, 41, 33);
            DrawGlassCard(g, 82, 19, 73, 44, 5, C_CARD, C_PURPLE, 35);
            DrawCenter(g, "BULUT", F55, C_MUTED, 118, 23); DrawCenter(g, "%" + s.WeatherCloudPct, F16, C_PURPLE, 118, 33);
            DrawGlassCard(g, 5, 68, 150, 23, 4, C_CARD, C_LOQ_BRD, 25);
            DrawText(g, "BASINÇ: " + s.WeatherPressureHpa + " hPa", F6B, Color.White, 11, 74); DrawRight(g, FmtWT(s), F7, C_ORANGE, 149, 73);
        }

        static void R_H07_FrostedWeatherClock(Graphics g, LiveState s, DateTime now) {
            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), Color.FromArgb(16, 46, 98), Color.FromArgb(10, 14, 28), 135f)) g.FillRectangle(bg, 0, 0, 160, 96);
            DrawGlassCard(g, 6, 8, 148, 80, 8, Color.FromArgb(165, 14, 20, 34), Color.FromArgb(85, 255, 255, 255), 65);
            DrawRichWeatherIcon(g, s.WeatherCode, now.Hour < 6 || now.Hour >= 19, 12, 16);
            DrawText(g, FmtWT(s), F16, Color.White, 54, 17);
            DrawRight(g, now.ToString("HH:mm"), F10, C_CYAN, 148, 22);
            DrawText(g, ClipPx(g, ShortCity(s.WeatherCity) + " • " + s.WeatherDesc, F7, 134), F7, C_ORANGE, 14, 62);
            DrawText(g, now.ToString("dd.MM.yyyy") + " " + TrDay(now.DayOfWeek), F55, C_MUTED, 14, 76);
        }

        static void R_H08_SkyHorizon(Graphics g, LiveState s, DateTime now) {
            bool night = now.Hour < 6 || now.Hour >= 19;
            using (var sky = new LinearGradientBrush(new Rectangle(0, 0, 160, 66), night ? Color.FromArgb(6, 10, 32) : Color.FromArgb(24, 112, 208), night ? Color.FromArgb(24, 30, 64) : Color.FromArgb(145, 195, 240), 90f))
                g.FillRectangle(sky, 0, 0, 160, 66);
            using (var hill = new SolidBrush(Color.FromArgb(14, 22, 32)))
                g.FillPolygon(hill, new[] { new Point(0, 96), new Point(0, 66), new Point(45, 54), new Point(105, 64), new Point(160, 52), new Point(160, 96) });
            DrawText(g, now.ToString("HH:mm"), F16, Color.White, 8, 8);
            DrawRight(g, FmtWT(s), F16, C_YELLOW, 152, 8);
            DrawText(g, ClipPx(g, ShortCity(s.WeatherCity) + " • " + s.WeatherDesc, F7, 146), F7, Color.White, 8, 74);
        }

        static void R_H09_WeatherSysStrip(Graphics g, LiveState s, DateTime now) {
            DrawGlassCard(g, 4, 4, 152, 54, 6, Color.FromArgb(18, 36, 68), C_CYAN, 45);
            DrawRichWeatherIcon(g, s.WeatherCode, now.Hour < 6 || now.Hour >= 19, 8, 10);
            DrawText(g, FmtWT(s), F16, Color.White, 52, 10); DrawRight(g, now.ToString("HH:mm"), F8, C_CYAN, 150, 10);
            DrawText(g, ClipPx(g, ShortCity(s.WeatherCity) + " • " + s.WeatherDesc, F6B, 98), F6B, C_ORANGE, 52, 42);
            DrawGlassCard(g, 4, 62, 152, 30, 5, C_CARD, C_LOQ_BRD, 30);
            DrawText(g, "CPU " + FmtT(s.CpuTemp) + " " + s.CpuUsage + "%", F6B, HeatColor(s.CpuTemp), 10, 67);
            DrawRight(g, "GPU " + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°") + " " + (s.GpuOk ? s.GpuUsage + "%" : "--"), F6B, GpuHeatColor(s.GpuTemp), 150, 67);
            DrawCenter(g, "RAM %" + s.RamPct + " • " + FmtW(s), F55, C_MUTED, 80, 79);
        }

        static void R_H10_WeatherRadar(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(5, 14, 10));
            int cx = 42, cy = 48, r = 36;
            using (var gp = new Pen(Color.FromArgb(45, 0, 220, 110))) { g.DrawEllipse(gp, cx - r, cy - r, r * 2, r * 2); g.DrawEllipse(gp, cx - 22, cy - 22, 44, 44); g.DrawLine(gp, cx - r, cy, cx + r, cy); g.DrawLine(gp, cx, cy - r, cx, cy + r); }
            double a = (s.FrameCount * 0.25);
            using (var sw = new Pen(Color.FromArgb(190, 0, 255, 130), 2f)) g.DrawLine(sw, cx, cy, cx + (float)(r * Math.Cos(a)), cy + (float)(r * Math.Sin(a)));
            DrawText(g, ClipPx(g, ShortCity(s.WeatherCity).ToUpper(), F6B, 72), F6B, C_GREEN, 86, 8);
            DrawText(g, FmtWT(s), F16, Color.White, 86, 20);
            DrawText(g, "NEM %" + s.WeatherHumidityPct, F6, C_CYAN, 86, 48);
            DrawText(g, "RÜZ " + s.WeatherWindKmh + "km", F6, C_ORANGE, 86, 61);
            DrawText(g, now.ToString("HH:mm"), F7, Color.White, 86, 76);
        }

        // ==================== CAT 8: PRODUCTIVITY & DEV TOOLS (P01..P10) ====================
        static void R_P01_PomodoroRing(Graphics g, LiveState s, DateTime now) {
            Color c = s.PomoIsBreak ? (s.PomoIsLongBreak ? C_CYAN : C_GREEN) : Color.FromArgb(255, 86, 86);
            int pct = s.PomoTotalSec > 0 ? Math.Max(0, Math.Min(100, (int)Math.Round(s.PomoSecLeft * 100.0 / s.PomoTotalSec))) : 100;
            const int cx = 46, cy = 44, r = 32;

            // Subtle ambient radial glow matching phase
            using (var halo = new SolidBrush(Color.FromArgb(s.PomoRunning ? 28 : 14, c)))
                g.FillEllipse(halo, cx - r - 6, cy - r - 6, (r + 6) * 2, (r + 6) * 2);

            // Track ring & glowing progress arc
            using (var track = new Pen(Color.FromArgb(46, 56, 78), 5f))
                g.DrawEllipse(track, cx - r, cy - r, r * 2, r * 2);
            float sweep = (float)(360.0 * pct / 100.0);
            DrawNeonArc(g, cx, cy, r, -90f, sweep, 4.5f, c);

            // Leading tip spark dot when active
            if (pct > 0) {
                double ang = (-90.0 + sweep) * Math.PI / 180.0;
                int tx = cx + (int)Math.Round(Math.Cos(ang) * r);
                int ty = cy + (int)Math.Round(Math.Sin(ang) * r);
                using (var dotGlow = new SolidBrush(Color.FromArgb(120, c)))
                    g.FillEllipse(dotGlow, tx - 5, ty - 5, 10, 10);
                g.FillEllipse(Brushes.White, tx - 2, ty - 2, 4, 4);
            }

            // Center countdown
            DrawCenter(g, string.Format("{0:D2}:{1:D2}", s.PomoSecLeft / 60, s.PomoSecLeft % 60), F13, Color.White, cx, cy - 11);
            DrawCenter(g, pct + "%", F6B, Color.FromArgb(205, c), cx, cy + 10);

            // Right phase card
            string phaseTxt = s.PomoIsBreak ? (s.PomoIsLongBreak ? "U.MOLA" : "MOLA") : "ODAK";
            DrawGlassCard(g, 88, 7, 66, 18, 4, Color.FromArgb(44, c), c, 0);
            DrawCenter(g, phaseTxt, F6B, c, 121, 10);

            // Running / paused badge
            Color stCol = s.PomoRunning ? C_GREEN : C_MUTED;
            DrawGlassCard(g, 88, 28, 66, 16, 4, Color.FromArgb(s.PomoRunning ? 32 : 18, stCol), Color.FromArgb(130, stCol), 0);
            DrawCenter(g, s.PomoRunning ? "● AKTİF" : "DURDU", F6B, stCol, 121, 30);

            // 4-round cycle progress dots + total counter
            int cycleDone = s.PomoCompletedCount % 4;
            if (s.PomoIsBreak && s.PomoIsLongBreak) cycleDone = 4;
            for (int i = 0; i < 4; i++) {
                int dx = 94 + i * 14, dy = 49;
                bool done = i < cycleDone;
                using (var br = new SolidBrush(done ? c : Color.FromArgb(46, 56, 78)))
                    g.FillEllipse(br, dx, dy, 8, 8);
                if (done) g.DrawEllipse(Pens.White, dx + 2, dy + 2, 4, 4);
            }
            DrawCenter(g, "TUR #" + (s.PomoCompletedCount + 1), F6B, C_CYAN, 121, 60);
            DrawCenter(g, now.ToString("HH:mm"), F6B, Color.FromArgb(175, 190, 215), 121, 72);
        }

        static void R_P02_StopwatchPro(Graphics g, LiveState s, DateTime now) {
            DrawText(g, "KRONOMETRE", F7, C_CYAN, 6, 5);
            DrawGlassCard(g, 96, 4, 58, 15, 4, s.SwRunning ? Color.FromArgb(45, C_GREEN) : C_CARD, s.SwRunning ? C_GREEN : C_MUTED, 0);
            DrawCenter(g, s.SwRunning ? "ÇALIŞIYOR" : "DURDU", F55, s.SwRunning ? C_GREEN : C_MUTED, 125, 7);
            DrawCenter(g, string.Format("{0:D2}:{1:00.0}", (int)(s.SwElapsedSec / 60), s.SwElapsedSec % 60), F20, Color.White, 80, 28);
            DrawGlassCard(g, 6, 70, 148, 20, 4, C_CARD, C_LOQ_BRD, 25);
            DrawCenter(g, "SON TUR: " + s.SwLastLap, F6B, C_ORANGE, 80, 75);
        }

        static void R_P03_WpmSparkline(Graphics g, LiveState s, DateTime now) {
            DrawText(g, "WPM HIZ", F7, C_CYAN, 6, 4); DrawRight(g, "REKOR " + s.PeakWpm, F6B, C_YELLOW, 154, 4);
            DrawText(g, s.Wpm + " WPM", F16, C_YELLOW, 6, 17);
            DrawGlassCard(g, 6, 45, 148, 30, 4, Color.FromArgb(14, 18, 28), C_LOQ_BRD, 25);
            var pts = new PointF[40];
            for (int i = 0; i < 40; i++) pts[i] = new PointF(10 + i * (140f / 39f), 71 - Math.Min(120, s.WpmHist[i]) * 22f / 120f);
            using (var p = new Pen(C_CYAN, 1.7f)) g.DrawLines(p, pts);
            DrawText(g, "GÜNLÜK: " + s.DailyKeys + " TUŞ", F6B, C_MUTED, 6, 80); DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 154, 80);
        }

        static void R_P04_StickyCountdown(Graphics g, LiveState s, DateTime now) {
            DrawGlassCard(g, 5, 5, 150, 46, 5, Color.FromArgb(44, 38, 16), C_YELLOW, 35);
            DrawText(g, "NOT:", F55, C_YELLOW, 10, 9);
            SetHint(g, F7);
            using (var b = new SolidBrush(Color.White)) g.DrawString(s.StickyNote, F7, b, new RectangleF(10, 19, 140, 28));
            int days = Math.Max(0, (int)Math.Ceiling((s.CountdownTarget.Date - now.Date).TotalDays));
            DrawGlassCard(g, 5, 56, 150, 35, 5, C_CARD, C_CYAN, 35);
            DrawText(g, ClipPx(g, s.CountdownLabel.ToUpper(), F6B, 90), F6B, C_CYAN, 10, 61);
            DrawRight(g, s.CountdownTarget.ToString("dd.MM.yy"), F55, C_MUTED, 149, 62);
            DrawText(g, days + " GÜN KALDI", F8, Color.White, 10, 74);
        }

        static void R_P05_MeetingMicSign(Graphics g, LiveState s, DateTime now) {
            bool muted = s.MicMuted;
            Color c = muted ? C_GREEN : C_RED;
            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), Color.FromArgb(muted ? 10 : 48, muted ? 36 : 10, 16), Color.FromArgb(8, 10, 16), 90f)) g.FillRectangle(bg, 0, 0, 160, 96);
            DrawGlassCard(g, 8, 8, 144, 54, 8, Color.FromArgb(170, 14, 18, 26), c, 60);
            DrawCenter(g, muted ? "MİKROFON SESSİZ" : "MİKROFON AÇIK!", F10, c, 80, 17);
            DrawCenter(g, muted ? "GÜVENLİ (MUTE)" : "● CANLI YAYINDA", F7, Color.White, 80, 39);
            DrawText(g, "SES %" + s.VolumePct, F7, C_CYAN, 10, 72); DrawRight(g, now.ToString("HH:mm:ss"), F8, Color.White, 150, 71);
        }

        static void R_P06_DeepFocusQuote(Graphics g, LiveState s, DateTime now) {
            DrawCenter(g, now.ToString("HH:mm"), F20, Color.White, 80, 6);
            DrawGlassCard(g, 6, 44, 148, 44, 6, C_CARD, C_CYAN, 40);
            SetHint(g, F7);
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (var b = new SolidBrush(C_YELLOW)) g.DrawString("\"" + s.QuoteText + "\"", F7, b, new RectangleF(10, 47, 140, 38), sf);
        }

        static void R_P07_BatteryPower(Graphics g, LiveState s, DateTime now) {
            Color bc = s.BatteryPct <= 20 ? C_RED : s.OnAcPower ? C_GREEN : C_CYAN;
            DrawText(g, s.HasBattery ? "BATARYA & GÜÇ" : "MASAÜSTÜ GÜÇ", F7, bc, 6, 4); DrawRight(g, now.ToString("HH:mm"), F7, Color.White, 154, 4);
            DrawGlassCard(g, 6, 20, 148, 32, 6, C_CARD, bc, 40);
            DrawText(g, s.HasBattery ? ("%" + s.BatteryPct) : "AC", F16, Color.White, 12, 24);
            string st = !s.HasBattery ? "PRİZDE" : s.BatteryCharging ? "⚡ ŞARJ OLUYOR" : (s.OnAcPower ? "AC BAĞLI" : (s.BatteryMinutesLeft > 0 ? (s.BatteryMinutesLeft / 60 + "s " + s.BatteryMinutesLeft % 60 + "d") : "PİLDE"));
            DrawRight(g, st, F7, bc, 148, 30);
            DrawGlowingBar(g, 6, 58, 148, 6, s.BatteryPct, bc);
            DrawText(g, string.Format("CPU {0:F2}GHz", s.CpuFreqGhz), F6B, C_CYAN, 6, 74); DrawRight(g, "GPU " + FmtW(s), F6B, C_ORANGE, 154, 74);
        }

        static void R_P08_LockKeysLayout(Graphics g, LiveState s, DateTime now) {
            DrawText(g, "KLAVYE DURUMU", F7, C_CYAN, 6, 4); DrawRight(g, s.IsWireless24G ? "2.4G" : "USB", F7, C_GREEN, 154, 4);
            DrawLockPill(g, 6, 20, 72, 30, "CAPS", s.CapsLockOn, C_YELLOW);
            DrawLockPill(g, 82, 20, 72, 30, "NUM", s.NumLockOn, C_CYAN);
            DrawLockPill(g, 6, 56, 72, 30, "SCRL", s.ScrollLockOn, C_ORANGE);
            DrawGlassCard(g, 82, 56, 72, 30, 5, Color.FromArgb(24, 34, 52), C_CYAN, 40);
            DrawCenter(g, "DİL: " + s.KbLayoutCode, F8, Color.White, 118, 65);
        }
        static void DrawLockPill(Graphics g, int x, int y, int w, int h, string lbl, bool on, Color col) {
            DrawGlassCard(g, x, y, w, h, 5, on ? Color.FromArgb(55, col) : C_CARD, on ? col : C_LOQ_BRD, 35);
            DrawCenter(g, lbl, F8, on ? Color.White : C_MUTED, x + w / 2, y + 8);
        }

        static void R_P09_LiveKeyPulse(Graphics g, LiveState s, DateTime now) {
            DrawText(g, "TUŞ NABZI", F7, C_CYAN, 6, 4); DrawRight(g, now.ToString("HH:mm"), F7, Color.White, 154, 4);
            int pulse = s.KeyPressedNow ? 100 : Math.Min(90, s.Wpm);
            DrawGlowingBar(g, 6, 22, 148, 12, pulse, s.KeyPressedNow ? C_YELLOW : C_CYAN);
            DrawText(g, "ANLIK: " + s.Wpm + " WPM", F10, Color.White, 6, 44);
            DrawText(g, "REKOR: " + s.PeakWpm + " WPM", F7, C_YELLOW, 6, 65);
            DrawRight(g, s.DailyKeys + " tuş", F7, C_GREEN, 154, 65);
        }

        static void R_P10_DevConsole(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(10, 12, 16));
            DrawText(g, "$ dev@vgn-x68 ~", F6B, C_GREEN, 5, 4); DrawRight(g, now.ToString("HH:mm"), F6B, C_MUTED, 155, 4);
            DrawText(g, "> app : " + ClipPx(g, string.IsNullOrEmpty(s.ActiveProcessName) ? "idle" : s.ActiveProcessName, F6, 98), F6, C_CYAN, 5, 19);
            DrawText(g, string.Format("> cpu : {0}% ({1}) {2:F1}G", s.CpuUsage, FmtT(s.CpuTemp), s.CpuFreqGhz), F6, Color.White, 5, 33);
            DrawText(g, string.Format("> mem : {0:F1}/{1:F0}G ({2}%)", s.RamUsedGb, s.RamTotalGb, s.RamPct), F6, C_PURPLE, 5, 47);
            DrawText(g, string.Format("> dsk : {0} {1:F0}G free", s.SystemDriveLetter, s.DiskFreeGb), F6, C_YELLOW, 5, 61);
            DrawText(g, string.Format("> net : ping {0}ms  up {1}h", s.PingMs >= 0 ? s.PingMs.ToString() : "--", (int)s.Uptime.TotalHours), F6, C_GREEN, 5, 75);
        }

        // ==================== CAT 9: RETRO, SCI-FI & AESTHETIC (R01..R10) ====================
        static void R_R01_SynthwaveOutrun(Graphics g, LiveState s, DateTime now) {
            using (var sky = new LinearGradientBrush(new Rectangle(0, 0, 160, 56), Color.FromArgb(12, 4, 34), Color.FromArgb(115, 18, 86), 90f)) g.FillRectangle(sky, 0, 0, 160, 56);
            for (int i = 0; i < 12; i++) g.FillRectangle(Brushes.White, (i * 29 + 7) % 156, (i * 13 + 3) % 24, 1, 1);
            var st = g.Save(); g.SetClip(new Rectangle(0, 0, 160, 56));
            using (var halo = new SolidBrush(Color.FromArgb(55, 255, 60, 140))) g.FillEllipse(halo, 49, 15, 62, 62);
            using (var sg = new LinearGradientBrush(new Rectangle(54, 20, 52, 52), Color.FromArgb(255, 235, 60), Color.FromArgb(255, 28, 130), 90f)) g.FillEllipse(sg, 54, 20, 52, 52);
            using (var cut = new SolidBrush(Color.FromArgb(88, 14, 78))) { g.FillRectangle(cut, 52, 38, 56, 1); g.FillRectangle(cut, 52, 43, 56, 2); g.FillRectangle(cut, 52, 48, 56, 2); g.FillRectangle(cut, 52, 53, 56, 3); }
            g.Restore(st);
            using (var gnd = new SolidBrush(Color.FromArgb(10, 4, 24))) g.FillRectangle(gnd, 0, 56, 160, 40);
            var st2 = g.Save(); g.SetClip(new Rectangle(0, 57, 160, 39));
            int[] xs = { -80, -30, 10, 45, 80, 115, 150, 190, 240 };
            using (var rp = new Pen(Color.FromArgb(135, 0, 230, 255), 1f)) foreach (int bx in xs) g.DrawLine(rp, 80, 40, bx, 96);
            double scroll = (s.FrameCount * 0.14) % 1.0;
            for (int i = 0; i < 6; i++) { double t = (i + scroll) / 6.0; int y = 57 + (int)(t * t * 39); using (var hp = new Pen(Color.FromArgb(75 + (int)(t * 155), 0, 235, 255), 1f)) g.DrawLine(hp, 0, y, 160, y); }
            g.Restore(st2);
            using (var hz = new Pen(Color.FromArgb(255, 70, 205), 2f)) g.DrawLine(hz, 0, 56, 160, 56);
            string hm = now.ToString("HH:mm");
            DrawCenter(g, hm, F24, Color.FromArgb(170, 255, 20, 145), 81, 16); DrawCenter(g, hm, F24, Color.White, 80, 14);
            DrawGlassCard(g, 18, 77, 124, 14, 4, Color.FromArgb(200, 10, 4, 24), Color.FromArgb(125, 0, 235, 255), 0);
            DrawCenter(g, ClipPx(g, now.ToString("dd.MM.yyyy") + " " + TrDay(now.DayOfWeek) + (s.WeatherLoaded ? " | " + s.WeatherTempC + "°" : ""), F6B, 118), F6B, Color.FromArgb(255, 225, 110), 80, 79);
        }

        static void R_R02_MatrixRain(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.Black);
            for (int c = 0; c < 16; c++) {
                int x = 3 + c * 10, head = ((s.FrameCount * (2 + (c % 3)) + c * 17) % 110) - 10;
                for (int t = 0; t < 5; t++) {
                    int y = head - t * 11;
                    if (y < -6 || y > 96) continue;
                    char ch = (char)('0' + ((c * 7 + t * 3 + s.FrameCount) % 10));
                    DrawText(g, ch.ToString(), F6B, t == 0 ? Color.White : Color.FromArgb(Math.Max(40, 230 - t * 48), 0, 255, 70), x, y);
                }
            }
            DrawGlassCard(g, 32, 28, 96, 40, 6, Color.FromArgb(220, 4, 14, 6), Color.FromArgb(0, 255, 70), 30);
            DrawCenter(g, now.ToString("HH:mm"), F16, Color.FromArgb(0, 255, 95), 80, 34);
        }

        static void R_R03_GameBoyDmg(Graphics g, LiveState s, DateTime now) {
            Color gb0 = Color.FromArgb(155, 188, 15), gb1 = Color.FromArgb(139, 172, 15), gb2 = Color.FromArgb(48, 98, 48), gb3 = Color.FromArgb(15, 56, 15);
            g.Clear(gb0);
            using (var p = new Pen(gb3, 2f)) g.DrawRectangle(p, 3, 3, 153, 89);
            using (var b = new SolidBrush(gb2)) g.FillRectangle(b, 5, 5, 150, 14);
            DrawText(g, "DOT MATRIX X68", F6B, gb0, 9, 7); DrawRight(g, now.ToString("HH:mm"), F6B, gb0, 151, 7);
            DrawText(g, "CPU " + FmtTC(s.CpuTemp) + " " + s.CpuUsage + "%", F8, gb3, 10, 26);
            using (var b = new SolidBrush(gb1)) g.FillRectangle(b, 10, 40, 140, 6);
            using (var b = new SolidBrush(gb3)) g.FillRectangle(b, 10, 40, s.CpuUsage * 140 / 100, 6);
            DrawText(g, "GPU " + (s.GpuTempOk ? FmtTC(s.GpuTemp) : "--°C") + " " + (s.GpuOk ? s.GpuUsage + "%" : "--"), F8, gb3, 10, 52);
            using (var b = new SolidBrush(gb1)) g.FillRectangle(b, 10, 66, 140, 6);
            using (var b = new SolidBrush(gb3)) g.FillRectangle(b, 10, 66, (s.GpuOk ? s.GpuUsage : 0) * 140 / 100, 6);
            DrawText(g, "RAM " + s.RamPct + "%  " + FmtW(s), F6B, gb2, 10, 78);
        }

        static void R_R04_PipBoyTerminal(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(4, 16, 6));
            Color pb = Color.FromArgb(30, 255, 90);
            using (var sc = new Pen(Color.FromArgb(24, 30, 255, 90))) for (int y = 0; y < 96; y += 3) g.DrawLine(sc, 0, y, 160, y);
            using (var p = new Pen(pb, 1.5f)) g.DrawLine(p, 5, 16, 155, 16);
            DrawText(g, "PIP-OS " + AppMeta.ShortVersion, F7, pb, 6, 4); DrawRight(g, now.ToString("HH:mm"), F7, pb, 154, 4);
            DrawText(g, "CPU " + FmtT(s.CpuTemp), F7, pb, 6, 22); DrawBar(g, 58, 25, 96, 7, s.CpuUsage, pb);
            DrawText(g, "GPU " + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°"), F7, pb, 6, 40); DrawBar(g, 58, 43, 96, 7, s.GpuOk ? s.GpuUsage : 0, pb);
            DrawText(g, "RAM " + s.RamPct + "%", F7, pb, 6, 58); DrawBar(g, 58, 61, 96, 7, s.RamPct, pb);
            DrawText(g, "PWR " + (s.HasBattery ? s.BatteryPct + "%" : "AC") + "  " + FmtW(s), F6B, pb, 6, 78);
        }

        static void R_R05_StarTrekLcars(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.Black);
            Color amb = Color.FromArgb(255, 155, 50), lav = Color.FromArgb(185, 130, 245), pch = Color.FromArgb(255, 115, 100);
            using (var b = new SolidBrush(amb)) { FillRoundRect(g, b, 3, 3, 28, 30, 8); g.FillRectangle(b, 20, 3, 137, 13); }
            using (var b = new SolidBrush(lav)) FillRoundRect(g, b, 3, 36, 24, 26, 6);
            using (var b = new SolidBrush(pch)) FillRoundRect(g, b, 3, 65, 24, 28, 6);
            DrawText(g, "LCARS 47", F6B, Color.Black, 34, 4); DrawRight(g, now.ToString("HH:mm"), F6B, Color.Black, 153, 4);
            DrawText(g, "CPU  " + FmtTC(s.CpuTemp) + "  " + s.CpuUsage + "%", F8, amb, 34, 24);
            DrawText(g, "GPU  " + (s.GpuTempOk ? FmtTC(s.GpuTemp) : "--°C") + "  " + (s.GpuOk ? s.GpuUsage + "%" : "--"), F8, lav, 34, 44);
            DrawText(g, "RAM  " + s.RamPct + "%  " + FmtW(s), F7, pch, 34, 64);
            DrawText(g, ShortCity(s.WeatherCity).ToUpper() + " " + FmtWT(s), F6, Color.White, 34, 80);
        }

        static void R_R06_RetroCrtAmber(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(14, 8, 2));
            Color a = Color.FromArgb(255, 175, 45);
            using (var p = new Pen(a, 1f)) g.DrawRectangle(p, 3, 3, 153, 89);
            DrawText(g, "CRT-TERM // X68", F7, a, 8, 6); DrawRight(g, now.ToString("HH:mm"), F7, a, 151, 6);
            DrawText(g, string.Format("CPU : {0}  [{1}%]", FmtTC(s.CpuTemp), s.CpuUsage), F7, a, 8, 24);
            DrawText(g, string.Format("GPU : {0}  [{1}%]", s.GpuTempOk ? FmtTC(s.GpuTemp) : "--°C", s.GpuOk ? s.GpuUsage : 0), F7, a, 8, 39);
            DrawText(g, string.Format("NET : D:{0} U:{1}", FmtSpd(s.NetDownMBps), FmtSpd(s.NetUpMBps)), F7, a, 8, 54);
            DrawText(g, string.Format("UP  : {0}h {1}m  {2}", (int)s.Uptime.TotalHours, s.Uptime.Minutes, FmtW(s)), F7, a, 8, 70);
        }

        static void R_R07_Vaporwave95(Graphics g, LiveState s, DateTime now) {
            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), Color.FromArgb(255, 110, 195), Color.FromArgb(40, 210, 235), 135f)) g.FillRectangle(bg, 0, 0, 160, 96);
            using (var w = new SolidBrush(Color.FromArgb(225, 225, 232))) g.FillRectangle(w, 8, 8, 144, 80);
            using (var tb = new LinearGradientBrush(new Rectangle(10, 10, 140, 14), Color.FromArgb(12, 36, 130), Color.FromArgb(155, 60, 195), 0f)) g.FillRectangle(tb, 10, 10, 140, 14);
            DrawText(g, "VGN_X68.EXE", F6B, Color.White, 13, 12); DrawRight(g, "[X]", F6B, Color.White, 148, 12);
            DrawCenter(g, now.ToString("HH:mm"), F20, Color.FromArgb(22, 24, 36), 80, 29);
            DrawCenter(g, ClipPx(g, s.MediaPlaying ? s.MediaTitle : (ShortCity(s.WeatherCity) + " " + FmtWT(s)), F6B, 132), F6B, Color.FromArgb(120, 25, 120), 80, 68);
        }

        static void R_R08_BiosPost(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(4, 12, 46));
            DrawText(g, "VGN-BIOS " + AppMeta.ShortVersion + " POST", F7, C_YELLOW, 5, 4); DrawRight(g, now.ToString("HH:mm"), F7, Color.White, 155, 4);
            DrawText(g, "CPU: " + ClipPx(g, s.CpuModel, F6, 120), F6, Color.White, 5, 20);
            DrawText(g, "GPU: " + ClipPx(g, s.GpuModel, F6, 120), F6, Color.White, 5, 33);
            DrawText(g, string.Format("MEM: {0:F0}GB ({1}% USED)", s.RamTotalGb, s.RamPct), F6, C_CYAN, 5, 46);
            DrawText(g, string.Format("TMP: C={0} G={1}", FmtTC(s.CpuTemp), s.GpuTempOk ? FmtTC(s.GpuTemp) : "--°C"), F6, C_GREEN, 5, 59);
            DrawText(g, "STATUS: ALL SYSTEMS OK", F6B, C_YELLOW, 5, 76);
        }

        static void R_R09_TokyoCyber(Graphics g, LiveState s, DateTime now) {
            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), Color.FromArgb(18, 12, 42), Color.FromArgb(8, 10, 20), 135f)) g.FillRectangle(bg, 0, 0, 160, 96);
            using (var p = new Pen(Color.FromArgb(255, 45, 95), 2f)) { g.DrawLine(p, 0, 12, 54, 12); g.DrawLine(p, 106, 84, 160, 84); }
            DrawText(g, "TOKYO // X68", F6B, Color.FromArgb(255, 75, 120), 6, 1); DrawRight(g, FmtWT(s), F7, C_CYAN, 154, 3);
            DrawCenter(g, now.ToString("HH:mm"), F24, Color.White, 80, 18);
            DrawText(g, "CPU " + FmtT(s.CpuTemp), F7, C_CYAN, 6, 66); DrawRight(g, "GPU " + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°"), F7, C_GREEN, 154, 66);
        }

        static void R_R10_AuroraBorealis(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(5, 8, 22));
            for (int i = 0; i < 160; i += 4) {
                float y1 = 22 + (float)(Math.Sin(i * 0.05 + s.FrameCount * 0.12) * 14);
                using (var b = new SolidBrush(Color.FromArgb(48, 0, 235, 165))) g.FillRectangle(b, i, y1, 4, 24);
                float y2 = 34 + (float)(Math.Cos(i * 0.04 - s.FrameCount * 0.1) * 12);
                using (var b = new SolidBrush(Color.FromArgb(38, 155, 75, 255))) g.FillRectangle(b, i, y2, 4, 20);
            }
            DrawCenter(g, now.ToString("HH:mm"), F24, Color.White, 80, 18);
            DrawCenter(g, ShortCity(s.WeatherCity) + " " + FmtWT(s) + " • " + now.ToString("dd.MM"), F6B, Color.FromArgb(180, 245, 225), 80, 68);
        }

        // ==================== CAT 10: INTERACTIVE, ANIMATION & NATIVE OSD (E01..E10) ====================
        static void R_E01_BongoCat(Graphics g, LiveState s, DateTime now) {
            DrawText(g, "WPM: " + s.Wpm, F7, C_CYAN, 6, 4); DrawRight(g, now.ToString("HH:mm"), F7, C_MUTED, 154, 4);
            using (var desk = new SolidBrush(Color.FromArgb(34, 42, 60))) g.FillRectangle(desk, 0, 68, 160, 28);
            using (var p = new Pen(C_CYAN, 1.5f)) g.DrawLine(p, 0, 68, 160, 68);
            using (var cat = new SolidBrush(Color.White)) {
                g.FillEllipse(cat, 52, 26, 56, 46);
                g.FillPolygon(cat, new[] { new Point(56, 36), new Point(62, 16), new Point(74, 30) });
                g.FillPolygon(cat, new[] { new Point(104, 36), new Point(98, 16), new Point(86, 30) });
            }
            using (var ear = new SolidBrush(Color.Pink)) {
                g.FillPolygon(ear, new[] { new Point(60, 32), new Point(63, 21), new Point(70, 30) });
                g.FillPolygon(ear, new[] { new Point(100, 32), new Point(97, 21), new Point(90, 30) });
            }
            g.FillEllipse(Brushes.Black, 68, 42, 5, 5); g.FillEllipse(Brushes.Black, 87, 42, 5, 5);
            DrawCenter(g, "ω", F8, Color.Black, 80, 48);
            bool slapL = s.KeyPressedNow && (s.FrameCount % 2 == 0), slapR = s.KeyPressedNow && (s.FrameCount % 2 == 1);
            using (var paw = new SolidBrush(Color.White)) {
                g.FillEllipse(paw, 44, slapL ? 63 : 51, 16, 10); g.FillEllipse(paw, 100, slapR ? 63 : 51, 16, 10);
            }
            DrawCenter(g, "TUŞ: " + s.DailyKeys, F6B, C_YELLOW, 80, 77);
        }

        static void R_E02_PixelAquarium(Graphics g, LiveState s, DateTime now) {
            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), Color.FromArgb(6, 28, 62), Color.FromArgb(4, 14, 34), 90f)) g.FillRectangle(bg, 0, 0, 160, 96);
            using (var sand = new SolidBrush(Color.FromArgb(140, 118, 72))) g.FillRectangle(sand, 0, 84, 160, 12);
            // Kelp
            using (var kp = new Pen(C_GREEN, 2.5f)) {
                int sw = (int)(Math.Sin(s.FrameCount * 0.25) * 4);
                g.DrawLine(kp, 18, 84, 18 + sw, 56); g.DrawLine(kp, 142, 84, 142 - sw, 50);
            }
            // 3 colorful fish
            DrawFish(g, (s.FrameCount * 4) % 180 - 10, 34 + (int)(Math.Sin(s.FrameCount * 0.2) * 5), C_ORANGE, true);
            DrawFish(g, 170 - ((s.FrameCount * 3 + 50) % 180), 58 + (int)(Math.Cos(s.FrameCount * 0.25) * 5), C_CYAN, false);
            DrawFish(g, (s.FrameCount * 5 + 90) % 180 - 10, 70, C_YELLOW, true);
            // Bubbles
            for (int i = 0; i < 4; i++) {
                int bx = 25 + i * 38, by = 82 - ((s.FrameCount * 4 + i * 21) % 72);
                using (var bp = new Pen(Color.FromArgb(140, Color.LightCyan))) g.DrawEllipse(bp, bx, by, 4, 4);
            }
            DrawCenter(g, now.ToString("HH:mm"), F10, Color.White, 80, 4);
        }
        static void DrawFish(Graphics g, int x, int y, Color col, bool right) {
            using (var b = new SolidBrush(col)) {
                g.FillEllipse(b, x, y, 16, 9);
                if (right) g.FillPolygon(b, new[] { new Point(x, y + 4), new Point(x - 6, y), new Point(x - 6, y + 9) });
                else g.FillPolygon(b, new[] { new Point(x + 16, y + 4), new Point(x + 22, y), new Point(x + 22, y + 9) });
            }
            g.FillRectangle(Brushes.Black, right ? x + 11 : x + 3, y + 3, 2, 2);
        }

        static void R_E03_RetroPong(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.Black);
            using (var net = new Pen(Color.FromArgb(55, 65, 85)) { DashStyle = DashStyle.Dot }) g.DrawLine(net, 80, 0, 80, 96);
            int bx = 14 + Math.Abs(((s.FrameCount * 7) % 264) - 132), by = 10 + Math.Abs(((s.FrameCount * 5) % 152) - 76);
            int pyL = Math.Max(6, Math.Min(68, by - 11)), pyR = Math.Max(6, Math.Min(68, by - 11));
            g.FillRectangle(Brushes.White, 6, pyL, 4, 22); g.FillRectangle(Brushes.White, 150, pyR, 4, 22);
            using (var gl = new SolidBrush(Color.FromArgb(75, C_CYAN))) g.FillEllipse(gl, bx - 4, by - 4, 12, 12);
            g.FillRectangle(Brushes.White, bx, by, 5, 5);
            DrawCenter(g, now.ToString("HH"), F13, Color.White, 48, 8); DrawCenter(g, now.ToString("mm"), F13, Color.White, 112, 8);
        }

        static void R_E04_LunaCyberDog(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(10, 14, 22));
            DrawText(g, "LUNA • " + (s.Wpm > 35 ? "KOŞUYOR!" : s.Wpm > 0 ? "YÜRÜYOR" : "UYUYOR zZz"), F6B, C_CYAN, 6, 4);
            DrawRight(g, s.Wpm + " WPM", F6B, C_YELLOW, 154, 4);
            using (var gnd = new Pen(C_LOQ_BRD, 2f)) g.DrawLine(gnd, 0, 74, 160, 74);
            int x = s.Wpm > 0 ? ((s.FrameCount * Math.Max(3, s.Wpm / 8)) % 140) : 64;
            int y = s.Wpm > 0 ? (54 - (s.FrameCount % 2) * 3) : 60;
            using (var b = new SolidBrush(Color.White)) {
                g.FillRectangle(b, x, y, 22, 12); // body
                g.FillRectangle(b, x + 16, y - 8, 12, 11); // head
                g.FillRectangle(b, x - 4, y - 2, 5, 4); // tail
                int leg = s.Wpm > 0 ? ((s.FrameCount % 2 == 0) ? 2 : -2) : 0;
                g.FillRectangle(b, x + 2 + leg, y + 12, 3, 6); g.FillRectangle(b, x + 16 - leg, y + 12, 3, 6);
            }
            g.FillRectangle(Brushes.Black, x + 24, y - 5, 2, 2);
            if (s.Wpm == 0) DrawText(g, "z Z", F7, C_CYAN, x + 28, y - 16 - (s.FrameCount % 4));
            DrawCenter(g, now.ToString("HH:mm"), F7, C_MUTED, 80, 80);
        }

        static void R_E05_CozyFireplace(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(18, 10, 8));
            using (var logs = new SolidBrush(Color.FromArgb(95, 52, 24))) { g.FillRectangle(logs, 32, 74, 96, 10); g.FillRectangle(logs, 44, 68, 72, 8); }
            for (int i = 0; i < 9; i++) {
                int fx = 40 + i * 10, fh = 18 + (int)(Math.Abs(Math.Sin(s.FrameCount * 0.45 + i * 1.1)) * 28);
                using (var f1 = new SolidBrush(Color.FromArgb(220, 255, 85, 10))) g.FillPolygon(f1, new[] { new Point(fx - 7, 72), new Point(fx, 72 - fh), new Point(fx + 7, 72) });
                using (var f2 = new SolidBrush(Color.FromArgb(230, 255, 220, 60))) g.FillPolygon(f2, new[] { new Point(fx - 4, 72), new Point(fx, 72 - fh / 2), new Point(fx + 4, 72) });
            }
            for (int i = 0; i < 5; i++) {
                int sy = 56 - ((s.FrameCount * 5 + i * 13) % 45);
                using (var sp = new SolidBrush(C_YELLOW)) g.FillRectangle(sp, 46 + i * 16, sy, 2, 2);
            }
            DrawText(g, now.ToString("HH:mm"), F10, Color.FromArgb(255, 220, 160), 6, 4); DrawRight(g, FmtWT(s), F10, C_ORANGE, 154, 4);
        }

        static void R_E06_WarpStarfield(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.Black);
            int spd = 2 + Math.Max(s.CpuUsage, s.Wpm) / 14;
            for (int i = 0; i < 28; i++) {
                double ang = i * 2.39996;
                double r = ((i * 19 + s.FrameCount * spd) % 76) + 4;
                float x1 = 80 + (float)(r * Math.Cos(ang)), y1 = 48 + (float)(r * 0.62 * Math.Sin(ang));
                float x2 = 80 + (float)((r + spd * 1.6) * Math.Cos(ang)), y2 = 48 + (float)((r + spd * 1.6) * 0.62 * Math.Sin(ang));
                using (var p = new Pen(Color.FromArgb(Math.Min(255, 80 + (int)(r * 2.2)), 190, 235, 255), 1.3f)) g.DrawLine(p, x1, y1, x2, y2);
            }
            DrawCenter(g, now.ToString("HH:mm"), F16, Color.White, 80, 34);
        }

        static void R_E07_AudioPlasmaOrb(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(6, 8, 16));
            int r = 20 + (int)(Math.Max(0.05f, s.AudioPeak) * 20);
            DrawNeonArc(g, 80, 48, r, 0, 359, 3.5f, MixCol(C_CYAN, C_PURPLE, s.AudioPeak));
            DrawCenter(g, now.ToString("HH:mm"), F13, Color.White, 80, 38);
            DrawCenter(g, s.MediaPlaying ? ClipPx(g, s.MediaTitle, F55, 136) : "SES ÇEMBERİ", F55, C_CYAN, 80, 82);
        }

        static void R_E08_MiniKeyMatrix(Graphics g, LiveState s, DateTime now) {
            DrawText(g, "VGN X68 MATRİS", F6B, C_CYAN, 6, 4); DrawRight(g, s.Wpm + " WPM", F6B, C_YELLOW, 154, 4);
            DrawGlassCard(g, 6, 20, 148, 54, 5, Color.FromArgb(16, 20, 30), C_LOQ_BRD, 30);
            int hot = s.KeyPressedNow ? (Math.Abs(s.LastPressedKeyHint) % 68) : -1;
            for (int r = 0; r < 5; r++)
                for (int c = 0; c < 14; c++) {
                    int idx = r * 14 + c;
                    bool lit = idx == hot;
                    using (var b = new SolidBrush(lit ? Color.FromArgb(234, 86, 48) : Color.FromArgb(34, 42, 58)))
                        g.FillRectangle(b, 12 + c * 10, 26 + r * 9, 8, 7);
                }
            string kbBat = s.KbBatteryPct >= 0 ? (" • KB %" + s.KbBatteryPct) : "";
            DrawText(g, "TUŞ: " + s.DailyKeys + kbBat, F6, C_MUTED, 6, 80); DrawRight(g, now.ToString("HH:mm"), F6B, Color.White, 154, 80);
        }

        static void R_E09_TempPlasmaFlame(Graphics g, LiveState s, DateTime now) {
            int t = Math.Max(s.CpuTemp, s.GpuTempOk ? s.GpuTemp : 0);
            Color fc = t >= 80 ? C_RED : t >= 65 ? C_ORANGE : C_CYAN;
            g.Clear(Color.Black);
            for (int i = 0; i < 16; i++) {
                int h = 16 + (int)(Math.Max(20, t) * 0.55) + (int)(Math.Sin(s.FrameCount * 0.5 + i * 0.9) * 10);
                using (var lg = new LinearGradientBrush(new Rectangle(i * 10, 96 - h, 10, Math.Max(4, h)), Color.FromArgb(0, fc), fc, 90f))
                    g.FillRectangle(lg, i * 10, 96 - h, 10, h);
            }
            DrawCenter(g, FmtTC(t), F20, Color.White, 80, 18);
            DrawCenter(g, "CPU " + FmtT(s.CpuTemp) + " • GPU " + (s.GpuTempOk ? FmtT(s.GpuTemp) : "--°"), F6B, Color.White, 80, 78);
        }

        static void R_E10_NativePlaceholder(Graphics g, LiveState s, DateTime now) {
            g.Clear(Color.FromArgb(14, 20, 30));
            DrawGlassCard(g, 8, 10, 144, 76, 6, C_CARD, C_GREEN, 40);
            DrawCenter(g, "E10 • YERLEŞİK OSD", F8, C_GREEN, 80, 24);
            DrawCenter(g, "Canlı yayın durur,", F7, Color.White, 80, 44);
            DrawCenter(g, "klavye OSD'si açılır.", F7, C_MUTED, 80, 58);
        }

        // ==================== CAT 11: FUNNY & DESK TOYS (F01..F10 — PURE FUN!) ====================
        static void R_F01_BouncingDvd(Graphics g, LiveState s) {
            g.Clear(Color.Black);
            _dvdX += _dvdVx; _dvdY += _dvdVy;
            bool hitX = false, hitY = false;
            if (_dvdX <= 2 || _dvdX >= 112) { _dvdVx = -_dvdVx; _dvdX = Math.Max(2, Math.Min(112, _dvdX)); hitX = true; }
            if (_dvdY <= 2 || _dvdY >= 68)  { _dvdVy = -_dvdVy; _dvdY = Math.Max(2, Math.Min(68, _dvdY)); hitY = true; }
            if (hitX || hitY) _dvdColIdx = (_dvdColIdx + 1) % DvdCols.Length;
            if (hitX && hitY) _dvdCornerFlash = 8;
            Color col = DvdCols[_dvdColIdx];
            if (_dvdCornerFlash > 0) {
                _dvdCornerFlash--;
                using (var p = new Pen(C_YELLOW, 3f)) g.DrawRectangle(p, 1, 1, 157, 93);
                DrawCenter(g, "KÖŞEYE DEĞDİ!!", F8, C_YELLOW, 80, 4);
            }
            using (var b = new SolidBrush(Color.FromArgb(42, col))) FillRoundRect(g, b, (int)_dvdX - 2, (int)_dvdY - 2, 50, 28, 6);
            DrawCenter(g, "DVD", F13, col, (int)_dvdX + 23, (int)_dvdY - 2);
            using (var b = new SolidBrush(col)) g.FillEllipse(b, (int)_dvdX + 4, (int)_dvdY + 19, 38, 5);
        }

        static void R_F02_NyanCat(Graphics g, LiveState s) {
            g.Clear(Color.FromArgb(10, 24, 62));
            for (int i = 0; i < 14; i++) { int sx = (160 - ((s.FrameCount * 5 + i * 29) % 160)); g.FillRectangle(Brushes.White, sx, (i * 17 + 5) % 90, 2, 2); }
            Color[] rb = { Color.Red, Color.Orange, Color.Yellow, Color.Lime, Color.DeepSkyBlue, Color.Magenta };
            for (int seg = 0; seg < 10; seg++) {
                int rx = 4 + seg * 7, dy = ((seg + s.FrameCount) % 2 == 0) ? -2 : 2;
                for (int c = 0; c < 6; c++) using (var b = new SolidBrush(rb[c])) g.FillRectangle(b, rx, 32 + dy + c * 5, 7, 5);
            }
            int cy = 28 + (s.FrameCount % 2 == 0 ? 0 : 2);
            using (var pop = new SolidBrush(Color.FromArgb(245, 200, 130))) FillRoundRect(g, pop, 72, cy, 40, 32, 4);
            using (var fr = new SolidBrush(Color.HotPink)) FillRoundRect(g, fr, 76, cy + 4, 32, 24, 3);
            using (var cat = new SolidBrush(Color.Gray)) {
                g.FillEllipse(cat, 102, cy + 6, 24, 22);
                g.FillPolygon(cat, new[] { new Point(104, cy + 10), new Point(108, cy + 1), new Point(113, cy + 8) });
                g.FillPolygon(cat, new[] { new Point(124, cy + 10), new Point(121, cy + 1), new Point(116, cy + 8) });
            }
            g.FillRectangle(Brushes.Black, 108, cy + 14, 3, 3); g.FillRectangle(Brushes.Black, 118, cy + 14, 3, 3);
            g.FillRectangle(Brushes.HotPink, 105, cy + 19, 3, 2); g.FillRectangle(Brushes.HotPink, 120, cy + 19, 3, 2);
        }

        static void R_F03_TurkishTea(Graphics g, LiveState s) {
            g.Clear(Color.FromArgb(16, 12, 12));
            // Rising steam
            for (int i = 0; i < 3; i++) {
                int x = 66 + i * 14 + (int)(Math.Sin(s.FrameCount * 0.4 + i) * 3);
                int y = 26 - ((s.FrameCount * 3 + i * 7) % 18);
                using (var p = new Pen(Color.FromArgb(150, Color.White), 2f)) g.DrawArc(p, x - 3, y, 6, 10, 90, 180);
            }
            // Saucer
            using (var pl = new SolidBrush(Color.FromArgb(185, 195, 210))) g.FillEllipse(pl, 46, 72, 68, 10);
            // Ince belli glass silhouette
            Point[] glass = { new Point(62, 30), new Point(98, 30), new Point(92, 50), new Point(96, 74), new Point(64, 74), new Point(68, 50) };
            using (var tea = new LinearGradientBrush(new Rectangle(62, 38, 36, 36), Color.FromArgb(205, 42, 18), Color.FromArgb(120, 15, 8), 90f)) {
                var st = g.Save(); g.SetClip(new Rectangle(60, 38, 40, 38)); g.FillPolygon(tea, glass); g.Restore(st);
            }
            using (var rim = new Pen(Color.FromArgb(190, 225, 245, 255), 2f)) g.DrawPolygon(rim, glass);
            DrawCenter(g, "ÇAY HAZIR! ☕", F8, Color.FromArgb(255, 200, 110), 80, 82);
        }

        static void R_F04_ThisIsFine(Graphics g, LiveState s) {
            g.Clear(Color.FromArgb(36, 14, 8));
            // Flickering flames
            for (int i = 0; i < 12; i++) {
                int fx = i * 14 + 4, fh = 28 + (int)(Math.Abs(Math.Sin(s.FrameCount * 0.55 + i)) * 32);
                using (var b = new SolidBrush(Color.FromArgb(225, 255, 95, 15))) g.FillPolygon(b, new[] { new Point(fx - 9, 96), new Point(fx, 96 - fh), new Point(fx + 9, 96) });
                using (var b2 = new SolidBrush(C_YELLOW)) g.FillPolygon(b2, new[] { new Point(fx - 4, 96), new Point(fx, 96 - fh / 2), new Point(fx + 4, 96) });
            }
            // Cute calm dog + hat + coffee mug
            using (var dog = new SolidBrush(Color.FromArgb(215, 165, 95))) { g.FillEllipse(dog, 58, 36, 32, 30); g.FillRectangle(dog, 60, 62, 26, 20); }
            using (var hat = new SolidBrush(Color.FromArgb(40, 36, 42))) { g.FillRectangle(hat, 56, 36, 34, 4); g.FillRectangle(hat, 63, 24, 20, 12); }
            g.FillEllipse(Brushes.White, 64, 45, 7, 7); g.FillEllipse(Brushes.White, 76, 45, 7, 7);
            g.FillEllipse(Brushes.Black, 66, 47, 3, 3); g.FillEllipse(Brushes.Black, 78, 47, 3, 3);
            g.FillRectangle(Brushes.White, 94, 62, 12, 12); // mug
            DrawGlassCard(g, 24, 4, 112, 17, 5, Color.FromArgb(215, 255, 255, 255), Color.Black, 0);
            DrawCenter(g, "SORUN YOK :)", F7, Color.Black, 80, 7);
        }

        static void R_F05_DiscoFrog(Graphics g, LiveState s) {
            Color bg = DvdCols[(s.FrameCount / 2) % DvdCols.Length];
            using (var br = new LinearGradientBrush(new Rectangle(0, 0, 160, 96), Color.FromArgb(55, bg), Color.FromArgb(12, 10, 22), 90f)) g.FillRectangle(br, 0, 0, 160, 96);
            // Disco spotlight beams
            using (var sp = new Pen(Color.FromArgb(70, bg), 10f)) { g.DrawLine(sp, 80, 0, 20 + (s.FrameCount * 9 % 120), 96); g.DrawLine(sp, 80, 0, 140 - (s.FrameCount * 9 % 120), 96); }
            int bounce = (s.FrameCount % 2 == 0) ? 0 : -8;
            using (var fg = new SolidBrush(Color.FromArgb(55, 210, 75))) {
                g.FillEllipse(fg, 54, 40 + bounce, 52, 36);
                g.FillEllipse(fg, 58, 30 + bounce, 16, 16); g.FillEllipse(fg, 86, 30 + bounce, 16, 16);
            }
            g.FillEllipse(Brushes.White, 61, 33 + bounce, 10, 10); g.FillEllipse(Brushes.White, 89, 33 + bounce, 10, 10);
            g.FillEllipse(Brushes.Black, 65, 36 + bounce, 4, 4); g.FillEllipse(Brushes.Black, 93, 36 + bounce, 4, 4);
            using (var sm = new Pen(Color.Black, 2f)) g.DrawArc(sm, 66, 48 + bounce, 28, 14, 10, 160);
            DrawText(g, "♫", F10, C_YELLOW, 22, 22 - bounce); DrawText(g, "♪", F10, C_CYAN, 126, 28 + bounce);
        }

        static void R_F06_PacManChase(Graphics g, LiveState s) {
            g.Clear(Color.Black);
            using (var w = new Pen(Color.FromArgb(30, 80, 255), 3f)) { g.DrawLine(w, 0, 14, 160, 14); g.DrawLine(w, 0, 82, 160, 82); }
            int px = (s.FrameCount * 8) % 190 - 15;
            // Pellets ahead of Pac-Man
            for (int x = 12; x < 156; x += 14) if (x > px + 14) using (var b = new SolidBrush(Color.Wheat)) g.FillEllipse(b, x, 46, 4, 4);
            // Pac-Man
            float mouth = (s.FrameCount % 2 == 0) ? 38f : 8f;
            using (var pm = new SolidBrush(C_YELLOW)) g.FillPie(pm, px, 33, 28, 28, mouth, 360f - mouth * 2f);
            // Ghosts chasing behind
            DrawGhost(g, px - 34, 35, Color.Red); DrawGhost(g, px - 64, 35, Color.HotPink);
        }
        static void DrawGhost(Graphics g, int x, int y, Color col) {
            using (var b = new SolidBrush(col)) { g.FillPie(b, x, y, 22, 22, 180, 180); g.FillRectangle(b, x, y + 11, 22, 13); }
            g.FillEllipse(Brushes.White, x + 4, y + 7, 6, 7); g.FillEllipse(Brushes.White, x + 12, y + 7, 6, 7);
            g.FillEllipse(Brushes.Blue, x + 7, y + 9, 3, 3); g.FillEllipse(Brushes.Blue, x + 15, y + 9, 3, 3);
        }

        static void R_F07_MiniBsod(Graphics g, LiveState s) {
            g.Clear(Color.FromArgb(0, 120, 215));
            DrawText(g, ":(", F20, Color.White, 10, 6);
            DrawText(g, "404_BRAIN_NOT_FOUND", F7, Color.White, 10, 42);
            DrawText(g, "Kahve eksikliği algılandı.", F6, Color.FromArgb(220, 240, 255), 10, 58);
            DrawText(g, "%" + (95 + (s.FrameCount % 5)) + " tamamlandı...", F6B, Color.White, 10, 76);
        }

        static void R_F08_Infinite99Loading(Graphics g, LiveState s) {
            g.Clear(Color.FromArgb(14, 18, 28));
            string[] msgs = { "Az kaldı... söz!", "Bitmek üzere...", "Hemen geliyor...", "Sabır testi..." };
            DrawCenter(g, "YÜKLENİYOR %99.9", F8, C_CYAN, 80, 14);
            DrawGlassCard(g, 12, 36, 136, 20, 4, Color.FromArgb(24, 30, 44), C_CYAN, 20);
            int jitter = (s.FrameCount % 3 == 0) ? 128 : 131;
            using (var b = new LinearGradientBrush(new Rectangle(15, 39, jitter, 14), C_CYAN, C_GREEN, 0f)) FillRoundRect(g, b, 15, 39, jitter, 14, 3);
            DrawCenter(g, msgs[(s.FrameCount / 4) % msgs.Length], F7, C_YELLOW, 80, 68);
        }

        static void R_F09_ChromeDino(Graphics g, LiveState s) {
            g.Clear(Color.FromArgb(238, 240, 244));
            Color dark = Color.FromArgb(56, 62, 72);
            using (var p = new Pen(dark, 2f)) g.DrawLine(p, 0, 78, 160, 78);
            int cx = 160 - ((s.FrameCount * 9) % 180);
            bool jump = cx > 18 && cx < 66;
            int dy = jump ? 32 : 54;
            // Pixel T-Rex
            using (var b = new SolidBrush(dark)) {
                g.FillRectangle(b, 26, dy, 16, 10); // head
                g.FillRectangle(b, 22, dy + 8, 14, 12); // body
                g.FillRectangle(b, 17, dy + 12, 6, 5); // tail
                int l = (s.FrameCount % 2 == 0) ? 0 : 2;
                g.FillRectangle(b, 23, dy + 20, 4, jump ? 4 : 5 - l); g.FillRectangle(b, 30, dy + 20, 4, jump ? 4 : 3 + l);
            }
            g.FillRectangle(Brushes.White, 36, dy + 2, 2, 2);
            // Cactus
            using (var cb = new SolidBrush(Color.FromArgb(40, 135, 65))) {
                g.FillRectangle(cb, cx, 58, 6, 20); g.FillRectangle(cb, cx - 4, 64, 4, 6); g.FillRectangle(cb, cx + 6, 62, 4, 6);
            }
            DrawRight(g, "HI " + (1000 + s.FrameCount * 3).ToString("D5"), F7, dark, 154, 6);
        }

        static void R_F10_UfoCowAbduction(Graphics g, LiveState s) {
            g.Clear(Color.FromArgb(6, 10, 26));
            for (int i = 0; i < 12; i++) g.FillRectangle(Brushes.White, (i * 31 + 5) % 156, (i * 19 + 3) % 55, 1, 1);
            using (var hill = new SolidBrush(Color.FromArgb(24, 92, 46))) g.FillEllipse(hill, -20, 72, 200, 40);
            int ufoX = 80 + (int)(Math.Sin(s.FrameCount * 0.2) * 8);
            // Green Tractor Beam
            using (var beam = new SolidBrush(Color.FromArgb(65, 40, 255, 120)))
                g.FillPolygon(beam, new[] { new Point(ufoX - 10, 28), new Point(ufoX + 10, 28), new Point(ufoX + 28, 86), new Point(ufoX - 28, 86) });
            // UFO
            using (var dome = new SolidBrush(C_CYAN)) g.FillPie(dome, ufoX - 14, 8, 28, 20, 180, 180);
            using (var body = new SolidBrush(Color.Silver)) g.FillEllipse(body, ufoX - 26, 16, 52, 12);
            for (int i = -1; i <= 1; i++) using (var l = new SolidBrush((s.FrameCount + i) % 2 == 0 ? C_YELLOW : C_RED)) g.FillEllipse(l, ufoX + i * 14 - 2, 20, 4, 4);
            // Floating confused cow
            int cowY = 70 - ((s.FrameCount * 3) % 34);
            using (var cw = new SolidBrush(Color.White)) { g.FillRectangle(cw, ufoX - 8, cowY, 16, 9); g.FillRectangle(cw, ufoX + 6, cowY - 3, 6, 6); }
            g.FillRectangle(Brushes.Black, ufoX - 4, cowY + 2, 5, 4); g.FillRectangle(Brushes.Black, ufoX + 2, cowY + 4, 3, 3);
        }
    }
}
