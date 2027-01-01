using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Threading;
using System.Windows.Forms;

namespace VgnX68Hub {
    static class Program {
        static Mutex _mutex;
        public static void ReleaseSingleInstanceMutex() {
            if (_mutex != null) { try { _mutex.ReleaseMutex(); } catch { } try { _mutex.Dispose(); } catch { } _mutex = null; }
        }
        public static bool ReacquireSingleInstanceMutex() {
            if (_mutex != null) return true;
            bool created; _mutex = new Mutex(true, "VGN_X68_Hub_SingleInstance_v2", out created); return created;
        }
        [STAThread]
        static void Main(string[] args) {
            bool startTray = false, isRestart = false;
            foreach (string a in args) {
                if (string.Equals(a, "--tray", StringComparison.OrdinalIgnoreCase)) startTray = true;
                if (string.Equals(a, "--restart", StringComparison.OrdinalIgnoreCase)) isRestart = true;
            }
            bool created;
            _mutex = new Mutex(true, "VGN_X68_Hub_SingleInstance_v2", out created);
            if (!created) {
                if (!isRestart) return;
                bool acq = false;
                try { acq = _mutex.WaitOne(4000); } catch (AbandonedMutexException) { acq = true; }
                if (!acq) return;
            }
            try { Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.AboveNormal; } catch { }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new HubContext(startTray));
        }
    }

    // ==================== MAIN CONTEXT (6 DECOUPLED THREADS + TOASTS + GAME PROFILES + HOTKEYS) ====================
    class HubContext : ApplicationContext {
        public HubConfig Cfg;
        public readonly LiveState State = new LiveState();
        readonly object _stateLock = new object();

        NotifyIcon _tray;
        ToolStripMenuItem _miConn, _miCpu, _miGpu, _miMode, _miQuickScreens, _miSlide, _miBlank, _miPomoMenu;
        int _lastNonPomoScreenId = 0;
        MainForm _form;
        System.Windows.Forms.Timer _uiTimer;
        volatile bool _running = true;
        volatile bool _forceFullFrame = true;
        DateTime _lastClockSync = DateTime.MinValue;
        DateTime _lastSlideSwitch = DateTime.Now;
        DateTime _swLastTick = DateTime.Now, _pomoLastTick = DateTime.Now;
        DateTime _lastProcScan = DateTime.MinValue, _lastBattPoll = DateTime.MinValue, _lastHwFlagPoll = DateTime.MinValue;
        int _hwFlagPollBusy = 0;
        bool _hwFlagsInitDone = false;
        volatile bool _prevHwWinLock = false, _prevHwMacMode = false;
        volatile bool _liveRgbForceOff = false;
        bool _hwRgbInitDone = false;
        int _prevHwRgbMode = -1, _prevHwRgbBright = -1, _prevHwRgbSpeed = -1;
        DateTime _lastEyeBreakToast = DateTime.Now;
        byte[] _lastHwParams = null;
        public byte[] LastHwParamsSnapshot { get { lock (_stateLock) return _lastHwParams != null ? (byte[])_lastHwParams.Clone() : null; } }

        Bitmap _renderBmp = new Bitmap(160, 96);
        Bitmap _previewBmp = new Bitmap(160, 96);
        readonly object _bmpLock = new object();
        byte[] _prevRgb565 = null;
        int _lastStreamedMode = -1;
        Thread _renderThread;

        StreamStats _lastStats;
        readonly object _statsLock = new object();
        double _smoothedFps = 0;
        long _lastFrameTs = 0;

        // Change detection for VGN X68 Live TFT Toasts!
        int _prevVol = -1; bool _prevVolMute, _prevMicMute, _prevCaps, _prevNum, _prevOnAc, _prevLowBat;
        volatile bool _toastInitDone;
        string _prevThermal = "";
        DateTime _confirmFullFrameAtUtc = DateTime.MinValue;
        readonly AutoResetEvent _wakeRender = new AutoResetEvent(false);
        EventWaitHandle _exitEvent;

        // Mic mute toggle request (executed safely on CoreAudio thread)
        volatile bool _requestMicToggle = false;
        public string ActiveOverrideBanner = "";
        public readonly uint[] LiveRgbFrame68 = new uint[68];
        public readonly object LiveRgbLock = new object();
        volatile bool _wasLiveRgbActive = false;

        public HubContext(bool startTray) {
            Cfg = HubConfig.Load();
            Loc.Current = Loc.ParseLang(Cfg.Language);
            CpuSensor.PreferredCpuSourceId = Cfg.CpuTempSourceId;
            CpuSensor.PreferredGpuSourceId = Cfg.GpuSourceId;

            // Probe live USB firmware CRC synchronously BEFORE Thread 3 starts (zero stale RLE16 race!)
            uint liveUsbCrc = X68Ota.QueryInstalledCrc();
            if (liveUsbCrc != 0) RecordDetectedFwCrc(liveUsbCrc);
            else if (X68Ota.LastKnownCrc == 0 && Cfg.LastDetectedFwCrc != 0) X68Ota.LastKnownCrc = Cfg.LastDetectedFwCrc;

            CpuSensor.InitStaticInfo();
            Nvml.Init();
            ThreadPool.QueueUserWorkItem(_ => UniversalPdhGpu.Init());
            CpuSensor.ReadUsage();
            lock (_stateLock) { State.CpuModel = CpuSensor.ShortCpuName; State.GpuModel = Nvml.ShortGpuName; }
            ApplyConfigToState();

            _miConn = new ToolStripMenuItem("...") { Enabled = false };
            _miCpu  = new ToolStripMenuItem("CPU: --°C  --%") { Enabled = false };
            _miGpu  = new ToolStripMenuItem("GPU: --°C  --%") { Enabled = false };
            _miMode = new ToolStripMenuItem("...") { Enabled = false };
            _miQuickScreens = new ToolStripMenuItem("Ekran Değiştir / Switch");
            _miPomoMenu = new ToolStripMenuItem("🍅 Pomodoro");
            _miSlide = new ToolStripMenuItem("Slayt / Slideshow", null, (s, e) => { Cfg.SlideshowEnabled = !Cfg.SlideshowEnabled; Cfg.Save(); _lastSlideSwitch = DateTime.Now; });
            _miBlank = new ToolStripMenuItem("Karart / Boss-Key", null, (s, e) => ToggleBlank());

            var menu = new ContextMenuStrip();
            menu.Opening += (s, e) => RebuildTrayQuickScreens();
            menu.Items.Add(_miConn); menu.Items.Add(_miMode); menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(_miCpu); menu.Items.Add(_miGpu); menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(_miPomoMenu);
            menu.Items.Add(_miQuickScreens);
            menu.Items.Add(new ToolStripMenuItem("Sonraki Favori / Next Fav", null, (s, e) => StepFavoriteScreen(1)));
            menu.Items.Add(_miSlide); menu.Items.Add(_miBlank); menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(new ToolStripMenuItem("Kontrol Paneli / Open Hub", null, (s, e) => ShowForm()));
            menu.Items.Add(new ToolStripMenuItem("Saati Eşitle / Sync Clock", null, (s, e) => ThreadPool.QueueUserWorkItem(_ => X68Hid.SyncClock())));
            if (!IsAdmin()) menu.Items.Add(new ToolStripMenuItem("Yönetici Aç / Run as Admin", null, (s, e) => RestartAsAdmin()));
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(new ToolStripMenuItem("Çıkış / Exit", null, OnExit));

            _tray = new NotifyIcon { Icon = CreateMiniIcon(), Text = AppMeta.FullTitle, ContextMenuStrip = menu, Visible = true };
            _tray.DoubleClick += (s, e) => ShowForm();
            _form = new MainForm(this);

            // Graceful exit listener so Setup.exe can close hidden tray app cleanly without ghost tray icon!
            try {
                _exitEvent = new EventWaitHandle(false, EventResetMode.ManualReset, "VGN_X68_Hub_ExitEvent_v4");
                new Thread(() => {
                    try {
                        if (_exitEvent.WaitOne() && _running && _form != null && !_form.IsDisposed && _form.IsHandleCreated)
                            _form.BeginInvoke((Action)(() => OnExit(null, EventArgs.Empty)));
                    } catch { }
                }) { IsBackground = true }.Start();
            } catch { }

            // Thread 1A: Universal Hardware Sensors (HWiNFO64 / LibreHM / OpenHM / Lenovo / ACPI)
            new Thread(() => {
                while (_running) { CpuSensor.PollTempOnce(); Thread.Sleep(1000); }
            }) { IsBackground = true, Priority = ThreadPriority.AboveNormal }.Start();

            // Thread 1B: Extended Open-Meteo Weather + Ping
            new Thread(() => {
                while (_running) {
                    ExtraSensors.PollWeatherIfNeeded(Cfg.WeatherLat, Cfg.WeatherLon);
                    ExtraSensors.PollPingIfNeeded();
                    Thread.Sleep(2000);
                }
            }) { IsBackground = true }.Start();

            // Thread 2A: Turkish-Q WPM + Lock Keys + Idle Dimming (30ms)
            new Thread(() => {
                int lastRippleDk = 0;
                while (_running) {
                    int wpm, peak, dk, hint; bool pressed;
                    ExtraSensors.PollKeyboard(out wpm, out peak, out dk, out pressed, out hint);
                    bool caps, num, scrl; string lay;
                    ExtraSensors.ReadLockKeysAndLayout(out caps, out num, out scrl, out lay);
                    bool idleDim = Cfg.EnableIdleDimming && ExtraSensors.GetIdleSeconds() >= Cfg.IdleDimMinutes * 60.0;
                    lock (_stateLock) {
                        State.Wpm = wpm; State.PeakWpm = peak; State.DailyKeys = dk; State.KeyPressedNow = pressed; State.LastPressedKeyHint = hint;
                        State.CapsLockOn = caps; State.NumLockOn = num; State.ScrollLockOn = scrl; State.KbLayoutCode = lay;
                        State.IdleDimActive = idleDim;
                        if (_toastInitDone && Cfg.EnableToasts && Cfg.ToastLockKeys) {
                            if (caps != _prevCaps) { State.ShowToast("CAPS LOCK", caps ? "ON" : "OFF", caps ? Color.Gold : Color.Gray, -1, Cfg.ToastDurationMs, Cfg.ToastBottomDock); _wakeRender.Set(); }
                            else if (num != _prevNum) { State.ShowToast("NUM LOCK", num ? "ON" : "OFF", num ? Color.Cyan : Color.Gray, -1, Cfg.ToastDurationMs, Cfg.ToastBottomDock); _wakeRender.Set(); }
                        }
                        _prevCaps = caps; _prevNum = num;
                    }
                    if (dk != lastRippleDk) {
                        lastRippleDk = dk;
                        if (hint >= 0 && Cfg.LiveRgbMode == 21) LiveRgbEngine.TriggerKeyRipple(hint);
                    }
                    Thread.Sleep(30);
                }
            }) { IsBackground = true }.Start();

            // Thread 2B: CoreAudio Peak Spectrum + Master Volume + Mic Mute (Same-thread COM!)
            new Thread(() => {
                using (var meter = new SpeakerAudioMeter())
                using (var renderVol = new EndpointVolumeMonitor(0, 1))
                using (var micVol = new EndpointVolumeMonitor(1, 2)) {
                    var spec = new KineticSpectrum16();
                    long prevTs = Stopwatch.GetTimestamp();
                    int vTick = 0;
                    while (_running) {
                        long nowTs = Stopwatch.GetTimestamp();
                        float dt = (float)(nowTs - prevTs) / Stopwatch.Frequency; prevTs = nowTs;

                        if (_requestMicToggle) { _requestMicToggle = false; micVol.ToggleMute(); }

                        if (Cfg.EnableCoreAudioEq) {
                            float pk, pL, pR; bool ok = meter.Poll(out pk, out pL, out pR);
                            spec.Update(ok ? pk : 0f, ok ? pL : 0f, ok ? pR : 0f, dt);
                            lock (_stateLock) {
                                State.AudioPeakOk = ok; State.AudioPeak = pk; State.AudioPeakL = pL; State.AudioPeakR = pR;
                                Array.Copy(spec.Bars, State.AudioBands, 16); Array.Copy(spec.PeakCaps, State.AudioPeakCaps, 16);
                            }
                        } else {
                            lock (_stateLock) { State.AudioPeak = 0; Array.Clear(State.AudioBands, 0, 16); Array.Clear(State.AudioPeakCaps, 0, 16); }
                        }

                        if ((vTick++ % 3) == 0) { // ~10Hz volume/mic polling (<75us!)
                            int rv, mv; bool rm, mm;
                            bool rOk = renderVol.Poll(out rv, out rm);
                            bool mOk = micVol.Poll(out mv, out mm);
                            lock (_stateLock) {
                                State.VolumeOk = rOk; if (rOk) { State.VolumePct = rv; State.VolumeMuted = rm; }
                                State.MicAvailable = mOk; if (mOk) State.MicMuted = mm;
                                if (_toastInitDone && Cfg.EnableToasts) {
                                    if (rOk && Cfg.ToastVolume && _prevVol >= 0 && (rv != _prevVol || rm != _prevVolMute)) {
                                        State.ShowToast(rm ? "MUTE" : "VOLUME", rm ? "0%" : rv + "%", rm ? Color.OrangeRed : Color.Cyan, rm ? 0 : rv, Cfg.ToastDurationMs, Cfg.ToastBottomDock);
                                        _wakeRender.Set();
                                    } else if (mOk && Cfg.ToastMicMute && mm != _prevMicMute) {
                                        State.ShowToast("MIC", mm ? "MUTED" : "● LIVE", mm ? Color.LimeGreen : Color.OrangeRed, -1, Cfg.ToastDurationMs, Cfg.ToastBottomDock);
                                        _wakeRender.Set();
                                    }
                                }
                                if (rOk) { _prevVol = rv; _prevVolMute = rm; }
                                if (mOk) _prevMicMute = mm;
                            }
                        }
                        Thread.Sleep(Cfg.EnableCoreAudioEq ? 33 : 120);
                    }
                }
            }) { IsBackground = true }.Start();

            // Thread 3: Live Canvas Renderer + Game Profiles + Instant Connect Clock-Sync + v13/v12 RLE16 Turbo Streamer!
            _renderThread = new Thread(() => {
                int tick = 0;
                bool wasConnected = false;
                bool wasUsbConnected = (X68Hid.IsConnected && !X68Hid.IsWireless24G);
                uint lastStreamedFwCrc = X68Ota.LastKnownCrc;

                while (_running) {
                    int cu = CpuSensor.ReadUsage();
                    double ghz = CpuSensor.ReadCpuFreqGhz();
                    string gModel, gSrc; int gt, gu, gw; bool gTok, gPok; double vramU, vramT;
                    bool gok = CpuSensor.ReadUniversalGpu(out gModel, out gSrc, out gt, out gTok, out gu, out gw, out gPok, out vramU, out vramT);
                    double ramU, ramT; int ramP; CpuSensor.ReadRam(out ramU, out ramT, out ramP);
                    string drv; int diskP; double diskFree; CpuSensor.ReadSystemDrive(out drv, out diskP, out diskFree);
                    double netD, netU; ExtraSensors.ReadNetwork(out netD, out netU);
                    bool hasBat, onAc, batChg; int batPct, batRem; ExtraSensors.ReadBattery(out hasBat, out onAc, out batChg, out batPct, out batRem);

                    bool mPlay; string mArt, mTit, mApp, mTime; int mProg; Bitmap mBmp; Color mDom;
                    ExtraSensors.ReadMedia(Cfg.FetchMediaArt, out mPlay, out mArt, out mTit, out mApp, out mProg, out mTime, out mBmp, out mDom);
                    if (!_running) break;

                    // Active foreground process name (for live screens, every 1.5s)
                    DateTime now = DateTime.Now;
                    if ((now - _lastProcScan).TotalSeconds >= 1.5) {
                        _lastProcScan = now;
                        string fg = ExtraSensors.GetForegroundProcessName();
                        lock (_stateLock) State.ActiveProcessName = fg;
                    }

                    int effectiveMode, brightnessPct, refreshPreset;
                    lock (_stateLock) {
                        if (!_running) break;
                        State.CpuModel = CpuSensor.ShortCpuName; State.GpuModel = gModel; State.GpuSource = gSrc;
                        State.CpuTemp = CpuSensor.CachedTemp; State.CpuUsage = cu; State.CpuFreqGhz = ghz;
                        State.CpuSource = CpuSensor.TempSource; State.NeedsAdminForTemp = CpuSensor.NeedsAdminForTemp;
                        State.GpuTemp = gt; State.GpuTempOk = gTok; State.GpuUsage = gu; State.GpuPowerW = gw; State.GpuPowerOk = gPok;
                        State.GpuVramUsedGb = vramU; State.GpuVramTotalGb = vramT; State.GpuOk = gok;
                        State.Fan1Rpm = CpuSensor.CachedFan1; State.Fan2Rpm = CpuSensor.CachedFan2;
                        State.ThermalMode = CpuSensor.CachedThermalMode;
                        State.RamUsedGb = ramU; State.RamTotalGb = ramT; State.RamPct = ramP;
                        State.SystemDriveLetter = drv; State.DiskUsedPct = diskP; State.DiskFreeGb = diskFree;
                        State.NetDownMBps = netD; State.NetUpMBps = netU; State.PingMs = ExtraSensors.CachedPing;
                        State.Uptime = CpuSensor.ReadUptime();
                        State.HasBattery = hasBat; State.OnAcPower = onAc; State.BatteryCharging = batChg; State.BatteryPct = batPct; State.BatteryMinutesLeft = batRem;
                        State.KbBatteryPct = X68Hid.KbBatteryPct; State.KbChargeState = X68Hid.KbChargeState;
                        State.IsConnected = X68Hid.IsConnected; State.IsWireless24G = X68Hid.IsWireless24G;

                        // Weather
                        State.WeatherCity = Cfg.WeatherCity; State.WeatherTempC = ExtraSensors.CachedWeatherTemp;
                        State.WeatherFeelsLikeC = ExtraSensors.CachedWeatherFeelsLike; State.WeatherHumidityPct = ExtraSensors.CachedWeatherHumidity;
                        State.WeatherWindKmh = ExtraSensors.CachedWeatherWind; State.WeatherWindDeg = ExtraSensors.CachedWeatherWindDeg;
                        State.WeatherPressureHpa = ExtraSensors.CachedWeatherPressure; State.WeatherCloudPct = ExtraSensors.CachedWeatherCloud;
                        State.WeatherPrecipProb = ExtraSensors.CachedWeatherPrecipProb; State.WeatherCode = ExtraSensors.CachedWeatherCode;
                        State.WeatherDesc = ExtraSensors.CachedWeatherDesc; State.Sunrise = ExtraSensors.CachedSunrise; State.Sunset = ExtraSensors.CachedSunset;
                        State.WeatherLoaded = ExtraSensors.WeatherLoaded;
                        Array.Copy(ExtraSensors.CachedForecastMin, State.ForecastMinC, 3);
                        Array.Copy(ExtraSensors.CachedForecastMax, State.ForecastMaxC, 3);
                        Array.Copy(ExtraSensors.CachedForecastCode, State.ForecastCode, 3);
                        Array.Copy(ExtraSensors.CachedHourlyTemp, State.HourlyTempC, 12);

                        // Media
                        State.MediaPlaying = mPlay; State.MediaArtist = mArt; State.MediaTitle = mTit;
                        State.MediaApp = mApp; State.MediaProgressPct = mProg; State.MediaTimeStr = mTime;
                        State.MediaArt = mBmp; State.MediaDominantColor = mDom;
                        State.FrameCount++;

                        // Rolling histories
                        Array.Copy(State.CpuHist, 1, State.CpuHist, 0, 39); State.CpuHist[39] = cu;
                        Array.Copy(State.GpuHist, 1, State.GpuHist, 0, 39); State.GpuHist[39] = gok ? gu : 0;
                        Array.Copy(State.PingHist, 1, State.PingHist, 0, 39); State.PingHist[39] = Math.Max(0, ExtraSensors.CachedPing);
                        Array.Copy(State.WpmHist, 1, State.WpmHist, 0, 39); State.WpmHist[39] = State.Wpm;

                        // Thermal / Power Toasts
                        if (_toastInitDone && Cfg.EnableToasts) {
                            if (!string.IsNullOrEmpty(_prevThermal) && State.ThermalMode != _prevThermal && State.ThermalMode != "--")
                                State.ShowToast("TERMAL MOD", State.ThermalMode.ToUpper(), Color.Cyan, -1, Cfg.ToastDurationMs, Cfg.ToastBottomDock);
                            if (Cfg.ToastPowerBattery && hasBat) {
                                if (onAc != _prevOnAc) State.ShowToast("GÜÇ KAYNAĞI", onAc ? "⚡ ŞARJ BAĞLANDI" : "PİL MODU (%" + batPct + ")", onAc ? Color.LimeGreen : Color.Orange, batPct, Cfg.ToastDurationMs, Cfg.ToastBottomDock);
                                else if (!onAc && batPct <= 20 && !_prevLowBat) State.ShowToast("DÜŞÜK BATARYA!", "%" + batPct + " KALDI", Color.OrangeRed, batPct, Cfg.ToastDurationMs, Cfg.ToastBottomDock);
                            }
                        }
                        _prevThermal = State.ThermalMode; _prevOnAc = onAc; _prevLowBat = (hasBat && !onAc && batPct <= 20);
                        if (tick >= 2) _toastInitDone = true;

                        // Pomodoro & Stopwatch
                        if (State.PomoRunning) {
                            double dt = (now - _pomoLastTick).TotalSeconds;
                            if (dt >= 1.0) {
                                State.PomoSecLeft = Math.Max(0, State.PomoSecLeft - (int)dt); _pomoLastTick = now;
                                if (State.PomoSecLeft == 0) {
                                    bool wasBreak = State.PomoIsBreak;
                                    if (!wasBreak) {
                                        State.PomoCompletedCount++;
                                        string today = DateTime.Now.ToString("yyyy-MM-dd");
                                        if (Cfg.PomodoroTodayDate != today) { Cfg.PomodoroTodayDate = today; Cfg.PomodoroTodayDone = 0; }
                                        Cfg.PomodoroTodayDone++;
                                        Cfg.Save();
                                        State.PomoIsBreak = true;
                                        State.PomoIsLongBreak = (State.PomoCompletedCount % 4 == 0);
                                    } else {
                                        State.PomoIsBreak = false;
                                        State.PomoIsLongBreak = false;
                                    }
                                    int mins = State.PomoIsBreak
                                        ? (State.PomoIsLongBreak ? Cfg.PomodoroLongBreakMinutes : Cfg.PomodoroBreakMinutes)
                                        : Cfg.PomodoroMinutes;
                                    State.PomoTotalSec = mins * 60;
                                    State.PomoSecLeft = State.PomoTotalSec;
                                    if (!Cfg.PomodoroAutoStartNext) State.PomoRunning = false;
                                    if (Cfg.PomodoroSound) PlayPomoChime();
                                    if (Cfg.EnableToasts) {
                                        string ttl = State.PomoIsBreak ? (State.PomoIsLongBreak ? "UZUN MOLA!" : "MOLA ZAMANI!") : "ODAK ZAMANI!";
                                        Color col = State.PomoIsBreak ? (State.PomoIsLongBreak ? Color.DeepSkyBlue : Color.LimeGreen) : Color.Coral;
                                        State.ShowToast("POMODORO", ttl + " (" + mins + " dk)", col, -1, 4000, Cfg.ToastBottomDock);
                                    }
                                    _forceFullFrame = true;
                                }
                                if (Cfg.EyeBreakReminder && (now - _lastEyeBreakToast).TotalMinutes >= 20) {
                                    _lastEyeBreakToast = now;
                                    if (Cfg.EnableToasts) State.ShowToast("GÖZ MOLASI", "20-20-20: 20 sn uzağa bak!", Color.Cyan, -1, 3800, Cfg.ToastBottomDock);
                                    if (Cfg.PomodoroSound) PlayPomoChime();
                                }
                            }
                        } else { _pomoLastTick = now; _lastEyeBreakToast = now; }
                        if (State.SwRunning) State.SwElapsedSec += (now - _swLastTick).TotalSeconds;
                        _swLastTick = now;

                        // Slideshow (paused when Auto-Media is active)
                        if (Cfg.SlideshowEnabled && !(Cfg.AutoSpotify && mPlay) && !LiveRenderers.IsNativeMode(Cfg.ActiveMode) && Cfg.Favorites.Count > 1) {
                            if ((now - _lastSlideSwitch).TotalSeconds >= Cfg.SlideshowSeconds) {
                                _lastSlideSwitch = now;
                                int ci = Cfg.Favorites.IndexOf(Cfg.ActiveMode);
                                Cfg.ActiveMode = Cfg.Favorites[(ci + 1) % Cfg.Favorites.Count];
                                _forceFullFrame = true;
                            }
                        }

                        // Priority: Auto-Media > User Active Screen
                        if (LiveRenderers.IsNativeMode(Cfg.ActiveMode)) { effectiveMode = Cfg.ActiveMode; ActiveOverrideBanner = ""; }
                        else if (Cfg.AutoSpotify && mPlay) { effectiveMode = Cfg.SpotifyMode; ActiveOverrideBanner = "♫ " + mApp + " → " + LiveRenderers.FindById(effectiveMode).Code; }
                        else { effectiveMode = Cfg.ActiveMode; ActiveOverrideBanner = ""; }

                        brightnessPct = State.IdleDimActive ? Math.Min(25, Cfg.BrightnessPct) : Cfg.BrightnessPct;
                        State.ShowStatusBar = Cfg.ShowStatusBar;
                        State.StatusBarTop = Cfg.StatusBarTop;
                        State.TftBackdropMode = Cfg.TftBackdropMode;
                        refreshPreset = Cfg.RefreshPreset;
                    }

                    // Non-blocking reconnect orchestration (fixes power-cycle screen glitch & slow startup!)
                    bool nowConn = X68Hid.IsConnected;
                    bool nowUsbConn = (nowConn && !X68Hid.IsWireless24G);
                    if (nowConn && !wasConnected && !X68Hid.OtaPaused) {
                        _prevRgb565 = null;
                        _forceFullFrame = true;
                        _confirmFullFrameAtUtc = DateTime.UtcNow.AddMilliseconds(1400);
                        // Run CRC/Clock/Battery probe asynchronously AFTER first live full frame settles!
                        bool syncClk = Cfg.AutoClockSync;
                        bool probeUsb = nowUsbConn && !wasUsbConnected;
                        ThreadPool.QueueUserWorkItem(_ => {
                            Thread.Sleep(900);
                            if (!_running || X68Ota.IsFlashing) return;
                            if (probeUsb) {
                                uint probed = X68Ota.QueryInstalledCrc();
                                if (probed != 0) RecordDetectedFwCrc(probed);
                            }
                            if (syncClk && X68Hid.SyncClock()) _lastClockSync = DateTime.Now;
                            int kbP, kbC; X68Hid.ReadKeyboardBattery(out kbP, out kbC);
                            _lastBattPoll = DateTime.Now;
                        });
                    }
                    wasConnected = nowConn; wasUsbConnected = nowUsbConn;

                    // Poll real keyboard battery (cmd 0x1A) every 60s
                    if (nowConn && !X68Hid.OtaPaused && (DateTime.Now - _lastBattPoll).TotalSeconds >= 60) {
                        _lastBattPoll = DateTime.Now;
                        ThreadPool.QueueUserWorkItem(_ => { int kbP, kbC; X68Hid.ReadKeyboardBattery(out kbP, out kbC); });
                    }

                    // Poll real hardware WinLock (P[21]) & OS Mode (P[27]) FAST (0.45s USB / 2.2s 2.4G) so Fn+Win / Fn+A / Fn+S appear instantaneously!
                    double hwPollSec = X68Hid.IsWireless24G ? 1.8 : (Cfg.LiveRgbMode > 0 ? 0.25 : 0.45);
                    if (nowConn && !X68Hid.OtaPaused && (DateTime.Now - _lastHwFlagPoll).TotalSeconds >= hwPollSec) {
                        _lastHwFlagPoll = DateTime.Now;
                        ThreadPool.QueueUserWorkItem(_ => PollHwFlagsNow());
                    }

                    uint fwCrc = X68Ota.LastKnownCrc;
                    if (fwCrc != lastStreamedFwCrc) { _prevRgb565 = null; _forceFullFrame = true; lastStreamedFwCrc = fwCrc; }
                    bool useRle16 = Cfg.EnableRle16Turbo && X68Ota.SupportsRle16(fwCrc);

                    if (!_running) break;
                    if (!X68Hid.OtaPaused) {
                        if (LiveRenderers.IsNativeMode(effectiveMode)) {
                            if (_lastStreamedMode != effectiveMode) { X68Hid.ExitLiveCanvas(); _prevRgb565 = null; _lastStreamedMode = effectiveMode; }
                            lock (_bmpLock) { lock (_stateLock) LiveRenderers.Render(effectiveMode, State, _renderBmp); using (var g = Graphics.FromImage(_previewBmp)) g.DrawImageUnscaled(_renderBmp, 0, 0); }
                            if (X68Ota.IsLegacyTelemetryFw(fwCrc)) X68Hid.SendLegacyTelemetry(CpuSensor.CachedTemp, cu, gt, gu);
                        } else {
                            if (_lastStreamedMode != effectiveMode) { _forceFullFrame = true; _lastStreamedMode = effectiveMode; }
                            if (_confirmFullFrameAtUtc != DateTime.MinValue && DateTime.UtcNow >= _confirmFullFrameAtUtc) {
                                _confirmFullFrameAtUtc = DateTime.MinValue;
                                _forceFullFrame = true;
                            }
                            byte[] rgb565;
                            lock (_bmpLock) {
                                lock (_stateLock) { if (!_running) break; LiveRenderers.Render(effectiveMode, State, _renderBmp); }
                                rgb565 = LiveRenderers.BitmapToRgb565Be(_renderBmp, brightnessPct);
                                using (var g = Graphics.FromImage(_previewBmp)) g.DrawImageUnscaled(_renderBmp, 0, 0);
                            }
                            if (!_running) break;
                            if (X68Ota.IsLegacyTelemetryFw(fwCrc)) {
                                X68Hid.SendLegacyTelemetry(CpuSensor.CachedTemp, cu, gt, gu);
                            } else {
                                bool force = _forceFullFrame || (tick % 45 == 0);
                                StreamStats st;
                                bool ok = X68Hid.SendLiveFrame(rgb565, ref _prevRgb565, force, useRle16, out st);
                                if (ok) {
                                    _forceFullFrame = false; // ONLY clear after confirmed ACK!
                                    long nowTs = Stopwatch.GetTimestamp();
                                    if (_lastFrameTs > 0) {
                                        double dt = (double)(nowTs - _lastFrameTs) / Stopwatch.Frequency;
                                        if (dt > 0.01 && dt < 5.0) { double fps = 1.0 / dt; _smoothedFps = _smoothedFps <= 0.05 ? fps : (_smoothedFps * 0.72 + fps * 0.28); }
                                    }
                                    _lastFrameTs = nowTs; st.Fps = _smoothedFps; lock (_statsLock) { _lastStats = st; }
                                    if (Cfg.AutoClockSync && (DateTime.Now - _lastClockSync).TotalMinutes >= 15) {
                                        if (X68Hid.SyncClock()) _lastClockSync = DateTime.Now;
                                    }
                                } else {
                                    _forceFullFrame = true;
                                }
                            }
                        }
                    } else _prevRgb565 = null;

                    tick++;
                    bool fastAnim = LiveRenderers.IsFastAnimMode(effectiveMode);
                    int sleepMs = !X68Hid.IsConnected ? 350 : (useRle16
                        ? (X68Hid.IsWireless24G
                            ? (refreshPreset == 0 ? (fastAnim ? 400 : 1000) : refreshPreset == 2 ? (fastAnim ? 130 : 380) : (fastAnim ? 220 : 600))
                            : (refreshPreset == 0 ? (fastAnim ? 200 : 750)  : refreshPreset == 2 ? (fastAnim ? 45 : 220)  : (fastAnim ? 100 : 440)))
                        : (refreshPreset == 0 ? (fastAnim ? 700 : 1200) : refreshPreset == 2 ? (fastAnim ? 280 : 550) : (fastAnim ? 420 : 850)));
                    _wakeRender.WaitOne(sleepMs);
                }
            }) { IsBackground = true, Priority = ThreadPriority.Highest };
            _renderThread.Start();

            // Thread 4: Live Software RGB RAM Streamer (30 [YENİ] full-brightness modes • cmd 0x12 • 0 flash wear!)
            new Thread(() => {
                uint[] buf = new uint[68];
                uint[] zeroBuf = new uint[68];
                float[] bands = new float[16];
                double phase = 0;
                bool clearedWhileOff = false;
                while (_running) {
                    int mode = Cfg.LiveRgbMode;
                    if (mode <= 0 || X68Hid.OtaPaused || !X68Hid.IsConnected) {
                        clearedWhileOff = false;
                        if (_wasLiveRgbActive && !X68Hid.OtaPaused && X68Hid.IsConnected) {
                            _wasLiveRgbActive = false;
                            X68Hid.ExitPerKeyLiveRam();
                        }
                        Thread.Sleep(180);
                        continue;
                    }
                    if (_liveRgbForceOff || Cfg.LiveRgbBrightnessPct <= 0) {
                        if (!clearedWhileOff && !X68Hid.OtaPaused && X68Hid.IsConnected) {
                            clearedWhileOff = true;
                            try {
                                X68Hid.StreamPerKeyRgbLiveRam(zeroBuf);
                                Thread.Sleep(25);
                                X68Hid.ExitPerKeyLiveRam();
                                lock (LiveRgbLock) { Array.Clear(LiveRgbFrame68, 0, 68); }
                            } catch { }
                        }
                        Thread.Sleep(120);
                        continue;
                    }
                    clearedWhileOff = false;
                    _wasLiveRgbActive = true;
                    bool wl, caps; int cpuT, wpm;
                    lock (_stateLock) {
                        wl = State.WinLockOn; caps = State.CapsLockOn; cpuT = State.CpuTemp; wpm = State.Wpm;
                        Array.Copy(State.AudioBands, bands, 16);
                    }
                    double br = Math.Max(0.25, Cfg.LiveRgbBrightnessPct / 100.0);
                    LiveRgbEngine.RenderFrame(mode, phase, br, Cfg.LiveRgbStatusOverlay, wl, caps, cpuT, wpm, bands, buf);
                    lock (LiveRgbLock) { Array.Copy(buf, LiveRgbFrame68, 68); }
                    X68Hid.StreamPerKeyRgbLiveRam(buf);
                    bool w24 = X68Hid.IsWireless24G;
                    double spdFactor = 0.55 + (Cfg.LiveRgbSpeed - 1) * 0.35; // 0.55x .. 1.95x
                    phase += (w24 ? 0.14 : 0.08) * spdFactor;
                    Thread.Sleep(w24 ? 130 : 65);
                }
            }) { IsBackground = true }.Start();

            _uiTimer = new System.Windows.Forms.Timer { Interval = 220 };
            _uiTimer.Tick += (s, e) => RefreshUi();
            _uiTimer.Start();
            RefreshUi();
            if (!startTray) ShowForm();
        }

        public void RecordDetectedFwCrc(uint crc) {
            if (crc != 0 && Cfg.LastDetectedFwCrc != crc) { Cfg.LastDetectedFwCrc = crc; Cfg.Save(); }
        }

        public void TriggerTestToast() {
            lock (_stateLock) State.ShowToast(AppMeta.FullTitle.ToUpperInvariant(), "CANLI TFT TOAST TEST!", Color.Cyan, 78, Cfg.ToastDurationMs, Cfg.ToastBottomDock);
            _forceFullFrame = true; _wakeRender.Set();
        }
        public void RequestMicMuteToggle() { _requestMicToggle = true; }

        void RebuildTrayQuickScreens() {
            // Rebuild Pomodoro Quick Submenu
            bool pRun, pBrk, pLong; int pLeft, pCnt;
            lock (_stateLock) { pRun = State.PomoRunning; pBrk = State.PomoIsBreak; pLong = State.PomoIsLongBreak; pLeft = State.PomoSecLeft; pCnt = State.PomoCompletedCount; }
            string pTime = string.Format("{0:D2}:{1:D2}", pLeft / 60, pLeft % 60);
            string pPhase = pBrk ? (pLong ? "Uzun Mola" : "Mola") : "Odak";
            _miPomoMenu.Text = pRun ? string.Format("🍅 Pomodoro  ({0} • {1})", pTime, pPhase) : string.Format("🍅 Pomodoro  ({0} • Hazır)", pTime);
            _miPomoMenu.DropDownItems.Clear();
            _miPomoMenu.DropDownItems.Add(new ToolStripMenuItem(pRun ? "⏸ Duraklat  (Ctrl+Alt+P)" : "▶ Başlat  (Ctrl+Alt+P)", null, (s, e) => PomoToggle()));
            _miPomoMenu.DropDownItems.Add(new ToolStripMenuItem("🚀 Başlat + P01 Ekranını Aç", null, (s, e) => PomoStartWithScreen()));
            _miPomoMenu.DropDownItems.Add(new ToolStripMenuItem(Cfg.ActiveMode == 70 ? "↩ Önceki Ekrana Dön  (Ctrl+Alt+Shift+P)" : "📺 P01 Ekranına Geç  (Ctrl+Alt+Shift+P)", null, (s, e) => PomoJumpToScreen()) { Checked = (Cfg.ActiveMode == 70) });
            _miPomoMenu.DropDownItems.Add(new ToolStripSeparator());
            _miPomoMenu.DropDownItems.Add(new ToolStripMenuItem("⏭ Sonraki Faza Atla  (Ctrl+Alt+Shift+S)", null, (s, e) => PomoSkip()));
            _miPomoMenu.DropDownItems.Add(new ToolStripMenuItem("➕ +5 Dk Ekle  (Ctrl+Alt+Shift+A)", null, (s, e) => PomoAddMinutes(5)));
            _miPomoMenu.DropDownItems.Add(new ToolStripMenuItem("↺ Sıfırla  (Ctrl+Alt+Shift+R)", null, (s, e) => PomoReset()));
            _miPomoMenu.DropDownItems.Add(new ToolStripSeparator());
            _miPomoMenu.DropDownItems.Add(new ToolStripMenuItem("⚡ 15 / 3 dk (Hızlı)", null, (s, e) => PomoApplyPreset(15, 3, 10)) { Checked = (Cfg.PomodoroMinutes == 15 && Cfg.PomodoroBreakMinutes == 3) });
            _miPomoMenu.DropDownItems.Add(new ToolStripMenuItem("🍅 25 / 5 dk (Klasik)", null, (s, e) => PomoApplyPreset(25, 5, 15)) { Checked = (Cfg.PomodoroMinutes == 25 && Cfg.PomodoroBreakMinutes == 5) });
            _miPomoMenu.DropDownItems.Add(new ToolStripMenuItem("🧠 50 / 10 dk (Derin Odak)", null, (s, e) => PomoApplyPreset(50, 10, 20)) { Checked = (Cfg.PomodoroMinutes == 50 && Cfg.PomodoroBreakMinutes == 10) });
            _miPomoMenu.DropDownItems.Add(new ToolStripSeparator());
            _miPomoMenu.DropDownItems.Add(new ToolStripMenuItem("Tamamlanan Tur: " + pCnt) { Enabled = false });

            _miQuickScreens.DropDownItems.Clear();
            _miSlide.Checked = Cfg.SlideshowEnabled;
            lock (_stateLock) _miBlank.Checked = State.ScreenBlanked;
            foreach (int id in Cfg.Favorites) {
                var sd = LiveRenderers.FindById(id);
                _miQuickScreens.DropDownItems.Add(new ToolStripMenuItem("★ " + sd.DisplayName, null, (s, e) => SelectScreen(id)) { Checked = (Cfg.ActiveMode == id) });
            }
            _miQuickScreens.DropDownItems.Add(new ToolStripSeparator());
            _miQuickScreens.DropDownItems.Add(new ToolStripMenuItem("E10 • Yerleşik OSD (Native)", null, (s, e) => SelectScreen(99)) { Checked = (Cfg.ActiveMode == 99) });
        }

        public bool IsLiveRgbForcedOff { get { return _liveRgbForceOff; } }
        public void ClearLiveRgbForceOff() { _liveRgbForceOff = false; }
        public void ToggleLiveRgbPower() {
            _liveRgbForceOff = !_liveRgbForceOff;
            if (_liveRgbForceOff && X68Hid.IsConnected && !X68Hid.OtaPaused) {
                ThreadPool.QueueUserWorkItem(_ => {
                    try { X68Hid.StreamPerKeyRgbLiveRam(new uint[68]); Thread.Sleep(25); X68Hid.ExitPerKeyLiveRam(); } catch { }
                });
                lock (LiveRgbLock) Array.Clear(LiveRgbFrame68, 0, 68);
                lock (_stateLock) if (Cfg.EnableToasts) State.ShowToast("RGB IŞIKLAR", "KAPALI", Color.Gray, 0, 1800, Cfg.ToastBottomDock);
            } else {
                lock (_stateLock) if (Cfg.EnableToasts) State.ShowToast("RGB IŞIKLAR", "AÇIK", Color.LimeGreen, Cfg.LiveRgbBrightnessPct, 1800, Cfg.ToastBottomDock);
            }
        }

        public void PollHwFlagsNow() {
            if (X68Hid.OtaPaused || !X68Hid.IsConnected) return;
            if (Interlocked.CompareExchange(ref _hwFlagPollBusy, 1, 0) != 0) return;
            try {
                byte[] p = X68Hid.ReadParams64();
                if (p != null) {
                    byte[] prev;
                    lock (_stateLock) {
                        prev = _lastHwParams;
                        _lastHwParams = (byte[])p.Clone();
                    }
                    bool flagsChanged = (prev == null || prev[19] != p[19] || prev[20] != p[20] || prev[21] != p[21] || prev[27] != p[27] || prev[44] != p[44]);
                    bool rgbChanged   = (prev == null || prev[1] != p[1] || prev[2] != p[2] || prev[3] != p[3] || prev[4] != p[4] || prev[5] != p[5] || prev[6] != p[6] || prev[7] != p[7] || prev[8] != p[8]);
                    UpdateHwFlags(p[21] != 0, p[27] != 0);

                    // Intercept physical Fn RGB keys when Live Hub RGB is active (0 firmware patching risk!):
                    // Fn+Del (mode->0), Fn+Ins (mode cycle), Fn+Up/Down (brightness 0..4), Fn+Left/Right (speed 0..4)
                    int hwM = p[1], hwB = Math.Min(4, (int)p[2]), hwS = Math.Min(4, (int)p[3]);
                    bool liveUiDirty = false;
                    if (_hwRgbInitDone && Cfg.LiveRgbMode > 0) {
                        if (hwM != _prevHwRgbMode) {
                            if (hwM == 0) {
                                _liveRgbForceOff = true;
                                try { X68Hid.StreamPerKeyRgbLiveRam(new uint[68]); Thread.Sleep(25); X68Hid.ExitPerKeyLiveRam(); lock (LiveRgbLock) Array.Clear(LiveRgbFrame68, 0, 68); } catch { }
                                lock (_stateLock) if (Cfg.EnableToasts) State.ShowToast("RGB IŞIKLAR", "KAPALI (Fn+Del)", Color.Gray, 0, 2200, Cfg.ToastBottomDock);
                            } else if (_prevHwRgbMode == 0) {
                                _liveRgbForceOff = false;
                                lock (_stateLock) if (Cfg.EnableToasts) State.ShowToast("RGB IŞIKLAR", "AÇIK (Fn+Del)", Color.LimeGreen, Cfg.LiveRgbBrightnessPct, 2200, Cfg.ToastBottomDock);
                            } else {
                                // Fn+Ins -> cycle OUR 50 Live Hub RGB modes!
                                _liveRgbForceOff = false;
                                int maxMode = LiveRgbEngine.ModeNames.Length - 1;
                                Cfg.LiveRgbMode = (Cfg.LiveRgbMode >= maxMode) ? 1 : (Cfg.LiveRgbMode + 1);
                                Cfg.Save();
                                string mName = LiveRgbEngine.ModeNames[Cfg.LiveRgbMode];
                                lock (_stateLock) if (Cfg.EnableToasts) State.ShowToast("CANLI RGB (Fn+Ins)", mName.Length > 22 ? mName.Substring(0, 22) : mName, Color.Cyan, -1, 2400, Cfg.ToastBottomDock);
                                liveUiDirty = true;
                            }
                        }
                        if (hwB != _prevHwRgbBright) {
                            if (hwB == 0) {
                                _liveRgbForceOff = true;
                                lock (_stateLock) if (Cfg.EnableToasts) State.ShowToast("RGB PARLAKLIK", "KAPALI (%0)", Color.Gray, 0, 2000, Cfg.ToastBottomDock);
                            } else {
                                _liveRgbForceOff = false;
                                Cfg.LiveRgbBrightnessPct = hwB * 25;
                                Cfg.Save();
                                lock (_stateLock) if (Cfg.EnableToasts) State.ShowToast("RGB PARLAKLIK", "%" + Cfg.LiveRgbBrightnessPct, Color.Gold, Cfg.LiveRgbBrightnessPct, 2000, Cfg.ToastBottomDock);
                            }
                            liveUiDirty = true;
                        }
                        if (hwS != _prevHwRgbSpeed) {
                            Cfg.LiveRgbSpeed = Math.Max(1, Math.Min(5, 5 - hwS));
                            Cfg.Save();
                            lock (_stateLock) if (Cfg.EnableToasts) State.ShowToast("RGB HIZ", Cfg.LiveRgbSpeed + " / 5", Color.Cyan, Cfg.LiveRgbSpeed * 20, 2000, Cfg.ToastBottomDock);
                            liveUiDirty = true;
                        }
                    }
                    _prevHwRgbMode = hwM; _prevHwRgbBright = hwB; _prevHwRgbSpeed = hwS; _hwRgbInitDone = true;

                    if (_form != null && _form.IsHandleCreated && !_form.IsDisposed && (flagsChanged || rgbChanged || liveUiDirty)) {
                        bool dirtyCopy = liveUiDirty;
                        bool fc = flagsChanged, rc = rgbChanged;
                        _form.BeginInvoke((Action)(() => {
                            if (fc || rc) _form.SyncHwParamsToUi(p, fc, rc);
                            if (dirtyCopy) _form.SyncLiveRgbControlsFromCfg();
                        }));
                    }
                }
            } finally {
                Interlocked.Exchange(ref _hwFlagPollBusy, 0);
            }
        }

        public void UpdateHwFlags(bool winLock, bool macMode) {
            bool changedLock = _hwFlagsInitDone && (winLock != _prevHwWinLock);
            bool changedOs = _hwFlagsInitDone && (macMode != _prevHwMacMode);
            _prevHwWinLock = winLock;
            _prevHwMacMode = macMode;
            _hwFlagsInitDone = true;
            lock (_stateLock) {
                State.WinLockOn = winLock;
                State.MacModeOn = macMode;
                if (Cfg.EnableToasts && Cfg.ToastHwModes) {
                    if (changedLock) State.ShowToast("WIN KEY", winLock ? "KİLİTLİ (OFF)" : "AÇIK (ON)", winLock ? Color.OrangeRed : Color.LimeGreen, -1, Cfg.ToastDurationMs, Cfg.ToastBottomDock);
                    else if (changedOs) State.ShowToast("OS MODU", macMode ? "macOS" : "WINDOWS", macMode ? Color.Plum : Color.Cyan, -1, Cfg.ToastDurationMs, Cfg.ToastBottomDock);
                }
            }
            if (changedLock || changedOs) { _forceFullFrame = true; _wakeRender.Set(); }
        }

        public void ToggleHwWinLock() {
            ThreadPool.QueueUserWorkItem(_ => {
                byte[] p = X68Hid.ReadParams64();
                if (p == null) return;
                bool next = (p[21] == 0);
                p[21] = (byte)(next ? 0xFF : 0x00);
                p[33] = 0;
                if (X68Hid.WriteParams64(p)) {
                    lock (_stateLock) _lastHwParams = (byte[])p.Clone();
                    UpdateHwFlags(next, p[27] != 0);
                    if (_form != null && _form.IsHandleCreated && !_form.IsDisposed)
                        _form.BeginInvoke((Action)(() => _form.SyncHwParamsToUi(p)));
                }
            });
        }

        public void ToggleHwOsMode() {
            ThreadPool.QueueUserWorkItem(_ => {
                byte[] p = X68Hid.ReadParams64();
                if (p == null) return;
                bool nextMac = (p[27] == 0);
                p[27] = (byte)(nextMac ? 0xFF : 0x00);
                p[33] = 0;
                if (X68Hid.WriteParams64(p)) {
                    lock (_stateLock) _lastHwParams = (byte[])p.Clone();
                    UpdateHwFlags(p[21] != 0, nextMac);
                    if (_form != null && _form.IsHandleCreated && !_form.IsDisposed)
                        _form.BeginInvoke((Action)(() => _form.SyncHwParamsToUi(p)));
                }
            });
        }

        public void SelectScreen(int id) {
            Cfg.ActiveMode = LiveRenderers.FindById(id).Id; Cfg.Save();
            _lastSlideSwitch = DateTime.Now; _forceFullFrame = true; _wakeRender.Set();
            if (_form != null && _form.IsHandleCreated) _form.BeginInvoke((Action)(() => _form.SyncSelectedScreen()));
        }
        public void StepFavoriteScreen(int delta) {
            if (Cfg.Favorites.Count == 0) return;
            int idx = Cfg.Favorites.IndexOf(Cfg.ActiveMode);
            SelectScreen(Cfg.Favorites[(idx < 0) ? 0 : (idx + delta + Cfg.Favorites.Count) % Cfg.Favorites.Count]);
        }
        public void StepAllScreens(int delta) {
            var arr = LiveRenderers.Screens;
            int idx = 0;
            for (int i = 0; i < arr.Length; i++) if (arr[i].Id == Cfg.ActiveMode) { idx = i; break; }
            SelectScreen(arr[(idx + delta + arr.Length) % arr.Length].Id);
        }
        public void ToggleBlank() { lock (_stateLock) State.ScreenBlanked = !State.ScreenBlanked; _forceFullFrame = true; _wakeRender.Set(); }
        public void ToggleNativeOsd() {
            if (Cfg.ActiveMode == 99) {
                int fallback = 0;
                foreach (int f in Cfg.Favorites) if (f != 99) { fallback = f; break; }
                SelectScreen(fallback);
            } else SelectScreen(99);
        }

        public void ApplyConfigToState() {
            CpuSensor.PreferredCpuSourceId = Cfg.CpuTempSourceId;
            CpuSensor.PreferredGpuSourceId = Cfg.GpuSourceId;
            lock (_stateLock) {
                State.WeatherCity = Cfg.WeatherCity; State.StickyNote = Cfg.StickyNote; State.CountdownLabel = Cfg.CountdownLabel;
                DateTime dt;
                State.CountdownTarget = DateTime.TryParseExact(Cfg.CountdownDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt) ? dt : DateTime.Now.AddDays(30);
                State.QuoteText = Cfg.QuoteText;
                if (!State.PomoRunning) { State.PomoTotalSec = Cfg.PomodoroMinutes * 60; State.PomoSecLeft = State.PomoTotalSec; }
            }
            _forceFullFrame = true;
        }
        public void ForceRefreshFrame() { _prevRgb565 = null; _forceFullFrame = true; _wakeRender.Set(); }
        public void CopyPreviewInto(Bitmap dst) {
            if (dst == null) return;
            lock (_bmpLock) { using (var g = Graphics.FromImage(dst)) g.DrawImageUnscaled(_previewBmp, 0, 0); }
        }
        public Bitmap GetPreviewClone() { lock (_bmpLock) return (Bitmap)_previewBmp.Clone(); }
        void PlayPomoChime() {
            ThreadPool.QueueUserWorkItem(_ => {
                try { System.Media.SystemSounds.Asterisk.Play(); } catch { }
            });
        }
        public void PomoToggle() {
            bool run; string sub; Color col;
            lock (_stateLock) {
                State.PomoRunning = !State.PomoRunning;
                _pomoLastTick = DateTime.Now;
                run = State.PomoRunning;
                string ph = State.PomoIsBreak ? (State.PomoIsLongBreak ? "UZUN MOLA" : "MOLA") : "ODAK";
                sub = (run ? "▶ " : "⏸ ") + ph + " • " + string.Format("{0:D2}:{1:D2}", State.PomoSecLeft / 60, State.PomoSecLeft % 60);
                col = run ? (State.PomoIsBreak ? Color.LimeGreen : Color.Coral) : Color.Gold;
                if (Cfg.EnableToasts) State.ShowToast("POMODORO", sub, col, -1, 2400, Cfg.ToastBottomDock);
            }
            _forceFullFrame = true; _wakeRender.Set();
        }
        public void PomoReset() {
            lock (_stateLock) {
                State.PomoRunning = false;
                State.PomoIsBreak = false;
                State.PomoIsLongBreak = false;
                State.PomoTotalSec = Cfg.PomodoroMinutes * 60;
                State.PomoSecLeft = State.PomoTotalSec;
                if (Cfg.EnableToasts) State.ShowToast("POMODORO", "↺ SIFIRLANDI (" + Cfg.PomodoroMinutes + ":00)", Color.Cyan, -1, 2200, Cfg.ToastBottomDock);
            }
            _forceFullFrame = true; _wakeRender.Set();
        }
        public void PomoSkip() {
            lock (_stateLock) {
                if (!State.PomoIsBreak) {
                    State.PomoCompletedCount++;
                    State.PomoIsBreak = true;
                    State.PomoIsLongBreak = (State.PomoCompletedCount % 4 == 0);
                } else {
                    State.PomoIsBreak = false;
                    State.PomoIsLongBreak = false;
                }
                int mins = State.PomoIsBreak
                    ? (State.PomoIsLongBreak ? Cfg.PomodoroLongBreakMinutes : Cfg.PomodoroBreakMinutes)
                    : Cfg.PomodoroMinutes;
                State.PomoTotalSec = mins * 60;
                State.PomoSecLeft = State.PomoTotalSec;
                _pomoLastTick = DateTime.Now;
                string ph = State.PomoIsBreak ? (State.PomoIsLongBreak ? "UZUN MOLA" : "MOLA") : "ODAK";
                if (Cfg.EnableToasts) State.ShowToast("POMODORO", "⏭ " + ph + " (" + mins + " dk)", State.PomoIsBreak ? Color.LimeGreen : Color.Coral, -1, 2400, Cfg.ToastBottomDock);
            }
            _forceFullFrame = true; _wakeRender.Set();
        }
        public void PomoAddMinutes(int mins) {
            lock (_stateLock) {
                int add = mins * 60;
                State.PomoSecLeft = Math.Max(60, Math.Min(180 * 60, State.PomoSecLeft + add));
                if (State.PomoSecLeft > State.PomoTotalSec) State.PomoTotalSec = State.PomoSecLeft;
                if (Cfg.EnableToasts) State.ShowToast("POMODORO", (mins > 0 ? "+" : "") + mins + " DK → " + string.Format("{0:D2}:{1:D2}", State.PomoSecLeft / 60, State.PomoSecLeft % 60), Color.DeepSkyBlue, -1, 2000, Cfg.ToastBottomDock);
            }
            _forceFullFrame = true; _wakeRender.Set();
        }
        public void PomoJumpToScreen() {
            if (Cfg.ActiveMode == 70) {
                SelectScreen(_lastNonPomoScreenId == 70 ? 0 : _lastNonPomoScreenId);
            } else {
                _lastNonPomoScreenId = Cfg.ActiveMode;
                SelectScreen(70);
            }
        }
        public void PomoStartWithScreen() {
            if (Cfg.ActiveMode != 70) { _lastNonPomoScreenId = Cfg.ActiveMode; SelectScreen(70); }
            lock (_stateLock) {
                if (!State.PomoRunning) {
                    State.PomoRunning = true;
                    _pomoLastTick = DateTime.Now;
                    if (Cfg.EnableToasts) State.ShowToast("POMODORO", "🚀 ODAK BAŞLADI • " + string.Format("{0:D2}:{1:D2}", State.PomoSecLeft / 60, State.PomoSecLeft % 60), Color.Coral, -1, 2600, Cfg.ToastBottomDock);
                }
            }
            _forceFullFrame = true; _wakeRender.Set();
        }
        public void PomoApplyPreset(int focusMin, int breakMin, int longBreakMin) {
            Cfg.PomodoroMinutes = focusMin;
            Cfg.PomodoroBreakMinutes = breakMin;
            Cfg.PomodoroLongBreakMinutes = longBreakMin;
            Cfg.Save();
            lock (_stateLock) {
                State.PomoRunning = false;
                State.PomoIsBreak = false;
                State.PomoIsLongBreak = false;
                State.PomoTotalSec = focusMin * 60;
                State.PomoSecLeft = State.PomoTotalSec;
                if (Cfg.EnableToasts) State.ShowToast("POMODORO", string.Format("⚡ {0}/{1} dk (Uzun: {2})", focusMin, breakMin, longBreakMin), Color.Gold, -1, 2400, Cfg.ToastBottomDock);
            }
            _forceFullFrame = true; _wakeRender.Set();
            if (_form != null && _form.IsHandleCreated) _form.BeginInvoke((Action)(() => _form.SyncPomoControlsFromConfig()));
        }
        public void SwToggle() { lock (_stateLock) { State.SwRunning = !State.SwRunning; _swLastTick = DateTime.Now; } }
        public void SwLap() { lock (_stateLock) State.SwLastLap = string.Format("{0:D2}:{1:00.0}", (int)(State.SwElapsedSec / 60), State.SwElapsedSec % 60); }
        public void SwReset() { lock (_stateLock) { State.SwRunning = false; State.SwElapsedSec = 0; State.SwLastLap = "--:--.-"; } }

        void RefreshUi() {
            LiveState snap;
            lock (_stateLock) {
                snap = new LiveState {
                    CpuModel = State.CpuModel, GpuModel = State.GpuModel, CpuTemp = State.CpuTemp, CpuUsage = State.CpuUsage, CpuFreqGhz = State.CpuFreqGhz,
                    CpuSource = State.CpuSource, GpuSource = State.GpuSource, NeedsAdminForTemp = State.NeedsAdminForTemp,
                    GpuTemp = State.GpuTemp, GpuTempOk = State.GpuTempOk, GpuUsage = State.GpuUsage, GpuPowerW = State.GpuPowerW, GpuPowerOk = State.GpuPowerOk,
                    GpuVramUsedGb = State.GpuVramUsedGb, GpuVramTotalGb = State.GpuVramTotalGb, GpuOk = State.GpuOk,
                    Fan1Rpm = State.Fan1Rpm, Fan2Rpm = State.Fan2Rpm, ThermalMode = State.ThermalMode,
                    RamPct = State.RamPct, RamUsedGb = State.RamUsedGb, RamTotalGb = State.RamTotalGb,
                    WeatherLoaded = State.WeatherLoaded, WeatherTempC = State.WeatherTempC, WeatherDesc = State.WeatherDesc, WeatherCity = State.WeatherCity,
                    MediaPlaying = State.MediaPlaying, MediaApp = State.MediaApp, MediaTitle = State.MediaTitle,
                    VolumePct = State.VolumePct, VolumeMuted = State.VolumeMuted, MicMuted = State.MicMuted,
                    CapsLockOn = State.CapsLockOn, WinLockOn = State.WinLockOn, MacModeOn = State.MacModeOn,
                    ActiveProcessName = State.ActiveProcessName, ActiveProfileName = State.ActiveProfileName,
                    PomoRunning = State.PomoRunning, PomoIsBreak = State.PomoIsBreak, PomoIsLongBreak = State.PomoIsLongBreak, PomoSecLeft = State.PomoSecLeft, PomoCompletedCount = State.PomoCompletedCount,
                    SwRunning = State.SwRunning, SwElapsedSec = State.SwElapsedSec, SwLastLap = State.SwLastLap
                };
            }
            string conn = X68Hid.GetConnLabel();
            _miConn.Text = conn;
            _miMode.Text = LiveRenderers.FindById(Cfg.ActiveMode).DisplayName;
            _miCpu.Text = string.Format("CPU: {0}°C  %{1} ({2})", snap.CpuTemp > 0 ? snap.CpuTemp.ToString() : "--", snap.CpuUsage, snap.CpuSource);
            _miGpu.Text = snap.GpuOk ? string.Format("GPU: {0}°C  %{1}", snap.GpuTempOk ? snap.GpuTemp.ToString() : "--", snap.GpuUsage) : "GPU: --";
            string pTip = snap.PomoRunning ? string.Format(" | P:{0:D2}:{1:D2}", snap.PomoSecLeft / 60, snap.PomoSecLeft % 60) : "";
            string tip = string.Format("X68 v4{0} | C:{1}° {2}% | G:{3}° {4}%", pTip, snap.CpuTemp > 0 ? snap.CpuTemp.ToString() : "--", snap.CpuUsage, snap.GpuTempOk ? snap.GpuTemp.ToString() : "--", snap.GpuUsage);
            _tray.Text = tip.Length > 63 ? tip.Substring(0, 63) : tip;
            StreamStats statsSnap;
            lock (_statsLock) { statsSnap = _lastStats; }
            if (_form != null && _form.Visible) _form.UpdateLiveUi(conn, snap, statsSnap);
        }

        public void ShowForm() { if (!_form.Visible) { _form.Show(); _form.WindowState = FormWindowState.Normal; } _form.Activate(); }
        public static bool IsAdmin() { try { using (var id = WindowsIdentity.GetCurrent()) return new WindowsPrincipal(id).IsInRole(WindowsBuiltInRole.Administrator); } catch { return false; } }

        public void RestartAsAdmin() {
            if (X68Ota.IsFlashing) { MessageBox.Show("Firmware OTA active!", "Wait", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            Program.ReleaseSingleInstanceMutex();
            try { Process.Start(new ProcessStartInfo(Application.ExecutablePath, "--restart") { Verb = "runas", UseShellExecute = true }); OnExit(null, EventArgs.Empty); }
            catch { Program.ReacquireSingleInstanceMutex(); }
        }
        Icon CreateMiniIcon() { try { Icon ic = Icon.ExtractAssociatedIcon(Application.ExecutablePath); if (ic != null) return ic; } catch { } return SystemIcons.Application; }

        public void OnExit(object sender, EventArgs e) {
            if (X68Ota.IsFlashing) { MessageBox.Show("Firmware OTA in progress — cannot exit safely!", "OTA Active", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            _running = false;
            _uiTimer.Stop();
            _wakeRender.Set();
            if (_wasLiveRgbActive && !X68Ota.IsFlashing) { try { X68Hid.ExitPerKeyLiveRam(); } catch { } }
            X68Hid.Close(); // Unblocks any pending HID overlapped I/O immediately!
            if (_renderThread != null && _renderThread.IsAlive) { try { _renderThread.Join(1500); } catch { } }
            lock (_stateLock) State.MediaArt = null;
            SmtcMedia.Shutdown();
            try { _tray.Visible = false; _tray.Dispose(); } catch { }
            try { if (_exitEvent != null) { _exitEvent.Set(); _exitEvent.Dispose(); } } catch { }
            CpuSensor.Shutdown();
            Nvml.Shutdown();
            try { _renderBmp.Dispose(); _previewBmp.Dispose(); } catch { }
            Program.ReleaseSingleInstanceMutex();
            Application.Exit();
        }
    }

    // Crisp NearestNeighbor 160x96 Pixel Preview Control (zero bilinear blur!)
    class PixelPictureBox : Control {
        Bitmap _bmp = new Bitmap(160, 96);
        public PixelPictureBox() {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Color.Black;
        }
        public Bitmap FrameBuffer { get { return _bmp; } }
        protected override void OnPaint(PaintEventArgs e) {
            e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
            e.Graphics.DrawImage(_bmp, new Rectangle(1, 1, Width - 2, Height - 2));
            using (var p = new Pen(Color.FromArgb(42, 54, 76))) e.Graphics.DrawRectangle(p, 0, 0, Width - 1, Height - 1);
        }
        protected override void Dispose(bool disposing) {
            if (disposing && _bmp != null) { _bmp.Dispose(); _bmp = null; }
            base.Dispose(disposing);
        }
    }

    // ==================== VGN X68 HUB HORIZONTAL STUDIO UI ====================
    class MainForm : Form {
        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int val, int sz);
        [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
        [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr hWnd, int id);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);
        const int EM_SETCUEBANNER = 0x1501;

        readonly HubContext _ctx;
        readonly Random _rng = new Random();
        readonly List<Label> _accentLabels = new List<Label>();
        readonly List<Button> _primaryBtns = new List<Button>();
        readonly List<LinkLabel> _accentLinks = new List<LinkLabel>();
        readonly List<Button> _themeBtns = new List<Button>();
        Image _logoImg;

        // ==================== PRECISION HARDWARE STUDIO THEME (CARBON + ANODIZED SLATE + TEAL) ====================
        static readonly Color BgCanvas = Color.FromArgb(14, 16, 19);   // #0E1013 Matte Carbon
        static readonly Color BgRail   = Color.FromArgb(20, 23, 29);   // #14171D Machined Graphite chrome
        static readonly Color BgCard   = Color.FromArgb(26, 30, 38);   // #1A1E26 Anodized Slate card
        static readonly Color BgInput  = Color.FromArgb(16, 19, 24);   // #101318 Recessed input well
        static readonly Color Border   = Color.FromArgb(42, 48, 60);   // #2A303C Crisp hairline
        static readonly Color FgText   = Color.FromArgb(243, 245, 248);// #F3F5F8 Crisp white
        static readonly Color FgMuted  = Color.FromArgb(142, 153, 173);// #8E99AD Cool steel
        static readonly Color[] AccentPalette = {
            Color.FromArgb(0, 217, 181),   // VGN Precision Teal
            Color.FromArgb(255, 94, 126),  // Coral Pink
            Color.FromArgb(16, 185, 129),  // Emerald
            Color.FromArgb(59, 130, 246),  // Cobalt Blue
            Color.FromArgb(245, 158, 11),  // Warm Amber
            Color.FromArgb(229, 231, 235)  // Platinum
        };
        Color Accent { get { return AccentPalette[Math.Max(0, Math.Min(AccentPalette.Length - 1, _ctx.Cfg.AccentThemeIndex))]; } }
        static Color Darken(Color c, double f) { return Color.FromArgb((int)(c.R * f), (int)(c.G * f), (int)(c.B * f)); }
        static readonly string AppFontName = ResolveAppFont();
        static string ResolveAppFont() {
            string[] candidates = { "Segoe UI Variable Text", "Segoe UI Variable Display", "Segoe UI" };
            try {
                using (var col = new System.Drawing.Text.InstalledFontCollection()) {
                    foreach (string cand in candidates)
                        foreach (var fam in col.Families)
                            if (fam.Name.Equals(cand, StringComparison.OrdinalIgnoreCase)) return fam.Name;
                }
            } catch { }
            return "Segoe UI";
        }
        static Font MkFont(float sz, FontStyle st = FontStyle.Regular) { return new Font(AppFontName, sz, st); }

        // Shell
        Panel _rail, _topBar, _contentHost, _navIndicator;
        Panel[] _pages = new Panel[7];
        Button[] _navBtns = new Button[7];
        int _activePage = 0;
        Label _lblPageTitle, _lblRailConn, _lblRailFw, _lblTopCpu, _lblTopGpu, _lblTopRam, _lblTopFps, _lblMiniName, _lblBrandSub, _lblVerBadge;
        PixelPictureBox _picMiniTft;
        ComboBox _cmbTopLang;
        Button _btnTopAdmin, _btnTopSync;
        System.Windows.Forms.Timer _kbAnimTimer;
        System.Windows.Forms.Timer _perKeyDebounce;
        readonly ToolTip _tip = new ToolTip { InitialDelay = 250, ReshowDelay = 100, AutoPopDelay = 10000, ShowAlways = true };
        void Tip(Control c, string text) { if (c != null && !string.IsNullOrEmpty(text)) _tip.SetToolTip(c, text); }
        bool _perKeyDirty = false;

        // Page 0: Dashboard
        VgnX68KeyboardControl _dashKb;
        ComboBox _cmbDashColorway;
        // Dashboard live hardware buttons
        Button _btnDashWinLock, _btnDashOsMode, _btnDashPomo;
        Label _dCpuVal, _dCpuSub, _dGpuVal, _dGpuSub, _dRamVal, _dRamSub, _dWeaVal, _dWeaSub, _dProfStatus, _dStreamStatus;

        // Page 1: Visual Screen Gallery (255 = 17 x 15)
        ComboBox _cmbCat, _cmbMediaMode, _cmbRefresh;
        TextBox _txtSearch;
        FlowLayoutPanel _pnlGallery;
        readonly List<ScreenDef> _visibleDefs = new List<ScreenDef>();
        readonly Dictionary<int, Panel> _galleryCards = new Dictionary<int, Panel>();
        readonly Dictionary<int, Bitmap> _thumbCache = new Dictionary<int, Bitmap>();
        ScreenDef _selectedDef;
        PixelPictureBox _picLive;
        Label _lblScreenFeat, _lblBrightVal, _lblLiveMeta, _lblOverrideWarn;
        Button _btnFavToggle;
        TrackBar _trkBright;
        CheckBox _chkSlide, _chkAutoMedia;
        NumericUpDown _numSlideSec;

        // Page 2: Keyboard, RGB & Fn Studio
        VgnX68KeyboardControl _rgbKb;
        ComboBox _cmbRgbMode, _cmbRgbDir, _cmbHwOs, _cmbHwDebounce, _cmbRgbColorway, _cmbLiveRgb;
        CheckBox _chkLiveRgbOverlay;
        FlatSlider _trkLiveRgbBright, _trkLiveRgbSpeed;
        Label _lblLiveRgbBrightV, _lblLiveRgbSpeedV;
        FlowLayoutPanel _pnlLiveRgbGallery;
        readonly List<Panel> _liveRgbCards = new List<Panel>();
        readonly List<Bitmap> _liveRgbThumbBmps = new List<Bitmap>();
        FlatSlider _trkRgbBright, _trkRgbSpeed;
        CheckBox _chkRgbRainbow, _chkFnLayer, _chkFnMac, _chkHwWinLock, _chkHwWasd, _chkHwNkro;
        Panel _pnlBrushSwatch;
        Label _lblKbHover, _lblRgbStatus, _lblRgbBrightV, _lblRgbSpeedV;
        Button _btnRgbRead, _btnRgbApply, _btnRgbSavePerKey, _btnEraser, _btnPaintWasd, _btnPaintArrows, _btnPaintAll;
        Color _rgbColor = Color.FromArgb(0, 212, 255);
        bool _rgbLoadedOnce = false;

        // Page 3: Universal Plug-and-Play Sensors + Weather + Tools
        Panel _pnlAdvSensors;
        Button _btnToggleAdvSensors, _btnSwToggle;
        ListBox _lstSensors;
        ComboBox _cmbCpuSrc, _cmbGpuSrc, _cmbCityResults;
        TextBox _txtCityQuery, _txtNote, _txtCdLabel, _txtQuote;
        DateTimePicker _dtpCd;
        NumericUpDown _numPomo, _numPomoBrk, _numPomoLong, _numPomoGoal;
        CheckBox _chkPomoAuto, _chkPomoSound, _chkEyeBreak;
        Button _btnPomoToggle;
        Label _lblPomoLive, _lblPomoPhaseBadge, _lblPomoGoalStatus, _lblSwLive, _lblSensStatus, _lblWeaActive, _lblToolsStatus;
        TextBox _txtNewTask;
        CheckedListBox _lstFocusTasks;
        Label _lblLiveRgbLockHint;
        Label _lblSensCpuCard, _lblSensGpuCard, _lblSensRamCard;
        Panel _pnlCpuHelpBar;

        // Page 6: Firmware & Settings
        ComboBox _cmbFwPreset, _cmbSetLang, _cmbSetColorway;
        TextBox _txtFwResult;
        ProgressBar _prgFw;
        Label _lblFwInstalled;
        Button _btnFlash, _btnFwRefresh, _btnFwBrowse;
        byte[] _selectedFwBytes; string _selectedFwName;
        bool _suppressEvents = false;

        public MainForm(HubContext ctx) {
            _ctx = ctx;
            AutoScaleMode = AutoScaleMode.None;
            Text = Loc.T("app_title");
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            try {
                using (var st = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("vgn_x68_hub_logo.png"))
                    if (st != null) _logoImg = Image.FromStream(st);
            } catch { }
            ClientSize = new Size(1120, 756);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = BgCanvas; ForeColor = FgText;
            Font = MkFont(9f);

            BuildShell();
            RebuildAllPages();
            SwitchPage(0);
            ApplyAccentTheme(_ctx.Cfg.AccentThemeIndex, false);

            _kbAnimTimer = new System.Windows.Forms.Timer { Interval = 55 };
            _kbAnimTimer.Tick += (s, e) => {
                if (!Visible) return;
                if (_activePage == 0 && _dashKb != null && _dashKb.NeedsContinuousAnimation) _dashKb.StepAnimation();
                if (_activePage == 2 && _rgbKb != null && _rgbKb.NeedsContinuousAnimation) _rgbKb.StepAnimation();
            };
            _kbAnimTimer.Start();

            // 35ms coalescing debounce for smooth Mode 19 live RAM painting (zero packet storm!)
            _perKeyDebounce = new System.Windows.Forms.Timer { Interval = 35 };
            _perKeyDebounce.Tick += (s, e) => {
                if (!_perKeyDirty) return;
                _perKeyDirty = false;
                uint[] snap = (uint[])_ctx.Cfg.PerKeyColors.Clone();
                ThreadPool.QueueUserWorkItem(_ => X68Hid.StreamPerKeyRgbLiveRam(snap));
            };
            _perKeyDebounce.Start();

            HandleCreated += (s, e) => { ApplyWin11DarkTitlebar(); SyncGlobalHotkeys(); };
            FormClosing += (s, e) => { if (e.CloseReason == CloseReason.UserClosing) { e.Cancel = true; Hide(); } };
            FormClosed += (s, e) => UnregisterAllHotkeys();
        }

        void ApplyWin11DarkTitlebar() {
            try {
                int dark = 1;
                DwmSetWindowAttribute(Handle, 20, ref dark, 4);
                int capCol = 0x001A110D;
                DwmSetWindowAttribute(Handle, 35, ref capCol, 4);
                Color ac = Accent;
                int brdCol = (ac.B << 16) | (ac.G << 8) | ac.R;
                DwmSetWindowAttribute(Handle, 34, ref brdCol, 4);
            } catch { }
        }

        public void SyncGlobalHotkeys() {
            if (!IsHandleCreated) return;
            UnregisterAllHotkeys();
            if (!_ctx.Cfg.EnableGlobalHotkeys) return;
            const uint MOD_CA = 0x0003; // Ctrl + Alt
            const uint MOD_CAS = 0x0007; // Ctrl + Alt + Shift
            RegisterHotKey(Handle, 1, MOD_CA, (uint)Keys.Right);
            RegisterHotKey(Handle, 2, MOD_CA, (uint)Keys.Left);
            RegisterHotKey(Handle, 3, MOD_CA, (uint)Keys.B);
            RegisterHotKey(Handle, 4, MOD_CA, (uint)Keys.N);
            RegisterHotKey(Handle, 5, MOD_CA, (uint)Keys.P);
            RegisterHotKey(Handle, 6, MOD_CA, (uint)Keys.M);
            RegisterHotKey(Handle, 7, MOD_CAS, (uint)Keys.P); // Jump to P01 Pomodoro screen
            RegisterHotKey(Handle, 8, MOD_CAS, (uint)Keys.R); // Reset Pomodoro
            RegisterHotKey(Handle, 9, MOD_CAS, (uint)Keys.S); // Skip Pomodoro phase
            RegisterHotKey(Handle, 10, MOD_CAS, (uint)Keys.A); // +5 min Pomodoro
            RegisterHotKey(Handle, 11, MOD_CA, (uint)Keys.L); // Toggle Live Hub RGB Lights On/Off
        }

        void UnregisterAllHotkeys() {
            if (!IsHandleCreated) return;
            for (int id = 1; id <= 11; id++) try { UnregisterHotKey(Handle, id); } catch { }
        }

        protected override void WndProc(ref Message m) {
            if (m.Msg == 0x0312) { // WM_HOTKEY
                int id = m.WParam.ToInt32();
                if (id == 1) _ctx.StepAllScreens(1);
                else if (id == 2) _ctx.StepAllScreens(-1);
                else if (id == 3) _ctx.ToggleBlank();
                else if (id == 4) _ctx.ToggleNativeOsd();
                else if (id == 5) _ctx.PomoToggle();
                else if (id == 6) _ctx.RequestMicMuteToggle();
                else if (id == 7) _ctx.PomoJumpToScreen();
                else if (id == 8) _ctx.PomoReset();
                else if (id == 9) _ctx.PomoSkip();
                else if (id == 10) _ctx.PomoAddMinutes(5);
                else if (id == 11) _ctx.ToggleLiveRgbPower();
            }
            base.WndProc(ref m);
        }

        // ==================== UI FACTORY HELPERS (MODERN ROUNDED OBSIDIAN CARDS) ====================
        static GraphicsPath RoundRectPath(Rectangle r, int rad) {
            var gp = new GraphicsPath();
            int d = rad * 2;
            gp.AddArc(r.X, r.Y, d, d, 180, 90);
            gp.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            gp.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            gp.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            gp.CloseFigure();
            return gp;
        }
        static void ApplyRoundRegion(Control c, int rad) {
            if (c.Width < rad * 2 + 2 || c.Height < rad * 2 + 2) return;
            using (var gp = RoundRectPath(new Rectangle(0, 0, c.Width, c.Height), rad))
                c.Region = new Region(gp);
        }
        Panel MkCard(int x, int y, int w, int h) {
            var p = new Panel { Location = new Point(x, y), Size = new Size(w, h), BackColor = BgCard };
            p.HandleCreated += (s, e) => ApplyRoundRegion(p, 12);
            p.Resize += (s, e) => ApplyRoundRegion(p, 12);
            p.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var gp = RoundRectPath(new Rectangle(0, 0, p.Width - 1, p.Height - 1), 10))
                using (var pen = new Pen(Border, 1f))
                    e.Graphics.DrawPath(pen, gp);
            };
            return p;
        }
        Label MkAccentHdr(string txt, int x, int y, int w, int h = 18, float fontSz = 8.6f) {
            var l = new Label { Text = txt, Location = new Point(x, y), Size = new Size(w, h), ForeColor = Accent, Font = MkFont(fontSz, FontStyle.Bold), UseMnemonic = false };
            _accentLabels.Add(l);
            return l;
        }
        Button MkBtn(string txt, int x, int y, int w, int h, EventHandler click, bool primary = false) {
            Color ac = Accent;
            int rad = Math.Min(10, Math.Max(6, h / 3));
            var b = new Button {
                Text = txt, Location = new Point(x, y), Size = new Size(w, h), FlatStyle = FlatStyle.Flat,
                BackColor = primary ? ac : Color.FromArgb(38, 43, 54),
                ForeColor = primary ? Color.FromArgb(12, 15, 20) : Color.FromArgb(236, 240, 246),
                Font = MkFont(8.5f, FontStyle.Bold), Cursor = Cursors.Hand,
                UseMnemonic = false
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = primary ? Color.FromArgb(Math.Min(255, ac.R + 22), Math.Min(255, ac.G + 22), Math.Min(255, ac.B + 22)) : Color.FromArgb(52, 59, 74);
            b.HandleCreated += (s, e) => ApplyRoundRegion(b, rad);
            b.Resize += (s, e) => ApplyRoundRegion(b, rad);
            b.Click += click;
            if (primary) _primaryBtns.Add(b);
            return b;
        }
        sealed class FlatSlider : Control {
            int _min = 0, _max = 100, _val = 50;
            bool _drag = false;
            public Color TrackColor = Color.FromArgb(36, 46, 66);
            public Color FillColor = Color.FromArgb(0, 212, 255);
            public event EventHandler ValueChanged;
            public int Minimum { get { return _min; } set { _min = value; if (_val < _min) _val = _min; Invalidate(); } }
            public int Maximum { get { return _max; } set { _max = value; if (_val > _max) _val = _max; Invalidate(); } }
            public int Value {
                get { return _val; }
                set {
                    int nv = Math.Max(_min, Math.Min(_max, value));
                    if (nv == _val) return;
                    _val = nv; Invalidate();
                    if (ValueChanged != null) ValueChanged(this, EventArgs.Empty);
                }
            }
            public FlatSlider(int x, int y, int w, int min, int max, int val, Color fill) {
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
                Location = new Point(x, y); Size = new Size(w, 20);
                _min = min; _max = max; _val = Math.Max(min, Math.Min(max, val));
                FillColor = fill; Cursor = Cursors.Hand; BackColor = Color.FromArgb(19, 24, 36);
            }
            void SetFromX(int mx) {
                int pad = 7;
                double ratio = (mx - pad) / (double)Math.Max(1, Width - pad * 2);
                ratio = Math.Max(0, Math.Min(1, ratio));
                Value = (int)Math.Round(_min + ratio * (_max - _min));
            }
            protected override void OnMouseDown(MouseEventArgs e) { if (Enabled) { _drag = true; SetFromX(e.X); } base.OnMouseDown(e); }
            protected override void OnMouseMove(MouseEventArgs e) { if (_drag && Enabled) SetFromX(e.X); base.OnMouseMove(e); }
            protected override void OnMouseUp(MouseEventArgs e) { _drag = false; base.OnMouseUp(e); }
            protected override void OnPaint(PaintEventArgs e) {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int pad = 7, cy = Height / 2, tw = Width - pad * 2;
                double ratio = (_max > _min) ? ((_val - _min) / (double)(_max - _min)) : 0;
                int tx = pad + (int)Math.Round(ratio * tw);
                using (var tb = new Pen(TrackColor, 4f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    g.DrawLine(tb, pad, cy, pad + tw, cy);
                Color fc = Enabled ? FillColor : Color.FromArgb(72, 82, 102);
                if (tx > pad) {
                    using (var fb = new Pen(fc, 4f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                        g.DrawLine(fb, pad, cy, tx, cy);
                }
                using (var br = new SolidBrush(Enabled ? Color.White : Color.FromArgb(110, 120, 140)))
                    g.FillEllipse(br, tx - 5, cy - 5, 10, 10);
                using (var pn = new Pen(fc, 1.5f))
                    g.DrawEllipse(pn, tx - 5, cy - 5, 10, 10);
            }
        }
        ComboBox MkCombo(int x, int y, int w) {
            return new ComboBox { Location = new Point(x, y), Width = w, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = BgInput, ForeColor = FgText, FlatStyle = FlatStyle.Flat };
        }
        TextBox MkText(int x, int y, int w, string txt = "") {
            return new TextBox { Location = new Point(x, y), Width = w, Text = txt, BackColor = BgInput, ForeColor = FgText, BorderStyle = BorderStyle.FixedSingle };
        }

        // ==================== HORIZONTAL STUDIO SHELL (TOP BAR 54px + CENTER WORKSPACE 908x652 + BOTTOM DOCK 50px) ====================
        void BuildShell() {
            // 1. TOP HORIZONTAL NAVIGATION BAR (Wootility / Linear-inspired — NO left sidebar!)
            _topBar = new Panel { Location = new Point(0, 0), Size = new Size(1120, 54), BackColor = BgRail };
            _topBar.Paint += (s, e) => { using (var p = new Pen(Border)) e.Graphics.DrawLine(p, 0, 53, 1120, 53); };

            var brandBadge = new Panel { Location = new Point(16, 11), Size = new Size(32, 32), BackColor = BgRail };
            brandBadge.Paint += (s, e) => {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                if (_logoImg != null) g.DrawImage(_logoImg, new Rectangle(0, 0, 32, 32));
            };
            _topBar.Controls.Add(brandBadge);
            _topBar.Controls.Add(new Label { Text = "VGN X68", Location = new Point(54, 10), Size = new Size(86, 20), Font = new Font("Segoe UI", 11.2f, FontStyle.Bold), ForeColor = FgText });
            _lblBrandSub = MkAccentHdr("HUB STUDIO", 55, 29, 86, 14, 6.8f);
            _topBar.Controls.Add(_lblBrandSub);

            // Clean Horizontal Segmented Tab Strip
            string[] navKeys = { "Genel", "Ekranlar", "RGB", "Pomodoro", "Sensörler", "Özellikler", "Ayarlar" };
            int[] navW = { 74, 82, 66, 92, 86, 86, 76 };
            int tx = 166;
            for (int i = 0; i < 7; i++) {
                int idx = i;
                var b = new Button {
                    Text = navKeys[i], Location = new Point(tx, 12), Size = new Size(navW[i], 30),
                    FlatStyle = FlatStyle.Flat, TextAlign = ContentAlignment.MiddleCenter,
                    Font = MkFont(8.8f, FontStyle.Bold), Cursor = Cursors.Hand,
                    BackColor = BgRail, ForeColor = FgMuted, UseMnemonic = false
                };
                b.FlatAppearance.BorderSize = 0;
                b.HandleCreated += (s, e) => ApplyRoundRegion(b, 8);
                b.Click += (s, e) => SwitchPage(idx);
                _navBtns[i] = b;
                _topBar.Controls.Add(b);
                tx += navW[i] + 4;
            }

            _lblPageTitle = new Label { Visible = false };
            _navIndicator = new Panel { Visible = false };

            // Right utility strip
            _lblRailConn = new Label { Text = "● Bekleniyor", Location = new Point(762, 17), Size = new Size(128, 20), Font = new Font("Segoe UI", 8.0f, FontStyle.Bold), ForeColor = Accent, TextAlign = ContentAlignment.MiddleRight, AutoEllipsis = true };
            _accentLabels.Add(_lblRailConn);
            _cmbTopLang = MkCombo(898, 16, 56);
            _cmbTopLang.Items.AddRange(new object[] { "TR", "EN", "中文" });
            _cmbTopLang.SelectedIndex = (int)Loc.Current;
            _cmbTopLang.SelectedIndexChanged += (s, e) => { if (!_suppressEvents) ChangeLanguage((AppLang)_cmbTopLang.SelectedIndex); };
            _btnTopSync = MkBtn("Saat", 960, 13, 60, 28, (s, e) => SyncClockWithFeedback(_btnTopSync));
            _btnTopAdmin = MkBtn("Yönetici", 1026, 13, 78, 28, (s, e) => _ctx.RestartAsAdmin());
            _btnTopAdmin.Visible = !HubContext.IsAdmin();

            Tip(_btnTopSync, "Klavye üzerindeki saati bilgisayar saatiyle eşitler.");
            Tip(_btnTopAdmin, "Sensör ve donanım erişimi için uygulamayı Yönetici olarak yeniden başlatır.");
            Tip(_cmbTopLang, "Uygulama dilini değiştir (Türkçe / English / 中文).");
            _topBar.Controls.AddRange(new Control[] { _lblRailConn, _cmbTopLang, _btnTopSync, _btnTopAdmin });
            Controls.Add(_topBar);

            // 2. FULL-WIDTH CLEAN MATTE CANVAS WITH CENTERED 908x652 WORKSPACE
            _contentHost = new Panel { Location = new Point(106, 54), Size = new Size(908, 652), BackColor = BgCanvas };
            Controls.Add(_contentHost);

            // 3. SLIM BOTTOM HARDWARE & MINI-TFT DOCK BAR (1120 x 50)
            _rail = new Panel { Location = new Point(0, 706), Size = new Size(1120, 50), BackColor = BgRail };
            _rail.Paint += (s, e) => { using (var p = new Pen(Border)) e.Graphics.DrawLine(p, 0, 0, 1120, 0); };

            _picMiniTft = new PixelPictureBox { Location = new Point(16, 6), Size = new Size(64, 38), Cursor = Cursors.Hand };
            _picMiniTft.Click += (s, e) => SwitchPage(1);
            _lblMiniName = new Label { Text = "O01", Location = new Point(88, 9), Size = new Size(106, 32), Font = new Font("Segoe UI", 7.8f, FontStyle.Bold), ForeColor = FgText };
            var mbPrev = MkBtn("◄", 200, 11, 30, 28, (s, e) => _ctx.StepAllScreens(-1));
            var mbNext = MkBtn("►", 234, 11, 30, 28, (s, e) => _ctx.StepAllScreens(1));
            var mbFav  = MkBtn("★", 268, 11, 30, 28, (s, e) => _ctx.StepFavoriteScreen(1));
            var mbBlk  = MkBtn("◐", 302, 11, 30, 28, (s, e) => _ctx.ToggleBlank());
            Tip(_picMiniTft, "Tıklayarak Ekran Galerisi'ni açın.");
            Tip(mbPrev, "Önceki TFT ekranına geç (Ctrl+Alt+Sol).");
            Tip(mbNext, "Sonraki TFT ekranına geç (Ctrl+Alt+Sağ).");
            Tip(mbFav, "Sonraki favori ekrana geç.");
            Tip(mbBlk, "Boss-Key: Klavye ekranını anında karart/aç (Ctrl+Alt+B).");

            // Center Live Telemetry Pills
            _lblTopCpu = new Label { Text = "CPU --°", Location = new Point(380, 13), Size = new Size(88, 24), Font = new Font("Consolas", 8.6f, FontStyle.Bold), ForeColor = Color.FromArgb(0, 217, 181), BackColor = BgCard, TextAlign = ContentAlignment.MiddleCenter };
            _lblTopGpu = new Label { Text = "GPU --°", Location = new Point(476, 13), Size = new Size(88, 24), Font = new Font("Consolas", 8.6f, FontStyle.Bold), ForeColor = Color.FromArgb(16, 185, 129), BackColor = BgCard, TextAlign = ContentAlignment.MiddleCenter };
            _lblTopRam = new Label { Text = "RAM --%", Location = new Point(572, 13), Size = new Size(82, 24), Font = new Font("Consolas", 8.6f, FontStyle.Bold), ForeColor = Color.FromArgb(196, 181, 253), BackColor = BgCard, TextAlign = ContentAlignment.MiddleCenter };
            _lblTopFps = new Label { Text = "YOK", Location = new Point(662, 13), Size = new Size(106, 24), Font = new Font("Consolas", 8.0f, FontStyle.Bold), ForeColor = FgMuted, BackColor = BgCard, TextAlign = ContentAlignment.MiddleCenter };
            _lblTopCpu.HandleCreated += (s, e) => ApplyRoundRegion(_lblTopCpu, 7);
            _lblTopGpu.HandleCreated += (s, e) => ApplyRoundRegion(_lblTopGpu, 7);
            _lblTopRam.HandleCreated += (s, e) => ApplyRoundRegion(_lblTopRam, 7);
            _lblTopFps.HandleCreated += (s, e) => ApplyRoundRegion(_lblTopFps, 7);
            Tip(_lblTopFps, "Klavye bağlantı modu ve RLE16 sıkıştırma durumu.");

            // Right version + creator link
            _lblVerBadge = new Label { Text = AppMeta.ShortVersion, Location = new Point(844, 16), Size = new Size(46, 18), Font = new Font("Consolas", 7.4f, FontStyle.Bold), ForeColor = Accent, BackColor = BgCard, TextAlign = ContentAlignment.MiddleCenter };
            _lblRailFw = new Label { Text = "v13", Location = new Point(896, 16), Size = new Size(44, 18), Font = new Font("Consolas", 7.4f, FontStyle.Bold), ForeColor = Color.FromArgb(16, 185, 129), BackColor = BgCard, TextAlign = ContentAlignment.MiddleCenter };
            _accentLabels.Add(_lblVerBadge);
            var lnkGh = new LinkLabel { Text = "@selcukenes0", Location = new Point(950, 17), Size = new Size(154, 18), Font = new Font("Segoe UI", 8.0f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight, LinkColor = FgMuted, ActiveLinkColor = Color.White };
            lnkGh.Click += (s, e) => { try { Process.Start(new ProcessStartInfo(HubConfig.GithubUrl) { UseShellExecute = true }); } catch { } };
            _accentLinks.Add(lnkGh);

            _rail.Controls.AddRange(new Control[] { _picMiniTft, _lblMiniName, mbPrev, mbNext, mbFav, mbBlk, _lblTopCpu, _lblTopGpu, _lblTopRam, _lblTopFps, _lblVerBadge, _lblRailFw, lnkGh });
            Controls.Add(_rail);
        }

        void SyncClockWithFeedback(Button btn) {
            string orig = btn.Text;
            btn.Text = "..."; btn.Enabled = false;
            ThreadPool.QueueUserWorkItem(_ => {
                bool ok = X68Hid.SyncClock();
                if (IsHandleCreated && !IsDisposed) BeginInvoke((Action)(() => {
                    btn.Text = ok ? "✓ OK" : "✗ Hata";
                    var t = new System.Windows.Forms.Timer { Interval = 1600 };
                    t.Tick += (s2, e2) => { t.Stop(); t.Dispose(); if (!btn.IsDisposed) { btn.Text = orig; btn.Enabled = true; } };
                    t.Start();
                }));
            });
        }

        void RebuildAllPages() {
            // Keep shell accent lists, prune disposed page controls!
            _accentLabels.RemoveAll(l => l == null || l.IsDisposed || l.Parent == null || !_rail.Contains(l));
            _primaryBtns.RemoveAll(b => b == null || b.IsDisposed || b.Parent == null || !_rail.Contains(b));
            _themeBtns.Clear();

            for (int i = 0; i < 7; i++) {
                if (_pages[i] != null) { _contentHost.Controls.Remove(_pages[i]); _pages[i].Dispose(); _pages[i] = null; }
            }
            _pages[0] = BuildDashboardPage();
            _pages[1] = BuildScreensPage();
            _pages[2] = BuildRgbFnPage();
            _pages[3] = BuildPomodoroPage();
            _pages[4] = BuildSensorsWeatherPage();
            _pages[5] = BuildFeaturesTogglesPage();
            _pages[6] = BuildFirmwareSettingsPage();
            foreach (var pg in _pages) { pg.Dock = DockStyle.Fill; pg.Visible = false; _contentHost.Controls.Add(pg); }
            ApplyKeyboardColorway(_ctx.Cfg.KeyboardColorway, false);
        }

        void SwitchPage(int idx) {
            _activePage = idx;
            Color ac = Accent;
            for (int i = 0; i < 7; i++) {
                if (_pages[i] != null) _pages[i].Visible = (i == idx);
                _navBtns[i].BackColor = (i == idx) ? ac : BgRail;
                _navBtns[i].ForeColor = (i == idx) ? Color.FromArgb(12, 15, 20) : FgMuted;
            }
            string[] navKeys = { "nav_dashboard", "nav_screens", "nav_rgb", "nav_pomodoro", "nav_sensors", "nav_features", "nav_firmware" };
            _lblPageTitle.Text = Loc.T(navKeys[idx]);
            // Keep synced checkboxes fresh across Page 1 / Page 5!
            _suppressEvents = true;
            if (_chkAutoMedia != null) _chkAutoMedia.Checked = _ctx.Cfg.AutoSpotify;
            if (_chkSlide != null) _chkSlide.Checked = _ctx.Cfg.SlideshowEnabled;
            _suppressEvents = false;
            if (idx == 2) {
                SyncLiveRgbLockUi();
                if (!_rgbLoadedOnce && !X68Ota.IsFlashing) ReadRgbAndHwFromKeyboard();
            }
            if (idx == 3) SyncPomoControlsFromConfig();
            if (idx == 4) RefreshSensorPickerList();
            if (idx == 6 && !X68Ota.IsFlashing) RefreshInstalledFw();
        }

        void ChangeLanguage(AppLang lang) {
            Loc.Current = lang;
            _ctx.Cfg.Language = Loc.LangCode(lang);
            _ctx.Cfg.Save();
            ExtraSensors.RefreshWeatherDescLang();
            Text = Loc.T("app_title");
            string[] trNav = { "Genel", "Ekranlar", "RGB", "Pomodoro", "Sensörler", "Özellikler", "Ayarlar" };
            string[] enNav = { "Home", "Screens", "RGB", "Pomodoro", "Sensors", "Features", "Settings" };
            string[] zhNav = { "总览", "屏幕", "RGB", "番茄钟", "传感器", "功能", "设置" };
            string[] navLabels = lang == AppLang.EN ? enNav : (lang == AppLang.ZH ? zhNav : trNav);
            for (int i = 0; i < 7; i++) _navBtns[i].Text = navLabels[i];
            _btnTopSync.Text = Loc.T("btn_sync_clock");
            _btnTopAdmin.Text = Loc.T("btn_admin");
            _suppressEvents = true;
            if (_cmbTopLang != null) _cmbTopLang.SelectedIndex = (int)lang;
            _suppressEvents = false;
            RebuildAllPages();
            SwitchPage(_activePage);
            ApplyAccentTheme(_ctx.Cfg.AccentThemeIndex, false);
        }

        void ApplyAccentTheme(int idx, bool save = true) {
            idx = Math.Max(0, Math.Min(AccentPalette.Length - 1, idx));
            _ctx.Cfg.AccentThemeIndex = idx;
            if (save) _ctx.Cfg.Save();
            Color ac = Accent;
            foreach (var l in _accentLabels) if (l != null && !l.IsDisposed) l.ForeColor = ac;
            foreach (var lk in _accentLinks) if (lk != null && !lk.IsDisposed) lk.LinkColor = ac;
            foreach (var b in _primaryBtns) if (b != null && !b.IsDisposed) { b.BackColor = ac; b.ForeColor = Color.FromArgb(14, 18, 28); }
            for (int i = 0; i < _themeBtns.Count; i++) {
                var tb = _themeBtns[i];
                if (tb == null || tb.IsDisposed) continue;
                bool active = (i == idx);
                tb.BackColor = active ? Darken(AccentPalette[i], 0.30) : BgInput;
                tb.FlatAppearance.BorderSize = active ? 2 : 1;
                string raw = tb.Tag as string ?? tb.Text;
                tb.Text = active ? ("✓ " + raw) : raw;
            }
            if (_dashKb != null) { _dashKb.AccentColor = ac; _dashKb.Invalidate(); }
            if (_rgbKb != null) { _rgbKb.AccentColor = ac; _rgbKb.Invalidate(); }
            SwitchPage(_activePage);
            if (IsHandleCreated) ApplyWin11DarkTitlebar();
        }

        void ApplyKeyboardColorway(int cwIdx, bool save = true) {
            cwIdx = Math.Max(0, Math.Min(3, cwIdx));
            _ctx.Cfg.KeyboardColorway = cwIdx;
            if (save) _ctx.Cfg.Save();
            var cw = (X68Colorway)cwIdx;
            if (_dashKb != null) { _dashKb.Colorway = cw; _dashKb.Invalidate(); }
            if (_rgbKb != null) { _rgbKb.Colorway = cw; _rgbKb.Invalidate(); }
            _suppressEvents = true;
            if (_cmbDashColorway != null && cwIdx < _cmbDashColorway.Items.Count) _cmbDashColorway.SelectedIndex = cwIdx;
            if (_cmbRgbColorway != null && cwIdx < _cmbRgbColorway.Items.Count) _cmbRgbColorway.SelectedIndex = cwIdx;
            if (_cmbSetColorway != null && cwIdx < _cmbSetColorway.Items.Count) _cmbSetColorway.SelectedIndex = cwIdx;
            _suppressEvents = false;
        }

        // ==================== PAGE 0: DASHBOARD ====================
        Panel BuildDashboardPage() {
            var p = new Panel { BackColor = BgCanvas };
            var hero = MkCard(18, 16, 872, 294);
            hero.Controls.Add(MkAccentHdr(Loc.T("dash_stage"), 14, 10, 620, 18, 8.5f));
            hero.Controls.Add(new Label { Text = Loc.T("kb_colorway"), Location = new Point(628, 10), Size = new Size(92, 18), Font = new Font("Segoe UI", 8f), ForeColor = FgMuted, TextAlign = ContentAlignment.MiddleRight });
            _cmbDashColorway = MkCombo(724, 7, 136);
            _cmbDashColorway.Items.AddRange(new object[] { "VGN × Subor", "Retro Cream", "Obsidian Dark", "Polar White" });
            _cmbDashColorway.SelectedIndex = Math.Max(0, Math.Min(3, _ctx.Cfg.KeyboardColorway));
            _cmbDashColorway.SelectedIndexChanged += (s, e) => { if (!_suppressEvents) ApplyKeyboardColorway(_cmbDashColorway.SelectedIndex); };
            hero.Controls.Add(_cmbDashColorway);

            _dashKb = new VgnX68KeyboardControl { Location = new Point(36, 32), Size = new Size(800, 254), BackColor = BgCard, AccentColor = Accent, Colorway = (X68Colorway)_ctx.Cfg.KeyboardColorway };
            Array.Copy(_ctx.Cfg.PerKeyColors, _dashKb.PerKeyColors, 68);
            _dashKb.TftScreenClicked += () => SwitchPage(1);
            _dashKb.KeyClicked += idx => {
                SwitchPage(2);
                if (_lblKbHover != null && idx >= 0 && idx < 68) {
                    var k = VgnX68Layout.Keys[idx];
                    string fn = k.GetFnDesc(_rgbKb != null && _rgbKb.MacFnPreview);
                    _lblKbHover.Text = string.Format("[{0}] {1} (LED #{2}){3}", idx, k.Label, k.LedIdx, string.IsNullOrEmpty(fn) ? "" : "  |  Fn: " + fn);
                }
            };
            hero.Controls.Add(_dashKb);
            p.Controls.Add(hero);

            // 4 Bento Telemetry Cards
            var c1 = MkCard(18, 324, 208, 134);
            c1.Controls.Add(new Label { Text = "CPU", Location = new Point(12, 10), Size = new Size(180, 16), Font = new Font("Segoe UI", 8f, FontStyle.Bold), ForeColor = Color.Cyan });
            _dCpuVal = new Label { Text = "--°C  --%", Location = new Point(12, 32), Size = new Size(184, 34), Font = new Font("Consolas", 16f, FontStyle.Bold), ForeColor = FgText };
            _dCpuSub = new Label { Text = "...", Location = new Point(12, 74), Size = new Size(184, 48), Font = new Font("Segoe UI", 8f), ForeColor = FgMuted };
            c1.Controls.AddRange(new Control[] { _dCpuVal, _dCpuSub }); p.Controls.Add(c1);

            var c2 = MkCard(239, 324, 208, 134);
            c2.Controls.Add(new Label { Text = "GPU", Location = new Point(12, 10), Size = new Size(180, 16), Font = new Font("Segoe UI", 8f, FontStyle.Bold), ForeColor = Color.LimeGreen });
            _dGpuVal = new Label { Text = "--°C  --%", Location = new Point(12, 32), Size = new Size(184, 34), Font = new Font("Consolas", 16f, FontStyle.Bold), ForeColor = FgText };
            _dGpuSub = new Label { Text = "...", Location = new Point(12, 74), Size = new Size(184, 48), Font = new Font("Segoe UI", 8f), ForeColor = FgMuted };
            c2.Controls.AddRange(new Control[] { _dGpuVal, _dGpuSub }); p.Controls.Add(c2);

            var c3 = MkCard(460, 324, 208, 134);
            c3.Controls.Add(new Label { Text = "RAM & MEDYA", Location = new Point(12, 10), Size = new Size(180, 16), Font = new Font("Segoe UI", 8f, FontStyle.Bold), ForeColor = Color.MediumPurple });
            _dRamVal = new Label { Text = "RAM --%", Location = new Point(12, 32), Size = new Size(184, 34), Font = new Font("Consolas", 15f, FontStyle.Bold), ForeColor = FgText };
            _dRamSub = new Label { Text = "...", Location = new Point(12, 74), Size = new Size(184, 48), Font = new Font("Segoe UI", 8f), ForeColor = FgMuted };
            c3.Controls.AddRange(new Control[] { _dRamVal, _dRamSub }); p.Controls.Add(c3);

            var c4 = MkCard(681, 324, 209, 134);
            c4.Controls.Add(new Label { Text = "HAVA & RLE16 AKIŞ", Location = new Point(12, 10), Size = new Size(184, 16), Font = new Font("Segoe UI", 8f, FontStyle.Bold), ForeColor = Color.Orange });
            _dWeaVal = new Label { Text = "--°C", Location = new Point(12, 32), Size = new Size(184, 34), Font = new Font("Consolas", 16f, FontStyle.Bold), ForeColor = FgText };
            _dWeaSub = new Label { Text = "...", Location = new Point(12, 74), Size = new Size(184, 48), Font = new Font("Segoe UI", 8f), ForeColor = FgMuted };
            c4.Controls.AddRange(new Control[] { _dWeaVal, _dWeaSub }); p.Controls.Add(c4);

            // Bottom Quick Actions + Active Status
            var qa = MkCard(18, 472, 548, 164);
            qa.Controls.Add(MkAccentHdr(Loc.T("dash_quick_ctrl"), 14, 10, 460, 18, 8.5f));
            Button btnDashSync = null;
            btnDashSync = MkBtn("↺ " + Loc.T("btn_sync_clock"), 14, 38, 126, 48, (s, e) => SyncClockWithFeedback(btnDashSync));
            qa.Controls.Add(btnDashSync);
            qa.Controls.Add(MkBtn("◆ Test Toast", 146, 38, 118, 48, (s, e) => _ctx.TriggerTestToast()));
            qa.Controls.Add(MkBtn("◉ Mic Mute", 270, 38, 118, 48, (s, e) => _ctx.RequestMicMuteToggle()));
            _btnDashPomo = MkBtn("▶ 25:00", 394, 38, 140, 48, (s, e) => _ctx.PomoToggle());
            qa.Controls.Add(_btnDashPomo);
            _btnDashWinLock = MkBtn("■ WinLock", 14, 98, 126, 48, (s, e) => _ctx.ToggleHwWinLock());
            _btnDashOsMode  = MkBtn("⊞ WIN/MAC", 146, 98, 126, 48, (s, e) => _ctx.ToggleHwOsMode());
            qa.Controls.Add(_btnDashWinLock);
            qa.Controls.Add(_btnDashOsMode);
            qa.Controls.Add(MkBtn("◐ Boss-Key", 278, 98, 126, 48, (s, e) => _ctx.ToggleBlank()));
            qa.Controls.Add(MkBtn("↻ " + Loc.T("scr_rand"), 410, 98, 124, 48, (s, e) => _ctx.SelectScreen(LiveRenderers.Screens[_rng.Next(LiveRenderers.Screens.Length)].Id)));
            p.Controls.Add(qa);

            var st = MkCard(580, 472, 310, 164);
            st.Controls.Add(MkAccentHdr(Loc.T("dash_status"), 14, 10, 280, 18, 8.5f));
            _dProfStatus = new Label { Text = "Profil: Masaüstü", Location = new Point(14, 34), Size = new Size(282, 24), Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Color.White };
            _dStreamStatus = new Label { Text = "Akış: Klavye bekleniyor...", Location = new Point(14, 60), Size = new Size(282, 36), Font = new Font("Consolas", 8.2f), ForeColor = FgMuted };
            st.Controls.AddRange(new Control[] { _dProfStatus, _dStreamStatus });
            st.Controls.Add(MkBtn(Loc.T("dash_open_screens"), 14, 108, 138, 40, (s, e) => SwitchPage(1), true));
            st.Controls.Add(MkBtn(Loc.T("dash_open_rgb"), 158, 108, 138, 40, (s, e) => SwitchPage(2)));
            p.Controls.Add(st);
            return p;
        }

        // ==================== PAGE 1: VISUAL SCREEN GALLERY (255 = 17 x 15 + CRISP 2.5x PIXEL BEZEL) ====================
        Panel BuildScreensPage() {
            var p = new Panel { BackColor = BgCanvas };

            var top = MkCard(18, 14, 872, 54);
            _cmbCat = MkCombo(12, 14, 244);
            foreach (var k in LiveRenderers.CategoryKeys) _cmbCat.Items.Add(Loc.T(k));
            _cmbCat.SelectedIndexChanged += (s, e) => PopulateScreenList();
            _txtSearch = MkText(266, 15, 224);
            _txtSearch.HandleCreated += (s, e) => { try { SendMessage(_txtSearch.Handle, EM_SETCUEBANNER, (IntPtr)1, Loc.T("scr_search")); } catch { } };
            _txtSearch.TextChanged += (s, e) => PopulateScreenList();
            _btnFavToggle = MkBtn(Loc.T("scr_fav_add"), 500, 12, 138, 28, (s, e) => ToggleSelectedFavorite());
            top.Controls.AddRange(new Control[] { _cmbCat, _txtSearch, _btnFavToggle });
            top.Controls.Add(MkBtn("◀", 648, 12, 38, 28, (s, e) => StepVisibleList(-1)));
            top.Controls.Add(MkBtn(Loc.T("scr_rand"), 692, 12, 122, 28, (s, e) => PickRandomScreen()));
            top.Controls.Add(MkBtn("▶", 820, 12, 38, 28, (s, e) => StepVisibleList(1)));
            p.Controls.Add(top);

            var left = MkCard(18, 78, 430, 558);
            _pnlGallery = new FlowLayoutPanel {
                Location = new Point(6, 6), Size = new Size(418, 496), BackColor = BgInput,
                AutoScroll = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = true,
                Padding = new Padding(4)
            };
            _lblScreenFeat = new Label { Text = "...", Location = new Point(10, 508), Size = new Size(410, 44), Font = new Font("Segoe UI", 8.4f), ForeColor = Color.FromArgb(165, 220, 245) };
            left.Controls.Add(_pnlGallery); left.Controls.Add(_lblScreenFeat);
            p.Controls.Add(left);

            var bezel = MkCard(462, 78, 428, 304);
            _lblLiveMeta = MkAccentHdr("160×96 TFT CANLI ÖNİZLEME (2.5× — PİKSEL NETLİK)", 14, 10, 400, 18, 8.2f);
            _picLive = new PixelPictureBox { Location = new Point(14, 34), Size = new Size(400, 240) };
            _lblOverrideWarn = new Label { Text = "RAM Yayını • 0 Flash Aşınması • v13 OSD Kilitli", Location = new Point(14, 280), Size = new Size(400, 16), Font = new Font("Segoe UI", 7.8f, FontStyle.Bold), ForeColor = FgMuted, AutoEllipsis = true };
            bezel.Controls.Add(_lblLiveMeta); bezel.Controls.Add(_picLive); bezel.Controls.Add(_lblOverrideWarn);
            p.Controls.Add(bezel);

            var ctrl = MkCard(462, 392, 428, 244);
            _lblBrightVal = new Label { Text = Loc.T("scr_bright") + ": %" + _ctx.Cfg.BrightnessPct, Location = new Point(14, 16), Size = new Size(124, 20), ForeColor = FgText };
            _trkBright = new TrackBar { Location = new Point(142, 10), Width = 270, Minimum = 20, Maximum = 100, Value = _ctx.Cfg.BrightnessPct, TickStyle = TickStyle.None };
            _trkBright.ValueChanged += (s, e) => { _ctx.Cfg.BrightnessPct = _trkBright.Value; _ctx.Cfg.Save(); _lblBrightVal.Text = Loc.T("scr_bright") + ": %" + _trkBright.Value; _ctx.ForceRefreshFrame(); };
            ctrl.Controls.Add(_lblBrightVal); ctrl.Controls.Add(_trkBright);

            ctrl.Controls.Add(new Label { Text = Loc.T("scr_speed") + ":", Location = new Point(14, 58), Size = new Size(124, 20), ForeColor = FgMuted });
            _cmbRefresh = MkCombo(142, 54, 270);
            _cmbRefresh.Items.AddRange(new object[] { Loc.T("scr_spd_eco"), Loc.T("scr_spd_bal"), Loc.T("scr_spd_fast") });
            _cmbRefresh.SelectedIndex = _ctx.Cfg.RefreshPreset;
            _cmbRefresh.SelectedIndexChanged += (s, e) => { _ctx.Cfg.RefreshPreset = _cmbRefresh.SelectedIndex; _ctx.Cfg.Save(); };
            ctrl.Controls.Add(_cmbRefresh);

            _chkSlide = new CheckBox { Text = Loc.T("feat_slideshow") + " (s):", Location = new Point(14, 98), Size = new Size(216, 22), Checked = _ctx.Cfg.SlideshowEnabled, ForeColor = FgText };
            _chkSlide.CheckedChanged += (s, e) => { if (_suppressEvents) return; _ctx.Cfg.SlideshowEnabled = _chkSlide.Checked; _ctx.Cfg.Save(); };
            _numSlideSec = new NumericUpDown { Location = new Point(236, 96), Width = 64, Minimum = 5, Maximum = 300, Value = _ctx.Cfg.SlideshowSeconds, BackColor = BgInput, ForeColor = FgText };
            _numSlideSec.ValueChanged += (s, e) => { _ctx.Cfg.SlideshowSeconds = (int)_numSlideSec.Value; _ctx.Cfg.Save(); };
            ctrl.Controls.Add(_chkSlide); ctrl.Controls.Add(_numSlideSec);

            _chkAutoMedia = new CheckBox { Text = Loc.T("feat_auto_media"), Location = new Point(14, 136), Size = new Size(396, 22), Checked = _ctx.Cfg.AutoSpotify, ForeColor = Color.LightGreen };
            _chkAutoMedia.CheckedChanged += (s, e) => { if (_suppressEvents) return; _ctx.Cfg.AutoSpotify = _chkAutoMedia.Checked; _ctx.Cfg.Save(); };
            ctrl.Controls.Add(_chkAutoMedia);

            ctrl.Controls.Add(new Label { Text = Loc.T("scr_media_mode"), Location = new Point(14, 168), Size = new Size(124, 20), ForeColor = FgMuted });
            _cmbMediaMode = MkCombo(142, 164, 270);
            foreach (var sd in LiveRenderers.Screens)
                if (sd.CatKey == "cat_M" || sd.CatKey == "cat_K" || sd.SecCatKey == "cat_M") _cmbMediaMode.Items.Add(sd);
            for (int i = 0; i < _cmbMediaMode.Items.Count; i++) if (((ScreenDef)_cmbMediaMode.Items[i]).Id == _ctx.Cfg.SpotifyMode) { _cmbMediaMode.SelectedIndex = i; break; }
            if (_cmbMediaMode.SelectedIndex < 0 && _cmbMediaMode.Items.Count > 0) _cmbMediaMode.SelectedIndex = 0;
            _cmbMediaMode.SelectedIndexChanged += (s, e) => { var sd = _cmbMediaMode.SelectedItem as ScreenDef; if (sd != null) { _ctx.Cfg.SpotifyMode = sd.Id; _ctx.Cfg.Save(); } };
            ctrl.Controls.Add(_cmbMediaMode);

            ctrl.Controls.Add(new Label { Text = "TFT Zemin Tonu:", Location = new Point(14, 198), Size = new Size(124, 20), ForeColor = Color.FromArgb(145, 238, 222) });
            var cmbBackdrop = MkCombo(142, 194, 270);
            cmbBackdrop.Items.AddRange(LiveRenderers.TftBackdropNames);
            cmbBackdrop.SelectedIndex = Math.Max(0, Math.Min(LiveRenderers.TftBackdropNames.Length - 1, _ctx.Cfg.TftBackdropMode));
            cmbBackdrop.SelectedIndexChanged += (s, e) => {
                _ctx.Cfg.TftBackdropMode = cmbBackdrop.SelectedIndex;
                _ctx.State.TftBackdropMode = cmbBackdrop.SelectedIndex;
                _ctx.Cfg.Save();
                _ctx.ForceRefreshFrame();
                PopulateScreenList();
            };
            Tip(cmbBackdrop, "Eski ekranlardaki saf siyah arka planı renkli gradyana dönüştürerek TFT ışık sızmasını gizler.");
            ctrl.Controls.Add(cmbBackdrop);

            ctrl.Controls.Add(new Label { Text = "Not: v13 firmware bozuk ekranları kapatır; sadece OSD + Canlı Ekran çalışır.", Location = new Point(14, 223), Size = new Size(400, 16), Font = new Font("Segoe UI", 7.4f), ForeColor = FgMuted, AutoEllipsis = true });
            p.Controls.Add(ctrl);

            _cmbCat.SelectedIndex = 0;
            return p;
        }

            // ==================== PAGE 2: KEYBOARD, INLINE VISUAL RGB GALLERY (30 [YENİ]) & HARDWARE ====================
        Panel BuildRgbFnPage() {
            foreach (var oldBmp in _liveRgbThumbBmps) try { oldBmp.Dispose(); } catch { }
            _liveRgbThumbBmps.Clear();
            _liveRgbCards.Clear();

            var p = new Panel { BackColor = BgCanvas };
            var stage = MkCard(18, 10, 872, 200);

            // Top Toolbar on Interactive Keyboard Stage
            _chkFnLayer = new CheckBox { Text = "⚡ " + Loc.T("rgb_fn_toggle"), Location = new Point(12, 8), Size = new Size(150, 22), ForeColor = Color.Gold, Font = new Font("Segoe UI", 8.2f, FontStyle.Bold) };
            _chkFnMac = new CheckBox { Text = "Mac", Location = new Point(164, 8), Size = new Size(48, 22), ForeColor = FgMuted };
            Tip(_chkFnLayer, "Fn katmanı: Klavye üzerindeki Fn + tuş kısayollarını gösterir.");
            Tip(_chkFnMac, "Mac moduna göre Fn kısayol açıklamalarını gösterir.");
            _chkFnLayer.CheckedChanged += (s, e) => {
                _rgbKb.ShowFnLayer = _chkFnLayer.Checked;
                bool canPaint = !_chkFnLayer.Checked;
                if (_btnPaintWasd != null) _btnPaintWasd.Enabled = canPaint;
                if (_btnPaintArrows != null) _btnPaintArrows.Enabled = canPaint;
                if (_btnPaintAll != null) _btnPaintAll.Enabled = canPaint;
                if (_btnEraser != null) _btnEraser.Enabled = canPaint;
                _rgbKb.Invalidate();
            };
            _chkFnMac.CheckedChanged += (s, e) => { _rgbKb.MacFnPreview = _chkFnMac.Checked; _rgbKb.Invalidate(); };

            stage.Controls.Add(_chkFnLayer); stage.Controls.Add(_chkFnMac);
            _btnPaintWasd = MkBtn("WASD", 218, 6, 52, 24, (s, e) => PaintKeyGroup(new[] { 16, 31, 32, 33 }));
            _btnPaintArrows = MkBtn("Oklar", 274, 6, 48, 24, (s, e) => PaintKeyGroup(new[] { 57, 65, 66, 67 }));
            _btnPaintAll = MkBtn("Tümü", 326, 6, 48, 24, (s, e) => PaintAllKeys(_rgbColor));
            _btnEraser = MkBtn("Silgi", 378, 6, 46, 24, (s, e) => { _rgbKb.EraserMode = !_rgbKb.EraserMode; _btnEraser.ForeColor = _rgbKb.EraserMode ? Color.OrangeRed : Color.White; });
            Tip(_btnPaintWasd, "Tek tıkla W, A, S, D tuşlarını seçili renkle boya.");
            Tip(_btnPaintArrows, "Tek tıkla yön tuşlarını seçili renkle boya.");
            Tip(_btnPaintAll, "Tüm 68 tuşu seçili renkle boya.");
            Tip(_btnEraser, "Silgi modu: Tıkladığınız tuşun ışığını kapatır.");
            _cmbRgbColorway = MkCombo(430, 6, 108);
            _cmbRgbColorway.Items.AddRange(new object[] { "VGN × Subor", "Retro Cream", "Obsidian", "Polar White" });
            _cmbRgbColorway.SelectedIndex = Math.Max(0, Math.Min(3, _ctx.Cfg.KeyboardColorway));
            _cmbRgbColorway.SelectedIndexChanged += (s, e) => { if (!_suppressEvents) ApplyKeyboardColorway(_cmbRgbColorway.SelectedIndex); };
            Tip(_cmbRgbColorway, "Görsel klavye gövde/tuş takımı teması (fiziksel klavyeyi değiştirmez).");
            stage.Controls.AddRange(new Control[] { _btnPaintWasd, _btnPaintArrows, _btnPaintAll, _btnEraser, _cmbRgbColorway });
            _lblKbHover = MkAccentHdr("Tuşların üzerine gelin veya boyamak için tıklayın", 544, 10, 316, 18, 7.8f);
            _lblKbHover.TextAlign = ContentAlignment.MiddleRight; _lblKbHover.AutoEllipsis = true;
            stage.Controls.Add(_lblKbHover);

            _rgbKb = new VgnX68KeyboardControl { Location = new Point(88, 32), Size = new Size(696, 162), BackColor = BgCard, InteractivePaint = true, AccentColor = Accent, Colorway = (X68Colorway)_ctx.Cfg.KeyboardColorway };
            Array.Copy(_ctx.Cfg.PerKeyColors, _rgbKb.PerKeyColors, 68);
            _rgbKb.KeyHovered += idx => {
                if (idx < 0) { _lblKbHover.Text = _rgbKb.ShowFnLayer ? "Fn kombinasyonunu görmek için tuşun üzerine gelin" : "Tuşların üzerine gelin veya boyamak için tıklayın"; return; }
                var k = VgnX68Layout.Keys[idx];
                string fn = k.GetFnDesc(_rgbKb.MacFnPreview);
                _lblKbHover.Text = _rgbKb.ShowFnLayer
                    ? ("Fn + " + k.Label + " → " + (string.IsNullOrEmpty(fn) ? "(Normal)" : fn))
                    : string.Format("[{0}] {1} (LED #{2}){3}", idx, k.Label, k.LedIdx, string.IsNullOrEmpty(fn) ? "" : "  |  Fn: " + fn);
            };
            _rgbKb.KeyPainted += (idx, col) => {
                if (_ctx.Cfg.LiveRgbMode > 0) { _ctx.Cfg.LiveRgbMode = 0; if (_cmbLiveRgb != null) _cmbLiveRgb.SelectedIndex = 0; }
                uint hex = (uint)((col.R << 16) | (col.G << 8) | col.B);
                _ctx.Cfg.PerKeyColors[idx] = hex;
                if (_dashKb != null) { _dashKb.PerKeyColors[idx] = hex; _dashKb.Invalidate(); }
                if (_cmbRgbMode.SelectedIndex != 19) _cmbRgbMode.SelectedIndex = 19;
                _rgbKb.PreviewRgbMode = 19;
                _perKeyDirty = true;
            };
            stage.Controls.Add(_rgbKb);
            p.Controls.Add(stage);

            // Primary Hero Bar: Live Hub RGB (30 [YENİ] • Fn+Ins/Del/Oklar uyumlu!)
            var liveBar = MkCard(18, 216, 872, 46);
            liveBar.Controls.Add(MkAccentHdr("⚡ CANLI HUB RGB", 12, 5, 130, 15, 8.0f));
            _lblLiveRgbLockHint = new Label { Text = "Fn+Ins: Mod • Fn+Del: Aç/Kapat • Fn+↑↓: Parlaklık • Fn+←→: Hız", Location = new Point(146, 5), Size = new Size(712, 15), ForeColor = Color.LimeGreen, Font = new Font("Segoe UI", 7.3f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            liveBar.Controls.Add(_lblLiveRgbLockHint);

            _cmbLiveRgb = MkCombo(12, 21, 212);
            _cmbLiveRgb.Items.AddRange(LiveRgbEngine.ModeNames);
            _cmbLiveRgb.SelectedIndex = Math.Max(0, Math.Min(LiveRgbEngine.ModeNames.Length - 1, _ctx.Cfg.LiveRgbMode));
            Tip(_cmbLiveRgb, "Aktif Canlı Hub RGB modu (50 [YENİ] animasyon • alttaki kartlardan tek tıkla seçebilirsiniz).");
            _cmbLiveRgb.SelectedIndexChanged += (s, e) => {
                if (_suppressEvents) return;
                _ctx.Cfg.LiveRgbMode = _cmbLiveRgb.SelectedIndex;
                _ctx.ClearLiveRgbForceOff();
                _ctx.Cfg.Save();
                SyncLiveRgbLockUi();
                foreach (var c in _liveRgbCards) c.Invalidate();
                if (_ctx.Cfg.LiveRgbMode > 0) {
                    _rgbKb.PreviewRgbMode = 19;
                    if (_dashKb != null) _dashKb.PreviewRgbMode = 19;
                    _lblRgbStatus.Text = "Canlı RGB aktif! Dahili RGB kilitli.";
                } else {
                    ApplyStaticPreviewFromSnapshot(_ctx.LastHwParamsSnapshot);
                    _lblRgbStatus.Text = "Canlı RGB kapalı. Dahili RGB aktif.";
                }
            };
            liveBar.Controls.Add(_cmbLiveRgb);
            var bPrev = MkBtn("◄", 229, 20, 26, 22, (s, e) => { int n = LiveRgbEngine.ModeNames.Length; _cmbLiveRgb.SelectedIndex = (_cmbLiveRgb.SelectedIndex <= 1) ? (n - 1) : (_cmbLiveRgb.SelectedIndex - 1); });
            var bRand = MkBtn("↻", 258, 20, 28, 22, (s, e) => { _cmbLiveRgb.SelectedIndex = 1 + _rng.Next(LiveRgbEngine.ModeNames.Length - 1); });
            var bNext = MkBtn("►", 289, 20, 26, 22, (s, e) => { int n = LiveRgbEngine.ModeNames.Length; _cmbLiveRgb.SelectedIndex = (_cmbLiveRgb.SelectedIndex >= n - 1) ? 1 : (_cmbLiveRgb.SelectedIndex + 1); });
            var bPwr  = MkBtn("Aç/Kapa", 319, 20, 56, 22, (s, e) => _ctx.ToggleLiveRgbPower());
            Tip(bPrev, "Önceki Canlı RGB moduna geç.");
            Tip(bRand, "Rastgele bir Canlı RGB modu seç.");
            Tip(bNext, "Sonraki Canlı RGB moduna geç.");
            Tip(bPwr, "Canlı RGB ışıklarını anında kapatır veya geri açar (Global kısayol: Ctrl+Alt+L).");
            liveBar.Controls.Add(bPrev); liveBar.Controls.Add(bRand); liveBar.Controls.Add(bNext); liveBar.Controls.Add(bPwr);

            _chkLiveRgbOverlay = new CheckBox { Text = "Kilit Işığı", Location = new Point(378, 22), Size = new Size(86, 18), Checked = _ctx.Cfg.LiveRgbStatusOverlay, ForeColor = Color.Gold, Font = new Font("Segoe UI", 7.8f, FontStyle.Bold) };
            _chkLiveRgbOverlay.CheckedChanged += (s, e) => { _ctx.Cfg.LiveRgbStatusOverlay = _chkLiveRgbOverlay.Checked; _ctx.Cfg.Save(); };
            Tip(_chkLiveRgbOverlay, "WinLock açıkken WIN tuşunu kırmızı, CapsLock açıkken CAPS tuşunu beyaz yakar.");
            liveBar.Controls.Add(_chkLiveRgbOverlay);

            _lblLiveRgbSpeedV = new Label { Text = "Hız:" + _ctx.Cfg.LiveRgbSpeed, Location = new Point(470, 23), Size = new Size(38, 16), ForeColor = FgMuted, Font = new Font("Consolas", 7.8f, FontStyle.Bold) };
            _trkLiveRgbSpeed = new FlatSlider(510, 21, 102, 1, 5, Math.Max(1, Math.Min(5, _ctx.Cfg.LiveRgbSpeed)), Accent);
            _trkLiveRgbSpeed.ValueChanged += (s, e) => { if (_suppressEvents) return; _ctx.Cfg.LiveRgbSpeed = _trkLiveRgbSpeed.Value; _lblLiveRgbSpeedV.Text = "Hız:" + _trkLiveRgbSpeed.Value; _ctx.Cfg.Save(); };
            Tip(_trkLiveRgbSpeed, "Canlı RGB animasyon hızı (1 = yavaş, 5 = hızlı). Klavyede Fn+←/→ ile de değişir.");
            liveBar.Controls.Add(_lblLiveRgbSpeedV); liveBar.Controls.Add(_trkLiveRgbSpeed);

            _lblLiveRgbBrightV = new Label { Text = "%" + _ctx.Cfg.LiveRgbBrightnessPct, Location = new Point(622, 23), Size = new Size(40, 16), ForeColor = Color.White, Font = new Font("Consolas", 7.8f, FontStyle.Bold) };
            _trkLiveRgbBright = new FlatSlider(664, 21, 194, 25, 100, Math.Max(25, Math.Min(100, _ctx.Cfg.LiveRgbBrightnessPct)), Accent);
            _trkLiveRgbBright.ValueChanged += (s, e) => { if (_suppressEvents) return; _ctx.ClearLiveRgbForceOff(); _ctx.Cfg.LiveRgbBrightnessPct = _trkLiveRgbBright.Value; _lblLiveRgbBrightV.Text = "%" + _trkLiveRgbBright.Value; _ctx.Cfg.Save(); };
            Tip(_trkLiveRgbBright, "Canlı RGB parlaklığı (%25–%100). Klavyede Fn+↑/↓ ile de değişir.");
            liveBar.Controls.Add(_lblLiveRgbBrightV); liveBar.Controls.Add(_trkLiveRgbBright);
            p.Controls.Add(liveBar);

            // INLINE Scrollable 3-Column BIG Visual RGB Gallery (Zero popup windows — pick directly on page!)
            var galCard = MkCard(18, 268, 872, 222);
            _pnlLiveRgbGallery = new FlowLayoutPanel {
                Location = new Point(4, 4), Size = new Size(864, 214),
                BackColor = BgInput, AutoScroll = true,
                FlowDirection = FlowDirection.LeftToRight, WrapContents = true,
                Padding = new Padding(6)
            };
            uint[] frame68 = new uint[68];
            float[] eq = new float[16];
            for (int i = 0; i < 16; i++) eq[i] = (float)(0.25 + 0.68 * Math.Abs(Math.Sin(i * 0.7)));
            LiveRgbEngine.TriggerKeyRipple(0x47);
            for (int m = 0; m < LiveRgbEngine.ModeNames.Length; m++) {
                int modeIdx = m;
                var bmp = new Bitmap(250, 68);
                _liveRgbThumbBmps.Add(bmp);
                using (var g = Graphics.FromImage(bmp)) {
                    g.Clear(Color.FromArgb(14, 18, 28));
                    if (modeIdx == 0) { for (int k = 0; k < 68; k++) frame68[k] = 0x263044u; }
                    else { LiveRgbEngine.RenderFrame(modeIdx, 1.25, 1.0, false, false, false, 58, 65, eq, frame68); }
                    const float unit = 14.8f;
                    for (int k = 0; k < 68; k++) {
                        var kd = VgnX68Layout.Keys[k];
                        uint rgb = frame68[k];
                        Color c = Color.FromArgb((int)((rgb >> 16) & 0xFF), (int)((rgb >> 8) & 0xFF), (int)(rgb & 0xFF));
                        using (var br = new SolidBrush(c)) g.FillRectangle(br, 3f + (float)kd.X * unit, 4f + (float)kd.Y * 12.2f, (float)kd.W * unit - 1.5f, 10.6f);
                    }
                }
                var card = new Panel { Size = new Size(268, 96), Margin = new Padding(5, 4, 5, 4), BackColor = BgCard, Cursor = Cursors.Hand };
                card.Paint += (s, e) => {
                    bool sel = (_ctx.Cfg.LiveRgbMode == modeIdx);
                    using (var pen = new Pen(sel ? Accent : Border, sel ? 2.4f : 1f))
                        e.Graphics.DrawRectangle(pen, 1, 1, card.Width - 2, card.Height - 2);
                };
                var pic = new PictureBox { Location = new Point(9, 5), Size = new Size(250, 68), Image = bmp, SizeMode = PictureBoxSizeMode.Normal, Cursor = Cursors.Hand };
                string shortName = LiveRgbEngine.ModeNames[modeIdx].Replace(" • [YENİ]", "");
                var lbl = new Label { Text = shortName, Location = new Point(8, 75), Size = new Size(252, 17), ForeColor = FgText, Font = new Font("Segoe UI", 8.0f, FontStyle.Bold), AutoEllipsis = true, UseMnemonic = false, Cursor = Cursors.Hand };
                EventHandler pick = (s, e) => { _cmbLiveRgb.SelectedIndex = modeIdx; };
                card.Click += pick; pic.Click += pick; lbl.Click += pick;
                Tip(pic, "Tıkla ve uygula: " + LiveRgbEngine.ModeNames[modeIdx]);
                card.Controls.Add(pic); card.Controls.Add(lbl);
                _liveRgbCards.Add(card);
                _pnlLiveRgbGallery.Controls.Add(card);
            }
            galCard.Controls.Add(_pnlLiveRgbGallery);
            p.Controls.Add(galCard);

            // Bottom Row (Compact, Modern, Balanced • y=496, h=142)
            // Col 1: Legacy Built-in Hardware RGB (Auto-locked when Live RGB is ON!)
            var col1 = MkCard(18, 496, 304, 142);
            col1.Controls.Add(MkAccentHdr("DAHİLİ KLAVYE RGB (YEDEK / ESKİ)", 10, 8, 284, 16, 7.8f));
            _cmbRgbMode = MkCombo(10, 28, 284);
            _cmbRgbMode.Items.AddRange(new object[] {
                "00 • Işıklar Kapalı (Off)",
                "01 • Klasik Sütun Dalga",
                "02 • Akıcı Renk Nehri",
                "03 • Sabit / Saf Tek Renk",
                "04 • Spektrum Döngüsü",
                "05 • Çapraz Neon Tarama",
                "06 • Merkezden Nabız Dalgası",
                "07 • Tuş Tepkili Işık (Reaktif)",
                "08 • Tuş Dalga Halkası",
                "09 • Satır Geçiş Dalgası",
                "10 • Gece Yıldız Işıltısı",
                "11 • Gökkuşağı Yıldızlar",
                "12 • Süzülen Bulut Akışı",
                "13 • Neon Yağmur Damlaları",
                "14 • Yılan Takibi (Snake)",
                "15 • Yumuşak Nefes Alma",
                "16 • Hızlı Yazım Parlaması",
                "17 • 4-Renk Dönen Halka",
                "18 • Tepkili Girdap",
                "19 • ★ Özel Tek Tuş Haritası",
                "20 • Dahili Ses Senkronu"
            });
            _cmbRgbMode.SelectedIndex = 0;
            _cmbRgbMode.SelectedIndexChanged += (s, e) => {
                if (_suppressEvents || _ctx.Cfg.LiveRgbMode > 0) return;
                _rgbKb.PreviewRgbMode = _cmbRgbMode.SelectedIndex;
                if (_dashKb != null) { _dashKb.PreviewRgbMode = 0; _dashKb.Invalidate(); }
                _rgbKb.Invalidate();
            };
            col1.Controls.Add(_cmbRgbMode);

            _cmbRgbDir = MkCombo(10, 56, 134);
            _cmbRgbDir.Items.AddRange(new object[] { "Sol → Sağ", "Sağ → Sol" });
            _cmbRgbDir.SelectedIndex = 0;
            _cmbRgbDir.SelectedIndexChanged += (s, e) => { bool rev = _cmbRgbDir.SelectedIndex == 1; _rgbKb.PreviewRgbReverse = rev; if (_dashKb != null) _dashKb.PreviewRgbReverse = rev; };
            _chkRgbRainbow = new CheckBox { Text = "Gökkuşağı", Location = new Point(152, 58), Size = new Size(100, 18), Checked = true, Font = new Font("Segoe UI", 8.0f) };
            _chkRgbRainbow.CheckedChanged += (s, e) => { _rgbKb.PreviewRgbRainbow = _chkRgbRainbow.Checked; _rgbKb.Invalidate(); };
            col1.Controls.Add(_cmbRgbDir); col1.Controls.Add(_chkRgbRainbow);

            _lblRgbBrightV = new Label { Text = "P:4", Location = new Point(10, 84), Size = new Size(26, 16), Font = new Font("Consolas", 7.8f) };
            _trkRgbBright = new FlatSlider(36, 81, 108, 0, 4, 4, Accent);
            _trkRgbBright.ValueChanged += (s, e) => { _lblRgbBrightV.Text = "P:" + _trkRgbBright.Value; _rgbKb.PreviewRgbBright = _trkRgbBright.Value; _rgbKb.Invalidate(); };
            _lblRgbSpeedV = new Label { Text = "H:2", Location = new Point(152, 84), Size = new Size(26, 16), Font = new Font("Consolas", 7.8f) };
            _trkRgbSpeed = new FlatSlider(178, 81, 114, 0, 4, 2, Accent);
            _trkRgbSpeed.ValueChanged += (s, e) => { _lblRgbSpeedV.Text = "H:" + _trkRgbSpeed.Value; _rgbKb.PreviewRgbSpeed = 4 - _trkRgbSpeed.Value; };
            col1.Controls.AddRange(new Control[] { _lblRgbBrightV, _trkRgbBright, _lblRgbSpeedV, _trkRgbSpeed });

            _btnRgbRead = MkBtn("Klavyeden Oku", 10, 106, 138, 28, (s, e) => ReadRgbAndHwFromKeyboard());
            _btnRgbApply = MkBtn("Dahili RGB Uygula", 156, 106, 138, 28, (s, e) => ApplyRgbOnlyToKeyboard(), true);
            Tip(_btnRgbRead, "Klavyenin dahili RGB ve donanım ayarlarını okur.");
            Tip(_btnRgbApply, "Eski dahili RGB modunu klavye hafızasına yazar (Canlı Hub RGB'yi kapatır).");
            _lblRgbStatus = new Label { Visible = false };
            col1.Controls.Add(_btnRgbRead); col1.Controls.Add(_btnRgbApply);
            p.Controls.Add(col1);

            // Col 2: Color Palette & Per-Key Brush
            var col2 = MkCard(334, 496, 266, 142);
            col2.Controls.Add(MkAccentHdr("TEK TUŞ BOYAMA & PALET", 10, 8, 246, 16, 7.8f));
            _pnlBrushSwatch = new Panel { Location = new Point(10, 28), Size = new Size(44, 24), BackColor = _rgbColor, BorderStyle = BorderStyle.FixedSingle };
            col2.Controls.Add(_pnlBrushSwatch);
            var btnPickCol = MkBtn("Özel Renk...", 60, 27, 194, 26, (s, e) => {
                using (var cd = new ColorDialog { Color = _rgbColor }) { if (cd.ShowDialog() == DialogResult.OK) SetActiveColor(cd.Color); }
            });
            Tip(btnPickCol, "İstediğiniz özel rengi seçip üstteki klavyede tuşları tek tek boyayabilirsiniz.");
            col2.Controls.Add(btnPickCol);
            Color[] sws = {
                Color.FromArgb(0,212,255), Color.FromArgb(234,86,48), Color.FromArgb(30,215,96), Color.White,
                Color.FromArgb(255,140,0), Color.FromArgb(165,70,255), Color.FromArgb(255,225,0), Color.Crimson
            };
            for (int i = 0; i < sws.Length; i++) {
                Color c = sws[i];
                var b = new Button { Location = new Point(10 + (i % 4) * 62, 58 + (i / 4) * 22), Size = new Size(56, 19), FlatStyle = FlatStyle.Flat, BackColor = c, Cursor = Cursors.Hand };
                b.FlatAppearance.BorderColor = Color.DimGray;
                b.Click += (s, e) => SetActiveColor(c);
                col2.Controls.Add(b);
            }
            _btnRgbSavePerKey = MkBtn("Tek Tuş Haritasını Kaydet (Mod 19)", 10, 106, 246, 28, (s, e) => {
                if (X68Ota.IsFlashing) return;
                _ctx.Cfg.Save();
                uint[] snap = (uint[])_ctx.Cfg.PerKeyColors.Clone();
                ThreadPool.QueueUserWorkItem(_ => {
                    bool ok = X68Hid.SavePerKeyRgbMode19(snap);
                    if (IsHandleCreated && !IsDisposed) BeginInvoke((Action)(() => _lblLiveRgbLockHint.Text = ok ? "✓ Tek tuş RGB haritası klavyeye kaydedildi!" : "✗ Klavyeye yazılamadı!"));
                });
            }, true);
            Tip(_btnRgbSavePerKey, "Boyadığınız 68 tuşluk özel renk haritasını klavyeye kalıcı kaydeder (Mod 19).");
            col2.Controls.Add(_btnRgbSavePerKey);
            p.Controls.Add(col2);

            // Col 3: Real Hardware Params64 Features
            var col3 = MkCard(612, 496, 278, 142);
            col3.Controls.Add(MkAccentHdr("DONANIM AYARLARI (SENKRON)", 10, 8, 258, 16, 7.8f));
            _chkHwWinLock = new CheckBox { Text = "Win Kilidi", Location = new Point(10, 28), Size = new Size(88, 20), Font = new Font("Segoe UI", 8.0f) };
            _chkHwWasd    = new CheckBox { Text = "WASD↔Ok", Location = new Point(100, 28), Size = new Size(86, 20), Font = new Font("Segoe UI", 8.0f) };
            _chkHwNkro    = new CheckBox { Text = "NKRO", Location = new Point(190, 28), Size = new Size(72, 20), Checked = true, Font = new Font("Segoe UI", 8.0f) };
            Tip(_chkHwWinLock, "Windows tuşunu kilitler (oyunlarda yanlışlıkla basmayı önler).");
            Tip(_chkHwWasd, "WASD ile yön tuşlarının yerini değiştirir.");
            Tip(_chkHwNkro, "Aynı anda sınırsız tuş algılama (N-Key Rollover).");
            col3.Controls.AddRange(new Control[] { _chkHwWinLock, _chkHwWasd, _chkHwNkro });

            col3.Controls.Add(new Label { Text = "OS Modu:", Location = new Point(10, 56), Size = new Size(64, 18), ForeColor = FgMuted, Font = new Font("Segoe UI", 8.0f) });
            _cmbHwOs = MkCombo(78, 53, 188); _cmbHwOs.Items.AddRange(new object[] { "Windows", "macOS" }); _cmbHwOs.SelectedIndex = 0;
            col3.Controls.Add(_cmbHwOs);

            col3.Controls.Add(new Label { Text = "Debounce:", Location = new Point(10, 82), Size = new Size(64, 18), ForeColor = FgMuted, Font = new Font("Segoe UI", 8.0f) });
            _cmbHwDebounce = MkCombo(78, 79, 188);
            _cmbHwDebounce.Items.AddRange(new object[] { "0 — En Hızlı (Espor)", "1 — Dengeli", "2 — Kararlı", "4 — Çift Tık Koruma" });
            _cmbHwDebounce.SelectedIndex = 0;
            Tip(_cmbHwDebounce, "Tuş tepki gecikmesi (düşük = daha hızlı, yüksek = çift basım önler).");
            col3.Controls.Add(_cmbHwDebounce);

            var btnApplyHw = MkBtn("Donanım Ayarlarını Uygula", 10, 106, 256, 28, (s, e) => ApplyHwOnlyToKeyboard());
            Tip(btnApplyHw, "Sadece donanım ayarlarını uygular; aktif RGB modunu bozmaz.");
            col3.Controls.Add(btnApplyHw);
            p.Controls.Add(col3);

            SyncLiveRgbLockUi();
            return p;
        }

        public void SyncLiveRgbControlsFromCfg() {
            if (IsDisposed) return;
            _suppressEvents = true;
            try {
                if (_cmbLiveRgb != null && _ctx.Cfg.LiveRgbMode >= 0 && _ctx.Cfg.LiveRgbMode < _cmbLiveRgb.Items.Count)
                    _cmbLiveRgb.SelectedIndex = _ctx.Cfg.LiveRgbMode;
                if (_trkLiveRgbSpeed != null) {
                    int spd = Math.Max(1, Math.Min(5, _ctx.Cfg.LiveRgbSpeed));
                    _trkLiveRgbSpeed.Value = spd;
                    if (_lblLiveRgbSpeedV != null) _lblLiveRgbSpeedV.Text = "Hız:" + spd;
                }
                if (_trkLiveRgbBright != null) {
                    int br = Math.Max(25, Math.Min(100, _ctx.Cfg.LiveRgbBrightnessPct));
                    _trkLiveRgbBright.Value = br;
                    if (_lblLiveRgbBrightV != null) _lblLiveRgbBrightV.Text = "%" + br;
                }
                foreach (var c in _liveRgbCards) c.Invalidate();
            } finally {
                _suppressEvents = false;
            }
        }

        void SyncLiveRgbLockUi() {
            bool liveOn = _ctx.Cfg.LiveRgbMode > 0;
            bool hwRgbEnabled = !liveOn;
            if (_cmbRgbMode != null) _cmbRgbMode.Enabled = hwRgbEnabled;
            if (_cmbRgbDir != null) _cmbRgbDir.Enabled = hwRgbEnabled;
            if (_trkRgbBright != null) _trkRgbBright.Enabled = hwRgbEnabled;
            if (_trkRgbSpeed != null) _trkRgbSpeed.Enabled = hwRgbEnabled;
            if (_chkRgbRainbow != null) _chkRgbRainbow.Enabled = hwRgbEnabled;
            if (_btnRgbApply != null) _btnRgbApply.Enabled = hwRgbEnabled;
            if (_btnRgbSavePerKey != null) _btnRgbSavePerKey.Enabled = hwRgbEnabled;
            if (_lblLiveRgbLockHint != null) {
                _lblLiveRgbLockHint.Text = liveOn
                    ? "🔒 Ctrl+Alt+L: Işık Aç/Kapat • Fn+Ins: Mod • Fn+↑↓: Parlaklık • Fn+←→: Hız"
                    : "● Canlı RGB kapalı — alttan 50 [YENİ] animasyondan birine tıklayın";
                _lblLiveRgbLockHint.ForeColor = liveOn ? Color.LimeGreen : FgMuted;
            }
        }

        void ApplyStaticPreviewFromSnapshot(byte[] d) {
            if (_rgbKb == null) return;
            if (_ctx.Cfg.LiveRgbMode > 0) return;
            if (d == null) {
                _rgbKb.PreviewRgbMode = 0; _rgbKb.Invalidate();
                if (_dashKb != null) { _dashKb.PreviewRgbMode = 0; _dashKb.Invalidate(); }
                return;
            }
            Color showCol = Color.FromArgb(d[6], d[7], d[8]);
            int mode = d[1], br = Math.Min(4, (int)d[2]);
            // Only show honest static base color on Dashboard (no fake rainbow animations!)
            _rgbKb.PreviewRgbBright = br;
            _rgbKb.PreviewStaticColor = showCol;
            _rgbKb.PreviewRgbRainbow = false;
            _rgbKb.PreviewRgbMode = (mode == 0 || br == 0) ? 0 : (mode == 19 ? 19 : 3);
            _rgbKb.Invalidate();
            if (_dashKb != null) {
                _dashKb.PreviewRgbBright = br;
                _dashKb.PreviewStaticColor = showCol;
                _dashKb.PreviewRgbRainbow = false;
                _dashKb.PreviewRgbMode = (mode == 0 || br == 0) ? 0 : (mode == 19 ? 19 : 3);
                _dashKb.Invalidate();
            }
        }

        public void SyncHwParamsToUi(byte[] d, bool syncFlags = true, bool syncRgb = true) {
            if (d == null || IsDisposed || _suppressEvents) return;
            _suppressEvents = true;
            try {
                if (syncFlags) {
                    if (_chkHwWasd != null) _chkHwWasd.Checked = d[19] != 0;
                    if (_chkHwNkro != null) _chkHwNkro.Checked = d[20] != 0;
                    if (_chkHwWinLock != null) _chkHwWinLock.Checked = d[21] != 0;
                    if (_cmbHwOs != null) _cmbHwOs.SelectedIndex = d[27] == 0 ? 0 : 1;
                    if (_cmbHwDebounce != null) _cmbHwDebounce.SelectedIndex = d[44] >= 4 ? 3 : d[44] >= 2 ? 2 : d[44] >= 1 ? 1 : 0;
                    if (_rgbKb != null) _rgbKb.WinLockLedOn = d[21] != 0;
                    if (_dashKb != null) _dashKb.WinLockLedOn = d[21] != 0;
                }

                // Only sync built-in RGB controls when hardware RGB actually CHANGED and Live Hub RGB is OFF!
                if (syncRgb && _ctx.Cfg.LiveRgbMode == 0) {
                    if (_cmbRgbMode != null && d[1] < _cmbRgbMode.Items.Count) _cmbRgbMode.SelectedIndex = d[1];
                    if (_trkRgbBright != null) _trkRgbBright.Value = Math.Min(4, (int)d[2]);
                    if (_trkRgbSpeed != null) _trkRgbSpeed.Value = Math.Max(0, Math.Min(4, 4 - (int)d[3]));
                    if (_cmbRgbDir != null) _cmbRgbDir.SelectedIndex = d[4] == 0 ? 0 : 1;
                    if (_chkRgbRainbow != null) _chkRgbRainbow.Checked = d[5] != 0;
                    ApplyStaticPreviewFromSnapshot(d);
                }
                if (_rgbKb != null) _rgbKb.Invalidate();
                if (_dashKb != null) _dashKb.Invalidate();
            } finally {
                _suppressEvents = false;
            }
        }

        void SetActiveColor(Color c) {
            _rgbColor = c; _pnlBrushSwatch.BackColor = c; _chkRgbRainbow.Checked = false;
            _rgbKb.PreviewStaticColor = c; _rgbKb.PaintBrushColor = c; _rgbKb.EraserMode = false;
            if (_btnEraser != null) _btnEraser.ForeColor = Color.White;
            if (_dashKb != null) { _dashKb.PreviewStaticColor = c; _dashKb.Invalidate(); }
            _rgbKb.Invalidate();
        }
        void PaintKeyGroup(int[] indices) {
            uint hex = (uint)((_rgbColor.R << 16) | (_rgbColor.G << 8) | _rgbColor.B);
            foreach (int i in indices) {
                _ctx.Cfg.PerKeyColors[i] = hex; _rgbKb.PerKeyColors[i] = hex;
                if (_dashKb != null) _dashKb.PerKeyColors[i] = hex;
            }
            _cmbRgbMode.SelectedIndex = 19; _rgbKb.PreviewRgbMode = 19; _rgbKb.Invalidate();
            if (_dashKb != null) _dashKb.Invalidate();
            _perKeyDirty = true;
        }
        void PaintAllKeys(Color c) {
            uint hex = (uint)((c.R << 16) | (c.G << 8) | c.B);
            for (int i = 0; i < 68; i++) {
                _ctx.Cfg.PerKeyColors[i] = hex; _rgbKb.PerKeyColors[i] = hex;
                if (_dashKb != null) _dashKb.PerKeyColors[i] = hex;
            }
            _cmbRgbMode.SelectedIndex = 19; _rgbKb.PreviewRgbMode = 19; _rgbKb.Invalidate();
            if (_dashKb != null) _dashKb.Invalidate();
            _perKeyDirty = true;
        }

        void ReadRgbAndHwFromKeyboard() {
            if (X68Ota.IsFlashing) return;
            _lblRgbStatus.Text = "Klavyeden okunuyor...";
            ThreadPool.QueueUserWorkItem(_ => {
                byte[] d = X68Hid.ReadParams64();
                if (!IsHandleCreated || IsDisposed) return;
                BeginInvoke((Action)(() => {
                    if (d == null) { _lblRgbStatus.Text = "Okunamadı (klavye bağlı değil)."; return; }
                    _rgbLoadedOnce = true;
                    if (d[1] < _cmbRgbMode.Items.Count) _cmbRgbMode.SelectedIndex = d[1];
                    _trkRgbBright.Value = Math.Min(4, (int)d[2]);
                    _trkRgbSpeed.Value = Math.Max(0, Math.Min(4, 4 - (int)d[3]));
                    _cmbRgbDir.SelectedIndex = d[4] == 0 ? 0 : 1;
                    _chkRgbRainbow.Checked = d[5] != 0;
                    // Guard against washed-out factory gray-blue (e.g. AA AA B5) that breaks Rainbow vibrancy!
                    Color rawCol = Color.FromArgb(d[6], d[7], d[8]);
                    _rgbColor = (rawCol.GetSaturation() < 0.30f) ? Color.FromArgb(0, 212, 255) : rawCol;
                    _pnlBrushSwatch.BackColor = _rgbColor;
                    _rgbKb.PreviewStaticColor = _rgbColor; _rgbKb.PaintBrushColor = _rgbColor;
                    if (_dashKb != null) { _dashKb.PreviewStaticColor = _rgbColor; _dashKb.WinLockLedOn = d[21] != 0; _dashKb.Invalidate(); }
                    _rgbKb.WinLockLedOn = d[21] != 0; _rgbKb.Invalidate();
                    _chkHwWasd.Checked = d[19] != 0;
                    _chkHwNkro.Checked = d[20] != 0;
                    _chkHwWinLock.Checked = d[21] != 0;
                    _cmbHwOs.SelectedIndex = d[27] == 0 ? 0 : 1;
                    _ctx.UpdateHwFlags(d[21] != 0, d[27] != 0);
                    _cmbHwDebounce.SelectedIndex = d[44] >= 4 ? 3 : d[44] >= 2 ? 2 : d[44] >= 1 ? 1 : 0;
                    _lblRgbStatus.Text = "✓ Tüm RGB ve donanım ayarları okundu (Mod " + d[1] + ").";
                }));
            });
        }

        void ApplyRgbOnlyToKeyboard() {
            if (X68Ota.IsFlashing) return;
            // Applying a built-in hardware RGB mode turns off Live Hub RGB override cleanly
            if (_ctx.Cfg.LiveRgbMode > 0) {
                _ctx.Cfg.LiveRgbMode = 0; _ctx.Cfg.Save();
                _suppressEvents = true; if (_cmbLiveRgb != null) _cmbLiveRgb.SelectedIndex = 0; _suppressEvents = false;
            }
            int mode = _cmbRgbMode.SelectedIndex, dir = _cmbRgbDir.SelectedIndex, br = _trkRgbBright.Value, fwSpd = 4 - _trkRgbSpeed.Value;
            bool rb = _chkRgbRainbow.Checked; Color col = _rgbColor;
            uint[] pkSnap = (uint[])_ctx.Cfg.PerKeyColors.Clone();
            _lblRgbStatus.Text = "RGB ayarları yazılıyor...";
            ThreadPool.QueueUserWorkItem(_ => {
                bool ok;
                if (mode == 19) {
                    // SavePerKeyRgbMode19 sends cmd 0x13 internally before writing Mode 19
                    ok = X68Hid.SavePerKeyRgbMode19(pkSnap);
                } else {
                    // Exit Mode 19 live RAM override (cmd 0x13) first so standard effects display!
                    X68Hid.ExitPerKeyLiveRam();
                    byte[] d = X68Hid.ReadParams64(); ok = false;
                    if (d != null) {
                        // Force full-saturation base color when Rainbow is ON so firmware never displays pale gray!
                        Color sendCol = (rb && col.GetSaturation() < 0.30f) ? Color.FromArgb(0, 212, 255) : col;
                        d[1] = (byte)mode; d[2] = (byte)br; d[3] = (byte)fwSpd;
                        d[4] = (byte)(dir == 0 ? 0x00 : 0xFF); d[5] = (byte)(rb ? 0xFF : 0x00);
                        d[6] = sendCol.R; d[7] = sendCol.G; d[8] = sendCol.B; d[33] = 0;
                        ok = X68Hid.WriteParams64(d);
                    }
                }
                if (IsHandleCreated && !IsDisposed) BeginInvoke((Action)(() => _lblRgbStatus.Text = ok ? "✓ RGB efekti klavyeye uygulandı!" : "✗ Klavyeye yazılamadı!"));
            });
        }

        void ApplyHwOnlyToKeyboard() {
            if (X68Ota.IsFlashing) return;
            bool wl = _chkHwWinLock.Checked, wasd = _chkHwWasd.Checked, nkro = _chkHwNkro.Checked;
            byte os = (byte)(_cmbHwOs.SelectedIndex == 0 ? 0x00 : 0xFF);
            byte deb = (byte)(_cmbHwDebounce.SelectedIndex == 3 ? 4 : _cmbHwDebounce.SelectedIndex);
            _lblRgbStatus.Text = "Donanım ayarları yazılıyor...";
            ThreadPool.QueueUserWorkItem(_ => {
                byte[] d = X68Hid.ReadParams64(); bool ok = false;
                if (d != null) {
                    d[19] = (byte)(wasd ? 0xFF : 0x00); d[20] = (byte)(nkro ? 0xFF : 0x00);
                    d[21] = (byte)(wl ? 0xFF : 0x00); d[27] = os; d[33] = 0; d[44] = deb;
                    ok = X68Hid.WriteParams64(d);
                }
                if (IsHandleCreated && !IsDisposed) BeginInvoke((Action)(() => {
                    if (ok) {
                        _ctx.UpdateHwFlags(wl, os != 0);
                        _rgbKb.WinLockLedOn = wl; _rgbKb.Invalidate();
                        if (_dashKb != null) { _dashKb.WinLockLedOn = wl; _dashKb.Invalidate(); }
                    }
                    _lblRgbStatus.Text = ok ? "✓ Donanım ayarları uygulandı (RGB korunur)!" : "✗ Klavyeye yazılamadı!";
                }));
            });
        }

        // ==================== PAGE 3: ULTRA-SIMPLE UNIVERSAL PLUG-AND-PLAY SENSORS + WEATHER + TOOLS ====================
        Panel BuildSensorsWeatherPage() {
            var p = new Panel { BackColor = BgCanvas };

            // Top: Clean Plug-and-Play Universal Hardware Monitor Card (Simple by default, expandable Advanced Drawer!)
            var sens = MkCard(18, 14, 872, 266);
            sens.Controls.Add(MkAccentHdr("DONANIM İZLEME — TAK-ÇALIŞTIR EVRENSEL SENSÖRLER (OTOMATİK)", 14, 10, 580, 18, 8.8f));
            _btnToggleAdvSensors = MkBtn("Gelişmiş Liste ▾", 614, 6, 118, 26, (s, e) => {
                _pnlAdvSensors.Visible = !_pnlAdvSensors.Visible;
                _btnToggleAdvSensors.Text = _pnlAdvSensors.Visible ? "Gelişmiş Liste ▴" : "Gelişmiş Liste ▾";
            });
            sens.Controls.Add(_btnToggleAdvSensors);
            sens.Controls.Add(MkBtn("↻ " + Loc.T("btn_refresh"), 738, 6, 120, 26, (s, e) => {
                _lblSensStatus.Text = "Sensörler yeniden taranıyor...";
                ThreadPool.QueueUserWorkItem(_ => {
                    CpuSensor.ResetWmiBackoff(); CpuSensor.PollTempOnce();
                    if (IsHandleCreated && !IsDisposed) BeginInvoke((Action)(() => { RefreshSensorPickerList(); _lblSensStatus.Text = "✓ Sensörler güncellendi!"; }));
                });
            }));

            // 3 Friendly Human-Readable Live Status Tiles (Zero technical jargon!)
            var sc1 = MkCard(14, 38, 276, 82);
            sc1.Controls.Add(new Label { Text = "CPU SICAKLIK & KULLANIM", Location = new Point(10, 6), Size = new Size(256, 16), Font = new Font("Segoe UI", 7.6f, FontStyle.Bold), ForeColor = Color.Cyan });
            _lblSensCpuCard = new Label { Text = "Algılanıyor...", Location = new Point(10, 24), Size = new Size(256, 50), Font = new Font("Segoe UI", 9.2f, FontStyle.Bold), ForeColor = FgText };
            sc1.Controls.Add(_lblSensCpuCard); sens.Controls.Add(sc1);

            var sc2 = MkCard(298, 38, 276, 82);
            sc2.Controls.Add(new Label { Text = "GPU (NVIDIA / AMD / INTEL)", Location = new Point(10, 6), Size = new Size(256, 16), Font = new Font("Segoe UI", 7.6f, FontStyle.Bold), ForeColor = Color.LimeGreen });
            _lblSensGpuCard = new Label { Text = "Algılanıyor...", Location = new Point(10, 24), Size = new Size(256, 50), Font = new Font("Segoe UI", 9.2f, FontStyle.Bold), ForeColor = FgText };
            sc2.Controls.Add(_lblSensGpuCard); sens.Controls.Add(sc2);

            var sc3 = MkCard(582, 38, 276, 82);
            sc3.Controls.Add(new Label { Text = "RAM, AĞ & KLAVYE PİLİ", Location = new Point(10, 6), Size = new Size(256, 16), Font = new Font("Segoe UI", 7.6f, FontStyle.Bold), ForeColor = Color.MediumPurple });
            _lblSensRamCard = new Label { Text = "Algılanıyor...", Location = new Point(10, 24), Size = new Size(256, 50), Font = new Font("Segoe UI", 9.2f, FontStyle.Bold), ForeColor = FgText };
            sc3.Controls.Add(_lblSensRamCard); sens.Controls.Add(sc3);

            // Simple 2-Dropdown Row (Default = Automatic Recommended!)
            sens.Controls.Add(new Label { Text = Loc.T("sens_cpu_src"), Location = new Point(14, 134), Size = new Size(134, 20), ForeColor = FgText });
            _cmbCpuSrc = MkCombo(152, 130, 316);
            _cmbCpuSrc.SelectedIndexChanged += (s, e) => {
                if (_suppressEvents) return;
                var opt = _cmbCpuSrc.SelectedItem as SensorOption;
                if (opt != null) { _ctx.Cfg.CpuTempSourceId = opt.Id; CpuSensor.PreferredCpuSourceId = opt.Id; _ctx.Cfg.Save(); _lblSensStatus.Text = "✓ CPU kaynağı: " + opt.DisplayName; }
            };
            sens.Controls.Add(_cmbCpuSrc);

            sens.Controls.Add(new Label { Text = Loc.T("sens_gpu_src"), Location = new Point(482, 134), Size = new Size(124, 20), ForeColor = FgText });
            _cmbGpuSrc = MkCombo(610, 130, 248);
            _cmbGpuSrc.Items.AddRange(new object[] { "Otomatik (Önerilen)", "NVIDIA (NVML)", "HWiNFO / LibreHM", "Windows Evrensel (AMD/Intel/NV)" });
            _cmbGpuSrc.SelectedIndex = _ctx.Cfg.GpuSourceId == "nvml" ? 1 : _ctx.Cfg.GpuSourceId == "ext" ? 2 : _ctx.Cfg.GpuSourceId == "pdh" ? 3 : 0;
            _cmbGpuSrc.SelectedIndexChanged += (s, e) => {
                string[] ids = { "auto", "nvml", "ext", "pdh" };
                _ctx.Cfg.GpuSourceId = ids[_cmbGpuSrc.SelectedIndex]; CpuSensor.PreferredGpuSourceId = _ctx.Cfg.GpuSourceId; _ctx.Cfg.Save();
                _lblSensStatus.Text = "✓ GPU kaynağı güncellendi.";
            };
            sens.Controls.Add(_cmbGpuSrc);

            // Friendly 1-Click Beginner Helper Bar (Clear Ring0/Anti-cheat note + full button names!)
            _pnlCpuHelpBar = MkCard(14, 166, 844, 62);
            _pnlCpuHelpBar.Controls.Add(new Label {
                Text = "💡 Windows, çekirdek sürücüsü (Ring0) olmadan CPU sıcaklığını vermez. Anti-cheat güvenliği için sürücü gömülmez; isteğe bağlı ücretsiz LibreHardwareMonitor veya HWiNFO64 (Shared Memory) açmanız yeterlidir.",
                Location = new Point(10, 6), Size = new Size(510, 50), Font = new Font("Segoe UI", 7.8f), ForeColor = Color.FromArgb(220, 232, 248)
            });
            _pnlCpuHelpBar.Controls.Add(MkBtn("⬇ LibreHardwareMonitor", 528, 14, 186, 32, (s, e) => { try { Process.Start(new ProcessStartInfo("https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/releases") { UseShellExecute = true }); } catch { } }));
            _pnlCpuHelpBar.Controls.Add(MkBtn("⬇ HWiNFO64", 722, 14, 112, 32, (s, e) => { try { Process.Start(new ProcessStartInfo("https://www.hwinfo.com/download/") { UseShellExecute = true }); } catch { } }));
            sens.Controls.Add(_pnlCpuHelpBar);

            // Hidden-by-default Advanced Raw Sensor Drawer (Click any row to select it directly!)
            _pnlAdvSensors = new Panel { Location = new Point(14, 38), Size = new Size(844, 190), BackColor = BgCard, Visible = false };
            _lstSensors = new ListBox { Location = new Point(0, 0), Size = new Size(844, 190), BackColor = BgInput, ForeColor = FgText, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Consolas", 8.6f) };
            _lstSensors.SelectedIndexChanged += (s, e) => {
                if (_suppressEvents) return;
                var opt = _lstSensors.SelectedItem as SensorOption;
                if (opt != null) {
                    _ctx.Cfg.CpuTempSourceId = opt.Id; CpuSensor.PreferredCpuSourceId = opt.Id; _ctx.Cfg.Save();
                    for (int i = 0; i < _cmbCpuSrc.Items.Count; i++) {
                        var co = _cmbCpuSrc.Items[i] as SensorOption;
                        if (co != null && co.Id == opt.Id) { _suppressEvents = true; _cmbCpuSrc.SelectedIndex = i; _suppressEvents = false; break; }
                    }
                    _lblSensStatus.Text = "✓ Seçildi: " + opt.DisplayName;
                }
            };
            _pnlAdvSensors.Controls.Add(_lstSensors);
            sens.Controls.Add(_pnlAdvSensors);
            _pnlAdvSensors.BringToFront();

            _lblSensStatus = new Label { Text = "✓ Otomatik algılama aktif — hiçbir ayar yapmadan çalışır.", Location = new Point(14, 238), Size = new Size(844, 18), ForeColor = Color.LimeGreen, Font = new Font("Segoe UI", 8.2f) };
            sens.Controls.Add(_lblSensStatus);
            p.Controls.Add(sens);

            // Bottom Left: Worldwide Open-Meteo City Search (Enter key works + never silently overwrites!)
            var wea = MkCard(18, 294, 418, 342);
            wea.Controls.Add(MkAccentHdr(Loc.T("wea_title"), 14, 12, 390, 18, 8.6f));
            _lblWeaActive = new Label { Text = "Aktif Konum: " + _ctx.Cfg.WeatherCity, Location = new Point(14, 38), Size = new Size(390, 20), ForeColor = Color.Orange, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            wea.Controls.Add(_lblWeaActive);
            _txtCityQuery = MkText(14, 66, 274, _ctx.Cfg.WeatherCity);
            _txtCityQuery.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; SearchCityAsync(); } };
            wea.Controls.Add(_txtCityQuery);
            wea.Controls.Add(MkBtn("🔍 " + Loc.T("wea_search_btn"), 296, 64, 106, 26, (s, e) => SearchCityAsync(), true));
            _cmbCityResults = MkCombo(14, 102, 388);
            _cmbCityResults.SelectedIndexChanged += (s, e) => {
                if (_suppressEvents) return;
                var c = _cmbCityResults.SelectedItem as GeoCityResult;
                if (c != null) {
                    _ctx.Cfg.WeatherCity = c.Name + (string.IsNullOrEmpty(c.Admin1) || c.Admin1 == c.Name ? "" : ", " + c.Admin1);
                    _ctx.Cfg.WeatherLat = c.Latitude; _ctx.Cfg.WeatherLon = c.Longitude;
                    _ctx.Cfg.Save(); _ctx.ApplyConfigToState(); ExtraSensors.ForceWeatherRefresh();
                    _lblWeaActive.Text = string.Format(CultureInfo.InvariantCulture, "✓ Konum: {0} ({1:F2}, {2:F2})", _ctx.Cfg.WeatherCity, c.Latitude, c.Longitude);
                }
            };
            wea.Controls.Add(_cmbCityResults);
            wea.Controls.Add(new Label { Text = "Şehir yazıp Enter'a veya 'Şehir Ara'ya basın, ardından listeden şehrinizi seçin.", Location = new Point(14, 140), Size = new Size(388, 42), Font = new Font("Segoe UI", 8.2f), ForeColor = FgMuted });

            var presets = new[] {
                Tuple.Create("Şahinbey, Gaziantep", 37.0594, 37.3825), Tuple.Create("İstanbul", 41.0082, 28.9784),
                Tuple.Create("Ankara", 39.9334, 32.8597), Tuple.Create("İzmir", 38.4237, 27.1428),
                Tuple.Create("London", 51.5074, -0.1278), Tuple.Create("Tokyo", 35.6895, 139.6917)
            };
            for (int i = 0; i < presets.Length; i++) {
                var pr = presets[i];
                wea.Controls.Add(MkBtn(pr.Item1.Split(',')[0], 14 + (i % 3) * 131, 196 + (i / 3) * 38, 124, 30, (s, e) => {
                    _ctx.Cfg.WeatherCity = pr.Item1; _ctx.Cfg.WeatherLat = pr.Item2; _ctx.Cfg.WeatherLon = pr.Item3;
                    _ctx.Cfg.Save(); _ctx.ApplyConfigToState(); ExtraSensors.ForceWeatherRefresh();
                    _lblWeaActive.Text = "✓ Aktif Konum: " + pr.Item1;
                }));
            }
            wea.Controls.Add(MkBtn("↻ Hava Verisini Şimdi Güncelle", 14, 286, 388, 36, (s, e) => { ExtraSensors.ForceWeatherRefresh(); _lblWeaActive.Text = "↻ Hava verisi yenileniyor (" + _ctx.Cfg.WeatherCity + ")..."; }));
            p.Controls.Add(wea);

            // Bottom Right: Productivity Tools (Own status label + Dynamic Start/Stop button!)
            var tl = MkCard(450, 294, 440, 342);
            tl.Controls.Add(MkAccentHdr(Loc.T("tools_title"), 14, 12, 410, 18, 8.6f));

            // Compact Pomodoro Tab Pointer Banner (Full Pomodoro Studio moved to its own top-level tab!)
            tl.Controls.Add(MkBtn("🍅 Pomodoro & Odak Sekmesini Aç →", 14, 38, 412, 34, (s, e) => SwitchPage(3), true));
            tl.Controls.Add(new Label { Text = "Görev listesi, günlük hedef, göz molası ve tüm kısayollar yeni Pomodoro sekmesinde.", Location = new Point(14, 78), Size = new Size(412, 18), ForeColor = FgMuted, Font = new Font("Segoe UI", 7.8f) });

            _lblSwLive = new Label { Text = "Kronometre: 00:00.0", Location = new Point(14, 112), Size = new Size(194, 20), Font = new Font("Consolas", 9.5f, FontStyle.Bold), ForeColor = Color.Cyan };
            tl.Controls.Add(_lblSwLive);
            _btnSwToggle = MkBtn("Başlat", 214, 108, 68, 28, (s, e) => _ctx.SwToggle());
            tl.Controls.Add(_btnSwToggle);
            tl.Controls.Add(MkBtn("Tur", 288, 108, 62, 28, (s, e) => _ctx.SwLap()));
            tl.Controls.Add(MkBtn("Sıfırla", 356, 108, 70, 28, (s, e) => _ctx.SwReset()));

            tl.Controls.Add(new Label { Text = "Yapışkan Not:", Location = new Point(14, 152), Size = new Size(96, 20), ForeColor = FgMuted });
            _txtNote = MkText(114, 149, 312, _ctx.Cfg.StickyNote); tl.Controls.Add(_txtNote);

            tl.Controls.Add(new Label { Text = "Geri Sayım:", Location = new Point(14, 188), Size = new Size(96, 20), ForeColor = FgMuted });
            _txtCdLabel = MkText(114, 185, 146, _ctx.Cfg.CountdownLabel);
            DateTime cdDt; if (!DateTime.TryParseExact(_ctx.Cfg.CountdownDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out cdDt)) cdDt = DateTime.Now.AddDays(30);
            _dtpCd = new DateTimePicker { Location = new Point(268, 184), Width = 158, Format = DateTimePickerFormat.Short, Value = cdDt };
            tl.Controls.Add(_txtCdLabel); tl.Controls.Add(_dtpCd);

            tl.Controls.Add(new Label { Text = "Motivasyon Sözü:", Location = new Point(14, 224), Size = new Size(96, 20), ForeColor = FgMuted });
            _txtQuote = MkText(114, 221, 312, _ctx.Cfg.QuoteText); tl.Controls.Add(_txtQuote);

            tl.Controls.Add(MkBtn("💾 NOT / GERİ SAYIM / SÖZ KAYDET", 14, 260, 412, 36, (s, e) => {
                _ctx.Cfg.StickyNote = _txtNote.Text.Trim(); _ctx.Cfg.CountdownLabel = _txtCdLabel.Text.Trim();
                _ctx.Cfg.CountdownDate = _dtpCd.Value.ToString("yyyy-MM-dd"); _ctx.Cfg.QuoteText = _txtQuote.Text.Trim();
                _ctx.Cfg.Save(); _ctx.ApplyConfigToState(); _lblToolsStatus.Text = "✓ Kaydedildi ve P01–P06 ekranlarına uygulandı!";
            }, true));
            _lblToolsStatus = new Label { Text = "P01–P06 ve kombine ekranlarla canlı senkronize çalışır.", Location = new Point(14, 304), Size = new Size(412, 28), Font = new Font("Segoe UI", 8f), ForeColor = Color.LimeGreen };
            tl.Controls.Add(_lblToolsStatus);
            p.Controls.Add(tl);

            RefreshSensorPickerList();
            return p;
        }

        // ==================== PAGE 3: DEDICATED POMODORO & FOCUS STUDIO ====================
        Panel BuildPomodoroPage() {
            var p = new Panel { BackColor = BgCanvas };

            // Left Hero Timer & Controls Card
            var hero = MkCard(18, 18, 490, 616);
            hero.Controls.Add(MkAccentHdr("◉ POMODORO & DERİN ODAK STÜDYOSU", 18, 14, 450, 20, 9.5f));
            _lblPomoPhaseBadge = new Label { Text = "ODAKLAN", Location = new Point(18, 48), Size = new Size(454, 28), TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = Color.Coral, BackColor = Color.FromArgb(30, 38, 56) };
            hero.Controls.Add(_lblPomoPhaseBadge);

            _lblPomoLive = new Label { Text = "25:00", Location = new Point(18, 86), Size = new Size(454, 92), TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Consolas", 48f, FontStyle.Bold), ForeColor = Color.White };
            hero.Controls.Add(_lblPomoLive);

            _lblPomoGoalStatus = new Label { Text = "Bugün: 0 / 8 Tur (0 dk)", Location = new Point(18, 184), Size = new Size(454, 24), TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 9.2f, FontStyle.Bold), ForeColor = Color.LimeGreen };
            hero.Controls.Add(_lblPomoGoalStatus);

            _btnPomoToggle = MkBtn("▶ BAŞLAT", 18, 224, 222, 46, (s, e) => _ctx.PomoToggle(), true);
            _btnPomoToggle.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            hero.Controls.Add(_btnPomoToggle);
            hero.Controls.Add(MkBtn("▶ Başlat + P01 Ekranı", 250, 224, 222, 46, (s, e) => _ctx.PomoStartWithScreen()));
            hero.Controls.Add(MkBtn("» Atla (Odak/Mola)", 18, 282, 146, 36, (s, e) => _ctx.PomoSkip()));
            hero.Controls.Add(MkBtn("+5 Dk Ekle", 172, 282, 146, 36, (s, e) => _ctx.PomoAddMinutes(5)));
            hero.Controls.Add(MkBtn("↺ Sıfırla", 326, 282, 146, 36, (s, e) => _ctx.PomoReset()));
            hero.Controls.Add(MkBtn("▣ P01 Ekranına Geç / Dön", 18, 328, 454, 34, (s, e) => _ctx.PomoJumpToScreen()));

            // Presets
            hero.Controls.Add(new Label { Text = "Hızlı Hazır Modlar:", Location = new Point(18, 378), Size = new Size(200, 18), ForeColor = FgMuted, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold) });
            hero.Controls.Add(MkBtn("15 / 3 dk", 18, 400, 108, 32, (s, e) => _ctx.PomoApplyPreset(15, 3, 10)));
            hero.Controls.Add(MkBtn("25 / 5 dk", 133, 400, 108, 32, (s, e) => _ctx.PomoApplyPreset(25, 5, 15)));
            hero.Controls.Add(MkBtn("50 / 10 dk", 248, 400, 108, 32, (s, e) => _ctx.PomoApplyPreset(50, 10, 20)));
            hero.Controls.Add(MkBtn("90 / 20 dk", 363, 400, 109, 32, (s, e) => _ctx.PomoApplyPreset(90, 20, 30)));

            // Duration Inputs
            hero.Controls.Add(new Label { Text = "Odak (dk)", Location = new Point(18, 448), Size = new Size(100, 18), ForeColor = FgMuted, Font = new Font("Segoe UI", 8f) });
            _numPomo = new NumericUpDown { Location = new Point(18, 468), Width = 96, Minimum = 1, Maximum = 120, Value = _ctx.Cfg.PomodoroMinutes, BackColor = BgInput, ForeColor = FgText };
            _numPomo.ValueChanged += (s, e) => { if (!_suppressEvents) { _ctx.Cfg.PomodoroMinutes = (int)_numPomo.Value; _ctx.Cfg.Save(); _ctx.ApplyConfigToState(); } };
            hero.Controls.Add(new Label { Text = "Kısa Mola (dk)", Location = new Point(133, 448), Size = new Size(100, 18), ForeColor = FgMuted, Font = new Font("Segoe UI", 8f) });
            _numPomoBrk = new NumericUpDown { Location = new Point(133, 468), Width = 96, Minimum = 1, Maximum = 60, Value = _ctx.Cfg.PomodoroBreakMinutes, BackColor = BgInput, ForeColor = FgText };
            _numPomoBrk.ValueChanged += (s, e) => { if (!_suppressEvents) { _ctx.Cfg.PomodoroBreakMinutes = (int)_numPomoBrk.Value; _ctx.Cfg.Save(); } };
            hero.Controls.Add(new Label { Text = "Uzun Mola (dk)", Location = new Point(248, 448), Size = new Size(100, 18), ForeColor = FgMuted, Font = new Font("Segoe UI", 8f) });
            _numPomoLong = new NumericUpDown { Location = new Point(248, 468), Width = 96, Minimum = 1, Maximum = 60, Value = _ctx.Cfg.PomodoroLongBreakMinutes, BackColor = BgInput, ForeColor = FgText };
            _numPomoLong.ValueChanged += (s, e) => { if (!_suppressEvents) { _ctx.Cfg.PomodoroLongBreakMinutes = (int)_numPomoLong.Value; _ctx.Cfg.Save(); } };
            hero.Controls.Add(new Label { Text = "Günlük Hedef", Location = new Point(363, 448), Size = new Size(100, 18), ForeColor = FgMuted, Font = new Font("Segoe UI", 8f) });
            _numPomoGoal = new NumericUpDown { Location = new Point(363, 468), Width = 96, Minimum = 1, Maximum = 24, Value = _ctx.Cfg.PomodoroDailyGoal, BackColor = BgInput, ForeColor = FgText };
            _numPomoGoal.ValueChanged += (s, e) => { if (!_suppressEvents) { _ctx.Cfg.PomodoroDailyGoal = (int)_numPomoGoal.Value; _ctx.Cfg.Save(); } };
            hero.Controls.AddRange(new Control[] { _numPomo, _numPomoBrk, _numPomoLong, _numPomoGoal });

            // Extra Study Options
            _chkPomoAuto = new CheckBox { Text = "Otomatik Sonraki Faza Geç", Checked = _ctx.Cfg.PomodoroAutoStartNext, Location = new Point(18, 514), Size = new Size(220, 22), ForeColor = FgText };
            _chkPomoAuto.CheckedChanged += (s, e) => { _ctx.Cfg.PomodoroAutoStartNext = _chkPomoAuto.Checked; _ctx.Cfg.Save(); };
            _chkPomoSound = new CheckBox { Text = "Faz Bitiminde Sesli Uyarı", Checked = _ctx.Cfg.PomodoroSound, Location = new Point(248, 514), Size = new Size(220, 22), ForeColor = FgText };
            _chkPomoSound.CheckedChanged += (s, e) => { _ctx.Cfg.PomodoroSound = _chkPomoSound.Checked; _ctx.Cfg.Save(); };
            _chkEyeBreak = new CheckBox { Text = "20-20-20 Göz Molası Hatırlatıcı (Her 20 dk Toast)", Checked = _ctx.Cfg.EyeBreakReminder, Location = new Point(18, 544), Size = new Size(440, 22), ForeColor = Color.Cyan };
            _chkEyeBreak.CheckedChanged += (s, e) => { _ctx.Cfg.EyeBreakReminder = _chkEyeBreak.Checked; _ctx.Cfg.Save(); };
            hero.Controls.AddRange(new Control[] { _chkPomoAuto, _chkPomoSound, _chkEyeBreak });

            hero.Controls.Add(MkBtn("Günlük Sayacı Sıfırla", 18, 574, 454, 30, (s, e) => { _ctx.Cfg.PomodoroTodayDone = 0; _ctx.Cfg.PomodoroTodayDate = DateTime.Now.ToString("yyyy-MM-dd"); _ctx.Cfg.Save(); }));
            p.Controls.Add(hero);

            // Top Right Card: Clear Global Shortcuts Cheat-Sheet (Always visible!)
            var sc = MkCard(522, 18, 368, 224);
            sc.Controls.Add(MkAccentHdr("⌨ GLOBAL KISAYOLLAR (UYGULAMA ARKADAYKEN)", 14, 12, 340, 18, 8.2f));
            string[] keys = { "Ctrl + Alt + P", "Ctrl + Alt + Shift + P", "Ctrl + Alt + Shift + S", "Ctrl + Alt + Shift + A", "Ctrl + Alt + Shift + R" };
            string[] descs = { "Başlat / Duraklat", "P01 Ekranına Geç / Dön", "Sonraki Faza Atla (Odak/Mola)", "+5 Dakika Ekle", "Sayacı Sıfırla" };
            for (int i = 0; i < keys.Length; i++) {
                int y = 42 + i * 34;
                sc.Controls.Add(new Label { Text = keys[i], Location = new Point(14, y), Size = new Size(156, 24), Font = new Font("Consolas", 8.2f, FontStyle.Bold), ForeColor = Color.Gold, BackColor = Color.FromArgb(26, 34, 52), TextAlign = ContentAlignment.MiddleCenter });
                sc.Controls.Add(new Label { Text = descs[i], Location = new Point(178, y + 3), Size = new Size(178, 20), Font = new Font("Segoe UI", 8.2f), ForeColor = FgText });
            }
            p.Controls.Add(sc);

            // Bottom Right Card: Quick Focus Task List (Persisted in config_v4.ini!)
            var tk = MkCard(522, 256, 368, 378);
            tk.Controls.Add(MkAccentHdr("✓ HIZLI ODAK GÖREV LİSTESİ (TO-DO)", 14, 12, 340, 18, 8.5f));
            _txtNewTask = MkText(14, 40, 260, "");
            _txtNewTask.HandleCreated += (s, e) => { try { SendMessage(_txtNewTask.Handle, EM_SETCUEBANNER, (IntPtr)1, "Yeni görev yaz ve Enter'a bas..."); } catch { } };
            Action addTask = () => {
                string t = _txtNewTask.Text.Trim();
                if (t.Length == 0) return;
                _ctx.Cfg.FocusTasks.Add(t);
                _lstFocusTasks.Items.Add(t, false);
                _txtNewTask.Text = "";
                _ctx.Cfg.Save();
            };
            _txtNewTask.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; addTask(); } };
            tk.Controls.Add(_txtNewTask);
            tk.Controls.Add(MkBtn("Ekle", 282, 38, 72, 26, (s, e) => addTask(), true));

            _lstFocusTasks = new CheckedListBox { Location = new Point(14, 76), Size = new Size(340, 242), BackColor = BgInput, ForeColor = FgText, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 9.0f), CheckOnClick = true };
            foreach (var item in _ctx.Cfg.FocusTasks) _lstFocusTasks.Items.Add(item, false);
            tk.Controls.Add(_lstFocusTasks);

            tk.Controls.Add(MkBtn("Seçili Sil", 14, 328, 164, 34, (s, e) => {
                if (_lstFocusTasks.SelectedIndex < 0) return;
                int si = _lstFocusTasks.SelectedIndex;
                _lstFocusTasks.Items.RemoveAt(si);
                if (si < _ctx.Cfg.FocusTasks.Count) _ctx.Cfg.FocusTasks.RemoveAt(si);
                _ctx.Cfg.Save();
            }));
            tk.Controls.Add(MkBtn("Tamamlananları Temizle", 188, 328, 166, 34, (s, e) => {
                for (int i = _lstFocusTasks.Items.Count - 1; i >= 0; i--) {
                    if (_lstFocusTasks.GetItemChecked(i)) {
                        _lstFocusTasks.Items.RemoveAt(i);
                        if (i < _ctx.Cfg.FocusTasks.Count) _ctx.Cfg.FocusTasks.RemoveAt(i);
                    }
                }
                _ctx.Cfg.Save();
            }));
            p.Controls.Add(tk);

            return p;
        }

        public void SyncPomoControlsFromConfig() {
            if (_numPomo == null) return;
            _suppressEvents = true;
            _numPomo.Value = Math.Max(_numPomo.Minimum, Math.Min(_numPomo.Maximum, _ctx.Cfg.PomodoroMinutes));
            if (_numPomoBrk != null) _numPomoBrk.Value = Math.Max(_numPomoBrk.Minimum, Math.Min(_numPomoBrk.Maximum, _ctx.Cfg.PomodoroBreakMinutes));
            if (_numPomoLong != null) _numPomoLong.Value = Math.Max(_numPomoLong.Minimum, Math.Min(_numPomoLong.Maximum, _ctx.Cfg.PomodoroLongBreakMinutes));
            if (_numPomoGoal != null) _numPomoGoal.Value = Math.Max(_numPomoGoal.Minimum, Math.Min(_numPomoGoal.Maximum, _ctx.Cfg.PomodoroDailyGoal));
            _suppressEvents = false;
        }

        void RefreshSensorPickerList() {
            var list = CpuSensor.GetDetectedCpuSourcesSnapshot();
            _suppressEvents = true;
            _lstSensors.Items.Clear();
            _cmbCpuSrc.Items.Clear();
            var autoOpt = new SensorOption { Id = "auto", Provider = "Auto", DisplayName = "Otomatik (En İyi Kaynak — Önerilen)" };
            _cmbCpuSrc.Items.Add(autoOpt);
            int selIdx = 0;
            if (list.Count == 0) _lstSensors.Items.Add("(Henüz CPU sıcaklık sensörü yok — LibreHardwareMonitor veya HWiNFO64 çalıştırın)");
            foreach (var o in list) {
                _lstSensors.Items.Add(o);
                int idx = _cmbCpuSrc.Items.Add(o);
                if (string.Equals(o.Id, _ctx.Cfg.CpuTempSourceId, StringComparison.OrdinalIgnoreCase)) selIdx = idx;
            }
            _cmbCpuSrc.SelectedIndex = selIdx;
            _suppressEvents = false;
        }

        void SearchCityAsync() {
            string q = _txtCityQuery.Text.Trim(); if (q.Length < 2) return;
            _lblWeaActive.Text = "Aranıyor: " + q + "...";
            ThreadPool.QueueUserWorkItem(_ => {
                var res = ExtraSensors.SearchCities(q, Loc.LangCode(Loc.Current));
                if (IsHandleCreated && !IsDisposed) BeginInvoke((Action)(() => {
                    _suppressEvents = true;
                    _cmbCityResults.Items.Clear();
                    foreach (var c in res) _cmbCityResults.Items.Add(c);
                    _suppressEvents = false;
                    if (_cmbCityResults.Items.Count > 0) {
                        _lblWeaActive.Text = string.Format("{0} sonuç bulundu — aşağıdan seçin!", _cmbCityResults.Items.Count);
                        _cmbCityResults.DroppedDown = true;
                    } else _lblWeaActive.Text = "Şehir bulunamadı: " + q;
                }));
            });
        }

        // ==================== PAGE 5: ALL EXTRA FEATURES (ON/OFF TOGGLES + TOAST/IDLE SETTINGS) ====================
        Panel BuildFeaturesTogglesPage() {
            var p = new Panel { BackColor = BgCanvas };
            var hdr = MkCard(18, 12, 872, 44);
            hdr.Controls.Add(MkAccentHdr(Loc.T("feat_header"), 14, 12, 720, 20, 9.2f));
            hdr.Controls.Add(MkBtn("🔔 Test Toast", 748, 8, 112, 28, (s, e) => _ctx.TriggerTestToast(), true));
            p.Controls.Add(hdr);

            var scroll = new Panel { Location = new Point(18, 64), Size = new Size(872, 572), BackColor = BgCanvas, AutoScroll = true };
            int y = 0;
            var subToastChks = new List<CheckBox>();
            Func<string, string, bool, Action<bool>, CheckBox> addToggle = (titleKey, descKey, initVal, onSet) => {
                var card = MkCard(0, y, 846, 52);
                var chk = new CheckBox { Text = Loc.T(titleKey), Location = new Point(12, 6), Size = new Size(820, 20), Checked = initVal, Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = initVal ? Color.White : FgMuted };
                chk.CheckedChanged += (s, e) => { chk.ForeColor = chk.Checked ? Color.White : FgMuted; onSet(chk.Checked); _ctx.Cfg.Save(); };
                var lbl = new Label { Text = Loc.T(descKey), Location = new Point(30, 28), Size = new Size(804, 18), Font = new Font("Segoe UI", 8f), ForeColor = FgMuted, AutoEllipsis = true };
                card.Controls.Add(chk); card.Controls.Add(lbl);
                scroll.Controls.Add(card);
                y += 58;
                return chk;
            };

            var chkToastMaster = addToggle("feat_toast_master", "feat_toast_desc", _ctx.Cfg.EnableToasts, v => {
                _ctx.Cfg.EnableToasts = v;
                foreach (var sc in subToastChks) sc.Enabled = v;
            });
            subToastChks.Add(addToggle("feat_toast_vol",  "feat_toast_vol_d",  _ctx.Cfg.ToastVolume,        v => _ctx.Cfg.ToastVolume = v));
            subToastChks.Add(addToggle("feat_toast_mic",  "feat_toast_mic_d",  _ctx.Cfg.ToastMicMute,       v => _ctx.Cfg.ToastMicMute = v));
            subToastChks.Add(addToggle("feat_toast_lock", "feat_toast_lock_d", _ctx.Cfg.ToastLockKeys,      v => _ctx.Cfg.ToastLockKeys = v));
            subToastChks.Add(addToggle("feat_toast_prof", "feat_toast_prof_d", _ctx.Cfg.ToastProfileSwitch, v => _ctx.Cfg.ToastProfileSwitch = v));
            subToastChks.Add(addToggle("feat_toast_pwr",  "feat_toast_pwr_d",  _ctx.Cfg.ToastPowerBattery,  v => _ctx.Cfg.ToastPowerBattery = v));
            foreach (var sc in subToastChks) sc.Enabled = _ctx.Cfg.EnableToasts;

            // Toast Timing & Position + Idle Minutes Card (Previously hidden config values!)
            var tuneCard = MkCard(0, y, 846, 52);
            tuneCard.Controls.Add(new Label { Text = "Toast Süresi (sn):", Location = new Point(14, 16), Size = new Size(116, 20), ForeColor = FgText });
            var numToastSec = new NumericUpDown { Location = new Point(132, 14), Width = 62, DecimalPlaces = 1, Increment = 0.5m, Minimum = 1.5m, Maximum = 5.0m, Value = (decimal)Math.Max(1.5, Math.Min(5.0, _ctx.Cfg.ToastDurationMs / 1000.0)), BackColor = BgInput, ForeColor = FgText };
            numToastSec.ValueChanged += (s, e) => { _ctx.Cfg.ToastDurationMs = (int)(numToastSec.Value * 1000m); _ctx.Cfg.Save(); };
            var chkToastPos = new CheckBox { Text = "Alt Kenara Sabitle (Alt/Üst)", Location = new Point(214, 15), Size = new Size(210, 22), Checked = _ctx.Cfg.ToastBottomDock, ForeColor = FgText };
            chkToastPos.CheckedChanged += (s, e) => { _ctx.Cfg.ToastBottomDock = chkToastPos.Checked; _ctx.Cfg.Save(); };
            tuneCard.Controls.Add(new Label { Text = "Boşta Kısma Süresi (dk):", Location = new Point(450, 16), Size = new Size(156, 20), ForeColor = FgText });
            var numIdleMin = new NumericUpDown { Location = new Point(610, 14), Width = 62, Minimum = 1, Maximum = 60, Value = Math.Max(1, Math.Min(60, _ctx.Cfg.IdleDimMinutes)), BackColor = BgInput, ForeColor = FgText };
            numIdleMin.ValueChanged += (s, e) => { _ctx.Cfg.IdleDimMinutes = (int)numIdleMin.Value; _ctx.Cfg.Save(); };
            tuneCard.Controls.AddRange(new Control[] { numToastSec, chkToastPos, numIdleMin });
            scroll.Controls.Add(tuneCard);
            y += 58;

            addToggle("feat_statusbar",    "feat_statusbar_d",  _ctx.Cfg.ShowStatusBar,       v => { _ctx.Cfg.ShowStatusBar = v; _ctx.ForceRefreshFrame(); });
            addToggle("feat_toast_hw",     "feat_toast_hw_d",   _ctx.Cfg.ToastHwModes,        v => _ctx.Cfg.ToastHwModes = v);
            var barPosCard = MkCard(0, y, 846, 44);
            var chkBarTop = new CheckBox { Text = "Durum Şeridini Üst Kenara Al (İşaretsiz = Alt Kenar)", Location = new Point(14, 12), Size = new Size(460, 22), Checked = _ctx.Cfg.StatusBarTop, ForeColor = FgText };
            chkBarTop.CheckedChanged += (s, e) => { _ctx.Cfg.StatusBarTop = chkBarTop.Checked; _ctx.Cfg.Save(); _ctx.ForceRefreshFrame(); };
            barPosCard.Controls.Add(chkBarTop);
            scroll.Controls.Add(barPosCard);
            y += 50;

            addToggle("feat_auto_media",   "feat_auto_media_d", _ctx.Cfg.AutoSpotify,         v => _ctx.Cfg.AutoSpotify = v);
            addToggle("feat_media_art",    "feat_media_art_d",  _ctx.Cfg.FetchMediaArt,       v => _ctx.Cfg.FetchMediaArt = v);
            addToggle("feat_coreaudio",    "feat_coreaudio_d",  _ctx.Cfg.EnableCoreAudioEq,   v => _ctx.Cfg.EnableCoreAudioEq = v);
            addToggle("feat_slideshow",    "feat_slideshow_d",  _ctx.Cfg.SlideshowEnabled,    v => _ctx.Cfg.SlideshowEnabled = v);
            addToggle("feat_rle16",        "feat_rle16_d",      _ctx.Cfg.EnableRle16Turbo,    v => { _ctx.Cfg.EnableRle16Turbo = v; _ctx.ForceRefreshFrame(); });
            addToggle("feat_clk_sync",     "feat_clk_sync_d",   _ctx.Cfg.AutoClockSync,       v => _ctx.Cfg.AutoClockSync = v);
            addToggle("feat_hotkeys",      "feat_hotkeys_d",    _ctx.Cfg.EnableGlobalHotkeys, v => { _ctx.Cfg.EnableGlobalHotkeys = v; SyncGlobalHotkeys(); });
            addToggle("feat_idle_dim",     "feat_idle_dim_d",   _ctx.Cfg.EnableIdleDimming,   v => _ctx.Cfg.EnableIdleDimming = v);

            p.Controls.Add(scroll);
            return p;
        }

        void ExportProfile() {
            using (var sfd = new SaveFileDialog { Filter = "VGN X68 Hub Profili (*.x68profile;*.ini)|*.x68profile;*.ini", FileName = "vgn_x68_hub_profile.x68profile" })
                if (sfd.ShowDialog() == DialogResult.OK) { _ctx.Cfg.SaveToFile(sfd.FileName); MessageBox.Show("Profil başarıyla dışa aktarıldı!", "OK"); }
        }
        void ImportProfile() {
            using (var ofd = new OpenFileDialog { Filter = "VGN X68 Hub Profili (*.x68profile;*.ini)|*.x68profile;*.ini" })
                if (ofd.ShowDialog() == DialogResult.OK) {
                    _ctx.Cfg = HubConfig.LoadFromFile(ofd.FileName); _ctx.Cfg.Save(); _ctx.ApplyConfigToState();
                    ExtraSensors.ForceWeatherRefresh(); SyncGlobalHotkeys();
                    ChangeLanguage(Loc.ParseLang(_ctx.Cfg.Language));
                    MessageBox.Show("Profil içe aktarıldı ve tüm sayfalara uygulandı!", "OK");
                }
        }

        // ==================== PAGE 6: FIRMWARE CENTER (v13 + v12 + v11 + STOK) & SETTINGS & ABOUT ====================
        Panel BuildFirmwareSettingsPage() {
            var p = new Panel { BackColor = BgCanvas };

            var fw = MkCard(18, 14, 534, 622);
            fw.Controls.Add(MkAccentHdr(Loc.T("fw_title"), 14, 12, 504, 20, 9f));
            _lblFwInstalled = new Label { Text = "Klavyede kurulu: Okunuyor...", Location = new Point(14, 40), Size = new Size(412, 22), ForeColor = Color.LimeGreen, Font = new Font("Segoe UI", 8.8f, FontStyle.Bold), AutoEllipsis = true };
            _btnFwRefresh = MkBtn(Loc.T("btn_refresh"), 432, 36, 86, 28, (s, e) => RefreshInstalledFw());
            fw.Controls.Add(_lblFwInstalled); fw.Controls.Add(_btnFwRefresh);

            _cmbFwPreset = MkCombo(14, 74, 410);
            _cmbFwPreset.Items.AddRange(new object[] {
                "v13 Pro — Sadece OSD Kilidi + RLE16 5× + Saat Koruması [ÖNERİLEN]",
                "v12 Turbo — RLE16 5× + 0 İkon Çakışması (Çoklu Sayfa Açık)",
                "v11 Ultimate Rev2 — Ham Canlı Ekran",
                "Orijinal Stok v0113 — Fabrika Yedeği (1-Tık Geri Dönüş)"
            });
            _cmbFwPreset.SelectedIndexChanged += (s, e) => LoadPresetFw();
            _btnFwBrowse = MkBtn(".bin Seç", 432, 73, 86, 26, (s, e) => {
                if (X68Ota.IsFlashing) return;
                using (var ofd = new OpenFileDialog { Filter = "Firmware (*.bin)|*.bin" }) {
                    if (ofd.ShowDialog() == DialogResult.OK) {
                        var fi = new FileInfo(ofd.FileName);
                        if (fi.Length > 1024 * 1024) { MessageBox.Show("Invalid file (>1MB)!"); return; }
                        _selectedFwName = Path.GetFileName(ofd.FileName); _selectedFwBytes = File.ReadAllBytes(ofd.FileName); ShowFwValidation();
                    }
                }
            });
            fw.Controls.Add(_cmbFwPreset); fw.Controls.Add(_btnFwBrowse);

            _txtFwResult = new TextBox { Location = new Point(14, 112), Size = new Size(504, 178), Multiline = true, ReadOnly = true, BackColor = BgInput, ForeColor = FgText, Font = new Font("Consolas", 8.6f), BorderStyle = BorderStyle.FixedSingle };
            _prgFw = new ProgressBar { Location = new Point(14, 300), Size = new Size(504, 20) };
            _btnFlash = MkBtn("🚀 " + Loc.T("fw_flash_btn"), 14, 330, 504, 42, OnFlashClick, true);
            fw.Controls.AddRange(new Control[] { _txtFwResult, _prgFw, _btnFlash });

            // Crystal-Clear 4-Step Safe Flashing Guide Card (So any user on GitHub flashes safely!)
            var guide = MkCard(14, 384, 504, 224);
            guide.Controls.Add(MkAccentHdr("📋 ADIM ADIM GÜVENLİ FİRMWARE YÜKLEME REHBERİ", 12, 10, 480, 18, 8.6f));
            guide.Controls.Add(new Label {
                Text =
                    "1. USB-C Kabloyu Bağlayın: Klavyeyi doğrudan bilgisayarın USB portuna takın.\n" +
                    "   (Güvenlik gereği 2.4GHz / Bluetooth üzerinden firmware yüklenmez!)\n\n" +
                    "2. Sol Yan Anahtarı 'USB' Yapın: Klavyenin sol kenarındaki 3 konumlu anahtarı\n" +
                    "   ortadaki USB konumuna alın.\n\n" +
                    "3. Sürüm Seçin: Canlı ekran + Saat koruması için 'v13 Pro' önerilir.\n" +
                    "   İstediğiniz zaman 'Orijinal Stok v0113' ile fabrika haline dönebilirsiniz.\n\n" +
                    "4. Yükle (~12 sn): Yükleme bitip klavye kendi kendine yeniden başlayana kadar\n" +
                    "   kabloyu ÇEKMEYİN ve tuşlara basmayın. Zaten v13 yüklüyse tekrar gerekmez!",
                Location = new Point(12, 34), Size = new Size(480, 180), Font = new Font("Segoe UI", 8.2f), ForeColor = Color.FromArgb(210, 224, 245)
            });
            fw.Controls.Add(guide);
            p.Controls.Add(fw);

            // Right Top: Appearance, Keyboard Colorway & Language
            var set = MkCard(566, 14, 324, 314);
            set.Controls.Add(MkAccentHdr("GÖRÜNÜM, TEMA & DİL AYARLARI", 14, 12, 296, 18, 9f));
            set.Controls.Add(new Label { Text = Loc.T("set_lang"), Location = new Point(14, 42), Size = new Size(120, 20), ForeColor = FgMuted });
            _cmbSetLang = MkCombo(140, 38, 168);
            _cmbSetLang.Items.AddRange(new object[] { "Türkçe (TR)", "English (EN)", "简体中文 (ZH)" });
            _cmbSetLang.SelectedIndex = (int)Loc.Current;
            _cmbSetLang.SelectedIndexChanged += (s, e) => { if (!_suppressEvents) ChangeLanguage((AppLang)_cmbSetLang.SelectedIndex); };
            set.Controls.Add(_cmbSetLang);

            set.Controls.Add(new Label { Text = Loc.T("kb_colorway"), Location = new Point(14, 76), Size = new Size(120, 20), ForeColor = FgMuted });
            _cmbSetColorway = MkCombo(140, 72, 168);
            _cmbSetColorway.Items.AddRange(new object[] { "VGN × Subor (Orijinal)", "Retro Cream", "Obsidian Dark", "Polar White" });
            _cmbSetColorway.SelectedIndex = Math.Max(0, Math.Min(3, _ctx.Cfg.KeyboardColorway));
            _cmbSetColorway.SelectedIndexChanged += (s, e) => { if (!_suppressEvents) ApplyKeyboardColorway(_cmbSetColorway.SelectedIndex); };
            set.Controls.Add(_cmbSetColorway);

            set.Controls.Add(new Label { Text = Loc.T("set_theme"), Location = new Point(14, 108), Size = new Size(290, 20), ForeColor = FgMuted });
            string[] thNames = { "VGN Cyan", "Retro Orange", "Emerald", "Neon Violet", "Solar Amber", "Polar Ice" };
            for (int i = 0; i < AccentPalette.Length; i++) {
                int idx = i;
                var b = new Button { Text = thNames[i], Tag = thNames[i], Location = new Point(14 + (i % 2) * 150, 132 + (i / 2) * 38), Size = new Size(142, 30), FlatStyle = FlatStyle.Flat, BackColor = BgInput, ForeColor = AccentPalette[i], Font = new Font("Segoe UI", 8.2f, FontStyle.Bold), Cursor = Cursors.Hand };
                b.FlatAppearance.BorderColor = AccentPalette[i];
                b.Click += (s, e) => ApplyAccentTheme(idx);
                _themeBtns.Add(b);
                set.Controls.Add(b);
            }
            set.Controls.Add(MkBtn("📤 " + Loc.T("set_export"), 14, 260, 142, 36, (s, e) => ExportProfile()));
            set.Controls.Add(MkBtn("📥 " + Loc.T("set_import"), 164, 260, 144, 36, (s, e) => ImportProfile()));
            p.Controls.Add(set);

            // Right Bottom: About & Author & GitHub
            var abt = MkCard(566, 340, 324, 296);
            abt.Controls.Add(MkAccentHdr(AppMeta.FullTitle.ToUpperInvariant(), 16, 14, 292, 24, 12f));
            abt.Controls.Add(new Label {
                Text = "• " + AppMeta.ScreenTotal + " Ekran (" + AppMeta.CategoryCount + "×" + AppMeta.PerCategory + ") • " + AppMeta.LiveRgbCount + " Canlı Hub RGB\n• 15 Renkli Zemin Ekranı + TFT Zemin Tonu\n• Pomodoro & Odak Sekmesi • Ctrl+Alt+L\n• Bilinen Notlar:\n  - Fn+Del Params64'te yer almaz (Ctrl+Alt+L kullanın)\n  - CPU sıcaklığı: Ring0 yok (LHM / HWiNFO64 isteğe bağlı)\n  - Ping: 1.1.1.1 (Cloudflare DNS) • Setup imzasızdır",
                Location = new Point(16, 42), Size = new Size(292, 140), Font = MkFont(7.6f), ForeColor = FgText, UseMnemonic = false
            });
            abt.Controls.Add(new Label { Text = "Geliştirici / Creator:  ◆ " + HubConfig.AuthorName, Location = new Point(16, 186), Size = new Size(292, 22), Font = new Font("Segoe UI", 9.0f, FontStyle.Bold), ForeColor = Color.White });
            abt.Controls.Add(MkBtn("► " + Loc.T("open_github"), 16, 216, 292, 38, (s, e) => { try { Process.Start(new ProcessStartInfo(HubConfig.GithubUrl) { UseShellExecute = true }); } catch { } }, true));
            abt.Controls.Add(new Label { Text = HubConfig.GithubUrl, Location = new Point(16, 262), Size = new Size(292, 20), Font = new Font("Consolas", 7.8f), ForeColor = FgMuted, TextAlign = ContentAlignment.MiddleCenter });
            p.Controls.Add(abt);

            _cmbFwPreset.SelectedIndex = 0;
            if (_activePage == 6) RefreshInstalledFw();
            return p;
        }

        void RefreshInstalledFw() {
            if (X68Ota.IsFlashing) return;
            _lblFwInstalled.Text = "Klavyede kurulu: Okunuyor...";
            ThreadPool.QueueUserWorkItem(_ => {
                uint crc = X68Ota.QueryInstalledCrc();
                if (crc != 0) _ctx.RecordDetectedFwCrc(crc);
                uint eff = crc != 0 ? crc : _ctx.Cfg.LastDetectedFwCrc;
                string badge = eff == X68Ota.CRC_V13 ? "v13 PRO" : eff == X68Ota.CRC_V12 ? "v12 RLE16" : eff == X68Ota.CRC_V11_REV2 ? "v11 RAW" : eff == X68Ota.CRC_STOCK ? "STOK v0113" : "FW --";
                string label = crc == 0
                             ? (eff != 0 ? string.Format("{0} (Önbellek — 2.4G modunda canlı yayın aktif)", badge) : "USB kablolu bağlantı bekleniyor")
                             : crc == X68Ota.CRC_V13 ? "v13 Pro (0xEE1A21CE) — EN GÜNCEL! (OSD Kilitli + RLE16)"
                             : crc == X68Ota.CRC_V12 ? "v12 Turbo (0x4A1F6260) — OSD Kilidi & Saat Koruması için v13 önerilir"
                             : crc == X68Ota.CRC_V11_REV2 ? "v11 Rev2 (0x848E2B3B) — v13 önerilir"
                             : crc == X68Ota.CRC_STOCK ? "Orijinal Stok v0113 (0x14961BE6)"
                             : string.Format("Özel/Diğer (CRC: 0x{0:X8})", crc);
                if (IsHandleCreated && !IsDisposed) BeginInvoke((Action)(() => { _lblFwInstalled.Text = label; _lblRailFw.Text = badge; }));
            });
        }

        void LoadPresetFw() {
            int idx = _cmbFwPreset.SelectedIndex;
            string res = idx == 0 ? "stock-v0113-TR-v13.bin" : idx == 1 ? "stock-v0113-TR-v12.bin" : idx == 2 ? "stock-v0113-TR-v11.bin" : "stock-v0113.bin";
            _selectedFwName = res + " (Embedded)";
            _selectedFwBytes = X68Ota.LoadEmbedded(res);
            ShowFwValidation();
        }
        void ShowFwValidation() {
            string rep; bool ok = X68Ota.ValidateFirmware(_selectedFwBytes, out rep);
            _txtFwResult.ForeColor = ok ? Color.LimeGreen : Color.OrangeRed;
            _txtFwResult.Text = "Selected: " + _selectedFwName + "\r\n" + rep;
            _btnFlash.Enabled = ok && !X68Ota.IsFlashing;
        }
        void SetOtaEnabled(bool en) {
            _btnFlash.Enabled = en; _cmbFwPreset.Enabled = en; _btnFwRefresh.Enabled = en; _btnFwBrowse.Enabled = en;
            if (_btnRgbRead != null) _btnRgbRead.Enabled = en; if (_btnRgbApply != null) _btnRgbApply.Enabled = en; if (_btnRgbSavePerKey != null) _btnRgbSavePerKey.Enabled = en;
        }
        void OnFlashClick(object sender, EventArgs e) {
            if (_selectedFwBytes == null || X68Ota.IsFlashing) return;
            uint targetCrc = BitConverter.ToUInt32(_selectedFwBytes, _selectedFwBytes.Length - 4);
            bool alreadySame = (X68Ota.LastKnownCrc != 0 && X68Ota.LastKnownCrc == targetCrc);
            string whatChanges = targetCrc == X68Ota.CRC_V13
                ? "• RLE16 Turbo (5×–24× hızlı canlı ekran) + 0 Flash yıpranması\n• Sadece OSD Kilidi (bozuk ek ekranlar & Fn+PgUp/PgDn çakışması kaldırılır)\n• BT / 2.4GHz saat sıfırlanma koruması (PCF8563 VL kontrolü)"
                : targetCrc == X68Ota.CRC_STOCK
                ? "• Orijinal fabrika VGN v0113 yazılımına 1 tıkla tam geri dönüş"
                : "• Seçili özel VGN X68 firmware sürümü (KNLT + VID/PID + CRC32 doğrulandı)";

            // Guided Pre-Flight Safety Checklist Dialog!
            using (var dlg = new Form {
                Text = "Güvenli Firmware Yükleme — Ön Kontrol", Size = new Size(490, 390),
                StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false, MinimizeBox = false, BackColor = BgCard, ForeColor = FgText, Font = new Font("Segoe UI", 9f)
            }) {
                dlg.Controls.Add(new Label { Text = "🛡️ YÜKLEME ÖNCESİ GÜVENLİK KONTROLÜ", Location = new Point(18, 14), Size = new Size(444, 22), ForeColor = Accent, Font = new Font("Segoe UI", 10f, FontStyle.Bold) });
                dlg.Controls.Add(new Label {
                    Text = string.Format("Hedef Dosya : {0}\nTelink CRC32: 0x{1:X8} (Doğrulandı ✓){2}", _selectedFwName, targetCrc,
                        alreadySame ? "\n⚠ DİKKAT: Klavyenizde zaten bu sürüm yüklü — tekrar yüklemenize gerek yok!" : ""),
                    Location = new Point(18, 44), Size = new Size(444, alreadySame ? 64 : 42),
                    ForeColor = alreadySame ? Color.Gold : Color.LimeGreen, Font = new Font("Consolas", 8.6f, FontStyle.Bold)
                });
                dlg.Controls.Add(new Label { Text = "Neler Değişecek:\n" + whatChanges, Location = new Point(18, 114), Size = new Size(444, 72), ForeColor = Color.FromArgb(215, 226, 246), Font = new Font("Segoe UI", 8.4f) });

                var c1 = new CheckBox { Text = "1. Klavyem USB-C kablo ile doğrudan PC'ye bağlı ve sol anahtar 'USB' konumunda.", Location = new Point(18, 198), Size = new Size(444, 24), ForeColor = Color.White };
                var c2 = new CheckBox { Text = "2. ~12 sn süren yükleme boyunca kabloyu çekmeyeceğimi ve bekleyeceğimi onaylıyorum.", Location = new Point(18, 228), Size = new Size(444, 24), ForeColor = Color.White };
                var c3 = new CheckBox { Text = "3. Orijinal Stok v0113'ün her zaman uygulama içinde hazır olduğunu biliyorum.", Location = new Point(18, 258), Size = new Size(444, 24), ForeColor = Color.LightGreen };
                var btnGo = MkBtn("🚀 GÜVENLİ YÜKLEMEYİ BAŞLAT", 18, 298, 286, 40, (s2, e2) => { dlg.DialogResult = DialogResult.OK; dlg.Close(); }, true);
                var btnCancel = MkBtn("İptal", 314, 298, 146, 40, (s2, e2) => { dlg.DialogResult = DialogResult.Cancel; dlg.Close(); });
                btnGo.Enabled = false;
                EventHandler chkUpd = (s2, e2) => { btnGo.Enabled = c1.Checked && c2.Checked && c3.Checked; };
                c1.CheckedChanged += chkUpd; c2.CheckedChanged += chkUpd; c3.CheckedChanged += chkUpd;
                dlg.Controls.AddRange(new Control[] { c1, c2, c3, btnGo, btnCancel });
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
            }

            SetOtaEnabled(false); _prgFw.Value = 0; byte[] fwCopy = _selectedFwBytes;
            ThreadPool.QueueUserWorkItem(_ => {
                string err;
                bool ok = X68Ota.FlashFirmware(fwCopy, (pct, msg) => { if (IsHandleCreated && !IsDisposed) BeginInvoke((Action)(() => { _prgFw.Value = Math.Max(0, Math.Min(100, pct)); _lblFwInstalled.Text = msg; })); }, out err);
                if (IsHandleCreated && !IsDisposed) BeginInvoke((Action)(() => {
                    SetOtaEnabled(true);
                    if (ok) { _ctx.RecordDetectedFwCrc(BitConverter.ToUInt32(fwCopy, fwCopy.Length - 4)); MessageBox.Show("Firmware başarıyla yüklendi ve klavye yeniden başladı!\nCanlı ekran otomatik olarak devreye girecektir.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information); _ctx.ForceRefreshFrame(); RefreshInstalledFw(); }
                    else { _lblFwInstalled.Text = "OTA Hatası!"; MessageBox.Show(err, "OTA Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }));
            });
        }

        // ==================== VISUAL GALLERY HELPERS & LIVE UI REFRESH ====================
        Bitmap GetOrRenderThumb(int screenId) {
            Bitmap cached;
            if (_thumbCache.TryGetValue(screenId, out cached)) return cached;
            var bmp = new Bitmap(160, 96);
            var st = new LiveState {
                CpuModel = "i5", GpuModel = "RTX", CpuTemp = 62, CpuUsage = 38, CpuFreqGhz = 3.8,
                GpuTemp = 56, GpuTempOk = true, GpuUsage = 45, GpuOk = true, GpuPowerW = 48, GpuPowerOk = true,
                GpuVramUsedGb = 2.4, GpuVramTotalGb = 6.0, RamPct = 58, RamUsedGb = 9.3, RamTotalGb = 16.0,
                DiskUsedPct = 62, DiskFreeGb = 190, WeatherLoaded = true, WeatherTempC = 19, WeatherFeelsLikeC = 18,
                WeatherHumidityPct = 52, WeatherWindKmh = 14, WeatherCode = 2, WeatherDesc = "Az Bulutlu", WeatherCity = "Gaziantep",
                PingMs = 24, Wpm = 64, PeakWpm = 92, DailyKeys = 4120,
                MediaPlaying = true, MediaApp = "Spotify", MediaTitle = "Midnight City", MediaArtist = "M83", MediaProgressPct = 60,
                ShowStatusBar = true, StatusBarTop = false, IsConnected = true, IsWireless24G = true, KbBatteryPct = 86, FrameCount = 14
            };
            LiveRenderers.Render(screenId, st, bmp);
            var thumb = new Bitmap(114, 68);
            using (var g = Graphics.FromImage(thumb)) {
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.DrawImage(bmp, 0, 0, 114, 68);
            }
            bmp.Dispose();
            _thumbCache[screenId] = thumb;
            return thumb;
        }

        void StepVisibleList(int delta) {
            if (_visibleDefs.Count == 0) return;
            int cur = _visibleDefs.FindIndex(d => d.Id == _ctx.Cfg.ActiveMode);
            int next = (cur < 0 ? 0 : (cur + delta + _visibleDefs.Count) % _visibleDefs.Count);
            var def = _visibleDefs[next];
            _ctx.SelectScreen(def.Id);
            UpdateSelectedFeatureAndFav(def);
        }
        void PickRandomScreen() {
            if (_visibleDefs.Count <= 1) return;
            var def = _visibleDefs[_rng.Next(_visibleDefs.Count)];
            _ctx.SelectScreen(def.Id);
            UpdateSelectedFeatureAndFav(def);
        }
        void UpdateSelectedFeatureAndFav(ScreenDef def) {
            if (def == null) return;
            _selectedDef = def;
            _lblScreenFeat.Text = def.Code + " • " + (Loc.Current == AppLang.TR ? def.NameTr : def.NameEn) + "\n" + def.Features;
            bool fav = _ctx.Cfg.Favorites.Contains(def.Id);
            _btnFavToggle.Text = fav ? Loc.T("scr_fav_rem") : Loc.T("scr_fav_add");
            _btnFavToggle.ForeColor = fav ? Color.Gold : Color.White;
            foreach (var kv in _galleryCards) kv.Value.Invalidate();
        }
        void ToggleSelectedFavorite() {
            var def = _selectedDef ?? LiveRenderers.FindById(_ctx.Cfg.ActiveMode);
            if (def == null) return;
            if (_ctx.Cfg.Favorites.Contains(def.Id)) _ctx.Cfg.Favorites.Remove(def.Id); else _ctx.Cfg.Favorites.Add(def.Id);
            _ctx.Cfg.Save(); UpdateSelectedFeatureAndFav(def);
            if (_cmbCat.SelectedIndex == 1) PopulateScreenList();
        }
        public void SyncSelectedScreen() {
            var def = LiveRenderers.FindById(_ctx.Cfg.ActiveMode);
            UpdateSelectedFeatureAndFav(def);
            Panel card;
            if (_galleryCards.TryGetValue(def.Id, out card) && _pnlGallery != null) {
                try { _pnlGallery.ScrollControlIntoView(card); } catch { }
            }
        }
        void PopulateScreenList() {
            if (_pnlGallery == null) return;
            int ci = Math.Max(0, _cmbCat.SelectedIndex);
            string catKey = LiveRenderers.CategoryKeys[ci];
            string q = (_txtSearch.Text ?? "").Trim();
            _pnlGallery.SuspendLayout();
            foreach (Control old in _pnlGallery.Controls) old.Dispose();
            _pnlGallery.Controls.Clear();
            _galleryCards.Clear();
            _visibleDefs.Clear();

            ScreenDef firstSel = null;
            foreach (var sd in LiveRenderers.Screens) {
                bool match = (catKey == "cat_all") || (catKey == "cat_fav" && _ctx.Cfg.Favorites.Contains(sd.Id)) || (sd.CatKey == catKey) || (sd.SecCatKey == catKey);
                if (!match) continue;
                if (q.Length > 0 && sd.DisplayName.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0 && sd.Features.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0 && sd.NameEn.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0) continue;
                _visibleDefs.Add(sd);
                if (sd.Id == _ctx.Cfg.ActiveMode) firstSel = sd;

                var localDef = sd;
                var card = new Panel { Size = new Size(124, 94), Margin = new Padding(3), BackColor = BgCard, Cursor = Cursors.Hand };
                var pic = new PictureBox { Location = new Point(5, 4), Size = new Size(114, 68), Image = GetOrRenderThumb(sd.Id), SizeMode = PictureBoxSizeMode.StretchImage, Cursor = Cursors.Hand };
                bool isFav = _ctx.Cfg.Favorites.Contains(sd.Id);
                string nm = (isFav ? "★ " : "") + sd.Code + " " + (Loc.Current == AppLang.TR ? sd.NameTr : sd.NameEn);
                if (nm.Length > 18) nm = nm.Substring(0, 17) + "…";
                var lbl = new Label { Text = nm, Location = new Point(4, 74), Size = new Size(116, 16), Font = new Font("Segoe UI", 6.8f, FontStyle.Bold), ForeColor = isFav ? Color.Gold : FgText, TextAlign = ContentAlignment.MiddleCenter, Cursor = Cursors.Hand };
                EventHandler onClick = (s2, e2) => { _ctx.SelectScreen(localDef.Id); UpdateSelectedFeatureAndFav(localDef); };
                card.Click += onClick; pic.Click += onClick; lbl.Click += onClick;
                card.Paint += (s2, e2) => {
                    bool sel = (localDef.Id == _ctx.Cfg.ActiveMode);
                    using (var pen = new Pen(sel ? Accent : Border, sel ? 2.2f : 1f))
                        e2.Graphics.DrawRectangle(pen, sel ? 1 : 0, sel ? 1 : 0, card.Width - (sel ? 3 : 1), card.Height - (sel ? 3 : 1));
                };
                card.Controls.Add(pic); card.Controls.Add(lbl);
                _galleryCards[sd.Id] = card;
                _pnlGallery.Controls.Add(card);
            }
            _pnlGallery.ResumeLayout(true);
            if (firstSel != null) UpdateSelectedFeatureAndFav(firstSel);
            else if (_visibleDefs.Count > 0) UpdateSelectedFeatureAndFav(_visibleDefs[0]);
        }

        public void UpdateLiveUi(string conn, LiveState s, StreamStats st) {
            // Guard against UpdateLiveUi racing with RebuildAllPages
            if (_dCpuVal == null || _dCpuVal.IsDisposed || _picMiniTft == null || _picMiniTft.IsDisposed) return;
            _lblRailConn.Text = conn;
            _lblTopCpu.Text = string.Format("CPU {0}°", s.CpuTemp > 0 ? s.CpuTemp.ToString() : "--");
            _lblTopCpu.ForeColor = s.CpuTemp >= 80 ? Color.OrangeRed : Color.Cyan;
            _lblTopGpu.Text = string.Format("GPU {0}°", s.GpuTempOk ? s.GpuTemp.ToString() : "--");
            _lblTopGpu.ForeColor = s.GpuTemp >= 80 ? Color.OrangeRed : Color.LimeGreen;
            _lblTopRam.Text = "RAM " + s.RamPct + "%";
            _lblTopFps.Text = X68Hid.IsConnected ? (X68Hid.IsWireless24G ? "2.4G BAĞLI" : (X68Ota.SupportsRle16(X68Ota.LastKnownCrc) ? "USB • RLE16" : "USB BAĞLI")) : "BAĞLI DEĞİL";
            _btnTopAdmin.Visible = s.NeedsAdminForTemp;

            var sd = LiveRenderers.FindById(_ctx.Cfg.ActiveMode);
            string sTitle = Loc.Current == AppLang.TR ? sd.NameTr : sd.NameEn;
            _lblMiniName.Text = sd.Code + "\n" + (sTitle.Length > 13 ? sTitle.Substring(0, 12) + "…" : sTitle);

            if (_lblOverrideWarn != null) {
                if (!string.IsNullOrEmpty(_ctx.ActiveOverrideBanner)) {
                    _lblOverrideWarn.Text = "⚡ OTOMATİK GEÇİŞ AKTİF: " + _ctx.ActiveOverrideBanner;
                    _lblOverrideWarn.ForeColor = Color.Gold;
                } else {
                    _lblOverrideWarn.Text = "RAM Yayını • 0 Flash Aşınması • v13 OSD Kilitli";
                    _lblOverrideWarn.ForeColor = FgMuted;
                }
            }

            // Dashboard Bento Cards
            _dCpuVal.Text = string.Format("{0}°C  %{1}", s.CpuTemp > 0 ? s.CpuTemp.ToString() : "--", s.CpuUsage);
            _dCpuSub.Text = string.Format("{0}\n{1:F2} GHz • {2}", s.CpuModel, s.CpuFreqGhz, s.CpuSource);
            _dGpuVal.Text = s.GpuOk ? string.Format("{0}°C  %{1}", s.GpuTempOk ? s.GpuTemp.ToString() : "--", s.GpuUsage) : "--°C  --%";
            _dGpuSub.Text = string.Format("{0} ({1})\n{2} • VRAM {3:F1}/{4:F0}G", s.GpuModel, s.GpuSource, s.GpuPowerOk ? s.GpuPowerW + "W" : "--W", s.GpuVramUsedGb, s.GpuVramTotalGb);
            _dRamVal.Text = string.Format("{0:F1}/{1:F0} GB", s.RamUsedGb, s.RamTotalGb);
            _dRamSub.Text = string.Format("RAM %{0} • Ses %{1}{2}\n{3}", s.RamPct, s.VolumePct, s.MicMuted ? " • Mic Mute" : "", s.MediaPlaying ? (s.MediaApp + ": " + s.MediaTitle) : "Medya yok");
            _dWeaVal.Text = s.WeatherLoaded ? s.WeatherTempC + "°C" : "--°C";
            _dWeaSub.Text = string.Format("{0}\n{1}", s.WeatherCity, s.WeatherDesc);
            _dProfStatus.Text = "Aktif Pencere: " + (string.IsNullOrEmpty(s.ActiveProcessName) ? "Masaüstü" : s.ActiveProcessName + ".exe");
            _dStreamStatus.Text = (X68Hid.IsConnected && st.PacketsSent > 0)
                ? string.Format("{0} • {1:F1} FPS • {2:F1} KB (%{3} tasarruf)", st.UsedRle16 ? "⚡ RLE16" : "Raw", st.Fps, st.BytesSent / 1024.0, st.SavedPct)
                : "Klavye bağlandığında otomatik başlar.";

            // Page 4 Plug-and-Play Human Status Cards
            if (_activePage == 4 && _lblSensCpuCard != null) {
                _lblSensCpuCard.Text = s.CpuTemp > 0
                    ? string.Format("{0}°C  •  %{1}\n✓ Hazır ({2})", s.CpuTemp, s.CpuUsage, s.CpuSource)
                    : string.Format("--°C  •  %{0}\n⚠ Alttan LHM / HWiNFO64 açın", s.CpuUsage);
                _lblSensCpuCard.ForeColor = s.CpuTemp > 0 ? Color.LimeGreen : Color.Gold;
                _lblSensGpuCard.Text = s.GpuOk
                    ? string.Format("{0}°C  •  %{1}\n✓ {2} ({3})", s.GpuTempOk ? s.GpuTemp.ToString() : "--", s.GpuUsage, s.GpuModel, s.GpuSource)
                    : "GPU bekleniyor...";
                string kbP = X68Hid.KbBatteryPct >= 0 ? (" • Klavye %" + X68Hid.KbBatteryPct) : "";
                _lblSensRamCard.Text = string.Format("RAM {0:F1}/{1:F0} GB (%{2})\n✓ Ping (1.1.1.1): {3}ms{4}", s.RamUsedGb, s.RamTotalGb, s.RamPct, s.PingMs >= 0 ? s.PingMs.ToString() : "--", kbP);
            }

            string pPhaseShort = s.PomoIsBreak ? (s.PomoIsLongBreak ? "UZUN MOLA" : "KISA MOLA") : "ODAKLAN";
            Color pPhaseCol = s.PomoIsBreak ? (s.PomoIsLongBreak ? Color.DeepSkyBlue : Color.LimeGreen) : Color.Coral;
            if (_lblPomoLive != null) {
                _lblPomoLive.Text = string.Format("{0:D2}:{1:D2}", s.PomoSecLeft / 60, s.PomoSecLeft % 60);
                _lblPomoLive.ForeColor = s.PomoRunning ? Color.White : Color.FromArgb(205, 215, 232);
            }
            if (_lblPomoPhaseBadge != null) {
                _lblPomoPhaseBadge.Text = pPhaseShort + (s.PomoRunning ? "  ● AKTİF" : "  ❚❚ DURDU");
                _lblPomoPhaseBadge.ForeColor = pPhaseCol;
            }
            if (_lblPomoGoalStatus != null) {
                string today = DateTime.Now.ToString("yyyy-MM-dd");
                int done = (_ctx.Cfg.PomodoroTodayDate == today) ? _ctx.Cfg.PomodoroTodayDone : 0;
                _lblPomoGoalStatus.Text = string.Format("Bugün: {0} / {1} Tur  ({2} dk odak)", done, _ctx.Cfg.PomodoroDailyGoal, done * _ctx.Cfg.PomodoroMinutes);
                _lblPomoGoalStatus.ForeColor = done >= _ctx.Cfg.PomodoroDailyGoal ? Color.Gold : Color.LimeGreen;
            }
            if (_btnPomoToggle != null) _btnPomoToggle.Text = s.PomoRunning ? "⏸ DURAKLAT" : "▶ BAŞLAT";
            if (_btnDashPomo != null) {
                _btnDashPomo.Text = string.Format("{0} {1:D2}:{2:D2}", s.PomoRunning ? "⏸" : "🍅", s.PomoSecLeft / 60, s.PomoSecLeft % 60);
                _btnDashPomo.ForeColor = s.PomoRunning ? pPhaseCol : Color.White;
            }
            if (_btnDashWinLock != null) {
                _btnDashWinLock.Text = s.WinLockOn ? "🔒 Win: KİLİTLİ" : "🔓 Win: AÇIK";
                _btnDashWinLock.ForeColor = s.WinLockOn ? Color.FromArgb(255, 110, 110) : Color.FromArgb(95, 240, 160);
            }
            if (_btnDashOsMode != null) {
                _btnDashOsMode.Text = s.MacModeOn ? "⌘ Mod: macOS" : "⊞ Mod: WIN";
                _btnDashOsMode.ForeColor = s.MacModeOn ? Color.Plum : Color.Cyan;
            }
            if (_lblSwLive != null) _lblSwLive.Text = string.Format("Kronometre: {0:D2}:{1:00.0}", (int)(s.SwElapsedSec / 60), s.SwElapsedSec % 60);
            if (_btnSwToggle != null) _btnSwToggle.Text = s.SwRunning ? "Durdur" : "Başlat";

            // Zero-allocation crisp NearestNeighbor TFT Previews (no 9x/sec Clone thrashing!)
            _ctx.CopyPreviewInto(_picMiniTft.FrameBuffer);
            _picMiniTft.Invalidate();
            if (_activePage == 0 && _dashKb != null) {
                _dashKb.CapsLedOn = s.CapsLockOn; _dashKb.WinLockLedOn = s.WinLockOn; _dashKb.ConnectedLedOn = X68Hid.IsConnected;
                if (_ctx.Cfg.LiveRgbMode > 0) { lock (_ctx.LiveRgbLock) Array.Copy(_ctx.LiveRgbFrame68, _dashKb.PerKeyColors, 68); _dashKb.PreviewRgbMode = 19; _dashKb.Invalidate(); }
                _dashKb.UpdateLiveTft(_picMiniTft.FrameBuffer);
            } else if (_activePage == 1 && _picLive != null) {
                _ctx.CopyPreviewInto(_picLive.FrameBuffer);
                _picLive.Invalidate();
            } else if (_activePage == 2 && _rgbKb != null) {
                _rgbKb.CapsLedOn = s.CapsLockOn; _rgbKb.WinLockLedOn = s.WinLockOn; _rgbKb.ConnectedLedOn = X68Hid.IsConnected;
                if (_ctx.Cfg.LiveRgbMode > 0) { lock (_ctx.LiveRgbLock) Array.Copy(_ctx.LiveRgbFrame68, _rgbKb.PerKeyColors, 68); _rgbKb.PreviewRgbMode = 19; _rgbKb.Invalidate(); }
                _rgbKb.UpdateLiveTft(_picMiniTft.FrameBuffer);
            }
        }
    }
}
