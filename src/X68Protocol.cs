using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace VgnX68Hub {
    // ==================== VGN X68 HID PROTOCOL (v13/v12 RLE16 TURBO + BATTERY 0x1A + LIVE PER-KEY 0x12/0x0B + PARAMS64) ====================
    public struct EncodedLivePacket {
        public ushort DstOffset;
        public byte PayloadLen;
        public bool IsRle16;
        public byte[] Payload;
    }

    public struct StreamStats {
        public bool UsedRle16;
        public int PacketsSent;
        public int BytesSent;
        public int SavedPct;
        public double Fps;
    }

    public static class X68Hid {
        [DllImport("hid.dll")] static extern void HidD_GetHidGuid(out Guid g);
        [DllImport("setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)] static extern IntPtr SetupDiGetClassDevs(ref Guid g, IntPtr e, IntPtr h, uint f);
        [DllImport("setupapi.dll", SetLastError = true)] static extern bool SetupDiEnumDeviceInterfaces(IntPtr s, IntPtr d, ref Guid g, uint i, ref SP_DEVINFO iface);
        [DllImport("setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)] static extern bool SetupDiGetDeviceInterfaceDetail(IntPtr s, ref SP_DEVINFO iface, IntPtr det, uint sz, out uint req, IntPtr d);
        [DllImport("setupapi.dll")] static extern bool SetupDiDestroyDeviceInfoList(IntPtr s);
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)] static extern SafeFileHandle CreateFile(string fn, uint acc, uint sh, IntPtr sa, uint cr, uint fl, IntPtr t);
        [DllImport("kernel32.dll", SetLastError = true)] static extern bool CancelIoEx(SafeFileHandle h, IntPtr lpOverlapped);
        [DllImport("hid.dll")] static extern bool HidD_GetPreparsedData(SafeFileHandle h, out IntPtr ppd);
        [DllImport("hid.dll")] static extern bool HidD_FreePreparsedData(IntPtr ppd);
        [DllImport("hid.dll")] static extern int HidP_GetCaps(IntPtr ppd, out HIDP_CAPS caps);

        [StructLayout(LayoutKind.Sequential)] struct SP_DEVINFO { public uint cbSize; public Guid ClassGuid; public uint Flags; public IntPtr Reserved; }
        [StructLayout(LayoutKind.Sequential)] struct HIDP_CAPS {
            public ushort Usage, UsagePage, InLen, OutLen, FeatLen;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 17)] public ushort[] Reserved;
            public ushort a, b, c, d, e, f, g, h, i, j;
        }

        const uint GENERIC_RW = 0xC0000000u, FILE_SHARE_RW = 3u, OPEN_EXISTING = 3u, FILE_FLAG_OVERLAPPED = 0x40000000u;

        static readonly object _lock = new object();
        static SafeFileHandle _handle;
        static FileStream _stream;
        public static volatile bool IsWireless24G = false;
        public static volatile bool IsConnected = false;
        public static volatile bool OtaPaused = false;
        public static volatile int KbBatteryPct = -1;
        public static volatile int KbChargeState = 0; // 0=discharging, 1=charging, 2=full
        static int _consecutiveAckFails = 0;
        static volatile bool _wirelessSleeping = false;
        static DateTime _lastWakeProbeUtc = DateTime.MinValue;
        static DateTime _lastHeartbeatUtc = DateTime.MinValue;
        static DateTime _lastUsbUpgradeCheckUtc = DateTime.MinValue;

        public static string GetConnLabel() {
            if (!IsConnected) return _wirelessSleeping ? Loc.T("conn_sleep") : Loc.T("conn_wait");
            string b = KbBatteryPct >= 0 ? string.Format(" ({0}%{1})", KbBatteryPct, KbChargeState == 1 ? "⚡" : "") : "";
            return (IsWireless24G ? Loc.T("conn_24g") : Loc.T("conn_usb")) + b;
        }

        static List<string> EnumerateX68Paths() {
            var usbPaths = new List<string>();
            var w24Paths = new List<string>();
            Guid g; HidD_GetHidGuid(out g);
            IntPtr set = SetupDiGetClassDevs(ref g, IntPtr.Zero, IntPtr.Zero, 0x12);
            if (set == new IntPtr(-1)) return usbPaths;
            try {
                var ifd = new SP_DEVINFO { cbSize = (uint)Marshal.SizeOf(typeof(SP_DEVINFO)) };
                for (uint i = 0; SetupDiEnumDeviceInterfaces(set, IntPtr.Zero, ref g, i, ref ifd); i++) {
                    uint req; SetupDiGetDeviceInterfaceDetail(set, ref ifd, IntPtr.Zero, 0, out req, IntPtr.Zero);
                    IntPtr buf = Marshal.AllocHGlobal((int)req);
                    try {
                        Marshal.WriteInt32(buf, IntPtr.Size == 8 ? 8 : 6);
                        if (SetupDiGetDeviceInterfaceDetail(set, ref ifd, buf, req, out req, IntPtr.Zero)) {
                            string path = Marshal.PtrToStringAuto(IntPtr.Add(buf, 4));
                            if (path.IndexOf("vid_320f", StringComparison.OrdinalIgnoreCase) < 0) continue;
                            bool match = false;
                            using (var hi = CreateFile(path, 0, FILE_SHARE_RW, IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero)) {
                                if (hi.IsInvalid) continue;
                                IntPtr ppd;
                                if (HidD_GetPreparsedData(hi, out ppd)) {
                                    HIDP_CAPS c;
                                    if (HidP_GetCaps(ppd, out c) >= 0 && c.UsagePage == 0xFF1C && c.Usage == 0x0092 && c.OutLen == 64) match = true;
                                    HidD_FreePreparsedData(ppd);
                                }
                            }
                            if (!match) continue;
                            if (path.IndexOf("pid_5055", StringComparison.OrdinalIgnoreCase) >= 0) usbPaths.Add(path);
                            else w24Paths.Add(path);
                        }
                    } finally { Marshal.FreeHGlobal(buf); }
                }
            } finally { SetupDiDestroyDeviceInfoList(set); }
            usbPaths.AddRange(w24Paths); // ALWAYS prioritize USB Wired (PID 5055) over 2.4GHz dongle (PID 5088)!
            return usbPaths;
        }

        static bool ConnectLocked() {
            if (OtaPaused) return false;
            CloseLocked();
            var paths = EnumerateX68Paths();
            foreach (string path in paths) {
                var h = CreateFile(path, GENERIC_RW, FILE_SHARE_RW, IntPtr.Zero, OPEN_EXISTING, FILE_FLAG_OVERLAPPED, IntPtr.Zero);
                if (!h.IsInvalid) {
                    _handle = h;
                    _stream = new FileStream(h, FileAccess.ReadWrite, 64, true);
                    IsWireless24G = path.IndexOf("pid_5088", StringComparison.OrdinalIgnoreCase) >= 0;
                    _consecutiveAckFails = 0;
                    _wirelessSleeping = false;
                    IsConnected = true;
                    return true;
                }
                h.Dispose();
            }
            IsConnected = false;
            return false;
        }

        static void DrainStaleInputLocked() {
            byte[] trash = new byte[64];
            for (int i = 0; i < 6; i++) {
                if (!ReadPacketTimeout(trash, 12)) break;
            }
        }

        static void CloseLocked() {
            IsConnected = false;
            KbBatteryPct = -1;
            KbChargeState = 0;
            _consecutiveAckFails = 0;
            _wirelessSleeping = false;
            if (_handle != null && !_handle.IsInvalid && !_handle.IsClosed) { try { CancelIoEx(_handle, IntPtr.Zero); } catch { } }
            if (_stream != null) { try { _stream.Dispose(); } catch { } _stream = null; }
            if (_handle != null) { try { _handle.Dispose(); } catch { } _handle = null; }
        }
        public static void Close() { lock (_lock) { CloseLocked(); } }
        public static bool EnsureConnected() { if (OtaPaused) return false; lock (_lock) { return _stream != null || ConnectLocked(); } }
        public static void ExitPerKeyLiveRam() {
            if (OtaPaused) return;
            lock (_lock) {
                if (OtaPaused || _stream == null) return;
                byte[] pkt = new byte[64];
                pkt[0] = 0x04; pkt[3] = 0x13;
                WritePacketTimeout(pkt, 250);
            }
        }

        static bool WritePacketTimeout(byte[] pkt, int timeoutMs) {
            if (_stream == null || _handle == null || _handle.IsInvalid) return false;
            try {
                var ar = _stream.BeginWrite(pkt, 0, 64, null, null);
                if (!ar.AsyncWaitHandle.WaitOne(timeoutMs)) {
                    try { CancelIoEx(_handle, IntPtr.Zero); } catch { }
                    try { _stream.EndWrite(ar); } catch { }
                    return false;
                }
                _stream.EndWrite(ar);
                return true;
            } catch { return false; }
        }

        static bool ReadPacketTimeout(byte[] resp, int timeoutMs) {
            if (_stream == null || _handle == null || _handle.IsInvalid) return false;
            try {
                var ar = _stream.BeginRead(resp, 0, 64, null, null);
                if (!ar.AsyncWaitHandle.WaitOne(timeoutMs)) {
                    try { CancelIoEx(_handle, IntPtr.Zero); } catch { }
                    try { _stream.EndRead(ar); } catch { }
                    return false;
                }
                return _stream.EndRead(ar) == 64;
            } catch { return false; }
        }

        static bool ReadExpectedResponse(byte[] resp, byte expectedCmd, int expectedOff, int timeoutMs) {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            for (int tries = 0; tries < 40; tries++) {
                int remaining = timeoutMs - (int)sw.ElapsedMilliseconds;
                if (remaining <= 0) return false;
                if (!ReadPacketTimeout(resp, Math.Max(40, remaining))) return false;
                if (resp[0] == 0x04 && resp[3] == expectedCmd && (expectedOff < 0 || resp[5] == (byte)expectedOff)) return true;
            }
            return false;
        }

        // Real Hardware Keyboard Battery Read (cmd 0x1A — verified over BOTH USB & 2.4GHz!)
        public static bool ReadKeyboardBattery(out int pct, out int chargeState) {
            pct = -1; chargeState = 0;
            if (OtaPaused || (IsWireless24G && _wirelessSleeping)) return false;
            lock (_lock) {
                if (OtaPaused || (IsWireless24G && _wirelessSleeping)) return false;
                if (_stream == null && !ConnectLocked()) return false;
                byte[] req = new byte[64], resp = new byte[64];
                req[0] = 0x04; req[3] = 0x1A;
                if (!WritePacketTimeout(req, 400)) { CloseLocked(); return false; }
                if (!ReadExpectedResponse(resp, 0x1A, -1, 500)) return false;
                pct = Math.Max(0, Math.Min(100, (int)resp[8]));
                chargeState = resp[9];
                KbBatteryPct = pct; KbChargeState = chargeState;
                return true;
            }
        }

        // Real Per-Key RGB (70-LED Matrix: cmd 0x12 RAM live preview [0 flash wear!] & cmd 0x0B persistent save!)
        public static byte[] BuildPerKeyBuffer384(uint[] keyColors68) {
            byte[] buf = new byte[384];
            if (keyColors68 == null) return buf;
            for (int i = 0; i < Math.Min(68, keyColors68.Length); i++) {
                int matIdx = VgnX68Layout.Keys[i].LedIdx;
                int off = matIdx * 3;
                if (off + 2 < 384) {
                    uint rgb = keyColors68[i];
                    buf[off + 0] = (byte)((rgb >> 16) & 0xFF);
                    buf[off + 1] = (byte)((rgb >> 8) & 0xFF);
                    buf[off + 2] = (byte)(rgb & 0xFF);
                }
            }
            return buf;
        }

        public static bool StreamPerKeyRgbLiveRam(uint[] keyColors68) {
            if (OtaPaused || keyColors68 == null) return false;
            byte[] buf = BuildPerKeyBuffer384(keyColors68);
            lock (_lock) {
                if (OtaPaused) return false;
                if (_stream == null && !ConnectLocked()) return false;
                byte[] pkt = new byte[64];
                for (int off = 0; off < 384; off += 56) {
                    int len = Math.Min(56, 384 - off);
                    Array.Clear(pkt, 0, 64);
                    pkt[0] = 0x04; pkt[3] = 0x12; pkt[4] = (byte)len;
                    pkt[5] = (byte)(off & 0xFF); pkt[6] = (byte)((off >> 8) & 0xFF);
                    Buffer.BlockCopy(buf, off, pkt, 8, len);
                    if (!WritePacketTimeout(pkt, 250)) { CloseLocked(); return false; }
                    if (IsWireless24G) Thread.Sleep(2);
                }
                // Drain any pending cmd 0x12 ACK packets so TFT & Params64 never stall or lag!
                byte[] trash = new byte[64];
                for (int d = 0; d < 2; d++) if (!ReadPacketTimeout(trash, 4)) break;
                return true;
            }
        }

        public static bool SavePerKeyRgbMode19(uint[] keyColors68) {
            if (OtaPaused || keyColors68 == null) return false;
            byte[] buf = BuildPerKeyBuffer384(keyColors68);
            lock (_lock) {
                if (OtaPaused) return false;
                if (_stream == null && !ConnectLocked()) return false;
                byte[] pkt = new byte[64], ack = new byte[64];
                // Stop live RAM override first (cmd 0x13)
                pkt[0] = 0x04; pkt[3] = 0x13;
                WritePacketTimeout(pkt, 300);
                // Persist 384B Mode 19 map via cmd 0x0B (starts at offset 0!)
                for (int off = 0; off < 384; off += 56) {
                    int len = Math.Min(56, 384 - off);
                    Array.Clear(pkt, 0, 64);
                    pkt[0] = 0x04; pkt[3] = 0x0B; pkt[4] = (byte)len;
                    pkt[5] = (byte)(off & 0xFF); pkt[6] = (byte)((off >> 8) & 0xFF);
                    Buffer.BlockCopy(buf, off, pkt, 8, len);
                    if (!WritePacketTimeout(pkt, 500)) { CloseLocked(); return false; }
                    if (!ReadExpectedResponse(ack, 0x0B, -1, 600)) { CloseLocked(); return false; }
                }
            }
            // Activate Mode 19 in Params64[1]
            byte[] p = ReadParams64();
            if (p == null) return false;
            p[1] = 19; p[33] = 0;
            return WriteParams64(p);
        }

        // Hybrid Differential RLE16/Raw Encoder (exact v12/v13 firmware match!)
        public static List<EncodedLivePacket> EncodeFramePackets(byte[] rgb565, byte[] prevRgb565, bool forceFull, bool allowRle16, out int dirtyBytes) {
            var pkts = new List<EncodedLivePacket>(256);
            dirtyBytes = 0;
            bool full = forceFull || prevRgb565 == null || prevRgb565.Length != 30720;

            if (!allowRle16) {
                for (int off = 0; off < 30720; off += 56) {
                    int len = Math.Min(56, 30720 - off);
                    bool changed = full;
                    if (!changed) for (int i = 0; i < len; i++) if (rgb565[off + i] != prevRgb565[off + i]) { changed = true; break; }
                    if (!changed) continue;
                    dirtyBytes += len;
                    byte[] pay = new byte[len]; Buffer.BlockCopy(rgb565, off, pay, 0, len);
                    pkts.Add(new EncodedLivePacket { DstOffset = (ushort)off, PayloadLen = (byte)len, IsRle16 = false, Payload = pay });
                }
                return pkts;
            }

            var spans = new List<Tuple<int, int>>(64);
            if (full) spans.Add(Tuple.Create(0, 30720));
            else {
                int sStart = -1, sEnd = -1;
                for (int p = 0; p < 30720; p += 2) {
                    if (rgb565[p] != prevRgb565[p] || rgb565[p + 1] != prevRgb565[p + 1]) {
                        if (sStart < 0) { sStart = p; sEnd = p + 2; }
                        else if (p - sEnd <= 8) sEnd = p + 2;
                        else { spans.Add(Tuple.Create(sStart, sEnd)); sStart = p; sEnd = p + 2; }
                    }
                }
                if (sStart >= 0) spans.Add(Tuple.Create(sStart, sEnd));
            }

            byte[] rleBuf = new byte[56];
            foreach (var sp in spans) {
                int cur = sp.Item1, end = sp.Item2;
                dirtyBytes += (end - cur);
                while (cur < end) {
                    int rleOutLen, rleFbAdv;
                    TryEncodeRle16Chunk(rgb565, cur, end, rleBuf, out rleOutLen, out rleFbAdv);
                    int rawAdv = Math.Min(56, end - cur);
                    if (rleOutLen > 0 && rleFbAdv > rawAdv) {
                        byte[] pay = new byte[rleOutLen]; Buffer.BlockCopy(rleBuf, 0, pay, 0, rleOutLen);
                        pkts.Add(new EncodedLivePacket { DstOffset = (ushort)cur, PayloadLen = (byte)rleOutLen, IsRle16 = true, Payload = pay });
                        cur += rleFbAdv;
                    } else {
                        byte[] pay = new byte[rawAdv]; Buffer.BlockCopy(rgb565, cur, pay, 0, rawAdv);
                        pkts.Add(new EncodedLivePacket { DstOffset = (ushort)cur, PayloadLen = (byte)rawAdv, IsRle16 = false, Payload = pay });
                        cur += rawAdv;
                    }
                }
            }
            return pkts;
        }

        static void TryEncodeRle16Chunk(byte[] fb, int startOff, int endOff, byte[] outBuf, out int outLen, out int fbAdvance) {
            outLen = 0; int i = startOff;
            while (i + 2 <= endOff) {
                byte hi = fb[i], lo = fb[i + 1];
                int run = 1;
                while (i + (run + 1) * 2 <= endOff && run < 129 && fb[i + run * 2] == hi && fb[i + run * 2 + 1] == lo) run++;
                if (run >= 2) {
                    if (outLen + 3 > 56) break;
                    outBuf[outLen++] = (byte)(0x80 | (run - 2)); outBuf[outLen++] = hi; outBuf[outLen++] = lo;
                    i += run * 2;
                } else {
                    int maxLitPx = Math.Min(27, (56 - outLen - 1) / 2);
                    if (maxLitPx <= 0) break;
                    int lit = 0;
                    while (lit < maxLitPx && i + (lit + 1) * 2 <= endOff) {
                        if (lit > 0 && i + (lit + 2) * 2 <= endOff && fb[i + lit * 2] == fb[i + (lit + 1) * 2] && fb[i + lit * 2 + 1] == fb[i + (lit + 1) * 2 + 1]) break;
                        lit++;
                    }
                    if (lit <= 0) break;
                    outBuf[outLen++] = (byte)(lit - 1);
                    Buffer.BlockCopy(fb, i, outBuf, outLen, lit * 2);
                    outLen += lit * 2; i += lit * 2;
                }
            }
            fbAdvance = i - startOff;
        }

        public static bool SendLiveFrame(byte[] rgb565, ref byte[] prevRgb565, bool forceFull, bool allowRle16, out StreamStats stats) {
            stats = new StreamStats { UsedRle16 = allowRle16 };
            if (OtaPaused || rgb565 == null || rgb565.Length != 30720) return false;
            lock (_lock) {
                if (OtaPaused) return false;

                // If currently on 2.4GHz, check every 2.5s if user plugged in USB-C wired cable (PID 5055)!
                if (_stream != null && IsWireless24G && (DateTime.UtcNow - _lastUsbUpgradeCheckUtc).TotalSeconds >= 2.5) {
                    _lastUsbUpgradeCheckUtc = DateTime.UtcNow;
                    var paths = EnumerateX68Paths();
                    if (paths.Count > 0 && paths[0].IndexOf("pid_5055", StringComparison.OrdinalIgnoreCase) >= 0) {
                        CloseLocked();
                        prevRgb565 = null;
                        forceFull = true;
                    }
                }

                bool justOpened = false;
                if (_stream == null) {
                    if (!ConnectLocked()) { prevRgb565 = null; return false; }
                    justOpened = true;
                    prevRgb565 = null;
                    forceFull = true;
                }

                // 2.4GHz sleep / power-off recovery: probe gently with 1 ACK packet every 450ms instead of flooding TX queue!
                if (IsWireless24G && _wirelessSleeping) {
                    prevRgb565 = null;
                    if ((DateTime.UtcNow - _lastWakeProbeUtc).TotalMilliseconds < 450) return false;
                    _lastWakeProbeUtc = DateTime.UtcNow;
                    byte[] probe = new byte[64], pAck = new byte[64];
                    probe[0] = 0x04; probe[1] = 0x4C; probe[2] = 0x43; probe[3] = 0x81; probe[4] = 0; probe[7] = 0x04;
                    if (!WritePacketTimeout(probe, 250)) { CloseLocked(); return false; }
                    if (!ReadExpectedResponse(pAck, 0x81, -1, 180)) return false;
                    // Keyboard just woke up on 2.4GHz! Wait for cold-boot LCD init & drain stale packets!
                    _wirelessSleeping = false;
                    _consecutiveAckFails = 0;
                    IsConnected = true;
                    Thread.Sleep(550);
                    DrainStaleInputLocked();
                    forceFull = true;
                } else if (justOpened) {
                    // Fresh USB/2.4G handle: allow Telink cold-boot LCD init to finish so first full frame never collides with splash!
                    Thread.Sleep(IsWireless24G ? 350 : 600);
                    DrainStaleInputLocked();
                }

                int dirtyBytes;
                var packets = EncodeFramePackets(rgb565, prevRgb565, forceFull, allowRle16, out dirtyBytes);
                byte[] pkt = new byte[64], ack = new byte[64];
                if (packets.Count == 0) {
                    // Request real ACK heartbeat every 1.8s so power-off on 2.4GHz or stalled USB is detected IMMEDIATELY!
                    bool hbAck = (DateTime.UtcNow - _lastHeartbeatUtc).TotalMilliseconds >= 1800;
                    pkt[0] = 0x04; pkt[1] = 0x4C; pkt[2] = 0x43; pkt[3] = 0x81; pkt[4] = 0; pkt[7] = hbAck ? (byte)0x04 : (byte)0x00;
                    if (!WritePacketTimeout(pkt, 300)) { CloseLocked(); prevRgb565 = null; return false; }
                    if (hbAck) {
                        _lastHeartbeatUtc = DateTime.UtcNow;
                        if (!ReadExpectedResponse(ack, 0x81, -1, IsWireless24G ? 220 : 180)) {
                            prevRgb565 = null;
                            if (++_consecutiveAckFails >= 2) {
                                if (IsWireless24G) { _wirelessSleeping = true; IsConnected = false; KbBatteryPct = -1; }
                                else CloseLocked();
                            }
                            return false;
                        }
                        _consecutiveAckFails = 0;
                    }
                    stats.PacketsSent = 1; stats.BytesSent = 64; stats.SavedPct = 99;
                    return true;
                }
                bool wireless = IsWireless24G, ackLost = false, anyRle = false;
                for (int idx = 0; idx < packets.Count; idx++) {
                    if (OtaPaused) return false;
                    var ep = packets[idx]; if (ep.IsRle16) anyRle = true;
                    bool isLast = (idx == packets.Count - 1), wantAck = isLast || (wireless && ((idx + 1) % 6 == 0));
                    byte flags = (byte)((isLast ? 0x01 : 0x00) | (wantAck ? 0x04 : 0x00) | (ep.IsRle16 ? 0x08 : 0x00));
                    pkt[0] = 0x04; pkt[1] = 0x4C; pkt[2] = 0x43; pkt[3] = 0x81; pkt[4] = ep.PayloadLen;
                    pkt[5] = (byte)(ep.DstOffset & 0xFF); pkt[6] = (byte)((ep.DstOffset >> 8) & 0xFF); pkt[7] = flags;
                    Buffer.BlockCopy(ep.Payload, 0, pkt, 8, ep.PayloadLen);
                    if (ep.PayloadLen < 56) Array.Clear(pkt, 8 + ep.PayloadLen, 56 - ep.PayloadLen);
                    if (!WritePacketTimeout(pkt, 350)) { CloseLocked(); prevRgb565 = null; return false; }
                    if (wantAck) {
                        if (!ReadExpectedResponse(ack, 0x81, -1, wireless ? 250 : 220)) {
                            ackLost = true; break;
                        }
                    } else if (wireless) Thread.Sleep(2);
                }
                // Treat ACK failure as fatal on BOTH USB & 2.4GHz — NEVER cache an unacknowledged frame into prevRgb565!
                if (ackLost) {
                    prevRgb565 = null;
                    if (++_consecutiveAckFails >= 2) {
                        if (wireless) { _wirelessSleeping = true; IsConnected = false; KbBatteryPct = -1; }
                        else CloseLocked();
                    }
                    return false;
                }
                _consecutiveAckFails = 0;
                _lastHeartbeatUtc = DateTime.UtcNow;
                IsConnected = true;
                if (prevRgb565 == null || prevRgb565.Length != 30720) prevRgb565 = new byte[30720];
                Buffer.BlockCopy(rgb565, 0, prevRgb565, 0, 30720);
                stats.UsedRle16 = anyRle; stats.PacketsSent = packets.Count; stats.BytesSent = packets.Count * 64;
                int rawPkts = Math.Max(1, (dirtyBytes + 55) / 56);
                stats.SavedPct = allowRle16 ? Math.Max(0, Math.Min(99, (int)Math.Round(100.0 * (rawPkts - packets.Count) / rawPkts))) : 0;
                Thread.Sleep(wireless ? 20 : 12);
                return true;
            }
        }

        public static void ExitLiveCanvas() {
            if (OtaPaused) return;
            lock (_lock) {
                if (OtaPaused || _stream == null) return;
                byte[] pkt = new byte[64], ack = new byte[64];
                pkt[0] = 0x04; pkt[1] = 0x4C; pkt[2] = 0x43; pkt[3] = 0x81; pkt[7] = 0x06;
                if (WritePacketTimeout(pkt, 300)) ReadExpectedResponse(ack, 0x81, -1, 200);
            }
        }

        public static bool SendLegacyTelemetry(int cpuT, int cpuU, int gpuT, int gpuU) {
            if (OtaPaused) return false;
            lock (_lock) {
                if (OtaPaused) return false;
                if (_stream == null && !ConnectLocked()) return false;
                byte[] pkt = new byte[64];
                pkt[0] = 0x04; pkt[1] = 0x54; pkt[2] = 0x4D; pkt[3] = 0x80; pkt[4] = 0x04;
                pkt[8] = (byte)Math.Max(0, Math.Min(99, cpuT)); pkt[9] = (byte)Math.Max(0, Math.Min(99, cpuU));
                pkt[10] = (byte)Math.Max(0, Math.Min(99, gpuT)); pkt[11] = (byte)Math.Max(0, Math.Min(99, gpuU));
                if (!WritePacketTimeout(pkt, 300)) { CloseLocked(); return false; }
                return true;
            }
        }

        public static byte[] ReadParams64() {
            if (OtaPaused) return null;
            lock (_lock) {
                // Avoid tearing down a sleeping 2.4GHz handle during passive UI/background queries
                if (OtaPaused || (IsWireless24G && _wirelessSleeping)) return null;
                if (_stream == null && !ConnectLocked()) return null;
                DrainStaleInputLocked();
                byte[] res = new byte[64];
                for (int off = 0; off < 64; off += 32) {
                    byte[] req = new byte[64], resp = new byte[64];
                    req[0] = 0x04; req[3] = 0x05; req[4] = 32; req[5] = (byte)off;
                    if (!WritePacketTimeout(req, 500) || !ReadExpectedResponse(resp, 0x05, off, 600)) { CloseLocked(); return null; }
                    Buffer.BlockCopy(resp, 8, res, off, 32);
                }
                return res;
            }
        }

        public static bool WriteParams64(byte[] data64) {
            if (OtaPaused || data64 == null || data64.Length != 64) return false;
            lock (_lock) {
                if (OtaPaused) return false;
                if (_stream == null && !ConnectLocked()) return false;
                int[] offs = { 0, 56 }, lens = { 56, 8 };
                for (int i = 0; i < 2; i++) {
                    byte[] pkt = new byte[64], ack = new byte[64];
                    pkt[0] = 0x04; pkt[3] = 0x06; pkt[4] = (byte)lens[i]; pkt[5] = (byte)offs[i];
                    Buffer.BlockCopy(data64, offs[i], pkt, 8, lens[i]);
                    if (!WritePacketTimeout(pkt, 500) || !ReadExpectedResponse(ack, 0x06, offs[i], 600)) { CloseLocked(); return false; }
                }
                return true;
            }
        }

        static byte ToBcd(int v) { return (byte)(((v / 10) << 4) | (v % 10)); }

        // FIXED PCF8563 SyncClock: weekday 0..6 (0=Sun!), clear Params64[41]=0, keep Page 0 (Params64[33]=0)!
        public static bool SyncClock() {
            if (OtaPaused) return false;
            byte[] p = ReadParams64();
            if (p == null) return false;
            DateTime now = DateTime.Now;
            p[33] = 0;
            p[35] = ToBcd(now.Second);
            p[36] = ToBcd(now.Minute);
            p[37] = ToBcd(now.Hour);
            p[38] = (byte)now.DayOfWeek; // PCF8563 exact 0..6!
            p[39] = ToBcd(now.Day);
            p[40] = ToBcd(now.Month);
            p[41] = 0;
            return WriteParams64(p);
        }

        public static bool SetWinLock(bool locked) {
            byte[] p = ReadParams64();
            if (p == null) return false;
            p[21] = (byte)(locked ? 0xFF : 0x00);
            return WriteParams64(p);
        }
    }

    // ==================== TELINK SAFE USB OTA FLASHER (v13 + v12 + v11 + STOK) ====================
    public static class X68Ota {
        [DllImport("hid.dll")] static extern void HidD_GetHidGuid(out Guid g);
        [DllImport("setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)] static extern IntPtr SetupDiGetClassDevs(ref Guid g, IntPtr e, IntPtr h, uint f);
        [DllImport("setupapi.dll", SetLastError = true)] static extern bool SetupDiEnumDeviceInterfaces(IntPtr s, IntPtr d, ref Guid g, uint i, ref SP_DEVINFO iface);
        [DllImport("setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)] static extern bool SetupDiGetDeviceInterfaceDetail(IntPtr s, ref SP_DEVINFO iface, IntPtr det, uint sz, out uint req, IntPtr d);
        [DllImport("setupapi.dll")] static extern bool SetupDiDestroyDeviceInfoList(IntPtr s);
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)] static extern SafeFileHandle CreateFile(string fn, uint acc, uint sh, IntPtr sa, uint cr, uint fl, IntPtr t);
        [DllImport("kernel32.dll", SetLastError = true)] static extern bool CancelIoEx(SafeFileHandle h, IntPtr lpOverlapped);
        [DllImport("hid.dll")] static extern bool HidD_GetPreparsedData(SafeFileHandle h, out IntPtr ppd);
        [DllImport("hid.dll")] static extern bool HidD_FreePreparsedData(IntPtr ppd);
        [DllImport("hid.dll")] static extern int HidP_GetCaps(IntPtr ppd, out HIDP_CAPS caps);

        [StructLayout(LayoutKind.Sequential)] struct SP_DEVINFO { public uint cbSize; public Guid ClassGuid; public uint Flags; public IntPtr Reserved; }
        [StructLayout(LayoutKind.Sequential)] struct HIDP_CAPS {
            public ushort Usage, UsagePage, InLen, OutLen, FeatLen;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 17)] public ushort[] Reserved;
            public ushort a, b, c, d, e, f, g, h, i, j;
        }

        public const uint CRC_V13      = 0xEE1A21CEu;
        public const uint CRC_V12      = 0x4A1F6260u;
        public const uint CRC_V11_REV2 = 0x848E2B3Bu;
        public const uint CRC_V11_REV1 = 0xF7167C31u;
        public const uint CRC_V10      = 0x54A3A993u;
        public const uint CRC_V9       = 0xC62AFC07u;
        public const uint CRC_V8       = 0x2B62A2BEu;
        public const uint CRC_STOCK    = 0x14961BE6u;

        static readonly object _otaLock = new object();
        public static volatile bool IsFlashing = false;
        public static volatile uint LastKnownCrc = 0;

        public static bool SupportsRle16(uint crc) { return crc == CRC_V13 || crc == CRC_V12; }
        public static bool IsV13(uint crc) { return crc == CRC_V13; }
        public static bool IsLegacyTelemetryFw(uint crc) { return crc == CRC_V8 || crc == CRC_V9 || crc == CRC_V10; }

        public static uint TelinkCrc32(byte[] data, int len) {
            uint crc = 0xFFFFFFFFu;
            for (int i = 0; i < len; i++) {
                crc ^= data[i];
                for (int k = 0; k < 8; k++) crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xEDB88320u : (crc >> 1);
            }
            return crc;
        }

        public static ushort TelinkCrc16(byte[] buf, int off, int len) {
            ushort crc = 0xFFFF;
            for (int i = 0; i < len; i++) {
                byte b = buf[off + i];
                for (int bit = 0; bit < 8; bit++) { bool mix = ((crc ^ b) & 1) != 0; crc >>= 1; if (mix) crc ^= 0xA001; b >>= 1; }
            }
            return crc;
        }

        static bool ContainsBytes(byte[] hay, byte[] needle) {
            for (int i = 0; i <= hay.Length - needle.Length; i++) {
                bool ok = true;
                for (int j = 0; j < needle.Length; j++) if (hay[i + j] != needle[j]) { ok = false; break; }
                if (ok) return true;
            }
            return false;
        }

        public static bool ValidateFirmware(byte[] b, out string report) {
            if (b == null || b.Length < 0x40) { report = "Invalid file!"; return false; }
            bool sizeOk = b.Length == 0x39D74;
            uint hdrLen = BitConverter.ToUInt32(b, 0x18), magic = BitConverter.ToUInt32(b, 0x20);
            bool knltOk = magic == 0x544C4E4Bu && hdrLen == (uint)b.Length;
            bool vecOk  = b[0] == 0x25 && b[1] == 0xA0;
            bool vidOk  = ContainsBytes(b, new byte[] { 0x0F, 0x32, 0x55, 0x50 });
            uint calcCrc = TelinkCrc32(b, b.Length - 4), fileCrc = BitConverter.ToUInt32(b, b.Length - 4);
            bool crcOk = calcCrc == fileCrc;
            string sha;
            using (var alg = SHA256.Create()) sha = BitConverter.ToString(alg.ComputeHash(b)).Replace("-", "");
            bool allOk = sizeOk && knltOk && vecOk && vidOk && crcOk;
            report = string.Format(
                "Status  : {0}\r\nSize    : {1} B (0x{1:X}) [{2}]\r\nHeader  : 0x{3:X8} (KNLT) [{4}] | VGN X68 VID/PID: [{5}]\r\nCRC32   : 0x{6:X8} [{7}]\r\nSHA-256 : {8}",
                allOk ? "SAFE — VERIFIED FOR VGN X68" : "INVALID — FLASH BLOCKED!",
                b.Length, sizeOk ? "OK" : "BAD", magic, knltOk ? "OK" : "BAD", (vecOk && vidOk) ? "MATCH" : "MISMATCH",
                fileCrc, crcOk ? "MATCH" : "CORRUPT", sha);
            return allOk;
        }

        public static byte[] LoadEmbedded(string resName) {
            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream(resName)) {
                if (s == null) return null;
                byte[] b = new byte[s.Length]; int rd = 0;
                while (rd < b.Length) { int n = s.Read(b, rd, b.Length - rd); if (n <= 0) break; rd += n; }
                return b;
            }
        }

        static string FindWiredOtaPath() {
            Guid g; HidD_GetHidGuid(out g);
            IntPtr set = SetupDiGetClassDevs(ref g, IntPtr.Zero, IntPtr.Zero, 0x12);
            if (set == new IntPtr(-1)) return null;
            try {
                var ifd = new SP_DEVINFO { cbSize = (uint)Marshal.SizeOf(typeof(SP_DEVINFO)) };
                for (uint i = 0; SetupDiEnumDeviceInterfaces(set, IntPtr.Zero, ref g, i, ref ifd); i++) {
                    uint req; SetupDiGetDeviceInterfaceDetail(set, ref ifd, IntPtr.Zero, 0, out req, IntPtr.Zero);
                    IntPtr buf = Marshal.AllocHGlobal((int)req);
                    try {
                        Marshal.WriteInt32(buf, IntPtr.Size == 8 ? 8 : 6);
                        if (SetupDiGetDeviceInterfaceDetail(set, ref ifd, buf, req, out req, IntPtr.Zero)) {
                            string path = Marshal.PtrToStringAuto(IntPtr.Add(buf, 4));
                            if (path.IndexOf("vid_320f&pid_5055", StringComparison.OrdinalIgnoreCase) < 0) continue;
                            using (var hi = CreateFile(path, 0, 3, IntPtr.Zero, 3, 0, IntPtr.Zero)) {
                                if (hi.IsInvalid) continue;
                                IntPtr ppd;
                                if (HidD_GetPreparsedData(hi, out ppd)) {
                                    HIDP_CAPS c;
                                    bool ok = HidP_GetCaps(ppd, out c) >= 0 && c.UsagePage == 0xFFEF && c.Usage == 0x0000 && c.OutLen == 64 && c.InLen == 64;
                                    HidD_FreePreparsedData(ppd);
                                    if (ok) return path;
                                }
                            }
                        }
                    } finally { Marshal.FreeHGlobal(buf); }
                }
            } finally { SetupDiDestroyDeviceInfoList(set); }
            return null;
        }

        static bool WritePacketTimeout(SafeFileHandle h, FileStream fs, byte[] pkt, int timeoutMs) {
            try {
                var ar = fs.BeginWrite(pkt, 0, 64, null, null);
                if (!ar.AsyncWaitHandle.WaitOne(timeoutMs)) { try { CancelIoEx(h, IntPtr.Zero); } catch { } try { fs.EndWrite(ar); } catch { } return false; }
                fs.EndWrite(ar); return true;
            } catch { return false; }
        }
        static bool ReadPacketTimeout(SafeFileHandle h, FileStream fs, byte[] resp, int timeoutMs) {
            try {
                var ar = fs.BeginRead(resp, 0, 64, null, null);
                if (!ar.AsyncWaitHandle.WaitOne(timeoutMs)) { try { CancelIoEx(h, IntPtr.Zero); } catch { } try { fs.EndRead(ar); } catch { } return false; }
                return fs.EndRead(ar) == 64;
            } catch { return false; }
        }

        public static uint QueryInstalledCrc() {
            if (IsFlashing || !Monitor.TryEnter(_otaLock, 50)) return LastKnownCrc;
            try {
                if (IsFlashing) return LastKnownCrc;
                string path = FindWiredOtaPath();
                if (path == null) return 0;
                using (var h = CreateFile(path, 0xC0000000u, 3, IntPtr.Zero, 3, 0x40000000u, IntPtr.Zero)) {
                    if (h.IsInvalid) return 0;
                    using (var fs = new FileStream(h, FileAccess.ReadWrite, 64, true)) {
                        byte[] pkt = new byte[64], resp = new byte[64];
                        pkt[0] = 0x05; pkt[1] = 0x01;
                        if (!WritePacketTimeout(h, fs, pkt, 1000)) return 0;
                        if (ReadPacketTimeout(h, fs, resp, 1000) && resp[0] == 0x05 && resp[1] == 0x01) {
                            uint crc = BitConverter.ToUInt32(resp, 8);
                            LastKnownCrc = crc;
                            return crc;
                        }
                    }
                }
            } catch { }
            finally { Monitor.Exit(_otaLock); }
            return 0;
        }

        public static bool FlashFirmware(byte[] fw, Action<int, string> onProgress, out string errorMsg) {
            errorMsg = "";
            string valRep;
            if (!ValidateFirmware(fw, out valRep)) { errorMsg = "Firmware validation failed!"; return false; }
            string path = FindWiredOtaPath();
            if (path == null) { errorMsg = "USB wired VGN X68 (PID 5055 / MI_02) not found! Connect via USB-C cable."; return false; }

            lock (_otaLock) {
                if (IsFlashing) { errorMsg = "OTA already in progress!"; return false; }
                IsFlashing = true; X68Hid.OtaPaused = true; X68Hid.Close(); Thread.Sleep(250);
                try {
                    using (var h = CreateFile(path, 0xC0000000u, 3, IntPtr.Zero, 3, 0x40000000u, IntPtr.Zero)) {
                        if (h.IsInvalid) { errorMsg = "Could not open OTA HID interface!"; return false; }
                        using (var fs = new FileStream(h, FileAccess.ReadWrite, 64, true)) {
                            byte[] pkt = new byte[64], ack = new byte[64];
                            onProgress(0, "OTA_START...");
                            pkt[0] = 0x05; pkt[1] = 0x02; pkt[2] = 0x02; pkt[4] = 0x01; pkt[5] = 0xFF;
                            if (!WritePacketTimeout(h, fs, pkt, 2000) || !ReadPacketTimeout(h, fs, ack, 3000) || ack[0] != 0x05) { errorMsg = "OTA_START timeout!"; return false; }
                            if (ack[1] == 0x02 && ack[4] == 0x06 && ack[5] == 0xFF && ack[6] != 0x00) { errorMsg = "OTA_START rejected (" + ack[6] + ")!"; return false; }

                            int totalBlocks = (fw.Length + 15) / 16, blk = 0, lastPct = -1;
                            while (blk < totalBlocks) {
                                int cnt = Math.Min(3, totalBlocks - blk);
                                Array.Clear(pkt, 0, 64);
                                pkt[0] = 0x05; pkt[1] = 0x02; pkt[2] = (byte)(cnt * 20);
                                for (int k = 0; k < cnt; k++) {
                                    ushort idx = (ushort)(blk + k); int p = 4 + k * 20, srcOff = idx * 16;
                                    pkt[p] = (byte)(idx & 0xFF); pkt[p + 1] = (byte)(idx >> 8);
                                    for (int j = 0; j < 16; j++) pkt[p + 2 + j] = (srcOff + j < fw.Length) ? fw[srcOff + j] : (byte)0xFF;
                                    ushort crc16 = TelinkCrc16(pkt, p, 18);
                                    pkt[p + 18] = (byte)(crc16 & 0xFF); pkt[p + 19] = (byte)(crc16 >> 8);
                                }
                                if (!WritePacketTimeout(h, fs, pkt, 2000) || !ReadPacketTimeout(h, fs, ack, 3000) || ack[0] != 0x05) { errorMsg = "Block " + blk + " timeout!"; return false; }
                                if (ack[1] == 0x02 && ack[2] == 0x03 && ack[4] == 0x06 && ack[5] == 0xFF && ack[6] != 0x00) { errorMsg = "OTA error (" + ack[6] + " @blk " + blk + ")!"; return false; }
                                blk += cnt;
                                int pct = (int)(98L * blk / totalBlocks);
                                if (pct != lastPct) { lastPct = pct; onProgress(pct, string.Format("Flashing... {0}% ({1}/{2})", pct, blk, totalBlocks)); }
                            }
                            onProgress(99, "Verifying CRC32 & rebooting...");
                            ushort lastIdx = (ushort)(totalBlocks - 1), invIdx = (ushort)(~lastIdx);
                            Array.Clear(pkt, 0, 64);
                            pkt[0] = 0x05; pkt[1] = 0x02; pkt[2] = 0x06; pkt[4] = 0x02; pkt[5] = 0xFF;
                            pkt[6] = (byte)(lastIdx & 0xFF); pkt[7] = (byte)(lastIdx >> 8); pkt[8] = (byte)(invIdx & 0xFF); pkt[9] = (byte)(invIdx >> 8);
                            if (!WritePacketTimeout(h, fs, pkt, 2000) || !ReadPacketTimeout(h, fs, ack, 5000)) { errorMsg = "OTA_END timeout."; return false; }
                            if (ack[4] == 0x06 && ack[5] == 0xFF && ack[6] == 0x00) {
                                LastKnownCrc = BitConverter.ToUInt32(fw, fw.Length - 4);
                                onProgress(100, "Success! Keyboard rebooted with new firmware.");
                                return true;
                            }
                            errorMsg = "OTA_END rejected (" + ack[6] + ") — old firmware kept safely!";
                            return false;
                        }
                    }
                } catch (Exception ex) { errorMsg = "OTA exception: " + ex.Message; return false; }
                finally { Thread.Sleep(3200); X68Hid.OtaPaused = false; IsFlashing = false; }
            }
        }
    }
}
