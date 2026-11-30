using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Win32;

namespace AgyQuotaTray
{
    internal static class NativeMethods
    {
        [DllImport("user32.dll")]
        internal static extern bool DestroyIcon(IntPtr handle);

        [DllImport("user32.dll")]
        internal static extern bool SetProcessDPIAware();

        [DllImport("kernel32.dll")]
        internal static extern ulong GetTickCount64();

        [DllImport("user32.dll", SetLastError = true)]
        internal static extern bool SetProcessDpiAwarenessContext(IntPtr dpiContext);

        [DllImport("user32.dll")]
        internal static extern IntPtr GetThreadDesktop(uint dwThreadId);

        [DllImport("kernel32.dll")]
        internal static extern uint GetCurrentThreadId();

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        internal static extern bool GetUserObjectInformationW(IntPtr hObj, int nIndex, StringBuilder pvInfo, int nLength, out int lpnLengthNeeded);

        [DllImport("user32.dll")]
        internal static extern bool AllowSetForegroundWindow(int dwProcessId);

        [DllImport("user32.dll")]
        internal static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        internal static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        internal static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        internal static extern IntPtr SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        [StructLayout(LayoutKind.Sequential)]
        internal struct BLENDFUNCTION
        {
            public byte BlendOp;
            public byte BlendFlags;
            public byte SourceConstantAlpha;
            public byte AlphaFormat;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct WIN32_POINT
        {
            public int X;
            public int Y;
            public WIN32_POINT(int x, int y) { X = x; Y = y; }
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct WIN32_SIZE
        {
            public int CX;
            public int CY;
            public WIN32_SIZE(int cx, int cy) { CX = cx; CY = cy; }
        }

        [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
        internal static extern bool UpdateLayeredWindow(
            IntPtr hwnd, IntPtr hdcDst, ref WIN32_POINT pptDst, ref WIN32_SIZE psize,
            IntPtr hdcSrc, ref WIN32_POINT pptSrc, uint crKey, ref BLENDFUNCTION pblend, uint dwFlags);

        [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
        internal static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll", ExactSpelling = true)]
        internal static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        internal static extern IntPtr CreateCompatibleDC(IntPtr hDC);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        internal static extern bool DeleteDC(IntPtr hdc);

        [DllImport("gdi32.dll", ExactSpelling = true)]
        internal static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        internal static extern bool DeleteObject(IntPtr hObject);

        [StructLayout(LayoutKind.Sequential)]
        internal struct MEMORYSTATUSEX
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        internal static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

        [DllImport("kernel32.dll")]
        internal static extern bool GetSystemTimes(out long idleTime, out long kernelTime, out long userTime);

        [DllImport("psapi.dll", SetLastError = true, EntryPoint = "EnumProcesses")]
        internal static extern bool EnumProcesses([Out] int[] lpidProcess, int cb, out int lpcbNeeded);

        [DllImport("kernel32.dll", SetLastError = true)]
        internal static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32.dll")]
        internal static extern bool CloseHandle(IntPtr hObject);

        [DllImport("kernel32.dll", SetLastError = true)]
        internal static extern bool GetProcessTimes(IntPtr hProcess, out long lpCreationTime, out long lpExitTime, out long lpKernelTime, out long lpUserTime);

        [StructLayout(LayoutKind.Sequential)]
        internal struct PROCESS_MEMORY_COUNTERS_EX
        {
            public uint cb;
            public uint PageFaultCount;
            public UIntPtr PeakWorkingSetSize;
            public UIntPtr WorkingSetSize;
            public UIntPtr QuotaPeakPagedPoolUsage;
            public UIntPtr QuotaPagedPoolUsage;
            public UIntPtr QuotaPeakNonPagedPoolUsage;
            public UIntPtr QuotaNonPagedPoolUsage;
            public UIntPtr PagefileUsage;
            public UIntPtr PeakPagefileUsage;
            public UIntPtr PrivateUsage;
        }

        [DllImport("psapi.dll", SetLastError = true)]
        internal static extern bool GetProcessMemoryInfo(IntPtr hProcess, out PROCESS_MEMORY_COUNTERS_EX ppsmemCounters, int cb);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        internal static extern bool QueryFullProcessImageName(IntPtr hProcess, int dwFlags, StringBuilder lpExeName, ref int lpdwSize);

        [DllImport("ntdll.dll")]
        internal static extern int NtQueryInformationProcess(IntPtr ProcessHandle, int ProcessInformationClass, IntPtr ProcessInformation, int ProcessInformationLength, out int ReturnLength);

        [StructLayout(LayoutKind.Sequential)]
        internal struct PROCESS_BASIC_INFORMATION
        {
            public IntPtr Reserved1;
            public IntPtr PebBaseAddress;
            public IntPtr Reserved2_0;
            public IntPtr Reserved2_1;
            public IntPtr UniqueProcessId;
            public IntPtr InheritedFromUniqueProcessId;
        }

        internal const uint PDH_FMT_DOUBLE = 0x00000200;
        internal const uint PDH_MORE_DATA = 0x800007D2;

        [StructLayout(LayoutKind.Sequential)]
        internal struct PDH_FMT_COUNTERVALUE
        {
            public uint CStatus;
            public double doubleValue;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct PDH_FMT_COUNTERVALUE_ITEM
        {
            public IntPtr szName;
            public PDH_FMT_COUNTERVALUE FmtValue;
        }

        [DllImport("pdh.dll", CharSet = CharSet.Unicode)]
        internal static extern uint PdhOpenQueryW(string szDataSource, IntPtr dwUserData, out IntPtr phQuery);

        [DllImport("pdh.dll", CharSet = CharSet.Unicode)]
        internal static extern uint PdhAddEnglishCounterW(IntPtr hQuery, string szFullCounterPath, IntPtr dwUserData, out IntPtr phCounter);

        [DllImport("pdh.dll")]
        internal static extern uint PdhCollectQueryData(IntPtr hQuery);

        [DllImport("pdh.dll", CharSet = CharSet.Unicode)]
        internal static extern uint PdhGetFormattedCounterArrayW(IntPtr hCounter, uint dwFormat, ref uint lpdwBufferSize, out uint lpdwItemCount, IntPtr ItemBuffer);

        [DllImport("pdh.dll")]
        internal static extern uint PdhCloseQuery(IntPtr hQuery);

        internal static string GetCurrentDesktopName()
        {
            try
            {
                IntPtr hDesk = GetThreadDesktop(GetCurrentThreadId());
                if (hDesk != IntPtr.Zero)
                {
                    StringBuilder sb = new StringBuilder(260);
                    int needed;
                    if (GetUserObjectInformationW(hDesk, 2, sb, 512, out needed))
                    {
                        string raw = sb.ToString();
                        if (!string.IsNullOrEmpty(raw))
                        {
                            StringBuilder clean = new StringBuilder();
                            for (int i = 0; i < raw.Length; i++)
                            {
                                char c = raw[i];
                                if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '-' || c == '_')
                                {
                                    clean.Append(c);
                                }
                                else
                                {
                                    clean.Append('_');
                                }
                            }
                            if (clean.Length > 0) return clean.ToString();
                        }
                    }
                }
            }
            catch
            {
            }
            return "Default";
        }

        internal static void EnableDpiAwareness()
        {
            try
            {
                // DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 = -4
                if (SetProcessDpiAwarenessContext(new IntPtr(-4)))
                {
                    return;
                }
            }
            catch
            {
            }
            try
            {
                SetProcessDPIAware();
            }
            catch
            {
            }
        }
    }

    public class AppConfig
    {
        public string AgyPath { get; set; }
        public string ProxyUrl { get; set; }
        public bool DisableTlsMlkem { get; set; }
        public int RefreshIntervalMinutes { get; set; }
        public string IconStyle { get; set; }
        public string PrimaryGroup { get; set; }
        public int WarnPercent { get; set; }
        public int DangerPercent { get; set; }
        public bool AutoStart { get; set; }
        public bool EnableCodex { get; set; }
        public string CodexPath { get; set; }
        public bool EnableClaude { get; set; }
        public string ClaudePath { get; set; }
        public int BlurAmount { get; set; }
        public string BlurMode { get; set; }
        public int ScanlineAmount { get; set; }
        public int VignetteAmount { get; set; }
        public int GrainAmount { get; set; }
        public int WarmthAmount { get; set; }
        public int DesaturateAmount { get; set; }
        public bool ShowFloatingCard { get; set; }
        public int FloatingCardRotateSeconds { get; set; }
        public int FloatingCardX { get; set; }
        public int FloatingCardY { get; set; }
        public bool EnableStm32Serial { get; set; }
        public string Stm32ComPort { get; set; }

        private static string DefaultAgyPath()
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                @"agy\bin\agy.exe");
        }

        private static string DefaultCodexPath()
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                @".codex\.sandbox-bin\codex.exe");
        }

        private static string DefaultClaudePath()
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                @"Microsoft\WinGet\Packages\Anthropic.ClaudeCode_Microsoft.Winget.Source_8wekyb3d8bbwe\claude.exe");
        }

        public AppConfig()
        {
            AgyPath = DefaultAgyPath();
            ProxyUrl = "http://127.0.0.1:10808";
            DisableTlsMlkem = true;
            RefreshIntervalMinutes = 15;
            IconStyle = "HorizontalBars";
            PrimaryGroup = "Gemini Models";
            WarnPercent = 50;
            DangerPercent = 20;
            AutoStart = true;
            EnableCodex = true;
            CodexPath = DefaultCodexPath();
            EnableClaude = true;
            ClaudePath = DefaultClaudePath();
            BlurAmount = 38;
            BlurMode = "CRT";
            ScanlineAmount = 22;
            VignetteAmount = 12;
            GrainAmount = 0;
            WarmthAmount = 0;
            DesaturateAmount = 8;
            ShowFloatingCard = true;
            FloatingCardRotateSeconds = 10;
            FloatingCardX = -1;
            FloatingCardY = -1;
            EnableStm32Serial = true;
            Stm32ComPort = "";
        }

        public AppConfig Clone()
        {
            AppConfig c = new AppConfig();
            c.AgyPath = this.AgyPath;
            c.ProxyUrl = this.ProxyUrl;
            c.DisableTlsMlkem = this.DisableTlsMlkem;
            c.RefreshIntervalMinutes = this.RefreshIntervalMinutes;
            c.IconStyle = this.IconStyle;
            c.PrimaryGroup = this.PrimaryGroup;
            c.WarnPercent = this.WarnPercent;
            c.DangerPercent = this.DangerPercent;
            c.AutoStart = this.AutoStart;
            c.EnableCodex = this.EnableCodex;
            c.CodexPath = this.CodexPath;
            c.EnableClaude = this.EnableClaude;
            c.ClaudePath = this.ClaudePath;
            c.BlurAmount = this.BlurAmount;
            c.BlurMode = this.BlurMode;
            c.ScanlineAmount = this.ScanlineAmount;
            c.VignetteAmount = this.VignetteAmount;
            c.GrainAmount = this.GrainAmount;
            c.WarmthAmount = this.WarmthAmount;
            c.DesaturateAmount = this.DesaturateAmount;
            c.ShowFloatingCard = this.ShowFloatingCard;
            c.FloatingCardRotateSeconds = this.FloatingCardRotateSeconds;
            c.FloatingCardX = this.FloatingCardX;
            c.FloatingCardY = this.FloatingCardY;
            c.EnableStm32Serial = this.EnableStm32Serial;
            c.Stm32ComPort = this.Stm32ComPort;
            return c;
        }

        public void Normalize()
        {
            if (string.IsNullOrEmpty(AgyPath))
            {
                AgyPath = DefaultAgyPath();
            }
            if (string.IsNullOrEmpty(CodexPath))
            {
                CodexPath = DefaultCodexPath();
            }
            if (string.IsNullOrEmpty(ClaudePath))
            {
                ClaudePath = DefaultClaudePath();
            }
            if (ProxyUrl == null)
            {
                ProxyUrl = "http://127.0.0.1:10808";
            }
            ProxyUrl = ProxyUrl.Trim();
            if (RefreshIntervalMinutes < 0) RefreshIntervalMinutes = 0;
            if (RefreshIntervalMinutes > 1440) RefreshIntervalMinutes = 1440;
            if (IconStyle != "HorizontalBars" && IconStyle != "VerticalBars" && IconStyle != "DualNumbers")
            {
                IconStyle = "HorizontalBars";
            }
            if (PrimaryGroup != "Gemini Models" && PrimaryGroup != "Claude and GPT models" && PrimaryGroup != "Codex (GPT)" && PrimaryGroup != "Claude Code")
            {
                PrimaryGroup = "Gemini Models";
            }
            if (WarnPercent < 1) WarnPercent = 1;
            if (WarnPercent > 99) WarnPercent = 99;
            if (DangerPercent < 0) DangerPercent = 0;
            if (DangerPercent >= WarnPercent) DangerPercent = Math.Max(0, WarnPercent - 1);
            if (BlurAmount < 0) BlurAmount = 0;
            if (BlurAmount > 100) BlurAmount = 100;
            if (BlurMode != "CRT" && BlurMode != "Pixel") BlurMode = "CRT";
            if (ScanlineAmount < 0) ScanlineAmount = 0;
            if (ScanlineAmount > 100) ScanlineAmount = 100;
            if (VignetteAmount < 0) VignetteAmount = 0;
            if (VignetteAmount > 100) VignetteAmount = 100;
            if (GrainAmount < 0) GrainAmount = 0;
            if (GrainAmount > 100) GrainAmount = 100;
            if (WarmthAmount < 0) WarmthAmount = 0;
            if (WarmthAmount > 100) WarmthAmount = 100;
            if (DesaturateAmount < 0) DesaturateAmount = 0;
            if (DesaturateAmount > 100) DesaturateAmount = 100;
            if (FloatingCardRotateSeconds < 2) FloatingCardRotateSeconds = 10;
            if (FloatingCardRotateSeconds > 60) FloatingCardRotateSeconds = 60;
        }
    }

    public class QuotaBucket
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Window { get; set; }
        public double RemainingFraction { get; set; }
        public int Percent { get; set; }
        public string ResetTimeUtc { get; set; }
    }

    public class QuotaGroup
    {
        public string Name { get; set; }
        public string Subtitle { get; set; }
        public List<QuotaBucket> Buckets { get; set; }

        public QuotaGroup()
        {
            Buckets = new List<QuotaBucket>();
        }
    }

    public class UsageSnapshot
    {
        public bool Ok { get; set; }
        public string UpdatedAtIso { get; set; }
        public string UpdatedDisplay { get; set; }
        public string LastError { get; set; }
        public List<QuotaGroup> Groups { get; set; }

        public UsageSnapshot()
        {
            Groups = new List<QuotaGroup>();
        }

        public bool TryGetPrimaryPercents(string primaryGroupName, out int? p5h, out int? p1w)
        {
            p5h = null;
            p1w = null;
            if (Groups == null || Groups.Count == 0) return false;
            QuotaGroup target = null;
            for (int i = 0; i < Groups.Count; i++)
            {
                if (string.Equals(Groups[i].Name, primaryGroupName, StringComparison.OrdinalIgnoreCase))
                {
                    target = Groups[i];
                    break;
                }
            }
            if (target == null) target = Groups[0];
            if (target == null || target.Buckets == null) return false;

            for (int i = 0; i < target.Buckets.Count; i++)
            {
                QuotaBucket b = target.Buckets[i];
                if (string.Equals(b.Window, "5h", StringComparison.OrdinalIgnoreCase))
                {
                    p5h = b.Percent;
                }
                else if (string.Equals(b.Window, "weekly", StringComparison.OrdinalIgnoreCase))
                {
                    p1w = b.Percent;
                }
            }
            return p5h.HasValue || p1w.HasValue;
        }
    }

    internal static class AppLog
    {
        private static readonly object LockObj = new object();
        private static string _logPath;

        internal static void Init(string baseDir)
        {
            _logPath = Path.Combine(baseDir, "agy-quota-tray.log");
        }

        internal static string LogPath
        {
            get { return _logPath; }
        }

        internal static void Write(string level, string msg)
        {
            if (string.IsNullOrEmpty(_logPath)) return;
            try
            {
                string line = string.Format("{0} [{1}] {2}{3}",
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    level,
                    msg,
                    Environment.NewLine);
                lock (LockObj)
                {
                    File.AppendAllText(_logPath, line, new UTF8Encoding(false));
                }
            }
            catch
            {
            }
        }
    }

    internal static class ShortcutHelper
    {
        internal static string GetStartupShortcutPath()
        {
            string startup = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
            return Path.Combine(startup, "AGYQuotaTray.lnk");
        }

        internal static string GetDesktopShortcutPath()
        {
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            return Path.Combine(desktop, "AGY 额度监控.lnk");
        }

        internal static void CreateShortcut(string lnkPath, string targetExe, string arguments, string description)
        {
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null) throw new InvalidOperationException("WScript.Shell unavailable");
            object shell = Activator.CreateInstance(shellType);
            object shortcut = null;
            try
            {
                shortcut = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { lnkPath });
                Type scType = shortcut.GetType();
                scType.InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[] { targetExe });
                scType.InvokeMember("Arguments", BindingFlags.SetProperty, null, shortcut, new object[] { arguments });
                scType.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut, new object[] { Path.GetDirectoryName(targetExe) });
                scType.InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut, new object[] { targetExe + ",0" });
                scType.InvokeMember("Description", BindingFlags.SetProperty, null, shortcut, new object[] { description });
                scType.InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
            }
            finally
            {
                if (shortcut != null && Marshal.IsComObject(shortcut)) Marshal.ReleaseComObject(shortcut);
                if (shell != null && Marshal.IsComObject(shell)) Marshal.ReleaseComObject(shell);
            }
        }

        internal static void SyncAutoStart(bool enable, string exePath)
        {
            string lnk = GetStartupShortcutPath();
            if (enable)
            {
                string dir = Path.GetDirectoryName(lnk);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                CreateShortcut(lnk, exePath, "--startup", "AGY 额度监控（开机自启后台驻留）");
            }
            else
            {
                if (File.Exists(lnk)) File.Delete(lnk);
            }
        }
    }

    internal sealed class MacPalette
    {
        internal Color PlatinumBg;
        internal Color CardWhite;
        internal Color InkBlack;
        internal Color MutedCharcoal;
        internal Color TrackBeige;
        internal Color CrtDark;
        internal Color CrtTrack;
        internal Color MacBeige;
        internal Color RefreshBlue;
        internal Color ErrorRed;
        internal Color[] Rainbow;
    }

    internal static class MacTheme
    {
        // Brand-new factory-fresh 1984 Platinum / warm-ivory palette (no yellowing)
        internal static readonly Color PlatinumBg = Color.FromArgb(242, 240, 235);
        internal static readonly Color CardWhite = Color.FromArgb(255, 255, 255);
        internal static readonly Color InkBlack = Color.FromArgb(18, 18, 22);
        internal static readonly Color MutedCharcoal = Color.FromArgb(92, 92, 98);
        internal static readonly Color TrackBeige = Color.FromArgb(232, 231, 227);
        internal static readonly Color CrtDark = Color.FromArgb(22, 26, 24);
        internal static readonly Color CrtTrack = Color.FromArgb(44, 50, 46);
        internal static readonly Color MacBeige = Color.FromArgb(236, 233, 225);

        internal static readonly Color[] Rainbow = new Color[]
        {
            Color.FromArgb(97, 187, 70),
            Color.FromArgb(253, 184, 39),
            Color.FromArgb(245, 130, 31),
            Color.FromArgb(224, 58, 62),
            Color.FromArgb(150, 61, 151),
            Color.FromArgb(0, 157, 220)
        };

        private static Bitmap _grainTile;
        private static readonly object _grainLock = new object();

        internal static Color LerpColor(Color a, Color b, float t)
        {
            if (t <= 0f) return a;
            if (t >= 1f) return b;
            int al = (int)Math.Round(a.A + (b.A - a.A) * t);
            int r = (int)Math.Round(a.R + (b.R - a.R) * t);
            int g = (int)Math.Round(a.G + (b.G - a.G) * t);
            int bl = (int)Math.Round(a.B + (b.B - a.B) * t);
            return Color.FromArgb(al, r, g, bl);
        }

        internal static Color AdjustColor(Color c, float desat, float warmth)
        {
            float r = c.R;
            float g = c.G;
            float b = c.B;
            if (desat > 0f)
            {
                float lum = 0.299f * r + 0.587f * g + 0.114f * b;
                float k = Math.Min(0.70f, Math.Max(0f, desat * 0.65f));
                r = r + (lum - r) * k;
                g = g + (lum - g) * k;
                b = b + (lum - b) * k;
            }
            if (warmth > 0f)
            {
                float w = Math.Min(1f, Math.Max(0f, warmth));
                r = Math.Min(255f, r + 8f * w);
                g = Math.Min(255f, g + 2f * w);
                b = Math.Max(0f, b - 18f * w);
            }
            return Color.FromArgb(
                c.A,
                Math.Max(0, Math.Min(255, (int)Math.Round(r))),
                Math.Max(0, Math.Min(255, (int)Math.Round(g))),
                Math.Max(0, Math.Min(255, (int)Math.Round(b))));
        }

        internal static MacPalette ResolvePalette(AppConfig cfg)
        {
            float warmth = (cfg != null ? Math.Max(0, Math.Min(100, cfg.WarmthAmount)) : 0) / 100.0f;
            float desat = (cfg != null ? Math.Max(0, Math.Min(100, cfg.DesaturateAmount)) : 8) / 100.0f;

            MacPalette p = new MacPalette();
            p.PlatinumBg = LerpColor(Color.FromArgb(242, 240, 235), Color.FromArgb(224, 214, 186), warmth);
            p.CardWhite = LerpColor(Color.FromArgb(255, 255, 255), Color.FromArgb(242, 234, 210), warmth);
            p.InkBlack = LerpColor(Color.FromArgb(18, 18, 22), Color.FromArgb(48, 43, 34), warmth);
            p.MutedCharcoal = LerpColor(Color.FromArgb(92, 92, 98), Color.FromArgb(114, 104, 86), warmth);
            p.TrackBeige = LerpColor(Color.FromArgb(232, 231, 227), Color.FromArgb(210, 200, 174), warmth);
            p.MacBeige = LerpColor(Color.FromArgb(236, 233, 225), Color.FromArgb(216, 204, 174), warmth);
            p.CrtDark = LerpColor(Color.FromArgb(22, 26, 24), Color.FromArgb(30, 34, 28), warmth);
            p.CrtTrack = LerpColor(Color.FromArgb(44, 50, 46), Color.FromArgb(52, 58, 48), warmth);
            p.RefreshBlue = AdjustColor(Color.FromArgb(0, 126, 196), desat, warmth);
            p.ErrorRed = AdjustColor(Color.FromArgb(210, 46, 48), desat, warmth);
            p.Rainbow = new Color[6];
            for (int i = 0; i < 6; i++)
            {
                p.Rainbow[i] = AdjustColor(Rainbow[i], desat, warmth);
            }
            return p;
        }

        internal static float GetLoFiScale(AppConfig cfg)
        {
            int blur = cfg != null ? Math.Max(0, Math.Min(100, cfg.BlurAmount)) : 38;
            if (blur <= 0) return 1.0f;
            return 1.0f - 0.54f * (blur / 100.0f);
        }

        private static Bitmap GetGrainTile()
        {
            if (_grainTile != null) return _grainTile;
            lock (_grainLock)
            {
                if (_grainTile != null) return _grainTile;
                Bitmap bmp = new Bitmap(128, 128, PixelFormat.Format32bppArgb);
                Random rng = new Random(1984);
                for (int y = 0; y < 128; y++)
                {
                    for (int x = 0; x < 128; x++)
                    {
                        int v = rng.Next(20, 240);
                        int a = (rng.Next(0, 4) == 0) ? rng.Next(130, 245) : rng.Next(25, 95);
                        bmp.SetPixel(x, y, Color.FromArgb(a, v, v, v));
                    }
                }
                _grainTile = bmp;
                return _grainTile;
            }
        }

        internal static void ApplyRetroOverlay(Graphics g, int bodyW, int bodyH, float s, AppConfig cfg)
        {
            if (cfg == null || bodyW <= 4 || bodyH <= 4) return;

            float warmth = Math.Max(0, Math.Min(100, cfg.WarmthAmount)) / 100.0f;
            int scanAmt = Math.Max(0, Math.Min(100, cfg.ScanlineAmount));
            int vigAmt = Math.Max(0, Math.Min(100, cfg.VignetteAmount));
            int grainAmt = Math.Max(0, Math.Min(100, cfg.GrainAmount));
            int warmAmt = Math.Max(0, Math.Min(100, cfg.WarmthAmount));
            if (warmAmt == 0 && scanAmt == 0 && vigAmt == 0 && grainAmt == 0) return;

            GraphicsState gs = g.Save();
            g.SetClip(new Rectangle(0, 0, bodyW, bodyH));
            try
            {
                if (warmAmt > 0)
                {
                    int washA = (int)Math.Round(34 * warmAmt / 100.0);
                    if (washA > 0)
                    {
                        using (SolidBrush washBr = new SolidBrush(Color.FromArgb(washA, 214, 176, 88)))
                        {
                            g.FillRectangle(washBr, 0, 0, bodyW, bodyH);
                        }
                    }
                }

                if (scanAmt > 0)
                {
                    int scanA = (int)Math.Round(52 * scanAmt / 100.0);
                    if (scanA > 0)
                    {
                        Color scanCol = LerpColor(Color.FromArgb(22, 26, 30), Color.FromArgb(42, 34, 20), warmth);
                        int stepY = Math.Max(2, (int)Math.Round(3 * s));
                        using (Pen scanPen = new Pen(Color.FromArgb(scanA, scanCol.R, scanCol.G, scanCol.B), 1f))
                        {
                            for (int py = 2; py < bodyH - 1; py += stepY)
                            {
                                g.DrawLine(scanPen, 1, py, bodyW - 2, py);
                            }
                        }
                    }
                }

                if (grainAmt > 0)
                {
                    float grainOpacity = 0.22f * (grainAmt / 100.0f);
                    Bitmap tile = GetGrainTile();
                    ColorMatrix cm = new ColorMatrix();
                    cm.Matrix00 = 1f;
                    cm.Matrix11 = 1f;
                    cm.Matrix22 = 1f;
                    cm.Matrix33 = grainOpacity;
                    cm.Matrix44 = 1f;
                    using (ImageAttributes ia = new ImageAttributes())
                    {
                        ia.SetColorMatrix(cm, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                        using (TextureBrush tb = new TextureBrush(tile, new Rectangle(0, 0, tile.Width, tile.Height), ia))
                        {
                            tb.WrapMode = WrapMode.Tile;
                            g.FillRectangle(tb, 0, 0, bodyW, bodyH);
                        }
                    }
                }

                if (vigAmt > 0)
                {
                    int edgeA = (int)Math.Round(90 * vigAmt / 100.0);
                    if (edgeA > 0)
                    {
                        Color vigBase = LerpColor(Color.FromArgb(24, 28, 34), Color.FromArgb(88, 66, 34), warmth);
                        Color edgeCol = Color.FromArgb(edgeA, vigBase.R, vigBase.G, vigBase.B);
                        Color zeroCol = Color.FromArgb(0, vigBase.R, vigBase.G, vigBase.B);
                        int bandH = Math.Min(bodyH / 3, Math.Max(8, (int)Math.Round(22 * s)));
                        int bandW = Math.Min(bodyW / 3, Math.Max(8, (int)Math.Round(20 * s)));

                        Rectangle rTop = new Rectangle(0, 0, bodyW, bandH);
                        using (LinearGradientBrush brTop = new LinearGradientBrush(rTop, edgeCol, zeroCol, LinearGradientMode.Vertical))
                        {
                            brTop.WrapMode = WrapMode.TileFlipXY;
                            g.FillRectangle(brTop, rTop);
                        }

                        Rectangle rBot = new Rectangle(0, bodyH - bandH, bodyW, bandH);
                        using (LinearGradientBrush brBot = new LinearGradientBrush(rBot, zeroCol, edgeCol, LinearGradientMode.Vertical))
                        {
                            brBot.WrapMode = WrapMode.TileFlipXY;
                            g.FillRectangle(brBot, rBot);
                        }

                        Rectangle rLeft = new Rectangle(0, 0, bandW, bodyH);
                        using (LinearGradientBrush brLeft = new LinearGradientBrush(rLeft, edgeCol, zeroCol, LinearGradientMode.Horizontal))
                        {
                            brLeft.WrapMode = WrapMode.TileFlipXY;
                            g.FillRectangle(brLeft, rLeft);
                        }

                        Rectangle rRight = new Rectangle(bodyW - bandW, 0, bandW, bodyH);
                        using (LinearGradientBrush brRight = new LinearGradientBrush(rRight, zeroCol, edgeCol, LinearGradientMode.Horizontal))
                        {
                            brRight.WrapMode = WrapMode.TileFlipXY;
                            g.FillRectangle(brRight, rRight);
                        }
                    }
                }
            }
            finally
            {
                g.Restore(gs);
            }
        }

        internal static void RenderWithRetroPipeline(
            Graphics target, int width, int height, float s,
            AppConfig cfg, Color clearColor, Action<Graphics> drawContent)
        {
            int shadow = Math.Max(2, (int)Math.Round(3 * s));
            int bodyW = width - shadow;
            int bodyH = height - shadow;
            float lofi = GetLoFiScale(cfg);
            bool pixelMode = cfg != null && cfg.BlurMode == "Pixel";

            if (cfg != null && cfg.BlurAmount > 0 && lofi < 0.995f && width > 16 && height > 16)
            {
                int lw = Math.Max(48, (int)Math.Round(width * lofi));
                int lh = Math.Max(48, (int)Math.Round(height * lofi));
                using (Bitmap off = new Bitmap(lw, lh, PixelFormat.Format32bppArgb))
                {
                    using (Graphics og = Graphics.FromImage(off))
                    {
                        if (pixelMode)
                        {
                            og.SmoothingMode = SmoothingMode.None;
                            og.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                        }
                        else
                        {
                            og.SmoothingMode = SmoothingMode.AntiAlias;
                            og.TextRenderingHint = TextRenderingHint.AntiAlias;
                        }
                        og.Clear(clearColor);
                        og.ScaleTransform((float)lw / width, (float)lh / height);
                        drawContent(og);
                    }
                    if (pixelMode)
                    {
                        target.InterpolationMode = InterpolationMode.NearestNeighbor;
                        target.PixelOffsetMode = PixelOffsetMode.Half;
                    }
                    else
                    {
                        target.InterpolationMode = InterpolationMode.Bilinear;
                        target.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    }
                    target.DrawImage(off, 0, 0, width, height);
                }
            }
            else
            {
                target.SmoothingMode = SmoothingMode.AntiAlias;
                target.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                drawContent(target);
            }

            ApplyRetroOverlay(target, bodyW, bodyH, s, cfg);
        }

        internal static int DrawWindowChrome(
            Graphics g, int width, int height, float s,
            string title, string rightTag, Color rightTagColor,
            bool closeHovered, out Rectangle closeRect)
        {
            return DrawWindowChrome(g, width, height, s, title, rightTag, rightTagColor, closeHovered, ResolvePalette(null), out closeRect);
        }

        internal static int DrawWindowChrome(
            Graphics g, int width, int height, float s,
            string title, string rightTag, Color rightTagColor,
            bool closeHovered, MacPalette pal, out Rectangle closeRect)
        {
            int shadow = Math.Max(2, (int)Math.Round(3 * s));
            int bodyW = width - shadow;
            int bodyH = height - shadow;

            // Classic hard step drop shadow on bottom & right
            using (SolidBrush shBr = new SolidBrush(pal.InkBlack))
            {
                g.FillRectangle(shBr, shadow, shadow, bodyW, bodyH);
            }

            // Platinum body + solid black border
            using (SolidBrush bgBr = new SolidBrush(pal.PlatinumBg))
            {
                g.FillRectangle(bgBr, 0, 0, bodyW, bodyH);
            }

            int titleH = (int)Math.Round(28 * s);
            // Pinstripes across title bar
            using (Pen stripePen = new Pen(pal.InkBlack, 1f))
            {
                int topY = (int)Math.Round(6 * s);
                int botY = titleH - (int)Math.Round(5 * s);
                int step = Math.Max(2, (int)Math.Round(3 * s));
                for (int py = topY; py <= botY; py += step)
                {
                    g.DrawLine(stripePen, (int)Math.Round(5 * s), py, bodyW - (int)Math.Round(6 * s), py);
                }
            }

            // Close box on left
            int cbSize = (int)Math.Round(13 * s);
            int cbX = (int)Math.Round(9 * s);
            int cbY = (titleH - cbSize) / 2;
            closeRect = new Rectangle(cbX, cbY, cbSize, cbSize);

            using (SolidBrush cbPad = new SolidBrush(pal.PlatinumBg))
            {
                g.FillRectangle(cbPad, cbX - (int)Math.Round(2 * s), cbY - (int)Math.Round(2 * s),
                    cbSize + (int)Math.Round(4 * s), cbSize + (int)Math.Round(4 * s));
            }
            using (SolidBrush cbFill = new SolidBrush(closeHovered ? pal.InkBlack : pal.CardWhite))
            using (Pen cbPen = new Pen(pal.InkBlack, Math.Max(1.2f, 1.5f * s)))
            {
                g.FillRectangle(cbFill, closeRect);
                g.DrawRectangle(cbPen, closeRect);
                if (closeHovered)
                {
                    using (Pen xPen = new Pen(pal.CardWhite, Math.Max(1.2f, 1.4f * s)))
                    {
                        int ins = (int)Math.Round(3 * s);
                        g.DrawLine(xPen, cbX + ins, cbY + ins, cbX + cbSize - ins, cbY + cbSize - ins);
                        g.DrawLine(xPen, cbX + cbSize - ins, cbY + ins, cbX + ins, cbY + cbSize - ins);
                    }
                }
            }

            // Centered title plaque cutting through pinstripes
            using (Font fTitle = new Font("Microsoft YaHei UI", 9.0f, FontStyle.Bold))
            using (SolidBrush plaqueBr = new SolidBrush(pal.PlatinumBg))
            using (SolidBrush txtBr = new SolidBrush(pal.InkBlack))
            {
                SizeF ts = g.MeasureString(title, fTitle);
                int pxPad = (int)Math.Round(8 * s);
                int tx = (bodyW - (int)ts.Width) / 2;
                int ty = (titleH - (int)ts.Height) / 2;
                g.FillRectangle(plaqueBr, tx - pxPad, (int)Math.Round(3 * s), (int)ts.Width + pxPad * 2, titleH - (int)Math.Round(6 * s));
                g.DrawString(title, fTitle, txtBr, tx, ty);
            }

            // Optional right status plaque
            if (!string.IsNullOrEmpty(rightTag))
            {
                using (Font fTag = new Font("Consolas", 8.0f, FontStyle.Bold))
                using (SolidBrush tagBg = new SolidBrush(pal.CardWhite))
                using (SolidBrush tagFg = new SolidBrush(rightTagColor))
                using (Pen tagPen = new Pen(pal.InkBlack, 1f))
                {
                    SizeF rsz = g.MeasureString(rightTag, fTag);
                    int rw = (int)Math.Ceiling(rsz.Width) + (int)Math.Round(8 * s);
                    int rh = (int)Math.Round(16 * s);
                    int rx = bodyW - rw - (int)Math.Round(8 * s);
                    int ry = (titleH - rh) / 2;
                    g.FillRectangle(tagBg, rx, ry, rw, rh);
                    g.DrawRectangle(tagPen, rx, ry, rw, rh);
                    g.DrawString(rightTag, fTag, tagFg, rx + (int)Math.Round(4 * s), ry + (int)Math.Round(1 * s));
                }
            }

            // Title bottom border + 6-color Apple rainbow accent strip
            using (Pen divPen = new Pen(pal.InkBlack, Math.Max(1.2f, 1.5f * s)))
            {
                g.DrawLine(divPen, 0, titleH, bodyW - 1, titleH);
            }
            int stripY = titleH + 1;
            int stripH = Math.Max(2, (int)Math.Round(3 * s));
            float segW = (float)bodyW / 6.0f;
            for (int i = 0; i < 6; i++)
            {
                using (SolidBrush rb = new SolidBrush(pal.Rainbow[i]))
                {
                    float sx = i * segW;
                    float sw = (i == 5) ? (bodyW - sx) : (segW + 0.5f);
                    g.FillRectangle(rb, sx, stripY, sw, stripH);
                }
            }
            int contentTop = stripY + stripH;
            using (Pen hairPen = new Pen(pal.InkBlack, 1f))
            {
                g.DrawLine(hairPen, 0, contentTop, bodyW - 1, contentTop);
            }

            // Outer 2px frame drawn last for crisp corners
            using (Pen framePen = new Pen(pal.InkBlack, Math.Max(1.5f, 2.0f * s)))
            {
                g.DrawRectangle(framePen, 1, 1, bodyW - 2, bodyH - 2);
            }

            return contentTop + 1;
        }
    }

    internal static class TrayIconRenderer
    {
        internal static Color GetStatusColor(int? pct, int warnPct, int dangerPct)
        {
            return GetStatusColor(pct, warnPct, dangerPct, null);
        }

        internal static Color GetStatusColor(int? pct, int warnPct, int dangerPct, AppConfig cfg)
        {
            return GetGroupBarColor("", pct, warnPct, dangerPct, cfg);
        }

        internal static Color GetGroupBarColor(string groupName, int? pct, int warnPct, int dangerPct, AppConfig cfg)
        {
            Color c;
            if (!pct.HasValue)
            {
                c = Color.FromArgb(120, 130, 138);
            }
            else if (pct.Value < dangerPct)
            {
                c = Color.FromArgb(220, 53, 53);
            }
            else if (string.Equals(groupName, "Codex (GPT)", StringComparison.OrdinalIgnoreCase))
            {
                c = (pct.Value < warnPct) ? Color.FromArgb(176, 92, 212) : Color.FromArgb(124, 92, 232);
            }
            else if (string.Equals(groupName, "Claude Code", StringComparison.OrdinalIgnoreCase))
            {
                c = (pct.Value < warnPct) ? Color.FromArgb(218, 92, 58) : Color.FromArgb(217, 119, 87);
            }
            else
            {
                c = (pct.Value < warnPct) ? Color.FromArgb(229, 152, 0) : Color.FromArgb(46, 184, 75);
            }

            if (cfg == null) return c;
            float warmth = Math.Max(0, Math.Min(100, cfg.WarmthAmount)) / 100.0f;
            float desat = Math.Max(0, Math.Min(100, cfg.DesaturateAmount)) / 100.0f;
            return MacTheme.AdjustColor(c, desat, warmth);
        }

        internal static Icon Render(AppConfig cfg, UsageSnapshot snap, bool isRefreshing, bool hasError)
        {
            int? p5h = null;
            int? p1w = null;
            if (snap != null)
            {
                snap.TryGetPrimaryPercents(cfg.PrimaryGroup, out p5h, out p1w);
            }

            MacPalette pal = MacTheme.ResolvePalette(cfg);

            Bitmap bmp = new Bitmap(32, 32, PixelFormat.Format32bppArgb);
            try
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                    g.Clear(Color.Transparent);

                    // Classic Macintosh bezel
                    using (GraphicsPath bezelPath = CreateRoundRect(1, 1, 29, 29, 4))
                    using (SolidBrush bezelBg = new SolidBrush(pal.MacBeige))
                    using (Pen bezelBorder = new Pen(pal.InkBlack, 1.5f))
                    {
                        g.FillPath(bezelBg, bezelPath);
                        g.DrawPath(bezelBorder, bezelPath);
                    }

                    // Dark CRT screen inside bezel
                    using (GraphicsPath crtPath = CreateRoundRect(4, 4, 23, 23, 2))
                    using (SolidBrush crtBg = new SolidBrush(pal.CrtDark))
                    using (Pen crtBorder = new Pen(Color.FromArgb(42, 46, 44), 1f))
                    {
                        g.FillPath(crtBg, crtPath);
                        g.DrawPath(crtBorder, crtPath);
                    }

                    Color c5h = GetGroupBarColor(cfg.PrimaryGroup, p5h, cfg.WarnPercent, cfg.DangerPercent, cfg);
                    Color c1w = GetGroupBarColor(cfg.PrimaryGroup, p1w, cfg.WarnPercent, cfg.DangerPercent, cfg);
                    Color track = pal.CrtTrack;

                    if (cfg.IconStyle == "VerticalBars")
                    {
                        DrawVerticalBar(g, 7, 6, 7, 19, p5h, track, c5h, pal.CrtDark);
                        DrawVerticalBar(g, 18, 6, 7, 19, p1w, track, c1w, pal.CrtDark);
                    }
                    else if (cfg.IconStyle == "DualNumbers")
                    {
                        string s5 = p5h.HasValue ? p5h.Value.ToString(CultureInfo.InvariantCulture) : "--";
                        string s1 = p1w.HasValue ? p1w.Value.ToString(CultureInfo.InvariantCulture) : "--";
                        using (Font f = new Font("Consolas", 9.0f, FontStyle.Bold, GraphicsUnit.Pixel))
                        using (StringFormat sf = new StringFormat())
                        {
                            sf.Alignment = StringAlignment.Center;
                            sf.LineAlignment = StringAlignment.Center;
                            using (SolidBrush b5 = new SolidBrush(c5h))
                            using (SolidBrush b1 = new SolidBrush(c1w))
                            {
                                g.DrawString(s5, f, b5, new RectangleF(4, 5, 24, 11), sf);
                                g.DrawString(s1, f, b1, new RectangleF(4, 16, 24, 11), sf);
                            }
                        }
                    }
                    else
                    {
                        // HorizontalBars: top = 5h, bottom = 1w
                        DrawHorizontalBar(g, 6, 7, 20, 7, p5h, track, c5h, pal.CrtDark);
                        DrawHorizontalBar(g, 6, 18, 20, 7, p1w, track, c1w, pal.CrtDark);
                    }

                    // CRT scanlines scaled by ScanlineAmount
                    int scanAmt = cfg != null ? Math.Max(0, Math.Min(100, cfg.ScanlineAmount)) : 22;
                    if (scanAmt > 0)
                    {
                        int scanA = Math.Min(90, (int)Math.Round(90 * scanAmt / 100.0));
                        if (scanA > 0)
                        {
                            using (Pen crtScan = new Pen(Color.FromArgb(scanA, pal.InkBlack.R, pal.InkBlack.G, pal.InkBlack.B), 1f))
                            {
                                for (int sy = 6; sy <= 25; sy += 3)
                                {
                                    g.DrawLine(crtScan, 5, sy, 26, sy);
                                }
                            }
                        }
                    }

                    if (isRefreshing)
                    {
                        using (SolidBrush dot = new SolidBrush(pal.RefreshBlue))
                        using (Pen ring = new Pen(pal.InkBlack, 1.5f))
                        {
                            g.FillEllipse(dot, 22, 2, 8, 8);
                            g.DrawEllipse(ring, 22, 2, 8, 8);
                        }
                    }
                    else if (hasError)
                    {
                        using (SolidBrush dot = new SolidBrush(pal.ErrorRed))
                        using (Pen ring = new Pen(pal.InkBlack, 1.5f))
                        {
                            g.FillEllipse(dot, 22, 2, 8, 8);
                            g.DrawEllipse(ring, 22, 2, 8, 8);
                        }
                    }
                }

                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    using (Icon tmp = Icon.FromHandle(hIcon))
                    {
                        return (Icon)tmp.Clone();
                    }
                }
                finally
                {
                    NativeMethods.DestroyIcon(hIcon);
                }
            }
            finally
            {
                bmp.Dispose();
            }
        }

        private static void DrawHorizontalBar(Graphics g, int x, int y, int w, int h, int? pct, Color track, Color fill, Color crtDark)
        {
            using (SolidBrush tb = new SolidBrush(track))
            {
                g.FillRectangle(tb, x, y, w, h);
            }
            if (pct.HasValue)
            {
                int clamped = Math.Max(0, Math.Min(100, pct.Value));
                int fw = (int)Math.Round(w * (clamped / 100.0));
                if (clamped > 0 && fw < 2) fw = 2;
                if (fw > 0)
                {
                    using (SolidBrush fb = new SolidBrush(fill))
                    {
                        g.FillRectangle(fb, x, y, fw, h);
                    }
                }
            }
            using (Pen tick = new Pen(crtDark, 1f))
            {
                g.DrawLine(tick, x + 5, y, x + 5, y + h);
                g.DrawLine(tick, x + 10, y, x + 10, y + h);
                g.DrawLine(tick, x + 15, y, x + 15, y + h);
            }
        }

        private static void DrawVerticalBar(Graphics g, int x, int y, int w, int h, int? pct, Color track, Color fill, Color crtDark)
        {
            using (SolidBrush tb = new SolidBrush(track))
            {
                g.FillRectangle(tb, x, y, w, h);
            }
            if (pct.HasValue)
            {
                int clamped = Math.Max(0, Math.Min(100, pct.Value));
                int fh = (int)Math.Round(h * (clamped / 100.0));
                if (clamped > 0 && fh < 2) fh = 2;
                if (fh > 0)
                {
                    int fy = y + (h - fh);
                    using (SolidBrush fb = new SolidBrush(fill))
                    {
                        g.FillRectangle(fb, x, fy, w, fh);
                    }
                }
            }
            using (Pen tick = new Pen(crtDark, 1f))
            {
                g.DrawLine(tick, x, y + 5, x + w, y + 5);
                g.DrawLine(tick, x, y + 10, x + w, y + 10);
                g.DrawLine(tick, x, y + 15, x + w, y + 15);
            }
        }

        internal static GraphicsPath CreateRoundRect(float x, float y, float w, float h, float r)
        {
            GraphicsPath gp = new GraphicsPath();
            float d = Math.Min(r * 2f, Math.Min(w, h));
            if (d <= 1f)
            {
                gp.AddRectangle(new RectangleF(x, y, w, h));
                return gp;
            }
            gp.AddArc(x, y, d, d, 180, 90);
            gp.AddArc(x + w - d, y, d, d, 270, 90);
            gp.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            gp.AddArc(x, y + h - d, d, d, 90, 90);
            gp.CloseFigure();
            return gp;
        }
    }

    internal class AgyPreflightException : Exception
    {
        internal AgyPreflightException(string message) : base(message) { }
    }

    internal class AgyAuthAbortedException : Exception
    {
        internal AgyAuthAbortedException(string message) : base(message) { }
    }

    internal static class UsageQueryService
    {
        private static readonly string[] AuthAbortMarkers = new string[]
        {
            "Print mode: triggering interactive OAuth",
            "Starting OAuth authentication flow",
            "consumerOAuth: starting OAuth flow",
            "token refresh failed due to network error",
            "Authentication required",
            "paste the authorization code",
            "Waiting for authentication"
        };

        private static string DetectAuthTriggerText(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;
            for (int i = 0; i < AuthAbortMarkers.Length; i++)
            {
                if (text.IndexOf(AuthAbortMarkers[i], StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return AuthAbortMarkers[i];
                }
            }
            return null;
        }

        private static void KillProcessTree(int pid)
        {
            try
            {
                ProcessStartInfo kpsi = new ProcessStartInfo();
                kpsi.FileName = "taskkill.exe";
                kpsi.Arguments = "/F /T /PID " + pid.ToString(CultureInfo.InvariantCulture);
                kpsi.UseShellExecute = false;
                kpsi.CreateNoWindow = true;
                using (Process kp = Process.Start(kpsi))
                {
                    if (kp != null) kp.WaitForExit(3000);
                }
            }
            catch { }
        }

        private static void PreflightCheckAgyNetwork(AppConfig cfg)
        {
            try
            {
                ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072; // TLS 1.2
            }
            catch { }

            Uri proxyUri = null;
            if (cfg != null && !string.IsNullOrEmpty(cfg.ProxyUrl))
            {
                if (Uri.TryCreate(cfg.ProxyUrl.Trim(), UriKind.Absolute, out proxyUri))
                {
                    TcpClient tcp = null;
                    try
                    {
                        tcp = new TcpClient();
                        IAsyncResult ar = tcp.BeginConnect(proxyUri.Host, proxyUri.Port, null, null);
                        if (!ar.AsyncWaitHandle.WaitOne(2000, false))
                        {
                            throw new AgyPreflightException("本机代理连接超时 (" + proxyUri.Host + ":" + proxyUri.Port + ")，已跳过本次 AGY 查询以防误弹登录");
                        }
                        tcp.EndConnect(ar);
                    }
                    catch (AgyPreflightException)
                    {
                        throw;
                    }
                    catch (Exception ex)
                    {
                        throw new AgyPreflightException("本机代理未就绪 (" + proxyUri.Host + ":" + proxyUri.Port + ": " + ex.Message + ")，已跳过本次 AGY 查询以防误弹登录");
                    }
                    finally
                    {
                        if (tcp != null) { try { tcp.Close(); } catch { } }
                    }
                }
            }

            try
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create("https://oauth2.googleapis.com/token");
                req.Method = "GET";
                req.Timeout = 8000;
                req.ReadWriteTimeout = 8000;
                req.KeepAlive = false;
                req.AllowAutoRedirect = false;
                if (proxyUri != null)
                {
                    req.Proxy = new WebProxy(proxyUri.Host, proxyUri.Port);
                }
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                {
                    // Any HTTP response confirms proxy + TLS handshake to Google OAuth succeeded.
                }
            }
            catch (WebException wex)
            {
                if (wex.Response != null)
                {
                    // e.g. HTTP 404/405 from GET /token still proves proxy + TLS to oauth2.googleapis.com is healthy.
                    try { wex.Response.Close(); } catch { }
                    return;
                }
                throw new AgyPreflightException("Google OAuth 网络/代理探针失败 (" + wex.Status + ": " + wex.Message + ")，已跳过本次 AGY 查询以防误弹登录");
            }
            catch (Exception ex)
            {
                throw new AgyPreflightException("Google OAuth 网络/代理探针异常 (" + ex.Message + ")，已跳过本次 AGY 查询以防误弹登录");
            }
        }

        internal static UsageSnapshot QueryAll(AppConfig cfg, out string partialWarning)
        {
            partialWarning = "";
            UsageSnapshot agySnap = null;
            string agyErr = "";
            QuotaGroup codexGrp = null;
            string codexErr = "";
            QuotaGroup claudeGrp = null;
            string claudeErr = "";

            Thread tAgy = new Thread(delegate()
            {
                try
                {
                    agySnap = Query(cfg);
                }
                catch (Exception ex1)
                {
                    if (ex1 is AgyPreflightException || ex1 is AgyAuthAbortedException)
                    {
                        AppLog.Write("WARN", "AGY 本次刷新已跳过（不重试以防误弹登录）: " + ex1.Message);
                        agyErr = ex1.Message;
                        return;
                    }
                    AppLog.Write("WARN", "AGY 首次刷新失败，5 秒后自动重试一次: " + ex1.Message);
                    Thread.Sleep(5000);
                    try
                    {
                        agySnap = Query(cfg);
                    }
                    catch (Exception ex2)
                    {
                        agyErr = ex2.Message;
                    }
                }
            });
            tAgy.IsBackground = true;

            Thread tCodex = null;
            if (cfg != null && cfg.EnableCodex)
            {
                tCodex = new Thread(delegate()
                {
                    try
                    {
                        codexGrp = CodexQueryService.QueryGroup(cfg);
                    }
                    catch (Exception ex1)
                    {
                        AppLog.Write("WARN", "Codex 首次刷新失败，2 秒后自动重试一次: " + ex1.Message);
                        Thread.Sleep(2000);
                        try
                        {
                            codexGrp = CodexQueryService.QueryGroup(cfg);
                        }
                        catch (Exception ex2)
                        {
                            codexErr = ex2.Message;
                        }
                    }
                });
                tCodex.IsBackground = true;
            }

            Thread tClaude = null;
            if (cfg != null && cfg.EnableClaude)
            {
                tClaude = new Thread(delegate()
                {
                    try
                    {
                        claudeGrp = ClaudeQueryService.QueryGroup(cfg);
                    }
                    catch (Exception ex1)
                    {
                        AppLog.Write("WARN", "Claude 首次刷新失败，2 秒后自动重试一次: " + ex1.Message);
                        Thread.Sleep(2000);
                        try
                        {
                            claudeGrp = ClaudeQueryService.QueryGroup(cfg);
                        }
                        catch (Exception ex2)
                        {
                            claudeErr = ex2.Message;
                        }
                    }
                });
                tClaude.IsBackground = true;
            }

            tAgy.Start();
            if (tCodex != null) tCodex.Start();
            if (tClaude != null) tClaude.Start();

            tAgy.Join();
            if (tCodex != null) tCodex.Join();
            if (tClaude != null) tClaude.Join();

            List<string> warnParts = new List<string>();
            if (agySnap == null && !string.IsNullOrEmpty(agyErr)) warnParts.Add("AGY: " + agyErr);
            if (cfg != null && cfg.EnableCodex && codexGrp == null && !string.IsNullOrEmpty(codexErr)) warnParts.Add("Codex: " + codexErr);
            if (cfg != null && cfg.EnableClaude && claudeGrp == null && !string.IsNullOrEmpty(claudeErr)) warnParts.Add("Claude: " + claudeErr);
            partialWarning = string.Join(" | ", warnParts.ToArray());

            if (agySnap != null)
            {
                for (int i = agySnap.Groups.Count - 1; i >= 0; i--)
                {
                    string gn = agySnap.Groups[i].Name;
                    if (string.Equals(gn, "Codex (GPT)", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(gn, "Claude Code", StringComparison.OrdinalIgnoreCase))
                    {
                        agySnap.Groups.RemoveAt(i);
                    }
                }
                if (codexGrp != null) agySnap.Groups.Add(codexGrp);
                if (claudeGrp != null) agySnap.Groups.Add(claudeGrp);
                return agySnap;
            }

            if (codexGrp != null || claudeGrp != null)
            {
                UsageSnapshot fallback = new UsageSnapshot();
                fallback.Ok = true;
                fallback.UpdatedAtIso = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture);
                fallback.UpdatedDisplay = DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
                fallback.LastError = "";
                if (codexGrp != null) fallback.Groups.Add(codexGrp);
                if (claudeGrp != null) fallback.Groups.Add(claudeGrp);
                return fallback;
            }

            throw new InvalidOperationException(string.IsNullOrEmpty(partialWarning) ? "未知查询错误" : partialWarning);
        }

        internal static UsageSnapshot Query(AppConfig cfg)
        {
            string agyExe = (cfg != null && !string.IsNullOrEmpty(cfg.AgyPath) && File.Exists(cfg.AgyPath))
                ? cfg.AgyPath
                : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"agy\bin\agy.exe");
            if (string.IsNullOrEmpty(agyExe) || !File.Exists(agyExe))
            {
                throw new FileNotFoundException("找不到 agy.exe: " + (cfg != null ? cfg.AgyPath : ""));
            }

            PreflightCheckAgyNetwork(cfg);

            string workDir = Path.Combine(Path.GetTempPath(), "agy-quota-wd-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(workDir);
            string agyLogPath = Path.Combine(workDir, "agy.log");
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = agyExe;
                psi.Arguments = "-p \"/usage\" --output-format json --print-timeout 45s --log-file \"" + agyLogPath + "\"";
                psi.WorkingDirectory = workDir;
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardInput = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.StandardOutputEncoding = Encoding.UTF8;
                psi.StandardErrorEncoding = Encoding.UTF8;

                if (!string.IsNullOrEmpty(cfg.ProxyUrl))
                {
                    psi.EnvironmentVariables["HTTP_PROXY"] = cfg.ProxyUrl;
                    psi.EnvironmentVariables["HTTPS_PROXY"] = cfg.ProxyUrl;
                    psi.EnvironmentVariables["ALL_PROXY"] = cfg.ProxyUrl;
                    psi.EnvironmentVariables["NO_PROXY"] = "localhost,127.0.0.1,::1";
                }
                if (cfg.DisableTlsMlkem)
                {
                    psi.EnvironmentVariables["GODEBUG"] = "tlsmlkem=0";
                }

                string stdout = "";
                string stderr = "";
                int exitCode = -1;
                string authAbortReason = null;

                using (Process proc = Process.Start(psi))
                {
                    proc.StandardInput.Close();
                    StringBuilder errSb = new StringBuilder();
                    Thread errThread = new Thread(delegate()
                    {
                        try
                        {
                            string line;
                            while ((line = proc.StandardError.ReadLine()) != null)
                            {
                                errSb.AppendLine(line);
                                if (authAbortReason == null)
                                {
                                    string hit = DetectAuthTriggerText(line);
                                    if (hit != null) authAbortReason = hit;
                                }
                            }
                        }
                        catch { }
                    });
                    errThread.IsBackground = true;
                    errThread.Start();

                    string tmpOut = "";
                    Thread outThread = new Thread(delegate()
                    {
                        try { tmpOut = proc.StandardOutput.ReadToEnd(); }
                        catch { }
                    });
                    outThread.IsBackground = true;
                    outThread.Start();

                    Stopwatch sw = Stopwatch.StartNew();
                    bool timedOut = false;
                    while (!proc.HasExited)
                    {
                        if (authAbortReason == null && File.Exists(agyLogPath))
                        {
                            try
                            {
                                using (FileStream fs = new FileStream(agyLogPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                                using (StreamReader sr = new StreamReader(fs, Encoding.UTF8))
                                {
                                    string logContent = sr.ReadToEnd();
                                    string hit = DetectAuthTriggerText(logContent);
                                    if (hit != null) authAbortReason = hit;
                                }
                            }
                            catch { }
                        }

                        if (authAbortReason != null)
                        {
                            KillProcessTree(proc.Id);
                            try { if (!proc.HasExited) proc.Kill(); } catch { }
                            outThread.Join(1000);
                            errThread.Join(1000);
                            throw new AgyAuthAbortedException("检测到 agy 触发登录/续期异常 (" + authAbortReason + ")，已立即中止以防弹窗");
                        }

                        if (sw.ElapsedMilliseconds >= 55000)
                        {
                            timedOut = true;
                            break;
                        }
                        Thread.Sleep(150);
                    }

                    if (timedOut)
                    {
                        KillProcessTree(proc.Id);
                        try { if (!proc.HasExited) proc.Kill(); } catch { }
                        outThread.Join(1000);
                        errThread.Join(1000);
                        throw new TimeoutException("查询超时（55秒无响应）");
                    }

                    proc.WaitForExit();
                    outThread.Join(2000);
                    errThread.Join(2000);
                    stdout = tmpOut;
                    stderr = errSb.ToString();
                    exitCode = proc.ExitCode;

                    if (authAbortReason != null)
                    {
                        throw new AgyAuthAbortedException("检测到 agy 触发登录/续期异常 (" + authAbortReason + ")，已跳过本次结果");
                    }
                }

                if (string.IsNullOrEmpty(stdout))
                {
                    string errMsg = string.IsNullOrEmpty(stderr) ? ("agy 退出码 " + exitCode) : stderr.Trim();
                    throw new InvalidOperationException(errMsg);
                }

                return ParseJson(stdout, stderr, exitCode);
            }
            finally
            {
                try { Directory.Delete(workDir, true); } catch { }
            }
        }

        private static UsageSnapshot ParseJson(string jsonText, string stderr, int exitCode)
        {
            JavaScriptSerializer ser = new JavaScriptSerializer();
            ser.MaxJsonLength = 4 * 1024 * 1024;
            Dictionary<string, object> root = ser.DeserializeObject(jsonText) as Dictionary<string, object>;
            if (root == null)
            {
                throw new InvalidOperationException("返回 JSON 解析为空");
            }

            string status = GetString(root, "status");
            if (!string.Equals(status, "SUCCESS", StringComparison.OrdinalIgnoreCase))
            {
                string err = GetString(root, "error");
                if (string.IsNullOrEmpty(err)) err = GetString(root, "response");
                if (string.IsNullOrEmpty(err)) err = stderr;
                if (string.IsNullOrEmpty(err)) err = "status=" + status + " exit=" + exitCode;
                throw new InvalidOperationException(err.Trim());
            }

            Dictionary<string, object> cmd = GetDict(root, "command");
            Dictionary<string, object> data = GetDict(cmd, "data");
            object[] rawGroups = data != null && data.ContainsKey("groups") ? data["groups"] as object[] : null;
            if (rawGroups == null)
            {
                throw new InvalidOperationException("JSON 中缺少 command.data.groups");
            }

            UsageSnapshot snap = new UsageSnapshot();
            snap.Ok = true;
            snap.UpdatedAtIso = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture);
            snap.UpdatedDisplay = DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
            snap.LastError = "";

            for (int i = 0; i < rawGroups.Length; i++)
            {
                Dictionary<string, object> rg = rawGroups[i] as Dictionary<string, object>;
                if (rg == null) continue;
                QuotaGroup g = new QuotaGroup();
                g.Name = GetString(rg, "name");
                string desc = GetString(rg, "description");
                if (desc.StartsWith("Models within this group:", StringComparison.OrdinalIgnoreCase))
                {
                    desc = desc.Substring("Models within this group:".Length).Trim();
                }
                else if (g.Name.IndexOf("Argon", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    desc = "Gemini 4 Argon 独立每周配额";
                }
                g.Subtitle = desc;

                object[] rawBuckets = rg.ContainsKey("buckets") ? rg["buckets"] as object[] : null;
                if (rawBuckets != null)
                {
                    List<QuotaBucket> bList = new List<QuotaBucket>();
                    for (int j = 0; j < rawBuckets.Length; j++)
                    {
                        Dictionary<string, object> rb = rawBuckets[j] as Dictionary<string, object>;
                        if (rb == null) continue;
                        QuotaBucket b = new QuotaBucket();
                        b.Id = GetString(rb, "id");
                        b.Name = GetString(rb, "name");
                        b.Window = GetString(rb, "window");
                        double frac = GetDouble(rb, "remaining_fraction", 0.0);
                        b.RemainingFraction = frac;
                        int pct = (int)Math.Round(frac * 100.0);
                        if (pct < 0) pct = 0;
                        if (pct > 100) pct = 100;
                        b.Percent = pct;
                        b.ResetTimeUtc = GetString(rb, "reset_time");
                        bList.Add(b);
                    }
                    // Sort 5h before weekly
                    bList.Sort(delegate(QuotaBucket a, QuotaBucket b)
                    {
                        int oa = string.Equals(a.Window, "5h", StringComparison.OrdinalIgnoreCase) ? 0 : 1;
                        int ob = string.Equals(b.Window, "5h", StringComparison.OrdinalIgnoreCase) ? 0 : 1;
                        return oa.CompareTo(ob);
                    });
                    g.Buckets = bList;
                }
                snap.Groups.Add(g);
            }

            return snap;
        }

        private static string GetString(Dictionary<string, object> d, string key)
        {
            if (d == null || !d.ContainsKey(key) || d[key] == null) return "";
            return Convert.ToString(d[key], CultureInfo.InvariantCulture);
        }

        private static Dictionary<string, object> GetDict(Dictionary<string, object> d, string key)
        {
            if (d == null || !d.ContainsKey(key)) return null;
            return d[key] as Dictionary<string, object>;
        }

        private static double GetDouble(Dictionary<string, object> d, string key, double def)
        {
            if (d == null || !d.ContainsKey(key) || d[key] == null) return def;
            try { return Convert.ToDouble(d[key], CultureInfo.InvariantCulture); }
            catch { return def; }
        }
    }

    internal static class CodexQueryService
    {
        internal static string ResolveCodexPath(AppConfig cfg)
        {
            if (cfg != null && !string.IsNullOrEmpty(cfg.CodexPath) && File.Exists(cfg.CodexPath))
            {
                return cfg.CodexPath;
            }
            string userHome = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string[] cands = new string[]
            {
                Path.Combine(userHome, @".codex\.sandbox-bin\codex.exe"),
                Path.Combine(userHome, @".codex\plugins\.plugin-appserver\codex.exe")
            };
            for (int i = 0; i < cands.Length; i++)
            {
                if (File.Exists(cands[i])) return cands[i];
            }
            return null;
        }

        internal static QuotaGroup QueryGroup(AppConfig cfg)
        {
            string codexExe = ResolveCodexPath(cfg);
            if (string.IsNullOrEmpty(codexExe))
            {
                throw new FileNotFoundException("找不到 codex.exe: " + (cfg != null ? cfg.CodexPath : ""));
            }

            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = codexExe;
            psi.Arguments = "app-server --stdio";
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.RedirectStandardInput = true;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            psi.StandardOutputEncoding = Encoding.UTF8;
            psi.StandardErrorEncoding = Encoding.UTF8;

            if (cfg != null && !string.IsNullOrEmpty(cfg.ProxyUrl))
            {
                psi.EnvironmentVariables["HTTP_PROXY"] = cfg.ProxyUrl;
                psi.EnvironmentVariables["HTTPS_PROXY"] = cfg.ProxyUrl;
                psi.EnvironmentVariables["ALL_PROXY"] = cfg.ProxyUrl;
                psi.EnvironmentVariables["NO_PROXY"] = "localhost,127.0.0.1,::1";
            }

            JavaScriptSerializer ser = new JavaScriptSerializer();
            ser.MaxJsonLength = 4 * 1024 * 1024;
            Dictionary<string, object> rateResp = null;
            string stderrText = "";
            bool sentRateReq = false;
            AutoResetEvent doneEv = new AutoResetEvent(false);

            using (Process proc = Process.Start(psi))
            {
                Thread errThread = new Thread(delegate()
                {
                    try { stderrText = proc.StandardError.ReadToEnd(); }
                    catch { }
                });
                errThread.IsBackground = true;
                errThread.Start();

                Thread outThread = new Thread(delegate()
                {
                    try
                    {
                        string line;
                        while ((line = proc.StandardOutput.ReadLine()) != null)
                        {
                            string trimmed = line.Trim();
                            if (trimmed.Length == 0) continue;
                            Dictionary<string, object> obj = null;
                            try
                            {
                                obj = ser.DeserializeObject(trimmed) as Dictionary<string, object>;
                            }
                            catch
                            {
                                continue;
                            }
                            if (obj == null) continue;

                            int idVal;
                            if (TryGetInt(obj, "id", out idVal))
                            {
                                if (idVal == 1 && !sentRateReq)
                                {
                                    sentRateReq = true;
                                    try
                                    {
                                        proc.StandardInput.WriteLine("{\"method\":\"initialized\",\"params\":{}}");
                                        proc.StandardInput.WriteLine("{\"method\":\"account/rateLimits/read\",\"id\":2,\"params\":{}}");
                                        proc.StandardInput.Flush();
                                    }
                                    catch
                                    {
                                        break;
                                    }
                                }
                                else if (idVal == 2)
                                {
                                    rateResp = obj;
                                    try { doneEv.Set(); } catch { }
                                    break;
                                }
                            }
                        }
                    }
                    catch { }
                    finally
                    {
                        try { doneEv.Set(); } catch { }
                    }
                });
                outThread.IsBackground = true;
                outThread.Start();

                try
                {
                    proc.StandardInput.WriteLine("{\"method\":\"initialize\",\"id\":1,\"params\":{\"clientInfo\":{\"name\":\"agy-quota-tray\",\"title\":\"AGY Quota Tray\",\"version\":\"1.0.0\"}}}");
                    proc.StandardInput.Flush();

                    bool signaled = doneEv.WaitOne(25000);
                    if (!signaled && rateResp == null)
                    {
                        throw new TimeoutException("Codex 额度查询超时（25秒无响应）");
                    }
                }
                finally
                {
                    try { proc.StandardInput.Close(); } catch { }
                    try { if (!proc.HasExited) proc.Kill(); } catch { }
                    outThread.Join(1000);
                    errThread.Join(1000);
                    try { doneEv.Close(); } catch { }
                }
            }

            if (rateResp == null)
            {
                string errMsg = string.IsNullOrEmpty(stderrText) ? "codex app-server 未返回额度数据" : stderrText.Trim();
                throw new InvalidOperationException(errMsg);
            }

            Dictionary<string, object> errObj = GetDict(rateResp, "error");
            if (errObj != null)
            {
                string em = GetString(errObj, "message");
                throw new InvalidOperationException(string.IsNullOrEmpty(em) ? "Codex 返回错误" : em);
            }

            Dictionary<string, object> result = GetDict(rateResp, "result");
            Dictionary<string, object> rl = GetDict(result, "rateLimits");
            if (rl == null)
            {
                Dictionary<string, object> byId = GetDict(result, "rateLimitsByLimitId");
                if (byId != null)
                {
                    foreach (KeyValuePair<string, object> kv in byId)
                    {
                        Dictionary<string, object> cand = kv.Value as Dictionary<string, object>;
                        if (cand != null)
                        {
                            rl = cand;
                            break;
                        }
                    }
                }
            }
            if (rl == null)
            {
                throw new InvalidOperationException("Codex 响应缺少 rateLimits 字段");
            }

            List<QuotaBucket> buckets = new List<QuotaBucket>();
            AddCodexBucket(buckets, GetDict(rl, "primary"));
            AddCodexBucket(buckets, GetDict(rl, "secondary"));
            buckets.Sort(delegate(QuotaBucket a, QuotaBucket b)
            {
                int oa = string.Equals(a.Window, "5h", StringComparison.OrdinalIgnoreCase) ? 0 : 1;
                int ob = string.Equals(b.Window, "5h", StringComparison.OrdinalIgnoreCase) ? 0 : 1;
                return oa.CompareTo(ob);
            });

            string planRaw = GetString(rl, "planType");
            string planText = FormatPlanType(planRaw);
            Dictionary<string, object> rc = GetDict(result, "rateLimitResetCredits");
            long availCredits = GetLong(rc, "availableCount", 0);
            string subtitle = availCredits > 0
                ? string.Format("{0} · 免费重置券 {1} 张", planText, availCredits)
                : planText;

            QuotaGroup grp = new QuotaGroup();
            grp.Name = "Codex (GPT)";
            grp.Subtitle = subtitle;
            grp.Buckets = buckets;
            return grp;
        }

        private static void AddCodexBucket(List<QuotaBucket> list, Dictionary<string, object> d)
        {
            if (d == null) return;
            double usedPct = GetDouble(d, "usedPercent", 0.0);
            int remPct = Math.Max(0, Math.Min(100, (int)Math.Round(100.0 - usedPct)));
            long durMins = GetLong(d, "windowDurationMins", 300);
            long resetsAt = GetLong(d, "resetsAt", 0);

            QuotaBucket b = new QuotaBucket();
            b.Window = durMins <= 600 ? "5h" : "weekly";
            b.Name = b.Window == "5h" ? "5h" : "1w";
            b.Id = "codex_" + b.Window;
            b.Percent = remPct;
            b.RemainingFraction = remPct / 100.0;
            if (resetsAt > 0)
            {
                b.ResetTimeUtc = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                    .AddSeconds(resetsAt)
                    .ToString("o", CultureInfo.InvariantCulture);
            }
            list.Add(b);
        }

        private static string FormatPlanType(string plan)
        {
            if (string.IsNullOrEmpty(plan)) return "Codex 订阅";
            if (string.Equals(plan, "plus", StringComparison.OrdinalIgnoreCase)) return "ChatGPT Plus";
            if (string.Equals(plan, "pro", StringComparison.OrdinalIgnoreCase)) return "ChatGPT Pro";
            if (string.Equals(plan, "team", StringComparison.OrdinalIgnoreCase)) return "ChatGPT Team";
            if (string.Equals(plan, "enterprise", StringComparison.OrdinalIgnoreCase)) return "ChatGPT Enterprise";
            return "Codex (" + plan + ")";
        }

        private static bool TryGetInt(Dictionary<string, object> d, string key, out int val)
        {
            val = 0;
            if (d == null || !d.ContainsKey(key) || d[key] == null) return false;
            try
            {
                val = Convert.ToInt32(d[key], CultureInfo.InvariantCulture);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static long GetLong(Dictionary<string, object> d, string key, long def)
        {
            if (d == null || !d.ContainsKey(key) || d[key] == null) return def;
            try { return Convert.ToInt64(d[key], CultureInfo.InvariantCulture); }
            catch { return def; }
        }

        private static double GetDouble(Dictionary<string, object> d, string key, double def)
        {
            if (d == null || !d.ContainsKey(key) || d[key] == null) return def;
            try { return Convert.ToDouble(d[key], CultureInfo.InvariantCulture); }
            catch { return def; }
        }

        private static string GetString(Dictionary<string, object> d, string key)
        {
            if (d == null || !d.ContainsKey(key) || d[key] == null) return "";
            return Convert.ToString(d[key], CultureInfo.InvariantCulture);
        }

        private static Dictionary<string, object> GetDict(Dictionary<string, object> d, string key)
        {
            if (d == null || !d.ContainsKey(key)) return null;
            return d[key] as Dictionary<string, object>;
        }
    }


    internal static class ClaudeQueryService
    {
        private const string UsageApiUrl = "https://api.anthropic.com/api/oauth/usage";
        private const string TokenApiUrl = "https://platform.claude.com/v1/oauth/token";
        private const string OAuthClientId = "9d1c250a-e61b-44d9-88ed-5944d1962f5e";
        private const string OAuthBetaHeader = "oauth-2025-04-20";
        private const string DefaultScopes = "user:inference user:profile user:sessions:claude_code";
        private static readonly DateTime UnixEpochUtc = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        private static readonly object _credLock = new object();

        private sealed class ClaudeOAuthCredentials
        {
            internal string CredentialsPath;
            internal Dictionary<string, object> RootObj;
            internal Dictionary<string, object> OAuthObj;
            internal string AccessToken;
            internal string RefreshToken;
            internal long ExpiresAtMs;
            internal string ScopesJoined;
        }

        private static string ResolveCredentialsPath()
        {
            string cfgDir = Environment.GetEnvironmentVariable("CLAUDE_CONFIG_DIR");
            if (!string.IsNullOrEmpty(cfgDir))
            {
                string p = Path.Combine(cfgDir.Trim(), ".credentials.json");
                if (File.Exists(p)) return p;
            }
            string userHome = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            return Path.Combine(userHome, @".claude\.credentials.json");
        }

        private static ClaudeOAuthCredentials LoadCredentials()
        {
            ClaudeOAuthCredentials creds = new ClaudeOAuthCredentials();
            string path = ResolveCredentialsPath();
            if (File.Exists(path))
            {
                string raw;
                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                using (StreamReader sr = new StreamReader(fs, Encoding.UTF8))
                {
                    raw = sr.ReadToEnd();
                }

                if (!string.IsNullOrEmpty(raw))
                {
                    JavaScriptSerializer ser = new JavaScriptSerializer();
                    Dictionary<string, object> root = ser.DeserializeObject(raw) as Dictionary<string, object>;
                    Dictionary<string, object> oauth = GetDict(root, "claudeAiOauth");
                    if (oauth != null)
                    {
                        creds.CredentialsPath = path;
                        creds.RootObj = root;
                        creds.OAuthObj = oauth;
                        creds.AccessToken = GetString(oauth, "accessToken").Trim();
                        creds.RefreshToken = GetString(oauth, "refreshToken").Trim();
                        creds.ExpiresAtMs = GetLong(oauth, "expiresAt", 0L);

                        List<string> scopeList = new List<string>();
                        object scopesObj;
                        if (oauth.TryGetValue("scopes", out scopesObj) && scopesObj is object[])
                        {
                            object[] arr = (object[])scopesObj;
                            for (int i = 0; i < arr.Length; i++)
                            {
                                string sv = arr[i] != null ? Convert.ToString(arr[i], CultureInfo.InvariantCulture).Trim() : "";
                                if (sv.Length > 0) scopeList.Add(sv);
                            }
                        }
                        creds.ScopesJoined = scopeList.Count > 0 ? string.Join(" ", scopeList.ToArray()) : DefaultScopes;
                    }
                }
            }

            if (string.IsNullOrEmpty(creds.AccessToken))
            {
                string envTok = Environment.GetEnvironmentVariable("CLAUDE_CODE_OAUTH_TOKEN");
                if (!string.IsNullOrEmpty(envTok))
                {
                    creds.AccessToken = envTok.Trim();
                    creds.ScopesJoined = DefaultScopes;
                }
            }

            if (string.IsNullOrEmpty(creds.AccessToken) && string.IsNullOrEmpty(creds.RefreshToken))
            {
                throw new InvalidOperationException("未找到 Claude Code 登录凭据（请先完成 claude 登录）: " + path);
            }
            return creds;
        }

        private static void EnsureTls()
        {
            try
            {
                ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072; // TLS 1.2
            }
            catch { }
            try
            {
                ServicePointManager.SecurityProtocol |= (SecurityProtocolType)12288; // TLS 1.3
            }
            catch { }
        }

        private static WebProxy BuildProxy(AppConfig cfg)
        {
            if (cfg == null || string.IsNullOrEmpty(cfg.ProxyUrl)) return null;
            string raw = cfg.ProxyUrl.Trim();
            if (raw.Length == 0) return null;
            Uri proxyUri;
            if (Uri.TryCreate(raw, UriKind.Absolute, out proxyUri))
            {
                return new WebProxy(proxyUri.Host, proxyUri.Port);
            }
            return new WebProxy(raw);
        }

        private static string ReadWebExceptionBody(WebException wex)
        {
            if (wex == null || wex.Response == null) return "";
            try
            {
                using (Stream st = wex.Response.GetResponseStream())
                {
                    if (st == null) return "";
                    using (StreamReader sr = new StreamReader(st, Encoding.UTF8))
                    {
                        return sr.ReadToEnd();
                    }
                }
            }
            catch
            {
                return "";
            }
        }

        private static void RefreshOAuthToken(AppConfig cfg, ClaudeOAuthCredentials creds)
        {
            if (creds == null || string.IsNullOrEmpty(creds.RefreshToken))
            {
                throw new InvalidOperationException("Claude OAuth accessToken 已过期且无 refreshToken");
            }

            EnsureTls();
            JavaScriptSerializer ser = new JavaScriptSerializer();
            Dictionary<string, object> payload = new Dictionary<string, object>();
            payload["grant_type"] = "refresh_token";
            payload["refresh_token"] = creds.RefreshToken;
            payload["client_id"] = OAuthClientId;
            payload["scope"] = string.IsNullOrEmpty(creds.ScopesJoined) ? DefaultScopes : creds.ScopesJoined;
            byte[] bodyBytes = Encoding.UTF8.GetBytes(ser.Serialize(payload));

            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(TokenApiUrl);
            req.Method = "POST";
            req.Timeout = 15000;
            req.ReadWriteTimeout = 15000;
            req.KeepAlive = false;
            req.ContentType = "application/json; charset=utf-8";
            req.Accept = "application/json";
            req.UserAgent = "claude-code/2.0.0";
            req.ContentLength = bodyBytes.Length;
            WebProxy proxy = BuildProxy(cfg);
            if (proxy != null) req.Proxy = proxy;

            using (Stream reqStream = req.GetRequestStream())
            {
                reqStream.Write(bodyBytes, 0, bodyBytes.Length);
            }

            string respJson;
            try
            {
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (Stream st = resp.GetResponseStream())
                using (StreamReader sr = new StreamReader(st, Encoding.UTF8))
                {
                    respJson = sr.ReadToEnd();
                }
            }
            catch (WebException wex)
            {
                string errBody = ReadWebExceptionBody(wex);
                try { if (wex.Response != null) wex.Response.Close(); } catch { }
                throw new InvalidOperationException("Claude OAuth 刷新 Token 失败: " + wex.Message + (string.IsNullOrEmpty(errBody) ? "" : (" | " + errBody)));
            }

            Dictionary<string, object> tok = ser.DeserializeObject(respJson) as Dictionary<string, object>;
            string newAccess = GetString(tok, "access_token").Trim();
            if (string.IsNullOrEmpty(newAccess))
            {
                throw new InvalidOperationException("Claude OAuth 刷新响应缺少 access_token");
            }
            string newRefresh = GetString(tok, "refresh_token").Trim();
            double expiresInSec = GetDouble(tok, "expires_in", 0.0);
            long nowMs = (long)(DateTime.UtcNow - UnixEpochUtc).TotalMilliseconds;
            long newExpiresAt = expiresInSec > 0.0 ? (nowMs + (long)Math.Round(expiresInSec * 1000.0)) : 0L;

            creds.AccessToken = newAccess;
            if (!string.IsNullOrEmpty(newRefresh)) creds.RefreshToken = newRefresh;
            if (newExpiresAt > 0L) creds.ExpiresAtMs = newExpiresAt;

            if (!string.IsNullOrEmpty(creds.CredentialsPath) && creds.RootObj != null && creds.OAuthObj != null)
            {
                creds.OAuthObj["accessToken"] = creds.AccessToken;
                if (!string.IsNullOrEmpty(creds.RefreshToken)) creds.OAuthObj["refreshToken"] = creds.RefreshToken;
                if (creds.ExpiresAtMs > 0L) creds.OAuthObj["expiresAt"] = creds.ExpiresAtMs;
                creds.RootObj["claudeAiOauth"] = creds.OAuthObj;

                string updatedJson = ser.Serialize(creds.RootObj);
                string tmpPath = creds.CredentialsPath + ".tmp." + Guid.NewGuid().ToString("N");
                try
                {
                    File.WriteAllText(tmpPath, updatedJson, new UTF8Encoding(false));
                    File.Copy(tmpPath, creds.CredentialsPath, true);
                }
                finally
                {
                    try { if (File.Exists(tmpPath)) File.Delete(tmpPath); } catch { }
                }
            }

            AppLog.Write("INFO", "Claude Code OAuth accessToken 已自动刷新");
        }

        private static string FetchUsageJson(AppConfig cfg, string accessToken, out int statusCode)
        {
            statusCode = 0;
            EnsureTls();
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(UsageApiUrl);
            req.Method = "GET";
            req.Timeout = 15000;
            req.ReadWriteTimeout = 15000;
            req.KeepAlive = false;
            req.Accept = "application/json";
            req.UserAgent = "claude-code/2.0.0";
            req.Headers["Authorization"] = "Bearer " + accessToken;
            req.Headers["anthropic-beta"] = OAuthBetaHeader;
            WebProxy proxy = BuildProxy(cfg);
            if (proxy != null) req.Proxy = proxy;

            try
            {
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (Stream st = resp.GetResponseStream())
                using (StreamReader sr = new StreamReader(st, Encoding.UTF8))
                {
                    statusCode = (int)resp.StatusCode;
                    return sr.ReadToEnd();
                }
            }
            catch (WebException wex)
            {
                HttpWebResponse hresp = wex.Response as HttpWebResponse;
                if (hresp != null) statusCode = (int)hresp.StatusCode;
                string errBody = ReadWebExceptionBody(wex);
                try { if (wex.Response != null) wex.Response.Close(); } catch { }
                if (statusCode == 401)
                {
                    return null;
                }
                throw new InvalidOperationException("Claude HTTP /api/oauth/usage 请求失败"
                    + (statusCode > 0 ? (" (" + statusCode + ")") : "") + ": " + wex.Message
                    + (string.IsNullOrEmpty(errBody) ? "" : (" | " + errBody)));
            }
        }

        internal static QuotaGroup QueryGroup(AppConfig cfg)
        {
            string usageJson = null;
            lock (_credLock)
            {
                ClaudeOAuthCredentials creds = LoadCredentials();
                long nowMs = (long)(DateTime.UtcNow - UnixEpochUtc).TotalMilliseconds;
                bool refreshed = false;

                if (string.IsNullOrEmpty(creds.AccessToken)
                    || (creds.ExpiresAtMs > 0L && nowMs + 60000L >= creds.ExpiresAtMs))
                {
                    RefreshOAuthToken(cfg, creds);
                    refreshed = true;
                }

                int statusCode;
                usageJson = FetchUsageJson(cfg, creds.AccessToken, out statusCode);
                if (usageJson == null && statusCode == 401)
                {
                    if (!refreshed && !string.IsNullOrEmpty(creds.RefreshToken))
                    {
                        RefreshOAuthToken(cfg, creds);
                        usageJson = FetchUsageJson(cfg, creds.AccessToken, out statusCode);
                    }
                    if (usageJson == null)
                    {
                        throw new InvalidOperationException("Claude OAuth Token 失效 (HTTP 401)，请重新登录 Claude Code");
                    }
                }
            }

            return ParseUsageApiJson(usageJson);
        }

        private static QuotaGroup ParseUsageApiJson(string json)
        {
            if (string.IsNullOrEmpty(json))
            {
                throw new InvalidOperationException("Claude Code usage API 返回为空");
            }

            JavaScriptSerializer ser = new JavaScriptSerializer();
            ser.MaxJsonLength = 4 * 1024 * 1024;
            Dictionary<string, object> rateLimits = ser.DeserializeObject(json) as Dictionary<string, object>;
            if (rateLimits == null)
            {
                throw new InvalidOperationException("Claude Code usage API 返回非 JSON 对象");
            }

            Dictionary<string, object> sessionItem = null;
            Dictionary<string, object> weeklyItem = null;

            object[] rawLimits = rateLimits.ContainsKey("limits") ? rateLimits["limits"] as object[] : null;
            if (rawLimits != null)
            {
                for (int i = 0; i < rawLimits.Length; i++)
                {
                    Dictionary<string, object> item = rawLimits[i] as Dictionary<string, object>;
                    if (item == null) continue;
                    string kind = GetString(item, "kind");
                    string group = GetString(item, "group");
                    if (sessionItem == null && (string.Equals(kind, "session", StringComparison.OrdinalIgnoreCase) || string.Equals(group, "session", StringComparison.OrdinalIgnoreCase)))
                    {
                        sessionItem = item;
                    }
                    else if (string.Equals(kind, "weekly_all", StringComparison.OrdinalIgnoreCase))
                    {
                        weeklyItem = item;
                    }
                    else if (weeklyItem == null && string.Equals(group, "weekly", StringComparison.OrdinalIgnoreCase))
                    {
                        weeklyItem = item;
                    }
                }
            }

            List<QuotaBucket> buckets = new List<QuotaBucket>();
            if (sessionItem != null)
            {
                buckets.Add(BuildClaudeBucket("5h", GetDouble(sessionItem, "percent", 0.0), GetString(sessionItem, "resets_at")));
            }
            else
            {
                Dictionary<string, object> fiveHour = GetDict(rateLimits, "five_hour");
                if (fiveHour != null)
                {
                    buckets.Add(BuildClaudeBucket("5h", GetDouble(fiveHour, "utilization", 0.0), GetString(fiveHour, "resets_at")));
                }
            }

            if (weeklyItem != null)
            {
                buckets.Add(BuildClaudeBucket("weekly", GetDouble(weeklyItem, "percent", 0.0), GetString(weeklyItem, "resets_at")));
            }
            else
            {
                Dictionary<string, object> sevenDay = GetDict(rateLimits, "seven_day");
                if (sevenDay != null)
                {
                    buckets.Add(BuildClaudeBucket("weekly", GetDouble(sevenDay, "utilization", 0.0), GetString(sevenDay, "resets_at")));
                }
            }

            buckets.Sort(delegate(QuotaBucket a, QuotaBucket b)
            {
                int oa = string.Equals(a.Window, "5h", StringComparison.OrdinalIgnoreCase) ? 0 : 1;
                int ob = string.Equals(b.Window, "5h", StringComparison.OrdinalIgnoreCase) ? 0 : 1;
                return oa.CompareTo(ob);
            });

            if (buckets.Count == 0)
            {
                throw new InvalidOperationException("Claude Code 未包含 session/weekly 配额项");
            }

            Dictionary<string, object> extra = GetDict(rateLimits, "extra_usage");
            bool extraEnabled = false;
            if (extra != null && extra.ContainsKey("is_enabled") && extra["is_enabled"] is bool)
            {
                extraEnabled = (bool)extra["is_enabled"];
            }

            QuotaGroup grp = new QuotaGroup();
            grp.Name = "Claude Code";
            grp.Subtitle = extraEnabled ? "Claude Code 独立订阅 · 已开启额外用量" : "Claude Code 独立订阅";
            grp.Buckets = buckets;
            return grp;
        }

        private static QuotaBucket BuildClaudeBucket(string window, double usedPct, string resetTimeUtc)
        {
            int remPct = Math.Max(0, Math.Min(100, (int)Math.Round(100.0 - usedPct)));
            QuotaBucket b = new QuotaBucket();
            b.Window = window;
            b.Name = window == "5h" ? "5h" : "1w";
            b.Id = "claude_" + window;
            b.Percent = remPct;
            b.RemainingFraction = remPct / 100.0;
            b.ResetTimeUtc = resetTimeUtc != null ? resetTimeUtc : "";
            return b;
        }

        private static long GetLong(Dictionary<string, object> d, string key, long def)
        {
            if (d == null || !d.ContainsKey(key) || d[key] == null) return def;
            try { return Convert.ToInt64(d[key], CultureInfo.InvariantCulture); }
            catch { return def; }
        }

        private static double GetDouble(Dictionary<string, object> d, string key, double def)
        {
            if (d == null || !d.ContainsKey(key) || d[key] == null) return def;
            try { return Convert.ToDouble(d[key], CultureInfo.InvariantCulture); }
            catch { return def; }
        }

        private static string GetString(Dictionary<string, object> d, string key)
        {
            if (d == null || !d.ContainsKey(key) || d[key] == null) return "";
            return Convert.ToString(d[key], CultureInfo.InvariantCulture);
        }

        private static Dictionary<string, object> GetDict(Dictionary<string, object> d, string key)
        {
            if (d == null || !d.ContainsKey(key)) return null;
            return d[key] as Dictionary<string, object>;
        }
    }

    internal enum SysMetric
    {
        Cpu = 0,
        Mem = 1,
        Gpu = 2
    }

    internal sealed class SysProcInfo
    {
        internal int Pid;
        internal int ParentPid;
        internal string Name = "";
        internal string Path = "";
        internal string Cmd = "";
        internal string Desc = "";
        internal string Company = "";
        internal long WorkingSet;
        internal double CpuPct;
        internal double GpuPct;
        internal long GpuMem;
        internal long Created;
    }

    internal sealed class SysProcRow
    {
        internal string Name = "";
        internal int Count;
        internal double Value;
        internal double MemMB;
        internal double CpuPct;
        internal double GpuPct;
        internal long GpuMem;
        internal List<int> Ids = new List<int>();
        internal string Chain = "";
        internal string Path = "";
        internal string Cmd = "";
        internal string Desc = "";
        internal string Company = "";
    }

    internal sealed class SysMonitorSnapshot
    {
        internal double CpuPct;
        internal double MemUsedPct;
        internal double MemUsedGB;
        internal double MemTotalGB;
        internal double GpuPct;
        internal long VramUsedBytes;
        internal long VramTotalBytes;
        internal bool GpuAvailable;
        internal int ProcCount;
        internal SysMetric ActiveMetric = SysMetric.Mem;
        internal bool SplitMode;
        internal List<SysProcRow> Rows = new List<SysProcRow>();
    }

    internal sealed class GpuSampler : IDisposable
    {
        private IntPtr _q = IntPtr.Zero;
        private IntPtr _eng = IntPtr.Zero;
        private IntPtr _vramProc = IntPtr.Zero;
        private bool _ok;

        internal bool Available { get { return _ok; } }

        internal GpuSampler()
        {
            try
            {
                if (NativeMethods.PdhOpenQueryW(null, IntPtr.Zero, out _q) != 0) return;
                NativeMethods.PdhAddEnglishCounterW(_q, @"\GPU Engine(*)\Utilization Percentage", IntPtr.Zero, out _eng);
                NativeMethods.PdhAddEnglishCounterW(_q, @"\GPU Process Memory(*)\Dedicated Usage", IntPtr.Zero, out _vramProc);
                NativeMethods.PdhCollectQueryData(_q);
                _ok = true;
            }
            catch
            {
                _ok = false;
            }
        }

        private static string[] SplitName(string inst)
        {
            int p = inst.IndexOf("pid_", StringComparison.Ordinal);
            if (p < 0) return null;
            int d = p + 4;
            int e = d;
            while (e < inst.Length && char.IsDigit(inst[e])) e++;
            if (e == d) return null;
            return new string[] { inst.Substring(d, e - d), inst };
        }

        private static List<KeyValuePair<string, double>> ReadCounterArray(IntPtr counter)
        {
            List<KeyValuePair<string, double>> list = new List<KeyValuePair<string, double>>();
            if (counter == IntPtr.Zero) return list;
            uint size = 0;
            uint count = 0;
            uint st = NativeMethods.PdhGetFormattedCounterArrayW(counter, NativeMethods.PDH_FMT_DOUBLE, ref size, out count, IntPtr.Zero);
            if (st != NativeMethods.PDH_MORE_DATA || size == 0) return list;
            IntPtr buf = Marshal.AllocHGlobal((int)size);
            try
            {
                st = NativeMethods.PdhGetFormattedCounterArrayW(counter, NativeMethods.PDH_FMT_DOUBLE, ref size, out count, buf);
                if (st != 0) return list;
                int itemSize = Marshal.SizeOf(typeof(NativeMethods.PDH_FMT_COUNTERVALUE_ITEM));
                long addr = buf.ToInt64();
                for (uint i = 0; i < count; i++)
                {
                    NativeMethods.PDH_FMT_COUNTERVALUE_ITEM it = (NativeMethods.PDH_FMT_COUNTERVALUE_ITEM)Marshal.PtrToStructure(
                        (IntPtr)(addr + i * itemSize), typeof(NativeMethods.PDH_FMT_COUNTERVALUE_ITEM));
                    string nm = it.szName == IntPtr.Zero ? null : Marshal.PtrToStringUni(it.szName);
                    if (nm != null) list.Add(new KeyValuePair<string, double>(nm, it.FmtValue.doubleValue));
                }
            }
            finally
            {
                Marshal.FreeHGlobal(buf);
            }
            return list;
        }

        internal bool Sample(Dictionary<int, double> gpuPct, Dictionary<int, long> gpuMem, out double totalGpu, out long totalVram)
        {
            totalGpu = 0;
            totalVram = 0;
            if (!_ok) return false;
            if (NativeMethods.PdhCollectQueryData(_q) != 0) return false;

            Dictionary<string, double> perAdapter = new Dictionary<string, double>();
            List<KeyValuePair<string, double>> engItems = ReadCounterArray(_eng);
            for (int i = 0; i < engItems.Count; i++)
            {
                string[] parts = SplitName(engItems[i].Key);
                if (parts == null) continue;
                int pid;
                if (!int.TryParse(parts[0], out pid)) continue;
                double v = engItems[i].Value;
                if (v <= 0) continue;
                string inst = parts[1];
                int li = inst.IndexOf("_luid_", StringComparison.Ordinal);
                string ad = li > 0 ? inst.Substring(li + 6, Math.Min(9, inst.Length - li - 6)) : "";
                double cur;
                if (gpuPct.TryGetValue(pid, out cur)) gpuPct[pid] = cur + v;
                else gpuPct[pid] = v;
                if (perAdapter.TryGetValue(ad, out cur)) perAdapter[ad] = cur + v;
                else perAdapter[ad] = v;
            }
            foreach (double v in perAdapter.Values)
            {
                if (v > totalGpu) totalGpu = v;
            }
            if (totalGpu > 100) totalGpu = 100;
            List<int> keys = new List<int>(gpuPct.Keys);
            for (int i = 0; i < keys.Count; i++)
            {
                if (gpuPct[keys[i]] > 100) gpuPct[keys[i]] = 100;
            }

            List<KeyValuePair<string, double>> memItems = ReadCounterArray(_vramProc);
            for (int i = 0; i < memItems.Count; i++)
            {
                string[] parts = SplitName(memItems[i].Key);
                if (parts == null) continue;
                int pid;
                if (!int.TryParse(parts[0], out pid)) continue;
                long v = (long)memItems[i].Value;
                long cur;
                if (gpuMem.TryGetValue(pid, out cur)) gpuMem[pid] = cur + v;
                else gpuMem[pid] = v;
                totalVram += v;
            }
            return true;
        }

        public void Dispose()
        {
            if (_q != IntPtr.Zero)
            {
                try { NativeMethods.PdhCloseQuery(_q); } catch { }
                _q = IntPtr.Zero;
            }
        }
    }

    internal sealed class SystemMonitorService : IDisposable
    {
        private readonly object _lock = new object();
        private readonly GpuSampler _gpu = new GpuSampler();
        private readonly Dictionary<int, long> _prevCpu = new Dictionary<int, long>();
        private readonly Dictionary<int, DateTime> _prevAt = new Dictionary<int, DateTime>();
        private readonly Dictionary<int, string> _cmdCache = new Dictionary<int, string>();
        private readonly Dictionary<int, DateTime> _cmdAt = new Dictionary<int, DateTime>();
        private readonly Dictionary<string, string> _descCache = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _compCache = new Dictionary<string, string>();
        private readonly Dictionary<int, string> _nameCache = new Dictionary<int, string>();
        private Dictionary<int, SysProcInfo> _procs = new Dictionary<int, SysProcInfo>();

        private long _lastIdle;
        private long _lastKernel;
        private long _lastUser;
        private bool _cpuInit;
        private double _cpuPct;
        private double _totalGB;
        private double _usedGB;
        private double _usedPct;
        private long _vramTotal;
        private double _lastTotalGpu;
        private long _lastTotalVram;
        private bool _lastGpuOk;
        private int _lastProcCount;

        internal SysMonitorSnapshot Current { get; private set; }

        internal SystemMonitorService()
        {
            _vramTotal = ReadVramTotal();
            ReadCpu();
            ReadCpu();
            ReadMemory();
            Current = BuildSnapshotObject(SysMetric.Mem, false, new List<SysProcRow>());
        }

        private static long ReadVramTotal()
        {
            try
            {
                using (RegistryKey root = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\Video"))
                {
                    if (root == null) return 0;
                    long best = 0;
                    string[] guids = root.GetSubKeyNames();
                    for (int i = 0; i < guids.Length; i++)
                    {
                        using (RegistryKey k = root.OpenSubKey(guids[i] + @"\0000"))
                        {
                            if (k == null) continue;
                            long bytes = 0;
                            object qw = k.GetValue("HardwareInformation.qwMemorySize");
                            if (qw is long) bytes = (long)qw;
                            else if (qw is int) bytes = (uint)(int)qw;
                            else
                            {
                                byte[] qwb = qw as byte[];
                                if (qwb != null && qwb.Length >= 8) bytes = BitConverter.ToInt64(qwb, 0);
                            }
                            if (bytes <= 0)
                            {
                                object ms = k.GetValue("HardwareInformation.MemorySize");
                                if (ms is int) bytes = (uint)(int)ms;
                                else if (ms is byte[] && ((byte[])ms).Length >= 4) bytes = BitConverter.ToUInt32((byte[])ms, 0);
                            }
                            if (bytes > best && bytes < 1024L * 1024 * 1024 * 64) best = bytes;
                        }
                    }
                    return best;
                }
            }
            catch
            {
                return 0;
            }
        }

        private void ReadMemory()
        {
            NativeMethods.MEMORYSTATUSEX m = new NativeMethods.MEMORYSTATUSEX();
            m.dwLength = (uint)Marshal.SizeOf(typeof(NativeMethods.MEMORYSTATUSEX));
            if (NativeMethods.GlobalMemoryStatusEx(ref m) && m.ullTotalPhys > 0)
            {
                _totalGB = m.ullTotalPhys / 1073741824.0;
                _usedGB = (m.ullTotalPhys - m.ullAvailPhys) / 1073741824.0;
                _usedPct = 100.0 * (m.ullTotalPhys - m.ullAvailPhys) / m.ullTotalPhys;
            }
        }

        private void ReadCpu()
        {
            long idle, kern, user;
            if (!NativeMethods.GetSystemTimes(out idle, out kern, out user)) return;
            if (!_cpuInit)
            {
                _lastIdle = idle;
                _lastKernel = kern;
                _lastUser = user;
                _cpuInit = true;
                return;
            }
            long di = idle - _lastIdle;
            long dk = kern - _lastKernel;
            long du = user - _lastUser;
            long total = dk + du;
            if (total > 0) _cpuPct = Math.Max(0, Math.Min(100, 100.0 * (total - di) / total));
            _lastIdle = idle;
            _lastKernel = kern;
            _lastUser = user;
        }

        private string NameOf(int pid)
        {
            if (pid <= 0) return "";
            SysProcInfo pi;
            if (_procs.TryGetValue(pid, out pi)) return pi.Name;
            string cached;
            if (_nameCache.TryGetValue(pid, out cached)) return cached;
            string name = "";
            IntPtr h = NativeMethods.OpenProcess(0x1000, false, pid);
            if (h == IntPtr.Zero) h = NativeMethods.OpenProcess(0x0400, false, pid);
            if (h != IntPtr.Zero)
            {
                try
                {
                    StringBuilder sb = new StringBuilder(1024);
                    int sz = sb.Capacity;
                    if (NativeMethods.QueryFullProcessImageName(h, 0, sb, ref sz))
                    {
                        string full = sb.ToString();
                        name = full.Substring(full.LastIndexOf('\\') + 1);
                        if (name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                        {
                            name = name.Substring(0, name.Length - 4);
                        }
                    }
                }
                finally
                {
                    NativeMethods.CloseHandle(h);
                }
            }
            _nameCache[pid] = name;
            return name;
        }

        private static string ReadCmd(int pid)
        {
            IntPtr h = NativeMethods.OpenProcess(0x1000, false, pid);
            if (h == IntPtr.Zero) return "";
            IntPtr buf = IntPtr.Zero;
            try
            {
                int len = 0x8000;
                buf = Marshal.AllocHGlobal(len);
                int ret;
                if (NativeMethods.NtQueryInformationProcess(h, 60, buf, len, out ret) != 0) return "";
                int slen = (ushort)Marshal.ReadInt16(buf, 0);
                int off = IntPtr.Size == 8 ? 8 : 4;
                IntPtr sp = Marshal.ReadIntPtr(buf, off);
                if (sp == IntPtr.Zero || slen <= 0) return "";
                return Marshal.PtrToStringUni(sp, slen / 2) ?? "";
            }
            catch
            {
                return "";
            }
            finally
            {
                if (buf != IntPtr.Zero) Marshal.FreeHGlobal(buf);
                NativeMethods.CloseHandle(h);
            }
        }

        private string ChainOf(SysProcInfo p, int max)
        {
            List<string> parts = new List<string>();
            SysProcInfo cur = p;
            int guard = 0;
            while (guard++ < 12 && parts.Count < max && cur.ParentPid > 0 && cur.ParentPid != cur.Pid)
            {
                SysProcInfo pp;
                if (_procs.TryGetValue(cur.ParentPid, out pp) && pp.Created > 0 && cur.Created > 0 && pp.Created < cur.Created)
                {
                    if (pp.Name == cur.Name) { cur = pp; continue; }
                    parts.Add(pp.Name);
                    cur = pp;
                    continue;
                }
                string nm = NameOf(cur.ParentPid);
                if (!string.IsNullOrEmpty(nm) && nm != cur.Name) parts.Add(nm);
                break;
            }
            return string.Join(" ← ", parts.ToArray());
        }

        private SysProcRow MakeRow(string name, int count, List<SysProcInfo> items, SysMetric metric)
        {
            SysProcRow r = new SysProcRow { Name = name, Count = count };
            SysProcInfo big = items[0];
            for (int i = 0; i < items.Count; i++)
            {
                SysProcInfo it = items[i];
                r.MemMB += it.WorkingSet / 1048576.0;
                r.CpuPct += it.CpuPct;
                r.GpuPct += it.GpuPct;
                r.GpuMem += it.GpuMem;
                if (it.WorkingSet > big.WorkingSet) big = it;
                r.Ids.Add(it.Pid);
            }
            r.Ids.Sort();
            switch (metric)
            {
                case SysMetric.Cpu:
                    r.Value = r.CpuPct;
                    break;
                case SysMetric.Gpu:
                    r.Value = r.GpuPct > 0 ? r.GpuPct : r.GpuMem / 1048576.0;
                    break;
                default:
                    r.Value = r.MemMB;
                    break;
            }
            r.Chain = ChainOf(big, 2);
            r.Path = big.Path;
            r.Cmd = big.Cmd;
            r.Desc = big.Desc;
            r.Company = big.Company;
            return r;
        }

        private SysMonitorSnapshot BuildSnapshotObject(SysMetric metric, bool splitMode, List<SysProcRow> rows)
        {
            SysMonitorSnapshot s = new SysMonitorSnapshot();
            s.CpuPct = _cpuPct;
            s.MemUsedPct = _usedPct;
            s.MemUsedGB = _usedGB;
            s.MemTotalGB = _totalGB;
            s.GpuPct = _lastTotalGpu;
            s.VramUsedBytes = _lastTotalVram;
            s.VramTotalBytes = _vramTotal;
            s.GpuAvailable = _lastGpuOk;
            s.ProcCount = _lastProcCount;
            s.ActiveMetric = metric;
            s.SplitMode = splitMode;
            s.Rows = rows;
            return s;
        }

        internal SysMonitorSnapshot SampleLight(SysMetric metric, bool splitMode)
        {
            lock (_lock)
            {
                ReadMemory();
                ReadCpu();
                Dictionary<int, double> gp = new Dictionary<int, double>();
                Dictionary<int, long> gm = new Dictionary<int, long>();
                double tg;
                long tv;
                if (_gpu.Sample(gp, gm, out tg, out tv))
                {
                    _lastGpuOk = true;
                    _lastTotalGpu = tg;
                    _lastTotalVram = tv;
                }
                List<SysProcRow> existing = Current != null ? Current.Rows : new List<SysProcRow>();
                Current = BuildSnapshotObject(metric, splitMode, existing);
                return Current;
            }
        }

        internal SysMonitorSnapshot SampleFull(SysMetric metric, bool splitMode, bool wantDetail)
        {
            lock (_lock)
            {
                ReadMemory();
                ReadCpu();

                Dictionary<int, SysProcInfo> map = new Dictionary<int, SysProcInfo>();
                int[] pids = new int[2048];
                int need = 0;
                DateTime now = DateTime.UtcNow;

                if (NativeMethods.EnumProcesses(pids, pids.Length * 4, out need))
                {
                    int n = need / 4;
                    Dictionary<int, double> gpuPct = new Dictionary<int, double>();
                    Dictionary<int, long> gpuMem = new Dictionary<int, long>();
                    double tg;
                    long tv;
                    _lastGpuOk = _gpu.Sample(gpuPct, gpuMem, out tg, out tv);
                    _lastTotalGpu = tg;
                    _lastTotalVram = tv;

                    int pbioff = Marshal.SizeOf(typeof(NativeMethods.PROCESS_BASIC_INFORMATION));
                    IntPtr pb = Marshal.AllocHGlobal(pbioff);
                    try
                    {
                        for (int i = 0; i < n; i++)
                        {
                            int pid = pids[i];
                            if (pid <= 0) continue;
                            IntPtr h = NativeMethods.OpenProcess(0x1000, false, pid);
                            if (h == IntPtr.Zero) h = NativeMethods.OpenProcess(0x0400, false, pid);
                            if (h == IntPtr.Zero) continue;
                            try
                            {
                                SysProcInfo pi = new SysProcInfo { Pid = pid };
                                StringBuilder sb = new StringBuilder(1024);
                                int sz = sb.Capacity;
                                if (NativeMethods.QueryFullProcessImageName(h, 0, sb, ref sz))
                                {
                                    pi.Path = sb.ToString();
                                    int slash = pi.Path.LastIndexOf('\\');
                                    pi.Name = slash >= 0 ? pi.Path.Substring(slash + 1) : pi.Path;
                                    if (pi.Name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                                    {
                                        pi.Name = pi.Name.Substring(0, pi.Name.Length - 4);
                                    }
                                }
                                if (string.IsNullOrEmpty(pi.Name))
                                {
                                    try { pi.Name = Process.GetProcessById(pid).ProcessName; }
                                    catch { continue; }
                                }

                                int ret;
                                if (NativeMethods.NtQueryInformationProcess(h, 0, pb, pbioff, out ret) == 0)
                                {
                                    NativeMethods.PROCESS_BASIC_INFORMATION pbi = (NativeMethods.PROCESS_BASIC_INFORMATION)Marshal.PtrToStructure(
                                        pb, typeof(NativeMethods.PROCESS_BASIC_INFORMATION));
                                    pi.ParentPid = (int)pbi.InheritedFromUniqueProcessId.ToInt64();
                                }

                                long c, e2, k, u;
                                if (NativeMethods.GetProcessTimes(h, out c, out e2, out k, out u))
                                {
                                    pi.Created = c;
                                    long total = k + u;
                                    long prevCpu;
                                    DateTime prevT;
                                    if (_prevCpu.TryGetValue(pid, out prevCpu) && _prevAt.TryGetValue(pid, out prevT))
                                    {
                                        double wall = (now - prevT).TotalMilliseconds;
                                        if (wall > 50)
                                        {
                                            double used = (total - prevCpu) / 10000.0;
                                            pi.CpuPct = Math.Max(0, 100.0 * used / wall / Environment.ProcessorCount);
                                        }
                                    }
                                    _prevCpu[pid] = total;
                                    _prevAt[pid] = now;
                                }

                                NativeMethods.PROCESS_MEMORY_COUNTERS_EX pmc = new NativeMethods.PROCESS_MEMORY_COUNTERS_EX();
                                pmc.cb = (uint)Marshal.SizeOf(typeof(NativeMethods.PROCESS_MEMORY_COUNTERS_EX));
                                if (NativeMethods.GetProcessMemoryInfo(h, out pmc, (int)pmc.cb))
                                {
                                    pi.WorkingSet = (long)pmc.WorkingSetSize.ToUInt64();
                                }

                                double gp;
                                if (gpuPct.TryGetValue(pid, out gp)) pi.GpuPct = gp;
                                long gm;
                                if (gpuMem.TryGetValue(pid, out gm)) pi.GpuMem = gm;

                                map[pid] = pi;
                            }
                            catch { }
                            finally
                            {
                                NativeMethods.CloseHandle(h);
                            }
                        }
                    }
                    finally
                    {
                        Marshal.FreeHGlobal(pb);
                    }

                    if (wantDetail)
                    {
                        foreach (SysProcInfo pi in map.Values)
                        {
                            string cached;
                            DateTime at;
                            if (_cmdCache.TryGetValue(pi.Pid, out cached) && _cmdAt.TryGetValue(pi.Pid, out at) && (now - at).TotalSeconds < 20)
                            {
                                pi.Cmd = cached;
                            }
                            else
                            {
                                string cl = ReadCmd(pi.Pid);
                                _cmdCache[pi.Pid] = cl;
                                _cmdAt[pi.Pid] = now;
                                pi.Cmd = cl;
                            }

                            string d = "";
                            string comp = "";
                            string key = string.IsNullOrEmpty(pi.Path) ? pi.Name : pi.Path;
                            if (!_descCache.TryGetValue(key, out d))
                            {
                                d = "";
                                comp = "";
                                try
                                {
                                    if (!string.IsNullOrEmpty(pi.Path) && File.Exists(pi.Path))
                                    {
                                        FileVersionInfo fv = FileVersionInfo.GetVersionInfo(pi.Path);
                                        d = fv.FileDescription;
                                        comp = fv.CompanyName;
                                    }
                                }
                                catch { }
                                _descCache[key] = d ?? "";
                                _compCache[key] = comp ?? "";
                            }
                            else
                            {
                                string cc;
                                comp = _compCache.TryGetValue(key, out cc) ? cc : "";
                            }
                            pi.Desc = d ?? "";
                            pi.Company = comp ?? "";
                        }
                    }
                }

                _procs = map;
                _lastProcCount = map.Count;

                Dictionary<string, List<SysProcInfo>> groups = new Dictionary<string, List<SysProcInfo>>(StringComparer.OrdinalIgnoreCase);
                foreach (SysProcInfo p in map.Values)
                {
                    List<SysProcInfo> l;
                    if (!groups.TryGetValue(p.Name, out l))
                    {
                        l = new List<SysProcInfo>();
                        groups[p.Name] = l;
                    }
                    l.Add(p);
                }

                List<SysProcRow> rows = new List<SysProcRow>();
                foreach (KeyValuePair<string, List<SysProcInfo>> kv in groups)
                {
                    List<SysProcInfo> items = kv.Value;
                    if (splitMode && items.Count > 1)
                    {
                        for (int i = 0; i < items.Count; i++)
                        {
                            List<SysProcInfo> single = new List<SysProcInfo>(1);
                            single.Add(items[i]);
                            rows.Add(MakeRow(items[i].Name, 1, single, metric));
                        }
                    }
                    else
                    {
                        rows.Add(MakeRow(kv.Key, items.Count, items, metric));
                    }
                }

                rows.Sort(delegate(SysProcRow a, SysProcRow b) { return b.Value.CompareTo(a.Value); });
                if (rows.Count > 6) rows = rows.GetRange(0, 6);

                Current = BuildSnapshotObject(metric, splitMode, rows);
                return Current;
            }
        }

        public void Dispose()
        {
            _gpu.Dispose();
        }
    }

    internal class HoverCardForm : Form
    {
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int WS_EX_NOACTIVATE = 0x08000000;

        private AppConfig _cfg;
        private UsageSnapshot _snap;
        private SysMonitorSnapshot _sysSnap;
        private bool _refreshing;
        private string _errorMsg;
        private int _activeTab = 0; // 0 = quota, 1 = system monitor
        private Rectangle _btnRefreshRect = Rectangle.Empty;
        private Rectangle _btnSettingsRect = Rectangle.Empty;
        private Rectangle _closeRect = Rectangle.Empty;
        private Rectangle _tabRect0 = Rectangle.Empty;
        private Rectangle _tabRect1 = Rectangle.Empty;
        private Rectangle _miniSysRect = Rectangle.Empty;
        private Rectangle _splitPillRect = Rectangle.Empty;
        private readonly Rectangle[] _ringRects = new Rectangle[3];
        private readonly Rectangle[] _procRowRects = new Rectangle[6];
        private int _hoverTarget = 0; // 0 none, 1 refresh, 2 settings, 3 close, 4 tab0, 5 tab1, 6 miniSys, 7 splitPill
        private int _hoverProcIdx = -1;
        private int _pinProcIdx = -1;

        internal event EventHandler RefreshClicked;
        internal event EventHandler SettingsClicked;
        internal event EventHandler CloseClicked;
        internal event EventHandler TabChanged;
        internal event Action<SysMetric> MetricChanged;
        internal event EventHandler SplitToggled;
        internal event EventHandler SysRefreshClicked;

        internal int ActiveTab
        {
            get { return _activeTab; }
            set
            {
                if (_activeTab != value)
                {
                    _activeTab = value;
                    _hoverProcIdx = -1;
                    RecalcSize();
                    Invalidate();
                }
            }
        }

        internal HoverCardForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            DoubleBuffered = true;
            BackColor = MacTheme.PlatinumBg;
            Width = 404;
            Height = 380;
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE;
                return cp;
            }
        }

        internal void UpdateData(AppConfig cfg, UsageSnapshot snap, bool refreshing, string errorMsg)
        {
            _cfg = cfg;
            _snap = snap;
            _refreshing = refreshing;
            _errorMsg = errorMsg;
            RecalcSize();
            Invalidate();
        }

        internal void UpdateSystemData(SysMonitorSnapshot sysSnap)
        {
            _sysSnap = sysSnap;
            if (_activeTab == 1 || Visible)
            {
                Invalidate();
            }
        }

        private float GetDpiScale()
        {
            try
            {
                using (Graphics g = CreateGraphics())
                {
                    return Math.Max(1.0f, g.DpiX / 96.0f);
                }
            }
            catch
            {
                return 1.0f;
            }
        }

        private void RecalcSize()
        {
            float s = GetDpiScale();
            int w = (int)Math.Round(404 * s);
            // Title bar + rainbow strip + tab bar + shadow
            int baseTop = (int)Math.Round(76 * s);

            // System monitor tab height
            int sysH = baseTop
                + (int)Math.Round(102 * s) + (int)Math.Round(8 * s)
                + (int)Math.Round(226 * s) + (int)Math.Round(8 * s)
                + (int)Math.Round(78 * s) + (int)Math.Round(8 * s)
                + (int)Math.Round(46 * s);

            // Quota tab height
            int quotaH = baseTop + (int)Math.Round(20 * s); // legend line
            if (_snap != null && _snap.Groups != null && _snap.Groups.Count > 0)
            {
                for (int i = 0; i < _snap.Groups.Count; i++)
                {
                    QuotaGroup grp = _snap.Groups[i];
                    if (grp == null) continue;
                    quotaH += (int)Math.Round(28 * s);
                    if (!string.IsNullOrEmpty(grp.Subtitle)) quotaH += (int)Math.Round(15 * s);
                    int bc = grp.Buckets != null ? grp.Buckets.Count : 0;
                    quotaH += bc * (int)Math.Round(23 * s);
                    quotaH += (int)Math.Round(8 * s);
                }
            }
            else
            {
                quotaH += (int)Math.Round(68 * s);
            }
            if (!string.IsNullOrEmpty(_errorMsg))
            {
                quotaH += (int)Math.Round(34 * s);
            }
            quotaH += (int)Math.Round(46 * s); // footer buttons + bottom shadow

            Width = w;
            Height = Math.Max(quotaH, sysH);
        }

        internal void PositionAbovePoint(Point screenPt)
        {
            Screen scr = Screen.FromPoint(screenPt);
            Rectangle wa = scr.WorkingArea;
            float s = GetDpiScale();
            int pad = (int)Math.Round(8 * s);
            int gap = (int)Math.Round(36 * s);

            int x = screenPt.X - (Width / 2);
            if (x + Width > wa.Right - pad) x = wa.Right - Width - pad;
            if (x < wa.Left + pad) x = wa.Left + pad;

            int bottomAnchor = Math.Min(wa.Bottom - pad, screenPt.Y - gap);
            int y = bottomAnchor - Height;
            if (y < wa.Top + pad) y = wa.Top + pad;
            Location = new Point(x, y);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int next = 0;
            int nextProc = -1;
            if (_btnRefreshRect.Contains(e.Location)) next = 1;
            else if (_btnSettingsRect.Contains(e.Location)) next = 2;
            else if (_closeRect.Contains(e.Location)) next = 3;
            else if (_tabRect0.Contains(e.Location)) next = 4;
            else if (_tabRect1.Contains(e.Location)) next = 5;
            else if (_activeTab == 0 && _miniSysRect.Contains(e.Location)) next = 6;
            else if (_activeTab == 1 && _splitPillRect.Contains(e.Location)) next = 7;

            if (_activeTab == 1 && next == 0)
            {
                int rowCount = (_sysSnap != null && _sysSnap.Rows != null) ? Math.Min(6, _sysSnap.Rows.Count) : 0;
                for (int i = 0; i < rowCount; i++)
                {
                    if (_procRowRects[i].Contains(e.Location))
                    {
                        nextProc = i;
                        break;
                    }
                }
            }

            bool ringHover = false;
            if (_activeTab == 1)
            {
                for (int i = 0; i < 3; i++)
                {
                    if (_ringRects[i].Contains(e.Location)) { ringHover = true; break; }
                }
            }

            if (next != _hoverTarget || nextProc != _hoverProcIdx)
            {
                _hoverTarget = next;
                _hoverProcIdx = nextProc;
                Cursor = (next > 0 || ringHover || nextProc >= 0) ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoverTarget != 0 || _hoverProcIdx != -1)
            {
                _hoverTarget = 0;
                _hoverProcIdx = -1;
                Cursor = Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            if (_closeRect.Contains(e.Location))
            {
                if (CloseClicked != null) CloseClicked(this, EventArgs.Empty);
                else Hide();
                return;
            }
            if (_tabRect0.Contains(e.Location))
            {
                if (_activeTab != 0)
                {
                    _activeTab = 0;
                    _hoverProcIdx = -1;
                    RecalcSize();
                    Invalidate();
                    if (TabChanged != null) TabChanged(this, EventArgs.Empty);
                }
                return;
            }
            if (_tabRect1.Contains(e.Location) || (_activeTab == 0 && _miniSysRect.Contains(e.Location)))
            {
                if (_activeTab != 1)
                {
                    _activeTab = 1;
                    _hoverProcIdx = -1;
                    RecalcSize();
                    Invalidate();
                    if (TabChanged != null) TabChanged(this, EventArgs.Empty);
                }
                return;
            }
            if (_btnRefreshRect.Contains(e.Location))
            {
                if (_activeTab == 1)
                {
                    if (SysRefreshClicked != null) SysRefreshClicked(this, EventArgs.Empty);
                }
                else
                {
                    if (RefreshClicked != null) RefreshClicked(this, EventArgs.Empty);
                }
                return;
            }
            if (_btnSettingsRect.Contains(e.Location))
            {
                if (SettingsClicked != null) SettingsClicked(this, EventArgs.Empty);
                return;
            }
            if (_activeTab == 1)
            {
                if (_splitPillRect.Contains(e.Location))
                {
                    if (SplitToggled != null) SplitToggled(this, EventArgs.Empty);
                    return;
                }
                for (int i = 0; i < 3; i++)
                {
                    if (_ringRects[i].Contains(e.Location))
                    {
                        _pinProcIdx = -1;
                        _hoverProcIdx = -1;
                        if (MetricChanged != null) MetricChanged((SysMetric)i);
                        return;
                    }
                }
                int rowCount = (_sysSnap != null && _sysSnap.Rows != null) ? Math.Min(6, _sysSnap.Rows.Count) : 0;
                for (int i = 0; i < rowCount; i++)
                {
                    if (_procRowRects[i].Contains(e.Location))
                    {
                        _pinProcIdx = (_pinProcIdx == i) ? -1 : i;
                        Invalidate();
                        return;
                    }
                }
                _pinProcIdx = -1;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            float s = e.Graphics.DpiX / 96.0f;
            MacPalette pal = MacTheme.ResolvePalette(_cfg);
            MacTheme.RenderWithRetroPipeline(e.Graphics, Width, Height, s, _cfg, pal.PlatinumBg, delegate(Graphics og)
            {
                PaintCardContent(og, s, pal);
            });
        }

        private void PaintCardContent(Graphics g, float s, MacPalette pal)
        {
            int shadow = Math.Max(2, (int)Math.Round(3 * s));
            int bodyW = Width - shadow;
            int bodyH = Height - shadow;
            int pad = (int)Math.Round(12 * s);

            string statusTag = "未查询";
            Color tagColor = pal.MutedCharcoal;
            if (_activeTab == 1 && _sysSnap != null)
            {
                statusTag = string.Format("{0} 进程", _sysSnap.ProcCount);
                tagColor = pal.InkBlack;
            }
            else if (_refreshing)
            {
                statusTag = "刷新中...";
                tagColor = pal.RefreshBlue;
            }
            else if (!string.IsNullOrEmpty(_errorMsg))
            {
                statusTag = "异常";
                tagColor = pal.ErrorRed;
            }
            else if (_snap != null && !string.IsNullOrEmpty(_snap.UpdatedDisplay))
            {
                statusTag = _snap.UpdatedDisplay;
                tagColor = pal.InkBlack;
            }

            bool hasCodex = (_cfg != null && _cfg.EnableCodex);
            bool hasClaude = (_cfg != null && _cfg.EnableClaude);
            string cardTitle = "AGY 额度 · 系统";
            if (hasCodex && hasClaude) cardTitle = "AGY·Codex·Claude·系统";
            else if (hasCodex) cardTitle = "AGY & Codex · 系统";
            else if (hasClaude) cardTitle = "AGY & Claude · 系统";

            int y = MacTheme.DrawWindowChrome(
                g, Width, Height, s,
                cardTitle, statusTag, tagColor,
                _hoverTarget == 3, pal, out _closeRect);
            y += (int)Math.Round(6 * s);

            using (Font fGroup = new Font("Microsoft YaHei UI", 8.8f, FontStyle.Bold))
            using (Font fSub = new Font("Microsoft YaHei UI", 7.6f, FontStyle.Regular))
            using (Font fRow = new Font("Microsoft YaHei UI", 8.2f, FontStyle.Regular))
            using (Font fNum = new Font("Consolas", 8.8f, FontStyle.Bold))
            using (Font fBtn = new Font("Microsoft YaHei UI", 8.0f, FontStyle.Bold))
            using (SolidBrush brBlack = new SolidBrush(pal.InkBlack))
            using (SolidBrush brMuted = new SolidBrush(pal.MutedCharcoal))
            using (SolidBrush brWhite = new SolidBrush(pal.CardWhite))
            using (SolidBrush brTrack = new SolidBrush(pal.TrackBeige))
            using (SolidBrush brRed = new SolidBrush(pal.ErrorRed))
            using (Pen boxPen = new Pen(pal.InkBlack, Math.Max(1f, 1.2f * s)))
            {
                // Retro Macintosh mode tabs + live mini telemetry strip
                int tabH = (int)Math.Round(22 * s);
                int tabW = (int)Math.Round(76 * s);
                _tabRect0 = new Rectangle(pad, y, tabW, tabH);
                _tabRect1 = new Rectangle(pad + tabW + (int)Math.Round(5 * s), y, tabW, tabH);
                DrawMacTabButton(g, _tabRect0, "额度监控", _activeTab == 0, _hoverTarget == 4, fBtn, s, pal);
                DrawMacTabButton(g, _tabRect1, "系统资源", _activeTab == 1, _hoverTarget == 5, fBtn, s, pal);

                if (_activeTab == 0 && _sysSnap != null)
                {
                    string miniTxt = string.Format("CPU {0:N0}% · 内存 {1:N0}% · GPU {2:N0}%",
                        _sysSnap.CpuPct, _sysSnap.MemUsedPct, _sysSnap.GpuPct);
                    SizeF mSz = g.MeasureString(miniTxt, fSub);
                    int mx = bodyW - pad - (int)Math.Ceiling(mSz.Width) - (int)Math.Round(10 * s);
                    int mw = bodyW - pad - mx;
                    _miniSysRect = new Rectangle(mx, y + (int)Math.Round(2 * s), mw, tabH - (int)Math.Round(4 * s));
                    if (_hoverTarget == 6)
                    {
                        g.FillRectangle(brTrack, _miniSysRect);
                        g.DrawRectangle(boxPen, _miniSysRect);
                    }
                    using (StringFormat sfMini = new StringFormat())
                    {
                        sfMini.Alignment = StringAlignment.Center;
                        sfMini.LineAlignment = StringAlignment.Center;
                        g.DrawString(miniTxt, fSub, _hoverTarget == 6 ? brBlack : brMuted, _miniSysRect, sfMini);
                    }
                }
                else
                {
                    _miniSysRect = Rectangle.Empty;
                }

                y += tabH + (int)Math.Round(6 * s);

                if (_activeTab == 1)
                {
                    PaintSystemMonitorTab(g, y, bodyW, bodyH, pad, s, pal, fGroup, fSub, fRow, fNum, fBtn, brBlack, brMuted, brWhite, brTrack, boxPen);
                    return;
                }

                string iconDesc = _cfg != null && _cfg.IconStyle == "VerticalBars"
                    ? "托盘: 左=5小时 右=1周"
                    : (_cfg != null && _cfg.IconStyle == "DualNumbers" ? "托盘: 上=5小时 下=1周" : "托盘: 上条=5小时 下条=1周");
                g.DrawString(iconDesc + "  ·  左键点图标立即刷新", fSub, brMuted, pad, y);
                y += (int)Math.Round(19 * s);

                if (_snap != null && _snap.Groups != null && _snap.Groups.Count > 0)
                {
                    int warnPct = _cfg != null ? _cfg.WarnPercent : 50;
                    int dangerPct = _cfg != null ? _cfg.DangerPercent : 20;

                    for (int i = 0; i < _snap.Groups.Count; i++)
                    {
                        QuotaGroup grp = _snap.Groups[i];
                        if (grp == null) continue;
                        int bc = grp.Buckets != null ? grp.Buckets.Count : 0;
                        int cardH = (int)Math.Round(28 * s)
                            + (!string.IsNullOrEmpty(grp.Subtitle) ? (int)Math.Round(15 * s) : 0)
                            + bc * (int)Math.Round(23 * s);
                        int cardX = pad;
                        int cardW = bodyW - pad * 2;

                        int cardOff = Math.Max(1, (int)Math.Round(2 * s));
                        g.FillRectangle(brBlack, cardX + cardOff, y + cardOff, cardW, cardH);
                        g.FillRectangle(brWhite, cardX, y, cardW, cardH);
                        g.DrawRectangle(boxPen, cardX, y, cardW, cardH);

                        int iy = y + (int)Math.Round(6 * s);
                        int ix = cardX + (int)Math.Round(10 * s);
                        int iw = cardW - (int)Math.Round(20 * s);

                        g.DrawString(TranslateGroupName(grp.Name), fGroup, brBlack, ix, iy);
                        iy += (int)Math.Round(17 * s);

                        if (!string.IsNullOrEmpty(grp.Subtitle))
                        {
                            RectangleF subRect = new RectangleF(ix, iy, iw, 15 * s);
                            StringFormat sfEll = new StringFormat();
                            sfEll.Trimming = StringTrimming.EllipsisCharacter;
                            sfEll.FormatFlags = StringFormatFlags.NoWrap;
                            g.DrawString(grp.Subtitle, fSub, brMuted, subRect, sfEll);
                            sfEll.Dispose();
                            iy += (int)Math.Round(15 * s);
                        }

                        if (grp.Buckets != null)
                        {
                            for (int j = 0; j < grp.Buckets.Count; j++)
                            {
                                QuotaBucket b = grp.Buckets[j];
                                string winLabel = string.Equals(b.Window, "5h", StringComparison.OrdinalIgnoreCase) ? "5 小时" : "1 周";
                                g.DrawString(winLabel, fRow, brBlack, ix, iy);

                                int barX = ix + (int)Math.Round(48 * s);
                                int rightColW = (int)Math.Round(124 * s);
                                int barW = Math.Max(40, ix + iw - barX - rightColW);
                                int barH = (int)Math.Round(10 * s);
                                int barY = iy + (int)Math.Round(3 * s);

                                g.FillRectangle(brTrack, barX, barY, barW, barH);
                                Color barColor = TrayIconRenderer.GetGroupBarColor(grp.Name, b.Percent, warnPct, dangerPct, _cfg);
                                int fw = (int)Math.Round(barW * (b.Percent / 100.0));
                                if (b.Percent > 0 && fw < Math.Max(2, (int)Math.Round(3 * s))) fw = Math.Max(2, (int)Math.Round(3 * s));
                                if (fw > 0)
                                {
                                    using (SolidBrush fb = new SolidBrush(barColor))
                                    {
                                        g.FillRectangle(fb, barX, barY, fw, barH);
                                    }
                                }
                                using (Pen tickPen = new Pen(pal.InkBlack, 1f))
                                {
                                    for (int t = 1; t <= 4; t++)
                                    {
                                        int tx = barX + (int)Math.Round(barW * (t * 0.2));
                                        g.DrawLine(tickPen, tx, barY + 1, tx, barY + barH - 1);
                                    }
                                }
                                g.DrawRectangle(boxPen, barX, barY, barW, barH);

                                string pctStr = b.Percent.ToString(CultureInfo.InvariantCulture) + "%";
                                int pctX = barX + barW + (int)Math.Round(7 * s);
                                g.DrawString(pctStr, fNum, brBlack, pctX, iy);

                                string resetStr = FormatResetTime(b.ResetTimeUtc);
                                SizeF rsSize = g.MeasureString(resetStr, fSub);
                                g.DrawString(resetStr, fSub, brMuted, ix + iw - rsSize.Width, iy + (int)Math.Round(1 * s));

                                iy += (int)Math.Round(23 * s);
                            }
                        }

                        y += cardH + (int)Math.Round(8 * s);
                    }
                }
                else
                {
                    int boxH = (int)Math.Round(54 * s);
                    g.FillRectangle(brWhite, pad, y, bodyW - pad * 2, boxH);
                    g.DrawRectangle(boxPen, pad, y, bodyW - pad * 2, boxH);
                    g.DrawString(_refreshing ? "正在通过 agy /usage 获取最新额度..." : "暂无额度数据，请点击下方“立即刷新”",
                        fRow, brMuted, pad + (int)Math.Round(10 * s), y + (int)Math.Round(18 * s));
                    y += boxH + (int)Math.Round(10 * s);
                }

                if (!string.IsNullOrEmpty(_errorMsg))
                {
                    RectangleF errRect = new RectangleF(pad, y, bodyW - pad * 2, 30 * s);
                    StringFormat sfErr = new StringFormat();
                    sfErr.Trimming = StringTrimming.EllipsisCharacter;
                    g.DrawString("最近异常: " + _errorMsg, fSub, brRed, errRect, sfErr);
                    sfErr.Dispose();
                    y += (int)Math.Round(32 * s);
                }

                int footerY = bodyH - (int)Math.Round(36 * s);
                int btnH = (int)Math.Round(25 * s);
                int btnW = (int)Math.Round(92 * s);
                _btnRefreshRect = new Rectangle(pad, footerY, btnW, btnH);
                _btnSettingsRect = new Rectangle(bodyW - pad - btnW, footerY, btnW, btnH);

                DrawMacFooterButton(g, _btnRefreshRect, _refreshing ? "刷新中..." : "立即刷新", _hoverTarget == 1, fBtn, s, pal);
                DrawMacFooterButton(g, _btnSettingsRect, "基础设置", _hoverTarget == 2, fBtn, s, pal);
            }
        }

        private void PaintSystemMonitorTab(
            Graphics g, int y, int bodyW, int bodyH, int pad, float s, MacPalette pal,
            Font fGroup, Font fSub, Font fRow, Font fNum, Font fBtn,
            SolidBrush brBlack, SolidBrush brMuted, SolidBrush brWhite, SolidBrush brTrack, Pen boxPen)
        {
            SysMonitorSnapshot sys = _sysSnap ?? new SysMonitorSnapshot();
            int cardX = pad;
            int cardW = bodyW - pad * 2;
            int cardOff = Math.Max(1, (int)Math.Round(2 * s));

            // 1. Top Gauge Card (3 Mac rings + summary + split toggle)
            int gaugeCardH = (int)Math.Round(102 * s);
            g.FillRectangle(brBlack, cardX + cardOff, y + cardOff, cardW, gaugeCardH);
            g.FillRectangle(brWhite, cardX, y, cardW, gaugeCardH);
            g.DrawRectangle(boxPen, cardX, y, cardW, gaugeCardH);

            string[] labels = new string[] { "CPU", "内存", "GPU" };
            double[] vals = new double[] { sys.CpuPct, sys.MemUsedPct, sys.GpuPct };
            for (int i = 0; i < 3; i++)
            {
                int boxW = (int)Math.Round(72 * s);
                int boxH = (int)Math.Round(84 * s);
                int bx = cardX + (int)Math.Round(10 * s) + i * (int)Math.Round(76 * s);
                int by = y + (int)Math.Round(9 * s);
                _ringRects[i] = new Rectangle(bx, by, boxW, boxH);

                bool sel = ((int)sys.ActiveMetric == i);
                if (sel)
                {
                    g.FillRectangle(brTrack, bx, by, boxW, boxH);
                    g.DrawRectangle(boxPen, bx, by, boxW, boxH);
                }

                float cx = bx + boxW / 2.0f;
                float cy = by + 31.0f * s;
                float r = 20.0f * s;
                float thick = sel ? 6.2f * s : 4.8f * s;
                Color ringCol = GetMetricColor((SysMetric)i, vals[i]);
                DrawMacGaugeRing(g, cx, cy, r, thick, vals[i], ringCol, pal, s);

                string pctTxt = string.Format("{0:N0}%", vals[i]);
                SizeF pctSz = g.MeasureString(pctTxt, fNum);
                g.DrawString(pctTxt, fNum, brBlack, cx - pctSz.Width / 2.0f, cy - pctSz.Height / 2.0f);

                SizeF lblSz = g.MeasureString(labels[i], fSub);
                g.DrawString(labels[i], sel ? fGroup : fSub, sel ? brBlack : brMuted, cx - lblSz.Width / 2.0f, by + 60.0f * s);
            }

            // Right summary column inside gauge card
            int rx = cardX + (int)Math.Round(242 * s);
            int rw = cardX + cardW - rx - (int)Math.Round(10 * s);
            string summaryLine1;
            if (sys.ActiveMetric == SysMetric.Cpu)
            {
                summaryLine1 = string.Format("CPU {0:N0}% · {1}核", sys.CpuPct, Environment.ProcessorCount);
            }
            else if (sys.ActiveMetric == SysMetric.Gpu)
            {
                summaryLine1 = sys.VramTotalBytes > 0
                    ? string.Format("显存 {0:N1}/{1:N1}G", sys.VramUsedBytes / 1073741824.0, sys.VramTotalBytes / 1073741824.0)
                    : string.Format("显存 {0:N1} GB", sys.VramUsedBytes / 1073741824.0);
            }
            else
            {
                summaryLine1 = string.Format("内存 {0:N1}/{1:N1}G", sys.MemUsedGB, sys.MemTotalGB);
            }
            using (StringFormat sfRight = new StringFormat())
            {
                sfRight.Alignment = StringAlignment.Far;
                sfRight.Trimming = StringTrimming.EllipsisCharacter;
                sfRight.FormatFlags = StringFormatFlags.NoWrap;
                g.DrawString(summaryLine1, fGroup, brBlack, new RectangleF(rx, y + 12 * s, rw, 18 * s), sfRight);
                g.DrawString(string.Format("内存 {0:N0}% · GPU {1:N0}%", sys.MemUsedPct, sys.GpuPct),
                    fSub, brMuted, new RectangleF(rx, y + 34 * s, rw, 16 * s), sfRight);
            }

            int pillW = (int)Math.Round(86 * s);
            int pillH = (int)Math.Round(22 * s);
            _splitPillRect = new Rectangle(cardX + cardW - (int)Math.Round(10 * s) - pillW, y + (int)Math.Round(66 * s), pillW, pillH);
            DrawMacTabButton(g, _splitPillRect, sys.SplitMode ? "逐个进程" : "合并同名", sys.SplitMode, _hoverTarget == 7, fSub, s, pal);

            y += gaugeCardH + (int)Math.Round(8 * s);

            // 2. Process List Card (Top 6)
            int procCardH = (int)Math.Round(226 * s);
            g.FillRectangle(brBlack, cardX + cardOff, y + cardOff, cardW, procCardH);
            g.FillRectangle(brWhite, cardX, y, cardW, procCardH);
            g.DrawRectangle(boxPen, cardX, y, cardW, procCardH);

            List<SysProcRow> rows = sys.Rows ?? new List<SysProcRow>();
            double maxVal = 1.0;
            if (sys.ActiveMetric == SysMetric.Cpu) maxVal = 5.0;
            else if (sys.ActiveMetric == SysMetric.Gpu) maxVal = 1.0;
            for (int i = 0; i < rows.Count; i++)
            {
                if (rows[i].Value > maxVal) maxVal = rows[i].Value;
            }

            int showIdx = _pinProcIdx >= 0 ? _pinProcIdx : _hoverProcIdx;
            if (showIdx >= rows.Count) showIdx = -1;

            int rowH = (int)Math.Round(35 * s);
            int rowStartY = y + (int)Math.Round(8 * s);
            int ix = cardX + (int)Math.Round(10 * s);
            int iw = cardW - (int)Math.Round(20 * s);

            Color barFill = sys.ActiveMetric == SysMetric.Cpu
                ? Color.FromArgb(242, 206, 162)
                : (sys.ActiveMetric == SysMetric.Gpu ? Color.FromArgb(212, 198, 246) : Color.FromArgb(182, 214, 246));

            if (rows.Count == 0)
            {
                for (int i = 0; i < 6; i++) _procRowRects[i] = Rectangle.Empty;
                g.DrawString("正在采样系统进程资源...", fRow, brMuted, ix, rowStartY + (int)Math.Round(20 * s));
            }
            else
            {
                int count = Math.Min(6, rows.Count);
                for (int i = 0; i < 6; i++)
                {
                    if (i >= count)
                    {
                        _procRowRects[i] = Rectangle.Empty;
                        continue;
                    }
                    SysProcRow r = rows[i];
                    int ry = rowStartY + i * rowH;
                    _procRowRects[i] = new Rectangle(cardX + (int)Math.Round(4 * s), ry - (int)Math.Round(1 * s), cardW - (int)Math.Round(8 * s), rowH - (int)Math.Round(1 * s));

                    if (i == showIdx)
                    {
                        g.FillRectangle(brTrack, _procRowRects[i]);
                        g.DrawRectangle(boxPen, _procRowRects[i]);
                    }

                    int barH = (int)Math.Round(17 * s);
                    int fw = (int)Math.Round(iw * Math.Min(1.0, r.Value / maxVal));
                    if (r.Value > 0 && fw < (int)Math.Round(4 * s)) fw = (int)Math.Round(4 * s);
                    g.FillRectangle(brTrack, ix, ry, iw, barH);
                    if (fw > 0)
                    {
                        using (SolidBrush bf = new SolidBrush(barFill))
                        {
                            g.FillRectangle(bf, ix, ry, fw, barH);
                        }
                    }
                    g.DrawRectangle(boxPen, ix, ry, iw, barH);

                    string pname = r.Count > 1 ? (r.Name + "  x" + r.Count) : r.Name;
                    DrawElidedString(g, pname, fRow, brBlack, ix + (int)Math.Round(5 * s), ry + (int)Math.Round(1 * s), iw - (int)Math.Round(135 * s));

                    string rightVal;
                    if (sys.ActiveMetric == SysMetric.Cpu)
                    {
                        rightVal = string.Format("{0:N2}%   {1:N0} MB", r.CpuPct, r.MemMB);
                    }
                    else if (sys.ActiveMetric == SysMetric.Gpu)
                    {
                        rightVal = string.Format("{0:N1}%   {1}", r.GpuPct, FormatBytes(r.GpuMem));
                    }
                    else
                    {
                        double pctMem = sys.MemTotalGB > 0 ? (r.MemMB / 1024.0 / sys.MemTotalGB * 100.0) : 0;
                        rightVal = string.Format("{0}   {1:N1}%", FormatMegabytes(r.MemMB), pctMem);
                    }
                    using (StringFormat sfVal = new StringFormat())
                    {
                        sfVal.Alignment = StringAlignment.Far;
                        sfVal.FormatFlags = StringFormatFlags.NoWrap;
                        g.DrawString(rightVal, fNum, brBlack, new RectangleF(ix + iw - (int)Math.Round(150 * s), ry + (int)Math.Round(1 * s), (int)Math.Round(145 * s), barH), sfVal);
                    }

                    string sub = !string.IsNullOrEmpty(r.Chain) ? ("父级: " + r.Chain) : "父级: 未知";
                    DrawElidedString(g, sub, fSub, brMuted, ix + (int)Math.Round(3 * s), ry + (int)Math.Round(18 * s), iw - (int)Math.Round(6 * s));
                }
            }

            y += procCardH + (int)Math.Round(8 * s);

            // 3. Process Detail Card (stretch cleanly to match quota tab height)
            int footerY = bodyH - (int)Math.Round(36 * s);
            int detailCardH = Math.Max((int)Math.Round(78 * s), footerY - (int)Math.Round(10 * s) - y);
            g.FillRectangle(brBlack, cardX + cardOff, y + cardOff, cardW, detailCardH);
            g.FillRectangle(brWhite, cardX, y, cardW, detailCardH);
            g.DrawRectangle(boxPen, cardX, y, cardW, detailCardH);

            SysProcRow selRow = (showIdx >= 0 && showIdx < rows.Count) ? rows[showIdx] : null;
            int dx = cardX + (int)Math.Round(10 * s);
            int dw = cardW - (int)Math.Round(20 * s);
            int dy = y + (int)Math.Round(6 * s);
            if (selRow != null)
            {
                string titleLine = selRow.Name
                    + (string.IsNullOrEmpty(selRow.Desc) ? "" : " · " + selRow.Desc)
                    + (string.IsNullOrEmpty(selRow.Company) ? "" : " · " + selRow.Company);
                DrawElidedString(g, titleLine, fSub, brBlack, dx, dy, dw);

                List<int> shownIds = selRow.Ids.GetRange(0, Math.Min(4, selRow.Ids.Count));
                List<string> idStrs = new List<string>(shownIds.Count);
                for (int i = 0; i < shownIds.Count; i++) idStrs.Add(shownIds[i].ToString(CultureInfo.InvariantCulture));
                string pidLine = "PID " + string.Join(", ", idStrs.ToArray());
                if (selRow.Ids.Count > 4) pidLine += " …共 " + selRow.Ids.Count + " 个";
                DrawElidedString(g, pidLine, fSub, brMuted, dx, dy + (int)Math.Round(17 * s), dw);
                DrawElidedString(g, "路径: " + selRow.Path, fSub, brMuted, dx, dy + (int)Math.Round(34 * s), dw);
                DrawElidedString(g, "命令行: " + selRow.Cmd, fSub, brMuted, dx, dy + (int)Math.Round(51 * s), dw);
            }
            else
            {
                DrawElidedString(g, "悬停进程行查看详情 · 点击行固定 · 点击上方圆环切换指标", fSub, brBlack, dx, dy + (int)Math.Round(10 * s), dw);
                string gpuState = sys.GpuAvailable ? "GPU 计数器正常" : "GPU 计数器不可用";
                DrawElidedString(g, string.Format("共 {0} 个进程 · 每 2 秒自动采样 · {1}", sys.ProcCount, gpuState), fSub, brMuted, dx, dy + (int)Math.Round(34 * s), dw);
            }

            int btnH = (int)Math.Round(25 * s);
            int btnW = (int)Math.Round(92 * s);
            _btnRefreshRect = new Rectangle(pad, footerY, btnW, btnH);
            _btnSettingsRect = new Rectangle(bodyW - pad - btnW, footerY, btnW, btnH);

            DrawMacFooterButton(g, _btnRefreshRect, "刷新进程", _hoverTarget == 1, fBtn, s, pal);
            DrawMacFooterButton(g, _btnSettingsRect, "基础设置", _hoverTarget == 2, fBtn, s, pal);
        }

        private static Color GetMetricColor(SysMetric m, double pct)
        {
            if (m == SysMetric.Cpu) return Color.FromArgb(196, 132, 74);
            if (m == SysMetric.Gpu) return Color.FromArgb(124, 92, 232);
            if (pct < 70) return Color.FromArgb(46, 184, 75);
            if (pct < 85) return Color.FromArgb(229, 152, 0);
            return Color.FromArgb(220, 53, 53);
        }

        private static void DrawMacGaugeRing(Graphics g, float cx, float cy, float r, float thick, double pct, Color fillCol, MacPalette pal, float s)
        {
            float x = cx - r;
            float y = cy - r;
            float d = r * 2.0f;
            using (Pen trackPen = new Pen(pal.TrackBeige, thick))
            using (Pen rimPen = new Pen(pal.InkBlack, Math.Max(1f, 1.0f * s)))
            {
                g.DrawEllipse(trackPen, x, y, d, d);
                if (pct > 0.5)
                {
                    using (Pen valPen = new Pen(fillCol, thick))
                    {
                        g.DrawArc(valPen, x, y, d, d, -90f, (float)Math.Min(359.9, pct * 3.6));
                    }
                }
                g.DrawEllipse(rimPen, x - thick / 2.0f, y - thick / 2.0f, d + thick, d + thick);
                g.DrawEllipse(rimPen, x + thick / 2.0f, y + thick / 2.0f, d - thick, d - thick);
            }
        }

        private static void DrawMacTabButton(Graphics g, Rectangle rect, string text, bool active, bool hovered, Font font, float s, MacPalette pal)
        {
            Color bgCol = active ? pal.InkBlack : (hovered ? pal.TrackBeige : pal.CardWhite);
            Color fgCol = active ? pal.CardWhite : pal.InkBlack;
            using (SolidBrush br = new SolidBrush(bgCol))
            using (Pen pen = new Pen(pal.InkBlack, Math.Max(1.0f, 1.2f * s)))
            using (SolidBrush tx = new SolidBrush(fgCol))
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.FillRectangle(br, rect);
                g.DrawRectangle(pen, rect);
                g.DrawString(text, font, tx, rect, sf);
            }
        }

        private static void DrawElidedString(Graphics g, string text, Font f, Brush b, int x, int y, int w)
        {
            if (w <= 8) return;
            using (StringFormat sf = new StringFormat())
            {
                sf.Trimming = StringTrimming.EllipsisCharacter;
                sf.FormatFlags = StringFormatFlags.NoWrap;
                g.DrawString(text ?? "", f, b, new RectangleF(x, y, w, 17 * (f.Size / 8.0f)), sf);
            }
        }

        private static string FormatBytes(long b)
        {
            double gb = b / 1073741824.0;
            return gb >= 1.0 ? string.Format("{0:N2} GB", gb) : string.Format("{0:N0} MB", b / 1048576.0);
        }

        private static string FormatMegabytes(double mb)
        {
            return mb >= 1024.0 ? string.Format("{0:N2} GB", mb / 1024.0) : string.Format("{0:N0} MB", mb);
        }

        private static void DrawMacFooterButton(Graphics g, Rectangle rect, string text, bool hovered, Font font, float s, MacPalette pal)
        {
            Color bgCol = hovered ? pal.InkBlack : pal.CardWhite;
            Color fgCol = hovered ? pal.CardWhite : pal.InkBlack;
            using (GraphicsPath bp = TrayIconRenderer.CreateRoundRect(rect.X, rect.Y, rect.Width, rect.Height, 5f * s))
            using (SolidBrush br = new SolidBrush(bgCol))
            using (Pen pen = new Pen(pal.InkBlack, Math.Max(1.2f, 1.5f * s)))
            using (SolidBrush tx = new SolidBrush(fgCol))
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.FillPath(br, bp);
                g.DrawPath(pen, bp);
                g.DrawString(text, font, tx, rect, sf);
            }
        }

        private static string TranslateGroupName(string name)
        {
            if (string.Equals(name, "Gemini Models", StringComparison.OrdinalIgnoreCase)) return "Gemini 系列模型";
            if (string.Equals(name, "Claude and GPT models", StringComparison.OrdinalIgnoreCase)) return "Claude 与 GPT 模型";
            if (string.Equals(name, "Codex (GPT)", StringComparison.OrdinalIgnoreCase)) return "Codex (GPT 订阅)";
            if (string.Equals(name, "Claude Code", StringComparison.OrdinalIgnoreCase)) return "Claude Code 订阅";
            return name;
        }

        private static string FormatResetTime(string utcIso)
        {
            if (string.IsNullOrEmpty(utcIso)) return "";
            DateTime utc;
            if (!DateTime.TryParse(utcIso, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out utc))
            {
                return "";
            }
            TimeSpan diff = utc - DateTime.UtcNow;
            if (diff.TotalSeconds <= 0) return "即将重置";
            if (diff.TotalMinutes < 60) return ((int)Math.Ceiling(diff.TotalMinutes)).ToString(CultureInfo.InvariantCulture) + "分钟后";
            if (diff.TotalHours < 24)
            {
                int hrs = (int)diff.TotalHours;
                int mins = diff.Minutes;
                return string.Format("{0}小时{1}分后", hrs, mins);
            }
            int days = (int)diff.TotalDays;
            int remHrs = diff.Hours;
            return string.Format("{0}天{1}小时后", days, remHrs);
        }
    }

    internal sealed class WeatherSnapshot
    {
        internal string CityLabel = "南京 · 江宁";
        internal string Condition = "";
        internal double TempC = 0;
        internal double ApparentC = 0;
        internal int HumidityPct = 0;
        internal double WindKmh = 0;
        internal double MinC = 0;
        internal double MaxC = 0;
        internal int PrecipProbPct = 0;
        internal string Sunrise = "";
        internal string Sunset = "";
        internal int[] HourlyTemps = null;
        internal string[] HourlyConds = null;
        internal bool HasData = false;
        internal DateTime UpdatedUtc = DateTime.MinValue;
    }

    internal static class WeatherService
    {
        // Nanjing Jiangning District (31.953, 118.840), Open-Meteo free API (0 AI quota)
        private const string Url =
            "https://api.open-meteo.com/v1/forecast?latitude=31.953&longitude=118.840&current=temperature_2m,relative_humidity_2m,apparent_temperature,wind_speed_10m,weather_code&hourly=temperature_2m,weather_code&daily=temperature_2m_max,temperature_2m_min,sunrise,sunset,precipitation_probability_max&timezone=Asia%2FShanghai&forecast_days=1";

        internal static WeatherSnapshot Fetch(string proxyUrl)
        {
            try { ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072; } catch { }
            string json = null;
            if (!string.IsNullOrEmpty(proxyUrl))
            {
                try { json = HttpGet(Url, proxyUrl); } catch { json = null; }
            }
            if (string.IsNullOrEmpty(json))
            {
                json = HttpGet(Url, null);
            }
            if (string.IsNullOrEmpty(json)) return null;

            JavaScriptSerializer ser = new JavaScriptSerializer();
            Dictionary<string, object> root = ser.DeserializeObject(json) as Dictionary<string, object>;
            if (root == null) return null;

            WeatherSnapshot ws = new WeatherSnapshot();
            Dictionary<string, object> cur = root.ContainsKey("current") ? root["current"] as Dictionary<string, object> : null;
            if (cur != null)
            {
                if (cur.ContainsKey("temperature_2m")) ws.TempC = Convert.ToDouble(cur["temperature_2m"], CultureInfo.InvariantCulture);
                if (cur.ContainsKey("apparent_temperature")) ws.ApparentC = Convert.ToDouble(cur["apparent_temperature"], CultureInfo.InvariantCulture);
                if (cur.ContainsKey("relative_humidity_2m")) ws.HumidityPct = Convert.ToInt32(cur["relative_humidity_2m"], CultureInfo.InvariantCulture);
                if (cur.ContainsKey("wind_speed_10m")) ws.WindKmh = Convert.ToDouble(cur["wind_speed_10m"], CultureInfo.InvariantCulture);
                int code = cur.ContainsKey("weather_code") ? Convert.ToInt32(cur["weather_code"], CultureInfo.InvariantCulture) : -1;
                ws.Condition = MapWmoCode(code);
                ws.HasData = true;
            }
            Dictionary<string, object> daily = root.ContainsKey("daily") ? root["daily"] as Dictionary<string, object> : null;
            if (daily != null)
            {
                object[] maxArr = daily.ContainsKey("temperature_2m_max") ? daily["temperature_2m_max"] as object[] : null;
                object[] minArr = daily.ContainsKey("temperature_2m_min") ? daily["temperature_2m_min"] as object[] : null;
                object[] probArr = daily.ContainsKey("precipitation_probability_max") ? daily["precipitation_probability_max"] as object[] : null;
                object[] riseArr = daily.ContainsKey("sunrise") ? daily["sunrise"] as object[] : null;
                object[] setArr = daily.ContainsKey("sunset") ? daily["sunset"] as object[] : null;
                if (maxArr != null && maxArr.Length > 0 && maxArr[0] != null) ws.MaxC = Convert.ToDouble(maxArr[0], CultureInfo.InvariantCulture);
                if (minArr != null && minArr.Length > 0 && minArr[0] != null) ws.MinC = Convert.ToDouble(minArr[0], CultureInfo.InvariantCulture);
                if (probArr != null && probArr.Length > 0 && probArr[0] != null) ws.PrecipProbPct = Convert.ToInt32(probArr[0], CultureInfo.InvariantCulture);
                if (riseArr != null && riseArr.Length > 0 && riseArr[0] != null) ws.Sunrise = ExtractHHmm(riseArr[0].ToString());
                if (setArr != null && setArr.Length > 0 && setArr[0] != null) ws.Sunset = ExtractHHmm(setArr[0].ToString());
            }
            Dictionary<string, object> hourly = root.ContainsKey("hourly") ? root["hourly"] as Dictionary<string, object> : null;
            if (hourly != null)
            {
                object[] htArr = hourly.ContainsKey("temperature_2m") ? hourly["temperature_2m"] as object[] : null;
                object[] hcArr = hourly.ContainsKey("weather_code") ? hourly["weather_code"] as object[] : null;
                if (htArr != null && htArr.Length >= 24)
                {
                    ws.HourlyTemps = new int[24];
                    ws.HourlyConds = new string[24];
                    for (int i = 0; i < 24; i++)
                    {
                        ws.HourlyTemps[i] = htArr[i] != null ? (int)Math.Round(Convert.ToDouble(htArr[i], CultureInfo.InvariantCulture)) : 0;
                        int hc = (hcArr != null && i < hcArr.Length && hcArr[i] != null) ? Convert.ToInt32(hcArr[i], CultureInfo.InvariantCulture) : -1;
                        ws.HourlyConds[i] = MapWmoCode(hc);
                    }
                }
            }
            ws.UpdatedUtc = DateTime.UtcNow;
            return ws;
        }

        private static string ExtractHHmm(string iso)
        {
            if (string.IsNullOrEmpty(iso)) return "";
            int idx = iso.IndexOf('T');
            if (idx >= 0 && iso.Length >= idx + 6) return iso.Substring(idx + 1, 5);
            return iso;
        }

        private static string HttpGet(string url, string proxyUrl)
        {
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = "GET";
            req.Timeout = 8000;
            req.ReadWriteTimeout = 8000;
            req.UserAgent = "AgyQuotaTray/1.0";
            if (!string.IsNullOrEmpty(proxyUrl))
            {
                req.Proxy = new WebProxy(proxyUrl);
            }
            else
            {
                req.Proxy = null;
            }
            using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
            using (Stream st = resp.GetResponseStream())
            using (StreamReader sr = new StreamReader(st, Encoding.UTF8))
            {
                return sr.ReadToEnd();
            }
        }

        private static string MapWmoCode(int code)
        {
            if (code == 0) return "晴";
            if (code == 1 || code == 2) return "多云";
            if (code == 3) return "阴";
            if (code == 45 || code == 48) return "雾";
            if (code >= 51 && code <= 57) return "细雨";
            if ((code >= 61 && code <= 67) || (code >= 80 && code <= 82)) return "雨";
            if ((code >= 71 && code <= 77) || code == 85 || code == 86) return "雪";
            if (code >= 95 && code <= 99) return "雷雨";
            return "多云";
        }
    }

    internal class WeatherDetailForm : Form
    {
        private AppConfig _cfg;
        private WeatherSnapshot _ws;
        private Rectangle _closeRect = Rectangle.Empty;
        private Rectangle _refreshRect = Rectangle.Empty;
        private Rectangle _webRect = Rectangle.Empty;
        private int _hoverTarget = 0; // 0 none, 1 close, 2 refresh, 3 web

        internal event EventHandler RefreshRequested;

        internal WeatherDetailForm(AppConfig cfg, WeatherSnapshot ws)
        {
            _cfg = cfg;
            _ws = ws;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ShowInTaskbar = false;
            TopMost = true;
            DoubleBuffered = true;
            BackColor = MacTheme.PlatinumBg;
            float s = GetDpiScale();
            Width = (int)Math.Round(336 * s);
            Height = (int)Math.Round(268 * s);
        }

        internal void UpdateWeather(AppConfig cfg, WeatherSnapshot ws)
        {
            _cfg = cfg;
            _ws = ws;
            Invalidate();
        }

        private float GetDpiScale()
        {
            try { using (Graphics g = CreateGraphics()) { return Math.Max(1.0f, g.DpiX / 96.0f); } }
            catch { return 1.0f; }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int next = 0;
            if (_closeRect.Contains(e.Location)) next = 1;
            else if (_refreshRect.Contains(e.Location)) next = 2;
            else if (_webRect.Contains(e.Location)) next = 3;
            if (next != _hoverTarget)
            {
                _hoverTarget = next;
                Cursor = next != 0 ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button != MouseButtons.Left) return;
            if (_closeRect.Contains(e.Location)) { Close(); return; }
            if (_refreshRect.Contains(e.Location))
            {
                if (RefreshRequested != null) RefreshRequested(this, EventArgs.Empty);
                return;
            }
            if (_webRect.Contains(e.Location))
            {
                try { Process.Start("https://www.msn.cn/zh-cn/weather/forecast/in-%E6%B1%9F%E5%AE%81%E5%8C%BA,%E6%B1%9F%E8%8B%8F%E7%9C%81"); } catch { }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            float s = e.Graphics.DpiX / 96.0f;
            MacPalette pal = MacTheme.ResolvePalette(_cfg);
            MacTheme.RenderWithRetroPipeline(e.Graphics, Width, Height, s, _cfg, pal.PlatinumBg, delegate(Graphics og)
            {
                int shadow = Math.Max(2, (int)Math.Round(3 * s));
                int bodyW = Width - shadow;
                int bodyH = Height - shadow;
                int pad = (int)Math.Round(12 * s);

                string tag = (_ws != null && _ws.HasData) ? string.Format("{0:0}°C", Math.Round(_ws.TempC)) : "--";
                int y = MacTheme.DrawWindowChrome(og, Width, Height, s, "南京江宁 · 天气详情", tag, pal.InkBlack, _hoverTarget == 1, pal, out _closeRect);
                y += (int)Math.Round(10 * s);

                int cardH = bodyH - y - (int)Math.Round(42 * s);
                int off = Math.Max(1, (int)Math.Round(2 * s));
                using (SolidBrush brBlack = new SolidBrush(pal.InkBlack))
                using (SolidBrush brWhite = new SolidBrush(pal.CardWhite))
                using (SolidBrush brMuted = new SolidBrush(pal.MutedCharcoal))
                using (SolidBrush brTrack = new SolidBrush(pal.TrackBeige))
                using (Pen boxPen = new Pen(pal.InkBlack, Math.Max(1f, 1.2f * s)))
                using (Font fBig = new Font("Consolas", 18f, FontStyle.Bold))
                using (Font fTitle = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Bold))
                using (Font fRow = new Font("Microsoft YaHei UI", 8.4f, FontStyle.Regular))
                using (Font fSub = new Font("Microsoft YaHei UI", 7.6f, FontStyle.Regular))
                using (Font fBtn = new Font("Microsoft YaHei UI", 8.0f, FontStyle.Bold))
                {
                    og.FillRectangle(brBlack, pad + off, y + off, bodyW - pad * 2, cardH);
                    og.FillRectangle(brWhite, pad, y, bodyW - pad * 2, cardH);
                    og.DrawRectangle(boxPen, pad, y, bodyW - pad * 2, cardH);

                    int ix = pad + (int)Math.Round(12 * s);
                    int iy = y + (int)Math.Round(10 * s);
                    if (_ws != null && _ws.HasData)
                    {
                        og.DrawString(string.Format("{0:0.#}°C  {1}", _ws.TempC, _ws.Condition), fBig, brBlack, ix, iy);
                        iy += (int)Math.Round(34 * s);
                        og.DrawString(string.Format("今日区间: {0:0}°C ~ {1:0}°C   ·   体感: {2:0.#}°C", _ws.MinC, _ws.MaxC, _ws.ApparentC), fRow, brBlack, ix, iy);
                        iy += (int)Math.Round(24 * s);
                        og.DrawString(string.Format("相对湿度: {0}%   ·   风速: {1:0.#} km/h", _ws.HumidityPct, _ws.WindKmh), fRow, brBlack, ix, iy);
                        iy += (int)Math.Round(24 * s);
                        og.DrawString(string.Format("降水概率: {0}%   ·   日出 {1} / 日落 {2}", _ws.PrecipProbPct, _ws.Sunrise, _ws.Sunset), fRow, brBlack, ix, iy);
                        iy += (int)Math.Round(24 * s);
                        string upd = _ws.UpdatedUtc != DateTime.MinValue ? _ws.UpdatedUtc.AddHours(8).ToString("HH:mm", CultureInfo.InvariantCulture) : "--";
                        og.DrawString(string.Format("数据源: Open-Meteo (零AI额度) · 更新于 {0}", upd), fSub, brMuted, ix, iy);
                    }
                    else
                    {
                        og.DrawString("正在获取南京市江宁区实时天气...", fTitle, brMuted, ix, iy + (int)Math.Round(30 * s));
                    }

                    int fy = bodyH - (int)Math.Round(34 * s);
                    int bh = (int)Math.Round(24 * s);
                    int bw = (int)Math.Round(96 * s);
                    _refreshRect = new Rectangle(pad, fy, bw, bh);
                    _webRect = new Rectangle(bodyW - pad - bw, fy, bw, bh);
                    DrawBtn(og, _refreshRect, "刷新天气", _hoverTarget == 2, fBtn, pal, brBlack, brWhite, brTrack, boxPen);
                    DrawBtn(og, _webRect, "网页详情 ↗", _hoverTarget == 3, fBtn, pal, brBlack, brWhite, brTrack, boxPen);
                }
            });
        }

        private static void DrawBtn(Graphics g, Rectangle r, string txt, bool hovered, Font f, MacPalette pal, SolidBrush brBlack, SolidBrush brWhite, SolidBrush brTrack, Pen boxPen)
        {
            g.FillRectangle(brBlack, r.X + 2, r.Y + 2, r.Width, r.Height);
            g.FillRectangle(hovered ? brTrack : brWhite, r);
            g.DrawRectangle(boxPen, r);
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString(txt, f, brBlack, r, sf);
            }
        }
    }

    internal enum AiState { IDLE = 0, SLEEPING = 1, THINKING = 2, WORKING = 3, BUILDING = 4, ATTENTION = 5, ERROR = 6, OFFLINE = 7 }

    // All filesystem and process sampling runs on one background timer callback at a time.
    internal sealed class AiActivityMonitor : IDisposable
    {
        private readonly string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        private readonly string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        private readonly System.Threading.Timer timer;
        private readonly Action<AiState[]> publish;
        private readonly SessionTail[] logs = { new SessionTail(), new SessionTail(), new SessionTail() };
        private readonly SessionTail desktop = new SessionTail();
        private AiState[] previous = { AiState.OFFLINE, AiState.OFFLINE, AiState.OFFLINE };
        private readonly LatestFile claudeMeta, claudeLog, codexLog, geminiLog, geminiOutput;
        private int sampling;
        private volatile bool stopped;

        internal AiActivityMonitor(Action<AiState[]> changed)
        {
            string metaRoot = Path.Combine(local, "Claude-Data");
            string brain = Path.Combine(home, ".gemini", "antigravity", "brain");
            string transcriptFolder = Path.Combine(".system_generated", "logs");
            claudeMeta = new LatestFile(metaRoot, "local_*.json",
                delegate { return LatestBelow(metaRoot, "claude-code-sessions", "local_*.json", true); },
                delegate(string path) { return System.Text.RegularExpressions.Regex.IsMatch(
                    path.Substring(metaRoot.Length), @"^\\[^\\]+\\claude-code-sessions\\", System.Text.RegularExpressions.RegexOptions.IgnoreCase); });
            claudeLog = Tree(Path.Combine(home, ".claude", "projects"), "*.jsonl");
            codexLog = Tree(Path.Combine(home, ".codex", "sessions"), "rollout-*.jsonl");
            geminiLog = new LatestFile(brain, "transcript.jsonl",
                delegate { return LatestBelow(brain, transcriptFolder, "transcript.jsonl", false); },
                delegate(string path) { return System.Text.RegularExpressions.Regex.IsMatch(
                    path.Substring(brain.Length), @"^\\[^\\]+\\\.system_generated\\logs\\transcript\.jsonl$", System.Text.RegularExpressions.RegexOptions.IgnoreCase); });
            geminiOutput = new LatestFile(brain, "output.txt",
                delegate { return LatestBelow(brain, Path.Combine(".system_generated", "steps"), "output.txt", true); },
                delegate(string path) { return System.Text.RegularExpressions.Regex.IsMatch(path.Substring(brain.Length),
                    @"^\\[^\\]+\\\.system_generated\\steps\\[^\\]+\\output\.txt$", System.Text.RegularExpressions.RegexOptions.IgnoreCase); });
            publish = changed;
            timer = new System.Threading.Timer(Poll, null, 0, 900);
        }

        private static bool Running(string name)
        {
            try
            {
                Process[] matches = Process.GetProcessesByName(name);
                foreach (Process p in matches) p.Dispose();
                return matches.Length != 0;
            }
            catch { return false; }
        }

        // Skip junctions and inaccessible subdirectories independently.
        private static void Latest(string dir, string pattern, bool recursive, ref FileInfo best)
        {
            try
            {
                foreach (FileInfo file in new DirectoryInfo(dir).EnumerateFiles(pattern))
                    if (best == null || file.LastWriteTimeUtc > best.LastWriteTimeUtc) best = file;
                if (recursive)
                    foreach (DirectoryInfo sub in new DirectoryInfo(dir).EnumerateDirectories())
                        if ((sub.Attributes & FileAttributes.ReparsePoint) == 0)
                            Latest(sub.FullName, pattern, true, ref best);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        // Directory notifications only queue names. Polling still selects by mtime and
        // reads one tail per source. A periodic rescan recovers from missed notifications.
        private sealed class LatestFile : IDisposable
        {
            private readonly string root, pattern;
            private readonly Func<FileInfo> discover;
            private readonly Predicate<string> matches;
            private readonly HashSet<string> changed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            private FileSystemWatcher watcher;
            private FileInfo best;
            private DateTime nextScan;
            private bool disposed;

            internal LatestFile(string root, string pattern, Func<FileInfo> discover, Predicate<string> matches)
            {
                this.root = root; this.pattern = pattern; this.discover = discover; this.matches = matches;
            }

            private void Changed(object sender, FileSystemEventArgs e)
            {
                if (matches == null || matches(e.FullPath))
                    lock (changed) changed.Add(e.FullPath);
            }

            internal FileInfo Get(DateTime now)
            {
                string[] updates;
                bool scan;
                lock (changed)
                {
                    if (disposed) return null;
                    scan = now >= nextScan;
                    if (scan && watcher == null && Directory.Exists(root))
                    {
                        try
                        {
                            watcher = new FileSystemWatcher(root, pattern);
                            watcher.IncludeSubdirectories = true;
                            watcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size;
                            watcher.Changed += Changed; watcher.Created += Changed;
                            watcher.Renamed += delegate(object sender, RenamedEventArgs e) { Changed(sender, e); };
                            watcher.Error += delegate { lock (changed) nextScan = DateTime.MinValue; };
                            watcher.EnableRaisingEvents = true;
                        }
                        catch
                        {
                            if (watcher != null) watcher.Dispose();
                            watcher = null;
                        }
                    }
                    if (scan) nextScan = now.AddSeconds(watcher == null ? 3 : 60);
                    updates = new string[changed.Count]; changed.CopyTo(updates); changed.Clear();
                }
                if (best != null) { best.Refresh(); if (!best.Exists) scan = true; }
                if (scan) best = discover();
                foreach (string candidate in updates)
                {
                    FileInfo file = new FileInfo(candidate);
                    if (file.Exists && (best == null || file.LastWriteTimeUtc >= best.LastWriteTimeUtc)) best = file;
                }
                return best;
            }

            public void Dispose()
            {
                FileSystemWatcher old;
                lock (changed) { disposed = true; old = watcher; watcher = null; }
                if (old != null) old.Dispose();
            }
        }

        private static LatestFile Tree(string root, string pattern)
        {
            return new LatestFile(root, pattern, delegate
            {
                FileInfo best = null;
                Latest(root, pattern, true, ref best);
                return best;
            }, null);
        }

        private static FileInfo LatestBelow(string root, string subPath, string pattern, bool recursive)
        {
            FileInfo best = null;
            if (Directory.Exists(root))
                foreach (string child in Directory.EnumerateDirectories(root))
                    Latest(Path.Combine(child, subPath), pattern, recursive, ref best);
            return best;
        }

        private static DateTime Stamp(FileInfo file)
        {
            return file == null ? DateTime.MinValue : file.LastWriteTimeUtc;
        }

        private static DateTime Later(DateTime a, DateTime b) { return a > b ? a : b; }

        private AiState ReadClaude(DateTime now)
        {
            if (!Running("Claude")) return AiState.OFFLINE;
            FileInfo meta = claudeMeta.Get(now);
            FileInfo log = claudeLog.Get(now);
            desktop.Update(meta, now, true);
            logs[0].Update(log, now, false);
            DateTime last = desktop.Activity;
            AiState state = logs[0].State(now, Stamp(log), 30);
            if (last > Stamp(log) && (now - last).TotalSeconds <= 4 && (state == AiState.IDLE || state == AiState.SLEEPING))
                return AiState.THINKING;
            if (state == AiState.SLEEPING && (now - Later(Stamp(log), last)).TotalSeconds < 180) return AiState.IDLE;
            return state;
        }

        private AiState ReadCodex(DateTime now)
        {
            FileInfo log = codexLog.Get(now);
            if (!Running("codex") && (now - Stamp(log)).TotalSeconds > 15) return AiState.OFFLINE;
            logs[1].Update(log, now, false);
            return logs[1].State(now, Stamp(log), 30);
        }

        private AiState ReadGemini(DateTime now)
        {
            string ag = Path.Combine(home, ".gemini", "antigravity");
            FileInfo log = geminiLog.Get(now);
            FileInfo wal = null;
            Latest(Path.Combine(ag, "conversations"), "*.db-wal", false, ref wal);
            Latest(Path.Combine(ag, "conversations"), "*.pb", false, ref wal);
            string client = Path.Combine(local, "Google", "Gemini", "logs", "gemini.log");
            DateTime other = Later(Stamp(wal), File.Exists(client) ? File.GetLastWriteTimeUtc(client) : DateTime.MinValue);
            other = Later(other, Stamp(geminiOutput.Get(now)));
            if ((now - Later(other, Stamp(log))).TotalSeconds > 25 &&
                !Running("Antigravity") && !Running("agy") && !Running("Gemini")) return AiState.OFFLINE;
            logs[2].Update(log, now, false);
            return logs[2].State(now, Later(Stamp(log), other), 25);
        }

        private void Poll(object unused)
        {
            if (stopped || Interlocked.Exchange(ref sampling, 1) != 0) return;
            try
            {
                DateTime now = DateTime.UtcNow;
                AiState[] next = (AiState[])previous.Clone();
                try { next[0] = ReadClaude(now); } catch { next[0] = AiState.IDLE; }
                try { next[1] = ReadCodex(now); } catch { next[1] = AiState.IDLE; }
                try { next[2] = ReadGemini(now); } catch { next[2] = AiState.IDLE; }
                if (!stopped && (next[0] != previous[0] || next[1] != previous[1] || next[2] != previous[2]))
                {
                    publish(next);
                    previous = next;
                }
            }
            catch (InvalidOperationException) { } // Form handle may already be closing.
            finally { Interlocked.Exchange(ref sampling, 0); }
        }

        public void Dispose()
        {
            stopped = true; timer.Dispose();
            claudeMeta.Dispose(); claudeLog.Dispose(); codexLog.Dispose(); geminiLog.Dispose(); geminiOutput.Dispose();
        }

        private sealed class SessionTail
        {
            private readonly JavaScriptSerializer json = new JavaScriptSerializer();
            private readonly Dictionary<string, DateTime> pending = new Dictionary<string, DateTime>();
            private readonly HashSet<string> approvals = new HashSet<string>();
            private string path;
            private long offset;
            private long length;
            private DateTime stamp;
            private bool waiting, complete, active;
            private DateTime apiStarted, lastError;
            private int geminiPendingTools;
            private bool geminiBuilding;
            private readonly HashSet<string> buildCalls = new HashSet<string>();
            private readonly HashSet<string> finishedSteps = new HashSet<string>();
            private DateTime firstObserved = DateTime.MinValue;
            internal DateTime Activity;

            private static object Get(Dictionary<string, object> d, string key)
            {
                object val;
                return d != null && d.TryGetValue(key, out val) ? val : null;
            }

            private static DateTime Time(object raw, DateTime fallback)
            {
                string value = Convert.ToString(raw, CultureInfo.InvariantCulture);
                long n;
                if (long.TryParse(value, out n) && n > 0 && n < 32503680000000L)
                    return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(n < 100000000000L ? n * 1000 : n);
                DateTime dt;
                return DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out dt) ? dt : fallback;
            }

            private void Reset()
            {
                pending.Clear(); approvals.Clear(); waiting = complete = active = false;
                Activity = apiStarted = DateTime.MinValue;
                buildCalls.Clear(); finishedSteps.Clear();
                geminiBuilding = false; geminiPendingTools = 0;
            }

            internal void Update(FileInfo file, DateTime now, bool metadata)
            {
                if (file == null) { Reset(); path = null; return; }
                DateTime write = file.LastWriteTimeUtc;
                if (path == file.FullName && stamp == write && length == file.Length) return;
                if (path != file.FullName || file.Length <= length || metadata)
                {
                    Reset(); lastError = DateTime.MinValue; offset = 0;
                }
                using (FileStream stream = new FileStream(file.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                {
                    long end = stream.Length;
                    long start = Math.Max(offset, end - (metadata ? 8192 : 4 * 1024 * 1024));
                    bool partial = start > offset;
                    stream.Position = start;
                    byte[] bytes = new byte[(int)(end - start)];
                    int count = 0, n;
                    while (count < bytes.Length && (n = stream.Read(bytes, count, bytes.Length - count)) > 0) count += n;
                    if (metadata)
                    {
                        string tail = Encoding.UTF8.GetString(bytes, 0, count);
                        foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(tail,
                            @"""(?:lastActivityAt|lastTurnEdgeAt)""\s*:\s*""?([0-9TtZz:.+\-]+)"))
                            Activity = Later(Activity, Time(m.Groups[1].Value, DateTime.MinValue));
                    }
                    else
                    {
                        int first = 0;
                        for (int i = 0; i <= count; i++)
                        {
                            bool last = i == count;
                            if (!last && bytes[i] != 10) continue;
                            if (!partial && i > first)
                            {
                                try
                                {
                                    var record = json.DeserializeObject(Encoding.UTF8.GetString(bytes, first, i - first)) as Dictionary<string, object>;
                                    if (record != null) Event(record, Time(Get(record,"timestamp") ?? Get(record,"created_at"), write));
                                }
                                catch (ArgumentException) { if (last) break; }
                                catch (InvalidOperationException) { if (last) break; }
                            }
                            if (last && partial) break;
                            offset = start + i + (last ? 0 : 1);
                            first = i + 1; partial = false;
                        }
                    }
                    path = file.FullName; stamp = write; length = end;
                }
            }

            private void Event(Dictionary<string, object> record, DateTime time)
            {
                string outer = Get(record, "type") as string;
                var data = (outer == "event_msg" || outer == "response_item") ? Get(record, "payload") as Dictionary<string, object> : record;
                string type = Get(data, "type") as string;
                string status = Convert.ToString(Get(data, "status"), CultureInfo.InvariantCulture).ToUpperInvariant();
                var msg = Get(record, "message") as Dictionary<string, object>;
                object content = Get(msg, "content");
                object[] blocks = content as object[];
                bool userPrompt = type == "user" && (content is string || (blocks != null &&
                    Array.Exists(blocks, delegate(object block) { return (Get(block as Dictionary<string, object>, "type") as string) == "text"; }) &&
                    !Array.Exists(blocks, delegate(object block) { return (Get(block as Dictionary<string, object>, "type") as string) == "tool_result"; })));
                if (type == "task_started" || type == "user_message" || type == "USER_INPUT" ||
                    userPrompt)
                {
                    Reset(); lastError = DateTime.MinValue; active = true;
                }
                if (status.Contains("ERROR") || status.Contains("FAILED") || type == "error" ||
                    Get(data, "error") != null || object.Equals(Get(data, "is_error"), true)) lastError = time;
                if (type == "task_complete" || type == "turn_aborted" || type == "api-response" || type == "result" ||
                    (type == "system" && (Get(data, "subtype") as string) == "stop_hook_summary"))
                {
                    Reset(); complete = true; return;
                }
                if (type == "api-request") { complete = false; active = true; apiStarted = time; }
                if (type == "permission_request" || type == "approval_request" || type == "request_user_input")
                {
                    waiting = true; complete = false;
                }
                if (type == "permission_response" || type == "approval_response") waiting = false;
                if (Get(record, "step_index") != null)
                {
                    if (status.EndsWith("WAITING_FOR_USER", StringComparison.OrdinalIgnoreCase) ||
                        status.EndsWith("PENDING_APPROVAL", StringComparison.OrdinalIgnoreCase))
                    {
                        waiting = true; complete = false; return;
                    }
                    waiting = false;
                }
                Tool(data, time);
                if (blocks != null)
                    foreach (object item in blocks) Tool(item as Dictionary<string, object>, time);
                if ((Get(msg, "stop_reason") as string) == "end_turn")
                {
                    Reset(); complete = true;
                }
                if (type == "PLANNER_RESPONSE")
                {
                    object[] calls = Get(record, "tool_calls") as object[];
                    geminiPendingTools = calls == null ? 0 : calls.Length;
                    finishedSteps.Clear(); geminiBuilding = false;
                    complete = geminiPendingTools == 0 && status == "DONE";
                    active = !complete;
                    if (calls != null)
                        foreach (object call in calls)
                            if (IsBuildCall(call as Dictionary<string, object>)) geminiBuilding = true;
                }
                if (type == "GENERIC")
                {
                    string step = Convert.ToString(Get(record, "step_index"), CultureInfo.InvariantCulture);
                    if (status == "DONE" && geminiPendingTools > 0 && finishedSteps.Add(step)) geminiPendingTools--;
                    complete = false; active = true;
                }
            }

            private bool IsBuildCall(Dictionary<string, object> data)
            {
                string name = Get(data, "name") as string ?? "";
                object input = Get(data, "input") ?? Get(data, "args") ?? Get(data, "arguments");
                if (input is string && ((string)input).TrimStart().StartsWith("{"))
                {
                    try { input = json.DeserializeObject((string)input); }
                    catch (ArgumentException) { }
                    catch (InvalidOperationException) { }
                }
                var args = input as Dictionary<string, object>;
                string cmd = (Get(args, "command") ?? Get(args, "cmd") ?? Get(args, "CommandLine")) as string;
                return System.Text.RegularExpressions.Regex.IsMatch(name + " " + cmd,
                    @"(?i)(?<![a-z0-9])(?:build|compil(?:e|ing)|uv4|csc|make|cmake|cargo|pytest|test|flash|msbuild)(?![a-z0-9])");
            }

            private void Tool(Dictionary<string, object> data, DateTime time)
            {
                string type = Get(data, "type") as string;
                string id = (Get(data, "call_id") ?? Get(data, "tool_use_id") ?? Get(data, "id")) as string ?? "";
                if (type == "tool_use" || type == "custom_tool_call" || type == "function_call")
                {
                    apiStarted = DateTime.MinValue;
                    if (!pending.ContainsKey(id)) pending[id] = time;
                    if (IsBuildCall(data)) buildCalls.Add(id);
                    string name = Get(data, "name") as string;
                    if (name == "AskUserQuestion" || name == "request_user_input") approvals.Add(id);
                    string arguments = Get(data, "arguments") as string;
                    if (arguments != null && arguments.IndexOf("require_escalated", StringComparison.Ordinal) >= 0)
                    {
                        try
                        {
                            var args = json.DeserializeObject(arguments) as Dictionary<string, object>;
                            if ((Get(args, "sandbox_permissions") as string) == "require_escalated") approvals.Add(id);
                        }
                        catch (ArgumentException) { }
                        catch (InvalidOperationException) { }
                    }
                    complete = false;
                }
                if (type == "tool_result" || type == "custom_tool_call_output" || type == "function_call_output")
                {
                    if (object.Equals(Get(data, "is_error"), true)) lastError = time;
                    buildCalls.Remove(id); pending.Remove(id); approvals.Remove(id); active = true; complete = false;
                }
            }

            internal AiState State(DateTime now, DateTime lastWrite, int quietSeconds)
            {
                if (firstObserved == DateTime.MinValue) firstObserved = now;
                double age = (now - (lastWrite == DateTime.MinValue ? firstObserved : lastWrite)).TotalSeconds;
                if ((now - lastError).TotalSeconds <= 20) return AiState.ERROR;
                if (!complete)
                {
                    if (waiting || approvals.Count != 0) return AiState.ATTENTION;
                    bool hasTools = pending.Count != 0 || geminiPendingTools != 0;
                    if ((hasTools || apiStarted != DateTime.MinValue) && age > (quietSeconds == 25 ? 60 : 45))
                        return AiState.ATTENTION;
                    if (hasTools) return geminiBuilding || buildCalls.Count != 0 ? AiState.BUILDING : AiState.WORKING;
                    if (apiStarted != DateTime.MinValue || (lastWrite != DateTime.MinValue &&
                        age <= (active || quietSeconds == 25 ? quietSeconds : 4)))
                        return AiState.THINKING;
                }
                return age >= 180 ? AiState.SLEEPING : AiState.IDLE;
            }
        }
    }

    internal class FloatingCardForm : Form
    {
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int WS_EX_NOACTIVATE = 0x08000000;
        private const int WS_EX_LAYERED = 0x00080000;

        private AppConfig _cfg;
        private UsageSnapshot _snap;
        private WeatherSnapshot _weather;
        private bool _refreshing;
        private string _errorMsg;
        private readonly List<QuotaGroup> _groups = new List<QuotaGroup>();
        private int _currentIndex = 0;

        private bool _isHovered = false;
        private bool _closeHovered = false;
        private bool _weatherHovered = false;
        private bool _dragging = false;
        private int _anchorBottom = -1;
        private Point _dragStartScreen = Point.Empty;
        private Point _dragStartForm = Point.Empty;
        private Rectangle _closeRect = Rectangle.Empty;
        private Rectangle _weatherRect = Rectangle.Empty;

        // 0.0 = collapsed (only top card visible), 1.0 = fully expanded (all cards slid down)
        private float _expandAnim = 0f;
        // 1.0 = idle; 0.0..1.0 = CRT scan-wipe on page switch
        private float _wipeAnim = 1f;
        private bool _ledBlinkPhase = false;
        private readonly System.Windows.Forms.Timer _rotateTimer;
        private readonly System.Windows.Forms.Timer _animTimer;
        private readonly System.Windows.Forms.Timer _hoverCheckTimer;
        private readonly System.Windows.Forms.Timer _ledTimer;
        private readonly System.Windows.Forms.Timer _clockTimer;
        private readonly System.Windows.Forms.Timer _specTimer;
        private AudioSpectrumService _audioSvc;
        private readonly float[] _specLevels = new float[16];
        private readonly float[] _specCapPos = new float[16];
        private readonly float[] _specCapVel = new float[16];
        private bool _specHasActivity = false;

        internal event EventHandler CloseClicked;
        internal event EventHandler WeatherClicked;
        internal event Action<int, int> PositionChanged;

        internal void SetAudioService(AudioSpectrumService aud)
        {
            _audioSvc = aud;
        }

        private AiState[] _petStates = { AiState.OFFLINE, AiState.OFFLINE, AiState.OFFLINE };
        private readonly System.Windows.Forms.Timer _petTimer = new System.Windows.Forms.Timer();
        private int _petTick;
        private readonly Bitmap[] _petSheets = {
            LoadSheet("clawd_sheet.png"), LoadSheet("cloudling_sheet.png"), LoadSheet("byteghost_sheet.png")
        };
        private Bitmap[,,] _petFrameCache; // [pet 0..2, row 0..6, col 0..5] pre-scaled Format32bppPArgb
        private Bitmap[] _petOfflineCache; // [pet 0..2] pre-baked grayscale 0.28 alpha Format32bppPArgb
        private int _petCacheSize = 0;

        private static Bitmap LoadSheet(string name)
        {
            using (Stream stream = typeof(FloatingCardForm).Assembly.GetManifestResourceStream(name))
            {
                if (stream == null) return null;
                using (Bitmap source = new Bitmap(stream))
                    return source.Width == 384 && source.Height == 448 ? new Bitmap(source) : null;
            }
        }

        private void ClearPetFrameCache()
        {
            if (_petFrameCache != null)
            {
                for (int i = 0; i < 3; i++)
                    for (int r = 0; r < 7; r++)
                        for (int c = 0; c < 6; c++)
                            if (_petFrameCache[i, r, c] != null) _petFrameCache[i, r, c].Dispose();
                _petFrameCache = null;
            }
            if (_petOfflineCache != null)
            {
                for (int i = 0; i < 3; i++)
                    if (_petOfflineCache[i] != null) _petOfflineCache[i].Dispose();
                _petOfflineCache = null;
            }
            _petCacheSize = 0;
        }

        private void EnsurePetFrameCache(int size)
        {
            if (_petCacheSize == size && _petFrameCache != null && _petOfflineCache != null) return;
            ClearPetFrameCache();
            _petFrameCache = new Bitmap[3, 7, 6];
            _petOfflineCache = new Bitmap[3];
            _petCacheSize = size;

            using (ImageAttributes muted = new ImageAttributes())
            {
                muted.SetColorMatrix(new ColorMatrix(new float[][] {
                    new float[] {.30f,.30f,.30f,0,0}, new float[] {.59f,.59f,.59f,0,0},
                    new float[] {.11f,.11f,.11f,0,0}, new float[] {0,0,0,.28f,0}, new float[] {0,0,0,0,1}
                }));
                for (int i = 0; i < _petSheets.Length; i++)
                {
                    Bitmap sheet = _petSheets[i];
                    if (sheet == null) continue;
                    Bitmap offBmp = new Bitmap(size, size, PixelFormat.Format32bppPArgb);
                    using (Graphics g = Graphics.FromImage(offBmp))
                    {
                        g.Clear(Color.Transparent);
                        g.InterpolationMode = InterpolationMode.NearestNeighbor;
                        g.PixelOffsetMode = PixelOffsetMode.Half;
                        g.DrawImage(sheet, new Rectangle(0, 0, size, size), 0, 0, 64, 64, GraphicsUnit.Pixel, muted);
                    }
                    _petOfflineCache[i] = offBmp;

                    for (int r = 0; r < 7; r++)
                    {
                        for (int c = 0; c < 6; c++)
                        {
                            Bitmap frame = new Bitmap(size, size, PixelFormat.Format32bppPArgb);
                            using (Graphics g = Graphics.FromImage(frame))
                            {
                                g.Clear(Color.Transparent);
                                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                                g.PixelOffsetMode = PixelOffsetMode.Half;
                                g.DrawImage(sheet, new Rectangle(0, 0, size, size), c * 64, r * 64, 64, 64, GraphicsUnit.Pixel);
                            }
                            _petFrameCache[i, r, c] = frame;
                        }
                    }
                }
            }
        }

        private void PaintPets(Graphics g, int cardX, int cardW, int wy, float s)
        {
            int size = (int)Math.Round(64 * s);
            int y = wy - size + (int)Math.Round(s);
            EnsurePetFrameCache(size);
            using (SolidBrush shadow = new SolidBrush(Color.FromArgb(38, 95, 88, 80)))
            {
                for (int i = 0; i < 3; i++)
                {
                    AiState state = _petStates[i];
                    bool offline = state == AiState.OFFLINE;
                    int x = cardX + i * size + (i + 1) * (cardW - 3 * size) / 4;
                    if (!offline) g.FillEllipse(shadow, x + size / 4, wy - 3 * s, size / 2, 3 * s);
                    Bitmap bmp = offline
                        ? (_petOfflineCache != null ? _petOfflineCache[i] : null)
                        : (_petFrameCache != null ? _petFrameCache[i, (int)state, (_petTick / (state <= AiState.SLEEPING ? 2 : 1)) % 6] : null);
                    if (bmp != null) g.DrawImageUnscaled(bmp, x, y);
                }
            }
        }

        internal void SetPetStates(AiState[] states)
        {
            _petStates = states;
            UpdatePetTimer();
            if (Visible) RefreshView();
        }

        private void UpdatePetTimer()
        {
            _petTimer.Enabled = Visible;
        }

        internal FloatingCardForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            DoubleBuffered = true;
            BackColor = MacTheme.PlatinumBg;
            Width = 316;
            Height = 132;

            _rotateTimer = new System.Windows.Forms.Timer();
            _rotateTimer.Interval = 10000;
            _rotateTimer.Tick += delegate(object s, EventArgs e)
            {
                if (_isHovered || _dragging || _expandAnim > 0.01f) return;
                if (_groups.Count > 1)
                {
                    _currentIndex = (_currentIndex + 1) % _groups.Count;
                    _wipeAnim = 0f;
                    UpdateLayoutHeight();
                    _animTimer.Start();
                    RefreshView();
                }
            };
            _rotateTimer.Start();

            _animTimer = new System.Windows.Forms.Timer();
            _animTimer.Interval = 16; // ~60fps
            _animTimer.Tick += OnAnimTick;

            _hoverCheckTimer = new System.Windows.Forms.Timer();
            _hoverCheckTimer.Interval = 80;
            _hoverCheckTimer.Tick += delegate(object s, EventArgs e)
            {
                if (_dragging) return;
                if (!GetVisibleScreenBounds().Contains(Cursor.Position))
                {
                    _isHovered = false;
                    _closeHovered = false;
                    _weatherHovered = false;
                    _hoverCheckTimer.Stop();
                    _animTimer.Start();
                }
            };

            _ledTimer = new System.Windows.Forms.Timer();
            _ledTimer.Interval = 280;
            _ledTimer.Tick += delegate(object s, EventArgs e)
            {
                if (_refreshing || !string.IsNullOrEmpty(_errorMsg))
                {
                    _ledBlinkPhase = !_ledBlinkPhase;
                    RefreshView();
                }
                else if (_ledBlinkPhase)
                {
                    _ledBlinkPhase = false;
                    RefreshView();
                }
            };
            _ledTimer.Start();

            _clockTimer = new System.Windows.Forms.Timer();
            _clockTimer.Interval = 1000;
            _clockTimer.Tick += delegate(object s, EventArgs e)
            {
                if (Visible) RefreshView();
            };
            _clockTimer.Start();

            _specTimer = new System.Windows.Forms.Timer();
            _petTimer.Interval = 200;
            _petTimer.Tick += delegate { _petTick = (_petTick + 1) % 60; if (!_specHasActivity) RefreshView(); };
            VisibleChanged += delegate { if (!Disposing && !IsDisposed) UpdatePetTimer(); };
            _specTimer.Interval = 200;
            _specTimer.Tick += OnSpecTick;
            _specTimer.Start();
        }

        private void OnSpecTick(object sender, EventArgs e)
        {
            if (_audioSvc == null || !Visible)
            {
                if (_specTimer.Interval != 200) _specTimer.Interval = 200;
                return;
            }
            bool playing = _audioSvc.IsPlaying;
            bool anyActive = playing;
            if (playing)
            {
                float[] raw = _audioSvc.GetBandsCopy();
                for (int i = 0; i < 16; i++)
                {
                    float prev = _specLevels[i];
                    float v = raw[i];
                    if (v < 0f) v = 0f;
                    if (v > 15f) v = 15f;
                    _specLevels[i] = v;
                    float delta = v - prev;
                    if (v + 0.6f >= _specCapPos[i])
                    {
                        _specCapPos[i] = v + 0.6f;
                        _specCapVel[i] = (delta >= 1.2f) ? Math.Min(2.4f, 0.7f + delta * 0.35f) : 0.3f;
                    }
                    _specCapPos[i] += _specCapVel[i];
                    _specCapVel[i] -= 0.19f;
                    if (_specCapPos[i] < v + 0.4f)
                    {
                        _specCapPos[i] = v + 0.4f;
                        _specCapVel[i] = 0f;
                    }
                    if (_specCapPos[i] > 16.5f) _specCapPos[i] = 16.5f;
                    if (_specCapPos[i] > 0.25f) anyActive = true;
                }
            }
            else if (_specHasActivity)
            {
                for (int i = 0; i < 16; i++)
                {
                    _specLevels[i] *= 0.65f;
                    if (_specLevels[i] < 0.08f) _specLevels[i] = 0f;
                    _specCapPos[i] += _specCapVel[i];
                    _specCapVel[i] -= 0.18f;
                    if (_specCapPos[i] <= 0.1f) { _specCapPos[i] = 0f; _specCapVel[i] = 0f; }
                    if (_specLevels[i] > 0f || _specCapPos[i] > 0f) anyActive = true;
                }
            }
            if (anyActive || _specHasActivity)
            {
                _specHasActivity = anyActive;
                int desiredMs = anyActive ? 33 : 200;
                if (_specTimer.Interval != desiredMs) _specTimer.Interval = desiredMs;
                RefreshView();
            }
            else if (_specTimer.Interval != 200)
            {
                _specTimer.Interval = 200;
            }
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE | WS_EX_LAYERED;
                return cp;
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            RedrawLayered();
        }

        private void RefreshView()
        {
            if (IsHandleCreated && Visible)
            {
                RedrawLayered();
            }
        }

        internal void ApplyConfigLocation(AppConfig cfg)
        {
            float s = GetDpiScale();
            int w = (int)Math.Round(316 * s);
            Width = w;
            UpdateLayoutHeight();
            int gap = (int)Math.Round(7 * s);
            int collapsedH = CalcTopCardHeight(s, GetOrderedGroup(0)) + gap + CalcClockCardHeight(s);
            int fullH = Height;
            Rectangle wa = Screen.PrimaryScreen != null ? Screen.PrimaryScreen.WorkingArea : new Rectangle(0, 0, 1280, 800);
            if (cfg != null && cfg.FloatingCardX >= 0 && cfg.FloatingCardY >= 0)
            {
                int x = Math.Max(wa.Left, Math.Min(wa.Right - w, cfg.FloatingCardX));
                int collapsedTop = Math.Max(wa.Top, Math.Min(wa.Bottom - collapsedH, cfg.FloatingCardY));
                _anchorBottom = collapsedTop + collapsedH;
                Location = new Point(x, _anchorBottom - fullH);
            }
            else
            {
                int x = wa.Right - w - (int)Math.Round(24 * s);
                int collapsedTop = wa.Bottom - collapsedH - (int)Math.Round(20 * s);
                _anchorBottom = collapsedTop + collapsedH;
                Location = new Point(x, _anchorBottom - fullH);
            }
            RefreshView();
        }

        internal void UpdateData(AppConfig cfg, UsageSnapshot snap, bool refreshing, string errorMsg)
        {
            _cfg = cfg;
            _snap = snap;
            _refreshing = refreshing;
            _errorMsg = errorMsg;

            int rotSec = (cfg != null && cfg.FloatingCardRotateSeconds >= 2) ? cfg.FloatingCardRotateSeconds : 10;
            if (_rotateTimer.Interval != rotSec * 1000)
            {
                _rotateTimer.Interval = rotSec * 1000;
            }

            _groups.Clear();
            if (snap != null && snap.Groups != null)
            {
                for (int i = 0; i < snap.Groups.Count; i++)
                {
                    QuotaGroup g = snap.Groups[i];
                    if (g == null) continue;
                    // Exclude AGY Claude & GPT (opus/gpt) as requested
                    if (string.Equals(g.Name, "Claude and GPT models", StringComparison.OrdinalIgnoreCase)) continue;
                    _groups.Add(g);
                }
            }
            if (_groups.Count == 0)
            {
                _currentIndex = 0;
            }
            else if (_currentIndex >= _groups.Count)
            {
                _currentIndex = _currentIndex % _groups.Count;
            }

            UpdateLayoutHeight();
            RefreshView();
        }

        internal void UpdateWeather(WeatherSnapshot weather)
        {
            _weather = weather;
            if (Visible) RefreshView();
        }

        private float GetDpiScale()
        {
            try
            {
                using (Graphics g = CreateGraphics())
                {
                    return Math.Max(1.0f, g.DpiX / 96.0f);
                }
            }
            catch
            {
                return 1.0f;
            }
        }

        private QuotaGroup GetOrderedGroup(int slot)
        {
            if (_groups.Count == 0) return null;
            int idx = (_currentIndex + slot) % _groups.Count;
            return _groups[idx];
        }

        private int CalcTopCardHeight(float s, QuotaGroup grp)
        {
            int chromeTop = (int)Math.Round(34 * s); // title bar + rainbow strip
            int pad = (int)Math.Round(8 * s);
            int shadow = Math.Max(2, (int)Math.Round(3 * s));
            int innerH = CalcGroupInnerHeight(s, grp);
            return chromeTop + pad + innerH + pad + shadow;
        }

        private int CalcClockCardHeight(float s)
        {
            int pad = (int)Math.Round(8 * s);
            int shadow = Math.Max(2, (int)Math.Round(3 * s));
            return pad + (int)Math.Round(150 * s) + pad + shadow;
        }

        private int CalcSubCardHeight(float s, QuotaGroup grp)
        {
            int pad = (int)Math.Round(8 * s);
            int lip = (int)Math.Round(6 * s);
            int shadow = Math.Max(2, (int)Math.Round(3 * s));
            return lip + pad + CalcGroupInnerHeight(s, grp) + pad + shadow;
        }

        private int CalcGroupInnerHeight(float s, QuotaGroup grp)
        {
            if (grp == null) return (int)Math.Round(52 * s);
            int bc = (grp.Buckets != null && grp.Buckets.Count > 0) ? grp.Buckets.Count : 1;
            int h = (int)Math.Round(26 * s)
                + (!string.IsNullOrEmpty(grp.Subtitle) ? (int)Math.Round(15 * s) : 0)
                + bc * (int)Math.Round(22 * s);
            return h;
        }

        private static float EaseOutCubic(float t)
        {
            if (t <= 0f) return 0f;
            if (t >= 1f) return 1f;
            float inv = 1f - t;
            return 1f - inv * inv * inv;
        }

        private float GetSlotProgress(int slot, int count)
        {
            if (slot <= 0 || count <= 1) return 0f;
            int extra = count - 1;
            float stagger = extra > 1 ? Math.Min(0.22f, 0.45f / extra) : 0f;
            float start = (slot - 1) * stagger;
            float span = Math.Max(0.35f, 1.0f - (extra - 1) * stagger);
            float u = (_expandAnim - start) / span;
            if (u < 0f) u = 0f;
            if (u > 1f) u = 1f;
            return EaseOutCubic(u);
        }

        private static void AddMacCardRegion(Region rgn, int x, int y, int width, int height, int shadow)
        {
            int bodyW = width - shadow;
            int bodyH = height - shadow;
            rgn.Union(new Rectangle(x, y, bodyW, bodyH));
            rgn.Union(new Rectangle(x + shadow, y + shadow, bodyW, bodyH));
        }

        private int GetMaxUpwardExpandHeight(float s)
        {
            int count = Math.Max(1, _groups.Count);
            if (count <= 1) return 0;
            int gap = (int)Math.Round(7 * s);
            int totalUp = 0;
            for (int slot = 1; slot < count; slot++)
            {
                QuotaGroup subGrp = GetOrderedGroup(slot);
                totalUp += gap + CalcSubCardHeight(s, subGrp);
            }
            return totalUp;
        }

        private int GetTotalUpwardExpandHeight(float s)
        {
            int count = Math.Max(1, _groups.Count);
            if (count <= 1 || _expandAnim <= 0.001f) return 0;
            int gap = (int)Math.Round(7 * s);
            int curOffset = 0;
            int maxUp = 0;
            for (int slot = 1; slot < count; slot++)
            {
                QuotaGroup subGrp = GetOrderedGroup(slot);
                int subH = CalcSubCardHeight(s, subGrp);
                float p = GetSlotProgress(slot, count);
                int targetUp = curOffset + gap + subH;
                int curUp = (int)Math.Round(targetUp * p);
                if (curUp > maxUp) maxUp = curUp;
                curOffset = targetUp;
            }
            return maxUp;
        }

        private Rectangle GetVisibleScreenBounds()
        {
            float s = GetDpiScale();
            int gap = (int)Math.Round(7 * s);
            int collapsedH = CalcTopCardHeight(s, GetOrderedGroup(0)) + gap + CalcClockCardHeight(s);
            int curUp = GetTotalUpwardExpandHeight(s);
            int visH = curUp + collapsedH;
            return new Rectangle(Left, Top + Height - visH, Width, visH);
        }

        private void UpdateLayoutHeight()
        {
            float s = GetDpiScale();
            int w = (int)Math.Round(316 * s);
            int gap = (int)Math.Round(7 * s);
            QuotaGroup topGrp = GetOrderedGroup(0);
            int slot0H = CalcTopCardHeight(s, topGrp);
            int clockH = CalcClockCardHeight(s);
            int collapsedH = slot0H + gap + clockH;
            int maxUp = GetMaxUpwardExpandHeight(s);
            int fullH = maxUp + collapsedH;
            int nextTop = (_anchorBottom >= 0) ? (_anchorBottom - fullH) : Top;
            if (Width != w || Height != fullH || Top != nextTop)
            {
                SetBounds(Left, nextTop, w, fullH, BoundsSpecified.Y | BoundsSpecified.Size);
            }
        }

        private void OnAnimTick(object sender, EventArgs e)
        {
            bool keepRunning = false;
            float target = _isHovered ? 1f : 0f;
            float step = _isHovered ? 0.075f : 0.09f; // ~210-250ms smooth slide
            if (Math.Abs(_expandAnim - target) <= step)
            {
                _expandAnim = target;
            }
            else
            {
                _expandAnim += (_isHovered ? step : -step);
                keepRunning = true;
            }

            if (_wipeAnim < 1f)
            {
                _wipeAnim = Math.Min(1f, _wipeAnim + 0.12f); // ~135ms CRT scan-wipe
                if (_wipeAnim < 1f) keepRunning = true;
            }

            if (!keepRunning)
            {
                _animTimer.Stop();
            }

            UpdateLayoutHeight();
            RefreshView();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            if (!_isHovered)
            {
                _isHovered = true;
                _hoverCheckTimer.Start();
                _animTimer.Start();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            if (_closeRect.Contains(e.Location) || _weatherRect.Contains(e.Location)) return;
            _dragging = true;
            _dragStartScreen = Cursor.Position;
            _dragStartForm = Location;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!_isHovered)
            {
                _isHovered = true;
                _hoverCheckTimer.Start();
                _animTimer.Start();
            }
            if (_dragging)
            {
                Point cur = Cursor.Position;
                Location = new Point(
                    _dragStartForm.X + (cur.X - _dragStartScreen.X),
                    _dragStartForm.Y + (cur.Y - _dragStartScreen.Y));
                _anchorBottom = Top + Height;
                return;
            }
            bool nextClose = _closeRect.Contains(e.Location);
            bool nextWeather = _weatherRect.Contains(e.Location);
            if (nextClose != _closeHovered || nextWeather != _weatherHovered)
            {
                _closeHovered = nextClose;
                _weatherHovered = nextWeather;
                Cursor = (nextClose || nextWeather) ? Cursors.Hand : Cursors.SizeAll;
                RefreshView();
            }
            else
            {
                Cursor = (_closeHovered || _weatherHovered) ? Cursors.Hand : Cursors.SizeAll;
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (_dragging && e.Button == MouseButtons.Left)
            {
                _dragging = false;
                _anchorBottom = Top + Height;
                if (PositionChanged != null)
                {
                    float s = GetDpiScale();
                    int gap = (int)Math.Round(7 * s);
                    int collapsedH = CalcTopCardHeight(s, GetOrderedGroup(0)) + gap + CalcClockCardHeight(s);
                    PositionChanged(Left, _anchorBottom - collapsedH);
                }
                return;
            }
            if (e.Button == MouseButtons.Left && _closeRect.Contains(e.Location))
            {
                if (CloseClicked != null) CloseClicked(this, EventArgs.Empty);
                return;
            }
            if (e.Button == MouseButtons.Left && _weatherRect.Contains(e.Location))
            {
                if (WeatherClicked != null) WeatherClicked(this, EventArgs.Empty);
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Handled via UpdateLayeredWindow
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // Handled via UpdateLayeredWindow
        }

        private void RedrawLayered()
        {
            if (!IsHandleCreated || Width <= 0 || Height <= 0) return;
            float s = GetDpiScale();
            MacPalette pal = MacTheme.ResolvePalette(_cfg);

            using (Bitmap bmp = new Bitmap(Width, Height, PixelFormat.Format32bppPArgb))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.Transparent);
                    float lofi = MacTheme.GetLoFiScale(_cfg);
                    bool pixelMode = _cfg != null && _cfg.BlurMode == "Pixel";
                    if (_cfg != null && _cfg.BlurAmount > 0 && lofi < 0.995f && Width > 16 && Height > 16)
                    {
                        int lw = Math.Max(48, (int)Math.Round(Width * lofi));
                        int lh = Math.Max(48, (int)Math.Round(Height * lofi));
                        using (Bitmap off = new Bitmap(lw, lh, PixelFormat.Format32bppPArgb))
                        {
                            using (Graphics og = Graphics.FromImage(off))
                            {
                                og.Clear(Color.Transparent);
                                og.SmoothingMode = pixelMode ? SmoothingMode.None : SmoothingMode.AntiAlias;
                                og.TextRenderingHint = pixelMode ? TextRenderingHint.AntiAliasGridFit : TextRenderingHint.AntiAlias;
                                og.ScaleTransform((float)lw / Width, (float)lh / Height);
                                PaintFloatingStack(og, s, pal);
                            }
                            g.InterpolationMode = pixelMode ? InterpolationMode.NearestNeighbor : InterpolationMode.Bilinear;
                            g.PixelOffsetMode = pixelMode ? PixelOffsetMode.Half : PixelOffsetMode.HighQuality;
                            g.DrawImage(off, 0, 0, Width, Height);
                        }
                    }
                    else
                    {
                        g.SmoothingMode = SmoothingMode.AntiAlias;
                        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                        PaintFloatingStack(g, s, pal);
                    }
                    ApplyRetroOverlaysOnCards(g, s);
                }

                IntPtr screenDc = NativeMethods.GetDC(IntPtr.Zero);
                IntPtr memDc = NativeMethods.CreateCompatibleDC(screenDc);
                IntPtr hBitmap = IntPtr.Zero;
                IntPtr oldBitmap = IntPtr.Zero;
                try
                {
                    hBitmap = bmp.GetHbitmap(Color.FromArgb(0));
                    oldBitmap = NativeMethods.SelectObject(memDc, hBitmap);
                    NativeMethods.WIN32_SIZE size = new NativeMethods.WIN32_SIZE(Width, Height);
                    NativeMethods.WIN32_POINT pointSource = new NativeMethods.WIN32_POINT(0, 0);
                    NativeMethods.WIN32_POINT topPos = new NativeMethods.WIN32_POINT(Left, Top);
                    NativeMethods.BLENDFUNCTION blend = new NativeMethods.BLENDFUNCTION();
                    blend.BlendOp = 0; // AC_SRC_OVER
                    blend.BlendFlags = 0;
                    blend.SourceConstantAlpha = 255;
                    blend.AlphaFormat = 1; // AC_SRC_ALPHA
                    NativeMethods.UpdateLayeredWindow(Handle, screenDc, ref topPos, ref size, memDc, ref pointSource, 0, ref blend, 2); // ULW_ALPHA = 2
                }
                finally
                {
                    NativeMethods.ReleaseDC(IntPtr.Zero, screenDc);
                    if (hBitmap != IntPtr.Zero)
                    {
                        NativeMethods.SelectObject(memDc, oldBitmap);
                        NativeMethods.DeleteObject(hBitmap);
                    }
                    NativeMethods.DeleteDC(memDc);
                }
            }
        }

        private void PaintFloatingStack(Graphics g, float s, MacPalette pal)
        {
            int count = Math.Max(1, _groups.Count);
            QuotaGroup topGrp = GetOrderedGroup(0);
            int slot0H = CalcTopCardHeight(s, topGrp);
            int clockH = CalcClockCardHeight(s);
            int shadow = Math.Max(2, (int)Math.Round(3 * s));
            int bodyW = Width - shadow;
            int pad = (int)Math.Round(8 * s);
            int lip = (int)Math.Round(6 * s);
            int gap = (int)Math.Round(7 * s);
            int cardOff = Math.Max(1, (int)Math.Round(2 * s));
            int maxUp = GetMaxUpwardExpandHeight(s);
            int slot0Y = maxUp;
            int clockY = slot0Y + slot0H + gap;

            using (Font fGroup = new Font("Microsoft YaHei UI", 8.6f, FontStyle.Bold))
            using (Font fSub = new Font("Microsoft YaHei UI", 7.4f, FontStyle.Regular))
            using (Font fRow = new Font("Microsoft YaHei UI", 8.0f, FontStyle.Regular))
            using (Font fNum = new Font("Consolas", 8.6f, FontStyle.Bold))
            using (SolidBrush brBlack = new SolidBrush(pal.InkBlack))
            using (SolidBrush brMuted = new SolidBrush(pal.MutedCharcoal))
            using (SolidBrush brWhite = new SolidBrush(pal.CardWhite))
            using (SolidBrush brTrack = new SolidBrush(pal.TrackBeige))
            using (SolidBrush brPlat = new SolidBrush(pal.PlatinumBg))
            using (Pen boxPen = new Pen(pal.InkBlack, Math.Max(1f, 1.2f * s)))
            using (Pen framePen = new Pen(pal.InkBlack, Math.Max(1.5f, 2.0f * s)))
            {
                // 1. Draw expanded quota sub-cards sliding UPWARD from behind Slot 0 (top-most first so lower cards overlap cleanly)
                if (count > 1 && _expandAnim > 0.001f)
                {
                    int[] subYs = new int[count];
                    int[] subHs = new int[count];
                    int curOffset = 0;
                    for (int slot = 1; slot < count; slot++)
                    {
                        QuotaGroup subGrp = GetOrderedGroup(slot);
                        int subH = CalcSubCardHeight(s, subGrp);
                        float p = GetSlotProgress(slot, count);
                        int targetUp = curOffset + gap + subH;
                        subYs[slot] = slot0Y - (int)Math.Round(targetUp * p);
                        subHs[slot] = subH;
                        curOffset = targetUp;
                    }

                    for (int slot = count - 1; slot >= 1; slot--)
                    {
                        QuotaGroup subGrp = GetOrderedGroup(slot);
                        int sy = subYs[slot];
                        int sh = subHs[slot];
                        int bodyH = sh - shadow;

                        g.FillRectangle(brBlack, shadow, sy + shadow, bodyW, bodyH);
                        g.FillRectangle(brPlat, 0, sy, bodyW, bodyH);

                        using (Pen perfPen = new Pen(pal.MutedCharcoal, 1f))
                        {
                            perfPen.DashStyle = DashStyle.Dot;
                            int perfY = sy + bodyH - (int)Math.Round(4 * s);
                            g.DrawLine(perfPen, pad, perfY, bodyW - pad, perfY);
                        }

                        int cardX = pad;
                        int cardW = bodyW - pad * 2;
                        int cardY = sy + pad;
                        int cardH = CalcGroupInnerHeight(s, subGrp);
                        g.FillRectangle(brBlack, cardX + cardOff, cardY + cardOff, cardW, cardH);
                        g.FillRectangle(brWhite, cardX, cardY, cardW, cardH);
                        g.DrawRectangle(boxPen, cardX, cardY, cardW, cardH);

                        PaintGroupInner(g, subGrp, cardX, cardY, cardW, s, pal, fGroup, fSub, fRow, fNum, brBlack, brMuted, brTrack, boxPen);
                        g.DrawRectangle(framePen, 1, sy + 1, bodyW - 2, bodyH - 2);
                    }
                }

                // 2. Draw Slot 0 (top rotating quota card with Mac title bar) last so upward cards emerge from behind it
                string tag = _groups.Count > 1
                    ? string.Format("{0}/{1}", _currentIndex + 1, _groups.Count)
                    : (_refreshing ? "刷新" : "实时");
                Color tagCol = _refreshing ? pal.RefreshBlue : (!string.IsNullOrEmpty(_errorMsg) ? pal.ErrorRed : pal.InkBlack);

                g.TranslateTransform(0, slot0Y);
                int contentTop = MacTheme.DrawWindowChrome(
                    g, Width, slot0H, s,
                    "麦金塔小屏", tag, tagCol,
                    _closeHovered, pal, out _closeRect);
                _closeRect = new Rectangle(_closeRect.X, _closeRect.Y + slot0Y, _closeRect.Width, _closeRect.Height);

                int titleH = (int)Math.Round(28 * s);
                int ledSize = Math.Max(5, (int)Math.Round(6 * s));
                int ledX = _closeRect.Right + (int)Math.Round(8 * s);
                int ledY = (titleH - ledSize) / 2;
                Color ledColor = Color.FromArgb(88, 196, 92);
                if (!string.IsNullOrEmpty(_errorMsg))
                {
                    ledColor = _ledBlinkPhase ? pal.ErrorRed : Color.FromArgb(120, 32, 32);
                }
                else if (_refreshing)
                {
                    ledColor = _ledBlinkPhase ? Color.FromArgb(253, 184, 39) : pal.RefreshBlue;
                }
                using (SolidBrush ledPad = new SolidBrush(pal.PlatinumBg))
                using (SolidBrush ledBr = new SolidBrush(ledColor))
                {
                    g.FillRectangle(ledPad, ledX - 2, ledY - 2, ledSize + 4, ledSize + 4);
                    g.FillRectangle(ledBr, ledX, ledY, ledSize, ledSize);
                    g.DrawRectangle(boxPen, ledX, ledY, ledSize, ledSize);
                }

                if (_wipeAnim < 0.55f && _groups.Count > 1)
                {
                    using (Font fTag = new Font("Consolas", 8.0f, FontStyle.Bold))
                    {
                        SizeF rsz = g.MeasureString(tag, fTag);
                        int rw = (int)Math.Ceiling(rsz.Width) + (int)Math.Round(8 * s);
                        int rh = (int)Math.Round(16 * s);
                        int rx = bodyW - rw - (int)Math.Round(8 * s);
                        int ry = (titleH - rh) / 2;
                        g.FillRectangle(brBlack, rx, ry, rw, rh);
                        g.DrawString(tag, fTag, brWhite, rx + (int)Math.Round(4 * s), ry + (int)Math.Round(1 * s));
                    }
                }
                g.TranslateTransform(0, -slot0Y);

                int topCardX = pad;
                int topCardW = bodyW - pad * 2;
                int topCardY = slot0Y + contentTop + pad;
                int topCardH = CalcGroupInnerHeight(s, topGrp);

                int cCardX = pad;
                int cCardY = clockY + pad;
                int cCardW = bodyW - pad * 2;
                int clockBodyH = clockH - shadow;
                int cCardH = clockBodyH - pad * 2;

                int wx = cCardX + (int)Math.Round(14 * s);
                int ww = cCardW - (int)Math.Round(28 * s);
                int wh = (int)Math.Round(23 * s);
                int wy = cCardY + cCardH - shadow - pad - wh;
                _weatherRect = new Rectangle(wx, wy, ww, wh);
                int specTop = topCardY + (int)Math.Round(4 * s);
                int specBottom = wy - (int)Math.Round(3 * s);

                g.FillRectangle(brBlack, topCardX + cardOff, topCardY + cardOff, topCardW, topCardH);
                g.FillRectangle(brWhite, topCardX, topCardY, topCardW, topCardH);
                g.DrawRectangle(boxPen, topCardX, topCardY, topCardW, topCardH);

                if (_specHasActivity)
                {
                    GraphicsState savedClip = g.Save();
                    g.IntersectClip(new Rectangle(topCardX + 1, topCardY + 1, topCardW - 2, topCardH - 2));
                    PaintCrossCardSpectrum(g, wx, ww, specTop, specBottom, s, pal, true);
                    g.Restore(savedClip);
                }

                if (topGrp != null)
                {
                    PaintGroupInner(g, topGrp, topCardX, topCardY, topCardW, s, pal, fGroup, fSub, fRow, fNum, brBlack, brMuted, brTrack, boxPen);
                }
                else
                {
                    g.DrawString(_refreshing ? "正在获取最新额度..." : "暂无额度数据",
                        fRow, brMuted, topCardX + (int)Math.Round(10 * s), topCardY + (int)Math.Round(16 * s));
                }

                if (_wipeAnim < 1f)
                {
                    int scanY = topCardY + (int)Math.Round(topCardH * _wipeAnim);
                    if (scanY >= topCardY && scanY <= topCardY + topCardH)
                    {
                        using (SolidBrush beamBr = new SolidBrush(Color.FromArgb(170, 255, 255, 255)))
                        using (Pen scanPen = new Pen(pal.InkBlack, Math.Max(1f, 1.5f * s)))
                        {
                            g.FillRectangle(beamBr, topCardX + 1, scanY, topCardW - 2, Math.Max(2, (int)Math.Round(4 * s)));
                            g.DrawLine(scanPen, topCardX + 1, scanY, topCardX + topCardW - 2, scanY);
                        }
                    }
                }

                // 3. Draw resident bottom card: MAC-84 Beijing Time + clickable Jiangning Weather
                g.FillRectangle(brBlack, shadow, clockY + shadow, bodyW, clockBodyH);
                g.FillRectangle(brPlat, 0, clockY, bodyW, clockBodyH);
                g.DrawRectangle(framePen, 1, clockY + 1, bodyW - 2, clockBodyH - 2);

                g.FillRectangle(brBlack, cCardX + cardOff, cCardY + cardOff, cCardW, cCardH);
                g.FillRectangle(brWhite, cCardX, cCardY, cCardW, cCardH);
                g.DrawRectangle(boxPen, cCardX, cCardY, cCardW, cCardH);

                PaintClockWeatherInner(g, cCardX, cCardY, cCardW, cCardH, s, pal, fSub, brBlack, brMuted, brTrack, boxPen, specTop, specBottom);
            }
        }

        private static void ApplyRetroCardRect(Graphics g, int x, int y, int bodyW, int bodyH, float s, AppConfig cfg)
        {
            if (cfg == null || bodyW <= 4 || bodyH <= 4) return;
            GraphicsState st = g.Save();
            g.TranslateTransform(x, y);
            MacTheme.ApplyRetroOverlay(g, bodyW, bodyH, s, cfg);
            g.Restore(st);
        }

        private void ApplyRetroOverlaysOnCards(Graphics g, float s)
        {
            if (_cfg == null) return;
            int warmAmt = Math.Max(0, Math.Min(100, _cfg.WarmthAmount));
            int scanAmt = Math.Max(0, Math.Min(100, _cfg.ScanlineAmount));
            int vigAmt = Math.Max(0, Math.Min(100, _cfg.VignetteAmount));
            int grainAmt = Math.Max(0, Math.Min(100, _cfg.GrainAmount));
            if (warmAmt == 0 && scanAmt == 0 && vigAmt == 0 && grainAmt == 0) return;

            int count = Math.Max(1, _groups.Count);
            QuotaGroup topGrp = GetOrderedGroup(0);
            int slot0H = CalcTopCardHeight(s, topGrp);
            int clockH = CalcClockCardHeight(s);
            int shadow = Math.Max(2, (int)Math.Round(3 * s));
            int bodyW = Width - shadow;
            int gap = (int)Math.Round(7 * s);
            int maxUp = GetMaxUpwardExpandHeight(s);
            int slot0Y = maxUp;
            int clockY = slot0Y + slot0H + gap;

            if (count > 1 && _expandAnim > 0.001f)
            {
                int curOffset = 0;
                for (int slot = 1; slot < count; slot++)
                {
                    QuotaGroup subGrp = GetOrderedGroup(slot);
                    int subH = CalcSubCardHeight(s, subGrp);
                    float p = GetSlotProgress(slot, count);
                    int targetUp = curOffset + gap + subH;
                    int sy = slot0Y - (int)Math.Round(targetUp * p);
                    ApplyRetroCardRect(g, 0, sy, bodyW, subH - shadow, s, _cfg);
                    curOffset = targetUp;
                }
            }

            ApplyRetroCardRect(g, 0, slot0Y, bodyW, slot0H - shadow, s, _cfg);
            ApplyRetroCardRect(g, 0, clockY, bodyW, clockH - shadow, s, _cfg);
        }

        private void PaintGroupInner(
            Graphics g, QuotaGroup grp, int cardX, int cardY, int cardW, float s, MacPalette pal,
            Font fGroup, Font fSub, Font fRow, Font fNum,
            SolidBrush brBlack, SolidBrush brMuted, SolidBrush brTrack, Pen boxPen)
        {
            if (grp == null) return;
            int warnPct = _cfg != null ? _cfg.WarnPercent : 50;
            int dangerPct = _cfg != null ? _cfg.DangerPercent : 20;

            int iy = cardY + (int)Math.Round(5 * s);
            int ix = cardX + (int)Math.Round(9 * s);
            int iw = cardW - (int)Math.Round(18 * s);

            string title = grp.Name;
            if (string.Equals(title, "Gemini Models", StringComparison.OrdinalIgnoreCase)) title = "AGY · Gemini 模型";
            else if (string.Equals(title, "Codex (GPT)", StringComparison.OrdinalIgnoreCase)) title = "Codex (GPT 订阅)";
            else if (string.Equals(title, "Claude Code", StringComparison.OrdinalIgnoreCase)) title = "Claude Code 订阅";
            g.DrawString(title, fGroup, brBlack, ix, iy);
            iy += (int)Math.Round(17 * s);

            if (!string.IsNullOrEmpty(grp.Subtitle))
            {
                RectangleF subRect = new RectangleF(ix, iy, iw, 15 * s);
                using (StringFormat sfEll = new StringFormat())
                {
                    sfEll.Trimming = StringTrimming.EllipsisCharacter;
                    sfEll.FormatFlags = StringFormatFlags.NoWrap;
                    g.DrawString(grp.Subtitle, fSub, brMuted, subRect, sfEll);
                }
                iy += (int)Math.Round(15 * s);
            }

            if (grp.Buckets != null)
            {
                for (int j = 0; j < grp.Buckets.Count; j++)
                {
                    QuotaBucket b = grp.Buckets[j];
                    string winLabel = string.Equals(b.Window, "5h", StringComparison.OrdinalIgnoreCase) ? "5 小时" : "1 周";
                    g.DrawString(winLabel, fRow, brBlack, ix, iy);

                    int barX = ix + (int)Math.Round(44 * s);
                    int rightColW = (int)Math.Round(108 * s);
                    int barW = Math.Max(36, ix + iw - barX - rightColW);
                    int barH = (int)Math.Round(9 * s);
                    int barY = iy + (int)Math.Round(3 * s);

                    g.FillRectangle(brTrack, barX, barY, barW, barH);
                    Color barColor = TrayIconRenderer.GetGroupBarColor(grp.Name, b.Percent, warnPct, dangerPct, _cfg);
                    int fw = (int)Math.Round(barW * (b.Percent / 100.0));
                    if (b.Percent > 0 && fw < Math.Max(2, (int)Math.Round(3 * s))) fw = Math.Max(2, (int)Math.Round(3 * s));
                    if (fw > 0)
                    {
                        using (SolidBrush fb = new SolidBrush(barColor))
                        {
                            g.FillRectangle(fb, barX, barY, fw, barH);
                        }
                        // #1: Classic Mac 45-degree dithered hatch overlay on progress bar
                        using (HatchBrush hb = new HatchBrush(HatchStyle.LightUpwardDiagonal, Color.FromArgb(45, 255, 255, 255), Color.Transparent))
                        {
                            g.FillRectangle(hb, barX, barY, fw, barH);
                        }
                    }
                    using (Pen tickPen = new Pen(pal.InkBlack, 1f))
                    {
                        for (int t = 1; t <= 4; t++)
                        {
                            int tx = barX + (int)Math.Round(barW * (t * 0.2));
                            g.DrawLine(tickPen, tx, barY + 1, tx, barY + barH - 1);
                        }
                    }
                    g.DrawRectangle(boxPen, barX, barY, barW, barH);

                    string pctStr = b.Percent.ToString(CultureInfo.InvariantCulture) + "%";
                    int pctX = barX + barW + (int)Math.Round(6 * s);
                    g.DrawString(pctStr, fNum, brBlack, pctX, iy);

                    string resetStr = FormatResetShort(b.ResetTimeUtc);
                    SizeF rsSize = g.MeasureString(resetStr, fSub);
                    g.DrawString(resetStr, fSub, brMuted, ix + iw - rsSize.Width, iy + (int)Math.Round(1 * s));

                    iy += (int)Math.Round(22 * s);
                }
            }
        }

        private void PaintCrossCardSpectrum(
            Graphics g, int areaX, int areaW, int specTop, int specBottom, float s, MacPalette pal, bool softTop)
        {
            int specH = Math.Max(16, specBottom - specTop);
            int gapX = Math.Max(2, (int)Math.Round(3 * s));
            int colW = Math.Max(4, (areaW - 15 * gapX) / 16);
            int totalW = 16 * colW + 15 * gapX;
            int specX = areaX + (areaW - totalW) / 2;
            int stepY = Math.Max(3, (int)Math.Round(3.4f * s));
            int brickH = Math.Max(2, stepY - 1);
            int maxBricks = Math.Max(4, specH / stepY);
            int capH = Math.Max(1, (int)Math.Round(1.8f * s));

            Color cLo = softTop ? Color.FromArgb(62, pal.TrackBeige) : Color.FromArgb(135, pal.TrackBeige);
            Color cUp = softTop ? Color.FromArgb(18, pal.MutedCharcoal) : Color.FromArgb(40, pal.MutedCharcoal);
            Color cCap = softTop ? Color.FromArgb(46, pal.MutedCharcoal) : Color.FromArgb(115, pal.InkBlack);

            using (SolidBrush brLower = new SolidBrush(cLo))
            using (SolidBrush brUpper = new SolidBrush(cUp))
            using (SolidBrush brCap = new SolidBrush(cCap))
            {
                for (int ci = 0; ci < 16; ci++)
                {
                    int bx = specX + ci * (colW + gapX);
                    int nBricks = (int)Math.Round((_specLevels[ci] / 15f) * maxBricks);
                    if (nBricks > maxBricks) nBricks = maxBricks;
                    for (int b = 0; b < nBricks; b++)
                    {
                        int by = specBottom - (b + 1) * stepY;
                        if (by < specTop) break;
                        bool isUpper = (b * 10 >= maxBricks * 6);
                        g.FillRectangle(isUpper ? brUpper : brLower, bx, by, colW, brickH);
                    }
                    if (_specCapPos[ci] > 0.15f)
                    {
                        int capOffPx = (int)Math.Round((_specCapPos[ci] / 15f) * (maxBricks * stepY));
                        int cy = specBottom - capOffPx - capH;
                        if (cy < specTop) cy = specTop;
                        if (cy <= specBottom - capH)
                            g.FillRectangle(brCap, bx, cy, colW, capH);
                    }
                }
            }
        }

        private void PaintClockWeatherInner(
            Graphics g, int cardX, int cardY, int cardW, int cardH, float s, MacPalette pal,
            Font fSub, SolidBrush brBlack, SolidBrush brMuted, SolidBrush brTrack, Pen boxPen,
            int specTop, int specBottom)
        {
            DateTime bj = DateTime.UtcNow.AddHours(8);
            string[] weekdays = new string[] { "周日", "周一", "周二", "周三", "周四", "周五", "周六" };
            string wd = weekdays[(int)bj.DayOfWeek];
            string timeStr = bj.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
            string dateStr = string.Format("{0} {1}", bj.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), wd);
            string weatherText = (_weather != null && _weather.HasData)
                ? string.Format("江宁 {0} {1:0}°C ({2:0}~{3:0}°) ↗",
                    _weather.Condition, Math.Round(_weather.TempC), Math.Round(_weather.MinC), Math.Round(_weather.MaxC))
                : "江宁天气 获取中 ↗";

            using (Font fClock = new Font("Consolas", 19.5f, FontStyle.Bold))
            using (Font fHeader = new Font("Consolas", 7.2f, FontStyle.Bold))
            using (StringFormat sfCenter = new StringFormat())
            {
                sfCenter.Alignment = StringAlignment.Center;
                sfCenter.LineAlignment = StringAlignment.Center;

                g.DrawString("MAC-84 · BEIJING", fHeader, brMuted, cardX + (int)Math.Round(8 * s), cardY + (int)Math.Round(4 * s));
                SizeF dSz = g.MeasureString(dateStr, fSub);
                g.DrawString(dateStr, fSub, brMuted, cardX + cardW - dSz.Width - (int)Math.Round(8 * s), cardY + (int)Math.Round(4 * s));

                int wx = _weatherRect.X;
                int ww = _weatherRect.Width;
                int wy = _weatherRect.Y;

                RectangleF clockRect = new RectangleF(cardX, cardY + (int)Math.Round(15 * s), cardW, (int)Math.Round(34 * s));

                if (_specHasActivity)
                {
                    GraphicsState savedClip = g.Save();
                    g.IntersectClip(new Rectangle(cardX + 1, cardY + (int)Math.Round(17 * s), cardW - 2, Math.Max(8, specBottom - (cardY + (int)Math.Round(17 * s)))));
                    PaintCrossCardSpectrum(g, wx, ww, specTop, specBottom, s, pal, false);
                    g.Restore(savedClip);

                    using (SolidBrush brHalo = new SolidBrush(Color.FromArgb(205, pal.CardWhite)))
                    {
                        int d = Math.Max(1, (int)Math.Round(1 * s));
                        g.DrawString(timeStr, fClock, brHalo, new RectangleF(clockRect.X - d, clockRect.Y, clockRect.Width, clockRect.Height), sfCenter);
                        g.DrawString(timeStr, fClock, brHalo, new RectangleF(clockRect.X + d, clockRect.Y, clockRect.Width, clockRect.Height), sfCenter);
                        g.DrawString(timeStr, fClock, brHalo, new RectangleF(clockRect.X, clockRect.Y - d, clockRect.Width, clockRect.Height), sfCenter);
                        g.DrawString(timeStr, fClock, brHalo, new RectangleF(clockRect.X, clockRect.Y + d, clockRect.Width, clockRect.Height), sfCenter);
                    }
                }

                g.DrawString(timeStr, fClock, brBlack, clockRect, sfCenter);

                PaintPets(g, cardX, cardW, wy, s);
                if (_weatherHovered)
                {
                    g.FillRectangle(brTrack, _weatherRect);
                }
                g.DrawRectangle(boxPen, _weatherRect);
                g.DrawString(weatherText, fSub, brBlack, _weatherRect, sfCenter);
            }
        }

        private static string FormatResetShort(string utcIso)
        {
            if (string.IsNullOrEmpty(utcIso)) return "";
            DateTime utc;
            if (!DateTime.TryParse(utcIso, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out utc))
            {
                return "";
            }
            TimeSpan diff = utc - DateTime.UtcNow;
            if (diff.TotalSeconds <= 0) return "即将重置";
            if (diff.TotalMinutes < 60) return ((int)Math.Ceiling(diff.TotalMinutes)).ToString(CultureInfo.InvariantCulture) + "m";
            if (diff.TotalHours < 24)
            {
                return string.Format("{0}h{1}m", (int)diff.TotalHours, diff.Minutes);
            }
            return string.Format("{0}d{1}h", (int)diff.TotalDays, diff.Hours);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                try { _rotateTimer.Stop(); _rotateTimer.Dispose(); } catch { }
                try { _animTimer.Stop(); _animTimer.Dispose(); } catch { }
                try { _hoverCheckTimer.Stop(); _hoverCheckTimer.Dispose(); } catch { }
                try { _ledTimer.Stop(); _ledTimer.Dispose(); } catch { }
                try { _clockTimer.Stop(); _clockTimer.Dispose(); } catch { }
                _petTimer.Dispose();
                ClearPetFrameCache();
                foreach (Bitmap sheet in _petSheets) if (sheet != null) sheet.Dispose();
                try { _specTimer.Stop(); _specTimer.Dispose(); } catch { }
            }
            base.Dispose(disposing);
        }
    }

    internal class RetroMacButton : Button
    {
        private bool _hovered = false;
        private bool _pressed = false;
        private bool _isPrimary = false;
        private bool _isSelected = false;
        private Color _accentColor = MacTheme.InkBlack;

        internal bool IsPrimary
        {
            get { return _isPrimary; }
            set { _isPrimary = value; Invalidate(); }
        }

        internal bool IsSelected
        {
            get { return _isSelected; }
            set { _isSelected = value; Invalidate(); }
        }

        internal Color AccentColor
        {
            get { return _accentColor; }
            set { _accentColor = value; Invalidate(); }
        }

        internal RetroMacButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            FlatStyle = FlatStyle.Flat;
            Cursor = Cursors.Hand;
            Font = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Bold);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hovered = false;
            _pressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            if (mevent.Button == MouseButtons.Left)
            {
                _pressed = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            _pressed = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Parent != null ? Parent.BackColor : MacTheme.PlatinumBg);

            float s = g.DpiX / 96.0f;
            bool inverted = Enabled && (_isSelected || _hovered || _pressed);
            Color borderCol = Enabled ? _accentColor : Color.FromArgb(145, 140, 128);
            Color fillCol = inverted ? borderCol : MacTheme.CardWhite;
            Color textCol = inverted ? MacTheme.CardWhite : borderCol;

            int inset = _isPrimary ? Math.Max(3, (int)Math.Round(4 * s)) : 1;
            if (_isPrimary)
            {
                // Iconic Classic Macintosh double-outline ring for default button
                using (GraphicsPath outer = TrayIconRenderer.CreateRoundRect(1, 1, Width - 3, Height - 3, 7f * s))
                using (Pen outerPen = new Pen(borderCol, Math.Max(1.5f, 2.0f * s)))
                {
                    g.DrawPath(outerPen, outer);
                }
            }

            RectangleF innerRect = new RectangleF(inset, inset, Width - inset * 2 - 1, Height - inset * 2 - 1);
            using (GraphicsPath inner = TrayIconRenderer.CreateRoundRect(innerRect.X, innerRect.Y, innerRect.Width, innerRect.Height, 5f * s))
            using (SolidBrush br = new SolidBrush(fillCol))
            using (Pen pen = new Pen(borderCol, Math.Max(1.2f, 1.5f * s)))
            using (SolidBrush tx = new SolidBrush(textCol))
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.FillPath(br, inner);
                g.DrawPath(pen, inner);
                g.DrawString(Text, Font, tx, innerRect, sf);
            }
        }
    }

    internal class DoubleBufferedPanel : Panel
    {
        internal DoubleBufferedPanel()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }
    }

    internal class RetroMacSlider : Control
    {
        private int _min = 0;
        private int _max = 100;
        private int _value = 0;
        private bool _dragging = false;

        internal event EventHandler ValueChanged;

        internal int Minimum
        {
            get { return _min; }
            set { _min = value; Value = _value; }
        }

        internal int Maximum
        {
            get { return _max; }
            set { _max = value; Value = _value; }
        }

        internal int Value
        {
            get { return _value; }
            set
            {
                int clamped = Math.Max(_min, Math.Min(_max, value));
                if (clamped != _value)
                {
                    _value = clamped;
                    Invalidate();
                    if (ValueChanged != null) ValueChanged(this, EventArgs.Empty);
                }
            }
        }

        internal RetroMacSlider()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            Cursor = Cursors.Hand;
        }

        internal void SetValueSilent(int val)
        {
            int clamped = Math.Max(_min, Math.Min(_max, val));
            if (clamped != _value)
            {
                _value = clamped;
                Invalidate();
            }
        }

        private void UpdateFromX(int x)
        {
            float s = 1.0f;
            try
            {
                using (Graphics g = CreateGraphics())
                {
                    s = Math.Max(1.0f, g.DpiX / 96.0f);
                }
            }
            catch { }
            int thumbW = Math.Max(10, (int)Math.Round(12 * s));
            int usable = Math.Max(1, Width - thumbW - 2);
            double ratio = (double)(x - thumbW / 2 - 1) / usable;
            if (ratio < 0.0) ratio = 0.0;
            if (ratio > 1.0) ratio = 1.0;
            Value = _min + (int)Math.Round((_max - _min) * ratio);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            _dragging = true;
            Capture = true;
            UpdateFromX(e.X);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_dragging)
            {
                UpdateFromX(e.X);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (_dragging)
            {
                _dragging = false;
                Capture = false;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent != null ? Parent.BackColor : MacTheme.PlatinumBg);

            float s = g.DpiX / 96.0f;
            int thumbW = Math.Max(10, (int)Math.Round(12 * s));
            int thumbH = Math.Max(14, (int)Math.Round(16 * s));
            int trackH = Math.Max(6, (int)Math.Round(8 * s));
            int trackX = thumbW / 2;
            int trackW = Math.Max(10, Width - thumbW - 1);
            int trackY = (Height - trackH) / 2;

            using (SolidBrush trackBg = new SolidBrush(MacTheme.TrackBeige))
            using (SolidBrush fillBg = new SolidBrush(MacTheme.InkBlack))
            using (Pen borderPen = new Pen(MacTheme.InkBlack, Math.Max(1.0f, 1.2f * s)))
            {
                g.FillRectangle(trackBg, trackX, trackY, trackW, trackH);
                double frac = (_max > _min) ? (double)(_value - _min) / (_max - _min) : 0.0;
                int fillW = (int)Math.Round(trackW * frac);
                if (fillW > 0)
                {
                    g.FillRectangle(fillBg, trackX, trackY, fillW, trackH);
                }
                g.DrawRectangle(borderPen, trackX, trackY, trackW, trackH);

                int thumbX = 1 + (int)Math.Round((Width - thumbW - 2) * frac);
                int thumbY = (Height - thumbH) / 2;
                Rectangle thumbRect = new Rectangle(thumbX, thumbY, thumbW, thumbH);
                using (SolidBrush thumbBg = new SolidBrush(MacTheme.CardWhite))
                {
                    g.FillRectangle(thumbBg, thumbRect);
                    g.DrawRectangle(borderPen, thumbRect);
                }
                int cx = thumbX + thumbW / 2;
                int topGrip = thumbY + Math.Max(3, (int)Math.Round(4 * s));
                int botGrip = thumbY + thumbH - Math.Max(3, (int)Math.Round(4 * s));
                using (Pen gripPen = new Pen(MacTheme.InkBlack, 1f))
                {
                    g.DrawLine(gripPen, cx - 1, topGrip, cx - 1, botGrip);
                    g.DrawLine(gripPen, cx + 1, topGrip, cx + 1, botGrip);
                }
            }
        }
    }

    internal class SettingsForm : Form
    {
        private AppConfig _cfg;
        private AppConfig _draft;
        private UsageSnapshot _lastSnap;
        private float _dpiScale = 1.0f;
        private bool _updatingControls = false;

        private RetroMacButton _btnTabBasic;
        private RetroMacButton _btnTabAppearance;
        private Panel _panelBasic;
        private Panel _panelAppearance;

        private Label _lblSummary;
        private RetroMacButton _btnRefreshNow;
        private ComboBox _cmbStyle;
        private ComboBox _cmbGroup;
        private ComboBox _cmbInterval;
        private NumericUpDown _numWarn;
        private NumericUpDown _numDanger;
        private CheckBox _chkAutoStart;
        private TextBox _txtProxy;
        private CheckBox _chkTls;
        private TextBox _txtAgyPath;
        private TextBox _txtCodexPath;
        private TextBox _txtClaudePath;
        private CheckBox _chkEnableCodex;
        private CheckBox _chkEnableClaude;

        private DoubleBufferedPanel _previewBox;
        private RetroMacButton _btnPresetFresh;
        private RetroMacButton _btnPresetModern;
        private RetroMacButton _btnPresetPixel;
        private RetroMacButton _btnPresetWarm;
        private ComboBox _cmbBlurMode;
        private RetroMacSlider _sldBlur;
        private Label _lblBlurVal;
        private RetroMacSlider _sldScanline;
        private Label _lblScanlineVal;
        private RetroMacSlider _sldVignette;
        private Label _lblVignetteVal;
        private RetroMacSlider _sldGrain;
        private Label _lblGrainVal;
        private RetroMacSlider _sldWarmth;
        private Label _lblWarmthVal;
        private RetroMacSlider _sldDesat;
        private Label _lblDesatVal;

        private string _savedTag = "";
        private System.Windows.Forms.Timer _savedHintTimer;
        private Rectangle _closeRect = Rectangle.Empty;
        private bool _closeHovered = false;
        private int _titleHeight = 32;

        internal event Action<AppConfig> ConfigSaved;
        internal event EventHandler RefreshRequested;
        internal event EventHandler ExitAppRequested;

        internal SettingsForm(AppConfig cfg)
        {
            _cfg = cfg.Clone();
            _draft = cfg.Clone();
            InitializeUi();
        }

        private int S(int v)
        {
            return (int)Math.Round(v * _dpiScale);
        }

        private void InitializeUi()
        {
            try
            {
                using (Graphics g = CreateGraphics())
                {
                    _dpiScale = Math.Max(1.0f, g.DpiX / 96.0f);
                }
            }
            catch
            {
                _dpiScale = 1.0f;
            }

            _titleHeight = S(32);
            Text = "AGY 额度监控 · 基础设置";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.None;
            DoubleBuffered = true;
            MaximizeBox = false;
            MinimizeBox = true;
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Microsoft YaHei UI", 9.0f);
            BackColor = MacTheme.PlatinumBg;
            ForeColor = MacTheme.InkBlack;
            ClientSize = new Size(S(548), S(622));

            try
            {
                string exeIcon = Process.GetCurrentProcess().MainModule.FileName;
                Icon extracted = Icon.ExtractAssociatedIcon(exeIcon);
                if (extracted != null) Icon = extracted;
            }
            catch { }

            _savedHintTimer = new System.Windows.Forms.Timer();
            _savedHintTimer.Interval = 2500;
            _savedHintTimer.Tick += delegate(object sender, EventArgs e)
            {
                _savedHintTimer.Stop();
                _savedTag = "";
                Invalidate();
            };

            int pad = S(20);

            // Top Tab Bar
            _btnTabBasic = new RetroMacButton();
            _btnTabBasic.Text = "基础设置";
            _btnTabBasic.IsSelected = true;
            _btnTabBasic.Location = new Point(pad, S(40));
            _btnTabBasic.Size = new Size(S(110), S(28));
            _btnTabBasic.Click += delegate(object sender, EventArgs e) { SelectTab(0); };
            Controls.Add(_btnTabBasic);

            _btnTabAppearance = new RetroMacButton();
            _btnTabAppearance.Text = "复古外观（调参）";
            _btnTabAppearance.IsSelected = false;
            _btnTabAppearance.Location = new Point(pad + S(118), S(40));
            _btnTabAppearance.Size = new Size(S(154), S(28));
            _btnTabAppearance.Click += delegate(object sender, EventArgs e) { SelectTab(1); };
            Controls.Add(_btnTabAppearance);

            Rectangle panelBounds = new Rectangle(pad, S(74), S(504), S(480));
            _panelBasic = new Panel();
            _panelBasic.Bounds = panelBounds;
            _panelBasic.BackColor = MacTheme.PlatinumBg;
            Controls.Add(_panelBasic);

            _panelAppearance = new Panel();
            _panelAppearance.Bounds = panelBounds;
            _panelAppearance.BackColor = MacTheme.PlatinumBg;
            _panelAppearance.Visible = false;
            Controls.Add(_panelAppearance);

            BuildBasicTab();
            BuildAppearanceTab();
            SyncAppearanceControlsFromDraft();

            // Pinned bottom action bar
            int barY = S(564);
            RetroMacButton btnSave = new RetroMacButton();
            btnSave.Text = "保存并应用";
            btnSave.IsPrimary = true;
            btnSave.Size = new Size(S(130), S(38));
            btnSave.Location = new Point(pad, barY - S(2));
            btnSave.Click += OnSaveClick;
            Controls.Add(btnSave);

            RetroMacButton btnLog = new RetroMacButton();
            btnLog.Text = "打开运行日志";
            btnLog.Size = new Size(S(120), S(32));
            btnLog.Location = new Point(pad + S(144), barY + S(1));
            btnLog.Click += delegate(object sender, EventArgs e)
            {
                try
                {
                    if (!File.Exists(AppLog.LogPath)) File.WriteAllText(AppLog.LogPath, "", new UTF8Encoding(false));
                    Process.Start("notepad.exe", AppLog.LogPath);
                }
                catch { }
            };
            Controls.Add(btnLog);

            RetroMacButton btnExit = new RetroMacButton();
            btnExit.Text = "退出托盘程序";
            btnExit.AccentColor = Color.FromArgb(188, 44, 48);
            btnExit.Size = new Size(S(120), S(32));
            btnExit.Location = new Point(pad + S(504) - S(120), barY + S(1));
            btnExit.Click += delegate(object sender, EventArgs e)
            {
                if (ExitAppRequested != null) ExitAppRequested(this, EventArgs.Empty);
            };
            Controls.Add(btnExit);
        }

        private void SelectTab(int index)
        {
            bool showApp = (index == 1);
            _panelBasic.Visible = !showApp;
            _panelAppearance.Visible = showApp;
            _btnTabBasic.IsSelected = !showApp;
            _btnTabAppearance.IsSelected = showApp;
            if (showApp && _previewBox != null)
            {
                _previewBox.Invalidate();
            }
        }

        private void BuildBasicTab()
        {
            int y = S(2);

            Panel sumPanel = new Panel();
            sumPanel.Location = new Point(0, y);
            sumPanel.Size = new Size(S(504), S(78));
            sumPanel.BackColor = MacTheme.CardWhite;
            sumPanel.Paint += delegate(object sender, PaintEventArgs pe)
            {
                using (Pen p = new Pen(MacTheme.InkBlack, Math.Max(1.2f, 1.5f * _dpiScale)))
                {
                    pe.Graphics.DrawRectangle(p, 0, 0, sumPanel.Width - 1, sumPanel.Height - 1);
                }
            };
            _panelBasic.Controls.Add(sumPanel);

            Label sumTitle = new Label();
            sumTitle.Text = "当前额度状态";
            sumTitle.Font = new Font("Microsoft YaHei UI", 9.2f, FontStyle.Bold);
            sumTitle.ForeColor = MacTheme.InkBlack;
            sumTitle.Location = new Point(S(12), S(7));
            sumTitle.AutoSize = true;
            sumPanel.Controls.Add(sumTitle);

            _btnRefreshNow = new RetroMacButton();
            _btnRefreshNow.Text = "立即刷新";
            _btnRefreshNow.Size = new Size(S(92), S(26));
            _btnRefreshNow.Location = new Point(S(400), S(5));
            _btnRefreshNow.Click += delegate(object sender, EventArgs e)
            {
                if (RefreshRequested != null) RefreshRequested(this, EventArgs.Empty);
            };
            sumPanel.Controls.Add(_btnRefreshNow);

            _lblSummary = new Label();
            _lblSummary.Location = new Point(S(12), S(32));
            _lblSummary.Size = new Size(S(480), S(40));
            _lblSummary.Font = new Font("Consolas", 8.6f, FontStyle.Regular);
            _lblSummary.ForeColor = MacTheme.InkBlack;
            _lblSummary.Text = "正在加载...";
            sumPanel.Controls.Add(_lblSummary);

            y += S(84);

            _cmbStyle = AddComboRow(_panelBasic, "托盘图标样式：", y, new string[] {
                "上下双横条（上=5小时 / 下=1周，推荐）",
                "左右双竖柱（左=5小时 / 右=1周）",
                "上下双数字（直接显示百分比）"
            });
            _cmbStyle.SelectedIndex = _cfg.IconStyle == "VerticalBars" ? 1 : (_cfg.IconStyle == "DualNumbers" ? 2 : 0);
            y += S(31);

            _cmbGroup = AddComboRow(_panelBasic, "图标主显示组：", y, new string[] {
                "Gemini Models（Neon / Hydrogen / 3.8 Flash）",
                "Claude and GPT models（AGY 内置池）",
                "Codex (GPT)（ChatGPT Plus 独立订阅）",
                "Claude Code（Claude 独立订阅）"
            });
            _cmbGroup.SelectedIndex = _cfg.PrimaryGroup == "Claude Code" ? 3
                : (_cfg.PrimaryGroup == "Codex (GPT)" ? 2
                : (_cfg.PrimaryGroup == "Claude and GPT models" ? 1 : 0));
            y += S(31);

            _cmbInterval = AddComboRow(_panelBasic, "自动刷新间隔：", y, new string[] {
                "仅手动刷新（不自动后台查询）",
                "每 5 分钟",
                "每 10 分钟",
                "每 15 分钟（推荐）",
                "每 30 分钟",
                "每 60 分钟"
            });
            _cmbInterval.SelectedIndex = IntervalToIndex(_cfg.RefreshIntervalMinutes);
            y += S(31);

            // Thresholds
            Label lblThr = new Label();
            lblThr.Text = "颜色预警阈值：";
            lblThr.Location = new Point(0, y + S(4));
            lblThr.Size = new Size(S(125), S(24));
            _panelBasic.Controls.Add(lblThr);

            Label lblW = new Label();
            lblW.Text = "黄灯 <";
            lblW.Location = new Point(S(136), y + S(4));
            lblW.AutoSize = true;
            _panelBasic.Controls.Add(lblW);

            _numWarn = new NumericUpDown();
            _numWarn.Minimum = 5;
            _numWarn.Maximum = 95;
            _numWarn.Value = _cfg.WarnPercent;
            _numWarn.Location = new Point(S(186), y + S(1));
            _numWarn.Size = new Size(S(64), S(26));
            _numWarn.BackColor = MacTheme.CardWhite;
            _numWarn.ForeColor = MacTheme.InkBlack;
            _panelBasic.Controls.Add(_numWarn);

            Label lblD = new Label();
            lblD.Text = "%   红灯 <";
            lblD.Location = new Point(S(256), y + S(4));
            lblD.AutoSize = true;
            _panelBasic.Controls.Add(lblD);

            _numDanger = new NumericUpDown();
            _numDanger.Minimum = 1;
            _numDanger.Maximum = 90;
            _numDanger.Value = _cfg.DangerPercent;
            _numDanger.Location = new Point(S(330), y + S(1));
            _numDanger.Size = new Size(S(64), S(26));
            _numDanger.BackColor = MacTheme.CardWhite;
            _numDanger.ForeColor = MacTheme.InkBlack;
            _panelBasic.Controls.Add(_numDanger);

            Label lblPct = new Label();
            lblPct.Text = "%";
            lblPct.Location = new Point(S(400), y + S(4));
            lblPct.AutoSize = true;
            _panelBasic.Controls.Add(lblPct);
            y += S(32);

            _txtProxy = AddTextRow(_panelBasic, "本机代理地址：", y, _cfg.ProxyUrl);
            y += S(31);

            _txtAgyPath = AddTextRow(_panelBasic, "agy.exe 路径：", y, _cfg.AgyPath);
            y += S(31);

            _txtCodexPath = AddTextRow(_panelBasic, "codex.exe 路径：", y, _cfg.CodexPath);
            y += S(31);

            _txtClaudePath = AddTextRow(_panelBasic, "claude.exe 路径：", y, _cfg.ClaudePath);
            y += S(32);

            _chkEnableCodex = new CheckBox();
            _chkEnableCodex.Text = "同时查询 Codex (GPT) 独立订阅额度（0 token 消耗）";
            _chkEnableCodex.Checked = _cfg.EnableCodex;
            _chkEnableCodex.Location = new Point(0, y);
            _chkEnableCodex.Size = new Size(S(504), S(24));
            _panelBasic.Controls.Add(_chkEnableCodex);
            y += S(26);

            _chkEnableClaude = new CheckBox();
            _chkEnableClaude.Text = "同时查询 Claude Code 独立订阅额度（0 token 消耗）";
            _chkEnableClaude.Checked = _cfg.EnableClaude;
            _chkEnableClaude.Location = new Point(0, y);
            _chkEnableClaude.Size = new Size(S(504), S(24));
            _panelBasic.Controls.Add(_chkEnableClaude);
            y += S(26);

            _chkTls = new CheckBox();
            _chkTls.Text = "启用 GODEBUG=tlsmlkem=0（防连 googleapis.com 握手超时）";
            _chkTls.Checked = _cfg.DisableTlsMlkem;
            _chkTls.Location = new Point(0, y);
            _chkTls.Size = new Size(S(504), S(24));
            _panelBasic.Controls.Add(_chkTls);
            y += S(26);

            _chkAutoStart = new CheckBox();
            _chkAutoStart.Text = "开机自动启动（后台静默驻留右下角任务栏）";
            _chkAutoStart.Checked = _cfg.AutoStart;
            _chkAutoStart.Location = new Point(0, y);
            _chkAutoStart.Size = new Size(S(504), S(24));
            _panelBasic.Controls.Add(_chkAutoStart);
        }

        private void BuildAppearanceTab()
        {
            _previewBox = new DoubleBufferedPanel();
            _previewBox.Location = new Point(0, S(2));
            _previewBox.Size = new Size(S(504), S(140));
            _previewBox.Paint += OnPreviewPaint;
            _panelAppearance.Controls.Add(_previewBox);

            int y = S(148);
            Label lblPreset = new Label();
            lblPreset.Text = "一键预设：";
            lblPreset.Location = new Point(0, y + S(4));
            lblPreset.Size = new Size(S(86), S(22));
            _panelAppearance.Controls.Add(lblPreset);

            _btnPresetFresh = AddPresetButton("84出厂全新", S(88), y, delegate(object s, EventArgs e)
            {
                ApplyPreset(38, "CRT", 22, 12, 0, 0, 8);
            });
            _btnPresetModern = AddPresetButton("高清现代", S(192), y, delegate(object s, EventArgs e)
            {
                ApplyPreset(0, "CRT", 0, 0, 0, 0, 0);
            });
            _btnPresetPixel = AddPresetButton("72DPI像素", S(296), y, delegate(object s, EventArgs e)
            {
                ApplyPreset(46, "Pixel", 18, 8, 0, 0, 5);
            });
            _btnPresetWarm = AddPresetButton("微暖怀旧", S(400), y, delegate(object s, EventArgs e)
            {
                ApplyPreset(44, "CRT", 26, 20, 12, 22, 18);
            });

            y = S(184);
            Label lblMode = new Label();
            lblMode.Text = "模糊质感：";
            lblMode.Location = new Point(0, y + S(4));
            lblMode.Size = new Size(S(116), S(22));
            _panelAppearance.Controls.Add(lblMode);

            _cmbBlurMode = new ComboBox();
            _cmbBlurMode.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbBlurMode.FlatStyle = FlatStyle.Flat;
            _cmbBlurMode.Location = new Point(S(120), y);
            _cmbBlurMode.Size = new Size(S(384), S(28));
            _cmbBlurMode.BackColor = MacTheme.CardWhite;
            _cmbBlurMode.ForeColor = MacTheme.InkBlack;
            _cmbBlurMode.Items.AddRange(new string[] {
                "CRT 模拟柔焦（像 80 年代新显示器，推荐）",
                "72DPI 像素点阵（低分辨率锐利颗粒感）"
            });
            _cmbBlurMode.SelectedIndexChanged += delegate(object sender, EventArgs e)
            {
                if (_updatingControls) return;
                _draft.BlurMode = _cmbBlurMode.SelectedIndex == 1 ? "Pixel" : "CRT";
                OnDraftAppearanceChanged();
            };
            _panelAppearance.Controls.Add(_cmbBlurMode);

            y = S(220);
            _sldBlur = AddSliderRow("低清模糊度：", y, out _lblBlurVal, delegate(object s, EventArgs e)
            {
                if (_updatingControls) return;
                _draft.BlurAmount = _sldBlur.Value;
                OnDraftAppearanceChanged();
            });
            y += S(33);

            _sldScanline = AddSliderRow("CRT 扫描线：", y, out _lblScanlineVal, delegate(object s, EventArgs e)
            {
                if (_updatingControls) return;
                _draft.ScanlineAmount = _sldScanline.Value;
                OnDraftAppearanceChanged();
            });
            y += S(33);

            _sldVignette = AddSliderRow("屏幕边角暗影：", y, out _lblVignetteVal, delegate(object s, EventArgs e)
            {
                if (_updatingControls) return;
                _draft.VignetteAmount = _sldVignette.Value;
                OnDraftAppearanceChanged();
            });
            y += S(33);

            _sldGrain = AddSliderRow("画面颗粒噪点：", y, out _lblGrainVal, delegate(object s, EventArgs e)
            {
                if (_updatingControls) return;
                _draft.GrainAmount = _sldGrain.Value;
                OnDraftAppearanceChanged();
            });
            y += S(33);

            _sldWarmth = AddSliderRow("外壳暖黄度：", y, out _lblWarmthVal, delegate(object s, EventArgs e)
            {
                if (_updatingControls) return;
                _draft.WarmthAmount = _sldWarmth.Value;
                OnDraftAppearanceChanged();
            });
            y += S(33);

            _sldDesat = AddSliderRow("色彩淡化度：", y, out _lblDesatVal, delegate(object s, EventArgs e)
            {
                if (_updatingControls) return;
                _draft.DesaturateAmount = _sldDesat.Value;
                OnDraftAppearanceChanged();
            });
        }

        private RetroMacButton AddPresetButton(string text, int x, int y, EventHandler onClick)
        {
            RetroMacButton b = new RetroMacButton();
            b.Text = text;
            b.Location = new Point(x, y);
            b.Size = new Size(S(96), S(26));
            b.Font = new Font("Microsoft YaHei UI", 8.0f, FontStyle.Bold);
            b.Click += onClick;
            _panelAppearance.Controls.Add(b);
            return b;
        }

        private RetroMacSlider AddSliderRow(string labelText, int y, out Label valLbl, EventHandler onChanged)
        {
            Label lbl = new Label();
            lbl.Text = labelText;
            lbl.Location = new Point(0, y + S(4));
            lbl.Size = new Size(S(116), S(22));
            _panelAppearance.Controls.Add(lbl);

            RetroMacSlider sld = new RetroMacSlider();
            sld.Minimum = 0;
            sld.Maximum = 100;
            sld.Location = new Point(S(120), y + S(2));
            sld.Size = new Size(S(326), S(24));
            sld.ValueChanged += onChanged;
            _panelAppearance.Controls.Add(sld);

            valLbl = new Label();
            valLbl.Location = new Point(S(452), y + S(4));
            valLbl.Size = new Size(S(52), S(22));
            valLbl.TextAlign = ContentAlignment.MiddleRight;
            valLbl.Font = new Font("Consolas", 8.8f, FontStyle.Bold);
            valLbl.ForeColor = MacTheme.InkBlack;
            _panelAppearance.Controls.Add(valLbl);

            return sld;
        }

        internal void ApplyPreset(int blur, string blurMode, int scanline, int vignette, int grain, int warmth, int desat)
        {
            _draft.BlurAmount = blur;
            _draft.BlurMode = blurMode;
            _draft.ScanlineAmount = scanline;
            _draft.VignetteAmount = vignette;
            _draft.GrainAmount = grain;
            _draft.WarmthAmount = warmth;
            _draft.DesaturateAmount = desat;
            _draft.Normalize();
            SyncAppearanceControlsFromDraft();
            OnDraftAppearanceChanged();
        }

        private void SyncAppearanceControlsFromDraft()
        {
            _updatingControls = true;
            try
            {
                _cmbBlurMode.SelectedIndex = _draft.BlurMode == "Pixel" ? 1 : 0;
                _sldBlur.SetValueSilent(_draft.BlurAmount);
                _sldScanline.SetValueSilent(_draft.ScanlineAmount);
                _sldVignette.SetValueSilent(_draft.VignetteAmount);
                _sldGrain.SetValueSilent(_draft.GrainAmount);
                _sldWarmth.SetValueSilent(_draft.WarmthAmount);
                _sldDesat.SetValueSilent(_draft.DesaturateAmount);
                UpdateSliderLabelsAndPresetHighlights();
            }
            finally
            {
                _updatingControls = false;
            }
        }

        private void UpdateSliderLabelsAndPresetHighlights()
        {
            _lblBlurVal.Text = _draft.BlurAmount.ToString(CultureInfo.InvariantCulture) + "%";
            _lblScanlineVal.Text = _draft.ScanlineAmount.ToString(CultureInfo.InvariantCulture) + "%";
            _lblVignetteVal.Text = _draft.VignetteAmount.ToString(CultureInfo.InvariantCulture) + "%";
            _lblGrainVal.Text = _draft.GrainAmount.ToString(CultureInfo.InvariantCulture) + "%";
            _lblWarmthVal.Text = _draft.WarmthAmount.ToString(CultureInfo.InvariantCulture) + "%";
            _lblDesatVal.Text = _draft.DesaturateAmount.ToString(CultureInfo.InvariantCulture) + "%";

            _btnPresetFresh.IsSelected = IsPresetMatch(38, "CRT", 22, 12, 0, 0, 8);
            _btnPresetModern.IsSelected = IsPresetMatch(0, "CRT", 0, 0, 0, 0, 0);
            _btnPresetPixel.IsSelected = IsPresetMatch(46, "Pixel", 18, 8, 0, 0, 5);
            _btnPresetWarm.IsSelected = IsPresetMatch(44, "CRT", 26, 20, 12, 22, 18);
        }

        private bool IsPresetMatch(int blur, string mode, int scan, int vig, int grain, int warm, int desat)
        {
            return _draft.BlurAmount == blur
                && _draft.BlurMode == mode
                && _draft.ScanlineAmount == scan
                && _draft.VignetteAmount == vig
                && _draft.GrainAmount == grain
                && _draft.WarmthAmount == warm
                && _draft.DesaturateAmount == desat;
        }

        private void OnDraftAppearanceChanged()
        {
            UpdateSliderLabelsAndPresetHighlights();
            if (_previewBox != null) _previewBox.Invalidate();
            Invalidate();
        }

        private void OnPreviewPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int w = _previewBox.Width;
            int h = _previewBox.Height;
            using (SolidBrush deskBr = new SolidBrush(Color.FromArgb(38, 42, 48)))
            using (Pen framePen = new Pen(MacTheme.InkBlack, 1f))
            {
                g.FillRectangle(deskBr, 0, 0, w, h);
                g.DrawRectangle(framePen, 0, 0, w - 1, h - 1);
            }

            int cardW = Math.Min(w - S(16), S(368));
            int cardH = Math.Min(h - S(14), S(124));
            if (cardW < 80 || cardH < 60) return;

            int cardX = (w - cardW) / 2;
            int cardY = (h - cardH) / 2;

            MacPalette pal = MacTheme.ResolvePalette(_draft);
            int p5 = 75;
            int p1 = 38;
            if (_lastSnap != null)
            {
                int? rp5, rp1;
                _lastSnap.TryGetPrimaryPercents(_cfg.PrimaryGroup, out rp5, out rp1);
                if (rp5.HasValue) p5 = rp5.Value;
                if (rp1.HasValue) p1 = rp1.Value;
            }

            using (Bitmap cardBmp = new Bitmap(cardW, cardH, PixelFormat.Format32bppArgb))
            {
                using (Graphics cg = Graphics.FromImage(cardBmp))
                {
                    MacTheme.RenderWithRetroPipeline(cg, cardW, cardH, _dpiScale, _draft, pal.PlatinumBg, delegate(Graphics og)
                    {
                        Rectangle dummyClose;
                        int y = MacTheme.DrawWindowChrome(
                            og, cardW, cardH, _dpiScale,
                            "AGY 剩余额度", "12:00:00", pal.InkBlack,
                            false, pal, out dummyClose);

                        int shadow = Math.Max(2, (int)Math.Round(3 * _dpiScale));
                        int bodyW = cardW - shadow;
                        int bodyH = cardH - shadow;
                        int pad = S(12);
                        int innerY = y + S(5);
                        int innerH = Math.Max(S(46), bodyH - innerY - S(20));

                        using (SolidBrush brBlack = new SolidBrush(pal.InkBlack))
                        using (SolidBrush brWhite = new SolidBrush(pal.CardWhite))
                        using (SolidBrush brMuted = new SolidBrush(pal.MutedCharcoal))
                        using (SolidBrush brTrack = new SolidBrush(pal.TrackBeige))
                        using (Pen boxPen = new Pen(pal.InkBlack, Math.Max(1f, 1.1f * _dpiScale)))
                        using (Font fGrp = new Font("Microsoft YaHei UI", 8.0f, FontStyle.Bold))
                        using (Font fRow = new Font("Microsoft YaHei UI", 7.6f, FontStyle.Regular))
                        using (Font fNum = new Font("Consolas", 8.0f, FontStyle.Bold))
                        using (Font fHint = new Font("Microsoft YaHei UI", 7.2f, FontStyle.Regular))
                        {
                            og.FillRectangle(brBlack, pad + S(2), innerY + S(2), bodyW - pad * 2, innerH);
                            og.FillRectangle(brWhite, pad, innerY, bodyW - pad * 2, innerH);
                            og.DrawRectangle(boxPen, pad, innerY, bodyW - pad * 2, innerH);

                            int ix = pad + S(9);
                            int iy = innerY + S(5);
                            og.DrawString("Gemini 系列模型", fGrp, brBlack, ix, iy);
                            iy += S(17);

                            DrawMiniMeterRow(og, pal, _draft, fRow, fNum, brBlack, brTrack, boxPen, ix, iy, bodyW - pad * 2 - S(18), "5 小时", p5);
                            iy += S(19);
                            DrawMiniMeterRow(og, pal, _draft, fRow, fNum, brBlack, brTrack, boxPen, ix, iy, bodyW - pad * 2 - S(18), "1 周", p1);

                            og.DrawString("实时预览 · 拖动下方滑块即时变化", fHint, brMuted, pad, bodyH - S(16));
                        }
                    });
                }
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.DrawImage(cardBmp, cardX, cardY);
            }
        }

        private void DrawMiniMeterRow(
            Graphics og, MacPalette pal, AppConfig cfg,
            Font fRow, Font fNum, Brush brBlack, Brush brTrack, Pen boxPen,
            int ix, int iy, int iw, string label, int pct)
        {
            og.DrawString(label, fRow, brBlack, ix, iy);
            int barX = ix + S(44);
            int barW = Math.Max(S(50), iw - S(94));
            int barH = S(9);
            int barY = iy + S(3);

            og.FillRectangle(brTrack, barX, barY, barW, barH);
            Color c = TrayIconRenderer.GetGroupBarColor(_cfg != null ? _cfg.PrimaryGroup : "", pct, (int)_numWarn.Value, (int)_numDanger.Value, cfg);
            int fw = (int)Math.Round(barW * (Math.Max(0, Math.Min(100, pct)) / 100.0));
            if (pct > 0 && fw < S(2)) fw = S(2);
            if (fw > 0)
            {
                using (SolidBrush fb = new SolidBrush(c))
                {
                    og.FillRectangle(fb, barX, barY, fw, barH);
                }
            }
            using (Pen tp = new Pen(pal.InkBlack, 1f))
            {
                for (int t = 1; t <= 4; t++)
                {
                    int tx = barX + (int)Math.Round(barW * (t * 0.2));
                    og.DrawLine(tp, tx, barY + 1, tx, barY + barH - 1);
                }
            }
            og.DrawRectangle(boxPen, barX, barY, barW, barH);
            og.DrawString(pct.ToString(CultureInfo.InvariantCulture) + "%", fNum, brBlack, barX + barW + S(6), iy);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            MacPalette pal = MacTheme.ResolvePalette(_draft);
            Color tagCol = string.IsNullOrEmpty(_savedTag) ? pal.InkBlack : Color.FromArgb(42, 138, 66);
            MacTheme.RenderWithRetroPipeline(e.Graphics, Width, Height, _dpiScale, _draft, pal.PlatinumBg, delegate(Graphics og)
            {
                _titleHeight = MacTheme.DrawWindowChrome(
                    og, Width, Height, _dpiScale,
                    "AGY 额度监控 · 基础设置", _savedTag, tagCol,
                    _closeHovered, pal, out _closeRect);
            });
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (_savedHintTimer != null)
            {
                try { _savedHintTimer.Stop(); _savedHintTimer.Dispose(); } catch { }
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool ch = _closeRect.Contains(e.Location);
            if (ch != _closeHovered)
            {
                _closeHovered = ch;
                Cursor = ch ? Cursors.Hand : Cursors.Default;
                Invalidate(_closeRect);
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_closeHovered)
            {
                _closeHovered = false;
                Cursor = Cursors.Default;
                Invalidate(_closeRect);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            if (_closeRect.Contains(e.Location))
            {
                Hide();
                return;
            }
            if (e.Y <= _titleHeight)
            {
                NativeMethods.ReleaseCapture();
                NativeMethods.SendMessage(Handle, 0xA1, 0x2, 0);
            }
        }

        private ComboBox AddComboRow(Control parent, string labelText, int y, string[] items)
        {
            Label lbl = new Label();
            lbl.Text = labelText;
            lbl.Location = new Point(0, y + S(4));
            lbl.Size = new Size(S(125), S(24));
            parent.Controls.Add(lbl);

            ComboBox cmb = new ComboBox();
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.Location = new Point(S(136), y);
            cmb.Size = new Size(S(368), S(28));
            cmb.BackColor = MacTheme.CardWhite;
            cmb.ForeColor = MacTheme.InkBlack;
            cmb.Items.AddRange(items);
            parent.Controls.Add(cmb);
            return cmb;
        }

        private TextBox AddTextRow(Control parent, string labelText, int y, string val)
        {
            Label lbl = new Label();
            lbl.Text = labelText;
            lbl.Location = new Point(0, y + S(4));
            lbl.Size = new Size(S(125), S(24));
            parent.Controls.Add(lbl);

            TextBox tb = new TextBox();
            tb.Location = new Point(S(136), y + S(1));
            tb.Size = new Size(S(368), S(26));
            tb.BackColor = MacTheme.CardWhite;
            tb.ForeColor = MacTheme.InkBlack;
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.Text = val != null ? val : "";
            parent.Controls.Add(tb);
            return tb;
        }

        private static int IntervalToIndex(int mins)
        {
            if (mins <= 0) return 0;
            if (mins <= 5) return 1;
            if (mins <= 10) return 2;
            if (mins <= 15) return 3;
            if (mins <= 30) return 4;
            return 5;
        }

        private static int IndexToInterval(int idx)
        {
            switch (idx)
            {
                case 0: return 0;
                case 1: return 5;
                case 2: return 10;
                case 3: return 15;
                case 4: return 30;
                default: return 60;
            }
        }

        internal void UpdateSummary(UsageSnapshot snap, bool refreshing, string errMsg)
        {
            _lastSnap = snap;
            if (_previewBox != null && _panelAppearance != null && _panelAppearance.Visible)
            {
                _previewBox.Invalidate();
            }

            _btnRefreshNow.Enabled = !refreshing;
            _btnRefreshNow.Text = refreshing ? "刷新中..." : "立即刷新";

            if (snap == null || snap.Groups == null || snap.Groups.Count == 0)
            {
                _lblSummary.Text = refreshing
                    ? "正在调用 agy.exe -p \"/usage\" 获取最新额度，请稍候（约 10~20 秒）..."
                    : (string.IsNullOrEmpty(errMsg) ? "暂无额度数据" : ("上次刷新失败：" + errMsg));
                return;
            }

            int? g5, g1, c5, c1, x5, x1, k5, k1;
            snap.TryGetPrimaryPercents("Gemini Models", out g5, out g1);
            snap.TryGetPrimaryPercents("Claude and GPT models", out c5, out c1);
            snap.TryGetPrimaryPercents("Codex (GPT)", out x5, out x1);
            snap.TryGetPrimaryPercents("Claude Code", out k5, out k1);
            string line1 = string.Format("AGY(Gem)：{0}/{1}  AGY(Cla/GPT)：{2}/{3}  更新：{4}",
                g5.HasValue ? g5.Value + "%" : "--",
                g1.HasValue ? g1.Value + "%" : "--",
                c5.HasValue ? c5.Value + "%" : "--",
                c1.HasValue ? c1.Value + "%" : "--",
                snap.UpdatedDisplay);
            string subPart = string.Format("Codex(GPT)：{0}/{1}  Claude Code：{2}/{3}",
                x5.HasValue ? x5.Value + "%" : "--",
                x1.HasValue ? x1.Value + "%" : "--",
                k5.HasValue ? k5.Value + "%" : "--",
                k1.HasValue ? k1.Value + "%" : "--");
            string line2 = refreshing
                ? (subPart + "   刷新中...")
                : (string.IsNullOrEmpty(errMsg) ? subPart : (subPart + "  异常：" + errMsg));
            _lblSummary.Text = line1 + Environment.NewLine + line2;
        }

        private void OnSaveClick(object sender, EventArgs e)
        {
            AppConfig next = _draft.Clone();
            next.IconStyle = _cmbStyle.SelectedIndex == 1 ? "VerticalBars" : (_cmbStyle.SelectedIndex == 2 ? "DualNumbers" : "HorizontalBars");
            next.PrimaryGroup = _cmbGroup.SelectedIndex == 3 ? "Claude Code"
                : (_cmbGroup.SelectedIndex == 2 ? "Codex (GPT)"
                : (_cmbGroup.SelectedIndex == 1 ? "Claude and GPT models" : "Gemini Models"));
            next.RefreshIntervalMinutes = IndexToInterval(_cmbInterval.SelectedIndex);
            next.WarnPercent = (int)_numWarn.Value;
            next.DangerPercent = (int)_numDanger.Value;
            next.ProxyUrl = _txtProxy.Text.Trim();
            next.AgyPath = _txtAgyPath.Text.Trim();
            next.CodexPath = _txtCodexPath.Text.Trim();
            next.ClaudePath = _txtClaudePath.Text.Trim();
            next.EnableCodex = _chkEnableCodex.Checked;
            next.EnableClaude = _chkEnableClaude.Checked;
            next.DisableTlsMlkem = _chkTls.Checked;
            next.AutoStart = _chkAutoStart.Checked;
            next.BlurMode = _cmbBlurMode.SelectedIndex == 1 ? "Pixel" : "CRT";
            next.BlurAmount = _sldBlur.Value;
            next.ScanlineAmount = _sldScanline.Value;
            next.VignetteAmount = _sldVignette.Value;
            next.GrainAmount = _sldGrain.Value;
            next.WarmthAmount = _sldWarmth.Value;
            next.DesaturateAmount = _sldDesat.Value;
            next.Normalize();

            _cfg = next.Clone();
            _draft = next.Clone();
            SyncAppearanceControlsFromDraft();
            _savedHintTimer.Stop();
            if (ConfigSaved != null) ConfigSaved(next);
            Close();
        }
    }

    internal sealed class AudioSpectrumService : IDisposable
    {
        [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
        private class MMDeviceEnumeratorComObject { }

        [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDeviceEnumerator
        {
            int EnumAudioEndpoints(int dataFlow, int dwStateMask, out IntPtr ppDevices);
            [PreserveSig]
            int GetDefaultAudioEndpoint(int dataFlow, int role, out IMMDevice ppEndpoint);
        }

        [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDevice
        {
            [PreserveSig]
            int Activate(ref Guid iid, int dwClsCtx, IntPtr pActivationParams, [MarshalAs(UnmanagedType.IUnknown)] out object ppInterface);
            [PreserveSig]
            int OpenPropertyStore(int stgmAccess, out IntPtr ppProperties);
            [PreserveSig]
            int GetId([MarshalAs(UnmanagedType.LPWStr)] out string ppstrId);
        }

        [ComImport, Guid("1CB9AD4C-DBFA-4c32-B178-C2F568A703B2"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAudioClient
        {
            [PreserveSig]
            int Initialize(int shareMode, int streamFlags, long hnsBufferDuration, long hnsPeriodicity, IntPtr pFormat, ref Guid audioSessionGuid);
            [PreserveSig]
            int GetBufferSize(out uint pNumBufferFrames);
            [PreserveSig]
            int GetStreamLatency(out long phnsLatency);
            [PreserveSig]
            int GetCurrentPadding(out uint pNumPaddingFrames);
            [PreserveSig]
            int IsFormatSupported(int shareMode, IntPtr pFormat, out IntPtr ppClosestMatch);
            [PreserveSig]
            int GetMixFormat(out IntPtr ppDeviceFormat);
            [PreserveSig]
            int GetDevicePeriod(out long phnsDefaultDevicePeriod, out long phnsMinimumDevicePeriod);
            [PreserveSig]
            int Start();
            [PreserveSig]
            int Stop();
            [PreserveSig]
            int Reset();
            [PreserveSig]
            int SetEventHandle(IntPtr eventHandle);
            [PreserveSig]
            int GetService(ref Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);
        }

        [ComImport, Guid("C8ADBD64-E71E-48a0-A4DE-185C395CD317"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAudioCaptureClient
        {
            [PreserveSig]
            int GetBuffer(out IntPtr ppData, out uint pNumFramesToRead, out int pdwFlags, out ulong pu64DevicePosition, out ulong pu64QPCPosition);
            [PreserveSig]
            int ReleaseBuffer(uint numFramesRead);
            [PreserveSig]
            int GetNextPacketSize(out uint pNumFramesInNextPacket);
        }

        private const int N = 1024;
        private static readonly int[] BandLo48 = new int[] { 1, 2, 3, 4, 6, 8, 11, 15, 20, 27, 37, 51, 70, 96, 132, 182 };
        private static readonly int[] BandHi48 = new int[] { 2, 3, 4, 6, 8, 11, 15, 20, 27, 37, 51, 70, 96, 132, 182, 280 };

        private readonly float[] _ring = new float[N];
        private int _ringPos = 0;
        private readonly float[] _hann = new float[N];
        private readonly int[] _bitRev = new int[N];
        private readonly float[] _re = new float[N];
        private readonly float[] _im = new float[N];
        private readonly float[] _bands = new float[16];
        private readonly byte[] _bandsByte = new byte[16];
        private readonly object _bandLock = new object();

        private volatile bool _stop = false;
        private volatile bool _isPlaying = false;
        private int _lastSoundTick = 0;
        private int _sampleRate = 48000;
        private float _agcFloor = -52f;
        private float[] _tmpFloat = new float[4096];
        private short[] _tmpShort = new short[4096];
        private Thread _worker;

        internal AudioSpectrumService()
        {
            for (int i = 0; i < N; i++)
            {
                _hann[i] = 0.5f * (1f - (float)Math.Cos(2.0 * Math.PI * i / (N - 1)));
                int rev = 0, x = i;
                for (int b = 0; b < 10; b++) { rev = (rev << 1) | (x & 1); x >>= 1; }
                _bitRev[i] = rev;
            }
            _worker = new Thread(RunLoop);
            _worker.IsBackground = true;
            try { _worker.SetApartmentState(ApartmentState.MTA); } catch { }
            _worker.Start();
        }

        internal bool IsPlaying { get { return _isPlaying; } }

        internal float[] GetBandsCopy()
        {
            float[] dst = new float[16];
            lock (_bandLock) { Array.Copy(_bands, dst, 16); }
            return dst;
        }

        internal byte[] GetBandsByteCopy()
        {
            byte[] dst = new byte[16];
            lock (_bandLock) { Array.Copy(_bandsByte, dst, 16); }
            return dst;
        }

        private void RunLoop()
        {
            Guid iidClient = new Guid("1CB9AD4C-DBFA-4c32-B178-C2F568A703B2");
            Guid iidCapture = new Guid("C8ADBD64-E71E-48a0-A4DE-185C395CD317");
            Guid emptyGuid = Guid.Empty;

            while (!_stop)
            {
                IMMDeviceEnumerator enumerator = null;
                IMMDevice device = null;
                IAudioClient client = null;
                IAudioCaptureClient capture = null;
                IntPtr pFmt = IntPtr.Zero;

                try
                {
                    enumerator = (IMMDeviceEnumerator)new MMDeviceEnumeratorComObject();
                    if (enumerator.GetDefaultAudioEndpoint(0, 1, out device) != 0 || device == null)
                    {
                        Thread.Sleep(1000);
                        continue;
                    }
                    string curDevId = null;
                    try { device.GetId(out curDevId); } catch { curDevId = null; }
                    object objClient;
                    if (device.Activate(ref iidClient, 23, IntPtr.Zero, out objClient) != 0 || objClient == null)
                    {
                        Thread.Sleep(1000);
                        continue;
                    }
                    client = (IAudioClient)objClient;
                    if (client.GetMixFormat(out pFmt) != 0 || pFmt == IntPtr.Zero)
                    {
                        Thread.Sleep(1000);
                        continue;
                    }

                    short wFormatTag = Marshal.ReadInt16(pFmt, 0);
                    int channels = Math.Max(1, (int)Marshal.ReadInt16(pFmt, 2));
                    _sampleRate = Math.Max(8000, Marshal.ReadInt32(pFmt, 4));
                    int bitsPerSample = Marshal.ReadInt16(pFmt, 14);
                    bool isFloat = (wFormatTag == 3) || (((ushort)wFormatTag == 0xFFFE) && Marshal.ReadInt32(pFmt, 24) == 3);

                    int hrInit = client.Initialize(0, 0x00020000, 500000, 0, pFmt, ref emptyGuid);
                    Marshal.FreeCoTaskMem(pFmt);
                    pFmt = IntPtr.Zero;
                    if (hrInit != 0)
                    {
                        Thread.Sleep(1000);
                        continue;
                    }

                    object objCap;
                    if (client.GetService(ref iidCapture, out objCap) != 0 || objCap == null)
                    {
                        Thread.Sleep(1000);
                        continue;
                    }
                    capture = (IAudioCaptureClient)objCap;
                    if (client.Start() != 0)
                    {
                        Thread.Sleep(1000);
                        continue;
                    }

                    int lastDevCheckTick = Environment.TickCount;
                    while (!_stop)
                    {
                        int loopTick = Environment.TickCount;
                        if (unchecked((uint)(loopTick - lastDevCheckTick)) >= 1000U)
                        {
                            lastDevCheckTick = loopTick;
                            IMMDevice probeDev = null;
                            try
                            {
                                if (enumerator.GetDefaultAudioEndpoint(0, 1, out probeDev) == 0 && probeDev != null)
                                {
                                    string nextId = null;
                                    probeDev.GetId(out nextId);
                                    if (!string.IsNullOrEmpty(nextId) && !string.Equals(nextId, curDevId, StringComparison.OrdinalIgnoreCase))
                                    {
                                        break;
                                    }
                                }
                            }
                            catch { break; }
                            finally
                            {
                                try { if (probeDev != null) Marshal.FinalReleaseComObject(probeDev); } catch { }
                            }
                        }
                        bool anyNonSilent = false;
                        float chunkPeak = 0f;
                        uint pktFrames = 0;
                        int hr = capture.GetNextPacketSize(out pktFrames);
                        if (hr < 0) break;

                        while (pktFrames > 0 && !_stop)
                        {
                            IntPtr pData;
                            uint numFrames;
                            int flags;
                            ulong devPos, qpcPos;
                            hr = capture.GetBuffer(out pData, out numFrames, out flags, out devPos, out qpcPos);
                            if (hr < 0) break;
                            try
                            {
                                bool silentFlag = (flags & 0x2) != 0;
                                int samples = (int)numFrames * channels;
                                if (!silentFlag && numFrames > 0 && pData != IntPtr.Zero)
                                {
                                    if (isFloat && bitsPerSample == 32)
                                    {
                                        if (_tmpFloat.Length < samples) _tmpFloat = new float[samples];
                                        Marshal.Copy(pData, _tmpFloat, 0, samples);
                                        for (uint f = 0; f < numFrames; f++)
                                        {
                                            float sum = 0f;
                                            int baseIdx = (int)f * channels;
                                            for (int ch = 0; ch < channels; ch++) sum += _tmpFloat[baseIdx + ch];
                                            float mono = sum / channels;
                                            float a = mono < 0f ? -mono : mono;
                                            if (a > chunkPeak) chunkPeak = a;
                                            _ring[_ringPos] = mono;
                                            _ringPos = (_ringPos + 1) & (N - 1);
                                        }
                                        anyNonSilent = true;
                                    }
                                    else if (!isFloat && bitsPerSample == 16)
                                    {
                                        if (_tmpShort.Length < samples) _tmpShort = new short[samples];
                                        Marshal.Copy(pData, _tmpShort, 0, samples);
                                        for (uint f = 0; f < numFrames; f++)
                                        {
                                            float sum = 0f;
                                            int baseIdx = (int)f * channels;
                                            for (int ch = 0; ch < channels; ch++) sum += _tmpShort[baseIdx + ch] / 32768f;
                                            float mono = sum / channels;
                                            float a = mono < 0f ? -mono : mono;
                                            if (a > chunkPeak) chunkPeak = a;
                                            _ring[_ringPos] = mono;
                                            _ringPos = (_ringPos + 1) & (N - 1);
                                        }
                                        anyNonSilent = true;
                                    }
                                }
                            }
                            finally
                            {
                                capture.ReleaseBuffer(numFrames);
                            }
                            if (capture.GetNextPacketSize(out pktFrames) < 0) break;
                        }

                        int nowTicks = Environment.TickCount;
                        if (anyNonSilent && chunkPeak > 0.0012f)
                        {
                            _lastSoundTick = nowTicks;
                            _isPlaying = true;
                        }
                        else if (_isPlaying && unchecked((uint)(nowTicks - _lastSoundTick)) > 750U)
                        {
                            _isPlaying = false;
                            lock (_bandLock)
                            {
                                for (int b = 0; b < 16; b++) { _bands[b] = 0f; _bandsByte[b] = 0; }
                            }
                        }

                        if (_isPlaying) ComputeSpectrum();
                        Thread.Sleep(18);
                    }
                }
                catch
                {
                    Thread.Sleep(800);
                }
                finally
                {
                    if (pFmt != IntPtr.Zero) { try { Marshal.FreeCoTaskMem(pFmt); } catch { } }
                    if (client != null) { try { client.Stop(); } catch { } }
                    try { if (capture != null) Marshal.FinalReleaseComObject(capture); } catch { }
                    try { if (client != null) Marshal.FinalReleaseComObject(client); } catch { }
                    try { if (device != null) Marshal.FinalReleaseComObject(device); } catch { }
                    try { if (enumerator != null) Marshal.FinalReleaseComObject(enumerator); } catch { }
                }
                if (!_stop) Thread.Sleep(500);
            }
        }

        private void ComputeSpectrum()
        {
            int rp = _ringPos;
            for (int i = 0; i < N; i++)
            {
                int idx = (rp + i) & (N - 1);
                _re[_bitRev[i]] = _ring[idx] * _hann[i];
                _im[i] = 0f;
            }
            for (int len = 2; len <= N; len <<= 1)
            {
                int half = len >> 1;
                double angStep = -2.0 * Math.PI / len;
                float wMulRe = (float)Math.Cos(angStep);
                float wMulIm = (float)Math.Sin(angStep);
                for (int i = 0; i < N; i += len)
                {
                    float wRe = 1f, wIm = 0f;
                    for (int j = 0; j < half; j++)
                    {
                        int u = i + j, v = u + half;
                        float tRe = _re[v] * wRe - _im[v] * wIm;
                        float tIm = _re[v] * wIm + _im[v] * wRe;
                        _re[v] = _re[u] - tRe;
                        _im[v] = _im[u] - tIm;
                        _re[u] += tRe;
                        _im[u] += tIm;
                        float nRe = wRe * wMulRe - wIm * wMulIm;
                        wIm = wRe * wMulIm + wIm * wMulRe;
                        wRe = nRe;
                    }
                }
            }

            float srScale = 48000f / _sampleRate;
            float maxDb = -90f;
            float[] rawDb = new float[16];
            for (int b = 0; b < 16; b++)
            {
                int k0 = Math.Max(1, (int)Math.Floor(BandLo48[b] * srScale));
                int k1 = Math.Min(N / 2 - 1, Math.Max(k0, (int)Math.Ceiling(BandHi48[b] * srScale)));
                double sumSq = 0.0;
                for (int k = k0; k <= k1; k++)
                {
                    double m2 = (double)_re[k] * _re[k] + (double)_im[k] * _im[k];
                    sumSq += m2;
                }
                double rms = Math.Sqrt(sumSq / (k1 - k0 + 1)) / (N * 0.25);
                float db = (float)(20.0 * Math.Log10(rms + 1e-6)) + b * 0.68f;
                rawDb[b] = db;
                if (db > maxDb) maxDb = db;
            }
            float targetFloor = Math.Max(-58f, Math.Min(-34f, maxDb - 36f));
            _agcFloor = _agcFloor * 0.94f + targetFloor * 0.06f;

            lock (_bandLock)
            {
                for (int b = 0; b < 16; b++)
                {
                    float norm = (rawDb[b] - _agcFloor) / 36f;
                    if (norm < 0f) norm = 0f;
                    if (norm > 1f) norm = 1f;
                    float target = norm * 15f;
                    float prev = _bands[b];
                    float smooth = (target > prev) ? (prev + (target - prev) * 0.65f) : (prev + (target - prev) * 0.30f);
                    if (smooth < 0.05f) smooth = 0f;
                    if (smooth > 15f) smooth = 15f;
                    _bands[b] = smooth;
                    int bi = (int)Math.Round(smooth);
                    _bandsByte[b] = (byte)(bi < 0 ? 0 : (bi > 15 ? 15 : bi));
                }
            }
        }

        public void Dispose()
        {
            _stop = true;
            try { if (_worker != null && _worker.IsAlive) _worker.Join(300); } catch { }
        }
    }

    internal sealed class Stm32SerialBridge : IDisposable
    {
        private readonly object _portLock = new object();
        private SerialPort _port;
        private string _activePortName = "";
        private DateTime _lastScanUtc = DateTime.MinValue;
        private long _lastRxBytes = -1;
        private long _lastTxBytes = -1;
        private DateTime _lastNetUtc = DateTime.MinValue;
        private int _rxKbps = 0;
        private int _txKbps = 0;
        private int _proxyMs = -1;
        private DateTime _lastProxyProbeUtc = DateTime.MinValue;
        private int _proxyProbing = 0;

        internal void PushFrame(AppConfig cfg, UsageSnapshot snap, SysMonitorSnapshot sys, WeatherSnapshot ws, AiState[] pets)
        {
            if (cfg == null || !cfg.EnableStm32Serial)
            {
                ClosePort();
                return;
            }

            SampleNetworkAndProxy();
            string line = BuildFrame(snap, sys, ws, pets);

            lock (_portLock)
            {
                if (_port == null || !_port.IsOpen)
                {
                    if ((DateTime.UtcNow - _lastScanUtc).TotalSeconds < 3.0) return;
                    _lastScanUtc = DateTime.UtcNow;
                    if (!TryOpenPort(cfg.Stm32ComPort)) return;
                }
                try
                {
                    _port.Write(line);
                }
                catch
                {
                    ClosePortUnlocked();
                }
            }
        }

        internal void PushAudioFrame(AppConfig cfg, bool active, byte[] bands16)
        {
            if (cfg == null || !cfg.EnableStm32Serial) return;
            string line;
            if (active && bands16 != null && bands16.Length >= 16)
            {
                StringBuilder sb = new StringBuilder(52);
                sb.Append("A|1");
                for (int i = 0; i < 16; i++)
                {
                    sb.Append(',');
                    sb.Append(bands16[i].ToString(CultureInfo.InvariantCulture));
                }
                sb.Append('\n');
                line = sb.ToString();
            }
            else
            {
                line = "A|0\n";
            }

            lock (_portLock)
            {
                if (_port == null || !_port.IsOpen) return;
                try
                {
                    _port.Write(line);
                }
                catch
                {
                    ClosePortUnlocked();
                }
            }
        }

        private void SampleNetworkAndProxy()
        {
            DateTime now = DateTime.UtcNow;
            try
            {
                long rx = 0, tx = 0;
                NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
                for (int i = 0; i < nics.Length; i++)
                {
                    NetworkInterface ni = nics[i];
                    if (ni.OperationalStatus != OperationalStatus.Up) continue;
                    if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback ||
                        ni.NetworkInterfaceType == NetworkInterfaceType.Tunnel) continue;
                    IPv4InterfaceStatistics st = ni.GetIPv4Statistics();
                    rx += st.BytesReceived;
                    tx += st.BytesSent;
                }
                if (_lastRxBytes >= 0 && _lastNetUtc != DateTime.MinValue)
                {
                    double dt = (now - _lastNetUtc).TotalSeconds;
                    if (dt >= 0.2 && rx >= _lastRxBytes && tx >= _lastTxBytes)
                    {
                        _rxKbps = (int)Math.Round((rx - _lastRxBytes) / 1024.0 / dt);
                        _txKbps = (int)Math.Round((tx - _lastTxBytes) / 1024.0 / dt);
                    }
                }
                _lastRxBytes = rx;
                _lastTxBytes = tx;
                _lastNetUtc = now;
            }
            catch { }

            if ((now - _lastProxyProbeUtc).TotalSeconds >= 5.0 && Interlocked.CompareExchange(ref _proxyProbing, 1, 0) == 0)
            {
                _lastProxyProbeUtc = now;
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    try
                    {
                        Stopwatch sw = Stopwatch.StartNew();
                        using (TcpClient tc = new TcpClient())
                        {
                            IAsyncResult ar = tc.BeginConnect("127.0.0.1", 10808, null, null);
                            if (ar.AsyncWaitHandle.WaitOne(250, false) && tc.Connected)
                            {
                                tc.EndConnect(ar);
                                sw.Stop();
                                _proxyMs = (int)Math.Max(1, sw.ElapsedMilliseconds);
                            }
                            else
                            {
                                _proxyMs = -1;
                            }
                        }
                    }
                    catch
                    {
                        _proxyMs = -1;
                    }
                    finally
                    {
                        Interlocked.Exchange(ref _proxyProbing, 0);
                    }
                });
            }
        }

        private bool TryOpenPort(string preferredPort)
        {
            try
            {
                string[] ports = SerialPort.GetPortNames();
                if (ports == null || ports.Length == 0) return false;

                string target = "";
                if (!string.IsNullOrEmpty(preferredPort))
                {
                    for (int i = 0; i < ports.Length; i++)
                    {
                        if (string.Equals(ports[i], preferredPort, StringComparison.OrdinalIgnoreCase))
                        {
                            target = ports[i];
                            break;
                        }
                    }
                }
                if (string.IsNullOrEmpty(target))
                {
                    // Pick highest COM port (typical for newly plugged USB CDC device)
                    Array.Sort(ports, StringComparer.OrdinalIgnoreCase);
                    target = ports[ports.Length - 1];
                }

                SerialPort sp = new SerialPort(target, 115200, Parity.None, 8, StopBits.One);
                sp.Encoding = Encoding.UTF8;
                sp.DtrEnable = true;
                sp.RtsEnable = true;
                sp.WriteTimeout = 300;
                sp.Open();
                _port = sp;
                _activePortName = target;
                AppLog.Write("INFO", "STM32 USB 串口已连接: " + target);
                return true;
            }
            catch
            {
                ClosePort();
                return false;
            }
        }

        private string BuildFrame(UsageSnapshot snap, SysMonitorSnapshot sys, WeatherSnapshot ws, AiState[] pets)
        {
            DateTime bj = DateTime.UtcNow.AddHours(8);
            string[] wds = new string[] { "周日", "周一", "周二", "周三", "周四", "周五", "周六" };
            string timeStr = bj.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
            string dateStr = bj.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            string wd = wds[(int)bj.DayOfWeek];

            string cond = "晴";
            string temp = "--";
            string tmin = "--";
            string tmax = "--";
            int appC = 0, hum = 0, wind = 0, precip = 0;
            string hourly12 = "0,0,0,0,0,0,0,0,0,0,0,0";
            string slots6 = "--:晴:--;--:晴:--;--:晴:--;--:晴:--;--:晴:--;--:晴:--";
            if (ws != null && ws.HasData)
            {
                cond = string.IsNullOrEmpty(ws.Condition) ? "晴" : ws.Condition;
                temp = ((int)Math.Round(ws.TempC)).ToString(CultureInfo.InvariantCulture);
                tmin = ((int)Math.Round(ws.MinC)).ToString(CultureInfo.InvariantCulture);
                tmax = ((int)Math.Round(ws.MaxC)).ToString(CultureInfo.InvariantCulture);
                appC = (int)Math.Round(ws.ApparentC);
                hum = ws.HumidityPct;
                wind = (int)Math.Round(ws.WindKmh);
                precip = ws.PrecipProbPct;

                if (ws.HourlyTemps != null && ws.HourlyTemps.Length >= 24)
                {
                    string[] hParts = new string[12];
                    for (int i = 0; i < 12; i++)
                    {
                        hParts[i] = ws.HourlyTemps[i * 2].ToString(CultureInfo.InvariantCulture);
                    }
                    hourly12 = string.Join(",", hParts);

                    int curH = bj.Hour;
                    int[] offsets = new int[] { 1, 2, 3, 4, 6, 9 };
                    string[] sParts = new string[6];
                    for (int i = 0; i < 6; i++)
                    {
                        int th = (curH + offsets[i]) % 24;
                        string sc = (ws.HourlyConds != null && th < ws.HourlyConds.Length && !string.IsNullOrEmpty(ws.HourlyConds[th]))
                            ? ws.HourlyConds[th] : cond;
                        sParts[i] = string.Format(CultureInfo.InvariantCulture, "{0:D2}:{1}:{2}", th, sc, ws.HourlyTemps[th]);
                    }
                    slots6 = string.Join(";", sParts);
                }
            }

            string agy = FormatGroupTriplet(snap, "Gemini Models");
            string cdx = FormatGroupTriplet(snap, "Codex (GPT)");
            string cld = FormatGroupTriplet(snap, "Claude Code");

            int cpu = sys != null ? (int)Math.Round(sys.CpuPct) : 0;
            int ram = sys != null ? (int)Math.Round(sys.MemUsedPct) : 0;
            int memUsedT = sys != null ? (int)Math.Round(sys.MemUsedGB * 10.0) : 0;
            int memTotT = sys != null ? (int)Math.Round(sys.MemTotalGB * 10.0) : 0;
            int uptimeMin = (int)(NativeMethods.GetTickCount64() / 60000UL);

            return string.Format(CultureInfo.InvariantCulture,
                "S|{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}|{10},{11},{12},{13},-1|{14},{15},{16},{17}|{18},{19},{20},{21}|{22}|{23}|{24},{25},{26}\n",
                timeStr, dateStr, wd, cond, temp, tmin, tmax, agy, cdx, cld,
                cpu, ram, memUsedT, memTotT,
                _rxKbps, _txKbps, _proxyMs, uptimeMin,
                appC, hum, wind, precip,
                hourly12, slots6, (int)pets[0], (int)pets[1], (int)pets[2]);
        }

        private static string MapWeatherAscii(string zh)
        {
            if (zh == "晴") return "Clear";
            if (zh == "多云") return "Cloudy";
            if (zh == "阴") return "Overcast";
            if (zh == "雾") return "Fog";
            if (zh == "细雨") return "Drizzle";
            if (zh == "雨") return "Rain";
            if (zh == "雪") return "Snow";
            if (zh == "雷雨") return "Storm";
            return "Clear";
        }

        private static string FormatGroupTriplet(UsageSnapshot snap, string groupName)
        {
            if (snap == null || snap.Groups == null) return "-1,-1,--";
            for (int i = 0; i < snap.Groups.Count; i++)
            {
                QuotaGroup g = snap.Groups[i];
                if (g == null || !string.Equals(g.Name, groupName, StringComparison.OrdinalIgnoreCase)) continue;
                int p5h = -1;
                int p1w = -1;
                string rst = "--";
                if (g.Buckets != null)
                {
                    for (int j = 0; j < g.Buckets.Count; j++)
                    {
                        QuotaBucket b = g.Buckets[j];
                        if (string.Equals(b.Window, "5h", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(b.Name, "5h", StringComparison.OrdinalIgnoreCase))
                        {
                            p5h = b.Percent;
                            rst = FormatResetAscii(b.ResetTimeUtc);
                        }
                        else if (string.Equals(b.Window, "1w", StringComparison.OrdinalIgnoreCase) ||
                                 string.Equals(b.Window, "weekly", StringComparison.OrdinalIgnoreCase) ||
                                 string.Equals(b.Window, "7d", StringComparison.OrdinalIgnoreCase) ||
                                 string.Equals(b.Name, "1w", StringComparison.OrdinalIgnoreCase))
                        {
                            p1w = b.Percent;
                        }
                    }
                }
                return string.Format(CultureInfo.InvariantCulture, "{0},{1},{2}", p5h, p1w, rst);
            }
            return "-1,-1,--";
        }

        private static string FormatResetAscii(string utcIso)
        {
            if (string.IsNullOrEmpty(utcIso)) return "--";
            DateTime utc;
            if (!DateTime.TryParse(utcIso, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out utc))
                return "--";
            TimeSpan diff = utc - DateTime.UtcNow;
            if (diff.TotalSeconds <= 0) return "now";
            if (diff.TotalMinutes < 60) return ((int)Math.Ceiling(diff.TotalMinutes)).ToString(CultureInfo.InvariantCulture) + "m";
            if (diff.TotalHours < 24) return string.Format(CultureInfo.InvariantCulture, "{0}h{1}m", (int)diff.TotalHours, diff.Minutes);
            return string.Format(CultureInfo.InvariantCulture, "{0}d{1}h", (int)diff.TotalDays, diff.Hours);
        }

        private void ClosePort()
        {
            lock (_portLock)
            {
                ClosePortUnlocked();
            }
        }

        private void ClosePortUnlocked()
        {
            if (_port != null)
            {
                try { if (_port.IsOpen) _port.Close(); } catch { }
                try { _port.Dispose(); } catch { }
                _port = null;
                _activePortName = "";
            }
        }

        public void Dispose()
        {
            ClosePort();
        }
    }

    internal class TrayAppHost : ApplicationContext
    {
        private readonly string _baseDir;
        private readonly string _configPath;
        private readonly string _cachePath;
        private readonly JavaScriptSerializer _json = new JavaScriptSerializer();
        private readonly Control _invoker;

        private AppConfig _cfg;
        private UsageSnapshot _snap;
        private string _lastError = "";
        private int _isRefreshing = 0;

        private NotifyIcon _tray;
        private HoverCardForm _hoverCard;
        private FloatingCardForm _floatingCard;
        private ToolStripMenuItem _miFloatingCard;
        private ToolStripMenuItem _miStm32Serial;
        private SettingsForm _settingsForm;
        private WeatherDetailForm _weatherDetailForm;
        private System.Windows.Forms.Timer _refreshTimer;
        private System.Windows.Forms.Timer _hoverTimer;
        private System.Windows.Forms.Timer _hoverDelayTimer;
        private System.Windows.Forms.Timer _sysTimer;
        private System.Windows.Forms.Timer _weatherTimer;
        private System.Windows.Forms.Timer _stm32Timer;
        private System.Windows.Forms.Timer _stm32AudioTimer;
        private WeatherSnapshot _weatherSnap;
        private AiState[] _petStates = { AiState.OFFLINE, AiState.OFFLINE, AiState.OFFLINE };
        private AiActivityMonitor _activityMonitor;
        private readonly Stm32SerialBridge _stm32Bridge = new Stm32SerialBridge();
        private readonly AudioSpectrumService _audioSvc = new AudioSpectrumService();
        private bool _audioWasPlaying = false;
        private int _audioOffSendRemain = 0;
        private readonly SystemMonitorService _sysMon = new SystemMonitorService();
        private SysMetric _sysMetric = SysMetric.Mem;
        private bool _sysSplitMode = false;
        private int _isSysSampling = 0;

        private Point _hotCenter = Point.Empty;
        private long _outsideSinceTick = 0;
        private EventWaitHandle _ipcEvent;
        private volatile bool _exiting = false;
        private Icon _currentIcon;
        private DateTime _resumeCooldownUntilUtc = DateTime.MinValue;
        private DateTime _lastAutoTickUtc = DateTime.UtcNow;
        private volatile bool _isSuspended = false;

        internal TrayAppHost(string baseDir, EventWaitHandle ipcEvent, bool openSettingsOnStart)
        {
            _baseDir = baseDir;
            _ipcEvent = ipcEvent;
            _configPath = Path.Combine(baseDir, "config.json");
            _cachePath = Path.Combine(baseDir, "last-usage.json");

            _invoker = new Control();
            IntPtr h = _invoker.Handle;

            LoadConfig();
            LoadCache();
            SetupTray();
            SetupTimers();
            StartIpcWatcher();
            try { SystemEvents.PowerModeChanged += OnPowerModeChanged; } catch { }

            try
            {
                string exePath = Process.GetCurrentProcess().MainModule.FileName;
                ShortcutHelper.SyncAutoStart(_cfg.AutoStart, exePath);
            }
            catch (Exception ex)
            {
                AppLog.Write("WARN", "同步开机启动项失败: " + ex.Message);
            }

            UpdateTrayVisuals();
            if (_cfg.ShowFloatingCard && _floatingCard != null)
            {
                _floatingCard.ApplyConfigLocation(_cfg);
                _floatingCard.UpdateData(_cfg, _snap, _isRefreshing == 1, _lastError);
                _floatingCard.Show();
            }
            TriggerRefresh(false);

            if (openSettingsOnStart)
            {
                _invoker.BeginInvoke(new MethodInvoker(ShowSettingsWindow));
            }
        }

        private void LoadConfig()
        {
            try
            {
                if (File.Exists(_configPath))
                {
                    string txt = File.ReadAllText(_configPath, Encoding.UTF8);
                    AppConfig loaded = _json.Deserialize<AppConfig>(txt);
                    if (loaded != null)
                    {
                        loaded.Normalize();
                        _cfg = loaded;
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Write("WARN", "读取 config.json 失败，使用默认配置: " + ex.Message);
            }
            _cfg = new AppConfig();
            _cfg.Normalize();
            SaveConfig();
        }

        private void SaveConfig()
        {
            try
            {
                string txt = _json.Serialize(_cfg);
                File.WriteAllText(_configPath, txt, new UTF8Encoding(false));
            }
            catch (Exception ex)
            {
                AppLog.Write("ERROR", "写入 config.json 失败: " + ex.Message);
            }
        }

        private void LoadCache()
        {
            try
            {
                if (File.Exists(_cachePath))
                {
                    string txt = File.ReadAllText(_cachePath, Encoding.UTF8);
                    UsageSnapshot loaded = _json.Deserialize<UsageSnapshot>(txt);
                    if (loaded != null && loaded.Groups != null && loaded.Groups.Count > 0)
                    {
                        _snap = loaded;
                    }
                }
            }
            catch
            {
            }
        }

        private void SaveCache(UsageSnapshot snap)
        {
            try
            {
                string txt = _json.Serialize(snap);
                File.WriteAllText(_cachePath, txt, new UTF8Encoding(false));
            }
            catch
            {
            }
        }

        private void SetupTray()
        {
            _hoverCard = new HoverCardForm();
            _hoverCard.RefreshClicked += delegate(object s, EventArgs e) { TriggerRefresh(true); };
            _hoverCard.SettingsClicked += delegate(object s, EventArgs e)
            {
                _hoverCard.Hide();
                _hoverTimer.Stop();
                ShowSettingsWindow();
            };
            _hoverCard.CloseClicked += delegate(object s, EventArgs e)
            {
                _hoverCard.Hide();
                _hoverTimer.Stop();
            };
            _hoverCard.TabChanged += delegate(object s, EventArgs e)
            {
                if (_hoverCard.ActiveTab == 1)
                {
                    TriggerSystemSample(true);
                }
            };
            _hoverCard.MetricChanged += delegate(SysMetric m)
            {
                _sysMetric = m;
                TriggerSystemSample(true);
            };
            _hoverCard.SplitToggled += delegate(object s, EventArgs e)
            {
                _sysSplitMode = !_sysSplitMode;
                TriggerSystemSample(true);
            };
            _hoverCard.SysRefreshClicked += delegate(object s, EventArgs e)
            {
                TriggerSystemSample(true);
            };

            _floatingCard = new FloatingCardForm();
            _floatingCard.SetAudioService(_audioSvc);
            _activityMonitor = new AiActivityMonitor(delegate(AiState[] states)
            {
                if (_exiting) return;
                _invoker.BeginInvoke(new MethodInvoker(delegate
                {
                    if (_exiting) return;
                    _petStates = states;
                    _floatingCard.SetPetStates(states);
                }));
            });
            _floatingCard.CloseClicked += delegate(object s, EventArgs e)
            {
                _cfg.ShowFloatingCard = false;
                SaveConfig();
                _floatingCard.Hide();
                if (_miFloatingCard != null) _miFloatingCard.Checked = false;
            };
            _floatingCard.PositionChanged += delegate(int x, int y)
            {
                _cfg.FloatingCardX = x;
                _cfg.FloatingCardY = y;
                SaveConfig();
            };
            _floatingCard.WeatherClicked += delegate(object s, EventArgs e)
            {
                ShowWeatherDetailWindow();
            };

            ContextMenuStrip menu = new ContextMenuStrip();
            _miFloatingCard = new ToolStripMenuItem("显示麦金塔小屏");
            _miFloatingCard.Checked = _cfg.ShowFloatingCard;
            _miFloatingCard.Click += delegate(object s, EventArgs e)
            {
                _cfg.ShowFloatingCard = !_cfg.ShowFloatingCard;
                _miFloatingCard.Checked = _cfg.ShowFloatingCard;
                SaveConfig();
                if (_cfg.ShowFloatingCard)
                {
                    _floatingCard.ApplyConfigLocation(_cfg);
                    _floatingCard.UpdateData(_cfg, _snap, _isRefreshing == 1, _lastError);
                    _floatingCard.Show();
                }
                else
                {
                    _floatingCard.Hide();
                }
            };
            ToolStripMenuItem miRefresh = new ToolStripMenuItem("立即刷新额度");
            miRefresh.Click += delegate(object s, EventArgs e) { TriggerRefresh(true); };
            ToolStripMenuItem miSettings = new ToolStripMenuItem("基础设置...");
            miSettings.Click += delegate(object s, EventArgs e) { ShowSettingsWindow(); };
            ToolStripMenuItem miLog = new ToolStripMenuItem("查看日志");
            miLog.Click += delegate(object s, EventArgs e)
            {
                try
                {
                    if (!File.Exists(AppLog.LogPath)) File.WriteAllText(AppLog.LogPath, "", new UTF8Encoding(false));
                    Process.Start("notepad.exe", AppLog.LogPath);
                }
                catch { }
            };
            ToolStripMenuItem miExit = new ToolStripMenuItem("退出");
            miExit.Click += delegate(object s, EventArgs e) { ExitApplication(); };

            menu.Items.Add(_miFloatingCard);
            _miStm32Serial = new ToolStripMenuItem("推送到 STM32 副屏");
            _miStm32Serial.Checked = _cfg.EnableStm32Serial;
            _miStm32Serial.Click += delegate(object s, EventArgs e)
            {
                _cfg.EnableStm32Serial = !_cfg.EnableStm32Serial;
                _miStm32Serial.Checked = _cfg.EnableStm32Serial;
                SaveConfig();
            };
            menu.Items.Add(_miStm32Serial);
            menu.Items.Add(miRefresh);
            menu.Items.Add(miSettings);
            menu.Items.Add(miLog);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(miExit);

            _tray = new NotifyIcon();
            _tray.ContextMenuStrip = menu;
            _tray.Visible = true;
            _tray.MouseDown += OnTrayMouseDown;
            _tray.MouseMove += OnTrayMouseMove;
            _tray.MouseClick += OnTrayMouseClick;
        }

        private void SetupTimers()
        {
            _lastAutoTickUtc = DateTime.UtcNow;
            _refreshTimer = new System.Windows.Forms.Timer();
            _refreshTimer.Tick += delegate(object s, EventArgs e)
            {
                DateTime nowUtc = DateTime.UtcNow;
                if (_cfg.RefreshIntervalMinutes > 0 && (nowUtc - _lastAutoTickUtc).TotalMinutes > (_cfg.RefreshIntervalMinutes + 2.0))
                {
                    _lastAutoTickUtc = nowUtc;
                    _resumeCooldownUntilUtc = nowUtc.AddSeconds(20);
                    AppLog.Write("INFO", "检测到系统时间跳变（可能刚从休眠恢复），延迟本次自动刷新");
                    return;
                }
                _lastAutoTickUtc = nowUtc;
                TriggerRefresh(false);
            };
            ApplyRefreshInterval();

            _hoverTimer = new System.Windows.Forms.Timer();
            _hoverTimer.Interval = 50;
            _hoverTimer.Tick += OnHoverTimerTick;

            _hoverDelayTimer = new System.Windows.Forms.Timer();
            _hoverDelayTimer.Interval = 260;
            _hoverDelayTimer.Tick += OnHoverDelayTick;

            _sysTimer = new System.Windows.Forms.Timer();
            _sysTimer.Interval = 2000;
            _sysTimer.Tick += delegate(object s, EventArgs e)
            {
                bool full = (_hoverCard != null && _hoverCard.Visible && _hoverCard.ActiveTab == 1);
                TriggerSystemSample(full);
            };
            _sysTimer.Start();
            TriggerSystemSample(false);

            _weatherTimer = new System.Windows.Forms.Timer();
            _weatherTimer.Interval = 30 * 60 * 1000;
            _weatherTimer.Tick += delegate(object s, EventArgs e) { TriggerWeatherRefresh(); };
            _weatherTimer.Start();
            TriggerWeatherRefresh();

            _stm32Timer = new System.Windows.Forms.Timer();
            _stm32Timer.Interval = 1000;
            _stm32Timer.Tick += delegate(object s, EventArgs e)
            {
                _stm32Bridge.PushFrame(_cfg, _snap, _sysMon.Current, _weatherSnap, _petStates);
            };
            _stm32Timer.Start();

            _stm32AudioTimer = new System.Windows.Forms.Timer();
            _stm32AudioTimer.Interval = 40;
            _stm32AudioTimer.Tick += delegate(object s, EventArgs e)
            {
                bool playing = _audioSvc != null && _audioSvc.IsPlaying;
                if (playing)
                {
                    _audioWasPlaying = true;
                    _audioOffSendRemain = 0;
                    _stm32Bridge.PushAudioFrame(_cfg, true, _audioSvc.GetBandsByteCopy());
                }
                else if (_audioWasPlaying)
                {
                    _audioWasPlaying = false;
                    _audioOffSendRemain = 2;
                    _stm32Bridge.PushAudioFrame(_cfg, false, null);
                }
                else if (_audioOffSendRemain > 0)
                {
                    _audioOffSendRemain--;
                    _stm32Bridge.PushAudioFrame(_cfg, false, null);
                }
            };
            _stm32AudioTimer.Start();
        }

        private void ApplyRefreshInterval()
        {
            if (_cfg.RefreshIntervalMinutes <= 0)
            {
                _refreshTimer.Stop();
            }
            else
            {
                _refreshTimer.Interval = _cfg.RefreshIntervalMinutes * 60 * 1000;
                _refreshTimer.Start();
            }
        }

        private void StartIpcWatcher()
        {
            Thread t = new Thread(delegate()
            {
                while (!_exiting)
                {
                    try
                    {
                        if (_ipcEvent.WaitOne(1000))
                        {
                            if (_exiting) break;
                            AppLog.Write("INFO", "收到桌面快捷方式唤醒信号，打开基础设置窗口");
                            try { _invoker.BeginInvoke(new MethodInvoker(ShowSettingsWindow)); }
                            catch (Exception ex) { AppLog.Write("ERROR", "IPC 唤起设置窗口失败: " + ex.Message); }
                        }
                    }
                    catch
                    {
                        Thread.Sleep(500);
                    }
                }
            });
            t.IsBackground = true;
            t.Start();
        }

        private void OnTrayMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _hoverDelayTimer.Stop();
                if (_hoverCard.Visible)
                {
                    _hoverCard.Hide();
                    _hoverTimer.Stop();
                    _outsideSinceTick = 0;
                }
            }
        }

        private void OnTrayMouseMove(object sender, MouseEventArgs e)
        {
            if ((Control.MouseButtons & (MouseButtons.Left | MouseButtons.Right)) != 0)
            {
                _hoverDelayTimer.Stop();
                return;
            }
            _hotCenter = Cursor.Position;
            _outsideSinceTick = 0;
            if (!_hoverCard.Visible && !_hoverDelayTimer.Enabled)
            {
                _hoverDelayTimer.Start();
            }
        }

        private void OnHoverDelayTick(object sender, EventArgs e)
        {
            _hoverDelayTimer.Stop();
            if ((Control.MouseButtons & (MouseButtons.Left | MouseButtons.Right)) != 0)
            {
                return;
            }
            Point cur = Cursor.Position;
            Rectangle stillRect = new Rectangle(_hotCenter.X - 22, _hotCenter.Y - 22, 44, 44);
            if (!stillRect.Contains(cur))
            {
                return;
            }
            if (!_hoverCard.Visible)
            {
                _hoverCard.UpdateSystemData(_sysMon.Current);
                _hoverCard.UpdateData(_cfg, _snap, _isRefreshing == 1, _lastError);
                _hoverCard.PositionAbovePoint(_hotCenter);
                _hoverCard.Show();
                _hoverTimer.Start();
                if (_hoverCard.ActiveTab == 1) TriggerSystemSample(true);
            }
        }

        private void OnTrayMouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _hoverDelayTimer.Stop();
                _hotCenter = Cursor.Position;
                _outsideSinceTick = 0;
                TriggerRefresh(true);
                _hoverCard.UpdateSystemData(_sysMon.Current);
                _hoverCard.UpdateData(_cfg, _snap, _isRefreshing == 1, _lastError);
                _hoverCard.PositionAbovePoint(_hotCenter);
                if (!_hoverCard.Visible)
                {
                    _hoverCard.Show();
                    _hoverTimer.Start();
                }
                if (_hoverCard.ActiveTab == 1) TriggerSystemSample(true);
            }
        }

        private void OnHoverTimerTick(object sender, EventArgs e)
        {
            if (!_hoverCard.Visible)
            {
                _hoverTimer.Stop();
                return;
            }

            Point cur = Cursor.Position;
            if ((Control.MouseButtons & MouseButtons.Left) != 0 && !_hoverCard.Bounds.Contains(cur))
            {
                _hoverCard.Hide();
                _hoverTimer.Stop();
                _outsideSinceTick = 0;
                return;
            }

            Rectangle cardBounds = _hoverCard.Bounds;
            cardBounds.Inflate(4, 4);
            Rectangle hotRect = new Rectangle(_hotCenter.X - 18, _hotCenter.Y - 18, 36, 36);

            // Narrow vertical bridge strictly above icon so moving sideways off icon dismisses immediately
            int bTop = Math.Min(_hoverCard.Bottom, _hotCenter.Y);
            int bBottom = Math.Max(_hoverCard.Bottom, _hotCenter.Y + 12);
            Rectangle bridgeRect = Rectangle.FromLTRB(_hotCenter.X - 20, bTop, _hotCenter.X + 20, bBottom);

            bool inside = cardBounds.Contains(cur) || hotRect.Contains(cur) || bridgeRect.Contains(cur);
            if (inside)
            {
                _outsideSinceTick = 0;
                return;
            }

            long now = Environment.TickCount;
            if (_outsideSinceTick == 0)
            {
                _outsideSinceTick = now;
                return;
            }
            if ((now - _outsideSinceTick) >= 80)
            {
                _hoverCard.Hide();
                _hoverTimer.Stop();
                _outsideSinceTick = 0;
            }
        }

        private void OnPowerModeChanged(object sender, PowerModeChangedEventArgs e)
        {
            if (e.Mode == PowerModes.Suspend)
            {
                _isSuspended = true;
                AppLog.Write("INFO", "检测到系统休眠，暂停后台自动刷新");
            }
            else if (e.Mode == PowerModes.Resume)
            {
                _isSuspended = false;
                _resumeCooldownUntilUtc = DateTime.UtcNow.AddSeconds(30);
                _lastAutoTickUtc = DateTime.UtcNow;
                AppLog.Write("INFO", "检测到系统从休眠唤醒，30 秒冷却期内跳过自动刷新");
            }
        }

        private static bool HasAgyGroup(UsageSnapshot snap)
        {
            if (snap == null || snap.Groups == null) return false;
            for (int i = 0; i < snap.Groups.Count; i++)
            {
                string gn = snap.Groups[i].Name;
                if (!string.Equals(gn, "Codex (GPT)", StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(gn, "Claude Code", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private void TriggerRefresh(bool userInitiated)
        {
            if (!userInitiated && (_isSuspended || DateTime.UtcNow < _resumeCooldownUntilUtc))
            {
                AppLog.Write("INFO", "处于休眠/唤醒冷却期，跳过本次后台自动刷新");
                return;
            }
            if (Interlocked.CompareExchange(ref _isRefreshing, 1, 0) != 0)
            {
                return;
            }

            AppConfig cfgSnapshot = _cfg.Clone();
            AppLog.Write("INFO", userInitiated ? "手动触发额度刷新" : "后台定时/启动额度刷新");
            UpdateTrayVisuals();

            Thread worker = new Thread(delegate()
            {
                UsageSnapshot newSnap = null;
                string err = "";
                string partialWarn = "";
                try
                {
                    newSnap = UsageQueryService.QueryAll(cfgSnapshot, out partialWarn);
                }
                catch (Exception ex)
                {
                    err = ex.Message;
                }

                try
                {
                    _invoker.BeginInvoke(new MethodInvoker(delegate()
                    {
                        Interlocked.Exchange(ref _isRefreshing, 0);
                        if (newSnap != null)
                        {
                            if (!HasAgyGroup(newSnap) && _snap != null && _snap.Groups != null)
                            {
                                List<QuotaGroup> preserved = new List<QuotaGroup>();
                                for (int i = 0; i < _snap.Groups.Count; i++)
                                {
                                    string gn = _snap.Groups[i].Name;
                                    if (!string.Equals(gn, "Codex (GPT)", StringComparison.OrdinalIgnoreCase)
                                        && !string.Equals(gn, "Claude Code", StringComparison.OrdinalIgnoreCase))
                                    {
                                        preserved.Add(_snap.Groups[i]);
                                    }
                                }
                                if (preserved.Count > 0)
                                {
                                    newSnap.Groups.InsertRange(0, preserved);
                                }
                            }
                            _snap = newSnap;
                            _lastError = partialWarn;
                            SaveCache(newSnap);
                            int? p5h, p1w, c5h, c1w;
                            newSnap.TryGetPrimaryPercents(_cfg.PrimaryGroup, out p5h, out p1w);
                            newSnap.TryGetPrimaryPercents("Claude Code", out c5h, out c1w);
                            string claudeSummary = (c5h.HasValue || c1w.HasValue)
                                ? string.Format(" | Claude 5h={0}% 1w={1}%",
                                    c5h.HasValue ? c5h.Value.ToString(CultureInfo.InvariantCulture) : "?",
                                    c1w.HasValue ? c1w.Value.ToString(CultureInfo.InvariantCulture) : "?")
                                : "";
                            AppLog.Write("INFO", string.Format("刷新成功: {0} 5h={1}% 1w={2}%{3}{4}",
                                _cfg.PrimaryGroup,
                                p5h.HasValue ? p5h.Value.ToString(CultureInfo.InvariantCulture) : "?",
                                p1w.HasValue ? p1w.Value.ToString(CultureInfo.InvariantCulture) : "?",
                                claudeSummary,
                                string.IsNullOrEmpty(partialWarn) ? "" : (" (" + partialWarn + ")")));
                        }
                        else
                        {
                            _lastError = err;
                            AppLog.Write("ERROR", "刷新失败: " + err);
                        }
                        UpdateTrayVisuals();
                    }));
                }
                catch (Exception ex)
                {
                    Interlocked.Exchange(ref _isRefreshing, 0);
                    AppLog.Write("ERROR", "回写刷新结果失败: " + ex.Message);
                }
            });
            worker.IsBackground = true;
            worker.Start();
        }

        private void TriggerSystemSample(bool full)
        {
            if (_exiting || _isSuspended) return;
            if (Interlocked.CompareExchange(ref _isSysSampling, 1, 0) != 0) return;

            SysMetric metric = _sysMetric;
            bool split = _sysSplitMode;
            Thread t = new Thread(delegate()
            {
                SysMonitorSnapshot sys = null;
                try
                {
                    sys = full ? _sysMon.SampleFull(metric, split, true) : _sysMon.SampleLight(metric, split);
                }
                catch { }
                try
                {
                    if (!_exiting)
                    {
                        _invoker.BeginInvoke(new MethodInvoker(delegate()
                        {
                            Interlocked.Exchange(ref _isSysSampling, 0);
                            if (sys != null && !_exiting)
                            {
                                UpdateTrayTooltipOnly();
                                if (_hoverCard != null)
                                {
                                    _hoverCard.UpdateSystemData(sys);
                                }
                            }
                        }));
                        return;
                    }
                }
                catch { }
                Interlocked.Exchange(ref _isSysSampling, 0);
            });
            t.IsBackground = true;
            t.Start();
        }

        private void UpdateTrayTooltipOnly()
        {
            if (_tray == null) return;
            bool refreshing = (_isRefreshing == 1);
            int? p5h = null;
            int? p1w = null;
            if (_snap != null) _snap.TryGetPrimaryPercents(_cfg.PrimaryGroup, out p5h, out p1w);
            SysMonitorSnapshot sys = _sysMon.Current;
            string sysPart = sys != null
                ? string.Format(" · 内存{0:N0}% CPU{1:N0}%", sys.MemUsedPct, sys.CpuPct)
                : "";
            string tip = string.Format("AGY 5h:{0} 1w:{1}{2}{3}",
                p5h.HasValue ? p5h.Value + "%" : "--",
                p1w.HasValue ? p1w.Value + "%" : "--",
                refreshing ? "(刷)" : "",
                sysPart);
            if (tip.Length > 63) tip = tip.Substring(0, 63);
            _tray.Text = tip;
        }

        private void UpdateTrayVisuals()
        {
            bool refreshing = (_isRefreshing == 1);
            bool hasErr = !string.IsNullOrEmpty(_lastError);
            Icon nextIcon = TrayIconRenderer.Render(_cfg, _snap, refreshing, hasErr);
            Icon prev = _currentIcon;
            _currentIcon = nextIcon;
            _tray.Icon = nextIcon;
            if (prev != null) prev.Dispose();

            UpdateTrayTooltipOnly();

            if (_hoverCard != null && _hoverCard.Visible)
            {
                _hoverCard.UpdateSystemData(_sysMon.Current);
                _hoverCard.UpdateData(_cfg, _snap, refreshing, _lastError);
            }
            if (_floatingCard != null && _floatingCard.Visible)
            {
                _floatingCard.UpdateWeather(_weatherSnap);
                _floatingCard.UpdateData(_cfg, _snap, refreshing, _lastError);
            }
            if (_settingsForm != null && !_settingsForm.IsDisposed)
            {
                _settingsForm.UpdateSummary(_snap, refreshing, _lastError);
            }
        }

        private void ShowSettingsWindow()
        {
            try
            {
                if (_settingsForm == null || _settingsForm.IsDisposed)
                {
                    _settingsForm = new SettingsForm(_cfg);
                    _settingsForm.ConfigSaved += OnConfigSaved;
                    _settingsForm.RefreshRequested += delegate(object s, EventArgs e) { TriggerRefresh(true); };
                    _settingsForm.ExitAppRequested += delegate(object s, EventArgs e) { ExitApplication(); };
                }
                _settingsForm.UpdateSummary(_snap, _isRefreshing == 1, _lastError);
                if (!_settingsForm.Visible) _settingsForm.Show();
                if (_settingsForm.WindowState == FormWindowState.Minimized) _settingsForm.WindowState = FormWindowState.Normal;
                NativeMethods.ShowWindow(_settingsForm.Handle, 9);
                _settingsForm.TopMost = true;
                _settingsForm.TopMost = false;
                _settingsForm.BringToFront();
                NativeMethods.SetForegroundWindow(_settingsForm.Handle);
                _settingsForm.Activate();
                AppLog.Write("INFO", string.Format("基础设置窗口已显示 (Visible={0}, Handle={1})",
                    _settingsForm.Visible, _settingsForm.Handle));
            }
            catch (Exception ex)
            {
                AppLog.Write("ERROR", "ShowSettingsWindow 异常: " + ex.ToString());
            }
        }

        private void OnConfigSaved(AppConfig newCfg)
        {
            _cfg = newCfg;
            SaveConfig();
            ApplyRefreshInterval();
            try
            {
                string exePath = Process.GetCurrentProcess().MainModule.FileName;
                ShortcutHelper.SyncAutoStart(_cfg.AutoStart, exePath);
            }
            catch (Exception ex)
            {
                AppLog.Write("WARN", "更新开机自启失败: " + ex.Message);
            }
            AppLog.Write("INFO", string.Format(
                "已保存设置: style={0} group={1} interval={2}m autoStart={3} blur={4}%({5}) scan={6}% vig={7}% grain={8}% warm={9}% desat={10}% codex={11} claude={12}",
                _cfg.IconStyle, _cfg.PrimaryGroup, _cfg.RefreshIntervalMinutes, _cfg.AutoStart,
                _cfg.BlurAmount, _cfg.BlurMode, _cfg.ScanlineAmount, _cfg.VignetteAmount,
                _cfg.GrainAmount, _cfg.WarmthAmount, _cfg.DesaturateAmount, _cfg.EnableCodex, _cfg.EnableClaude));
            UpdateTrayVisuals();
        }

        private void ShowWeatherDetailWindow()
        {
            if (_weatherDetailForm == null || _weatherDetailForm.IsDisposed)
            {
                _weatherDetailForm = new WeatherDetailForm(_cfg, _weatherSnap);
                _weatherDetailForm.RefreshRequested += delegate(object s, EventArgs e) { TriggerWeatherRefresh(); };
            }
            else
            {
                _weatherDetailForm.UpdateWeather(_cfg, _weatherSnap);
            }
            if (!_weatherDetailForm.Visible) _weatherDetailForm.Show();
            _weatherDetailForm.BringToFront();
            _weatherDetailForm.Activate();
        }

        private void TriggerWeatherRefresh()
        {
            string proxy = _cfg != null ? _cfg.ProxyUrl : "";
            Thread t = new Thread(delegate()
            {
                try
                {
                    WeatherSnapshot ws = WeatherService.Fetch(proxy);
                    if (ws != null && !_exiting)
                    {
                        _invoker.BeginInvoke(new MethodInvoker(delegate()
                        {
                            if (_exiting) return;
                            _weatherSnap = ws;
                            if (_floatingCard != null && !_floatingCard.IsDisposed)
                            {
                                _floatingCard.UpdateWeather(ws);
                            }
                            if (_weatherDetailForm != null && !_weatherDetailForm.IsDisposed)
                            {
                                _weatherDetailForm.UpdateWeather(_cfg, ws);
                            }
                            AppLog.Write("INFO", string.Format("天气已更新: {0} {1} {2:0.#}°C ({3:0.#}~{4:0.#}°C)",
                                ws.CityLabel, ws.Condition, ws.TempC, ws.MinC, ws.MaxC));
                        }));
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Write("WARN", "获取江宁天气失败: " + ex.Message);
                }
            });
            t.IsBackground = true;
            t.Start();
        }

        private void ExitApplication()
        {
            _exiting = true;
            if (_activityMonitor != null) _activityMonitor.Dispose();
            try { SystemEvents.PowerModeChanged -= OnPowerModeChanged; } catch { }
            try { _ipcEvent.Set(); } catch { }
            try { _hoverDelayTimer.Stop(); _hoverDelayTimer.Dispose(); } catch { }
            try { _hoverTimer.Stop(); _hoverTimer.Dispose(); } catch { }
            try { _refreshTimer.Stop(); _refreshTimer.Dispose(); } catch { }
            try { _sysTimer.Stop(); _sysTimer.Dispose(); } catch { }
            try { if (_weatherTimer != null) { _weatherTimer.Stop(); _weatherTimer.Dispose(); } } catch { }
            try { if (_stm32Timer != null) { _stm32Timer.Stop(); _stm32Timer.Dispose(); } } catch { }
            try { if (_stm32AudioTimer != null) { _stm32AudioTimer.Stop(); _stm32AudioTimer.Dispose(); } } catch { }
            try { _audioSvc.Dispose(); } catch { }
            try { _stm32Bridge.Dispose(); } catch { }
            try { _sysMon.Dispose(); } catch { }
            if (_tray != null)
            {
                _tray.Visible = false;
                _tray.Dispose();
            }
            if (_currentIcon != null) _currentIcon.Dispose();
            if (_hoverCard != null && !_hoverCard.IsDisposed) _hoverCard.Close();
            if (_floatingCard != null && !_floatingCard.IsDisposed) _floatingCard.Close();
            if (_settingsForm != null && !_settingsForm.IsDisposed) _settingsForm.Close();
            if (_invoker != null && !_invoker.IsDisposed) _invoker.Dispose();
            AppLog.Write("INFO", "AGY 额度监控退出");
            ExitThread();
        }
    }

    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            NativeMethods.EnableDpiAwareness();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            AppLog.Init(baseDir);

            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += delegate(object sender, ThreadExceptionEventArgs e)
            {
                AppLog.Write("ERROR", "UI 线程未捕获异常: " + (e.Exception != null ? e.Exception.ToString() : "unknown"));
            };
            AppDomain.CurrentDomain.UnhandledException += delegate(object sender, UnhandledExceptionEventArgs e)
            {
                AppLog.Write("ERROR", "AppDomain 未捕获异常: " + (e.ExceptionObject != null ? e.ExceptionObject.ToString() : "unknown"));
            };

            string deskName = NativeMethods.GetCurrentDesktopName();
            bool createdNew = false;
            Mutex mutex = new Mutex(true, @"Local\AgyQuotaTray_Mutex_" + deskName, out createdNew);
            EventWaitHandle ipcEvent = new EventWaitHandle(false, EventResetMode.AutoReset, @"Local\AgyQuotaTray_ShowSettings_" + deskName);

            if (!createdNew)
            {
                try
                {
                    NativeMethods.AllowSetForegroundWindow(-1);
                    ipcEvent.Set();
                }
                catch { }
                ipcEvent.Close();
                mutex.Close();
                return;
            }

            bool openSettings = false;
            if (args != null)
            {
                for (int i = 0; i < args.Length; i++)
                {
                    if (string.Equals(args[i], "--settings", StringComparison.OrdinalIgnoreCase))
                    {
                        openSettings = true;
                    }
                }
            }

            AppLog.Write("INFO", "AGY 额度监控启动 (openSettings=" + openSettings + ", desktop=" + deskName + ")");
            try
            {
                TrayAppHost host = new TrayAppHost(baseDir, ipcEvent, openSettings);
                Application.Run(host);
            }
            finally
            {
                try { ipcEvent.Close(); } catch { }
                try { mutex.ReleaseMutex(); mutex.Close(); } catch { }
            }
        }
    }
}
