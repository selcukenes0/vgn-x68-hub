using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace VgnX68Hub {
    // ==================== HARDWARE-VERIFIED VGN x SUBOR X68 68-KEY LAYOUT + REAL FN SHORTCUTS ====================
    // Physical layout verified against real VGN x Subor X68 photo & stock-v0113.bin matrix (f:0x38ED4):
    //   Row 0 (y=0): ESC..BKSP (0..15u) + INS (15.25u) + PGUP (16.25u)
    //   Row 1 (y=1): TAB..\    (0..15u) + DEL (15.25u) + PGDN (16.25u)
    //   Row 2 (y=2): CAPS..ENT (0..15u) + [ 1.06" 160x96 TFT DISPLAY SCREEN at x=15.25..17.25 ]
    //   Row 3 (y=3): LSH..RSH  (0..15u) + UP arrow (15.25u) + X68 3-LED indicator (16.25u)
    //   Row 4 (y=4): CTRL..RC  (0..13.75u) + 0.5u blocker + LEFT (14.25u) DOWN (15.25u) RIGHT (16.25u)
    public enum X68KeyRole { Alpha, LeftMod, RightMod, EnterKey, NavTop, Arrow }
    public enum X68Colorway { SuborOriginal = 0, RetroCream = 1, Obsidian = 2, Polar = 3 }

    public struct X68KeySpec {
        public int Idx;       // 0..67
        public int LedIdx;    // Exact firmware LED matrix index (f:0x38ED4 -> cmd 0x0B/0x12 offset = LedIdx * 3!)
        public string Label;
        public float X, Y, W; // in 'u' units (total 17.25u x 5.00u)
        public X68KeyRole Role;
        public string FnWinTr, FnWinEn, FnMacTr, FnMacEn;
        public X68KeySpec(int idx, int ledIdx, string lbl, float x, float y, float w, X68KeyRole role,
            string fnWinTr = "", string fnWinEn = "", string fnMacTr = "", string fnMacEn = "") {
            Idx = idx; LedIdx = ledIdx; Label = lbl; X = x; Y = y; W = w; Role = role;
            FnWinTr = fnWinTr; FnWinEn = string.IsNullOrEmpty(fnWinEn) ? fnWinTr : fnWinEn;
            FnMacTr = string.IsNullOrEmpty(fnMacTr) ? fnWinTr : fnMacTr;
            FnMacEn = string.IsNullOrEmpty(fnMacEn) ? FnWinEn : fnMacEn;
        }
        public string GetFnDesc(bool mac) {
            bool tr = Loc.Current == AppLang.TR;
            return mac ? (tr ? FnMacTr : FnMacEn) : (tr ? FnWinTr : FnWinEn);
        }
    }

    public static class VgnX68Layout {
        // Exact 68 keys in strict 0..67 index order (Keys[i].Idx == i!) matching physical VGN x Subor X68:
        // INS/PGUP at Row 0 (y=0), DEL/PGDN at Row 1 (y=1), 1.06" TFT SCREEN at Row 2 (y=2, next to ENTER)!
        public static readonly X68KeySpec[] Keys = new X68KeySpec[] {
            // Row 0 main (0..13)
            new X68KeySpec(0,  16, "ESC",  0.00f, 0f, 1.00f, X68KeyRole.RightMod, "` / ~", "` / ~"),
            new X68KeySpec(1,  17, "1",    1.00f, 0f, 1.00f, X68KeyRole.Alpha,    "F1", "F1", "Parlaklık -", "Display Bright -"),
            new X68KeySpec(2,  18, "2",    2.00f, 0f, 1.00f, X68KeyRole.Alpha,    "F2", "F2", "Parlaklık +", "Display Bright +"),
            new X68KeySpec(3,  19, "3",    3.00f, 0f, 1.00f, X68KeyRole.Alpha,    "F3", "F3", "Mission Control", "Mission Control"),
            new X68KeySpec(4,  20, "4",    4.00f, 0f, 1.00f, X68KeyRole.Alpha,    "F4", "F4", "Launchpad", "Launchpad"),
            new X68KeySpec(5,  21, "5",    5.00f, 0f, 1.00f, X68KeyRole.Alpha,    "F5", "F5"),
            new X68KeySpec(6,  22, "6",    6.00f, 0f, 1.00f, X68KeyRole.Alpha,    "F6", "F6"),
            new X68KeySpec(7,  23, "7",    7.00f, 0f, 1.00f, X68KeyRole.Alpha,    "F7", "F7", "Önceki Parça", "Prev Track"),
            new X68KeySpec(8,  24, "8",    8.00f, 0f, 1.00f, X68KeyRole.Alpha,    "F8", "F8", "Oynat / Duraklat", "Play / Pause"),
            new X68KeySpec(9,  25, "9",    9.00f, 0f, 1.00f, X68KeyRole.Alpha,    "F9", "F9", "Sonraki Parça", "Next Track"),
            new X68KeySpec(10, 26, "0",   10.00f, 0f, 1.00f, X68KeyRole.Alpha,    "F10", "F10", "Sesi Kapat", "Mute"),
            new X68KeySpec(11, 27, "-",   11.00f, 0f, 1.00f, X68KeyRole.Alpha,    "F11", "F11", "Ses -", "Volume -"),
            new X68KeySpec(12, 28, "=",   12.00f, 0f, 1.00f, X68KeyRole.Alpha,    "F12", "F12", "Ses +", "Volume +"),
            new X68KeySpec(13, 29, "⌫",   13.00f, 0f, 2.00f, X68KeyRole.RightMod, "3sn: Fabrika Sıfırla", "Hold 3s: Factory Reset"),

            // Row 1 main (14..27) + Top-Right Nav Row 0 (28=INS, 29=PGUP at y=0!)
            new X68KeySpec(14, 32, "TAB",  0.00f, 1f, 1.50f, X68KeyRole.LeftMod,  "Mod 19 Tek Tuş Kayıt", "Mode 19 Per-Key Save"),
            new X68KeySpec(15, 33, "Q",    1.50f, 1f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(16, 34, "W",    2.50f, 1f, 1.00f, X68KeyRole.Alpha,    "WASD ↔ Ok Tuşları", "Swap WASD ↔ Arrows"),
            new X68KeySpec(17, 35, "E",    3.50f, 1f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(18, 36, "R",    4.50f, 1f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(19, 37, "T",    5.50f, 1f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(20, 38, "Y",    6.50f, 1f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(21, 39, "U",    7.50f, 1f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(22, 40, "I",    8.50f, 1f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(23, 41, "O",    9.50f, 1f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(24, 42, "P",   10.50f, 1f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(25, 43, "[",   11.50f, 1f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(26, 44, "]",   12.50f, 1f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(27, 45, "\\",  13.50f, 1f, 1.50f, X68KeyRole.RightMod),
            new X68KeySpec(28, 30, "INS", 15.25f, 0f, 1.00f, X68KeyRole.NavTop,   "RGB Efekt Değiştir", "Cycle RGB Effect"),
            new X68KeySpec(29, 62, "PGUP",16.25f, 0f, 1.00f, X68KeyRole.NavTop,   "v13: OSD Kilitli", "v13: OSD Locked"),

            // Row 2 main (30..42) + Top-Right Nav Row 1 (43=DEL, 44=PGDN at y=1!) — TFT sits at Row 2 (y=2)!
            new X68KeySpec(30, 48, "CAPS", 0.00f, 2f, 1.75f, X68KeyRole.LeftMod),
            new X68KeySpec(31, 49, "A",    1.75f, 2f, 1.00f, X68KeyRole.Alpha,    "Windows Modu", "Windows Mode"),
            new X68KeySpec(32, 50, "S",    2.75f, 2f, 1.00f, X68KeyRole.Alpha,    "macOS Modu", "macOS Mode"),
            new X68KeySpec(33, 51, "D",    3.75f, 2f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(34, 52, "F",    4.75f, 2f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(35, 53, "G",    5.75f, 2f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(36, 54, "H",    6.75f, 2f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(37, 55, "J",    7.75f, 2f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(38, 56, "K",    8.75f, 2f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(39, 57, "L",    9.75f, 2f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(40, 58, ";",   10.75f, 2f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(41, 59, "'",   11.75f, 2f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(42, 61, "↵ ENTER",12.75f,2f,2.25f, X68KeyRole.EnterKey),
            new X68KeySpec(43, 46, "DEL", 15.25f, 1f, 1.00f, X68KeyRole.NavTop,   "RGB Aç / Kapat", "Toggle RGB On/Off"),
            new X68KeySpec(44, 63, "PGDN",16.25f, 1f, 1.00f, X68KeyRole.NavTop,   "v13: OSD Kilitli", "v13: OSD Locked"),

            // Row 3 (12 main + UP arrow directly under TFT screen!)
            new X68KeySpec(45, 64, "⇧ SHIFT", 0.00f, 3f, 2.25f, X68KeyRole.LeftMod),
            new X68KeySpec(46, 66, "Z",     2.25f, 3f, 1.00f, X68KeyRole.Alpha,   "BT1 / 3sn Eşleştir", "BT1 / Hold 3s Pair"),
            new X68KeySpec(47, 67, "X",     3.25f, 3f, 1.00f, X68KeyRole.Alpha,   "BT2 / 3sn Eşleştir", "BT2 / Hold 3s Pair"),
            new X68KeySpec(48, 68, "C",     4.25f, 3f, 1.00f, X68KeyRole.Alpha,   "BT3 / 3sn Eşleştir", "BT3 / Hold 3s Pair"),
            new X68KeySpec(49, 69, "V",     5.25f, 3f, 1.00f, X68KeyRole.Alpha,   "3sn: 2.4G Eşleştir", "Hold 3s: 2.4G Pair"),
            new X68KeySpec(50, 70, "B",     6.25f, 3f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(51, 71, "N",     7.25f, 3f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(52, 72, "M",     8.25f, 3f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(53, 73, ",",     9.25f, 3f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(54, 74, ".",    10.25f, 3f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(55, 75, "/",    11.25f, 3f, 1.00f, X68KeyRole.Alpha),
            new X68KeySpec(56, 77, "⇧ SHIFT",12.25f,3f, 2.75f, X68KeyRole.RightMod),
            new X68KeySpec(57, 78, "▲",    15.25f, 3f, 1.00f, X68KeyRole.Arrow,   "RGB Parlaklık +", "RGB Brightness +"),

            // Row 4 (7 main + 0.5u blocker + 3 arrows aligned with right cluster!)
            new X68KeySpec(58, 80, "CTRL",  0.00f, 4f, 1.25f, X68KeyRole.LeftMod),
            new X68KeySpec(59, 81, "WIN",   1.25f, 4f, 1.25f, X68KeyRole.LeftMod, "Win Tuşu Kilidi", "Toggle WinLock"),
            new X68KeySpec(60, 82, "ALT",   2.50f, 4f, 1.25f, X68KeyRole.LeftMod),
            new X68KeySpec(61, 85, "VGN X68", 3.75f, 4f, 6.25f, X68KeyRole.Alpha, "Renk Paleti Seçici", "Color Palette Picker"),
            new X68KeySpec(62, 89, "ALT",  10.00f, 4f, 1.25f, X68KeyRole.RightMod),
            new X68KeySpec(63, 90, "FN",   11.25f, 4f, 1.25f, X68KeyRole.RightMod,"Fn Katmanı", "Fn Layer Key"),
            new X68KeySpec(64, 92, "CTRL", 12.50f, 4f, 1.25f, X68KeyRole.RightMod),
            new X68KeySpec(65, 93, "◄",    14.25f, 4f, 1.00f, X68KeyRole.Arrow,   "RGB Hızı -", "RGB Speed -"),
            new X68KeySpec(66, 94, "▼",    15.25f, 4f, 1.00f, X68KeyRole.Arrow,   "RGB Parlaklık -", "RGB Brightness -"),
            new X68KeySpec(67, 95, "►",    16.25f, 4f, 1.00f, X68KeyRole.Arrow,   "RGB Hızı +", "RGB Speed +")
        };
    }

    // ==================== AUTHENTIC VGN x SUBOR X68 INTERACTIVE 68-KEY VISUAL ====================
    public class VgnX68KeyboardControl : Control {
        public X68Colorway Colorway = X68Colorway.SuborOriginal;
        public bool InteractivePaint = false;
        public bool ShowFnLayer = false;
        public bool MacFnPreview = false;
        public int PreviewRgbMode = 0; // Default 0 (no fake rainbow before real HW/Live RGB sync!)
        public int PreviewRgbBright = 4;
        public int PreviewRgbSpeed = 2;
        public bool PreviewRgbReverse = false;
        public bool PreviewRgbRainbow = true;
        public Color PreviewStaticColor = Color.FromArgb(0, 212, 255);
        public Color PaintBrushColor = Color.FromArgb(0, 212, 255);
        public bool EraserMode = false;
        public uint[] PerKeyColors = new uint[68];
        public Color AccentColor = Color.FromArgb(0, 212, 255);
        public bool CapsLedOn, WinLockLedOn, ConnectedLedOn;

        public event Action<int, Color> KeyPainted;
        public event Action<int> KeyClicked;
        public event Action<int> KeyHovered;
        public event Action TftScreenClicked;

        Bitmap _liveTft;
        int _hoveredKey = -1;
        bool _mouseDown = false;
        double _animPhase = 0;
        RectangleF[] _keyRects = new RectangleF[68];
        RectangleF _tftRect;

        static readonly Font FKey = new Font("Segoe UI", 7.3f, FontStyle.Bold);
        static readonly Font FKeySm = new Font("Segoe UI", 5.9f, FontStyle.Bold);
        static readonly Font FBrand = new Font("Consolas", 6.2f, FontStyle.Bold);

        public VgnX68KeyboardControl() {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.FromArgb(19, 24, 36);
            Cursor = Cursors.Hand;
            for (int i = 0; i < 68; i++) PerKeyColors[i] = 0x00D4FFu;
        }

        public bool NeedsContinuousAnimation {
            get {
                if (ShowFnLayer) return false;
                if (PreviewRgbMode == 0 || PreviewRgbBright == 0 || PreviewRgbMode == 3 || PreviewRgbMode == 19) return false;
                return true;
            }
        }

        public void UpdateLiveTft(Bitmap src) {
            if (src == null) return;
            if (_liveTft == null || _liveTft.Width != src.Width || _liveTft.Height != src.Height) {
                if (_liveTft != null) _liveTft.Dispose();
                _liveTft = new Bitmap(src.Width, src.Height);
            }
            using (var g = Graphics.FromImage(_liveTft)) g.DrawImageUnscaled(src, 0, 0);
            Invalidate(Rectangle.Ceiling(_tftRect));
        }

        public void StepAnimation() {
            if (!NeedsContinuousAnimation) return;
            double spd = (5 - Math.Max(0, Math.Min(4, PreviewRgbSpeed))) * 0.14;
            _animPhase += PreviewRgbReverse ? -spd : spd;
            Invalidate();
        }

        static Color HsvToRgb(double h, double s, double v) {
            h = ((h % 360.0) + 360.0) % 360.0;
            double c = v * s, x = c * (1 - Math.Abs((h / 60.0) % 2 - 1)), m = v - c;
            double r = 0, g = 0, b = 0;
            if (h < 60) { r = c; g = x; } else if (h < 120) { r = x; g = c; }
            else if (h < 180) { g = c; b = x; } else if (h < 240) { g = x; b = c; }
            else if (h < 300) { r = x; b = c; } else { r = c; b = x; }
            return Color.FromArgb((int)((r + m) * 255), (int)((g + m) * 255), (int)((b + m) * 255));
        }

        Color ComputeKeyRgb(int idx) {
            if (ShowFnLayer) {
                var k = VgnX68Layout.Keys[idx];
                if (k.Idx == 63) return AccentColor;
                string fn = k.GetFnDesc(MacFnPreview);
                return !string.IsNullOrEmpty(fn) ? Color.FromArgb(255, 195, 45) : Color.Empty;
            }
            if (PreviewRgbMode == 0 || PreviewRgbBright == 0) return Color.Empty;
            float br = PreviewRgbBright / 4f;
            if (PreviewRgbMode == 19) {
                uint c = PerKeyColors[idx];
                if (c == 0) return Color.Empty;
                return Color.FromArgb((int)(((c >> 16) & 0xFF) * br), (int)(((c >> 8) & 0xFF) * br), (int)((c & 0xFF) * br));
            }
            var ks = VgnX68Layout.Keys[idx];
            if (!PreviewRgbRainbow) {
                double pulse = (PreviewRgbMode == 15 || PreviewRgbMode == 6) ? (0.35 + 0.65 * Math.Abs(Math.Sin(_animPhase))) : 1.0;
                return Color.FromArgb((int)(PreviewStaticColor.R * br * pulse), (int)(PreviewStaticColor.G * br * pulse), (int)(PreviewStaticColor.B * br * pulse));
            }
            double hue = (PreviewRgbMode == 4) ? (_animPhase * 35.0)
                       : (PreviewRgbMode == 5 || PreviewRgbMode == 9) ? ((ks.X + ks.Y * 2.0) * 18.0 - _animPhase * 45.0)
                       : (PreviewRgbMode == 6 || PreviewRgbMode == 17) ? (Math.Sqrt((ks.X - 8.5) * (ks.X - 8.5) + (ks.Y - 2.5) * (ks.Y - 2.5)) * 32.0 - _animPhase * 50.0)
                       : (ks.X * 20.0 - _animPhase * 45.0);
            return HsvToRgb(hue, 0.90, 0.92 * br);
        }

        void GetColorwayPalette(X68KeyRole role, out Color skirtTop, out Color skirtBot, out Color dishTop, out Color dishBot, out Color legend) {
            if (Colorway == X68Colorway.SuborOriginal) {
                // EXACT VGN x Subor X68 "Back In The Game" Original Colorway!
                if (role == X68KeyRole.EnterKey) {
                    skirtTop = Color.FromArgb(228, 198, 28); skirtBot = Color.FromArgb(196, 166, 18);
                    dishTop  = Color.FromArgb(250, 228, 62); dishBot  = Color.FromArgb(240, 212, 42);
                    legend   = Color.FromArgb(52, 34, 102);
                } else if (role == X68KeyRole.RightMod) {
                    skirtTop = Color.FromArgb(218, 60, 128); skirtBot = Color.FromArgb(182, 42, 102);
                    dishTop  = Color.FromArgb(246, 86, 154); dishBot  = Color.FromArgb(232, 68, 138);
                    legend   = Color.White;
                } else if (role == X68KeyRole.LeftMod || role == X68KeyRole.Arrow) {
                    skirtTop = Color.FromArgb(72, 206, 198); skirtBot = Color.FromArgb(52, 174, 168);
                    dishTop  = Color.FromArgb(116, 236, 228); dishBot  = Color.FromArgb(92, 220, 212);
                    legend   = Color.FromArgb(40, 34, 86);
                } else if (role == X68KeyRole.NavTop) {
                    skirtTop = Color.FromArgb(88, 104, 218); skirtBot = Color.FromArgb(66, 80, 186);
                    dishTop  = Color.FromArgb(118, 134, 246); dishBot  = Color.FromArgb(100, 116, 232);
                    legend   = Color.White;
                } else {
                    // Deep Indigo-Purple Alphas + Spacebar
                    skirtTop = Color.FromArgb(58, 40, 112); skirtBot = Color.FromArgb(40, 26, 82);
                    dishTop  = Color.FromArgb(82, 60, 146); dishBot  = Color.FromArgb(66, 46, 124);
                    legend   = Color.FromArgb(245, 248, 255);
                }
            } else if (Colorway == X68Colorway.RetroCream) {
                if (role == X68KeyRole.EnterKey || role == X68KeyRole.Arrow) {
                    skirtTop = Color.FromArgb(204, 66, 36); skirtBot = Color.FromArgb(160, 44, 22);
                    dishTop  = Color.FromArgb(234, 86, 48); dishBot  = Color.FromArgb(212, 68, 34);
                    legend   = Color.FromArgb(255, 248, 240);
                } else if (role == X68KeyRole.LeftMod || role == X68KeyRole.RightMod || role == X68KeyRole.NavTop) {
                    skirtTop = Color.FromArgb(124, 130, 140); skirtBot = Color.FromArgb(94, 100, 110);
                    dishTop  = Color.FromArgb(148, 154, 164); dishBot  = Color.FromArgb(130, 136, 146);
                    legend   = Color.FromArgb(30, 34, 42);
                } else {
                    skirtTop = Color.FromArgb(210, 206, 196); skirtBot = Color.FromArgb(178, 174, 164);
                    dishTop  = Color.FromArgb(238, 234, 224); dishBot  = Color.FromArgb(224, 220, 210);
                    legend   = Color.FromArgb(36, 40, 48);
                }
            } else if (Colorway == X68Colorway.Polar) {
                if (role == X68KeyRole.EnterKey || role == X68KeyRole.Arrow) {
                    skirtTop = Color.FromArgb(28, 138, 184); skirtBot = Color.FromArgb(18, 102, 142);
                    dishTop  = Color.FromArgb(46, 168, 218); dishBot  = Color.FromArgb(32, 146, 194);
                    legend   = Color.White;
                } else if (role != X68KeyRole.Alpha) {
                    skirtTop = Color.FromArgb(186, 204, 220); skirtBot = Color.FromArgb(156, 176, 196);
                    dishTop  = Color.FromArgb(212, 228, 242); dishBot  = Color.FromArgb(196, 214, 230);
                    legend   = Color.FromArgb(28, 42, 62);
                } else {
                    skirtTop = Color.FromArgb(224, 230, 238); skirtBot = Color.FromArgb(198, 206, 216);
                    dishTop  = Color.FromArgb(246, 249, 253); dishBot  = Color.FromArgb(234, 240, 247);
                    legend   = Color.FromArgb(30, 38, 52);
                }
            } else {
                // Obsidian Dark
                if (role == X68KeyRole.EnterKey || role == X68KeyRole.Arrow) {
                    skirtTop = Color.FromArgb(Math.Max(20, AccentColor.R * 3 / 5), Math.Max(20, AccentColor.G * 3 / 5), Math.Max(20, AccentColor.B * 3 / 5));
                    skirtBot = Color.FromArgb(Math.Max(12, AccentColor.R * 2 / 5), Math.Max(12, AccentColor.G * 2 / 5), Math.Max(12, AccentColor.B * 2 / 5));
                    dishTop  = Color.FromArgb(Math.Max(30, AccentColor.R * 4 / 5), Math.Max(30, AccentColor.G * 4 / 5), Math.Max(30, AccentColor.B * 4 / 5));
                    dishBot  = skirtTop; legend = Color.White;
                } else if (role != X68KeyRole.Alpha) {
                    skirtTop = Color.FromArgb(36, 42, 54); skirtBot = Color.FromArgb(24, 28, 38);
                    dishTop  = Color.FromArgb(48, 55, 70); dishBot  = Color.FromArgb(38, 44, 58);
                    legend   = Color.FromArgb(196, 208, 226);
                } else {
                    skirtTop = Color.FromArgb(46, 52, 66); skirtBot = Color.FromArgb(32, 37, 48);
                    dishTop  = Color.FromArgb(62, 70, 86); dishBot  = Color.FromArgb(48, 55, 70);
                    legend   = Color.FromArgb(224, 232, 244);
                }
            }
        }

        static GraphicsPath RoundPath(RectangleF r, float rad) {
            var gp = new GraphicsPath();
            float d = Math.Min(rad * 2, Math.Min(r.Width, r.Height));
            gp.AddArc(r.X, r.Y, d, d, 180, 90);
            gp.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            gp.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            gp.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            gp.CloseFigure();
            return gp;
        }

        protected override void OnPaint(PaintEventArgs e) {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            float padX = 12f, padY = 8f;
            float u = Math.Min((Width - padX * 2) / 18.45f, (Height - padY * 2) / 5.96f);
            float caseW = 18.45f * u, caseH = 5.96f * u;
            float caseX = (Width - caseW) / 2f, caseY = (Height - caseH) / 2f;
            float fieldX = caseX + 0.62f * u, fieldY = caseY + 0.48f * u;

            // 1. Authentic VGN x Subor X68 Chassis
            var caseRect = new RectangleF(caseX, caseY, caseW, caseH);
            Color cTop, cBot, cRim, badgeCol;
            if (Colorway == X68Colorway.SuborOriginal) {
                cTop = Color.FromArgb(182, 244, 240); cBot = Color.FromArgb(140, 214, 212);
                cRim = Color.FromArgb(218, 252, 250); badgeCol = Color.FromArgb(52, 46, 102);
            } else if (Colorway == X68Colorway.RetroCream) {
                cTop = Color.FromArgb(218, 214, 204); cBot = Color.FromArgb(174, 170, 160);
                cRim = Color.FromArgb(242, 239, 232); badgeCol = Color.FromArgb(88, 92, 100);
            } else if (Colorway == X68Colorway.Polar) {
                cTop = Color.FromArgb(232, 238, 246); cBot = Color.FromArgb(196, 206, 220);
                cRim = Color.White; badgeCol = Color.FromArgb(62, 86, 114);
            } else {
                cTop = Color.FromArgb(40, 46, 60); cBot = Color.FromArgb(20, 24, 34);
                cRim = Color.FromArgb(74, 86, 112); badgeCol = Color.FromArgb(132, 146, 172);
            }
            using (var shPath = RoundPath(new RectangleF(caseX + 2, caseY + 4, caseW, caseH), 11f))
            using (var shBr = new SolidBrush(Color.FromArgb(90, 0, 0, 0))) g.FillPath(shBr, shPath);

            using (var gp = RoundPath(caseRect, 10f)) {
                using (var br = new LinearGradientBrush(caseRect, cTop, cBot, 90f)) g.FillPath(br, gp);
                using (var rim = new Pen(cRim, 1.3f)) g.DrawPath(rim, gp);
            }

            // Left-bezel physical 3-mode switch detail (BT / USB / 2.4G — exact VGN X68 signature!)
            var swRect = new RectangleF(caseX + 0.14f * u, fieldY + 0.15f * u, 0.26f * u, 1.45f * u);
            using (var gp = RoundPath(swRect, 3f)) {
                using (var br = new SolidBrush(Color.FromArgb(48, 56, 78))) g.FillPath(br, gp);
                using (var rim = new Pen(Color.FromArgb(100, 120, 160), 0.9f)) g.DrawPath(rim, gp);
            }
            using (var kn = new SolidBrush(Color.FromArgb(220, 230, 245)))
                g.FillRectangle(kn, swRect.X + 2f, swRect.Y + swRect.Height * 0.38f, swRect.Width - 4f, swRect.Height * 0.24f);

            // Recessed dark switch-plate well
            var wellRect = new RectangleF(fieldX - 3.5f, fieldY - 3.5f, 17.25f * u + 7f, 5.00f * u + 7f);
            using (var gp = RoundPath(wellRect, 5.5f))
            using (var br = new SolidBrush(Color.FromArgb(16, 18, 26))) g.FillPath(br, gp);

            // 2. AUTHENTIC ROW-2 1.06" 160x96 TFT DISPLAY MODULE (Right beside ENTER, directly below DEL/PGDN, above UP arrow!)
            var bezelRect = new RectangleF(fieldX + 15.25f * u + 1f, fieldY + 2.00f * u + 1.5f, 2.00f * u - 2f, 1.00f * u - 3f);
            _tftRect = bezelRect;
            using (var gp = RoundPath(bezelRect, 4.0f)) {
                using (var br = new SolidBrush(Color.FromArgb(8, 10, 14))) g.FillPath(br, gp);
                using (var rim = new Pen(Color.FromArgb(62, 70, 88), 1.1f)) g.DrawPath(rim, gp);
            }
            var lcdRect = new RectangleF(bezelRect.X + 0.18f * u, bezelRect.Y + 0.06f * u, bezelRect.Width - 0.36f * u, bezelRect.Height - 0.12f * u);
            if (_liveTft != null) {
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.DrawImage(_liveTft, lcdRect);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            } else {
                using (var br = new SolidBrush(Color.FromArgb(12, 16, 24))) g.FillRectangle(br, lcdRect);
            }
            using (var hi = new Pen(Color.FromArgb(45, 255, 255, 255), 1f))
                g.DrawLine(hi, bezelRect.Left + 4, bezelRect.Top + 1.5f, bezelRect.Right - 4, bezelRect.Top + 1.5f);

            // 3. Hardware X68 Status LEDs beside UP arrow (x=16.25, y=3.00)
            float badgeX = fieldX + 16.25f * u, badgeY = fieldY + 3.00f * u;
            using (var br = new SolidBrush(Color.FromArgb(24, 28, 38)))
            using (var gp = RoundPath(new RectangleF(badgeX + 2f, badgeY + 2f, u - 4f, u - 4f), 4f)) g.FillPath(br, gp);
            using (var b = new SolidBrush(badgeCol == Color.FromArgb(52, 46, 102) ? Color.FromArgb(148, 232, 228) : badgeCol))
                g.DrawString("X68", FBrand, b, badgeX + u * 0.14f, badgeY + u * 0.16f);
            DrawMicroLed(g, badgeX + u * 0.22f, badgeY + u * 0.66f, CapsLedOn ? Color.FromArgb(255, 200, 40) : Color.FromArgb(48, 54, 68));
            DrawMicroLed(g, badgeX + u * 0.48f, badgeY + u * 0.66f, WinLockLedOn ? Color.FromArgb(255, 84, 62) : Color.FromArgb(48, 54, 68));
            DrawMicroLed(g, badgeX + u * 0.74f, badgeY + u * 0.66f, ConnectedLedOn ? Color.FromArgb(0, 232, 148) : Color.FromArgb(48, 54, 68));

            // 4. All 68 Sculpted Keycaps + Plate RGB Halo
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center }) {
                for (int i = 0; i < 68; i++) {
                    var k = VgnX68Layout.Keys[i];
                    var kr = new RectangleF(fieldX + k.X * u + 1.4f, fieldY + k.Y * u + 1.4f, k.W * u - 2.8f, u - 2.8f);
                    _keyRects[i] = kr;
                    Color kc = ComputeKeyRgb(i);

                    if (kc != Color.Empty) {
                        var glowR = new RectangleF(kr.X - 1.2f, kr.Y - 1.2f, kr.Width + 2.4f, kr.Height + 2.4f);
                        using (var gp = RoundPath(glowR, 4.5f))
                        using (var gb = new SolidBrush(Color.FromArgb(ShowFnLayer ? 185 : 135, kc))) g.FillPath(gb, gp);
                    }

                    Color skT, skB, diT, diB, leg;
                    GetColorwayPalette(k.Role, out skT, out skB, out diT, out diB, out leg);

                    if (PreviewRgbMode == 19 && !ShowFnLayer && kc != Color.Empty) {
                        diT = Blend(diT, kc, 0.40f); diB = Blend(diB, kc, 0.34f);
                    } else if (ShowFnLayer && kc != Color.Empty) {
                        diT = Blend(diT, kc, 0.38f); diB = Blend(diB, kc, 0.30f);
                    }

                    using (var gp = RoundPath(kr, 4.0f)) {
                        using (var sk = new LinearGradientBrush(kr, skT, skB, 90f)) g.FillPath(sk, gp);
                        Color brdCol = (i == _hoveredKey) ? AccentColor : Color.FromArgb(45, 0, 0, 0);
                        using (var brd = new Pen(brdCol, i == _hoveredKey ? 1.8f : 0.8f)) g.DrawPath(brd, gp);
                    }

                    var dish = new RectangleF(kr.X + 2.6f, kr.Y + 1.8f, Math.Max(4, kr.Width - 5.2f), Math.Max(4, kr.Height - 5.8f));
                    using (var gp = RoundPath(dish, 2.8f))
                    using (var db = new LinearGradientBrush(dish, diT, diB, 90f)) g.FillPath(db, gp);

                    // Signature Subor X68 pixel-rainbow accent stripe on left side of Spacebar!
                    if (Colorway == X68Colorway.SuborOriginal && k.Idx == 61) {
                        Color[] stripes = { Color.FromArgb(116, 236, 228), Color.FromArgb(248, 224, 62), Color.FromArgb(246, 86, 154), Color.FromArgb(118, 134, 246) };
                        float sw = dish.Width * 0.06f;
                        for (int st = 0; st < stripes.Length; st++)
                            using (var sb = new SolidBrush(stripes[st]))
                                g.FillRectangle(sb, dish.X + dish.Width * 0.08f + st * sw, dish.Y + 1f, sw, dish.Height - 2f);
                    }

                    Color legCol = (Colorway == X68Colorway.Obsidian && kc != Color.Empty && k.Role != X68KeyRole.EnterKey)
                        ? Blend(leg, kc, 0.45f) : leg;
                    Font lf = k.Label.Length > 2 ? FKeySm : FKey;
                    using (var lb = new SolidBrush(legCol)) g.DrawString(k.Label, lf, lb, dish, sf);

                    if (ShowFnLayer && !string.IsNullOrEmpty(k.GetFnDesc(MacFnPreview))) {
                        using (var dot = new SolidBrush(Color.FromArgb(255, 200, 45))) g.FillEllipse(dot, kr.Right - 5.5f, kr.Top + 2.2f, 3.6f, 3.6f);
                    }
                }
            }
        }

        static Color Blend(Color a, Color b, float t) {
            return Color.FromArgb((int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
        }
        static void DrawMicroLed(Graphics g, float x, float y, Color col) {
            using (var b = new SolidBrush(col)) g.FillEllipse(b, x, y, 4.4f, 4.4f);
        }
        int HitTestKey(Point pt) {
            for (int i = 0; i < 68; i++) if (_keyRects[i].Contains(pt)) return i;
            return -1;
        }
        void PaintKeyAt(Point pt) {
            int idx = HitTestKey(pt);
            if (idx < 0) return;
            Color col = EraserMode ? Color.Black : PaintBrushColor;
            uint hex = (uint)((col.R << 16) | (col.G << 8) | col.B);
            if (PerKeyColors[idx] != hex) {
                PerKeyColors[idx] = hex;
                Invalidate();
                if (KeyPainted != null) KeyPainted(idx, col);
            }
        }
        protected override void OnMouseDown(MouseEventArgs e) {
            base.OnMouseDown(e);
            if (_tftRect.Contains(e.Location)) { if (TftScreenClicked != null) TftScreenClicked(); return; }
            int idx = HitTestKey(e.Location);
            if (idx >= 0 && KeyClicked != null) KeyClicked(idx);
            if (InteractivePaint && !ShowFnLayer && e.Button == MouseButtons.Left) { _mouseDown = true; PaintKeyAt(e.Location); }
        }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _mouseDown = false; }
        protected override void OnMouseMove(MouseEventArgs e) {
            base.OnMouseMove(e);
            int idx = HitTestKey(e.Location);
            if (idx != _hoveredKey) { _hoveredKey = idx; Invalidate(); if (KeyHovered != null) KeyHovered(idx); }
            if (_mouseDown && InteractivePaint && !ShowFnLayer) PaintKeyAt(e.Location);
        }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _mouseDown = false; _hoveredKey = -1; Invalidate(); }
        protected override void Dispose(bool disposing) {
            if (disposing && _liveTft != null) { _liveTft.Dispose(); _liveTft = null; }
            base.Dispose(disposing);
        }
    }
}
