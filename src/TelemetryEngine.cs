using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Management;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Windows.Foundation;
using Windows.Media.Control;
using Windows.Storage.Streams;

namespace VgnX68Hub {
    // ==================== SENSOR OPTION & CITY MODELS ====================
    public sealed class SensorOption {
        public string Id;           // "auto", "hwinfo:<idx>:<id>", "lhm:<id>", "ohm:<id>", "lenovo:cpu", "acpi:<inst>"
        public string Provider;     // "Auto", "HWiNFO64", "LibreHM", "OpenHM", "Lenovo WMI", "ACPI"
        public string DisplayName;
        public string RawName;
        public double LiveValueC;
        public int Priority;
        public override string ToString() { return DisplayName; }
    }

    public sealed class GeoCityResult {
        public string Name;
        public string Admin1;
        public string Country;
        public string CountryCode;
        public double Latitude;
        public double Longitude;
        public string DisplayLabel {
            get {
                if (!string.IsNullOrEmpty(Admin1) && !string.Equals(Admin1, Name, StringComparison.OrdinalIgnoreCase))
                    return Name + ", " + Admin1 + " (" + CountryCode + ")";
                return Name + ", " + Country;
            }
        }
        public override string ToString() { return DisplayLabel; }
    }

    // ==================== PERSISTENT CONFIG (ALL FEATURE TOGGLES + JSON EXPORT/IMPORT) ====================
    public class HubConfig {
        public const string GithubUrl = "https://github.com/selcukenes0/vgn-x68-hub";
        public const string AuthorName = "Selçuk Enes Emik";

        public string Language = "tr";           // tr, en, zh
        public int AccentThemeIndex = 0;         // 0=VGN Cyan, 1=VGN Crimson, 2=Emerald, 3=Violet, 4=Amber, 5=Polar Ice
        public int KeyboardColorway = 0;         // 0=VGN x Subor Original, 1=Retro Cream, 2=Obsidian Dark, 3=Polar White
        public int ActiveMode = 10;              // Default: O01 (#011) LOQ Pro Carbon (or T01 #001)
        public bool AutoSpotify = true;
        public int SpotifyMode = 30;             // Default: M01 (#031) Real-Cover Media Glass
        public bool FetchMediaArt = true;
        public bool EnableCoreAudioEq = true;
        public bool AutoClockSync = true;
        public bool EnableRle16Turbo = true;
        public bool EnableGlobalHotkeys = true;
        public bool EnableIdleDimming = false;
        public int IdleDimMinutes = 5;
        public bool ShowStatusBar = true;
        public bool StatusBarTop = false;
        public int TftBackdropMode = 1; // 0=Off, 1=Indigo&Teal, 2=Amber&Burgundy, 3=Emerald, 4=VGN Mint&Purple, 5=Sunset Coral
        public bool ToastHwModes = true;

        // Live TFT Toast Overlays (ROG Azoth style)
        public bool EnableToasts = true;
        public bool ToastVolume = true;
        public bool ToastMicMute = true;
        public bool ToastLockKeys = true;
        public bool ToastProfileSwitch = true;
        public bool ToastPowerBattery = true;
        public int ToastDurationMs = 2500;
        public bool ToastBottomDock = true;

        // Universal Sensor Selection
        public string CpuTempSourceId = "auto";
        public string GpuSourceId = "auto";

        // Weather (Universal — Şahinbey default, searchable worldwide!)
        public string WeatherCity = "Şahinbey, Gaziantep";
        public double WeatherLat = 37.0594;
        public double WeatherLon = 37.3825;

        // Tools & Personalization
        public string StickyNote = AppMeta.FullTitle;
        public string CountdownLabel = "HEDEF";
        public string CountdownDate = DateTime.Now.AddDays(30).ToString("yyyy-MM-dd");
        public int PomodoroMinutes = 25;
        public int PomodoroBreakMinutes = 5;
        public int PomodoroLongBreakMinutes = 15;
        public bool PomodoroAutoStartNext = true;
        public bool PomodoroSound = true;
        public int PomodoroDailyGoal = 8;
        public int PomodoroTodayDone = 0;
        public string PomodoroTodayDate = DateTime.Now.ToString("yyyy-MM-dd");
        public bool EyeBreakReminder = false;
        public List<string> FocusTasks = new List<string>();
        public string QuoteText = "Odaklan, üret, başar.";
        public List<int> Favorites = new List<int> { 0, 10, 15, 20, 30, 32, 40, 50, 60, 80, 100 };
        public bool SlideshowEnabled = false;
        public int SlideshowSeconds = 15;
        public int BrightnessPct = 100;          // 20..100%
        public int RefreshPreset = 1;            // 0=Eco, 1=Balanced, 2=Smooth
        public uint LastDetectedFwCrc = 0;

        // Per-Key Custom RGB Palette (68 keys, stored as RRGGBB hex)
        public uint[] PerKeyColors = DefaultPerKeyColors();

        // Live Software RGB Engine (21 complex RAM-streamed modes, 0 flash wear)
        public int LiveRgbMode = 0;               // 0=Off (built-in HW RGB), 1..21=Live modes
        public int LiveRgbBrightnessPct = 100;    // 25..100%
        public int LiveRgbSpeed = 3;              // 1..5
        public bool LiveRgbStatusOverlay = true;  // WinLock=Red WIN key, Caps=White CAPS key

        static uint[] DefaultPerKeyColors() {
            uint[] cols = new uint[68];
            for (int i = 0; i < 68; i++) cols[i] = 0x00D4FFu;
            return cols;
        }

        static readonly object _cfgLock = new object();

        public static string ConfigPath {
            get {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "VGN_X68_Hub");
                Directory.CreateDirectory(dir);
                return Path.Combine(dir, "config_v4.ini");
            }
        }

        public static HubConfig Load() { return LoadFromFile(ConfigPath); }

        public static HubConfig LoadFromFile(string path) {
            var c = new HubConfig();
            try {
                if (!File.Exists(path)) return c;
                foreach (string line in File.ReadAllLines(path, Encoding.UTF8)) {
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string k = line.Substring(0, eq).Trim();
                    string v = line.Substring(eq + 1).Trim();
                    int iv; double dv; bool bv; uint uv;
                    if (k == "Language") c.Language = v;
                    else if (k == "AccentThemeIndex" && int.TryParse(v, out iv)) c.AccentThemeIndex = Math.Max(0, Math.Min(5, iv));
                    else if (k == "ActiveMode" && int.TryParse(v, out iv)) c.ActiveMode = Math.Max(0, Math.Min(LiveRenderers.ScreenCount - 1, iv));
                    else if (k == "AutoSpotify" && bool.TryParse(v, out bv)) c.AutoSpotify = bv;
                    else if (k == "SpotifyMode" && int.TryParse(v, out iv)) c.SpotifyMode = Math.Max(0, Math.Min(LiveRenderers.ScreenCount - 1, iv));
                    else if (k == "FetchMediaArt" && bool.TryParse(v, out bv)) c.FetchMediaArt = bv;
                    else if (k == "EnableCoreAudioEq" && bool.TryParse(v, out bv)) c.EnableCoreAudioEq = bv;
                    else if (k == "AutoClockSync" && bool.TryParse(v, out bv)) c.AutoClockSync = bv;
                    else if (k == "EnableRle16Turbo" && bool.TryParse(v, out bv)) c.EnableRle16Turbo = bv;
                    else if (k == "EnableGlobalHotkeys" && bool.TryParse(v, out bv)) c.EnableGlobalHotkeys = bv;
                    else if (k == "EnableIdleDimming" && bool.TryParse(v, out bv)) c.EnableIdleDimming = bv;
                    else if (k == "IdleDimMinutes" && int.TryParse(v, out iv)) c.IdleDimMinutes = Math.Max(1, Math.Min(60, iv));
                    else if (k == "ShowStatusBar" && bool.TryParse(v, out bv)) c.ShowStatusBar = bv;
                    else if (k == "StatusBarTop" && bool.TryParse(v, out bv)) c.StatusBarTop = bv;
                    else if (k == "TftBackdropMode" && int.TryParse(v, out iv)) c.TftBackdropMode = Math.Max(0, Math.Min(5, iv));
                    else if (k == "ToastHwModes" && bool.TryParse(v, out bv)) c.ToastHwModes = bv;
                    else if (k == "EnableToasts" && bool.TryParse(v, out bv)) c.EnableToasts = bv;
                    else if (k == "KeyboardColorway" && int.TryParse(v, out iv)) c.KeyboardColorway = Math.Max(0, Math.Min(3, iv));
                    else if (k == "ToastVolume" && bool.TryParse(v, out bv)) c.ToastVolume = bv;
                    else if (k == "ToastMicMute" && bool.TryParse(v, out bv)) c.ToastMicMute = bv;
                    else if (k == "ToastLockKeys" && bool.TryParse(v, out bv)) c.ToastLockKeys = bv;
                    else if (k == "ToastProfileSwitch" && bool.TryParse(v, out bv)) c.ToastProfileSwitch = bv;
                    else if (k == "ToastPowerBattery" && bool.TryParse(v, out bv)) c.ToastPowerBattery = bv;
                    else if (k == "ToastDurationMs" && int.TryParse(v, out iv)) c.ToastDurationMs = Math.Max(1200, Math.Min(5000, iv));
                    else if (k == "ToastBottomDock" && bool.TryParse(v, out bv)) c.ToastBottomDock = bv;
                    else if (k == "CpuTempSourceId" && v.Length > 0) c.CpuTempSourceId = v;
                    else if (k == "GpuSourceId" && v.Length > 0) c.GpuSourceId = v;
                    else if (k == "WeatherCity" && v.Length > 0) c.WeatherCity = v;
                    else if (k == "WeatherLat" && double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out dv)) c.WeatherLat = dv;
                    else if (k == "WeatherLon" && double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out dv)) c.WeatherLon = dv;
                    else if (k == "StickyNote") c.StickyNote = v;
                    else if (k == "CountdownLabel") c.CountdownLabel = v;
                    else if (k == "CountdownDate") c.CountdownDate = v;
                    else if (k == "PomodoroMinutes" && int.TryParse(v, out iv)) c.PomodoroMinutes = Math.Max(1, Math.Min(120, iv));
                    else if (k == "PomodoroBreakMinutes" && int.TryParse(v, out iv)) c.PomodoroBreakMinutes = Math.Max(1, Math.Min(60, iv));
                    else if (k == "PomodoroLongBreakMinutes" && int.TryParse(v, out iv)) c.PomodoroLongBreakMinutes = Math.Max(1, Math.Min(60, iv));
                    else if (k == "PomodoroAutoStartNext" && bool.TryParse(v, out bv)) c.PomodoroAutoStartNext = bv;
                    else if (k == "PomodoroSound" && bool.TryParse(v, out bv)) c.PomodoroSound = bv;
                    else if (k == "PomodoroDailyGoal" && int.TryParse(v, out iv)) c.PomodoroDailyGoal = Math.Max(1, Math.Min(24, iv));
                    else if (k == "PomodoroTodayDone" && int.TryParse(v, out iv)) c.PomodoroTodayDone = Math.Max(0, Math.Min(99, iv));
                    else if (k == "PomodoroTodayDate" && v.Length > 0) c.PomodoroTodayDate = v;
                    else if (k == "EyeBreakReminder" && bool.TryParse(v, out bv)) c.EyeBreakReminder = bv;
                    else if (k == "FocusTasks" && v.Length > 0) {
                        var tasks = new List<string>();
                        foreach (string part in v.Split(new[] { "||" }, StringSplitOptions.RemoveEmptyEntries))
                            if (!string.IsNullOrWhiteSpace(part)) tasks.Add(part.Trim());
                        c.FocusTasks = tasks;
                    }
                    else if (k == "QuoteText") c.QuoteText = v;
                    else if (k == "SlideshowEnabled" && bool.TryParse(v, out bv)) c.SlideshowEnabled = bv;
                    else if (k == "SlideshowSeconds" && int.TryParse(v, out iv)) c.SlideshowSeconds = Math.Max(5, Math.Min(300, iv));
                    else if (k == "BrightnessPct" && int.TryParse(v, out iv)) c.BrightnessPct = Math.Max(20, Math.Min(100, iv));
                    else if (k == "RefreshPreset" && int.TryParse(v, out iv)) c.RefreshPreset = Math.Max(0, Math.Min(2, iv));
                    else if (k == "LiveRgbMode" && int.TryParse(v, out iv)) c.LiveRgbMode = Math.Max(0, Math.Min(LiveRgbEngine.ModeNames.Length - 1, iv));
                    else if (k == "LiveRgbBrightnessPct" && int.TryParse(v, out iv)) c.LiveRgbBrightnessPct = Math.Max(25, Math.Min(100, iv));
                    else if (k == "LiveRgbSpeed" && int.TryParse(v, out iv)) c.LiveRgbSpeed = Math.Max(1, Math.Min(5, iv));
                    else if (k == "LiveRgbStatusOverlay" && bool.TryParse(v, out bv)) c.LiveRgbStatusOverlay = bv;
                    else if (k == "LastDetectedFwCrc" && uint.TryParse(v, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uv)) c.LastDetectedFwCrc = uv;
                    else if (k == "Favorites") {
                        var list = new List<int>();
                        foreach (string part in v.Split(',')) {
                            int id;
                            if (int.TryParse(part.Trim(), out id) && id >= 0 && id < LiveRenderers.ScreenCount && !list.Contains(id)) list.Add(id);
                        }
                        if (list.Count > 0) c.Favorites = list;
                    }
                    else if (k == "PerKeyColors") {
                        string[] parts = v.Split(',');
                        for (int i = 0; i < Math.Min(68, parts.Length); i++)
                            if (uint.TryParse(parts[i].Trim(), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uv)) c.PerKeyColors[i] = uv & 0xFFFFFFu;
                    }
                }
            } catch { }
            return c;
        }

        public void Save() { SaveToFile(ConfigPath); }

        public void SaveToFile(string path) {
            lock (_cfgLock) {
                try {
                    var sb = new StringBuilder();
                    sb.AppendLine("Language=" + Language);
                    sb.AppendLine("AccentThemeIndex=" + AccentThemeIndex);
                    sb.AppendLine("KeyboardColorway=" + KeyboardColorway);
                    sb.AppendLine("ActiveMode=" + ActiveMode);
                    sb.AppendLine("AutoSpotify=" + AutoSpotify);
                    sb.AppendLine("SpotifyMode=" + SpotifyMode);
                    sb.AppendLine("FetchMediaArt=" + FetchMediaArt);
                    sb.AppendLine("EnableCoreAudioEq=" + EnableCoreAudioEq);
                    sb.AppendLine("AutoClockSync=" + AutoClockSync);
                    sb.AppendLine("EnableRle16Turbo=" + EnableRle16Turbo);
                    sb.AppendLine("EnableGlobalHotkeys=" + EnableGlobalHotkeys);
                    sb.AppendLine("EnableIdleDimming=" + EnableIdleDimming);
                    sb.AppendLine("IdleDimMinutes=" + IdleDimMinutes);
                    sb.AppendLine("ShowStatusBar=" + ShowStatusBar);
                    sb.AppendLine("StatusBarTop=" + StatusBarTop);
                    sb.AppendLine("TftBackdropMode=" + TftBackdropMode);
                    sb.AppendLine("ToastHwModes=" + ToastHwModes);
                    sb.AppendLine("EnableToasts=" + EnableToasts);
                    sb.AppendLine("ToastVolume=" + ToastVolume);
                    sb.AppendLine("ToastMicMute=" + ToastMicMute);
                    sb.AppendLine("ToastLockKeys=" + ToastLockKeys);
                    sb.AppendLine("ToastProfileSwitch=" + ToastProfileSwitch);
                    sb.AppendLine("ToastPowerBattery=" + ToastPowerBattery);
                    sb.AppendLine("ToastDurationMs=" + ToastDurationMs);
                    sb.AppendLine("ToastBottomDock=" + ToastBottomDock);
                    sb.AppendLine("CpuTempSourceId=" + CpuTempSourceId);
                    sb.AppendLine("GpuSourceId=" + GpuSourceId);
                    sb.AppendLine("WeatherCity=" + WeatherCity);
                    sb.AppendLine("WeatherLat=" + WeatherLat.ToString(CultureInfo.InvariantCulture));
                    sb.AppendLine("WeatherLon=" + WeatherLon.ToString(CultureInfo.InvariantCulture));
                    sb.AppendLine("StickyNote=" + StickyNote.Replace("\r", "").Replace("\n", " "));
                    sb.AppendLine("CountdownLabel=" + CountdownLabel);
                    sb.AppendLine("CountdownDate=" + CountdownDate);
                    sb.AppendLine("PomodoroMinutes=" + PomodoroMinutes);
                    sb.AppendLine("PomodoroBreakMinutes=" + PomodoroBreakMinutes);
                    sb.AppendLine("PomodoroLongBreakMinutes=" + PomodoroLongBreakMinutes);
                    sb.AppendLine("PomodoroAutoStartNext=" + PomodoroAutoStartNext);
                    sb.AppendLine("PomodoroSound=" + PomodoroSound);
                    sb.AppendLine("PomodoroDailyGoal=" + PomodoroDailyGoal);
                    sb.AppendLine("PomodoroTodayDone=" + PomodoroTodayDone);
                    sb.AppendLine("PomodoroTodayDate=" + PomodoroTodayDate);
                    sb.AppendLine("EyeBreakReminder=" + EyeBreakReminder);
                    sb.AppendLine("FocusTasks=" + string.Join("||", FocusTasks));
                    sb.AppendLine("QuoteText=" + QuoteText.Replace("\r", "").Replace("\n", " "));
                    sb.AppendLine("SlideshowEnabled=" + SlideshowEnabled);
                    sb.AppendLine("SlideshowSeconds=" + SlideshowSeconds);
                    sb.AppendLine("BrightnessPct=" + BrightnessPct);
                    sb.AppendLine("RefreshPreset=" + RefreshPreset);
                    sb.AppendLine("LiveRgbMode=" + LiveRgbMode);
                    sb.AppendLine("LiveRgbBrightnessPct=" + LiveRgbBrightnessPct);
                    sb.AppendLine("LiveRgbSpeed=" + LiveRgbSpeed);
                    sb.AppendLine("LiveRgbStatusOverlay=" + LiveRgbStatusOverlay);
                    sb.AppendLine("LastDetectedFwCrc=" + LastDetectedFwCrc.ToString("X8", CultureInfo.InvariantCulture));
                    sb.AppendLine("Favorites=" + string.Join(",", Favorites));
                    var pkHex = new string[68];
                    for (int i = 0; i < 68; i++) pkHex[i] = PerKeyColors[i].ToString("X6", CultureInfo.InvariantCulture);
                    sb.AppendLine("PerKeyColors=" + string.Join(",", pkHex));
                    string tmpPath = path + ".tmp";
                    File.WriteAllText(tmpPath, sb.ToString(), Encoding.UTF8);
                    if (File.Exists(path)) {
                        try { File.Replace(tmpPath, path, null); }
                        catch { File.Copy(tmpPath, path, true); try { File.Delete(tmpPath); } catch { } }
                    } else {
                        File.Move(tmpPath, path);
                    }
                } catch { }
            }
        }
    }

    // ==================== LIVE TELEMETRY SNAPSHOT (LIVE TOASTS) ====================
    public class LiveState {
        // CPU & GPU
        public string CpuModel = "CPU";
        public string GpuModel = "GPU";
        public int CpuTemp, CpuUsage;
        public double CpuFreqGhz;
        public string CpuSource = "Başlatılıyor...";
        public string GpuSource = "--";
        public bool NeedsAdminForTemp;

        public int GpuTemp, GpuUsage, GpuPowerW;
        public bool GpuPowerOk, GpuTempOk;
        public double GpuVramUsedGb, GpuVramTotalGb;
        public bool GpuOk;

        public int Fan1Rpm, Fan2Rpm;
        public string ThermalMode = "--";

        // Memory, Disk, Network, Power
        public double RamUsedGb, RamTotalGb;
        public int RamPct;
        public int DiskUsedPct;
        public double DiskFreeGb;
        public string SystemDriveLetter = "C:";
        public double NetDownMBps, NetUpMBps;
        public int PingMs = -1;
        public TimeSpan Uptime;

        // Battery / AC
        public bool HasBattery;
        public bool OnAcPower = true;
        public bool BatteryCharging;
        public int BatteryPct = 100;
        public int BatteryMinutesLeft = -1;

        // Active App / Game Profile
        public string ActiveProcessName = "";
        public string ActiveProfileName = "";
        public bool CapsLockOn, NumLockOn, ScrollLockOn;
        public bool WinLockOn, MacModeOn;
        public bool ShowStatusBar = true;
        public bool StatusBarTop = false;
        public int TftBackdropMode = 1;
        public string KbLayoutCode = "TR";
        public int KbBatteryPct = -1;
        public int KbChargeState = 0;
        public bool IsWireless24G;
        public bool IsConnected;

        // Extended Open-Meteo Weather (Any City Worldwide!)
        public string WeatherCity = "Şahinbey, Gaziantep";
        public int WeatherTempC, WeatherFeelsLikeC, WeatherHumidityPct, WeatherWindKmh, WeatherWindDeg;
        public int WeatherPressureHpa = 1013, WeatherCloudPct, WeatherPrecipProb;
        public int WeatherCode = -1;
        public string WeatherDesc = "Yükleniyor...";
        public string Sunrise = "--:--", Sunset = "--:--";
        public int[] ForecastMinC = new int[3];
        public int[] ForecastMaxC = new int[3];
        public int[] ForecastCode = new int[3];
        public int[] HourlyTempC = new int[12];
        public bool WeatherLoaded;

        // Win11 SMTC Media + Real Cover Art
        public bool MediaPlaying;
        public string MediaArtist = "", MediaTitle = "", MediaApp = "", MediaTimeStr = "";
        public int MediaProgressPct = -1;
        public Bitmap MediaArt = null;
        public Color MediaDominantColor = Color.Empty;

        // CoreAudio Speaker EQ + Master Volume + Mic Mute
        public float AudioPeak, AudioPeakL, AudioPeakR;
        public bool AudioPeakOk;
        public float[] AudioBands = new float[16];
        public float[] AudioPeakCaps = new float[16];
        public int VolumePct = 50;
        public bool VolumeMuted, VolumeOk;
        public bool MicAvailable, MicMuted;

        // Typing / WPM Analytics
        public int Wpm, PeakWpm, DailyKeys;
        public bool KeyPressedNow;
        public int LastPressedKeyHint = -1;

        // Pomodoro & Stopwatch
        public bool PomoRunning, PomoIsBreak, PomoIsLongBreak;
        public int PomoSecLeft = 25 * 60, PomoTotalSec = 25 * 60, PomoCompletedCount = 0;
        public bool SwRunning;
        public double SwElapsedSec;
        public string SwLastLap = "--:--.-";

        // User Custom Text
        public string StickyNote = AppMeta.FullTitle;
        public string CountdownLabel = "HEDEF";
        public DateTime CountdownTarget = DateTime.Now.AddDays(30);
        public string QuoteText = "Odaklan, üret, başar.";

        // Rolling Histories (40 pts)
        public int[] CpuHist = new int[40];
        public int[] GpuHist = new int[40];
        public int[] PingHist = new int[40];
        public int[] WpmHist = new int[40];
        public int FrameCount;
        public bool ScreenBlanked;
        public bool IdleDimActive;

        // ROG Azoth-Style Live TFT Toast Overlay
        public string ToastTitle = "";
        public string ToastSubtitle = "";
        public int ToastBarPct = -1; // -1 = no bar, 0..100 = progress bar (Volume!)
        public Color ToastColor = Color.Cyan;
        public DateTime ToastUntilUtc = DateTime.MinValue;
        public bool ToastBottomDock = true;

        public void ShowToast(string title, string sub, Color col, int barPct, int durationMs, bool bottomDock) {
            ToastTitle = title ?? "";
            ToastSubtitle = sub ?? "";
            ToastColor = col;
            ToastBarPct = barPct;
            ToastBottomDock = bottomDock;
            ToastUntilUtc = DateTime.UtcNow.AddMilliseconds(Math.Max(1000, Math.Min(5000, durationMs)));
        }
    }

    // ==================== COREAUDIO COM INTERFACES (PEAK + MASTER VOLUME + MIC MUTE, ZERO DLLs!) ====================
    [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
    internal class MMDeviceEnumeratorCom { }

    [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IMMDeviceEnumerator {
        [PreserveSig] int EnumAudioEndpoints(int dataFlow, int dwStateMask, out IntPtr ppDevices);
        [PreserveSig] int GetDefaultAudioEndpoint(int dataFlow, int role, out IMMDevice ppEndpoint);
        [PreserveSig] int GetDevice([MarshalAs(UnmanagedType.LPWStr)] string pwstrId, out IMMDevice ppDevice);
    }

    [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IMMDevice {
        [PreserveSig] int Activate(ref Guid iid, int dwClsCtx, IntPtr pActivationParams, [MarshalAs(UnmanagedType.IUnknown)] out object ppInterface);
        [PreserveSig] int OpenPropertyStore(int stgmAccess, out IntPtr ppProperties);
        [PreserveSig] int GetId([MarshalAs(UnmanagedType.LPWStr)] out string ppstrId);
        [PreserveSig] int GetState(out int pdwState);
    }

    [ComImport, Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IAudioMeterInformation {
        [PreserveSig] int GetPeakValue(out float pfPeak);
        [PreserveSig] int GetMeteringChannelCount(out int pnChannelCount);
        [PreserveSig] int GetChannelsPeakValues(int u32ChannelCount, [Out, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] float[] afPeakValues);
        [PreserveSig] int QueryHardwareSupport(out uint pdwHardwareSupportMask);
    }

    [ComImport, Guid("5CDF2C82-841E-4546-9722-0CF74078229A"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IAudioEndpointVolume {
        [PreserveSig] int RegisterControlChangeNotify(IntPtr pNotify);
        [PreserveSig] int UnregisterControlChangeNotify(IntPtr pNotify);
        [PreserveSig] int GetChannelCount(out uint pnChannelCount);
        [PreserveSig] int SetMasterVolumeLevel(float fLevelDB, ref Guid pguidEventContext);
        [PreserveSig] int SetMasterVolumeLevelScalar(float fLevel, ref Guid pguidEventContext);
        [PreserveSig] int GetMasterVolumeLevel(out float pfLevelDB);
        [PreserveSig] int GetMasterVolumeLevelScalar(out float pfLevel);
        [PreserveSig] int SetChannelVolumeLevel(uint nChannel, float fLevelDB, ref Guid ctx);
        [PreserveSig] int SetChannelVolumeLevelScalar(uint nChannel, float fLevel, ref Guid ctx);
        [PreserveSig] int GetChannelVolumeLevel(uint nChannel, out float pfLevelDB);
        [PreserveSig] int GetChannelVolumeLevelScalar(uint nChannel, out float pfLevel);
        [PreserveSig] int SetMute([MarshalAs(UnmanagedType.Bool)] bool bMute, ref Guid ctx);
        [PreserveSig] int GetMute([MarshalAs(UnmanagedType.Bool)] out bool pbMute);
    }

    public sealed class SpeakerAudioMeter : IDisposable {
        static Guid IID_IAudioMeterInformation = new Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064");
        IMMDeviceEnumerator _enumerator;
        IMMDevice _device;
        IAudioMeterInformation _meter;
        string _deviceId;
        int _channelCount;
        float[] _channelBuf;
        long _lastCheckTicks, _nextRetryTicks;

        public bool Poll(out float peak, out float left, out float right) {
            peak = 0f; left = 0f; right = 0f;
            long now = Stopwatch.GetTimestamp();
            if (_meter != null && (now - _lastCheckTicks) > Stopwatch.Frequency * 2L) {
                _lastCheckTicks = now;
                if (HasDefaultDeviceChanged()) ReleaseEndpoint();
            }
            if (_meter == null) {
                if (now < _nextRetryTicks) return false;
                if (!InitEndpoint()) { _nextRetryTicks = now + Stopwatch.Frequency; return false; }
            }
            try {
                if (_channelCount > 0 && _channelBuf != null && _meter.GetChannelsPeakValues(_channelCount, _channelBuf) == 0) {
                    float mx = 0f;
                    for (int i = 0; i < _channelCount; i++) if (_channelBuf[i] > mx) mx = _channelBuf[i];
                    peak = Clamp01(mx); left = Clamp01(_channelBuf[0]);
                    right = Clamp01(_channelCount > 1 ? _channelBuf[1] : _channelBuf[0]);
                    return true;
                }
                if (_meter.GetPeakValue(out peak) != 0) { ReleaseEndpoint(); return false; }
                peak = Clamp01(peak); left = peak; right = peak;
                return true;
            } catch { ReleaseEndpoint(); return false; }
        }

        bool HasDefaultDeviceChanged() {
            if (_enumerator == null) return true;
            IMMDevice tmp = null;
            try {
                int hr = _enumerator.GetDefaultAudioEndpoint(0, 1, out tmp);
                if (hr != 0 || tmp == null) hr = _enumerator.GetDefaultAudioEndpoint(0, 0, out tmp);
                if (hr != 0 || tmp == null) return true;
                string id; if (tmp.GetId(out id) != 0) return true;
                return !string.Equals(id, _deviceId, StringComparison.OrdinalIgnoreCase);
            } catch { return true; }
            finally { if (tmp != null) try { Marshal.ReleaseComObject(tmp); } catch { } }
        }

        bool InitEndpoint() {
            ReleaseEndpoint();
            try {
                if (_enumerator == null) _enumerator = (IMMDeviceEnumerator)new MMDeviceEnumeratorCom();
                int hr = _enumerator.GetDefaultAudioEndpoint(0, 1, out _device);
                if (hr != 0 || _device == null) hr = _enumerator.GetDefaultAudioEndpoint(0, 0, out _device);
                if (hr != 0 || _device == null) return false;
                string id; _deviceId = (_device.GetId(out id) == 0) ? id : "";
                object obj; Guid iid = IID_IAudioMeterInformation;
                if (_device.Activate(ref iid, 0x17, IntPtr.Zero, out obj) != 0 || obj == null) { ReleaseEndpoint(); return false; }
                _meter = (IAudioMeterInformation)obj;
                int ch;
                if (_meter.GetMeteringChannelCount(out ch) == 0 && ch > 0 && ch <= 32) { _channelCount = ch; _channelBuf = new float[ch]; }
                _lastCheckTicks = Stopwatch.GetTimestamp();
                return true;
            } catch { ReleaseEndpoint(); return false; }
        }

        void ReleaseEndpoint() {
            if (_meter != null) { try { Marshal.ReleaseComObject(_meter); } catch { } _meter = null; }
            if (_device != null) { try { Marshal.ReleaseComObject(_device); } catch { } _device = null; }
            _channelCount = 0; _channelBuf = null; _deviceId = null;
        }

        public void Dispose() {
            ReleaseEndpoint();
            if (_enumerator != null) { try { Marshal.ReleaseComObject(_enumerator); } catch { } _enumerator = null; }
        }

        static float Clamp01(float v) { return float.IsNaN(v) || v < 0f ? 0f : (v > 1f ? 1f : v); }
    }

    public sealed class EndpointVolumeMonitor : IDisposable {
        static Guid IID_IAudioEndpointVolume = new Guid("5CDF2C82-841E-4546-9722-0CF74078229A");
        readonly int _dataFlow, _primaryRole;
        IMMDeviceEnumerator _enumerator;
        IMMDevice _device;
        IAudioEndpointVolume _vol;
        string _deviceId;
        long _lastCheckTicks, _nextRetryTicks;

        public EndpointVolumeMonitor(int dataFlow, int primaryRole) { _dataFlow = dataFlow; _primaryRole = primaryRole; }

        public bool Poll(out int volumePct, out bool muted) {
            volumePct = 0; muted = false;
            long now = Stopwatch.GetTimestamp();
            if (_vol != null && (now - _lastCheckTicks) > Stopwatch.Frequency * 2L) {
                _lastCheckTicks = now;
                if (HasDefaultDeviceChanged()) ReleaseEndpoint();
            }
            if (_vol == null) {
                if (now < _nextRetryTicks) return false;
                if (!InitEndpoint()) { _nextRetryTicks = now + Stopwatch.Frequency * 2L; return false; }
            }
            try {
                float scalar; bool isMuted;
                if (_vol.GetMasterVolumeLevelScalar(out scalar) != 0) { ReleaseEndpoint(); return false; }
                if (_vol.GetMute(out isMuted) != 0) { ReleaseEndpoint(); return false; }
                if (float.IsNaN(scalar) || scalar < 0f) scalar = 0f;
                if (scalar > 1f) scalar = 1f;
                volumePct = (int)Math.Round(scalar * 100f);
                muted = isMuted;
                return true;
            } catch { ReleaseEndpoint(); return false; }
        }

        public bool ToggleMute() {
            int v; bool m;
            if (!Poll(out v, out m) || _vol == null) return false;
            try { Guid g = Guid.Empty; return _vol.SetMute(!m, ref g) == 0; } catch { return false; }
        }

        bool HasDefaultDeviceChanged() {
            if (_enumerator == null) return true;
            IMMDevice tmp = null;
            try {
                int hr = _enumerator.GetDefaultAudioEndpoint(_dataFlow, _primaryRole, out tmp);
                if (hr != 0 || tmp == null) hr = _enumerator.GetDefaultAudioEndpoint(_dataFlow, 0, out tmp);
                if (hr != 0 || tmp == null) return true;
                string id; if (tmp.GetId(out id) != 0) return true;
                return !string.Equals(id, _deviceId, StringComparison.OrdinalIgnoreCase);
            } catch { return true; }
            finally { if (tmp != null) try { Marshal.ReleaseComObject(tmp); } catch { } }
        }

        bool InitEndpoint() {
            ReleaseEndpoint();
            try {
                if (_enumerator == null) _enumerator = (IMMDeviceEnumerator)new MMDeviceEnumeratorCom();
                int hr = _enumerator.GetDefaultAudioEndpoint(_dataFlow, _primaryRole, out _device);
                if (hr != 0 || _device == null) hr = _enumerator.GetDefaultAudioEndpoint(_dataFlow, 0, out _device);
                if (hr != 0 || _device == null) return false;
                string id; _deviceId = (_device.GetId(out id) == 0) ? id : "";
                object obj; Guid iid = IID_IAudioEndpointVolume;
                if (_device.Activate(ref iid, 0x17, IntPtr.Zero, out obj) != 0 || obj == null) { ReleaseEndpoint(); return false; }
                _vol = (IAudioEndpointVolume)obj;
                _lastCheckTicks = Stopwatch.GetTimestamp();
                return true;
            } catch { ReleaseEndpoint(); return false; }
        }

        void ReleaseEndpoint() {
            if (_vol != null) { try { Marshal.ReleaseComObject(_vol); } catch { } _vol = null; }
            if (_device != null) { try { Marshal.ReleaseComObject(_device); } catch { } _device = null; }
            _deviceId = null;
        }

        public void Dispose() {
            ReleaseEndpoint();
            if (_enumerator != null) { try { Marshal.ReleaseComObject(_enumerator); } catch { } _enumerator = null; }
        }
    }

    public sealed class KineticSpectrum16 {
        public const int BandCount = 16;
        public readonly float[] Bars = new float[BandCount];
        public readonly float[] PeakCaps = new float[BandCount];
        readonly float[] _fallVel = new float[BandCount];
        readonly float[] _capHold = new float[BandCount];
        readonly float[] _history = new float[BandCount];
        int _histHead;
        float _slowEnv, _fastEnv, _prevPeak, _phase;
        float _agcCeiling = 0.35f;

        static readonly float[] BandContour = {
            0.90f, 0.98f, 1.00f, 0.97f, 0.94f, 0.97f, 1.00f, 0.96f,
            0.92f, 0.95f, 0.91f, 0.87f, 0.83f, 0.78f, 0.72f, 0.66f
        };

        public void Update(float rawPeak, float rawLeft, float rawRight, float dtSeconds) {
            if (dtSeconds <= 0.001f) dtSeconds = 0.033f;
            if (dtSeconds > 0.15f) dtSeconds = 0.15f;

            float peak = rawPeak < 0.002f ? 0f : rawPeak;
            float left = rawLeft < 0.002f ? 0f : rawLeft;
            float right = rawRight < 0.002f ? 0f : rawRight;

            if (peak > _agcCeiling) _agcCeiling = peak;
            else _agcCeiling += (0.25f - _agcCeiling) * (1f - (float)Math.Exp(-dtSeconds * 0.45f));
            if (_agcCeiling < 0.25f) _agcCeiling = 0.25f;

            float normP = Math.Min(1f, peak / _agcCeiling);
            float normL = Math.Min(1f, left / _agcCeiling);
            float normR = Math.Min(1f, right / _agcCeiling);

            float shP = normP > 0f ? (float)Math.Pow(normP, 0.65) : 0f;
            float shL = normL > 0f ? (float)Math.Pow(normL, 0.65) : 0f;
            float shR = normR > 0f ? (float)Math.Pow(normR, 0.65) : 0f;

            _fastEnv += (shP - _fastEnv) * (1f - (float)Math.Exp(-dtSeconds * 22f));
            _slowEnv += (shP - _slowEnv) * (1f - (float)Math.Exp(-dtSeconds * 4.5f));
            float beatPunch = Math.Max(0f, shP - _slowEnv);
            float hiTransient = Math.Abs(shP - _prevPeak);
            float stereoDelta = shR - shL;
            float stereoWidth = Math.Abs(stereoDelta);
            _prevPeak = shP;

            _histHead = (_histHead + 1) % BandCount;
            _history[_histHead] = shP;
            if (shP > 0f) _phase += dtSeconds * (5.0f + 11.0f * shP);

            float attackRate = 1f - (float)Math.Exp(-dtSeconds * 28f);
            for (int i = 0; i < BandCount; i++) {
                float target = 0f;
                if (shP > 0f) {
                    float normPos = i / (float)(BandCount - 1);
                    float lrMix = shL * (1f - normPos) + shR * normPos;
                    int lag = (i < 4) ? i : ((i < 12) ? (i - 3) : (i - 8));
                    float histVal = _history[(_histHead - lag + BandCount) % BandCount];
                    float harmonic = 0.86f + 0.14f * (float)Math.Sin(_phase * (0.9f + i * 0.23f) + i * 1.17f);
                    if (i < 4) target = (0.42f * _fastEnv + 0.45f * lrMix + 0.55f * beatPunch) * harmonic;
                    else if (i < 12) target = (0.50f * lrMix + 0.34f * histVal + 0.28f * beatPunch + 0.26f * stereoWidth) * (1f + stereoDelta * (normPos - 0.5f) * 0.85f) * harmonic;
                    else target = (0.54f * lrMix + 0.26f * histVal + 0.72f * hiTransient + 0.36f * stereoWidth) * (1f + stereoDelta * 0.45f) * harmonic;
                    target *= BandContour[i];
                    if (target > 1f) target = 1f;
                    if (target < 0f) target = 0f;
                }
                if (target > Bars[i]) {
                    Bars[i] += (target - Bars[i]) * attackRate;
                    _fallVel[i] = 0f;
                } else {
                    _fallVel[i] += 3.2f * dtSeconds;
                    Bars[i] -= _fallVel[i] * dtSeconds;
                    if (Bars[i] < target) { Bars[i] = target; _fallVel[i] = 0f; }
                }
                if (Bars[i] >= PeakCaps[i]) { PeakCaps[i] = Bars[i]; _capHold[i] = 0.28f; }
                else if (_capHold[i] > 0f) { _capHold[i] -= dtSeconds; }
                else { PeakCaps[i] = Math.Max(Bars[i], PeakCaps[i] - 0.85f * dtSeconds); }
            }
        }
    }

    // ==================== HWiNFO64 SHARED MEMORY v1/v2 READER (ZERO ADMIN, UNIVERSAL PC!) ====================
    public enum HwInfoReadingType : uint { None = 0, Temp = 1, Volt = 2, Fan = 3, Current = 4, Power = 5, Clock = 6, Usage = 7, Other = 8 }

    public struct HwInfoReading {
        public HwInfoReadingType Type;
        public uint SensorIndex, ReadingId;
        public string SensorName, LabelOrig, LabelUser, Unit;
        public double Value;
    }

    static class HwInfoReader {
        const uint SIG_HWIS = 0x53695748u;
        const int HEADER_SIZE = 44;
        static long _lastPollTime = 0;
        static DateTime _lastPollChangedUtc = DateTime.MinValue;

        static string ReadCString(byte[] buf, int offset, int maxLen, Encoding enc) {
            if (offset < 0 || offset + maxLen > buf.Length) return "";
            int len = 0;
            while (len < maxLen && buf[offset + len] != 0) len++;
            return len == 0 ? "" : enc.GetString(buf, offset, len).Trim();
        }

        public static bool TryReadLive(out List<HwInfoReading> readings) {
            readings = null;
            foreach (string mapName in new[] { @"Global\HWiNFO_SENS_SM2", "HWiNFO_SENS_SM2" }) {
                try {
                    using (var mmf = MemoryMappedFile.OpenExisting(mapName, MemoryMappedFileRights.Read)) {
                        Mutex mtx = null; bool locked = false;
                        try {
                            if (Mutex.TryOpenExisting(@"Global\HWiNFO_SM2_MUTEX", System.Security.AccessControl.MutexRights.Synchronize, out mtx))
                                locked = mtx.WaitOne(40);
                        } catch { }
                        try {
                            byte[] hdr = new byte[HEADER_SIZE];
                            using (var v = mmf.CreateViewStream(0, HEADER_SIZE, MemoryMappedFileAccess.Read))
                                if (v.Read(hdr, 0, HEADER_SIZE) < HEADER_SIZE) return false;
                            if (BitConverter.ToUInt32(hdr, 0) != SIG_HWIS) return false;
                            uint ver = BitConverter.ToUInt32(hdr, 4);
                            long pollTime = BitConverter.ToInt64(hdr, 12);
                            uint offS = BitConverter.ToUInt32(hdr, 20), szS = BitConverter.ToUInt32(hdr, 24), nS = BitConverter.ToUInt32(hdr, 28);
                            uint offR = BitConverter.ToUInt32(hdr, 32), szR = BitConverter.ToUInt32(hdr, 36), nR = BitConverter.ToUInt32(hdr, 40);
                            if (szS < 264 || szR < 316 || nS > 2048 || nR > 16384) return false;

                            // Detect HWiNFO Free 12-hour shared-memory pause!
                            if (pollTime != _lastPollTime) { _lastPollTime = pollTime; _lastPollChangedUtc = DateTime.UtcNow; }
                            else if (_lastPollChangedUtc != DateTime.MinValue && (DateTime.UtcNow - _lastPollChangedUtc).TotalSeconds > 20) return false;

                            long totalLen = Math.Max((long)offS + (long)szS * nS, (long)offR + (long)szR * nR);
                            if (totalLen <= HEADER_SIZE || totalLen > 16 * 1024 * 1024) return false;
                            byte[] buf = new byte[totalLen];
                            using (var v = mmf.CreateViewStream(0, totalLen, MemoryMappedFileAccess.Read)) {
                                int rd = 0;
                                while (rd < buf.Length) { int n = v.Read(buf, rd, buf.Length - rd); if (n <= 0) break; rd += n; }
                            }
                            if (BitConverter.ToUInt32(buf, 0) != SIG_HWIS) return false;

                            Encoding ansi = Encoding.Default, utf8 = Encoding.UTF8;
                            string[] sNames = new string[nS];
                            for (uint i = 0; i < nS; i++) {
                                int o = (int)((long)offS + (long)i * szS);
                                if (o + szS > buf.Length) break;
                                string nm = (ver >= 2 && szS >= 392) ? ReadCString(buf, o + 264, 128, utf8) : "";
                                if (string.IsNullOrEmpty(nm)) nm = ReadCString(buf, o + 136, 128, ansi);
                                if (string.IsNullOrEmpty(nm)) nm = ReadCString(buf, o + 8, 128, ansi);
                                sNames[i] = nm;
                            }
                            readings = new List<HwInfoReading>((int)nR);
                            for (uint j = 0; j < nR; j++) {
                                int o = (int)((long)offR + (long)j * szR);
                                if (o + szR > buf.Length) break;
                                uint type = BitConverter.ToUInt32(buf, o);
                                uint sIdx = BitConverter.ToUInt32(buf, o + 4);
                                uint rId = BitConverter.ToUInt32(buf, o + 8);
                                string lo = ReadCString(buf, o + 12, 128, ansi);
                                string lu = (ver >= 2 && szR >= 460) ? ReadCString(buf, o + 316, 128, utf8) : "";
                                if (string.IsNullOrEmpty(lu)) lu = ReadCString(buf, o + 140, 128, ansi);
                                if (string.IsNullOrEmpty(lu)) lu = lo;
                                string un = (ver >= 2 && szR >= 460) ? ReadCString(buf, o + 444, 16, utf8) : "";
                                if (string.IsNullOrEmpty(un)) un = ReadCString(buf, o + 268, 16, ansi);
                                readings.Add(new HwInfoReading {
                                    Type = (HwInfoReadingType)type, SensorIndex = sIdx, ReadingId = rId,
                                    SensorName = (sIdx < sNames.Length && sNames[sIdx] != null) ? sNames[sIdx] : "",
                                    LabelOrig = lo, LabelUser = lu, Unit = un, Value = BitConverter.ToDouble(buf, o + 284)
                                });
                            }
                            return true;
                        } finally {
                            if (locked && mtx != null) try { mtx.ReleaseMutex(); } catch { }
                            if (mtx != null) mtx.Dispose();
                        }
                    }
                } catch { }
            }
            return false;
        }
    }

    // ==================== DXGI + NATIVE PDH.DLL UNIVERSAL GPU (AMD / INTEL / NVIDIA, ZERO ADMIN!) ====================
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct DXGI_ADAPTER_DESC1 {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Description;
        public uint VendorId, DeviceId, SubSysId, Revision;
        public UIntPtr DedicatedVideoMemory, DedicatedSystemMemory, SharedSystemMemory;
        public uint AdapterLuidLow;
        public int AdapterLuidHigh;
        public uint Flags;
    }

    [ComImport, Guid("770aae78-f26f-4dba-a829-253c83d1b387"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IDXGIFactory1 {
        [PreserveSig] int SetPrivateData(ref Guid name, uint dataSize, IntPtr pData);
        [PreserveSig] int SetPrivateDataInterface(ref Guid name, IntPtr pUnknown);
        [PreserveSig] int GetPrivateData(ref Guid name, ref uint pDataSize, IntPtr pData);
        [PreserveSig] int GetParent(ref Guid riid, out IntPtr ppParent);
        [PreserveSig] int EnumAdapters(uint adapter, out IntPtr ppAdapter);
        [PreserveSig] int MakeWindowAssociation(IntPtr hwnd, uint flags);
        [PreserveSig] int GetWindowAssociation(out IntPtr pHwnd);
        [PreserveSig] int CreateSwapChain(IntPtr pDevice, IntPtr pDesc, out IntPtr ppSwapChain);
        [PreserveSig] int CreateSoftwareAdapter(IntPtr module, out IntPtr ppAdapter);
        [PreserveSig] int EnumAdapters1(uint adapter, out IDXGIAdapter1 ppAdapter);
        [PreserveSig] int IsCurrent();
    }

    [ComImport, Guid("29038f61-3839-4626-91fd-086879011a05"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IDXGIAdapter1 {
        [PreserveSig] int SetPrivateData(ref Guid name, uint dataSize, IntPtr pData);
        [PreserveSig] int SetPrivateDataInterface(ref Guid name, IntPtr pUnknown);
        [PreserveSig] int GetPrivateData(ref Guid name, ref uint pDataSize, IntPtr pData);
        [PreserveSig] int GetParent(ref Guid riid, out IntPtr ppParent);
        [PreserveSig] int EnumOutputs(uint output, out IntPtr ppOutput);
        [PreserveSig] int GetDesc(IntPtr pDesc);
        [PreserveSig] int CheckInterfaceSupport(ref Guid interfaceName, out long pUMDVersion);
        [PreserveSig] int GetDesc1(out DXGI_ADAPTER_DESC1 pDesc);
    }

    static class UniversalPdhGpu {
        const uint PDH_FMT_DOUBLE = 0x00000200, PDH_MORE_DATA = 0x800007D2;
        [StructLayout(LayoutKind.Sequential)] struct PDH_FMT_COUNTERVALUE { public uint CStatus; public double DoubleValue; }
        [StructLayout(LayoutKind.Sequential)] struct PDH_FMT_COUNTERVALUE_ITEM { public IntPtr szName; public PDH_FMT_COUNTERVALUE FmtValue; }

        [DllImport("dxgi.dll")] static extern int CreateDXGIFactory1(ref Guid riid, out IDXGIFactory1 ppFactory);
        [DllImport("pdh.dll", CharSet = CharSet.Unicode)] static extern uint PdhOpenQuery(string szDataSource, IntPtr dwUserData, out IntPtr phQuery);
        [DllImport("pdh.dll", CharSet = CharSet.Unicode)] static extern uint PdhAddEnglishCounter(IntPtr hQuery, string szFullCounterPath, IntPtr dwUserData, out IntPtr phCounter);
        [DllImport("pdh.dll")] static extern uint PdhCollectQueryData(IntPtr hQuery);
        [DllImport("pdh.dll", CharSet = CharSet.Unicode)] static extern uint PdhGetFormattedCounterArray(IntPtr hCounter, uint dwFormat, ref uint lpdwBufferSize, ref uint lpdwItemCount, IntPtr ItemBuffer);
        [DllImport("pdh.dll")] static extern uint PdhCloseQuery(IntPtr hQuery);

        static readonly object _lock = new object();
        static IntPtr _query, _c3d, _cVram, _buf;
        static uint _bufSize;
        public static bool IsReady = false;
        public static string ShortName = "GPU";
        public static double TotalVramGb = 0;
        static DateTime _lastPollUtc = DateTime.MinValue;
        static int _cachedUsage; static double _cachedVram;

        public static void Init() {
            lock (_lock) {
                if (IsReady) return;
                try {
                    string bestName = "GPU", bestLuid = "";
                    double bestDedicated = -1, bestVram = 0; bool isIgpu = true;
                    Guid iid = new Guid("770aae78-f26f-4dba-a829-253c83d1b387");
                    IDXGIFactory1 fac = null;
                    try {
                        if (CreateDXGIFactory1(ref iid, out fac) == 0 && fac != null) {
                            for (uint i = 0; i < 12; i++) {
                                IDXGIAdapter1 adp;
                                if (fac.EnumAdapters1(i, out adp) != 0 || adp == null) break;
                                try {
                                    DXGI_ADAPTER_DESC1 d;
                                    if (adp.GetDesc1(out d) == 0 && (d.Flags & 2u) == 0) {
                                        double v = d.DedicatedVideoMemory.ToUInt64() / 1073741824.0;
                                        double sh = d.SharedSystemMemory.ToUInt64() / 1073741824.0;
                                        bool curDiscrete = v >= 0.25;
                                        bool bestDiscrete = bestDedicated >= 0.25;
                                        bool better = string.IsNullOrEmpty(bestLuid)
                                            || (curDiscrete && !bestDiscrete)
                                            || (curDiscrete == bestDiscrete && v > bestDedicated);
                                        if (better) {
                                            bestName = ShortenGpu(d.Description ?? "GPU");
                                            bestDedicated = v;
                                            bestVram = curDiscrete ? v : sh;
                                            isIgpu = !curDiscrete;
                                            bestLuid = string.Format(CultureInfo.InvariantCulture, "luid_0x{0:x8}_0x{1:x8}", (uint)d.AdapterLuidHigh, d.AdapterLuidLow);
                                        }
                                    }
                                } finally { try { Marshal.ReleaseComObject(adp); } catch { } }
                            }
                        }
                    } finally { if (fac != null) try { Marshal.ReleaseComObject(fac); } catch { } }

                    ShortName = bestName; TotalVramGb = bestVram;
                    if (PdhOpenQuery(null, IntPtr.Zero, out _query) != 0) return;
                    string p3d = string.IsNullOrEmpty(bestLuid) ? @"\GPU Engine(*engtype_3D)\Utilization Percentage" : @"\GPU Engine(*" + bestLuid + @"*engtype_3D)\Utilization Percentage";
                    string pMem = string.IsNullOrEmpty(bestLuid) ? @"\GPU Adapter Memory(*)\Dedicated Usage"
                                : @"\GPU Adapter Memory(" + bestLuid + @"*)\" + (isIgpu ? "Shared Usage" : "Dedicated Usage");
                    PdhAddEnglishCounter(_query, p3d, IntPtr.Zero, out _c3d);
                    PdhAddEnglishCounter(_query, pMem, IntPtr.Zero, out _cVram);
                    PdhCollectQueryData(_query);
                    IsReady = true;
                } catch { }
            }
        }

        static string ShortenGpu(string s) {
            s = (s ?? "GPU").Replace("NVIDIA GeForce ", "").Replace("AMD Radeon ", "RX ").Replace("Intel(R) ", "Intel ").Replace(" Laptop GPU", "").Replace("(TM)", "").Trim();
            return s.Length > 15 ? s.Substring(0, 15).Trim() : s;
        }

        static double SumCounter(IntPtr h) {
            if (h == IntPtr.Zero) return 0;
            uint sz = _bufSize, cnt = 0;
            uint st = PdhGetFormattedCounterArray(h, PDH_FMT_DOUBLE, ref sz, ref cnt, _buf);
            if (st == PDH_MORE_DATA || (_buf == IntPtr.Zero && sz > 0)) {
                if (_buf != IntPtr.Zero) Marshal.FreeHGlobal(_buf);
                _bufSize = Math.Max(sz + 4096, 16384);
                _buf = Marshal.AllocHGlobal((int)_bufSize);
                sz = _bufSize;
                st = PdhGetFormattedCounterArray(h, PDH_FMT_DOUBLE, ref sz, ref cnt, _buf);
            }
            if (st != 0 || cnt == 0) return 0;
            int isz = Marshal.SizeOf(typeof(PDH_FMT_COUNTERVALUE_ITEM));
            double sum = 0;
            for (int i = 0; i < (int)cnt; i++) {
                var it = (PDH_FMT_COUNTERVALUE_ITEM)Marshal.PtrToStructure(IntPtr.Add(_buf, i * isz), typeof(PDH_FMT_COUNTERVALUE_ITEM));
                if ((it.FmtValue.CStatus == 0 || it.FmtValue.CStatus == 1) && !double.IsNaN(it.FmtValue.DoubleValue) && it.FmtValue.DoubleValue > 0)
                    sum += it.FmtValue.DoubleValue;
            }
            return sum;
        }

        public static bool Read(out int usagePct, out double vramUsedGb, out double vramTotalGb) {
            lock (_lock) {
                usagePct = _cachedUsage; vramUsedGb = _cachedVram; vramTotalGb = TotalVramGb;
                if (!IsReady || _query == IntPtr.Zero) return false;
                if ((DateTime.UtcNow - _lastPollUtc).TotalMilliseconds < 650) return true;
                _lastPollUtc = DateTime.UtcNow;
                if (PdhCollectQueryData(_query) != 0) return false;
                _cachedUsage = Math.Max(0, Math.Min(100, (int)Math.Round(SumCounter(_c3d))));
                _cachedVram = SumCounter(_cVram) / 1073741824.0;
                usagePct = _cachedUsage; vramUsedGb = _cachedVram;
                return true;
            }
        }

        public static void Shutdown() {
            lock (_lock) {
                IsReady = false;
                if (_buf != IntPtr.Zero) { Marshal.FreeHGlobal(_buf); _buf = IntPtr.Zero; _bufSize = 0; }
                if (_query != IntPtr.Zero) { PdhCloseQuery(_query); _query = IntPtr.Zero; }
            }
        }
    }

    // ==================== NVIDIA NVML v2 READER ====================
    static class Nvml {
        [DllImport("nvml.dll")] static extern int nvmlInit_v2();
        [DllImport("nvml.dll")] static extern int nvmlShutdown();
        [DllImport("nvml.dll")] static extern int nvmlDeviceGetHandleByIndex_v2(uint index, out IntPtr device);
        [DllImport("nvml.dll")] static extern int nvmlDeviceGetTemperature(IntPtr device, uint sensorType, out uint temp);
        [DllImport("nvml.dll")] static extern int nvmlDeviceGetUtilizationRates(IntPtr device, out NvmlUtil util);
        [DllImport("nvml.dll")] static extern int nvmlDeviceGetPowerUsage(IntPtr device, out uint milliWatts);
        [DllImport("nvml.dll")] static extern int nvmlDeviceGetMemoryInfo(IntPtr device, out NvmlMemV1 mem);
        [DllImport("nvml.dll")] static extern int nvmlDeviceGetMemoryInfo_v2(IntPtr device, ref NvmlMemV2 mem);
        [DllImport("nvml.dll")] static extern int nvmlDeviceGetName(IntPtr device, StringBuilder name, uint length);
        [StructLayout(LayoutKind.Sequential)] struct NvmlUtil { public uint gpu; public uint memory; }
        [StructLayout(LayoutKind.Sequential)] struct NvmlMemV1 { public ulong total; public ulong free; public ulong used; }
        [StructLayout(LayoutKind.Sequential)] struct NvmlMemV2 { public uint version; public ulong total; public ulong reserved; public ulong free; public ulong used; }

        static readonly object _lock = new object();
        static IntPtr _dev = IntPtr.Zero;
        static bool _ok = false;
        static int _failCount = 0;
        static DateTime _nextReinitUtc = DateTime.MinValue;
        public static string ShortGpuName = "GPU";

        public static bool IsAvailable { get { return _ok; } }

        public static void Init() {
            lock (_lock) {
                try {
                    if (nvmlInit_v2() == 0 && nvmlDeviceGetHandleByIndex_v2(0, out _dev) == 0) {
                        _ok = true; _failCount = 0;
                        try {
                            var sb = new StringBuilder(64);
                            if (nvmlDeviceGetName(_dev, sb, 64) == 0) {
                                string n = sb.ToString().Replace("NVIDIA GeForce ", "").Replace(" Laptop GPU", "").Trim();
                                if (n.Length > 14) n = n.Substring(0, 14).Trim();
                                if (n.Length > 0) ShortGpuName = n;
                            }
                        } catch { }
                    }
                } catch { _ok = false; }
            }
        }

        public static bool Read(out int temp, out int usage, out int powerW, out bool powerOk, out double vramUsedGb, out double vramTotalGb) {
            temp = 0; usage = 0; powerW = 0; powerOk = false; vramUsedGb = 0; vramTotalGb = 0;
            lock (_lock) {
                if (!_ok) {
                    if (DateTime.UtcNow >= _nextReinitUtc) { _nextReinitUtc = DateTime.UtcNow.AddSeconds(10); Init(); }
                    if (!_ok) return false;
                }
                try {
                    uint t, mw; NvmlUtil u;
                    bool gotAny = false;
                    if (nvmlDeviceGetTemperature(_dev, 0, out t) == 0) { temp = (int)t; gotAny = true; }
                    if (nvmlDeviceGetUtilizationRates(_dev, out u) == 0) { usage = (int)u.gpu; gotAny = true; }
                    if (nvmlDeviceGetPowerUsage(_dev, out mw) == 0 && mw < 1000000) { powerW = (int)Math.Round(mw / 1000.0); powerOk = true; }
                    bool gotMem = false;
                    try {
                        var mv2 = new NvmlMemV2 { version = (2u << 24) | (uint)Marshal.SizeOf(typeof(NvmlMemV2)) };
                        if (nvmlDeviceGetMemoryInfo_v2(_dev, ref mv2) == 0 && mv2.total > 0) {
                            vramUsedGb = mv2.used / 1073741824.0; vramTotalGb = mv2.total / 1073741824.0; gotMem = true;
                        }
                    } catch (EntryPointNotFoundException) { }
                    if (!gotMem) {
                        NvmlMemV1 m1;
                        if (nvmlDeviceGetMemoryInfo(_dev, out m1) == 0 && m1.total > 0) {
                            vramUsedGb = m1.used / 1073741824.0; vramTotalGb = m1.total / 1073741824.0;
                        }
                    }
                    if (!gotAny) {
                        if (++_failCount >= 5) { _ok = false; _nextReinitUtc = DateTime.UtcNow.AddSeconds(10); try { nvmlShutdown(); } catch { } }
                        return false;
                    }
                    _failCount = 0;
                    return true;
                } catch { _ok = false; _nextReinitUtc = DateTime.UtcNow.AddSeconds(10); return false; }
            }
        }

        public static void Shutdown() { lock (_lock) { if (_ok) { _ok = false; try { nvmlShutdown(); } catch { } } } }
    }

    // ==================== UNIVERSAL CPU / GPU / FAN / RAM / DISK SENSOR PROVIDER MANAGER ====================
    public static class CpuSensor {
        [StructLayout(LayoutKind.Sequential)] struct FILETIME { public uint lo, hi; }
        [DllImport("kernel32.dll")] static extern bool GetSystemTimes(out FILETIME idle, out FILETIME kernel, out FILETIME user);
        [StructLayout(LayoutKind.Sequential)] struct MEMORYSTATUSEX {
            public uint dwLength, dwMemoryLoad;
            public ulong ullTotalPhys, ullAvailPhys, ullTotalPageFile, ullAvailPageFile, ullTotalVirtual, ullAvailVirtual, ullAvailExtendedVirtual;
        }
        [DllImport("kernel32.dll")] static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX s);
        [DllImport("kernel32.dll")] static extern ulong GetTickCount64();

        static ulong _pIdle, _pKernel, _pUser;
        static bool _hasCpuPrev;
        static bool _isLenovo = false;
        static ManagementObject _lenovoGz;
        static bool _lenovoChecked;
        static double _cpuBaseMhz = 0;
        static PerformanceCounter _cpuPerfCtr;
        static bool _perfCtrTried = false;

        public static volatile int CachedTemp = 0;
        public static volatile string TempSource = "Başlatılıyor...";
        public static volatile bool NeedsAdminForTemp = false;
        public static volatile int CachedFan1 = 0, CachedFan2 = 0;
        public static volatile string CachedThermalMode = "--";
        public static volatile string ShortCpuName = "CPU";

        // Universal GPU readings from HWiNFO/LibreHM when NVML isn't present (AMD Radeon / Intel Arc!)
        public static volatile int ExtGpuTemp = 0, ExtGpuUsage = 0, ExtGpuPowerW = 0;
        public static volatile bool ExtGpuTempOk = false, ExtGpuUsageOk = false, ExtGpuPowerOk = false;
        public static volatile string ExtGpuSource = "";

        static readonly object _optLock = new object();
        static List<SensorOption> _detectedCpuSources = new List<SensorOption>();
        public static volatile string PreferredCpuSourceId = "auto";
        public static volatile string PreferredGpuSourceId = "auto";

        public static List<SensorOption> GetDetectedCpuSourcesSnapshot() {
            lock (_optLock) { return new List<SensorOption>(_detectedCpuSources); }
        }

        static ulong Ft(FILETIME f) { return ((ulong)f.hi << 32) | f.lo; }

        public static bool IsAdmin() {
            try { using (var id = WindowsIdentity.GetCurrent()) return new WindowsPrincipal(id).IsInRole(WindowsBuiltInRole.Administrator); }
            catch { return false; }
        }

        public static void InitStaticInfo() {
            try {
                using (var s = new ManagementObjectSearcher("SELECT Manufacturer FROM Win32_ComputerSystem"))
                using (var col = s.Get()) {
                    foreach (ManagementObject o in col) {
                        using (o) {
                            string mf = Convert.ToString(o["Manufacturer"] ?? "");
                            if (mf.IndexOf("LENOVO", StringComparison.OrdinalIgnoreCase) >= 0) _isLenovo = true;
                            break;
                        }
                    }
                }
            } catch { }
            try {
                using (var s = new ManagementObjectSearcher("SELECT Name, MaxClockSpeed FROM Win32_Processor"))
                using (var col = s.Get()) {
                    foreach (ManagementObject o in col) {
                        using (o) {
                            string n = Convert.ToString(o["Name"] ?? "").Trim();
                            if (o["MaxClockSpeed"] != null) _cpuBaseMhz = Convert.ToDouble(o["MaxClockSpeed"]);
                            var m = Regex.Match(n, @"(i[3579]-\w+|Ultra\s+\d+\s+\w+|Ryzen\s+\d+\s+\w+|Core\s+2\s+\w+)");
                            ShortCpuName = m.Success ? m.Groups[1].Value : (n.Length > 14 ? n.Substring(0, 14).Trim() : n);
                            break;
                        }
                    }
                }
            } catch { }
            try {
                _perfCtrTried = true;
                _cpuPerfCtr = new PerformanceCounter("Processor Information", "% Processor Performance", "_Total");
                _cpuPerfCtr.NextValue();
            } catch { _cpuPerfCtr = null; }
        }

        public static double ReadCpuFreqGhz() {
            if (_cpuBaseMhz <= 100) return 0;
            try {
                if (!_perfCtrTried) {
                    _perfCtrTried = true;
                    _cpuPerfCtr = new PerformanceCounter("Processor Information", "% Processor Performance", "_Total");
                    _cpuPerfCtr.NextValue();
                }
                if (_cpuPerfCtr != null) {
                    double pct = _cpuPerfCtr.NextValue();
                    if (pct > 10 && pct < 350) return (_cpuBaseMhz * pct / 100.0) / 1000.0;
                }
            } catch { }
            return _cpuBaseMhz / 1000.0;
        }

        public static int ReadUsage() {
            FILETIME i, k, u;
            if (!GetSystemTimes(out i, out k, out u)) return 0;
            ulong ci = Ft(i), ck = Ft(k), cu = Ft(u);
            if (!_hasCpuPrev) { _pIdle = ci; _pKernel = ck; _pUser = cu; _hasCpuPrev = true; return 0; }
            ulong di = ci - _pIdle, dk = ck - _pKernel, du = cu - _pUser;
            _pIdle = ci; _pKernel = ck; _pUser = cu;
            ulong tot = dk + du;
            return tot == 0 ? 0 : Math.Max(0, Math.Min(100, (int)Math.Round((tot - di) * 100.0 / tot)));
        }

        public static void ReadRam(out double usedGb, out double totalGb, out int pct) {
            var m = new MEMORYSTATUSEX { dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX)) };
            if (GlobalMemoryStatusEx(ref m) && m.ullTotalPhys > 0) {
                totalGb = m.ullTotalPhys / 1073741824.0;
                usedGb = (m.ullTotalPhys - m.ullAvailPhys) / 1073741824.0;
                pct = (int)m.dwMemoryLoad;
            } else { usedGb = 0; totalGb = 0; pct = 0; }
        }

        public static void ReadSystemDrive(out string driveLetter, out int usedPct, out double freeGb) {
            driveLetter = "C:"; usedPct = 0; freeGb = 0;
            try {
                string root = Path.GetPathRoot(Environment.SystemDirectory);
                if (string.IsNullOrEmpty(root)) root = @"C:\";
                driveLetter = root.Substring(0, Math.Min(2, root.Length)).ToUpperInvariant();
                var d = new DriveInfo(root);
                if (d.IsReady && d.TotalSize > 0) {
                    freeGb = d.AvailableFreeSpace / 1073741824.0;
                    usedPct = (int)Math.Round((d.TotalSize - d.AvailableFreeSpace) * 100.0 / d.TotalSize);
                }
            } catch { }
        }

        public static TimeSpan ReadUptime() { return TimeSpan.FromMilliseconds(GetTickCount64()); }

        static void DisposeLenovoGz() { if (_lenovoGz != null) { try { _lenovoGz.Dispose(); } catch { } _lenovoGz = null; } }

        static void EnsureLenovoGz() {
            if (_lenovoChecked || !_isLenovo) return;
            _lenovoChecked = true;
            if (!IsAdmin()) return;
            try {
                using (var s = new ManagementObjectSearcher(@"root\WMI", "SELECT * FROM LENOVO_GAMEZONE_DATA"))
                using (var col = s.Get()) {
                    foreach (ManagementObject o in col) { _lenovoGz = o; break; }
                }
            } catch { DisposeLenovoGz(); }
        }

        static bool InvokeGzInt(string method, out int val) {
            val = 0;
            if (_lenovoGz == null) return false;
            try {
                using (var r = _lenovoGz.InvokeMethod(method, null, null)) {
                    if (r != null && r["Data"] != null) { val = Convert.ToInt32(r["Data"]); return true; }
                }
            } catch { DisposeLenovoGz(); _lenovoChecked = false; }
            return false;
        }

        static int ScoreCpuTempName(string sensorName, string label) {
            string s = (sensorName ?? "").ToLowerInvariant(), l = (label ?? "").ToLowerInvariant();
            if (l.Contains("gpu") || s.Contains("gpu") || s.Contains("nvidia") || s.Contains("radeon") || s.Contains("nvme") || s.Contains("ssd")) return 10;
            if (l.Contains("tctl/tdie") || l.Contains("cpu package") || l == "package") return 100;
            if (l.Contains("core max") || l.Contains("cpu die (average)") || l.Contains("ccd1")) return 95;
            if (l.Contains("core average") || l.Contains("cpu (tctl") || l.Contains("cpu temp") || l == "cpu") return 90;
            if (s.Contains("cpu") || l.Contains("core #") || l.Contains("cpu")) return 80;
            return 35;
        }

        static void ScanHmWmi(string ns, string provTag, string idPrefix, List<SensorOption> cpuOpts, ref int f1, ref int f2, ref int gT, ref int gU, ref int gW, ref bool gTok, ref bool gUok, ref bool gWok, ref string gSrc) {
            try {
                using (var s = new ManagementObjectSearcher(ns, "SELECT Identifier, Name, Parent, SensorType, Value FROM Sensor"))
                using (var col = s.Get()) {
                    foreach (ManagementObject o in col) {
                        using (o) {
                            if (o["Value"] == null) continue;
                            double val = Convert.ToDouble(o["Value"]);
                            string id = Convert.ToString(o["Identifier"] ?? "");
                            string name = Convert.ToString(o["Name"] ?? "");
                            string parent = Convert.ToString(o["Parent"] ?? "").ToLowerInvariant();
                            string st = Convert.ToString(o["SensorType"] ?? "");

                            if (st == "Temperature" && val > 10 && val < 125) {
                                if (parent.Contains("gpu")) {
                                    if (!gTok && (name.IndexOf("Core", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("GPU", StringComparison.OrdinalIgnoreCase) >= 0 || gT == 0)) {
                                        gT = (int)Math.Round(val); gTok = true; gSrc = provTag;
                                    }
                                } else {
                                    int prio = ScoreCpuTempName(parent, name);
                                    if (parent.Contains("cpu") && prio < 75) prio = 82;
                                    cpuOpts.Add(new SensorOption {
                                        Id = idPrefix + id, Provider = provTag, RawName = name, LiveValueC = val, Priority = prio,
                                        DisplayName = string.Format("[{0}] {1} — {2}°C", provTag, name, (int)Math.Round(val))
                                    });
                                }
                            } else if (st == "Fan" && val > 0 && val < 15000) {
                                int rpm = (int)Math.Round(val);
                                if (f1 == 0) f1 = rpm; else if (f2 == 0) f2 = rpm;
                            } else if (parent.Contains("gpu") && st == "Load" && name.IndexOf("Core", StringComparison.OrdinalIgnoreCase) >= 0 && val >= 0 && val <= 100) {
                                gU = (int)Math.Round(val); gUok = true; gSrc = provTag;
                            } else if (parent.Contains("gpu") && st == "Power" && val > 0 && val < 1000) {
                                gW = (int)Math.Round(val); gWok = true;
                            }
                        }
                    }
                }
            } catch { }
        }

        static DateTime _lhmSkipUntilUtc = DateTime.MinValue, _ohmSkipUntilUtc = DateTime.MinValue;
        public static void ResetWmiBackoff() { _lhmSkipUntilUtc = DateTime.MinValue; _ohmSkipUntilUtc = DateTime.MinValue; }

        // Universal Poll: enumerates HWiNFO64, LibreHM, OpenHM, Lenovo WMI (if Lenovo), and individual ACPI Thermal Zones!
        public static void PollTempOnce() {
            var opts = new List<SensorOption>();
            int f1 = 0, f2 = 0;
            int egT = 0, egU = 0, egW = 0; bool egTok = false, egUok = false, egWok = false; string egSrc = "";

            // 1. HWiNFO64 Shared Memory (Zero Admin, ALL PCs!)
            List<HwInfoReading> hwList;
            if (HwInfoReader.TryReadLive(out hwList) && hwList != null) {
                foreach (var r in hwList) {
                    if (r.Type == HwInfoReadingType.Temp && r.Value > 10 && r.Value < 125) {
                        string sn = (r.SensorName ?? "").ToLowerInvariant(), lb = (r.LabelUser ?? "").ToLowerInvariant();
                        if (sn.Contains("gpu") || sn.Contains("nvidia") || sn.Contains("radeon") || lb.Contains("gpu temp")) {
                            if (!egTok && (lb.Contains("gpu temperature") || lb.Contains("core") || egT == 0)) {
                                egT = (int)Math.Round(r.Value); egTok = true; egSrc = "HWiNFO64";
                            }
                        } else {
                            int prio = ScoreCpuTempName(r.SensorName, r.LabelUser);
                            opts.Add(new SensorOption {
                                Id = "hwinfo:" + r.SensorIndex + ":" + r.ReadingId, Provider = "HWiNFO64",
                                RawName = r.LabelUser, LiveValueC = r.Value, Priority = prio + 5,
                                DisplayName = string.Format("[HWiNFO64] {0} — {1}°C", r.LabelUser, (int)Math.Round(r.Value))
                            });
                        }
                    } else if (r.Type == HwInfoReadingType.Fan && r.Value > 0 && r.Value < 15000) {
                        int rpm = (int)Math.Round(r.Value);
                        if (f1 == 0) f1 = rpm; else if (f2 == 0) f2 = rpm;
                    } else if (r.Type == HwInfoReadingType.Usage && (r.SensorName.IndexOf("GPU", StringComparison.OrdinalIgnoreCase) >= 0) && r.LabelUser.IndexOf("Core", StringComparison.OrdinalIgnoreCase) >= 0) {
                        egU = Math.Max(0, Math.Min(100, (int)Math.Round(r.Value))); egUok = true; egSrc = "HWiNFO64";
                    } else if (r.Type == HwInfoReadingType.Power && (r.SensorName.IndexOf("GPU", StringComparison.OrdinalIgnoreCase) >= 0) && r.Value > 0 && r.Value < 1000) {
                        egW = (int)Math.Round(r.Value); egWok = true;
                    }
                }
            }

            // 2. LibreHardwareMonitor & OpenHardwareMonitor WMI (45s backoff when absent -> 0 WMI exception storm!)
            if (DateTime.UtcNow >= _lhmSkipUntilUtc) {
                int before = opts.Count;
                ScanHmWmi(@"root\LibreHardwareMonitor", "LibreHM", "lhm:", opts, ref f1, ref f2, ref egT, ref egU, ref egW, ref egTok, ref egUok, ref egWok, ref egSrc);
                if (opts.Count == before && !egTok) _lhmSkipUntilUtc = DateTime.UtcNow.AddSeconds(45);
            }
            if (DateTime.UtcNow >= _ohmSkipUntilUtc) {
                int before = opts.Count;
                ScanHmWmi(@"root\OpenHardwareMonitor",  "OpenHM",  "ohm:", opts, ref f1, ref f2, ref egT, ref egU, ref egW, ref egTok, ref egUok, ref egWok, ref egSrc);
                if (opts.Count == before && !egTok) _ohmSkipUntilUtc = DateTime.UtcNow.AddSeconds(45);
            }

            // 3. Lenovo GameZone WMI (Gated to Lenovo hardware + Admin!)
            if (_isLenovo && IsAdmin()) {
                EnsureLenovoGz();
                if (_lenovoGz != null) {
                    int gf1, gf2, tm, ct;
                    if (InvokeGzInt("GetFan1Speed", out gf1) && gf1 >= 0 && gf1 < 15000) f1 = gf1;
                    if (InvokeGzInt("GetFan2Speed", out gf2) && gf2 >= 0 && gf2 < 15000) f2 = gf2;
                    if (InvokeGzInt("GetSmartFanMode", out tm)) {
                        CachedThermalMode = tm == 1 ? "Sessiz" : tm == 2 ? "Dengeli" : tm == 3 ? "Performans" : tm == 255 ? "Özel" : tm == 4 ? "Ekstrem" : "Mod " + tm;
                    }
                    if (InvokeGzInt("GetCPUTemp", out ct) && ct > 10 && ct < 120) {
                        opts.Add(new SensorOption {
                            Id = "lenovo:cpu", Provider = "Lenovo BIOS", RawName = "CPU Temp", LiveValueC = ct, Priority = 92,
                            DisplayName = string.Format("[Lenovo BIOS] CPU Temp — {0}°C", ct)
                        });
                    }
                }
            }

            // 4. Individual ACPI Thermal Zones (Admin — Universal fallback, shows EVERY zone separately!)
            if (IsAdmin()) {
                try {
                    using (var s = new ManagementObjectSearcher(@"root\WMI", "SELECT InstanceName, CurrentTemperature FROM MSAcpi_ThermalZoneTemperature"))
                    using (var col = s.Get()) {
                        foreach (ManagementObject o in col) {
                            using (o) {
                                if (o["CurrentTemperature"] == null) continue;
                                double raw = Convert.ToDouble(o["CurrentTemperature"]);
                                double c = (raw / 10.0) - 273.15;
                                if (c > 15 && c < 120) {
                                    string inst = Convert.ToString(o["InstanceName"] ?? "TZ");
                                    string shortInst = inst.Contains("\\") ? inst.Substring(inst.LastIndexOf('\\') + 1) : inst;
                                    // Deprioritize classic static 27.8°C (3010 dK) chassis dummy zones in Auto mode, still list for manual selection!
                                    int prio = Math.Abs(raw - 3010.0) < 15.0 ? 20 : 60;
                                    opts.Add(new SensorOption {
                                        Id = "acpi:" + inst, Provider = "ACPI", RawName = shortInst, LiveValueC = c, Priority = prio,
                                        DisplayName = string.Format("[ACPI] {0} — {1}°C", shortInst, (int)Math.Round(c))
                                    });
                                }
                            }
                        }
                    }
                } catch { }
            }

            // Sort detected options by priority desc
            opts.Sort((a, b) => b.Priority != a.Priority ? b.Priority.CompareTo(a.Priority) : string.CompareOrdinal(a.DisplayName, b.DisplayName));
            lock (_optLock) { _detectedCpuSources = opts; }

            CachedFan1 = f1; CachedFan2 = f2;
            ExtGpuTemp = egT; ExtGpuUsage = egU; ExtGpuPowerW = egW;
            ExtGpuTempOk = egTok; ExtGpuUsageOk = egUok; ExtGpuPowerOk = egWok; ExtGpuSource = egSrc;

            // Choose active CPU reading based on user selection or Auto!
            SensorOption picked = null;
            string pref = PreferredCpuSourceId;
            if (!string.IsNullOrEmpty(pref) && pref != "auto") {
                foreach (var o in opts) if (string.Equals(o.Id, pref, StringComparison.OrdinalIgnoreCase)) { picked = o; break; }
            }
            if (picked == null && opts.Count > 0) picked = opts[0];

            if (picked != null) {
                CachedTemp = (int)Math.Round(picked.LiveValueC);
                TempSource = picked.Provider;
                NeedsAdminForTemp = false;
            } else {
                CachedTemp = 0;
                NeedsAdminForTemp = !IsAdmin();
                TempSource = IsAdmin() ? "HWiNFO/LHM Kur" : "Yönetici / LHM";
            }
        }

        // Combined Universal GPU Read (Strictly respects user selection: auto / nvml / ext / pdh!)
        public static bool ReadUniversalGpu(out string model, out string src, out int temp, out bool tempOk, out int usage, out int powerW, out bool powerOk, out double vramU, out double vramT) {
            model = "GPU"; src = "--"; temp = 0; tempOk = false; usage = 0; powerW = 0; powerOk = false; vramU = 0; vramT = 0;
            string pref = (PreferredGpuSourceId ?? "auto").ToLowerInvariant();

            if (pref == "nvml") {
                if (Nvml.Read(out temp, out usage, out powerW, out powerOk, out vramU, out vramT)) {
                    model = Nvml.ShortGpuName; src = "NVML"; tempOk = temp > 0; return true;
                }
                return false;
            }
            if (pref == "pdh") {
                int pU; double pVu, pVt;
                if (UniversalPdhGpu.Read(out pU, out pVu, out pVt)) {
                    model = UniversalPdhGpu.ShortName; usage = pU; vramU = pVu; vramT = pVt; src = "DXGI+PDH"; return true;
                }
                return false;
            }
            if (pref == "ext") {
                if (ExtGpuTempOk || ExtGpuUsageOk) {
                    model = UniversalPdhGpu.IsReady ? UniversalPdhGpu.ShortName : "GPU";
                    temp = ExtGpuTemp; tempOk = ExtGpuTempOk; usage = ExtGpuUsage;
                    powerW = ExtGpuPowerW; powerOk = ExtGpuPowerOk; src = ExtGpuSource; return true;
                }
                return false;
            }
            if (Nvml.Read(out temp, out usage, out powerW, out powerOk, out vramU, out vramT)) {
                model = Nvml.ShortGpuName; src = "NVML"; tempOk = temp > 0; return true;
            }
            int aU; double aVu, aVt;
            bool pdhOk = UniversalPdhGpu.Read(out aU, out aVu, out aVt);
            if (pdhOk || ExtGpuTempOk || ExtGpuUsageOk) {
                model = UniversalPdhGpu.ShortName;
                usage = ExtGpuUsageOk ? ExtGpuUsage : aU;
                vramU = aVu; vramT = aVt;
                temp = ExtGpuTemp; tempOk = ExtGpuTempOk;
                powerW = ExtGpuPowerW; powerOk = ExtGpuPowerOk;
                src = ExtGpuTempOk ? (ExtGpuSource + "+PDH") : "DXGI+PDH";
                return true;
            }
            return false;
        }

        public static void Shutdown() {
            DisposeLenovoGz();
            UniversalPdhGpu.Shutdown();
            if (_cpuPerfCtr != null) { try { _cpuPerfCtr.Dispose(); } catch { } _cpuPerfCtr = null; }
        }
    }

    // ==================== WINDOWS 11 SMTC + REAL COVER ART (THREAD-SAFE + ASYNC CHROME/YT RETRY) ====================
    static class SmtcMedia {
        static readonly object _lock = new object();
        static volatile bool _shutDown = false;
        static GlobalSystemMediaTransportControlsSessionManager _mgr;
        static DateTime _lastInitTry = DateTime.MinValue;
        static string _cachedArtKey = "";
        static Bitmap _cachedArt = null;
        static Color _cachedDominant = Color.Empty;
        static int _artRetries = 0;
        static DateTime _nextArtRetryUtc = DateTime.MinValue;

        static T AwaitWinRt<T>(IAsyncOperation<T> op, int timeoutMs) {
            if (op == null) return default(T);
            if (op.Status == AsyncStatus.Completed) return op.GetResults();
            var tcs = new TaskCompletionSource<bool>();
            op.Completed = (info, status) => tcs.TrySetResult(true);
            if (op.Status != AsyncStatus.Started) tcs.TrySetResult(true);
            if (!tcs.Task.Wait(timeoutMs)) {
                try { op.Cancel(); } catch { }
                throw new TimeoutException("WinRT SMTC timeout");
            }
            return (op.Status == AsyncStatus.Completed) ? op.GetResults() : default(T);
        }

        static Bitmap LoadThumbnailBitmap(IRandomAccessStreamReference thumbRef, int maxBytes) {
            if (thumbRef == null) return null;
            IRandomAccessStreamWithContentType stream = null;
            IInputStream inputStream = null;
            DataReader reader = null;
            try {
                stream = AwaitWinRt(thumbRef.OpenReadAsync(), 2000);
                if (stream == null || stream.Size > (ulong)maxBytes) return null;
                byte[] imageBytes;
                using (var ms = new MemoryStream(stream.Size > 0 ? (int)stream.Size : 16384)) {
                    inputStream = stream.GetInputStreamAt(0);
                    reader = new DataReader(inputStream);
                    const uint ChunkSize = 65536;
                    byte[] fullChunk = new byte[ChunkSize];
                    int totalRead = 0;
                    while (true) {
                        uint loaded = AwaitWinRt(reader.LoadAsync(ChunkSize), 2000);
                        if (loaded == 0) break;
                        if (totalRead + (int)loaded > maxBytes) return null;
                        if (loaded == ChunkSize) { reader.ReadBytes(fullChunk); ms.Write(fullChunk, 0, (int)ChunkSize); }
                        else { byte[] tail = new byte[loaded]; reader.ReadBytes(tail); ms.Write(tail, 0, (int)loaded); }
                        totalRead += (int)loaded;
                    }
                    imageBytes = ms.ToArray();
                }
                if (imageBytes.Length == 0) return null;
                try {
                    using (var decodeMs = new MemoryStream(imageBytes, false))
                    using (var raw = new Bitmap(decodeMs)) {
                        var detached = new Bitmap(raw.Width, raw.Height, PixelFormat.Format32bppArgb);
                        try {
                            using (var g = Graphics.FromImage(detached)) {
                                g.CompositingMode = CompositingMode.SourceCopy;
                                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                                g.DrawImage(raw, 0, 0, raw.Width, raw.Height);
                            }
                            return detached;
                        } catch { detached.Dispose(); throw; }
                    }
                } catch (ArgumentException) { return null; }
            } catch { return null; }
            finally {
                if (reader != null) { try { reader.Dispose(); } catch { } if (Marshal.IsComObject(reader)) try { Marshal.ReleaseComObject(reader); } catch { } }
                if (inputStream != null) { try { inputStream.Dispose(); } catch { } if (Marshal.IsComObject(inputStream)) try { Marshal.ReleaseComObject(inputStream); } catch { } }
                if (stream != null) { try { stream.Dispose(); } catch { } if (Marshal.IsComObject(stream)) try { Marshal.ReleaseComObject(stream); } catch { } }
            }
        }

        public static Color ExtractVibrantAccent(Bitmap source) {
            if (source == null || source.Width <= 0 || source.Height <= 0) return Color.Empty;
            const int N = 16, Bins = 24;
            float[] binW = new float[Bins], binR = new float[Bins], binG = new float[Bins], binB = new float[Bins];
            using (var small = new Bitmap(N, N, PixelFormat.Format32bppArgb)) {
                using (var g = Graphics.FromImage(small)) {
                    g.CompositingMode = CompositingMode.SourceCopy;
                    g.InterpolationMode = InterpolationMode.Bilinear;
                    g.DrawImage(source, 0, 0, N, N);
                }
                var bd = small.LockBits(new Rectangle(0, 0, N, N), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                try {
                    byte[] px = new byte[Math.Abs(bd.Stride) * N];
                    Marshal.Copy(bd.Scan0, px, 0, px.Length);
                    for (int y = 2; y < N - 2; y++) {
                        int row = y * bd.Stride;
                        for (int x = 1; x < N - 1; x++) {
                            int idx = row + x * 4;
                            float b = px[idx] / 255f, gr = px[idx + 1] / 255f, r = px[idx + 2] / 255f;
                            float max = Math.Max(r, Math.Max(gr, b)), min = Math.Min(r, Math.Min(gr, b));
                            float d = max - min;
                            if (max < 0.14f || (max > 0.94f && d < 0.08f)) continue;
                            float sat = max > 0f ? d / max : 0f;
                            if (sat < 0.16f) continue;
                            float h = 0f;
                            if (d > 0.0001f) {
                                if (max == r) h = ((gr - b) / d) % 6f;
                                else if (max == gr) h = ((b - r) / d) + 2f;
                                else h = ((r - gr) / d) + 4f;
                                if (h < 0f) h += 6f;
                                h *= 60f;
                            }
                            int bin = ((int)(h / 15f)) % Bins;
                            float w = sat * sat * (0.35f + 0.65f * max);
                            binW[bin] += w; binR[bin] += r * w; binG[bin] += gr * w; binB[bin] += b * w;
                        }
                    }
                } finally { small.UnlockBits(bd); }
            }
            int best = -1; float bestW = 0f;
            for (int i = 0; i < Bins; i++) if (binW[i] > bestW) { bestW = binW[i]; best = i; }
            if (best < 0 || bestW <= 0.01f) return Color.Empty;
            float avgR = binR[best] / bestW, avgG = binG[best] / bestW, avgB = binB[best] / bestW;
            float luma = 0.299f * avgR + 0.587f * avgG + 0.114f * avgB;
            if (luma < 0.42f && luma > 0.01f) {
                float boost = Math.Min(2.0f, 0.50f / luma);
                avgR = Math.Min(1f, avgR * boost); avgG = Math.Min(1f, avgG * boost); avgB = Math.Min(1f, avgB * boost);
            }
            return Color.FromArgb((int)(avgR * 255f), (int)(avgG * 255f), (int)(avgB * 255f));
        }

        static string FriendlyApp(string aumid, string title) {
            string s = (aumid ?? "").ToLowerInvariant();
            string t = (title ?? "").ToLowerInvariant();
            if (s.Contains("spotify") || t.Contains("spotify")) return "Spotify";
            if (s.Contains("netflix") || t.Contains("netflix")) return "Netflix";
            if (s.Contains("disney") || t.Contains("disney+")) return "Disney+";
            if (s.Contains("primevideo") || t.Contains("prime video")) return "Prime Video";
            if (s.Contains("twitch") || t.Contains("twitch")) return "Twitch";
            if (s.Contains("kick") && t.Contains("kick")) return "Kick";
            if (t.Contains("crunchyroll")) return "Crunchyroll";
            if (t.Contains("blutv")) return "BluTV";
            if (t.Contains("exxen")) return "Exxen";
            if (t.Contains("soundcloud") || s.Contains("soundcloud")) return "SoundCloud";
            if (s.Contains("apple") || s.Contains("itunes")) return "Apple Music";
            if (s.Contains("deezer") || t.Contains("deezer")) return "Deezer";
            if (s.Contains("tidal") || t.Contains("tidal")) return "Tidal";
            if (s.Contains("youtube") || t.Contains("youtube")) return "YouTube";
            if (s.Contains("vlc")) return "VLC";
            if (s.Contains("potplayer")) return "PotPlayer";
            if (s.Contains("mpv")) return "MPV";
            if (s.Contains("discord")) return "Discord";
            if (s.Contains("opera")) return "Opera";
            if (s.Contains("msedge") || s.Contains("edge")) return "Microsoft Edge";
            if (s.Contains("brave")) return "Brave";
            if (s.Contains("firefox") || s.Contains("mozilla")) return "Firefox";
            if (s.Contains("vivaldi")) return "Vivaldi";
            if (s.Contains("yandex")) return "Yandex Browser";
            if (s.Contains("arc")) return "Arc";
            if (s.Contains("waterfox")) return "Waterfox";
            if (s.Contains("librewolf")) return "LibreWolf";
            if (s.Contains("thorium")) return "Thorium";
            if (s.Contains("floorp")) return "Floorp";
            if (s.Contains("maxthon")) return "Maxthon";
            if (s.Contains("chromium")) return "Chromium";
            if (s.Contains("chrome")) return "Google Chrome";
            // Fallback: format AUMID exe/app segment cleanly instead of generic "Medya"
            if (!string.IsNullOrWhiteSpace(aumid)) {
                string clean = aumid;
                int bang = clean.LastIndexOf('!');
                if (bang >= 0 && bang + 1 < clean.Length) clean = clean.Substring(bang + 1);
                if (clean.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) clean = clean.Substring(0, clean.Length - 4);
                if (clean.Length >= 2 && clean.Length <= 22 && !clean.Contains("\\") && !clean.Contains("/")) return clean;
            }
            return "Medya";
        }

        static string FmtMmSs(double sec) {
            if (sec < 0) sec = 0;
            int total = (int)sec;
            return string.Format("{0:D2}:{1:D2}", Math.Min(99, total / 60), total % 60);
        }

        public static bool TryRead(bool fetchArt, out bool playing, out string artist, out string title, out string app, out int progressPct, out string timeStr, out Bitmap artRef, out Color domColor) {
            playing = false; artist = ""; title = ""; app = ""; progressPct = -1; timeStr = ""; artRef = null; domColor = Color.Empty;
            if (_shutDown) return false;
            try {
                if (_mgr == null) {
                    if ((DateTime.UtcNow - _lastInitTry).TotalSeconds < 5) return false;
                    _lastInitTry = DateTime.UtcNow;
                    _mgr = AwaitWinRt(GlobalSystemMediaTransportControlsSessionManager.RequestAsync(), 1500);
                    if (_mgr == null) return false;
                }
                GlobalSystemMediaTransportControlsSession active = null;
                var cur = _mgr.GetCurrentSession();
                if (cur != null) {
                    var pb = cur.GetPlaybackInfo();
                    if (pb != null && pb.PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing) active = cur;
                }
                if (active == null) {
                    var all = _mgr.GetSessions();
                    if (all != null) {
                        for (int i = 0; i < all.Count; i++) {
                            var s = all[i];
                            if (s == null) continue;
                            var pb = s.GetPlaybackInfo();
                            if (pb != null && pb.PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing) { active = s; break; }
                        }
                    }
                }
                if (active == null) return true;

                var props = AwaitWinRt(active.TryGetMediaPropertiesAsync(), 800);
                if (props == null || string.IsNullOrWhiteSpace(props.Title)) return true;

                title = props.Title.Trim();
                app = FriendlyApp(active.SourceAppUserModelId, title);
                string rawArtist = !string.IsNullOrWhiteSpace(props.Artist) ? props.Artist.Trim()
                                 : !string.IsNullOrWhiteSpace(props.AlbumArtist) ? props.AlbumArtist.Trim()
                                 : !string.IsNullOrWhiteSpace(props.Subtitle) ? props.Subtitle.Trim() : "";
                artist = string.Equals(rawArtist, app, StringComparison.OrdinalIgnoreCase) ? "" : rawArtist;

                if (fetchArt) {
                    string artKey = app + "|" + artist + "|" + title + "|" + (props.AlbumTitle ?? "");
                    bool needLoad = false;
                    lock (_lock) {
                        if (_shutDown) return false;
                        if (!string.Equals(artKey, _cachedArtKey, StringComparison.Ordinal)) {
                            _cachedArtKey = artKey;
                            if (_cachedArt != null) { try { _cachedArt.Dispose(); } catch { } _cachedArt = null; }
                            _cachedDominant = Color.Empty;
                            _artRetries = 0;
                            _nextArtRetryUtc = DateTime.MinValue;
                        }
                        if (_cachedArt == null && props.Thumbnail != null && _artRetries < 4 && DateTime.UtcNow >= _nextArtRetryUtc)
                            needLoad = true;
                    }
                    if (needLoad) {
                        var bmp = LoadThumbnailBitmap(props.Thumbnail, 4 * 1024 * 1024);
                        Color dom = bmp != null ? ExtractVibrantAccent(bmp) : Color.Empty;
                        lock (_lock) {
                            if (_shutDown) { if (bmp != null) try { bmp.Dispose(); } catch { } return false; }
                            if (string.Equals(artKey, _cachedArtKey, StringComparison.Ordinal)) {
                                if (bmp != null) {
                                    if (_cachedArt != null) try { _cachedArt.Dispose(); } catch { }
                                    _cachedArt = bmp; _cachedDominant = dom;
                                } else { _artRetries++; _nextArtRetryUtc = DateTime.UtcNow.AddSeconds(2); }
                            } else if (bmp != null) { try { bmp.Dispose(); } catch { } }
                        }
                    }
                    lock (_lock) {
                        if (_shutDown) return false;
                        artRef = _cachedArt; domColor = _cachedDominant;
                    }
                }

                try {
                    var tl = active.GetTimelineProperties();
                    if (tl != null && tl.EndTime.TotalSeconds > 1.0) {
                        double posSec = tl.Position.TotalSeconds;
                        if (tl.LastUpdatedTime > DateTimeOffset.MinValue) {
                            double elapsed = (DateTimeOffset.UtcNow - tl.LastUpdatedTime).TotalSeconds;
                            var pbInfo = active.GetPlaybackInfo();
                            double rate = (pbInfo != null && pbInfo.PlaybackRate.HasValue && pbInfo.PlaybackRate.Value > 0) ? pbInfo.PlaybackRate.Value : 1.0;
                            if (elapsed > 0 && elapsed < 86400) posSec += elapsed * rate;
                        }
                        double endSec = tl.EndTime.TotalSeconds;
                        if (posSec > endSec) posSec = endSec;
                        progressPct = (int)Math.Round(Math.Max(0.0, Math.Min(1.0, posSec / endSec)) * 100.0);
                        timeStr = FmtMmSs(posSec) + "/" + FmtMmSs(endSec);
                    }
                } catch { }

                playing = true;
                return true;
            } catch { _mgr = null; return false; }
        }

        public static void Shutdown() {
            lock (_lock) {
                _shutDown = true;
                if (_cachedArt != null) { try { _cachedArt.Dispose(); } catch { } _cachedArt = null; }
                _cachedArtKey = "";
            }
        }
    }

    // ==================== WORLDWIDE GEOCODING, EXTENDED WEATHER, ZERO-LEAK GAME DETECTOR, WPM, POWER, IDLE ====================
    static class ExtraSensors {
        [DllImport("user32.dll")] static extern short GetAsyncKeyState(int vKey);
        [DllImport("user32.dll")] static extern short GetKeyState(int vKey);
        [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);
        [DllImport("user32.dll")] static extern IntPtr GetKeyboardLayout(uint idThread);
        [DllImport("user32.dll")] static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);
        [DllImport("kernel32.dll", SetLastError = true)] static extern IntPtr OpenProcess(uint acc, bool inh, uint pid);
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)] static extern bool QueryFullProcessImageName(IntPtr h, uint fl, StringBuilder sb, ref uint sz);
        [DllImport("kernel32.dll", SetLastError = true)] static extern bool CloseHandle(IntPtr h);
        [DllImport("kernel32.dll", SetLastError = true)] static extern IntPtr CreateToolhelp32Snapshot(uint fl, uint pid);
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)] static extern bool Process32First(IntPtr snap, ref PROCESSENTRY32W pe);
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)] static extern bool Process32Next(IntPtr snap, ref PROCESSENTRY32W pe);

        [StructLayout(LayoutKind.Sequential)] struct LASTINPUTINFO { public uint cbSize; public uint dwTime; }
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] struct PROCESSENTRY32W {
            public uint dwSize, cntUsage, th32ProcessID;
            public IntPtr th32DefaultHeapID;
            public uint th32ModuleID, cntThreads, th32ParentProcessID;
            public int pcPriClassBase;
            public uint dwFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string szExeFile;
        }

        static readonly Dictionary<string, Tuple<long, long>> _netPrev = new Dictionary<string, Tuple<long, long>>();
        static DateTime _prevNetTs = DateTime.MinValue;
        static double _lastDownMBps, _lastUpMBps;
        static DateTime _lastPingTs = DateTime.MinValue, _lastWeatherTs = DateTime.MinValue;
        static volatile bool _forceWeatherRefresh;
        static readonly Queue<DateTime> _keyTimes = new Queue<DateTime>();
        static int _dailyKeys, _peakWpm, _dayOfYear = DateTime.Now.DayOfYear;
        static bool[] _prevKeyDown = new bool[256];
        static DateTime _lastKeyPressUtc = DateTime.MinValue;
        static int _lastPressedVk = -1;

        static readonly int[] TypingVks = BuildTypingVks();
        static int[] BuildTypingVks() {
            var l = new List<int> { 0x08, 0x0D, 0x20 };
            for (int v = 0x30; v <= 0x39; v++) l.Add(v);
            for (int v = 0x41; v <= 0x5A; v++) l.Add(v);
            for (int v = 0x60; v <= 0x6F; v++) l.Add(v);
            for (int v = 0xBA; v <= 0xC0; v++) l.Add(v);
            for (int v = 0xDB; v <= 0xDF; v++) l.Add(v);
            l.Add(0xE2);
            return l.ToArray();
        }

        public static volatile int CachedPing = -1;
        public static volatile int CachedWeatherTemp, CachedWeatherFeelsLike, CachedWeatherHumidity, CachedWeatherWind, CachedWeatherWindDeg;
        public static volatile int CachedWeatherPressure = 1013, CachedWeatherCloud, CachedWeatherPrecipProb;
        public static volatile int CachedWeatherCode = -1;
        public static volatile string CachedWeatherDesc = "Yükleniyor...", CachedSunrise = "--:--", CachedSunset = "--:--";
        public static readonly int[] CachedForecastMin = new int[3];
        public static readonly int[] CachedForecastMax = new int[3];
        public static readonly int[] CachedForecastCode = new int[3];
        public static readonly int[] CachedHourlyTemp = new int[12];
        public static volatile bool WeatherLoaded;

        public static void PollKeyboard(out int wpm, out int peakWpm, out int dailyKeys, out bool pressedRecently, out int lastKeyHint) {
            DateTime now = DateTime.UtcNow;
            int doy = DateTime.Now.DayOfYear;
            if (doy != _dayOfYear) { _dailyKeys = 0; _peakWpm = 0; _dayOfYear = doy; }
            for (int i = 0; i < TypingVks.Length; i++) {
                int vk = TypingVks[i];
                bool down = (GetAsyncKeyState(vk) & 0x8000) != 0;
                if (down && !_prevKeyDown[vk]) { _lastKeyPressUtc = now; _dailyKeys++; _keyTimes.Enqueue(now); _lastPressedVk = vk; }
                _prevKeyDown[vk] = down;
            }
            while (_keyTimes.Count > 0 && (now - _keyTimes.Peek()).TotalSeconds > 15.0) _keyTimes.Dequeue();
            wpm = (int)Math.Round(_keyTimes.Count * 4.0 / 5.0);
            if (wpm > _peakWpm) _peakWpm = wpm;
            peakWpm = _peakWpm;
            dailyKeys = _dailyKeys;
            pressedRecently = (now - _lastKeyPressUtc).TotalMilliseconds <= 350.0;
            lastKeyHint = pressedRecently ? _lastPressedVk : -1;
        }

        public static void ReadLockKeysAndLayout(out bool caps, out bool num, out bool scrl, out string layoutCode) {
            caps = (GetKeyState(0x14) & 1) != 0;
            num  = (GetKeyState(0x90) & 1) != 0;
            scrl = (GetKeyState(0x91) & 1) != 0;
            layoutCode = "EN";
            try {
                uint pid; IntPtr hwnd = GetForegroundWindow();
                uint tid = hwnd != IntPtr.Zero ? GetWindowThreadProcessId(hwnd, out pid) : 0;
                int langId = (int)((long)GetKeyboardLayout(tid) & 0xFFFF);
                if (langId > 0) {
                    var ci = new CultureInfo(langId);
                    layoutCode = ci.TwoLetterISOLanguageName.ToUpperInvariant();
                }
            } catch { }
        }

        public static double GetIdleSeconds() {
            var lii = new LASTINPUTINFO { cbSize = (uint)Marshal.SizeOf(typeof(LASTINPUTINFO)) };
            if (!GetLastInputInfo(ref lii)) return 0;
            uint elapsed = unchecked((uint)Environment.TickCount - lii.dwTime);
            return elapsed / 1000.0;
        }

        public static string GetForegroundProcessName() {
            IntPtr hwnd = GetForegroundWindow();
            if (hwnd == IntPtr.Zero) return "";
            uint pid; GetWindowThreadProcessId(hwnd, out pid);
            if (pid == 0) return "";
            IntPtr h = OpenProcess(0x1000, false, pid);
            if (h == IntPtr.Zero) return "";
            try {
                var sb = new StringBuilder(512); uint sz = (uint)sb.Capacity;
                if (QueryFullProcessImageName(h, 0, sb, ref sz) && sz > 0)
                    return Path.GetFileNameWithoutExtension(sb.ToString()).ToLowerInvariant();
            } finally { CloseHandle(h); }
            return "";
        }

        public static string FindFirstRunningProcess(HashSet<string> targetsLower) {
            if (targetsLower == null || targetsLower.Count == 0) return null;
            IntPtr snap = CreateToolhelp32Snapshot(2, 0);
            if (snap == new IntPtr(-1) || snap == IntPtr.Zero) return null;
            try {
                var pe = new PROCESSENTRY32W { dwSize = (uint)Marshal.SizeOf(typeof(PROCESSENTRY32W)) };
                if (Process32First(snap, ref pe)) {
                    do {
                        string exe = pe.szExeFile;
                        if (!string.IsNullOrEmpty(exe)) {
                            int dot = exe.LastIndexOf('.');
                            string bn = (dot > 0 ? exe.Substring(0, dot) : exe).ToLowerInvariant();
                            if (targetsLower.Contains(bn)) return bn;
                        }
                    } while (Process32Next(snap, ref pe));
                }
            } finally { CloseHandle(snap); }
            return null;
        }

        public static List<string> ListUserRunningProcesses() {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            IntPtr snap = CreateToolhelp32Snapshot(2, 0);
            if (snap != new IntPtr(-1) && snap != IntPtr.Zero) {
                try {
                    var pe = new PROCESSENTRY32W { dwSize = (uint)Marshal.SizeOf(typeof(PROCESSENTRY32W)) };
                    if (Process32First(snap, ref pe)) {
                        do {
                            string exe = pe.szExeFile;
                            if (!string.IsNullOrEmpty(exe) && exe.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) {
                                string bn = exe.Substring(0, exe.Length - 4);
                                if (bn.Length > 1 && !bn.Equals("svchost", StringComparison.OrdinalIgnoreCase) && !bn.Equals("conhost", StringComparison.OrdinalIgnoreCase))
                                    set.Add(bn);
                            }
                        } while (Process32Next(snap, ref pe));
                    }
                } finally { CloseHandle(snap); }
            }
            var list = new List<string>(set);
            list.Sort(StringComparer.OrdinalIgnoreCase);
            return list;
        }

        public static void ReadBattery(out bool hasBat, out bool onAc, out bool charging, out int pct, out int remMin) {
            var ps = SystemInformation.PowerStatus;
            bool noBat = (ps.BatteryChargeStatus & BatteryChargeStatus.NoSystemBattery) != 0
                      || (ps.BatteryChargeStatus == BatteryChargeStatus.Unknown && ps.BatteryLifePercent > 1.0f);
            if (noBat) { hasBat = false; onAc = true; charging = false; pct = 100; remMin = -1; return; }
            hasBat = true;
            onAc = ps.PowerLineStatus == PowerLineStatus.Online;
            charging = (ps.BatteryChargeStatus & BatteryChargeStatus.Charging) != 0;
            pct = (ps.BatteryLifePercent >= 0f && ps.BatteryLifePercent <= 1.0f) ? (int)Math.Round(ps.BatteryLifePercent * 100f) : 100;
            remMin = ps.BatteryLifeRemaining > 0 ? (ps.BatteryLifeRemaining / 60) : -1;
        }

        static bool IsVirtualAdapter(NetworkInterface ni) {
            string d = (ni.Description + " " + ni.Name).ToLowerInvariant();
            return d.Contains("hyper-v") || d.Contains("vethernet") || d.Contains("wsl") || d.Contains("docker") ||
                   d.Contains("vmware") || d.Contains("virtualbox") || d.Contains("tailscale") || d.Contains("wireguard") ||
                   d.Contains("tap-windows") || d.Contains("wintun") || d.Contains("zerotier") || d.Contains("bluetooth") ||
                   d.Contains("npcap") || d.Contains("pseudo") || d.Contains("teredo") || d.Contains("isatap");
        }

        public static void ReadNetwork(out double downMBps, out double upMBps) {
            downMBps = _lastDownMBps; upMBps = _lastUpMBps;
            try {
                DateTime now = DateTime.UtcNow;
                double dt = _prevNetTs != DateTime.MinValue ? (now - _prevNetTs).TotalSeconds : 0;
                if (_prevNetTs != DateTime.MinValue && dt < 0.5) return;
                long dRx = 0, dTx = 0;
                var seen = new HashSet<string>();
                foreach (var ni in NetworkInterface.GetAllNetworkInterfaces()) {
                    if (ni.OperationalStatus != OperationalStatus.Up) continue;
                    if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback || ni.NetworkInterfaceType == NetworkInterfaceType.Tunnel) continue;
                    if (IsVirtualAdapter(ni)) continue;
                    var st = ni.GetIPStatistics();
                    long rx = st.BytesReceived, tx = st.BytesSent;
                    seen.Add(ni.Id);
                    Tuple<long, long> prev;
                    if (_netPrev.TryGetValue(ni.Id, out prev) && dt >= 0.5) {
                        if (rx >= prev.Item1) dRx += (rx - prev.Item1);
                        if (tx >= prev.Item2) dTx += (tx - prev.Item2);
                    }
                    _netPrev[ni.Id] = Tuple.Create(rx, tx);
                }
                var stale = new List<string>();
                foreach (var k in _netPrev.Keys) if (!seen.Contains(k)) stale.Add(k);
                foreach (var k in stale) _netPrev.Remove(k);
                _prevNetTs = now;
                if (dt >= 0.5) {
                    _lastDownMBps = Math.Max(0, dRx / dt / 1048576.0);
                    _lastUpMBps = Math.Max(0, dTx / dt / 1048576.0);
                    downMBps = _lastDownMBps; upMBps = _lastUpMBps;
                }
            } catch { }
        }

        public static void PollPingIfNeeded() {
            if ((DateTime.Now - _lastPingTs).TotalSeconds < 5) return;
            _lastPingTs = DateTime.Now;
            try {
                using (var p = new Ping()) {
                    var rep = p.Send("1.1.1.1", 1200);
                    CachedPing = (rep != null && rep.Status == IPStatus.Success) ? (int)rep.RoundtripTime : -1;
                }
            } catch { CachedPing = -1; }
        }

        public static void ReadMedia(bool fetchArt, out bool playing, out string artist, out string title, out string app, out int progressPct, out string timeStr, out Bitmap artRef, out Color domColor) {
            if (SmtcMedia.TryRead(fetchArt, out playing, out artist, out title, out app, out progressPct, out timeStr, out artRef, out domColor))
                return;
            playing = false; artist = ""; title = ""; app = ""; progressPct = -1; timeStr = ""; artRef = null; domColor = Color.Empty;
        }

        public static void ForceWeatherRefresh() { _forceWeatherRefresh = true; }

        public static void RefreshWeatherDescLang() {
            if (CachedWeatherCode >= 0) CachedWeatherDesc = WmoToTr(CachedWeatherCode);
            else CachedWeatherDesc = Loc.Current == AppLang.EN ? "Loading..." : (Loc.Current == AppLang.ZH ? "加载中..." : "Yükleniyor...");
        }

        static string UnescapeJson(string s) {
            if (string.IsNullOrEmpty(s)) return "";
            return Regex.Replace(s, @"\\u([0-9a-fA-F]{4})|\\([""\\/bfnrt])", m => {
                if (m.Groups[1].Success) return ((char)int.Parse(m.Groups[1].Value, NumberStyles.HexNumber)).ToString();
                string g = m.Groups[2].Value;
                return g == "n" || g == "t" ? " " : (g == "r" ? "" : g);
            });
        }

        public static List<GeoCityResult> SearchCities(string query, string lang = "tr") {
            var list = new List<GeoCityResult>();
            if (string.IsNullOrWhiteSpace(query) || query.Trim().Length < 2) return list;
            try {
                ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072;
                string url = string.Format(CultureInfo.InvariantCulture,
                    "https://geocoding-api.open-meteo.com/v1/search?name={0}&count=8&language={1}&format=json",
                    Uri.EscapeDataString(query.Trim()), Uri.EscapeDataString(lang));
                var req = (HttpWebRequest)WebRequest.Create(url);
                req.Timeout = 5000; req.ReadWriteTimeout = 5000;
                req.AutomaticDecompression = DecompressionMethods.None;
                req.UserAgent = "VGN-X68-Hub/4.1";
                string json;
                using (var resp = (HttpWebResponse)req.GetResponse())
                using (var sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                    json = sr.ReadToEnd();
                int arr = json.IndexOf("\"results\"", StringComparison.Ordinal);
                if (arr < 0) return list;
                arr = json.IndexOf('[', arr);
                if (arr < 0) return list;
                int depth = 0, objStart = -1; bool inStr = false, esc = false;
                for (int i = arr + 1; i < json.Length; i++) {
                    char ch = json[i];
                    if (inStr) { if (esc) esc = false; else if (ch == '\\') esc = true; else if (ch == '"') inStr = false; continue; }
                    if (ch == '"') { inStr = true; continue; }
                    if (ch == '{') { if (depth == 0) objStart = i; depth++; }
                    else if (ch == '}') {
                        depth--;
                        if (depth == 0 && objStart >= 0) {
                            string obj = json.Substring(objStart, i - objStart + 1);
                            var mFc = Regex.Match(obj, @"""feature_code""\s*:\s*""([^""]*)""");
                            if (mFc.Success && mFc.Groups[1].Value == "AIRP") { objStart = -1; continue; }
                            var mN = Regex.Match(obj, @"""name""\s*:\s*""((?:\\.|[^""\\])*)""");
                            var mLa = Regex.Match(obj, @"""latitude""\s*:\s*(-?\d+(?:\.\d+)?)");
                            var mLo = Regex.Match(obj, @"""longitude""\s*:\s*(-?\d+(?:\.\d+)?)");
                            double lat, lon;
                            if (mN.Success && mLa.Success && mLo.Success &&
                                double.TryParse(mLa.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out lat) &&
                                double.TryParse(mLo.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out lon)) {
                                var mA1 = Regex.Match(obj, @"""admin1""\s*:\s*""((?:\\.|[^""\\])*)""");
                                var mCo = Regex.Match(obj, @"""country""\s*:\s*""((?:\\.|[^""\\])*)""");
                                var mCc = Regex.Match(obj, @"""country_code""\s*:\s*""([^""]*)""");
                                list.Add(new GeoCityResult {
                                    Name = UnescapeJson(mN.Groups[1].Value),
                                    Admin1 = mA1.Success ? UnescapeJson(mA1.Groups[1].Value) : "",
                                    Country = mCo.Success ? UnescapeJson(mCo.Groups[1].Value) : "",
                                    CountryCode = mCc.Success ? mCc.Groups[1].Value : "",
                                    Latitude = lat, Longitude = lon
                                });
                            }
                            objStart = -1;
                        }
                    } else if (ch == ']' && depth == 0) break;
                }
            } catch { }
            return list;
        }

        static double[] ParseNumArray(string section, string key, int maxCount) {
            var m = Regex.Match(section, @"""" + key + @"""\s*:\s*\[([^\]]*)\]");
            if (!m.Success) return new double[0];
            var parts = m.Groups[1].Value.Split(',');
            var res = new List<double>();
            foreach (var p in parts) {
                if (res.Count >= maxCount) break;
                double v;
                if (double.TryParse(p.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out v)) res.Add(v);
            }
            return res.ToArray();
        }

        public static void PollWeatherIfNeeded(double lat, double lon) {
            bool forced = _forceWeatherRefresh;
            if (forced) _forceWeatherRefresh = false;
            if (!forced && WeatherLoaded && (DateTime.Now - _lastWeatherTs).TotalMinutes < 15) return;
            if (!forced && !WeatherLoaded && (DateTime.Now - _lastWeatherTs).TotalSeconds < 20) return;
            _lastWeatherTs = DateTime.Now;
            try {
                ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072;
                string url = string.Format(CultureInfo.InvariantCulture,
                    "https://api.open-meteo.com/v1/forecast?latitude={0:F4}&longitude={1:F4}" +
                    "&current=temperature_2m,apparent_temperature,relative_humidity_2m,wind_speed_10m,wind_direction_10m,surface_pressure,cloud_cover,weather_code" +
                    "&hourly=temperature_2m,precipitation_probability&daily=weather_code,temperature_2m_max,temperature_2m_min,sunrise,sunset&timezone=auto&forecast_days=3",
                    lat, lon);
                var req = (HttpWebRequest)WebRequest.Create(url);
                req.Timeout = 5000; req.ReadWriteTimeout = 5000;
                req.AutomaticDecompression = DecompressionMethods.None;
                req.UserAgent = "VGN-X68-Hub/4.1";
                string json;
                using (var resp = (HttpWebResponse)req.GetResponse())
                using (var sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                    json = sr.ReadToEnd();

                var mCur = Regex.Match(json, @"""current""\s*:\s*\{([^}]*)\}");
                string cur = mCur.Success ? mCur.Groups[1].Value : json;
                var mT = Regex.Match(cur, @"""temperature_2m""\s*:\s*(-?\d+(?:\.\d+)?)");
                if (mT.Success) CachedWeatherTemp = (int)Math.Round(double.Parse(mT.Groups[1].Value, CultureInfo.InvariantCulture));
                var mFl = Regex.Match(cur, @"""apparent_temperature""\s*:\s*(-?\d+(?:\.\d+)?)");
                if (mFl.Success) CachedWeatherFeelsLike = (int)Math.Round(double.Parse(mFl.Groups[1].Value, CultureInfo.InvariantCulture));
                var mHm = Regex.Match(cur, @"""relative_humidity_2m""\s*:\s*(-?\d+(?:\.\d+)?)");
                if (mHm.Success) CachedWeatherHumidity = (int)Math.Round(double.Parse(mHm.Groups[1].Value, CultureInfo.InvariantCulture));
                var mWn = Regex.Match(cur, @"""wind_speed_10m""\s*:\s*(-?\d+(?:\.\d+)?)");
                if (mWn.Success) CachedWeatherWind = (int)Math.Round(double.Parse(mWn.Groups[1].Value, CultureInfo.InvariantCulture));
                var mWd = Regex.Match(cur, @"""wind_direction_10m""\s*:\s*(-?\d+(?:\.\d+)?)");
                if (mWd.Success) CachedWeatherWindDeg = (int)Math.Round(double.Parse(mWd.Groups[1].Value, CultureInfo.InvariantCulture));
                var mPr = Regex.Match(cur, @"""surface_pressure""\s*:\s*(-?\d+(?:\.\d+)?)");
                if (mPr.Success) CachedWeatherPressure = (int)Math.Round(double.Parse(mPr.Groups[1].Value, CultureInfo.InvariantCulture));
                var mCl = Regex.Match(cur, @"""cloud_cover""\s*:\s*(-?\d+(?:\.\d+)?)");
                if (mCl.Success) CachedWeatherCloud = (int)Math.Round(double.Parse(mCl.Groups[1].Value, CultureInfo.InvariantCulture));
                var mC = Regex.Match(cur, @"""weather_code""\s*:\s*(\d+)");
                if (mC.Success) { int code = int.Parse(mC.Groups[1].Value); CachedWeatherCode = code; CachedWeatherDesc = WmoToTr(code); }

                var mHr = Regex.Match(json, @"""hourly""\s*:\s*\{([^}]*)\}");
                if (mHr.Success) {
                    string hr = mHr.Groups[1].Value;
                    int hStart = Math.Max(0, Math.Min(23, DateTime.Now.Hour));
                    var mCurTime = Regex.Match(cur, @"""time""\s*:\s*""\d{4}-\d{2}-\d{2}T(\d{2}):");
                    if (mCurTime.Success) int.TryParse(mCurTime.Groups[1].Value, out hStart);
                    double[] ht = ParseNumArray(hr, "temperature_2m", 48);
                    for (int i = 0; i < 12; i++) CachedHourlyTemp[i] = (hStart + i < ht.Length) ? (int)Math.Round(ht[hStart + i]) : CachedWeatherTemp;
                    double[] pp = ParseNumArray(hr, "precipitation_probability", 48);
                    if (hStart < pp.Length) CachedWeatherPrecipProb = (int)Math.Round(pp[hStart]);
                }

                var mDay = Regex.Match(json, @"""daily""\s*:\s*\{([^}]*)\}");
                if (mDay.Success) {
                    string day = mDay.Groups[1].Value;
                    var mSr = Regex.Match(day, @"""sunrise""\s*:\s*\[\s*""\d{4}-\d{2}-\d{2}T(\d{2}:\d{2})""");
                    if (mSr.Success) CachedSunrise = mSr.Groups[1].Value;
                    var mSs = Regex.Match(day, @"""sunset""\s*:\s*\[\s*""\d{4}-\d{2}-\d{2}T(\d{2}:\d{2})""");
                    if (mSs.Success) CachedSunset = mSs.Groups[1].Value;
                    double[] dMin = ParseNumArray(day, "temperature_2m_min", 3);
                    double[] dMax = ParseNumArray(day, "temperature_2m_max", 3);
                    double[] dCod = ParseNumArray(day, "weather_code", 3);
                    for (int i = 0; i < 3; i++) {
                        if (i < dMin.Length) CachedForecastMin[i] = (int)Math.Round(dMin[i]);
                        if (i < dMax.Length) CachedForecastMax[i] = (int)Math.Round(dMax[i]);
                        if (i < dCod.Length) CachedForecastCode[i] = (int)Math.Round(dCod[i]);
                    }
                }
                if (mT.Success) WeatherLoaded = true;
            } catch { }
        }

        static string WmoToTr(int code) {
            if (Loc.Current == AppLang.EN) {
                if (code == 0) return "Clear"; if (code <= 2) return "Partly Cloudy"; if (code <= 3) return "Cloudy";
                if (code <= 48) return "Foggy"; if (code <= 57) return "Drizzle"; if (code <= 67) return "Rain";
                if (code <= 77) return "Snow"; if (code <= 82) return "Showers"; if (code <= 86) return "Snow Showers"; return "Storm";
            }
            if (Loc.Current == AppLang.ZH) {
                if (code == 0) return "晴"; if (code <= 2) return "多云"; if (code <= 3) return "阴";
                if (code <= 48) return "雾"; if (code <= 57) return "小雨"; if (code <= 67) return "雨";
                if (code <= 77) return "雪"; if (code <= 82) return "阵雨"; if (code <= 86) return "阵雪"; return "雷暴";
            }
            if (code == 0) return "Açık";
            if (code <= 2) return "Az Bulutlu";
            if (code == 3) return "Bulutlu";
            if (code <= 48) return "Sisli";
            if (code <= 57) return "Çiseleme";
            if (code <= 67) return "Yağmurlu";
            if (code <= 77) return "Karlı";
            if (code <= 82) return "Sağanak";
            if (code <= 86) return "Kar Yağışlı";
            return "Fırtınalı";
        }
    }
}
