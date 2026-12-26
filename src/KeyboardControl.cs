using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace VgnX68Hub {
    // ==================== HARDWARE-VERIFIED VGN X68 68-KEY LAYOUT + REAL FN SHORTCUTS ====================
    public struct X68KeySpec {
        public int Idx;       // 0..67
        public int LedIdx;    // Exact firmware LED matrix index (f:0x38ED4 -> cmd 0x0B/0x12 offset = LedIdx * 3!)
        public string Label;
        public float X, Y, W; // in 'u' units (total 17.25u x 5.00u)
        public string FnWin;  // Firmware-verified Win-mode Fn combo
        public string FnMac;  // Firmware-verified Mac-mode Fn combo
        public X68KeySpec(int idx, int ledIdx, string lbl, float x, float y, float w, string fnWin = "", string fnMac = "") {
            Idx = idx; LedIdx = ledIdx; Label = lbl; X = x; Y = y; W = w; FnWin = fnWin; FnMac = string.IsNullOrEmpty(fnMac) ? fnWin : fnMac;
        }
    }

    public static class VgnX68Layout {
        // Exact 68 keys verified against stock-v0113.bin matrix (f:0x38ED4) & physical 346.8x113.8mm VGN X68!
        public static readonly X68KeySpec[] Keys = new X68KeySpec[] {
            // Row 0 (14 keys + 2.00u top-right TFT screen at x=15.25..17.25)
            new X68KeySpec(0,  16, "ESC",  0.00f, 0f, 1.00f, "` / ~"),
            new X68KeySpec(1,  17, "1",    1.00f, 0f, 1.00f, "F1",  "Ekran Parlaklık -"),
            new X68KeySpec(2,  18, "2",    2.00f, 0f, 1.00f, "F2",  "Ekran Parlaklık +"),
            new X68KeySpec(3,  19, "3",    3.00f, 0f, 1.00f, "F3",  "Cmd+Tab"),
            new X68KeySpec(4,  20, "4",    4.00f, 0f, 1.00f, "F4",  "Cmd+E"),
            new X68KeySpec(5,  21, "5",    5.00f, 0f, 1.00f, "F5",  "F5"),
            new X68KeySpec(6,  22, "6",    6.00f, 0f, 1.00f, "F6",  "F6"),
            new X68KeySpec(7,  23, "7",    7.00f, 0f, 1.00f, "F7",  "Önceki Parça"),
            new X68KeySpec(8,  24, "8",    8.00f, 0f, 1.00f, "F8",  "Oynat / Duraklat"),
            new X68KeySpec(9,  25, "9",    9.00f, 0f, 1.00f, "F9",  "Sonraki Parça"),
            new X68KeySpec(10, 26, "0",   10.00f, 0f, 1.00f, "F10", "Sesi Kapat"),
            new X68KeySpec(11, 27, "-",   11.00f, 0f, 1.00f, "F11", "Ses -"),
            new X68KeySpec(12, 28, "=",   12.00f, 0f, 1.00f, "F12", "Ses +"),
            new X68KeySpec(13, 29, "BKSP",13.00f, 0f, 2.00f, "3sn Basılı: Fabrika Sıfırlama"),

            // Row 1 (14 main + INS, PGUP)
            new X68KeySpec(14, 32, "TAB",  0.00f, 1f, 1.50f, "Mod 19 Tek Tuş RGB Kayıt"),
            new X68KeySpec(15, 33, "Q",    1.50f, 1f, 1.00f),
            new X68KeySpec(16, 34, "W",    2.50f, 1f, 1.00f),
            new X68KeySpec(17, 35, "E",    3.50f, 1f, 1.00f),
            new X68KeySpec(18, 36, "R",    4.50f, 1f, 1.00f),
            new X68KeySpec(19, 37, "T",    5.50f, 1f, 1.00f),
            new X68KeySpec(20, 38, "Y",    6.50f, 1f, 1.00f),
            new X68KeySpec(21, 39, "U",    7.50f, 1f, 1.00f),
            new X68KeySpec(22, 40, "I",    8.50f, 1f, 1.00f),
            new X68KeySpec(23, 41, "O",    9.50f, 1f, 1.00f),
            new X68KeySpec(24, 42, "P",   10.50f, 1f, 1.00f),
            new X68KeySpec(25, 43, "[",   11.50f, 1f, 1.00f),
            new X68KeySpec(26, 44, "]",   12.50f, 1f, 1.00f),
            new X68KeySpec(27, 45, "\\",  13.50f, 1f, 1.50f),
            new X68KeySpec(28, 30, "INS", 15.25f, 1f, 1.00f, "RGB Efekt Modu Değiştir"),
            new X68KeySpec(29, 62, "PGUP",16.25f, 1f, 1.00f, "v13'te OSD Kilitli (Stok: Ekran -)"),

            // Row 2 (13 main + DEL, PGDN)
            new X68KeySpec(30, 48, "CAPS", 0.00f, 2f, 1.75f),
            new X68KeySpec(31, 49, "A",    1.75f, 2f, 1.00f, "Windows Modu"),
            new X68KeySpec(32, 50, "S",    2.75f, 2f, 1.00f, "macOS Modu"),
            new X68KeySpec(33, 51, "D",    3.75f, 2f, 1.00f),
            new X68KeySpec(34, 52, "F",    4.75f, 2f, 1.00f),
            new X68KeySpec(35, 53, "G",    5.75f, 2f, 1.00f),
            new X68KeySpec(36, 54, "H",    6.75f, 2f, 1.00f),
            new X68KeySpec(37, 55, "J",    7.75f, 2f, 1.00f),
            new X68KeySpec(38, 56, "K",    8.75f, 2f, 1.00f),
            new X68KeySpec(39, 57, "L",    9.75f, 2f, 1.00f),
            new X68KeySpec(40, 58, ";",   10.75f, 2f, 1.00f),
            new X68KeySpec(41, 59, "'",   11.75f, 2f, 1.00f),
            new X68KeySpec(42, 61, "ENTER",12.75f,2f, 2.25f),
            new X68KeySpec(43, 46, "DEL", 15.25f, 2f, 1.00f, "RGB Arka Işık Aç / Kapat"),
            new X68KeySpec(44, 63, "PGDN",16.25f, 2f, 1.00f, "v13'te OSD Kilitli (Stok: Ekran +)"),

            // Row 3 (12 main + UP)
            new X68KeySpec(45, 64, "SHIFT", 0.00f, 3f, 2.25f),
            new X68KeySpec(46, 66, "Z",     2.25f, 3f, 1.00f, "BT1 Kanalı / 3sn: BT1 Eşleştir"),
            new X68KeySpec(47, 67, "X",     3.25f, 3f, 1.00f, "BT2 Kanalı / 3sn: BT2 Eşleştir"),
            new X68KeySpec(48, 68, "C",     4.25f, 3f, 1.00f, "BT3 Kanalı / 3sn: BT3 Eşleştir"),
            new X68KeySpec(49, 69, "V",     5.25f, 3f, 1.00f, "3sn Basılı: 2.4GHz Alıcı Eşleştir"),
            new X68KeySpec(50, 70, "B",     6.25f, 3f, 1.00f),
            new X68KeySpec(51, 71, "N",     7.25f, 3f, 1.00f),
            new X68KeySpec(52, 72, "M",     8.25f, 3f, 1.00f),
            new X68KeySpec(53, 73, ",",     9.25f, 3f, 1.00f),
            new X68KeySpec(54, 74, ".",    10.25f, 3f, 1.00f),
            new X68KeySpec(55, 75, "/",    11.25f, 3f, 1.00f),
            new X68KeySpec(56, 77, "SHIFT",12.25f, 3f, 2.75f),
            new X68KeySpec(57, 78, "▲",    15.25f, 3f, 1.00f, "RGB Parlaklık Artır (+)"),

            // Row 4 (7 main + 0.5u blocker + 3 arrows)
            new X68KeySpec(58, 80, "CTRL",  0.00f, 4f, 1.25f),
            new X68KeySpec(59, 81, "WIN",   1.25f, 4f, 1.25f, "Win Tuşu Kilidi (WinLock)"),
            new X68KeySpec(60, 82, "ALT",   2.50f, 4f, 1.25f),
            new X68KeySpec(61, 85, "SPACE", 3.75f, 4f, 6.25f, "Etkileşimli Renk Paleti Seçici"),
            new X68KeySpec(62, 89, "ALT",  10.00f, 4f, 1.25f),
            new X68KeySpec(63, 90, "FN",   11.25f, 4f, 1.25f, "Fn Katmanı Anahtarı"),
            new X68KeySpec(64, 92, "CTRL", 12.50f, 4f, 1.25f),
            new X68KeySpec(65, 93, "◄",    14.25f, 4f, 1.00f, "RGB Efekt Hızı Yavaşlat"),
            new X68KeySpec(66, 94, "▼",    15.25f, 4f, 1.00f, "RGB Parlaklık Azalt (-)"),
            new X68KeySpec(67, 95, "►",    16.25f, 4f, 1.00f, "RGB Efekt Hızı Hızlandır")
        };
    }

    // ==================== PHOTOREALISTIC 3D-SHADED INTERACTIVE VGN X68 KEYBOARD CONTROL ====================
    public class VgnX68KeyboardControl : Control {
        public bool InteractivePaint = false;
        public bool ShowFnLayer = false;
        public bool MacFnPreview = false;
        public int PreviewRgbMode = 1;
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
        public event Action<int> KeyHovered;
        public event Action TftScreenClicked;

        Bitmap _liveTft;
        int _hoveredKey = -1;
        bool _mouseDown = false;
        double _animPhase = 0;
        RectangleF[] _keyRects = new RectangleF[68];
        RectangleF _tftRect;

        static readonly Font FKey = new Font("Segoe UI", 7.2f, FontStyle.Bold);
        static readonly Font FKeySm = new Font("Segoe UI", 6.2f, FontStyle.Bold);
        static readonly Font FFnBadge = new Font("Segoe UI", 5.8f, FontStyle.Bold);

        public VgnX68KeyboardControl() {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.FromArgb(19, 24, 36);
            Cursor = Cursors.Hand;
            for (int i = 0; i < 68; i++) PerKeyColors[i] = 0x00D4FFu;
        }

        public void UpdateLiveTft(Bitmap clone) {
            var old = _liveTft;
            _liveTft = clone;
            if (old != null) old.Dispose();
            Invalidate();
        }

        public void StepAnimation() {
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

        Color ComputeKeyColor(int idx) {
            if (ShowFnLayer) {
                var k = VgnX68Layout.Keys[idx];
                if (idx == 63) return AccentColor; // FN key
                string fn = MacFnPreview ? k.FnMac : k.FnWin;
                return !string.IsNullOrEmpty(fn) ? Color.FromArgb(255, 195, 45) : Color.FromArgb(28, 34, 48);
            }
            if (PreviewRgbMode == 0 || PreviewRgbBright == 0) return Color.FromArgb(28, 34, 48);
            float br = PreviewRgbBright / 4f;
            if (PreviewRgbMode == 19) {
                uint c = PerKeyColors[idx];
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
            return HsvToRgb(hue, 0.92, 0.92 * br);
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

            // Compute uniform 'u' pixel scale maintaining exact 18.21u x 5.96u VGN X68 chassis aspect!
            float padX = 12f, padY = 8f;
            float u = Math.Min((Width - padX * 2) / 18.21f, (Height - padY * 2) / 5.96f);
            float caseW = 18.21f * u, caseH = 5.96f * u;
            float caseX = (Width - caseW) / 2f, caseY = (Height - caseH) / 2f;
            float fieldX = caseX + 0.48f * u, fieldY = caseY + 0.48f * u;

            // 1. CNC Machined Anodized Aluminum Chassis
            var caseRect = new RectangleF(caseX, caseY, caseW, caseH);
            using (var gp = RoundPath(caseRect, 11f)) {
                using (var br = new LinearGradientBrush(caseRect, Color.FromArgb(30, 36, 52), Color.FromArgb(14, 18, 28), 90f)) g.FillPath(br, gp);
                using (var rim = new Pen(Color.FromArgb(62, 76, 108), 1.4f)) g.DrawPath(rim, gp);
            }
            // Recessed matte switch plate well
            var wellRect = new RectangleF(fieldX - 4f, fieldY - 4f, 17.25f * u + 8f, 5.00f * u + 8f);
            using (var gp = RoundPath(wellRect, 6f)) using (var br = new SolidBrush(Color.FromArgb(7, 9, 15))) g.FillPath(br, gp);

            // 2. Top-Right 1.06" 160x96 TFT Display Bezel & Live Screen!
            var bezelRect = new RectangleF(fieldX + 15.25f * u + 1.5f, fieldY + 1.5f, 2.00f * u - 3f, 1.00f * u - 3f);
            _tftRect = bezelRect;
            using (var gp = RoundPath(bezelRect, 5f)) {
                using (var br = new SolidBrush(Color.FromArgb(5, 7, 11))) g.FillPath(br, gp);
                using (var rim = new Pen(Color.FromArgb(72, 88, 120), 1.2f)) g.DrawPath(rim, gp);
            }
            var lcdRect = new RectangleF(fieldX + 15.50f * u, fieldY + 0.08f * u, 1.50f * u, 0.84f * u);
            if (_liveTft != null) {
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.DrawImage(_liveTft, lcdRect);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            } else {
                using (var br = new SolidBrush(Color.FromArgb(12, 18, 28))) g.FillRectangle(br, lcdRect);
            }
            // Subtle glass diagonal reflection sheen
            using (var sheen = new SolidBrush(Color.FromArgb(18, 255, 255, 255)))
                g.FillPolygon(sheen, new[] { new PointF(lcdRect.Left, lcdRect.Top), new PointF(lcdRect.Left + lcdRect.Width * 0.55f, lcdRect.Top), new PointF(lcdRect.Left, lcdRect.Bottom) });

            // 3. Hardware X68 Badge + 3 Live Status LEDs (x=16.25, y=3.00)
            float badgeX = fieldX + 16.25f * u, badgeY = fieldY + 3.00f * u;
            using (var b = new SolidBrush(Color.FromArgb(95, 110, 140)))
                g.DrawString("X68", FKeySm, b, badgeX + u * 0.16f, badgeY + u * 0.16f);
            DrawMicroLed(g, badgeX + u * 0.22f, badgeY + u * 0.64f, CapsLedOn ? Color.Gold : Color.FromArgb(36, 42, 56));
            DrawMicroLed(g, badgeX + u * 0.48f, badgeY + u * 0.64f, WinLockLedOn ? Color.OrangeRed : Color.FromArgb(36, 42, 56));
            DrawMicroLed(g, badgeX + u * 0.74f, badgeY + u * 0.64f, ConnectedLedOn ? Color.FromArgb(0, 235, 150) : Color.FromArgb(36, 42, 56));

            // 4. All 68 Interactive 3D-Beveled Matte PBT Keycaps + Real Per-Key RGB Underglow!
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center }) {
                for (int i = 0; i < 68; i++) {
                    var k = VgnX68Layout.Keys[i];
                    var kr = new RectangleF(fieldX + k.X * u + 1.5f, fieldY + k.Y * u + 1.5f, k.W * u - 3f, u - 3f);
                    _keyRects[i] = kr;
                    Color kc = ComputeKeyColor(i);

                    // Translucent underglow bleed on switch plate
                    if (kc.R + kc.G + kc.B > 110) {
                        var glowR = new RectangleF(kr.X - 1.5f, kr.Y - 1.5f, kr.Width + 3f, kr.Height + 3f);
                        using (var gp = RoundPath(glowR, 5.5f)) using (var gb = new SolidBrush(Color.FromArgb(115, kc))) g.FillPath(gb, gp);
                    }
                    // Outer keycap skirt
                    using (var gp = RoundPath(kr, 4.5f)) {
                        using (var sk = new LinearGradientBrush(kr, Color.FromArgb(30, 36, 50), Color.FromArgb(17, 21, 31), 90f)) g.FillPath(sk, gp);
                        using (var brd = new Pen(i == _hoveredKey ? AccentColor : Color.FromArgb(46, 56, 76), i == _hoveredKey ? 1.6f : 0.9f)) g.DrawPath(brd, gp);
                    }
                    // Sculpted Cherry-profile top dish
                    var dish = new RectangleF(kr.X + 3f, kr.Y + 2f, Math.Max(4, kr.Width - 6f), Math.Max(4, kr.Height - 6.5f));
                    using (var gp = RoundPath(dish, 3.2f))
                    using (var db = new LinearGradientBrush(dish, Color.FromArgb(42, 49, 66), Color.FromArgb(28, 34, 48), 90f))
                        g.FillPath(db, gp);

                    // Shine-through legend tinted toward key RGB color!
                    Color legCol = (kc.R + kc.G + kc.B > 110) ? Color.FromArgb(Math.Min(255, (kc.R * 2 + 255) / 3), Math.Min(255, (kc.G * 2 + 255) / 3), Math.Min(255, (kc.B * 2 + 255) / 3)) : Color.FromArgb(195, 208, 228);
                    Font lf = k.Label.Length > 2 ? FKeySm : FKey;
                    using (var lb = new SolidBrush(legCol)) g.DrawString(k.Label, lf, lb, dish, sf);

                    if (ShowFnLayer && !string.IsNullOrEmpty(MacFnPreview ? k.FnMac : k.FnWin)) {
                        using (var dot = new SolidBrush(Color.FromArgb(255, 200, 45))) g.FillEllipse(dot, kr.Right - 6f, kr.Top + 2.5f, 3.5f, 3.5f);
                    }
                }
            }
        }

        static void DrawMicroLed(Graphics g, float x, float y, Color col) {
            using (var b = new SolidBrush(col)) g.FillEllipse(b, x, y, 4.5f, 4.5f);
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
