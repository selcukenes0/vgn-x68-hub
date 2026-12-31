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
        ToolStripMenuItem _miConn, _miCpu, _miGpu, _miMode, _miQuickScreens, _miSlide, _miBlank;
        MainForm _form;
        System.Windows.Forms.Timer _uiTimer;
        volatile bool _running = true;
        volatile bool _forceFullFrame = true;
        DateTime _lastClockSync = DateTime.MinValue;
        DateTime _lastSlideSwitch = DateTime.Now;
        DateTime _swLastTick = DateTime.Now, _pomoLastTick = DateTime.Now;
        DateTime _lastGameScan = DateTime.MinValue, _lastBattPoll = DateTime.MinValue;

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
        GameProfile _activeGameProfile = null;
        byte[] _savedPreGameRgbParams = null;
        DateTime _gameExitPendingUtc = DateTime.MinValue;
        DateTime _confirmFullFrameAtUtc = DateTime.MinValue;
        readonly AutoResetEvent _wakeRender = new AutoResetEvent(false);
        EventWaitHandle _exitEvent;

        // Mic mute toggle request (executed safely on CoreAudio thread)
        volatile bool _requestMicToggle = false;
        public string ActiveOverrideBanner = "";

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
            _miSlide = new ToolStripMenuItem("Slayt / Slideshow", null, (s, e) => { Cfg.SlideshowEnabled = !Cfg.SlideshowEnabled; Cfg.Save(); _lastSlideSwitch = DateTime.Now; });
            _miBlank = new ToolStripMenuItem("Karart / Boss-Key", null, (s, e) => ToggleBlank());

            var menu = new ContextMenuStrip();
            menu.Opening += (s, e) => RebuildTrayQuickScreens();
            menu.Items.Add(_miConn); menu.Items.Add(_miMode); menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(_miCpu); menu.Items.Add(_miGpu); menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(_miQuickScreens);
            menu.Items.Add(new ToolStripMenuItem("Sonraki Favori / Next Fav", null, (s, e) => StepFavoriteScreen(1)));
            menu.Items.Add(_miSlide); menu.Items.Add(_miBlank); menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(new ToolStripMenuItem("Kontrol Paneli / Open Hub", null, (s, e) => ShowForm()));
            menu.Items.Add(new ToolStripMenuItem("Saati Eşitle / Sync Clock", null, (s, e) => ThreadPool.QueueUserWorkItem(_ => X68Hid.SyncClock())));
            if (!IsAdmin()) menu.Items.Add(new ToolStripMenuItem("Yönetici Aç / Run as Admin", null, (s, e) => RestartAsAdmin()));
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(new ToolStripMenuItem("Çıkış / Exit", null, OnExit));

            _tray = new NotifyIcon { Icon = CreateMiniIcon(), Text = "VGN X68 Hub v4.1 PRO", ContextMenuStrip = menu, Visible = true };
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

                    // Foreground / Game Auto-Profile Detection (every 1.5s)
                    DateTime now = DateTime.Now;
                    if ((now - _lastGameScan).TotalSeconds >= 1.5) {
                        _lastGameScan = now;
                        string fg = ExtraSensors.GetForegroundProcessName();
                        lock (_stateLock) State.ActiveProcessName = fg;
                        EvaluateGameProfiles(fg);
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
                                    if (!State.PomoIsBreak) State.PomoCompletedCount++;
                                    State.PomoIsBreak = !State.PomoIsBreak;
                                    State.PomoTotalSec = (State.PomoIsBreak ? 5 : Cfg.PomodoroMinutes) * 60;
                                    State.PomoSecLeft = State.PomoTotalSec;
                                    if (Cfg.EnableToasts) State.ShowToast("POMODORO", State.PomoIsBreak ? "MOLA ZAMANI!" : "ODAK BAŞLADI!", Color.LimeGreen, -1, 3500, Cfg.ToastBottomDock);
                                }
                            }
                        } else _pomoLastTick = now;
                        if (State.SwRunning) State.SwElapsedSec += (now - _swLastTick).TotalSeconds;
                        _swLastTick = now;

                        // Slideshow (paused when Game Profile or Auto-Media is active)
                        if (Cfg.SlideshowEnabled && _activeGameProfile == null && !(Cfg.AutoSpotify && mPlay) && !LiveRenderers.IsNativeMode(Cfg.ActiveMode) && Cfg.Favorites.Count > 1) {
                            if ((now - _lastSlideSwitch).TotalSeconds >= Cfg.SlideshowSeconds) {
                                _lastSlideSwitch = now;
                                int ci = Cfg.Favorites.IndexOf(Cfg.ActiveMode);
                                Cfg.ActiveMode = Cfg.Favorites[(ci + 1) % Cfg.Favorites.Count];
                                _forceFullFrame = true;
                            }
                        }

                        // Priority: Game Profile > Auto-Media > User Active Screen
                        // Priority: Game Profile > Auto-Media > User Active Screen
                        if (LiveRenderers.IsNativeMode(Cfg.ActiveMode)) { effectiveMode = Cfg.ActiveMode; ActiveOverrideBanner = ""; }
                        else if (_activeGameProfile != null) { effectiveMode = _activeGameProfile.ScreenId; ActiveOverrideBanner = "🎮 " + _activeGameProfile.DisplayName + " (" + LiveRenderers.FindById(effectiveMode).Code + ")"; }
                        else if (Cfg.AutoSpotify && mPlay) { effectiveMode = Cfg.SpotifyMode; ActiveOverrideBanner = "♫ " + mApp + " → " + LiveRenderers.FindById(effectiveMode).Code; }
                        else { effectiveMode = Cfg.ActiveMode; ActiveOverrideBanner = ""; }

                        brightnessPct = State.IdleDimActive ? Math.Min(25, Cfg.BrightnessPct) : Cfg.BrightnessPct;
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

            _uiTimer = new System.Windows.Forms.Timer { Interval = 220 };
            _uiTimer.Tick += (s, e) => RefreshUi();
            _uiTimer.Start();
            RefreshUi();
            if (!startTray) ShowForm();
        }

        void EvaluateGameProfiles(string fgLower) {
            GameProfile matched = null;
            if (Cfg.EnableGameProfiles && Cfg.GameProfiles != null) {
                foreach (var gp in Cfg.GameProfiles) {
                    if (gp.Enabled && !string.IsNullOrEmpty(gp.ProcessName) && string.Equals(gp.ProcessName, fgLower, StringComparison.OrdinalIgnoreCase)) {
                        matched = gp; break;
                    }
                }
            }
            if (matched != null) {
                _gameExitPendingUtc = DateTime.MinValue;
                if (matched != _activeGameProfile) {
                    _activeGameProfile = matched;
                    lock (_stateLock) {
                        State.ActiveProfileName = matched.DisplayName;
                        if (Cfg.EnableToasts && Cfg.ToastProfileSwitch)
                            State.ShowToast("GAME PROFILE", matched.DisplayName.ToUpper(), Color.Gold, -1, Cfg.ToastDurationMs, Cfg.ToastBottomDock);
                    }
                    _forceFullFrame = true; _wakeRender.Set();
                    if (!X68Hid.OtaPaused) {
                        if (matched.OverrideRgb || Cfg.AutoWinLockInGames) {
                            ThreadPool.QueueUserWorkItem(_ => {
                                byte[] p = X68Hid.ReadParams64();
                                if (p != null) {
                                    if (_savedPreGameRgbParams == null) _savedPreGameRgbParams = (byte[])p.Clone();
                                    if (matched.OverrideRgb) { X68Hid.ExitPerKeyLiveRam(); p[1] = (byte)matched.RgbMode; p[5] = (byte)(matched.RgbRainbow ? 0xFF : 0x00); p[6] = (byte)matched.RgbR; p[7] = (byte)matched.RgbG; p[8] = (byte)matched.RgbB; }
                                    else if (_savedPreGameRgbParams != null) { Buffer.BlockCopy(_savedPreGameRgbParams, 1, p, 1, 8); }
                                    if (Cfg.AutoWinLockInGames) p[21] = 0xFF;
                                    X68Hid.WriteParams64(p);
                                }
                            });
                        } else if (_savedPreGameRgbParams != null) {
                            byte[] restore = _savedPreGameRgbParams; _savedPreGameRgbParams = null;
                            ThreadPool.QueueUserWorkItem(_ => X68Hid.WriteParams64(restore));
                        }
                    }
                }
            } else if (_activeGameProfile != null) {
                // 4.5s Alt+Tab grace period so quick Alt+Tab doesn't wear keyboard Flash!
                if (_gameExitPendingUtc == DateTime.MinValue) _gameExitPendingUtc = DateTime.UtcNow.AddSeconds(4.5);
                else if (DateTime.UtcNow >= _gameExitPendingUtc) {
                    _gameExitPendingUtc = DateTime.MinValue;
                    _activeGameProfile = null;
                    lock (_stateLock) State.ActiveProfileName = "";
                    _forceFullFrame = true; _wakeRender.Set();
                    if (_savedPreGameRgbParams != null && !X68Hid.OtaPaused) {
                        byte[] restore = _savedPreGameRgbParams; _savedPreGameRgbParams = null;
                        ThreadPool.QueueUserWorkItem(_ => X68Hid.WriteParams64(restore));
                    }
                }
            }
        }

        public void RecordDetectedFwCrc(uint crc) {
            if (crc != 0 && Cfg.LastDetectedFwCrc != crc) { Cfg.LastDetectedFwCrc = crc; Cfg.Save(); }
        }

        public void TriggerTestToast() {
            lock (_stateLock) State.ShowToast("VGN X68 HUB v4.1", "CANLI TFT TOAST TEST!", Color.Cyan, 78, Cfg.ToastDurationMs, Cfg.ToastBottomDock);
            _forceFullFrame = true; _wakeRender.Set();
        }
        public void RequestMicMuteToggle() { _requestMicToggle = true; }

        void RebuildTrayQuickScreens() {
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

        public void SelectScreen(int id) {
            Cfg.ActiveMode = Math.Max(0, Math.Min(109, id)); Cfg.Save();
            _lastSlideSwitch = DateTime.Now; _forceFullFrame = true; _wakeRender.Set();
            if (_form != null && _form.IsHandleCreated) _form.BeginInvoke((Action)(() => _form.SyncSelectedScreen()));
        }
        public void StepFavoriteScreen(int delta) {
            if (Cfg.Favorites.Count == 0) return;
            int idx = Cfg.Favorites.IndexOf(Cfg.ActiveMode);
            SelectScreen(Cfg.Favorites[(idx < 0) ? 0 : (idx + delta + Cfg.Favorites.Count) % Cfg.Favorites.Count]);
        }
        public void StepAllScreens(int delta) { SelectScreen((Cfg.ActiveMode + delta + 110) % 110); }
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
        public void PomoToggle() { lock (_stateLock) { State.PomoRunning = !State.PomoRunning; _pomoLastTick = DateTime.Now; } }
        public void PomoReset() { lock (_stateLock) { State.PomoRunning = false; State.PomoIsBreak = false; State.PomoTotalSec = Cfg.PomodoroMinutes * 60; State.PomoSecLeft = State.PomoTotalSec; } }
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
                    CapsLockOn = State.CapsLockOn, ActiveProcessName = State.ActiveProcessName, ActiveProfileName = State.ActiveProfileName,
                    PomoRunning = State.PomoRunning, PomoSecLeft = State.PomoSecLeft, SwRunning = State.SwRunning, SwElapsedSec = State.SwElapsedSec, SwLastLap = State.SwLastLap
                };
            }
            string conn = X68Hid.GetConnLabel();
            _miConn.Text = conn;
            _miMode.Text = LiveRenderers.FindById(Cfg.ActiveMode).DisplayName;
            _miCpu.Text = string.Format("CPU: {0}°C  %{1} ({2})", snap.CpuTemp > 0 ? snap.CpuTemp.ToString() : "--", snap.CpuUsage, snap.CpuSource);
            _miGpu.Text = snap.GpuOk ? string.Format("GPU: {0}°C  %{1}", snap.GpuTempOk ? snap.GpuTemp.ToString() : "--", snap.GpuUsage) : "GPU: --";
            string tip = string.Format("X68 v4 | C:{0}° {1}% | G:{2}° {3}%", snap.CpuTemp > 0 ? snap.CpuTemp.ToString() : "--", snap.CpuUsage, snap.GpuTempOk ? snap.GpuTemp.ToString() : "--", snap.GpuUsage);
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

    // ==================== VGN X68 HUB v4.1 PRO DARK-GLASS STUDIO UI (REAL THEME ENGINE + RETRO VGN X68 + TR/EN/ZH) ====================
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

        static readonly Color BgCanvas = Color.FromArgb(10, 13, 20);
        static readonly Color BgRail   = Color.FromArgb(13, 17, 26);
        static readonly Color BgCard   = Color.FromArgb(19, 24, 36);
        static readonly Color BgInput  = Color.FromArgb(14, 19, 29);
        static readonly Color Border   = Color.FromArgb(30, 38, 56);
        static readonly Color FgText   = Color.FromArgb(241, 245, 255);
        static readonly Color FgMuted  = Color.FromArgb(148, 163, 189);
        static readonly Color[] AccentPalette = {
            Color.FromArgb(0, 212, 255),   // VGN Cyan
            Color.FromArgb(234, 86, 48),   // VGN Retro Orange
            Color.FromArgb(0, 229, 155),   // Emerald
            Color.FromArgb(165, 90, 255),  // Neon Violet
            Color.FromArgb(255, 176, 32),  // Solar Amber
            Color.FromArgb(226, 236, 255)  // Polar Ice
        };
        Color Accent { get { return AccentPalette[Math.Max(0, Math.Min(AccentPalette.Length - 1, _ctx.Cfg.AccentThemeIndex))]; } }
        static Color Darken(Color c, double f) { return Color.FromArgb((int)(c.R * f), (int)(c.G * f), (int)(c.B * f)); }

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
        bool _perKeyDirty = false;

        // Page 0: Dashboard
        VgnX68KeyboardControl _dashKb;
        ComboBox _cmbDashColorway;
        Label _dCpuVal, _dCpuSub, _dGpuVal, _dGpuSub, _dRamVal, _dRamSub, _dWeaVal, _dWeaSub, _dProfStatus, _dStreamStatus;

        // Page 1: Live Screens (110)
        ComboBox _cmbCat, _cmbMediaMode, _cmbRefresh;
        TextBox _txtSearch;
        ListBox _lstScreens;
        PixelPictureBox _picLive;
        Label _lblScreenFeat, _lblBrightVal, _lblLiveMeta, _lblOverrideWarn;
        Button _btnFavToggle;
        TrackBar _trkBright;
        CheckBox _chkSlide, _chkAutoMedia;
        NumericUpDown _numSlideSec;

        // Page 2: Keyboard, RGB & Fn Studio
        VgnX68KeyboardControl _rgbKb;
        ComboBox _cmbRgbMode, _cmbRgbDir, _cmbHwOs, _cmbHwDebounce, _cmbRgbColorway;
        TrackBar _trkRgbBright, _trkRgbSpeed;
        CheckBox _chkRgbRainbow, _chkFnLayer, _chkFnMac, _chkHwWinLock, _chkHwWasd, _chkHwNkro;
        Panel _pnlBrushSwatch;
        Label _lblKbHover, _lblRgbStatus, _lblRgbBrightV, _lblRgbSpeedV;
        Button _btnRgbRead, _btnRgbApply, _btnRgbSavePerKey, _btnEraser, _btnPaintWasd, _btnPaintArrows, _btnPaintAll;
        Color _rgbColor = Color.FromArgb(0, 212, 255);
        bool _rgbLoadedOnce = false;

        // Page 3: Game Profiles
        ListBox _lstGames;
        TextBox _txtGameExe, _txtGameName;
        ComboBox _cmbGameScreen, _cmbGameRgbMode;
        CheckBox _chkGameEnabled, _chkGameOvRgb, _chkGameRgbRainbow, _chkGameMaster;
        Label _lblActiveProc, _lblGameStatus;
        Color _gameRgbColor = Color.FromArgb(255, 165, 0);
        Panel _pnlGameColor;

        // Page 4: Universal Plug-and-Play Sensors + Weather + Tools
        Panel _pnlAdvSensors;
        Button _btnToggleAdvSensors, _btnSwToggle;
        ListBox _lstSensors;
        ComboBox _cmbCpuSrc, _cmbGpuSrc, _cmbCityResults;
        TextBox _txtCityQuery, _txtNote, _txtCdLabel, _txtQuote;
        DateTimePicker _dtpCd;
        NumericUpDown _numPomo;
        Label _lblPomoLive, _lblSwLive, _lblSensStatus, _lblWeaActive, _lblToolsStatus;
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
            ClientSize = new Size(1120, 700);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = BgCanvas; ForeColor = FgText;
            Font = new Font("Segoe UI", 9f);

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
            RegisterHotKey(Handle, 1, MOD_CA, (uint)Keys.Right);
            RegisterHotKey(Handle, 2, MOD_CA, (uint)Keys.Left);
            RegisterHotKey(Handle, 3, MOD_CA, (uint)Keys.B);
            RegisterHotKey(Handle, 4, MOD_CA, (uint)Keys.N);
            RegisterHotKey(Handle, 5, MOD_CA, (uint)Keys.P);
            RegisterHotKey(Handle, 6, MOD_CA, (uint)Keys.M);
        }

        void UnregisterAllHotkeys() {
            if (!IsHandleCreated) return;
            for (int id = 1; id <= 6; id++) try { UnregisterHotKey(Handle, id); } catch { }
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
            }
            base.WndProc(ref m);
        }

        // ==================== UI FACTORY HELPERS ====================
        Panel MkCard(int x, int y, int w, int h) {
            var p = new Panel { Location = new Point(x, y), Size = new Size(w, h), BackColor = BgCard };
            p.Paint += (s, e) => { using (var pen = new Pen(Border)) e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1); };
            return p;
        }
        Label MkAccentHdr(string txt, int x, int y, int w, int h = 18, float fontSz = 8.6f) {
            var l = new Label { Text = txt, Location = new Point(x, y), Size = new Size(w, h), ForeColor = Accent, Font = new Font("Segoe UI", fontSz, FontStyle.Bold) };
            _accentLabels.Add(l);
            return l;
        }
        Button MkBtn(string txt, int x, int y, int w, int h, EventHandler click, bool primary = false) {
            Color ac = Accent;
            var b = new Button {
                Text = txt, Location = new Point(x, y), Size = new Size(w, h), FlatStyle = FlatStyle.Flat,
                BackColor = primary ? Darken(ac, 0.45) : Color.FromArgb(28, 36, 52),
                ForeColor = Color.White, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderColor = primary ? ac : Color.FromArgb(46, 58, 84);
            b.Click += click;
            if (primary) _primaryBtns.Add(b);
            return b;
        }
        ComboBox MkCombo(int x, int y, int w) {
            return new ComboBox { Location = new Point(x, y), Width = w, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = BgInput, ForeColor = FgText, FlatStyle = FlatStyle.Flat };
        }
        TextBox MkText(int x, int y, int w, string txt = "") {
            return new TextBox { Location = new Point(x, y), Width = w, Text = txt, BackColor = BgInput, ForeColor = FgText, BorderStyle = BorderStyle.FixedSingle };
        }

        // ==================== SHELL (LEFT RAIL 212px + TOP BAR 48px + CONTENT 908x652) ====================
        void BuildShell() {
            _rail = new Panel { Location = new Point(0, 0), Size = new Size(212, 700), BackColor = BgRail };
            _rail.Paint += (s, e) => { using (var p = new Pen(Border)) e.Graphics.DrawLine(p, 211, 0, 211, 700); };

            // VGN X68 Flagship Brand Header (Real studio PNG logo matching app .ico!)
            var brandBadge = new Panel { Location = new Point(14, 10), Size = new Size(38, 38), BackColor = BgRail };
            brandBadge.Paint += (s, e) => {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                if (_logoImg != null) g.DrawImage(_logoImg, new Rectangle(0, 0, 38, 38));
                else {
                    using (var br = new SolidBrush(Color.FromArgb(24, 30, 44))) g.FillRectangle(br, 1, 1, 36, 36);
                    using (var p = new Pen(Accent, 1.5f)) g.DrawRectangle(p, 1, 1, 35, 35);
                }
            };
            _rail.Controls.Add(brandBadge);
            _rail.Controls.Add(new Label { Text = "VGN X68", Location = new Point(58, 10), Size = new Size(140, 22), Font = new Font("Segoe UI", 12.5f, FontStyle.Bold), ForeColor = FgText });
            _lblBrandSub = MkAccentHdr("HUB • PRO v4.1", 59, 32, 138, 14, 7.2f);
            _rail.Controls.Add(_lblBrandSub);
            _lblVerBadge = new Label { Text = "v4.1 PRO", Location = new Point(14, 54), Size = new Size(64, 17), Font = new Font("Consolas", 7.5f, FontStyle.Bold), ForeColor = Accent, BackColor = Color.FromArgb(20, 30, 42), TextAlign = ContentAlignment.MiddleCenter };
            _accentLabels.Add(_lblVerBadge);
            _lblRailFw = new Label { Text = "v13 RLE16", Location = new Point(84, 54), Size = new Size(112, 17), Font = new Font("Consolas", 7.5f, FontStyle.Bold), ForeColor = Color.LimeGreen, BackColor = Color.FromArgb(22, 30, 44), TextAlign = ContentAlignment.MiddleCenter };
            _lblRailConn = new Label { Text = Loc.T("conn_wait"), Location = new Point(14, 76), Size = new Size(184, 20), Font = new Font("Segoe UI", 8.0f, FontStyle.Bold), ForeColor = Accent, AutoEllipsis = true };
            _accentLabels.Add(_lblRailConn);
            _rail.Controls.Add(_lblVerBadge); _rail.Controls.Add(_lblRailFw); _rail.Controls.Add(_lblRailConn);

            _navIndicator = new Panel { Location = new Point(4, 106), Size = new Size(4, 32), BackColor = Accent };
            _rail.Controls.Add(_navIndicator);

            string[] navKeys = { "nav_dashboard", "nav_screens", "nav_rgb", "nav_games", "nav_sensors", "nav_features", "nav_firmware" };
            string[] icons = { "◈", "▣", "⌨", "🎮", "◎", "⚙", "⚡" };
            for (int i = 0; i < 7; i++) {
                int idx = i;
                var b = new Button {
                    Text = "  " + icons[i] + "  " + Loc.T(navKeys[i]), Location = new Point(12, 102 + i * 48), Size = new Size(188, 40),
                    FlatStyle = FlatStyle.Flat, TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 9.2f, FontStyle.Bold), Cursor = Cursors.Hand,
                    BackColor = BgRail, ForeColor = FgMuted
                };
                b.FlatAppearance.BorderSize = 0;
                b.Click += (s, e) => SwitchPage(idx);
                _navBtns[i] = b;
                _rail.Controls.Add(b);
            }

            // Live Mini-TFT Dock (Crisp NearestNeighbor PixelPictureBox!)
            var mini = MkCard(12, 470, 188, 128);
            _picMiniTft = new PixelPictureBox { Location = new Point(8, 10), Size = new Size(92, 56), Cursor = Cursors.Hand };
            _picMiniTft.Click += (s, e) => SwitchPage(1);
            _lblMiniName = new Label { Text = "O01", Location = new Point(106, 10), Size = new Size(76, 56), Font = new Font("Segoe UI", 7.8f, FontStyle.Bold), ForeColor = FgText };
            mini.Controls.Add(_picMiniTft); mini.Controls.Add(_lblMiniName);
            mini.Controls.Add(MkBtn("◀", 8, 76, 40, 34, (s, e) => _ctx.StepAllScreens(-1)));
            mini.Controls.Add(MkBtn("▶", 52, 76, 40, 34, (s, e) => _ctx.StepAllScreens(1)));
            mini.Controls.Add(MkBtn("★", 96, 76, 40, 34, (s, e) => _ctx.StepFavoriteScreen(1)));
            mini.Controls.Add(MkBtn("◐", 140, 76, 40, 34, (s, e) => _ctx.ToggleBlank()));
            _rail.Controls.Add(mini);

            // Creator Signature (Selçuk Enes Emik) + Clickable GitHub Link!
            var sig = new Panel { Location = new Point(12, 616), Size = new Size(188, 74), BackColor = BgRail };
            sig.Paint += (s, e) => { using (var p = new Pen(Border)) e.Graphics.DrawLine(p, 0, 0, 188, 0); };
            sig.Controls.Add(new Label { Text = Loc.T("designed_by"), Location = new Point(4, 8), Size = new Size(180, 14), Font = new Font("Segoe UI", 6.5f, FontStyle.Bold), ForeColor = Color.FromArgb(92, 105, 130) });
            sig.Controls.Add(new Label { Text = "◆ " + HubConfig.AuthorName, Location = new Point(4, 24), Size = new Size(180, 18), Font = new Font("Segoe UI", 8.8f, FontStyle.Bold), ForeColor = Color.FromArgb(205, 220, 245) });
            var lnkGh = new LinkLabel { Text = "github.com/selcukenes0/vgn-x68-hub", Location = new Point(4, 46), Size = new Size(182, 16), Font = new Font("Segoe UI", 7.4f), LinkColor = Accent, ActiveLinkColor = Color.White };
            lnkGh.Click += (s, e) => { try { Process.Start(new ProcessStartInfo(HubConfig.GithubUrl) { UseShellExecute = true }); } catch { } };
            _accentLinks.Add(lnkGh);
            sig.Controls.Add(lnkGh);
            _rail.Controls.Add(sig);
            Controls.Add(_rail);

            // Top Slim Bar
            _topBar = new Panel { Location = new Point(212, 0), Size = new Size(908, 48), BackColor = BgRail };
            _topBar.Paint += (s, e) => { using (var p = new Pen(Border)) e.Graphics.DrawLine(p, 0, 47, 908, 47); };
            _lblPageTitle = new Label { Text = Loc.T("nav_dashboard"), Location = new Point(18, 10), Size = new Size(260, 28), Font = new Font("Segoe UI", 12.5f, FontStyle.Bold), ForeColor = FgText };
            _lblTopCpu = new Label { Text = "CPU --°", Location = new Point(288, 12), Size = new Size(88, 24), Font = new Font("Consolas", 8.8f, FontStyle.Bold), ForeColor = Color.Cyan, BackColor = BgCard, TextAlign = ContentAlignment.MiddleCenter };
            _lblTopGpu = new Label { Text = "GPU --°", Location = new Point(382, 12), Size = new Size(88, 24), Font = new Font("Consolas", 8.8f, FontStyle.Bold), ForeColor = Color.LimeGreen, BackColor = BgCard, TextAlign = ContentAlignment.MiddleCenter };
            _lblTopRam = new Label { Text = "RAM --%", Location = new Point(476, 12), Size = new Size(78, 24), Font = new Font("Consolas", 8.8f, FontStyle.Bold), ForeColor = Color.MediumPurple, BackColor = BgCard, TextAlign = ContentAlignment.MiddleCenter };
            _lblTopFps = new Label { Text = "RLE16 --", Location = new Point(560, 12), Size = new Size(94, 24), Font = new Font("Consolas", 8.2f, FontStyle.Bold), ForeColor = Color.FromArgb(90, 240, 180), BackColor = BgCard, TextAlign = ContentAlignment.MiddleCenter };

            _cmbTopLang = MkCombo(662, 12, 66);
            _cmbTopLang.Items.AddRange(new object[] { "TR", "EN", "中文" });
            _cmbTopLang.SelectedIndex = (int)Loc.Current;
            _cmbTopLang.SelectedIndexChanged += (s, e) => {
                if (_suppressEvents) return;
                ChangeLanguage((AppLang)_cmbTopLang.SelectedIndex);
            };
            _btnTopSync = MkBtn(Loc.T("btn_sync_clock"), 736, 10, 80, 28, (s, e) => SyncClockWithFeedback(_btnTopSync));
            _btnTopAdmin = MkBtn(Loc.T("btn_admin"), 822, 10, 74, 28, (s, e) => _ctx.RestartAsAdmin());
            _btnTopAdmin.Visible = !HubContext.IsAdmin();

            _topBar.Controls.AddRange(new Control[] { _lblPageTitle, _lblTopCpu, _lblTopGpu, _lblTopRam, _lblTopFps, _cmbTopLang, _btnTopSync, _btnTopAdmin });
            Controls.Add(_topBar);

            _contentHost = new Panel { Location = new Point(212, 48), Size = new Size(908, 652), BackColor = BgCanvas };
            Controls.Add(_contentHost);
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
            _pages[3] = BuildGameProfilesPage();
            _pages[4] = BuildSensorsWeatherPage();
            _pages[5] = BuildFeaturesTogglesPage();
            _pages[6] = BuildFirmwareSettingsPage();
            foreach (var pg in _pages) { pg.Dock = DockStyle.Fill; pg.Visible = false; _contentHost.Controls.Add(pg); }
            ApplyKeyboardColorway(_ctx.Cfg.KeyboardColorway, false);
        }

        void SwitchPage(int idx) {
            _activePage = idx;
            Color ac = Accent;
            Color navBg = Color.FromArgb(16 + ac.R / 10, 20 + ac.G / 10, 28 + ac.B / 10);
            for (int i = 0; i < 7; i++) {
                if (_pages[i] != null) _pages[i].Visible = (i == idx);
                _navBtns[i].BackColor = (i == idx) ? navBg : BgRail;
                _navBtns[i].ForeColor = (i == idx) ? ac : FgMuted;
            }
            if (_navIndicator != null) { _navIndicator.Top = _navBtns[idx].Top + 4; _navIndicator.BackColor = ac; }
            string[] navKeys = { "nav_dashboard", "nav_screens", "nav_rgb", "nav_games", "nav_sensors", "nav_features", "nav_firmware" };
            _lblPageTitle.Text = Loc.T(navKeys[idx]);
            // Keep synced checkboxes fresh across Page 1 / Page 3 / Page 5!
            _suppressEvents = true;
            if (_chkAutoMedia != null) _chkAutoMedia.Checked = _ctx.Cfg.AutoSpotify;
            if (_chkSlide != null) _chkSlide.Checked = _ctx.Cfg.SlideshowEnabled;
            if (_chkGameMaster != null) _chkGameMaster.Checked = _ctx.Cfg.EnableGameProfiles;
            _suppressEvents = false;
            if (idx == 2 && !_rgbLoadedOnce && !X68Ota.IsFlashing) ReadRgbAndHwFromKeyboard();
            if (idx == 4) RefreshSensorPickerList();
            if (idx == 6 && !X68Ota.IsFlashing) RefreshInstalledFw();
        }

        void ChangeLanguage(AppLang lang) {
            Loc.Current = lang;
            _ctx.Cfg.Language = Loc.LangCode(lang);
            _ctx.Cfg.Save();
            ExtraSensors.RefreshWeatherDescLang();
            Text = Loc.T("app_title");
            string[] navKeys = { "nav_dashboard", "nav_screens", "nav_rgb", "nav_games", "nav_sensors", "nav_features", "nav_firmware" };
            string[] icons = { "◈", "▣", "⌨", "🎮", "◎", "⚙", "⚡" };
            for (int i = 0; i < 7; i++) _navBtns[i].Text = "  " + icons[i] + "  " + Loc.T(navKeys[i]);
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
            foreach (var b in _primaryBtns) if (b != null && !b.IsDisposed) { b.BackColor = Darken(ac, 0.44); b.FlatAppearance.BorderColor = ac; }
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
            btnDashSync = MkBtn("🕒 " + Loc.T("btn_sync_clock"), 14, 38, 168, 48, (s, e) => SyncClockWithFeedback(btnDashSync));
            qa.Controls.Add(btnDashSync);
            qa.Controls.Add(MkBtn("🔔 Test Toast", 190, 38, 168, 48, (s, e) => _ctx.TriggerTestToast()));
            qa.Controls.Add(MkBtn("🎤 Mic Mute Toggle", 366, 38, 168, 48, (s, e) => _ctx.RequestMicMuteToggle()));
            qa.Controls.Add(MkBtn("◐ Boss-Key", 14, 98, 168, 48, (s, e) => _ctx.ToggleBlank()));
            qa.Controls.Add(MkBtn("⌨ Native OSD (E10)", 190, 98, 168, 48, (s, e) => _ctx.ToggleNativeOsd()));
            qa.Controls.Add(MkBtn("🎲 " + Loc.T("scr_rand"), 366, 98, 168, 48, (s, e) => _ctx.SelectScreen(_rng.Next(110))));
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

        // ==================== PAGE 1: LIVE SCREENS (110 SYSTEMATIC SCREENS + CRISP 2.5x PIXEL BEZEL) ====================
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
            _lstScreens = new ListBox {
                Location = new Point(8, 8), Size = new Size(414, 492), BackColor = BgInput, ForeColor = FgText,
                BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 9.2f), IntegralHeight = false, ItemHeight = 22
            };
            _lstScreens.SelectedIndexChanged += (s, e) => {
                if (_suppressEvents) return;
                var def = _lstScreens.SelectedItem as ScreenDef;
                if (def == null) return;
                _ctx.SelectScreen(def.Id);
                UpdateSelectedFeatureAndFav(def);
            };
            _lblScreenFeat = new Label { Text = "...", Location = new Point(10, 506), Size = new Size(410, 44), Font = new Font("Segoe UI", 8.4f), ForeColor = Color.FromArgb(165, 220, 245) };
            left.Controls.Add(_lstScreens); left.Controls.Add(_lblScreenFeat);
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

            ctrl.Controls.Add(new Label { Text = "Not: v13 firmware diğer bozuk ekran sayfalarını kökten kapatır; sadece OSD + Canlı Ekran çalışır.", Location = new Point(14, 202), Size = new Size(400, 32), Font = new Font("Segoe UI", 7.8f), ForeColor = FgMuted });
            p.Controls.Add(ctrl);

            _cmbCat.SelectedIndex = 0;
            return p;
        }

        // ==================== PAGE 2: KEYBOARD VISUAL, 21 RGB + MODE 19 PER-KEY + FN LAYER + HARDWARE PARAMS64 ====================
        Panel BuildRgbFnPage() {
            var p = new Panel { BackColor = BgCanvas };
            var stage = MkCard(18, 14, 872, 314);

            // Top Toolbar on Interactive Keyboard Stage
            _chkFnLayer = new CheckBox { Text = "⚡ " + Loc.T("rgb_fn_toggle"), Location = new Point(14, 10), Size = new Size(154, 22), ForeColor = Color.Gold, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold) };
            _chkFnMac = new CheckBox { Text = "Mac", Location = new Point(172, 10), Size = new Size(52, 22), ForeColor = FgMuted };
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
            _btnPaintWasd = MkBtn("WASD", 230, 7, 52, 26, (s, e) => PaintKeyGroup(new[] { 16, 31, 32, 33 }));
            _btnPaintArrows = MkBtn("Oklar", 286, 7, 50, 26, (s, e) => PaintKeyGroup(new[] { 57, 65, 66, 67 }));
            _btnPaintAll = MkBtn("Tümü", 340, 7, 50, 26, (s, e) => PaintAllKeys(_rgbColor));
            _btnEraser = MkBtn("Silgi", 394, 7, 48, 26, (s, e) => { _rgbKb.EraserMode = !_rgbKb.EraserMode; _btnEraser.ForeColor = _rgbKb.EraserMode ? Color.OrangeRed : Color.White; });
            _cmbRgbColorway = MkCombo(448, 8, 106);
            _cmbRgbColorway.Items.AddRange(new object[] { "VGN × Subor", "Retro Cream", "Obsidian", "Polar White" });
            _cmbRgbColorway.SelectedIndex = Math.Max(0, Math.Min(3, _ctx.Cfg.KeyboardColorway));
            _cmbRgbColorway.SelectedIndexChanged += (s, e) => { if (!_suppressEvents) ApplyKeyboardColorway(_cmbRgbColorway.SelectedIndex); };
            stage.Controls.AddRange(new Control[] { _btnPaintWasd, _btnPaintArrows, _btnPaintAll, _btnEraser, _cmbRgbColorway });
            _lblKbHover = MkAccentHdr(Loc.T("rgb_mode_19_hint"), 558, 11, 304, 20, 8.0f);
            _lblKbHover.TextAlign = ContentAlignment.MiddleRight; _lblKbHover.AutoEllipsis = true;
            stage.Controls.Add(_lblKbHover);

            _rgbKb = new VgnX68KeyboardControl { Location = new Point(31, 38), Size = new Size(810, 268), BackColor = BgCard, InteractivePaint = true, AccentColor = Accent, Colorway = (X68Colorway)_ctx.Cfg.KeyboardColorway };
            Array.Copy(_ctx.Cfg.PerKeyColors, _rgbKb.PerKeyColors, 68);
            _rgbKb.KeyHovered += idx => {
                if (idx < 0) { _lblKbHover.Text = _rgbKb.ShowFnLayer ? "Fn kombinasyonunu görmek için tuşun üzerine gelin" : Loc.T("rgb_mode_19_hint"); return; }
                var k = VgnX68Layout.Keys[idx];
                string fn = k.GetFnDesc(_rgbKb.MacFnPreview);
                _lblKbHover.Text = _rgbKb.ShowFnLayer
                    ? ("Fn + " + k.Label + " → " + (string.IsNullOrEmpty(fn) ? "(Normal)" : fn))
                    : string.Format("[{0}] {1} (LED #{2}){3}", idx, k.Label, k.LedIdx, string.IsNullOrEmpty(fn) ? "" : "  |  Fn: " + fn);
            };
            _rgbKb.KeyPainted += (idx, col) => {
                uint hex = (uint)((col.R << 16) | (col.G << 8) | col.B);
                _ctx.Cfg.PerKeyColors[idx] = hex;
                if (_dashKb != null) { _dashKb.PerKeyColors[idx] = hex; _dashKb.Invalidate(); }
                if (_cmbRgbMode.SelectedIndex != 19) _cmbRgbMode.SelectedIndex = 19;
                _rgbKb.PreviewRgbMode = 19;
                _perKeyDirty = true; // Coalesced at 35ms (zero packet storm!)
            };
            stage.Controls.Add(_rgbKb);
            p.Controls.Add(stage);

            // Bottom Col 1: 21 RGB Effects
            var col1 = MkCard(18, 338, 314, 298);
            col1.Controls.Add(MkAccentHdr(Loc.T("rgb_effect"), 12, 10, 280, 18, 8.5f));
            _cmbRgbMode = MkCombo(12, 32, 290);
            _cmbRgbMode.Items.AddRange(new object[] {
                "0  - Kapalı (Off)", "1  - Sütun Dalga (Varsayılan)", "2  - Yavaş Akış / Dalga", "3  - Sabit / Spiral",
                "4  - Spektrum Döngüsü", "5  - Çapraz Tarama", "6  - Eş Merkezli Nabız", "7  - Tuş Tepkili (Reaction)",
                "8  - Tuş Dalga Halkası", "9  - Satır Geçişi", "10 - Yıldız Işığı", "11 - Gökkuşağı Yıldızlar",
                "12 - Bulut Akışı", "13 - Yağmur Damlası", "14 - Yılan (Snake)", "15 - Nefes Alma (Breathing)",
                "16 - Yazma Hızı Parlama", "17 - 4 Renkli Halka", "18 - Tepkili Girdap", "19 - ★ Özel Tek Tuş (Per-Key)", "20 - Ses Senkron Modu"
            });
            _cmbRgbMode.SelectedIndex = 1;
            _cmbRgbMode.SelectedIndexChanged += (s, e) => { _rgbKb.PreviewRgbMode = _cmbRgbMode.SelectedIndex; if (_dashKb != null) { _dashKb.PreviewRgbMode = _cmbRgbMode.SelectedIndex; _dashKb.Invalidate(); } _rgbKb.Invalidate(); };
            col1.Controls.Add(_cmbRgbMode);

            col1.Controls.Add(new Label { Text = Loc.T("rgb_dir"), Location = new Point(12, 66), Size = new Size(100, 18), ForeColor = FgMuted });
            _cmbRgbDir = MkCombo(116, 62, 186);
            _cmbRgbDir.Items.AddRange(new object[] { "İleri (Sol → Sağ)", "Geri (Sağ → Sol)" });
            _cmbRgbDir.SelectedIndex = 0;
            _cmbRgbDir.SelectedIndexChanged += (s, e) => { bool rev = _cmbRgbDir.SelectedIndex == 1; _rgbKb.PreviewRgbReverse = rev; if (_dashKb != null) _dashKb.PreviewRgbReverse = rev; };
            col1.Controls.Add(_cmbRgbDir);

            _lblRgbBrightV = new Label { Text = "Parlaklık: 4/4", Location = new Point(12, 102), Size = new Size(98, 18) };
            _trkRgbBright = new TrackBar { Location = new Point(112, 96), Width = 190, Minimum = 0, Maximum = 4, Value = 4, TickStyle = TickStyle.None };
            _trkRgbBright.ValueChanged += (s, e) => { _lblRgbBrightV.Text = "Parlaklık: " + _trkRgbBright.Value + "/4"; _rgbKb.PreviewRgbBright = _trkRgbBright.Value; _rgbKb.Invalidate(); if (_dashKb != null) { _dashKb.PreviewRgbBright = _trkRgbBright.Value; _dashKb.Invalidate(); } };
            col1.Controls.Add(_lblRgbBrightV); col1.Controls.Add(_trkRgbBright);

            _lblRgbSpeedV = new Label { Text = "Hız: 2/4", Location = new Point(12, 140), Size = new Size(98, 18) };
            _trkRgbSpeed = new TrackBar { Location = new Point(112, 134), Width = 190, Minimum = 0, Maximum = 4, Value = 2, TickStyle = TickStyle.None };
            _trkRgbSpeed.ValueChanged += (s, e) => {
                _lblRgbSpeedV.Text = "Hız: " + _trkRgbSpeed.Value + "/4";
                int fwSpd = 4 - _trkRgbSpeed.Value;
                _rgbKb.PreviewRgbSpeed = fwSpd; if (_dashKb != null) _dashKb.PreviewRgbSpeed = fwSpd;
            };
            col1.Controls.Add(_lblRgbSpeedV); col1.Controls.Add(_trkRgbSpeed);

            _chkRgbRainbow = new CheckBox { Text = Loc.T("rgb_rainbow"), Location = new Point(12, 178), Size = new Size(286, 22), Checked = true };
            _chkRgbRainbow.CheckedChanged += (s, e) => { _rgbKb.PreviewRgbRainbow = _chkRgbRainbow.Checked; _rgbKb.Invalidate(); if (_dashKb != null) { _dashKb.PreviewRgbRainbow = _chkRgbRainbow.Checked; _dashKb.Invalidate(); } };
            col1.Controls.Add(_chkRgbRainbow);

            _btnRgbRead = MkBtn(Loc.T("rgb_read_kb"), 12, 212, 138, 34, (s, e) => ReadRgbAndHwFromKeyboard());
            _btnRgbApply = MkBtn(Loc.T("rgb_apply_kb"), 158, 212, 144, 34, (s, e) => ApplyRgbOnlyToKeyboard(), true);
            _lblRgbStatus = MkAccentHdr("21 RGB modu + Tek Tuş Mod 19 + Donanım ayarları hazır.", 12, 256, 290, 34, 7.8f);
            col1.Controls.AddRange(new Control[] { _btnRgbRead, _btnRgbApply, _lblRgbStatus });
            p.Controls.Add(col1);

            // Bottom Col 2: Color Palette & Per-Key Brush
            var col2 = MkCard(346, 338, 266, 298);
            col2.Controls.Add(MkAccentHdr("RENK PALETİ & TUŞ FIRÇASI", 12, 10, 240, 18, 8.5f));
            _pnlBrushSwatch = new Panel { Location = new Point(12, 36), Size = new Size(54, 32), BackColor = _rgbColor, BorderStyle = BorderStyle.FixedSingle };
            col2.Controls.Add(_pnlBrushSwatch);
            col2.Controls.Add(MkBtn(Loc.T("rgb_custom_col"), 74, 36, 178, 32, (s, e) => {
                using (var cd = new ColorDialog { Color = _rgbColor }) {
                    if (cd.ShowDialog() == DialogResult.OK) SetActiveColor(cd.Color);
                }
            }));
            Color[] sws = {
                Color.FromArgb(0,212,255), Color.FromArgb(234,86,48), Color.FromArgb(30,215,96), Color.White,
                Color.FromArgb(255,140,0), Color.FromArgb(165,70,255), Color.FromArgb(255,225,0), Color.FromArgb(40,120,255),
                Color.HotPink, Color.SpringGreen, Color.Crimson, Color.Black
            };
            for (int i = 0; i < sws.Length; i++) {
                Color c = sws[i];
                var b = new Button { Location = new Point(12 + (i % 4) * 62, 82 + (i / 4) * 38), Size = new Size(54, 30), FlatStyle = FlatStyle.Flat, BackColor = c, Cursor = Cursors.Hand };
                b.FlatAppearance.BorderColor = Color.DimGray;
                b.Click += (s, e) => SetActiveColor(c);
                col2.Controls.Add(b);
            }
            _btnRgbSavePerKey = MkBtn("💾 " + Loc.T("rgb_apply_perkey"), 12, 212, 242, 36, (s, e) => {
                if (X68Ota.IsFlashing) return;
                _ctx.Cfg.Save();
                uint[] snap = (uint[])_ctx.Cfg.PerKeyColors.Clone();
                _lblRgbStatus.Text = "Mod 19 klavyeye kaydediliyor...";
                ThreadPool.QueueUserWorkItem(_ => {
                    bool ok = X68Hid.SavePerKeyRgbMode19(snap);
                    if (IsHandleCreated && !IsDisposed) BeginInvoke((Action)(() => _lblRgbStatus.Text = ok ? "✓ Tek tuş RGB haritası klavyeye kaydedildi (Mod 19)!" : "✗ Klavyeye yazılamadı!"));
                });
            }, true);
            col2.Controls.Add(_btnRgbSavePerKey);
            col2.Controls.Add(new Label { Text = "Boyarken RAM'den canlı önizlenir (0 Flash aşınması); kalıcı kayıt için butona basın.", Location = new Point(12, 256), Size = new Size(242, 34), Font = new Font("Segoe UI", 7.6f), ForeColor = FgMuted });
            p.Controls.Add(col2);

            // Bottom Col 3: Real Hardware Params64 Features (Independent from RGB Apply!)
            var col3 = MkCard(626, 338, 264, 298);
            col3.Controls.Add(MkAccentHdr(Loc.T("rgb_hw_settings"), 12, 10, 240, 18, 8.5f));
            _chkHwWinLock = new CheckBox { Text = "Win Tuşu Kilidi (Params64[21])", Location = new Point(12, 38), Size = new Size(240, 22) };
            _chkHwWasd    = new CheckBox { Text = "WASD ↔ Ok Tuşları Değiştir (P[19])", Location = new Point(12, 68), Size = new Size(240, 22) };
            _chkHwNkro    = new CheckBox { Text = "Tam NKRO Modu / 6KRO (P[20])", Location = new Point(12, 98), Size = new Size(240, 22), Checked = true };
            col3.Controls.AddRange(new Control[] { _chkHwWinLock, _chkHwWasd, _chkHwNkro });

            col3.Controls.Add(new Label { Text = "OS Modu (P[27]):", Location = new Point(12, 134), Size = new Size(106, 20), ForeColor = FgMuted });
            _cmbHwOs = MkCombo(122, 130, 130); _cmbHwOs.Items.AddRange(new object[] { "Windows (0x00)", "macOS (0xFF)" }); _cmbHwOs.SelectedIndex = 0;
            col3.Controls.Add(_cmbHwOs);

            col3.Controls.Add(new Label { Text = "Debounce (P[44]):", Location = new Point(12, 170), Size = new Size(106, 20), ForeColor = FgMuted });
            _cmbHwDebounce = MkCombo(122, 166, 130);
            _cmbHwDebounce.Items.AddRange(new object[] { "0 — En Hızlı (Espor)", "1 — Dengeli (+1 tick)", "2 — Kararlı (+2 tick)", "4 — Çift Tık Koruma" });
            _cmbHwDebounce.SelectedIndex = 0;
            col3.Controls.Add(_cmbHwDebounce);

            col3.Controls.Add(MkBtn("Donanım Ayarlarını Uygula", 12, 212, 240, 36, (s, e) => ApplyHwOnlyToKeyboard()));
            col3.Controls.Add(new Label { Text = "İpucu: BT/2.4G'ye geçerken USB kablosunu çıkarmadan anahtarı kaydırırsanız saat hiç sıfırlanmaz.", Location = new Point(12, 254), Size = new Size(240, 38), Font = new Font("Segoe UI", 7.4f), ForeColor = Color.FromArgb(145, 220, 180) });
            p.Controls.Add(col3);
            return p;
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
                    _rgbColor = Color.FromArgb(d[6], d[7], d[8]); _pnlBrushSwatch.BackColor = _rgbColor;
                    _rgbKb.PreviewStaticColor = _rgbColor; _rgbKb.PaintBrushColor = _rgbColor;
                    if (_dashKb != null) { _dashKb.PreviewStaticColor = _rgbColor; _dashKb.WinLockLedOn = d[21] != 0; _dashKb.Invalidate(); }
                    _rgbKb.WinLockLedOn = d[21] != 0; _rgbKb.Invalidate();
                    _chkHwWasd.Checked = d[19] != 0;
                    _chkHwNkro.Checked = d[20] != 0;
                    _chkHwWinLock.Checked = d[21] != 0;
                    _cmbHwOs.SelectedIndex = d[27] == 0 ? 0 : 1;
                    _cmbHwDebounce.SelectedIndex = d[44] >= 4 ? 3 : d[44] >= 2 ? 2 : d[44] >= 1 ? 1 : 0;
                    _lblRgbStatus.Text = "✓ Tüm RGB ve donanım ayarları okundu (Mod " + d[1] + ").";
                }));
            });
        }

        void ApplyRgbOnlyToKeyboard() {
            if (X68Ota.IsFlashing) return;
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
                        d[1] = (byte)mode; d[2] = (byte)br; d[3] = (byte)fwSpd;
                        d[4] = (byte)(dir == 0 ? 0x00 : 0xFF); d[5] = (byte)(rb ? 0xFF : 0x00);
                        d[6] = col.R; d[7] = col.G; d[8] = col.B; d[33] = 0;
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
                        _rgbKb.WinLockLedOn = wl; _rgbKb.Invalidate();
                        if (_dashKb != null) { _dashKb.WinLockLedOn = wl; _dashKb.Invalidate(); }
                    }
                    _lblRgbStatus.Text = ok ? "✓ Donanım ayarları uygulandı (RGB korunur)!" : "✗ Klavyeye yazılamadı!";
                }));
            });
        }

        // ==================== PAGE 3: GAME AUTO-PROFILES ====================
        Panel BuildGameProfilesPage() {
            var p = new Panel { BackColor = BgCanvas };
            var top = MkCard(18, 14, 872, 68);
            _chkGameMaster = new CheckBox { Text = Loc.T("game_master"), Location = new Point(14, 8), Size = new Size(460, 22), Checked = _ctx.Cfg.EnableGameProfiles, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Color.LimeGreen };
            _chkGameMaster.CheckedChanged += (s, e) => { _ctx.Cfg.EnableGameProfiles = _chkGameMaster.Checked; _ctx.Cfg.Save(); };
            top.Controls.Add(_chkGameMaster);
            top.Controls.Add(new Label { Text = Loc.T("game_master_desc"), Location = new Point(14, 34), Size = new Size(640, 26), Font = new Font("Segoe UI", 8f), ForeColor = FgMuted });
            _lblActiveProc = MkAccentHdr("Aktif: --", 664, 14, 196, 22, 8.5f);
            _lblActiveProc.TextAlign = ContentAlignment.MiddleRight;
            top.Controls.Add(_lblActiveProc);
            p.Controls.Add(top);

            var left = MkCard(18, 94, 444, 542);
            _lstGames = new ListBox { Location = new Point(10, 10), Size = new Size(424, 476), BackColor = BgInput, ForeColor = FgText, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 9.2f), ItemHeight = 24 };
            _lstGames.SelectedIndexChanged += (s, e) => LoadSelectedGameToEditor();
            left.Controls.Add(_lstGames);
            left.Controls.Add(MkBtn(Loc.T("game_add"), 10, 496, 134, 34, (s, e) => {
                var gp = new GameProfile { Enabled = true, ProcessName = "newgame", DisplayName = "Yeni Oyun", ScreenId = 20 };
                _ctx.Cfg.GameProfilesCustomized = true;
                _ctx.Cfg.GameProfiles.Add(gp); _ctx.Cfg.Save(); RefreshGameList(); _lstGames.SelectedIndex = _lstGames.Items.Count - 1;
            }, true));
            left.Controls.Add(MkBtn(Loc.T("game_pick_proc"), 152, 496, 144, 34, (s, e) => PickRunningProcessDialog()));
            left.Controls.Add(MkBtn(Loc.T("game_delete"), 304, 496, 130, 34, (s, e) => {
                int i = _lstGames.SelectedIndex; if (i >= 0 && i < _ctx.Cfg.GameProfiles.Count) { _ctx.Cfg.GameProfilesCustomized = true; _ctx.Cfg.GameProfiles.RemoveAt(i); _ctx.Cfg.Save(); RefreshGameList(); }
            }));
            p.Controls.Add(left);

            var ed = MkCard(476, 94, 414, 542);
            ed.Controls.Add(MkAccentHdr("PROFİL DÜZENLEYİCİ", 14, 12, 380, 20, 9.2f));
            _chkGameEnabled = new CheckBox { Text = "Bu profil aktif", Location = new Point(14, 44), Size = new Size(200, 22), Checked = true };
            ed.Controls.Add(_chkGameEnabled);
            ed.Controls.Add(new Label { Text = "İşlem Adı (.exe olmadan, ör. cs2):", Location = new Point(14, 76), Size = new Size(380, 18), ForeColor = FgMuted });
            _txtGameExe = MkText(14, 98, 384); ed.Controls.Add(_txtGameExe);
            ed.Controls.Add(new Label { Text = "Görünen Ad:", Location = new Point(14, 132), Size = new Size(380, 18), ForeColor = FgMuted });
            _txtGameName = MkText(14, 154, 384); ed.Controls.Add(_txtGameName);
            ed.Controls.Add(new Label { Text = "Bağlı Canlı OSD Ekranı (110 Ekran):", Location = new Point(14, 190), Size = new Size(380, 18), ForeColor = FgMuted });
            _cmbGameScreen = MkCombo(14, 212, 384);
            foreach (var sd in LiveRenderers.Screens) _cmbGameScreen.Items.Add(sd);
            ed.Controls.Add(_cmbGameScreen);

            _chkGameOvRgb = new CheckBox { Text = "Bu oyunda klavye RGB rengini de otomatik değiştir", Location = new Point(14, 254), Size = new Size(384, 22), ForeColor = Color.Gold };
            ed.Controls.Add(_chkGameOvRgb);
            _cmbGameRgbMode = MkCombo(14, 284, 240);
            _cmbGameRgbMode.Items.AddRange(new object[] { "Sabit Renk (Mod 3)", "Nefes Alma (Mod 15)", "Dalga (Mod 1)", "Tuş Tepkili (Mod 7)" });
            _cmbGameRgbMode.SelectedIndex = 0;
            _pnlGameColor = new Panel { Location = new Point(264, 282), Size = new Size(46, 26), BackColor = _gameRgbColor, BorderStyle = BorderStyle.FixedSingle };
            ed.Controls.Add(_cmbGameRgbMode); ed.Controls.Add(_pnlGameColor);
            ed.Controls.Add(MkBtn("Renk", 318, 281, 80, 28, (s, e) => { using (var cd = new ColorDialog { Color = _gameRgbColor }) if (cd.ShowDialog() == DialogResult.OK) { _gameRgbColor = cd.Color; _pnlGameColor.BackColor = cd.Color; } }));
            _chkGameRgbRainbow = new CheckBox { Text = "Gökkuşağı / Çoklu Renk (Rainbow)", Location = new Point(14, 318), Size = new Size(300, 22), ForeColor = FgMuted };
            ed.Controls.Add(_chkGameRgbRainbow);

            ed.Controls.Add(MkBtn("💾 " + Loc.T("btn_save"), 14, 354, 188, 38, (s, e) => SaveEditorToGame(), true));
            ed.Controls.Add(MkBtn("👁 " + Loc.T("game_test"), 210, 354, 188, 38, (s, e) => {
                var sd = _cmbGameScreen.SelectedItem as ScreenDef; if (sd != null) _ctx.SelectScreen(sd.Id);
            }));
            _lblGameStatus = new Label { Text = "", Location = new Point(14, 404), Size = new Size(384, 24), ForeColor = Color.LimeGreen };
            ed.Controls.Add(_lblGameStatus);
            p.Controls.Add(ed);

            RefreshGameList();
            return p;
        }

        void RefreshGameList() {
            _lstGames.Items.Clear();
            foreach (var gp in _ctx.Cfg.GameProfiles)
                _lstGames.Items.Add(string.Format("{0} {1} ({2}.exe) → {3}", gp.Enabled ? "●" : "○", gp.DisplayName, gp.ProcessName, LiveRenderers.FindById(gp.ScreenId).Code));
            if (_lstGames.Items.Count > 0 && _lstGames.SelectedIndex < 0) _lstGames.SelectedIndex = 0;
        }
        void LoadSelectedGameToEditor() {
            int i = _lstGames.SelectedIndex; if (i < 0 || i >= _ctx.Cfg.GameProfiles.Count) return;
            var gp = _ctx.Cfg.GameProfiles[i];
            _chkGameEnabled.Checked = gp.Enabled; _txtGameExe.Text = gp.ProcessName; _txtGameName.Text = gp.DisplayName;
            for (int k = 0; k < _cmbGameScreen.Items.Count; k++) if (((ScreenDef)_cmbGameScreen.Items[k]).Id == gp.ScreenId) { _cmbGameScreen.SelectedIndex = k; break; }
            _chkGameOvRgb.Checked = gp.OverrideRgb;
            int[] map = { 3, 15, 1, 7 }; int mIdx = Array.IndexOf(map, gp.RgbMode);
            _cmbGameRgbMode.SelectedIndex = mIdx >= 0 ? mIdx : 0;
            _chkGameRgbRainbow.Checked = gp.RgbRainbow;
            _gameRgbColor = Color.FromArgb(gp.RgbR, gp.RgbG, gp.RgbB); _pnlGameColor.BackColor = _gameRgbColor;
        }
        void SaveEditorToGame() {
            int i = _lstGames.SelectedIndex; if (i < 0 || i >= _ctx.Cfg.GameProfiles.Count) return;
            var gp = _ctx.Cfg.GameProfiles[i];
            gp.Enabled = _chkGameEnabled.Checked;
            gp.ProcessName = _txtGameExe.Text.Trim().ToLowerInvariant().Replace(".exe", "");
            gp.DisplayName = _txtGameName.Text.Trim();
            var sd = _cmbGameScreen.SelectedItem as ScreenDef; if (sd != null) gp.ScreenId = sd.Id;
            gp.OverrideRgb = _chkGameOvRgb.Checked;
            int[] map = { 3, 15, 1, 7 }; gp.RgbMode = map[Math.Max(0, _cmbGameRgbMode.SelectedIndex)];
            gp.RgbRainbow = _chkGameRgbRainbow.Checked;
            gp.RgbR = _gameRgbColor.R; gp.RgbG = _gameRgbColor.G; gp.RgbB = _gameRgbColor.B;
            _ctx.Cfg.GameProfilesCustomized = true;
            _ctx.Cfg.Save(); RefreshGameList(); _lstGames.SelectedIndex = i;
            _lblGameStatus.Text = "✓ Oyun profili kaydedildi!";
        }
        void PickRunningProcessDialog() {
            var procs = ExtraSensors.ListUserRunningProcesses();
            using (var dlg = new Form { Text = "Çalışan Uygulamadan Yeni Profil Ekle", Size = new Size(340, 420), StartPosition = FormStartPosition.CenterParent, BackColor = BgCard, ForeColor = FgText, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false }) {
                var lb = new ListBox { Location = new Point(12, 12), Size = new Size(300, 315), BackColor = BgInput, ForeColor = FgText };
                foreach (var pr in procs) lb.Items.Add(pr);
                var ok = MkBtn("+ Yeni Profil Olarak Ekle", 12, 336, 300, 34, (s, e) => {
                    if (lb.SelectedItem != null) {
                        string pn = lb.SelectedItem.ToString();
                        var gp = new GameProfile { Enabled = true, ProcessName = pn.ToLowerInvariant(), DisplayName = pn, ScreenId = 20 };
                        _ctx.Cfg.GameProfilesCustomized = true;
                        _ctx.Cfg.GameProfiles.Add(gp); _ctx.Cfg.Save(); RefreshGameList(); _lstGames.SelectedIndex = _lstGames.Items.Count - 1;
                        dlg.DialogResult = DialogResult.OK;
                    }
                }, true);
                dlg.Controls.Add(lb); dlg.Controls.Add(ok);
                dlg.ShowDialog(this);
            }
        }

        // ==================== PAGE 4: ULTRA-SIMPLE UNIVERSAL PLUG-AND-PLAY SENSORS + WEATHER + TOOLS ====================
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

            // Friendly 1-Click Beginner Helper Bar (Visible when CPU temp needs helper or for easy setup!)
            _pnlCpuHelpBar = MkCard(14, 166, 844, 62);
            _pnlCpuHelpBar.Controls.Add(new Label {
                Text = "💡 Herhangi bir PC'de (AMD/Intel/ASUS/MSI/HP/Lenovo) CPU sıcaklığı görünmüyorsa ücretsiz LibreHardwareMonitor veya HWiNFO64 (Shared Memory) açmanız yeterlidir — uygulama otomatik tanır.",
                Location = new Point(10, 6), Size = new Size(540, 48), Font = new Font("Segoe UI", 8.0f), ForeColor = Color.FromArgb(220, 232, 248)
            });
            _pnlCpuHelpBar.Controls.Add(MkBtn("⬇ LibreHardwareMonitor", 560, 14, 148, 32, (s, e) => { try { Process.Start(new ProcessStartInfo("https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/releases") { UseShellExecute = true }); } catch { } }));
            _pnlCpuHelpBar.Controls.Add(MkBtn("⬇ HWiNFO64", 716, 14, 118, 32, (s, e) => { try { Process.Start(new ProcessStartInfo("https://www.hwinfo.com/download/") { UseShellExecute = true }); } catch { } }));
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

            tl.Controls.Add(new Label { Text = "Pomodoro (dk):", Location = new Point(14, 42), Size = new Size(92, 20) });
            _numPomo = new NumericUpDown { Location = new Point(110, 39), Width = 54, Minimum = 1, Maximum = 120, Value = _ctx.Cfg.PomodoroMinutes, BackColor = BgInput, ForeColor = FgText };
            _numPomo.ValueChanged += (s, e) => { _ctx.Cfg.PomodoroMinutes = (int)_numPomo.Value; _ctx.Cfg.Save(); _ctx.ApplyConfigToState(); };
            _lblPomoLive = new Label { Text = "25:00", Location = new Point(172, 41), Size = new Size(76, 20), Font = new Font("Consolas", 10f, FontStyle.Bold), ForeColor = Color.White };
            tl.Controls.Add(_numPomo); tl.Controls.Add(_lblPomoLive);
            tl.Controls.Add(MkBtn("Başlat/Dur", 252, 36, 92, 28, (s, e) => _ctx.PomoToggle()));
            tl.Controls.Add(MkBtn("Sıfırla", 350, 36, 76, 28, (s, e) => _ctx.PomoReset()));

            _lblSwLive = new Label { Text = "Kronometre: 00:00.0", Location = new Point(14, 78), Size = new Size(194, 20), Font = new Font("Consolas", 9.5f, FontStyle.Bold), ForeColor = Color.Cyan };
            tl.Controls.Add(_lblSwLive);
            _btnSwToggle = MkBtn("Başlat", 214, 73, 68, 28, (s, e) => _ctx.SwToggle());
            tl.Controls.Add(_btnSwToggle);
            tl.Controls.Add(MkBtn("Tur", 288, 73, 62, 28, (s, e) => _ctx.SwLap()));
            tl.Controls.Add(MkBtn("Sıfırla", 356, 73, 70, 28, (s, e) => _ctx.SwReset()));

            tl.Controls.Add(new Label { Text = "Yapışkan Not:", Location = new Point(14, 118), Size = new Size(96, 20), ForeColor = FgMuted });
            _txtNote = MkText(114, 115, 312, _ctx.Cfg.StickyNote); tl.Controls.Add(_txtNote);

            tl.Controls.Add(new Label { Text = "Geri Sayım:", Location = new Point(14, 154), Size = new Size(96, 20), ForeColor = FgMuted });
            _txtCdLabel = MkText(114, 151, 146, _ctx.Cfg.CountdownLabel);
            DateTime cdDt; if (!DateTime.TryParseExact(_ctx.Cfg.CountdownDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out cdDt)) cdDt = DateTime.Now.AddDays(30);
            _dtpCd = new DateTimePicker { Location = new Point(268, 150), Width = 158, Format = DateTimePickerFormat.Short, Value = cdDt };
            tl.Controls.Add(_txtCdLabel); tl.Controls.Add(_dtpCd);

            tl.Controls.Add(new Label { Text = "Motivasyon Sözü:", Location = new Point(14, 190), Size = new Size(96, 20), ForeColor = FgMuted });
            _txtQuote = MkText(114, 187, 312, _ctx.Cfg.QuoteText); tl.Controls.Add(_txtQuote);

            tl.Controls.Add(MkBtn("💾 NOT / GERİ SAYIM / SÖZ KAYDET", 14, 232, 412, 36, (s, e) => {
                _ctx.Cfg.StickyNote = _txtNote.Text.Trim(); _ctx.Cfg.CountdownLabel = _txtCdLabel.Text.Trim();
                _ctx.Cfg.CountdownDate = _dtpCd.Value.ToString("yyyy-MM-dd"); _ctx.Cfg.QuoteText = _txtQuote.Text.Trim();
                _ctx.Cfg.Save(); _ctx.ApplyConfigToState(); _lblToolsStatus.Text = "✓ Kaydedildi ve P01–P06 ekranlarına uygulandı!";
            }, true));
            _lblToolsStatus = new Label { Text = "P01–P06 ve kombine ekranlarla canlı senkronize çalışır.", Location = new Point(14, 282), Size = new Size(412, 36), Font = new Font("Segoe UI", 8.2f), ForeColor = Color.LimeGreen };
            tl.Controls.Add(_lblToolsStatus);
            p.Controls.Add(tl);

            RefreshSensorPickerList();
            return p;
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

            addToggle("feat_auto_media",   "feat_auto_media_d", _ctx.Cfg.AutoSpotify,         v => _ctx.Cfg.AutoSpotify = v);
            addToggle("feat_media_art",    "feat_media_art_d",  _ctx.Cfg.FetchMediaArt,       v => _ctx.Cfg.FetchMediaArt = v);
            addToggle("feat_coreaudio",    "feat_coreaudio_d",  _ctx.Cfg.EnableCoreAudioEq,   v => _ctx.Cfg.EnableCoreAudioEq = v);
            addToggle("feat_slideshow",    "feat_slideshow_d",  _ctx.Cfg.SlideshowEnabled,    v => _ctx.Cfg.SlideshowEnabled = v);
            addToggle("feat_rle16",        "feat_rle16_d",      _ctx.Cfg.EnableRle16Turbo,    v => { _ctx.Cfg.EnableRle16Turbo = v; _ctx.ForceRefreshFrame(); });
            addToggle("feat_clk_sync",     "feat_clk_sync_d",   _ctx.Cfg.AutoClockSync,       v => _ctx.Cfg.AutoClockSync = v);
            addToggle("feat_hotkeys",      "feat_hotkeys_d",    _ctx.Cfg.EnableGlobalHotkeys, v => { _ctx.Cfg.EnableGlobalHotkeys = v; SyncGlobalHotkeys(); });
            addToggle("feat_idle_dim",     "feat_idle_dim_d",   _ctx.Cfg.EnableIdleDimming,   v => _ctx.Cfg.EnableIdleDimming = v);
            addToggle("feat_game_winlock", "feat_game_winlock_d", _ctx.Cfg.AutoWinLockInGames, v => _ctx.Cfg.AutoWinLockInGames = v);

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
            abt.Controls.Add(MkAccentHdr("VGN X68 HUB v4.1 PRO", 16, 14, 292, 24, 12f));
            abt.Controls.Add(new Label {
                Text = "• 110 Canlı Ekran (11 Kategori × 10)\n• Gerçek VGN X68 Retro / Obsidian / Polar Görünüm\n• Firmware v13: Sadece OSD + RLE16 + Saat Koruması\n• 21 RGB Efekti + Tek Tuş Boyama (Mod 19)\n• Evrensel Tak-Çalıştır PC Sensörleri\n• Oyun Profilleri + Canlı TFT Toast Bildirimleri\n• Açık Kaynak (MIT) • 0 Harici DLL",
                Location = new Point(16, 44), Size = new Size(292, 134), Font = new Font("Segoe UI", 8.3f), ForeColor = FgText
            });
            abt.Controls.Add(new Label { Text = "Geliştirici / Creator:  ◆ " + HubConfig.AuthorName, Location = new Point(16, 186), Size = new Size(292, 22), Font = new Font("Segoe UI", 9.0f, FontStyle.Bold), ForeColor = Color.White });
            abt.Controls.Add(MkBtn("🌐 " + Loc.T("open_github"), 16, 216, 292, 38, (s, e) => { try { Process.Start(new ProcessStartInfo(HubConfig.GithubUrl) { UseShellExecute = true }); } catch { } }, true));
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

        // ==================== SCREEN LIST HELPERS & LIVE UI REFRESH ====================
        void StepVisibleList(int delta) { if (_lstScreens.Items.Count == 0) return; int i = _lstScreens.SelectedIndex; _lstScreens.SelectedIndex = (i < 0 ? 0 : (i + delta + _lstScreens.Items.Count) % _lstScreens.Items.Count); }
        void PickRandomScreen() { if (_lstScreens.Items.Count <= 1) return; int c = _lstScreens.SelectedIndex, p = c; for (int t = 0; t < 10 && p == c; t++) p = _rng.Next(_lstScreens.Items.Count); _lstScreens.SelectedIndex = p; }
        void UpdateSelectedFeatureAndFav(ScreenDef def) {
            _lblScreenFeat.Text = def.Features;
            bool fav = _ctx.Cfg.Favorites.Contains(def.Id);
            _btnFavToggle.Text = fav ? Loc.T("scr_fav_rem") : Loc.T("scr_fav_add");
            _btnFavToggle.ForeColor = fav ? Color.Gold : Color.White;
        }
        void ToggleSelectedFavorite() {
            var def = _lstScreens.SelectedItem as ScreenDef; if (def == null) return;
            if (_ctx.Cfg.Favorites.Contains(def.Id)) _ctx.Cfg.Favorites.Remove(def.Id); else _ctx.Cfg.Favorites.Add(def.Id);
            _ctx.Cfg.Save(); UpdateSelectedFeatureAndFav(def);
            if (_cmbCat.SelectedIndex == 1) PopulateScreenList();
        }
        public void SyncSelectedScreen() {
            _suppressEvents = true;
            for (int i = 0; i < _lstScreens.Items.Count; i++) if (((ScreenDef)_lstScreens.Items[i]).Id == _ctx.Cfg.ActiveMode) { _lstScreens.SelectedIndex = i; UpdateSelectedFeatureAndFav((ScreenDef)_lstScreens.Items[i]); break; }
            _suppressEvents = false;
        }
        void PopulateScreenList() {
            int ci = Math.Max(0, _cmbCat.SelectedIndex);
            string catKey = LiveRenderers.CategoryKeys[ci];
            string q = (_txtSearch.Text ?? "").Trim();
            _suppressEvents = true;
            _lstScreens.BeginUpdate(); _lstScreens.Items.Clear(); int sel = -1;
            foreach (var sd in LiveRenderers.Screens) {
                bool match = (catKey == "cat_all") || (catKey == "cat_fav" && _ctx.Cfg.Favorites.Contains(sd.Id)) || (sd.CatKey == catKey) || (sd.SecCatKey == catKey);
                if (!match) continue;
                if (q.Length > 0 && sd.DisplayName.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0 && sd.Features.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0 && sd.NameEn.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0) continue;
                int i = _lstScreens.Items.Add(sd); if (sd.Id == _ctx.Cfg.ActiveMode) sel = i;
            }
            _lstScreens.EndUpdate();
            if (sel >= 0) { _lstScreens.SelectedIndex = sel; UpdateSelectedFeatureAndFav((ScreenDef)_lstScreens.Items[sel]); }
            else if (_lstScreens.Items.Count > 0) UpdateSelectedFeatureAndFav((ScreenDef)_lstScreens.Items[0]);
            _suppressEvents = false;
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
            _lblTopFps.Text = (X68Hid.IsConnected && st.PacketsSent > 0) ? string.Format("{0:F1} FPS -{1}%", st.Fps, st.SavedPct) : (X68Ota.SupportsRle16(X68Ota.LastKnownCrc) ? "RLE16 HAZIR" : "BEKLİYOR");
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
            _dProfStatus.Text = "Profil: " + (string.IsNullOrEmpty(s.ActiveProfileName) ? "Masaüstü" : s.ActiveProfileName) + (string.IsNullOrEmpty(s.ActiveProcessName) ? "" : " (" + s.ActiveProcessName + ")");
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
                _lblSensRamCard.Text = string.Format("RAM {0:F1}/{1:F0} GB (%{2})\n✓ Ping {3}ms{4}", s.RamUsedGb, s.RamTotalGb, s.RamPct, s.PingMs >= 0 ? s.PingMs.ToString() : "--", kbP);
            }

            if (_lblActiveProc != null) _lblActiveProc.Text = "Aktif: " + (string.IsNullOrEmpty(s.ActiveProcessName) ? "--" : s.ActiveProcessName + ".exe");
            if (_lblPomoLive != null) _lblPomoLive.Text = string.Format("{0:D2}:{1:D2} {2}", s.PomoSecLeft / 60, s.PomoSecLeft % 60, s.PomoRunning ? "●" : "");
            if (_lblSwLive != null) _lblSwLive.Text = string.Format("Kronometre: {0:D2}:{1:00.0}", (int)(s.SwElapsedSec / 60), s.SwElapsedSec % 60);
            if (_btnSwToggle != null) _btnSwToggle.Text = s.SwRunning ? "Durdur" : "Başlat";

            // Zero-allocation crisp NearestNeighbor TFT Previews (no 9x/sec Clone thrashing!)
            _ctx.CopyPreviewInto(_picMiniTft.FrameBuffer);
            _picMiniTft.Invalidate();
            if (_activePage == 0 && _dashKb != null) {
                _dashKb.CapsLedOn = s.CapsLockOn; _dashKb.ConnectedLedOn = X68Hid.IsConnected;
                _dashKb.UpdateLiveTft(_picMiniTft.FrameBuffer);
            } else if (_activePage == 1 && _picLive != null) {
                _ctx.CopyPreviewInto(_picLive.FrameBuffer);
                _picLive.Invalidate();
            } else if (_activePage == 2 && _rgbKb != null) {
                _rgbKb.CapsLedOn = s.CapsLockOn; _rgbKb.ConnectedLedOn = X68Hid.IsConnected;
                _rgbKb.UpdateLiveTft(_picMiniTft.FrameBuffer);
            }
        }
    }
}
