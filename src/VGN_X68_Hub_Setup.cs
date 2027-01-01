using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;
using VgnX68Hub;

namespace VgnX68HubSetup {
    static class Program {
        [STAThread]
        static void Main() {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (!IsAdmin()) {
                MessageBox.Show("Administrator rights are required to install " + AppMeta.FullTitle + ".", "VGN X68 Hub Setup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Application.Run(new SetupForm());
        }
        static bool IsAdmin() {
            try { using (var id = WindowsIdentity.GetCurrent()) return new WindowsPrincipal(id).IsInRole(WindowsBuiltInRole.Administrator); }
            catch { return false; }
        }
    }

    class SetupForm : Form {
        static readonly string InstallDir   = @"C:\Program Files\VGN X68 Hub";
        static readonly string DestExe      = Path.Combine(InstallDir, "VGN_X68_Hub.exe");
        static readonly string DestSetup    = Path.Combine(InstallDir, "VGN_X68_Hub_Setup.exe");
        static readonly string TaskName     = "VGN_X68_Hub_AutoStart";
        static readonly string UninstallKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\VGN_X68_Hub";

        [DllImport("shell32.dll")]
        static extern void SHChangeNotify(uint wEventId, uint uFlags, IntPtr dwItem1, IntPtr dwItem2);
        const uint SHCNE_ASSOCCHANGED = 0x08000000u;

        Label _lblStatus;
        ProgressBar _prg;
        Button _btnInstall, _btnUninstall;
        CheckBox _chkAutoStart, _chkDesktop, _chkLaunch;
        bool _busy = false;

        public SetupForm() {
            AutoScaleMode = AutoScaleMode.None;
            Text = AppMeta.FullTitle + " — Kurulum / Installer";
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            ClientSize = new Size(510, 355);
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(13, 17, 26); ForeColor = Color.FromArgb(241, 245, 255); Font = new Font("Segoe UI", 9.2f);
            FormClosing += (s, e) => { if (_busy) e.Cancel = true; };

            var hdr = new Panel { Location = new Point(0, 0), Size = new Size(510, 82), BackColor = Color.FromArgb(19, 24, 36) };
            hdr.Controls.Add(new Label { Text = AppMeta.FullTitle, Location = new Point(18, 12), Size = new Size(470, 28), Font = new Font("Segoe UI", 14.5f, FontStyle.Bold), ForeColor = Color.FromArgb(0, 217, 181) });
            hdr.Controls.Add(new Label { Text = AppMeta.ScreenTotal + " Ekran (" + AppMeta.CategoryCount + "×" + AppMeta.PerCategory + ") • " + AppMeta.LiveRgbCount + " Canlı RGB • Pomodoro & Odak • FW v13", Location = new Point(20, 44), Size = new Size(475, 18), Font = new Font("Segoe UI", 8.4f), ForeColor = Color.FromArgb(165, 180, 205) });
            hdr.Controls.Add(new Label { Text = "by Selçuk Enes Emik  •  github.com/selcukenes0/vgn-x68-hub", Location = new Point(20, 62), Size = new Size(475, 16), Font = new Font("Consolas", 7.8f), ForeColor = Color.FromArgb(115, 135, 165) });
            Controls.Add(hdr);

            bool installed = File.Exists(DestExe);
            Controls.Add(new Label { Text = "Kurulum Konumu / Install Path: " + InstallDir, Location = new Point(20, 96), Size = new Size(470, 20), ForeColor = Color.FromArgb(175, 185, 202) });

            _chkAutoStart = new CheckBox { Text = "PC açılışında sağ altta otomatik başlat (Yönetici, pilde de çalışır)", Location = new Point(20, 126), Size = new Size(470, 22), Checked = true };
            _chkDesktop   = new CheckBox { Text = "Masaüstü ve Başlat Menüsü kısayolu oluştur", Location = new Point(20, 154), Size = new Size(470, 22), Checked = true };
            _chkLaunch    = new CheckBox { Text = "Kurulum bitince " + AppMeta.FullTitle + "'ı hemen başlat", Location = new Point(20, 182), Size = new Size(470, 22), Checked = true };
            Controls.AddRange(new Control[] { _chkAutoStart, _chkDesktop, _chkLaunch });

            _prg = new ProgressBar { Location = new Point(20, 220), Size = new Size(470, 18) };
            _lblStatus = new Label { Text = installed ? "Mevcut kurulum bulundu — " + AppMeta.ShortVersion + "'e güncellemeye / onarmaya hazır." : "Tek tıkla kuruluma hazır.", Location = new Point(20, 246), Size = new Size(470, 24), ForeColor = Color.FromArgb(130, 220, 255) };
            Controls.Add(_prg); Controls.Add(_lblStatus);

            _btnInstall = new Button {
                Text = installed ? AppMeta.ShortVersion.ToUpperInvariant() + " GÜNCELLE / ONAR" : "KURULUMU BAŞLAT",
                Location = new Point(20, 286), Size = new Size(installed ? 290 : 470, 42),
                FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(0, 138, 168), ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.8f, FontStyle.Bold), Cursor = Cursors.Hand
            };
            _btnInstall.FlatAppearance.BorderColor = Color.Cyan;
            _btnInstall.Click += (s, e) => DoInstall();
            Controls.Add(_btnInstall);

            _btnUninstall = new Button {
                Text = "KALDIR", Location = new Point(322, 286), Size = new Size(168, 42),
                FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(95, 34, 42), ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Visible = installed, Cursor = Cursors.Hand
            };
            _btnUninstall.FlatAppearance.BorderColor = Color.IndianRed;
            _btnUninstall.Click += (s, e) => DoUninstall();
            Controls.Add(_btnUninstall);
        }

        void SetProgress(int pct, string msg) { _prg.Value = Math.Max(0, Math.Min(100, pct)); _lblStatus.Text = msg; Application.DoEvents(); }

        void KillRunning() {
            // First signal graceful exit so hidden tray app cleans up its NotifyIcon (zero ghost tray icon!)
            try {
                EventWaitHandle ev;
                if (EventWaitHandle.TryOpenExisting("VGN_X68_Hub_ExitEvent_v4", out ev)) {
                    using (ev) ev.Set();
                    Thread.Sleep(600);
                }
            } catch { }
            foreach (string name in new[] { "VGN_X68_Hub", "X68Monitor_v3", "X68Monitor_v2", "X68Monitor" }) {
                foreach (var p in Process.GetProcessesByName(name)) {
                    try {
                        if (!p.HasExited) { p.CloseMainWindow(); if (!p.WaitForExit(1000)) p.Kill(); p.WaitForExit(1200); }
                    } catch { }
                    finally { try { p.Dispose(); } catch { } }
                }
            }
            Thread.Sleep(250);
        }

        int RunCmd(string file, string args) {
            using (var p = Process.Start(new ProcessStartInfo(file, args) { UseShellExecute = false, CreateNoWindow = true })) { p.WaitForExit(); return p.ExitCode; }
        }

        void CreateShortcut(string lnkPath, string targetPath) {
            try {
                Type st = Type.GetTypeFromProgID("WScript.Shell"); object sh = Activator.CreateInstance(st);
                object sc = st.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, sh, new object[] { lnkPath });
                Type sct = sc.GetType();
                sct.InvokeMember("TargetPath", BindingFlags.SetProperty, null, sc, new object[] { targetPath });
                sct.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, sc, new object[] { Path.GetDirectoryName(targetPath) });
                sct.InvokeMember("IconLocation", BindingFlags.SetProperty, null, sc, new object[] { targetPath + ",0" });
                sct.InvokeMember("Description", BindingFlags.SetProperty, null, sc, new object[] { AppMeta.FullTitle + " — " + AppMeta.ScreenTotal + " Unique Screens (" + AppMeta.CategoryCount + "×" + AppMeta.PerCategory + ") & " + AppMeta.LiveRgbCount + " Live RGB" });
                sct.InvokeMember("Save", BindingFlags.InvokeMethod, null, sc, null);
            } catch { }
        }

        bool RegisterLaptopSafeAutoStartTask() {
            string xmlPath = Path.Combine(Path.GetTempPath(), "vgn_x68_task_" + Guid.NewGuid().ToString("N") + ".xml");
            try {
                string userId = WindowsIdentity.GetCurrent().Name;
                string xml = "<?xml version=\"1.0\" encoding=\"UTF-16\"?>\r\n" +
                    "<Task version=\"1.2\" xmlns=\"http://schemas.microsoft.com/windows/2004/01/mit/task\">\r\n" +
                    "  <Triggers><LogonTrigger><Enabled>true</Enabled></LogonTrigger></Triggers>\r\n" +
                    "  <Principals><Principal id=\"Author\"><UserId>" + System.Security.SecurityElement.Escape(userId) + "</UserId><LogonType>InteractiveToken</LogonType><RunLevel>HighestAvailable</RunLevel></Principal></Principals>\r\n" +
                    "  <Settings><MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy><DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries><StopIfGoingOnBatteries>false</StopIfGoingOnBatteries><AllowHardTerminate>true</AllowHardTerminate><StartWhenAvailable>true</StartWhenAvailable><RunOnlyIfNetworkAvailable>false</RunOnlyIfNetworkAvailable><AllowStartOnDemand>true</AllowStartOnDemand><Enabled>true</Enabled><Hidden>false</Hidden><ExecutionTimeLimit>PT0S</ExecutionTimeLimit><Priority>5</Priority></Settings>\r\n" +
                    "  <Actions Context=\"Author\"><Exec><Command>" + System.Security.SecurityElement.Escape(DestExe) + "</Command><Arguments>--tray</Arguments></Exec></Actions>\r\n</Task>";
                File.WriteAllText(xmlPath, xml, Encoding.Unicode);
                return RunCmd("schtasks.exe", "/Create /TN \"" + TaskName + "\" /XML \"" + xmlPath + "\" /F") == 0;
            } catch { return false; }
            finally { try { if (File.Exists(xmlPath)) File.Delete(xmlPath); } catch { } }
        }

        void DoInstall() {
            _busy = true; _btnInstall.Enabled = false; _btnUninstall.Enabled = false; ControlBox = false;
            try {
                SetProgress(15, "Eski süreçler kapatılıyor..."); KillRunning();
                SetProgress(40, AppMeta.FullTitle + " çıkarılıyor...");
                Directory.CreateDirectory(InstallDir);
                using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("VGN_X68_Hub.exe")) {
                    if (s == null) throw new Exception("Embedded VGN_X68_Hub.exe not found!");
                    using (var fs = File.Create(DestExe)) s.CopyTo(fs);
                }
                if (!string.Equals(Path.GetFullPath(Application.ExecutablePath), Path.GetFullPath(DestSetup), StringComparison.OrdinalIgnoreCase))
                    File.Copy(Application.ExecutablePath, DestSetup, true);

                SetProgress(65, "Açılış görevi yapılandırılıyor...");
                RunCmd("schtasks.exe", "/Delete /TN \"" + TaskName + "\" /F");
                if (_chkAutoStart.Checked && !RegisterLaptopSafeAutoStartTask())
                    RunCmd("schtasks.exe", "/Create /TN \"" + TaskName + "\" /TR \"\\\"" + DestExe + "\\\" --tray\" /SC ONLOGON /RL HIGHEST /F");

                SetProgress(84, "Kısayollar ve kayıt defteri oluşturuluyor...");
                if (_chkDesktop.Checked) {
                    CreateShortcut(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory), "VGN X68 Hub.lnk"), DestExe);
                    CreateShortcut(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu), "Programs", "VGN X68 Hub.lnk"), DestExe);
                }
                using (var rk = Registry.LocalMachine.CreateSubKey(UninstallKey)) {
                    rk.SetValue("DisplayName", AppMeta.FullTitle);
                    rk.SetValue("DisplayVersion", AppMeta.Version);
                    rk.SetValue("Publisher", "Selçuk Enes Emik");
                    rk.SetValue("URLInfoAbout", "https://github.com/selcukenes0/vgn-x68-hub");
                    rk.SetValue("DisplayIcon", DestExe + ",0");
                    rk.SetValue("InstallLocation", InstallDir);
                    rk.SetValue("UninstallString", "\"" + DestSetup + "\"");
                    rk.SetValue("NoModify", 1, RegistryValueKind.DWord);
                    rk.SetValue("NoRepair", 1, RegistryValueKind.DWord);
                }
                try { SHChangeNotify(SHCNE_ASSOCCHANGED, 0, IntPtr.Zero, IntPtr.Zero); } catch { }
                SetProgress(100, "Kurulum tamamlandı!");
                if (_chkLaunch.Checked) Process.Start(new ProcessStartInfo(DestExe) { WorkingDirectory = InstallDir, UseShellExecute = true });
                MessageBox.Show(AppMeta.FullTitle + " başarıyla kuruldu!\n\n• " + AppMeta.ScreenTotal + " Ekran (" + AppMeta.CategoryCount + "×" + AppMeta.PerCategory + ") • " + AppMeta.LiveRgbCount + " Canlı Hub RGB\n• 15 Renkli Zemin Ekranı + TFT Zemin Tonu Filtresi\n• Pomodoro & Odak Sekmesi • Ctrl+Alt+L: Canlı RGB Aç/Kapat\n• Not: Setup imzasızdır (açık kaynak); SmartScreen çıkarsa 'Ek bilgi > Yine de çalıştır' seçin.", "Kurulum Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _busy = false; Close();
            } catch (Exception ex) {
                _busy = false; ControlBox = true; _lblStatus.Text = "Hata: " + ex.Message;
                MessageBox.Show("Kurulum hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _btnInstall.Enabled = true; _btnUninstall.Enabled = File.Exists(DestExe);
            }
        }

        void DoUninstall() {
            if (MessageBox.Show("VGN X68 Hub bilgisayardan tamamen kaldırılsın mı?", "Kaldırma Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            _busy = true; _btnInstall.Enabled = false; _btnUninstall.Enabled = false; ControlBox = false;
            try {
                SetProgress(30, "Süreçler ve görev kaldırılıyor..."); KillRunning(); RunCmd("schtasks.exe", "/Delete /TN \"" + TaskName + "\" /F");
                SetProgress(70, "Dosyalar temizleniyor...");
                foreach (string lnk in new[] {
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "VGN X68 Hub.lnk"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory), "VGN X68 Hub.lnk"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu), "Programs", "VGN X68 Hub.lnk")
                }) { try { if (File.Exists(lnk)) File.Delete(lnk); } catch { } }
                try { if (File.Exists(DestExe)) File.Delete(DestExe); } catch { }
                try { Registry.LocalMachine.DeleteSubKeyTree(UninstallKey, false); } catch { }
                try { SHChangeNotify(SHCNE_ASSOCCHANGED, 0, IntPtr.Zero, IntPtr.Zero); } catch { }
                SetProgress(100, "Kaldırıldı!");
                MessageBox.Show("VGN X68 Hub başarıyla kaldırıldı.", "Kaldırıldı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Process.Start(new ProcessStartInfo("cmd.exe", "/c ping 127.0.0.1 -n 4 >nul & del /f /q \"" + DestSetup + "\" & rmdir /q \"" + InstallDir + "\"") { WorkingDirectory = Path.GetTempPath(), UseShellExecute = false, CreateNoWindow = true });
                _busy = false; Close();
            } catch (Exception ex) {
                _busy = false; ControlBox = true; MessageBox.Show("Kaldırma hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _btnInstall.Enabled = true; _btnUninstall.Enabled = true;
            }
        }
    }
}
