using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

[assembly: System.Reflection.AssemblyTitle("QuickLaunch")]
[assembly: System.Reflection.AssemblyDescription("QuickLaunch for Windows 11")]
[assembly: System.Reflection.AssemblyProduct("QuickLaunch")]
[assembly: System.Reflection.AssemblyCopyright("QuickLaunch 2026")]
[assembly: System.Reflection.AssemblyVersion("2.0.0.0")]
[assembly: System.Reflection.AssemblyFileVersion("2.0.0.0")]
[assembly: System.Reflection.AssemblyInformationalVersion("2.0")]

namespace TurboLaunchWin11
{
    public static class AppInfo
    {
        public const string Version = "2.0";
        public const string DisplayName = "QuickLaunch";
    }


    public static class MemoryOptimizer
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool SetProcessWorkingSetSize(IntPtr hProcess, IntPtr dwMinimumWorkingSetSize, IntPtr dwMaximumWorkingSetSize);

        private static long _lastTrimTicks = DateTime.MinValue.Ticks;

        public static void FlushMemorySync()
        {
            try
            {
                GC.Collect(2, GCCollectionMode.Forced, false);
                GC.WaitForPendingFinalizers();
                GC.Collect(2, GCCollectionMode.Forced, false);
                using (Process p = Process.GetCurrentProcess())
                {
                    SetProcessWorkingSetSize(p.Handle, (IntPtr)(-1), (IntPtr)(-1));
                }
            }
            catch { }
        }

        public static void FlushMemoryAsync(int delayMs = 350)
        {
            Task.Run(async () =>
            {
                if (delayMs > 0)
                    await Task.Delay(delayMs);

                long nowTicks = DateTime.UtcNow.Ticks;
                long prevTicks = System.Threading.Interlocked.Read(ref _lastTrimTicks);
                if (nowTicks - prevTicks < TimeSpan.FromSeconds(2).Ticks)
                    return;
                if (System.Threading.Interlocked.CompareExchange(ref _lastTrimTicks, nowTicks, prevTicks) != prevTicks)
                    return;

                try
                {
                    GC.Collect(2, GCCollectionMode.Forced, false);
                    GC.WaitForPendingFinalizers();
                    GC.Collect(2, GCCollectionMode.Forced, false);
                    using (Process p = Process.GetCurrentProcess())
                    {
                        SetProcessWorkingSetSize(p.Handle, (IntPtr)(-1), (IntPtr)(-1));
                    }
                }
                catch { }
            });
        }
    }

    public enum ButtonKind : int
    {
        Program = -1,
        Network = -2,
        Action = -3
    }

    // Icon resolution state for a button slot
    public enum ButtonIconStatus : int
    {
        Valid = 0,        // a real icon (file/associated/system/action badge) was resolved
        Missing = 1,      // the configured icon/command path no longer resolves -> conspicuous invalid icon
        NoIconSource = 2  // action/network/url buttons whose icon is a built-in badge
    }

    public class FontSetting
    {
        public string Name { get; set; }
        public int Size { get; set; }
        public bool Bold { get; set; }
        public bool Italic { get; set; }
        public bool Underline { get; set; }

        public FontSetting()
        {
            ResetDefault();
        }

        public void ResetDefault()
        {
            Name = "Microsoft YaHei UI";
            Size = 9;
            Bold = false;
            Italic = false;
            Underline = false;
        }

        public FontSetting Clone()
        {
            return (FontSetting)this.MemberwiseClone();
        }

        public System.Windows.Media.FontFamily ToWpfFontFamily()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(Name))
                    return new System.Windows.Media.FontFamily(Name);
            }
            catch { }
            return new System.Windows.Media.FontFamily("Microsoft YaHei UI");
        }

        public double ToWpfFontSize()
        {
            int pt = Math.Max(6, Math.Min(36, Size));
            return Math.Round(pt * 96.0 / 72.0, 1);
        }

        public System.Windows.FontWeight ToWpfFontWeight()
        {
            return Bold ? FontWeights.Bold : FontWeights.Normal;
        }

        public System.Windows.FontStyle ToWpfFontStyle()
        {
            return Italic ? FontStyles.Italic : FontStyles.Normal;
        }

        public TextDecorationCollection ToWpfTextDecorations()
        {
            return Underline ? TextDecorations.Underline : null;
        }

        public override string ToString()
        {
            List<string> styles = new List<string>();
            if (Bold) styles.Add("粗体");
            if (Italic) styles.Add("斜体");
            if (Underline) styles.Add("下划线");
            string st = styles.Count > 0 ? (" · " + string.Join("/", styles)) : " · 常规";
            return string.Format("{0}, {1} pt{2}", Name, Size, st);
        }
    }

    public class SoundEventSetting
    {
        public int EventId { get; set; } // 1..6
        // Matches original TurboLaunch registry:
        // 1 = 无 (None), 2 = 默认 (Original Embedded WAVE_*), 3 = 其他 (Custom WAV File)
        public int Mode { get; set; }
        public string CustomFile { get; set; }

        public SoundEventSetting()
        {
            Mode = 2; // Default sound
            CustomFile = "";
        }
    }

    public class ButtonConfig
    {
        public int Index { get; set; }
        public bool Initialized { get; set; }
        public int Kind { get; set; }
        public string Description { get; set; }
        public string HotKey { get; set; }
        public string IconFile { get; set; }
        public int IconNumber { get; set; }

        public string Command { get; set; }
        public string Parameters { get; set; }
        public string WorkingDir { get; set; }
        public bool SeparateMemorySpace { get; set; }
        public bool DropNLaunch { get; set; }
        public bool LaunchOnStartup { get; set; }
        public bool CloseTurboLaunch { get; set; }
        public bool CloseQuickLaunch { get { return CloseTurboLaunch; } set { CloseTurboLaunch = value; } }
        public bool RunAsOtherUser { get; set; }
        public int WindowStyle { get; set; }
        public int Priority { get; set; }

        public int Action { get; set; }
        public bool GetConfirmation { get; set; }

        public string Connection { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public bool Progress { get; set; }
        public bool Redial { get; set; }

        public ButtonConfig()
        {
            Clear();
        }

        public ButtonConfig Clone()
        {
            return (ButtonConfig)this.MemberwiseClone();
        }

        public void Clear()
        {
            Initialized = false;
            Kind = -1;
            Description = "";
            HotKey = "";
            IconFile = "";
            IconNumber = 0;
            Command = "";
            Parameters = "";
            WorkingDir = "";
            SeparateMemorySpace = false;
            DropNLaunch = false;
            LaunchOnStartup = false;
            CloseTurboLaunch = false;
            RunAsOtherUser = false;
            WindowStyle = 0;
            Priority = 0;
            Action = 1;
            GetConfirmation = false;
            Connection = "";
            Login = "";
            Password = "";
            Progress = true;
            Redial = false;
        }
    }

    public class TurboSettings
    {
        public int XPosition { get; set; }
        public int YPosition { get; set; }
        public bool SnappedLeft { get; set; }
        public bool SnappedTop { get; set; }
        public bool SnappedRight { get; set; }
        public bool SnappedBottom { get; set; }

        public int DisplayedGroup { get; set; }
        public int Rows { get; set; }
        public int Columns { get; set; }
        public int Groups { get; set; }
        public int ButtonSpacing { get; set; }
        public bool FlatButtons { get; set; }
        public int IconSize { get; set; }
        public int TitleBar { get; set; }
        public string TitleText { get; set; }
        public bool AlwaysOnTop { get; set; }
        public bool PreventDoubleRuns { get; set; }
        public bool ShowToolTips { get; set; }
        public bool ShowStatusBar { get; set; }
        public int ClockType { get; set; }
        public bool UseLongTime { get; set; }
        public bool UseLongDate { get; set; }
        public bool DereferenceShortcutsOnDrop { get; set; }
        public bool ShowButtonCaptions { get; set; }
        public string GlobalHotKey { get; set; }
        public bool GlobalHotKeyCenterToMouse { get; set; }
        public int DUNRedialMaximum { get; set; }
        public int DUNRedialTimeout { get; set; }
        public bool UseGroupSpinnerInsteadOfIndexTabs { get; set; }
        public int GroupNavLocation { get; set; }
        public int IndexTabStyle { get; set; }
        public bool ProtectChanges { get; set; }
        public string ProtectionPhrase { get; set; }
        public bool ProtectionKeepMenus { get; set; }
        public bool ProtectionKeepDragDrop { get; set; }
        public bool ProtectClosing { get; set; }
        public bool InhibitClose { get; set; }
        public bool InhibitMinimize { get; set; }
        public bool InhibitMove { get; set; }
        public bool IgnoreBlankClicks { get; set; }
        public bool SnapToScreenEdge { get; set; }
        public bool ProcessStartupButtons { get; set; }
        public int Transparency { get; set; }
        public bool ShowInTaskBar { get; set; }
        public int AutoMinimizeOrRollup { get; set; }
        public int PreferredMonitor { get; set; }

        public FontSetting StatusFont { get; set; }
        public FontSetting CaptionFont { get; set; }
        public FontSetting GroupFont { get; set; }

        public string DefaultFolderCommands { get; set; }
        public string DefaultFolderParameters { get; set; }
        public string DefaultFolderIcons { get; set; }
        public string DefaultFolderSounds { get; set; }
        public string DefaultFolderBackups { get; set; }
        public string Language { get; set; }

        public Dictionary<int, SoundEventSetting> SoundEvents { get; set; }

        public string ThemeName { get; set; }
        public int UIScalePercent { get; set; }

        public List<string> GroupNames { get; set; }
        public Dictionary<int, ButtonConfig> Buttons { get; set; }

        public TurboSettings()
        {
            XPosition = 824;
            YPosition = 1020;
            SnappedLeft = false;
            SnappedTop = false;
            SnappedRight = false;
            SnappedBottom = true;
            DisplayedGroup = 1;
            Rows = 3;
            Columns = 10;
            Groups = 7;
            ButtonSpacing = 0;
            FlatButtons = false;
            IconSize = 32;
            TitleBar = 0;
            TitleText = "QuickLaunch";
            AlwaysOnTop = false;
            PreventDoubleRuns = true;
            ShowToolTips = true;
            ShowStatusBar = true;
            ClockType = 0;
            UseLongTime = true;
            UseLongDate = true;
            DereferenceShortcutsOnDrop = true;
            ShowButtonCaptions = false;
            GlobalHotKey = "Ctrl+Alt+Q";
            GlobalHotKeyCenterToMouse = false;
            DUNRedialMaximum = 10;
            DUNRedialTimeout = 5;
            UseGroupSpinnerInsteadOfIndexTabs = false;
            GroupNavLocation = 0;
            IndexTabStyle = 0;
            ProtectChanges = false;
            ProtectionPhrase = "";
            ProtectionKeepMenus = false;
            ProtectionKeepDragDrop = false;
            ProtectClosing = false;
            InhibitClose = false;
            InhibitMinimize = false;
            InhibitMove = false;
            IgnoreBlankClicks = false;
            SnapToScreenEdge = true;
            ProcessStartupButtons = true;
            Transparency = 256;
            ShowInTaskBar = false;
            AutoMinimizeOrRollup = 3;
            PreferredMonitor = 1;

            StatusFont = new FontSetting { Name = "Microsoft YaHei UI", Size = 9 };
            CaptionFont = new FontSetting { Name = "Microsoft YaHei UI", Size = 8 };
            GroupFont = new FontSetting { Name = "Microsoft YaHei UI", Size = 9 };

            DefaultFolderCommands = "";
            DefaultFolderParameters = "";
            DefaultFolderIcons = "";
            DefaultFolderSounds = "";
            DefaultFolderBackups = "";
            Language = "auto";

            SoundEvents = new Dictionary<int, SoundEventSetting>();
            for (int i = 1; i <= 6; i++)
            {
                SoundEvents[i] = new SoundEventSetting { EventId = i, Mode = 2, CustomFile = "" };
            }

            ThemeName = "FluentDark";
            UIScalePercent = 100;

            GroupNames = new List<string>();
            Buttons = new Dictionary<int, ButtonConfig>();
        }

        public int TotalSlots
        {
            get { return Math.Max(1, Rows) * Math.Max(1, Columns) * Math.Max(1, Groups); }
        }

        public ButtonConfig GetButton(int index1Based)
        {
            ButtonConfig cfg;
            if (!Buttons.TryGetValue(index1Based, out cfg))
            {
                cfg = new ButtonConfig { Index = index1Based, Initialized = false };
                Buttons[index1Based] = cfg;
            }
            return cfg;
        }

        public SoundEventSetting GetSoundEvent(int eventId1To6)
        {
            SoundEventSetting se;
            if (!SoundEvents.TryGetValue(eventId1To6, out se))
            {
                se = new SoundEventSetting { EventId = eventId1To6, Mode = 2, CustomFile = "" };
                SoundEvents[eventId1To6] = se;
            }
            return se;
        }

        public string GetGroupName(int group1Based)
        {
            int idx = group1Based - 1;
            if (idx >= 0 && idx < GroupNames.Count && !string.IsNullOrWhiteSpace(GroupNames[idx]))
                return GroupNames[idx];
            return string.Format(Loc.T("Pref.Group.DefaultName", "群组 {0}"), group1Based);
        }

        public void EnsureGroupsAndButtons()
        {
            if (Rows < 1) Rows = 1;
            if (Rows > 20) Rows = 20;
            if (Columns < 1) Columns = 1;
            if (Columns > 30) Columns = 30;
            if (Groups < 1) Groups = 1;
            if (Groups > 30) Groups = 30;
            if (DisplayedGroup < 1 || DisplayedGroup > Groups) DisplayedGroup = 1;
            if (UIScalePercent < 50) UIScalePercent = 50;
            if (UIScalePercent > 250) UIScalePercent = 250;

            while (GroupNames.Count < Groups)
            {
                GroupNames.Add(string.Format(Loc.T("Pref.Group.DefaultName", "群组 {0}"), GroupNames.Count + 1));
            }
            for (int i = 1; i <= TotalSlots; i++)
            {
                GetButton(i);
            }
            for (int i = 1; i <= 6; i++)
            {
                GetSoundEvent(i);
            }
        }

        // Remap buttons by 3D coordinate (group, row, col) so changing Rows or Columns NEVER shifts buttons across groups or rows!
        public int CountButtonsLostOnResize(int newRows, int newCols, int newGroups)
        {
            if (newRows == Rows && newCols == Columns && newGroups == Groups) return 0;
            int oldSlotsPerGroup = Rows * Columns;
            int newSlotsPerGroup = newRows * newCols;
            int lostCount = 0;

            for (int g = 1; g <= Groups; g++)
            {
                if (g > newGroups)
                {
                    for (int s = 1; s <= oldSlotsPerGroup; s++)
                    {
                        if (GetButton((g - 1) * oldSlotsPerGroup + s).Initialized)
                            lostCount++;
                    }
                    continue;
                }

                // Count how many initialized buttons in group g fall outside (newRows, newCols)
                int keptInPlace = 0;
                int displacedInGroup = 0;
                for (int r = 1; r <= Rows; r++)
                {
                    for (int c = 1; c <= Columns; c++)
                    {
                        int oldIdx = (g - 1) * oldSlotsPerGroup + (r - 1) * Columns + c;
                        if (GetButton(oldIdx).Initialized)
                        {
                            if (r <= newRows && c <= newCols)
                                keptInPlace++;
                            else
                                displacedInGroup++;
                        }
                    }
                }
                int freeSlotsInNewGroup = Math.Max(0, newSlotsPerGroup - keptInPlace);
                if (displacedInGroup > freeSlotsInNewGroup)
                    lostCount += (displacedInGroup - freeSlotsInNewGroup);
            }
            return lostCount;
        }

        public void ResizeGridLayout(int newRows, int newCols, int newGroups)
        {
            newRows = Math.Max(1, Math.Min(20, newRows));
            newCols = Math.Max(1, Math.Min(30, newCols));
            newGroups = Math.Max(1, Math.Min(30, newGroups));

            if (newRows == Rows && newCols == Columns && newGroups == Groups)
                return;

            int oldRows = Rows;
            int oldCols = Columns;
            int oldGroups = Groups;
            int oldSlotsPerGroup = oldRows * oldCols;
            int newSlotsPerGroup = newRows * newCols;

            var newButtons = new Dictionary<int, ButtonConfig>();
            int minGroups = Math.Min(oldGroups, newGroups);

            for (int g = 1; g <= minGroups; g++)
            {
                var overflowButtons = new List<ButtonConfig>();

                // Pass 1: preserve exact (g, r, c) coordinates for all buttons within bounds
                for (int r = 1; r <= oldRows; r++)
                {
                    for (int c = 1; c <= oldCols; c++)
                    {
                        int oldIdx = (g - 1) * oldSlotsPerGroup + (r - 1) * oldCols + c;
                        ButtonConfig b = GetButton(oldIdx);
                        if (!b.Initialized) continue;

                        if (r <= newRows && c <= newCols)
                        {
                            int newIdx = (g - 1) * newSlotsPerGroup + (r - 1) * newCols + c;
                            ButtonConfig cloned = b.Clone();
                            cloned.Index = newIdx;
                            newButtons[newIdx] = cloned;
                        }
                        else
                        {
                            overflowButtons.Add(b.Clone());
                        }
                    }
                }

                // Pass 2: if shrinking rows/cols displaced any initialized button in group g, place it in the first empty slot OF THE SAME GROUP g
                if (overflowButtons.Count > 0)
                {
                    int groupStart = (g - 1) * newSlotsPerGroup + 1;
                    int groupEnd = g * newSlotsPerGroup;
                    int ovIdx = 0;
                    for (int slot = groupStart; slot <= groupEnd && ovIdx < overflowButtons.Count; slot++)
                    {
                        ButtonConfig existing;
                        if (!newButtons.TryGetValue(slot, out existing) || !existing.Initialized)
                        {
                            ButtonConfig rescued = overflowButtons[ovIdx++];
                            rescued.Index = slot;
                            newButtons[slot] = rescued;
                        }
                    }
                }
            }

            Rows = newRows;
            Columns = newCols;
            Groups = newGroups;
            if (GroupNames.Count > newGroups)
                GroupNames.RemoveRange(newGroups, GroupNames.Count - newGroups);

            Buttons = newButtons;
            EnsureGroupsAndButtons();
        }
    }

    public static class SoundHelper
    {
        [DllImport("winmm.dll", SetLastError = true)]
        private static extern bool PlaySound(IntPtr pszSound, IntPtr hmod, uint fdwSound);

        [DllImport("winmm.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern bool PlaySoundW(string pszSound, IntPtr hmod, uint fdwSound);

        private const uint SND_ASYNC = 0x0001;
        private const uint SND_NODEFAULT = 0x0002;
        private const uint SND_MEMORY = 0x0004;
        private const uint SND_FILENAME = 0x00020000;
        private static System.Media.SoundPlayer _customPlayer;

        public static readonly string[] EventKeys = new[]
        {
            "Button Launch",
            "Connect Network",
            "Disconnect Network",
            "Switch Group",
            "Drop Object",
            "Button Operation"
        };

        public static readonly string[] EventNames = new[]
        {
            "Button Launch",
            "Connect Network",
            "Disconnect Network",
            "Switch Group",
            "Drop Object",
            "Button Operation"
        };

        private static readonly string[] ResourceNames = new[]
        {
            "WAVE_CLICK.wav",
            "WAVE_CONNECT.wav",
            "WAVE_DISCONNECT.wav",
            "WAVE_GROUP.wav",
            "WAVE_DROP.wav",
            "WAVE_BUTTON.wav"
        };

        private static readonly Dictionary<int, byte[]> _audioBuffers = new Dictionary<int, byte[]>();
        private static readonly Dictionary<int, System.Media.SoundPlayer> _cachedPlayers = new Dictionary<int, System.Media.SoundPlayer>();
        private static readonly Dictionary<int, IntPtr> _pinnedWavs = new Dictionary<int, IntPtr>();
        private static bool _initialized = false;
        private static readonly object _lock = new object();

        public static void EnsureInitialized()
        {
            if (_initialized) return;
            lock (_lock)
            {
                if (_initialized) return;
                bool anyLoaded = false;
                try
                {
                    Assembly asm = Assembly.GetExecutingAssembly();
                    string[] manifestNames = asm.GetManifestResourceNames();
                    string baseDir = AppDomain.CurrentDomain.BaseDirectory;

                    for (int i = 0; i < ResourceNames.Length; i++)
                    {
                        int evId = i + 1;
                        string fileName = ResourceNames[i];
                        byte[] buf = null;

                        // 1. 优先扫描程序集内嵌资源 (模糊后置匹配，支持带命名空间前缀)
                        if (manifestNames != null && manifestNames.Length > 0)
                        {
                            string matched = manifestNames.FirstOrDefault(n => n.EndsWith(fileName, StringComparison.OrdinalIgnoreCase));
                            if (matched != null)
                            {
                                using (Stream s = asm.GetManifestResourceStream(matched))
                                {
                                    if (s != null && s.Length > 0)
                                    {
                                        buf = new byte[s.Length];
                                        s.Read(buf, 0, buf.Length);
                                    }
                                }
                            }
                        }

                        // 2. 多级磁盘外部目录探测回退
                        if (buf == null)
                        {
                            string[] searchPaths = new[]
                            {
                                Path.Combine(baseDir, fileName),
                                Path.Combine(baseDir, "Sounds", fileName),
                                Path.Combine(baseDir, "Audio", fileName)
                            };

                            foreach (string p in searchPaths)
                            {
                                if (File.Exists(p))
                                {
                                    try { buf = File.ReadAllBytes(p); break; } catch { }
                                }
                            }
                        }

                        // 3. 将加载到的完整音频流分别注入托管 SoundPlayer 与 Native winmm 缓存
                        if (buf != null && buf.Length > 0)
                        {
                            _audioBuffers[evId] = buf;
                            anyLoaded = true;

                            // 预热托管 SoundPlayer (常驻持久 MemoryStream，异步 Play 绝无 GC 风险)
                            try
                            {
                                MemoryStream ms = new MemoryStream(buf, 0, buf.Length, false, true);
                                System.Media.SoundPlayer sp = new System.Media.SoundPlayer(ms);
                                sp.Load();
                                _cachedPlayers[evId] = sp;
                            }
                            catch { }

                            // 预热 winmm 非托管固定指针以备双轨后援
                            try
                            {
                                IntPtr unmanagedPtr = Marshal.AllocHGlobal(buf.Length);
                                Marshal.Copy(buf, 0, unmanagedPtr, buf.Length);
                                _pinnedWavs[evId] = unmanagedPtr;
                            }
                            catch { }
                        }
                    }
                }
                catch { }
                if (anyLoaded) _initialized = true;
            }
        }

        public static int LoadedCount
        {
            get { EnsureInitialized(); return _audioBuffers.Count; }
        }

        public static bool IsAvailable(int eventId1To6)
        {
            EnsureInitialized();
            return _audioBuffers.ContainsKey(eventId1To6);
        }

        public static void PlayEvent(TurboSettings settings, int eventId1To6)
        {
            if (settings == null) return;
            SoundEventSetting se = settings.GetSoundEvent(eventId1To6);
            PlaySetting(se);
        }

        public static void PlaySetting(SoundEventSetting se)
        {
            if (se == null) return;
            EnsureInitialized();
            try
            {
                // Mode: 1 = 无 (None), 2 = 默认内置音效, 3 = 其他自定义 WAV 文件
                if (se.Mode <= 1) return;

                if (se.Mode == 2)
                {
                    // 优先使用高保真托管 SoundPlayer
                    System.Media.SoundPlayer sp;
                    if (_cachedPlayers.TryGetValue(se.EventId, out sp) && sp != null)
                    {
                        try
                        {
                            sp.Play();
                            return;
                        }
                        catch { }
                    }

                    // 备援使用 winmm PlaySound P/Invoke
                    IntPtr wavPtr;
                    if (_pinnedWavs.TryGetValue(se.EventId, out wavPtr) && wavPtr != IntPtr.Zero)
                    {
                        PlaySound(wavPtr, IntPtr.Zero, SND_MEMORY | SND_ASYNC | SND_NODEFAULT);
                    }
                }
                else if (se.Mode == 3 && !string.IsNullOrWhiteSpace(se.CustomFile) && File.Exists(se.CustomFile))
                {
                    try
                    {
                        // Keep the player alive: Play() is async and disposing on return would truncate the sound.
                        System.Media.SoundPlayer customPlayer = new System.Media.SoundPlayer(se.CustomFile);
                        System.Media.SoundPlayer oldPlayer = System.Threading.Interlocked.Exchange(ref _customPlayer, customPlayer);
                        customPlayer.Play();
                        if (oldPlayer != null) { try { oldPlayer.Dispose(); } catch { } }
                        return;
                    }
                    catch { }

                    PlaySoundW(se.CustomFile, IntPtr.Zero, SND_FILENAME | SND_ASYNC | SND_NODEFAULT);
                }
            }
            catch { }
        }
    }

    public static class StartupHelper
    {
        private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string ValueName = "QuickLaunch";

        public static bool IsRunAtStartupEnabled()
        {
            try
            {
                using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(RunKeyPath, false))
                {
                    if (rk == null) return false;
                    object v = rk.GetValue(ValueName);
                    return v != null && !string.IsNullOrWhiteSpace(v.ToString());
                }
            }
            catch
            {
                return false;
            }
        }

        public static bool SetRunAtStartup(bool enable)
        {
            try
            {
                using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(RunKeyPath, true))
                {
                    if (rk == null) return false;
                    if (enable)
                    {
                        string exePath;
                        using (Process curProc = Process.GetCurrentProcess())
                        {
                            exePath = curProc.MainModule.FileName;
                        }
                        rk.SetValue(ValueName, "\"" + exePath + "\"", RegistryValueKind.String);
                    }
                    else
                    {
                        rk.DeleteValue(ValueName, false);
                    }
                    return true;
                }
            }
            catch { return false; }
        }
    }

    public static class RegistryStorage
    {
        private static readonly object _saveLock = new object();
        // When true (set by --self-test), all registry write helpers become no-ops so user settings are never touched.
        public static bool SuppressWrites = false;
        private const string BaseKeyPath = @"Software\QuickLaunch";
        private const string LegacyKeyPath = @"Software\TurboLaunch";

        private static string CleanStr(object val, string fallback = "")
        {
            if (val == null) return fallback;
            string s = val.ToString();
            return s.TrimEnd('\0').Trim();
        }

        private static int ReadInt(RegistryKey key, string name, int defVal)
        {
            if (key == null) return defVal;
            object v = key.GetValue(name);
            if (v == null) return defVal;
            try { return Convert.ToInt32(v); }
            catch { return defVal; }
        }

        private static bool ReadBool(RegistryKey key, string name, bool defVal)
        {
            return ReadInt(key, name, defVal ? 1 : 0) != 0;
        }

        public static void SaveDisplayedGroupOnly(int displayedGroup1Based)
        {
            if (SuppressWrites) return;
            try
            {
                lock (_saveLock)
                {
                using (RegistryKey rk = Registry.CurrentUser.CreateSubKey(BaseKeyPath))
                {
                    if (rk != null)
                        rk.SetValue("DisplayedGroup", displayedGroup1Based, RegistryValueKind.DWord);
                }
                }
                }
            catch { }
        }

        public static void SaveWindowPositionOnly(TurboSettings s)
        {
            if (SuppressWrites) return;
            try
            {
                lock (_saveLock)
                {
                using (RegistryKey rk = Registry.CurrentUser.CreateSubKey(BaseKeyPath))
                {
                    if (rk != null)
                    {
                        rk.SetValue("XPosition", s.XPosition, RegistryValueKind.DWord);
                        rk.SetValue("YPosition", s.YPosition, RegistryValueKind.DWord);
                        rk.SetValue("SnappedLeft", s.SnappedLeft ? 1 : 0, RegistryValueKind.DWord);
                        rk.SetValue("SnappedTop", s.SnappedTop ? 1 : 0, RegistryValueKind.DWord);
                        rk.SetValue("SnappedRight", s.SnappedRight ? 1 : 0, RegistryValueKind.DWord);
                        rk.SetValue("SnappedBottom", s.SnappedBottom ? 1 : 0, RegistryValueKind.DWord);
                    }
                }
                }
                }
            catch { }
        }

        public static void SaveSingleButtonOnly(ButtonConfig b)
        {
            if (SuppressWrites || b == null || b.Index < 1) return;
            try
            {
                lock (_saveLock)
                {
                using (RegistryKey bk = Registry.CurrentUser.CreateSubKey(BaseKeyPath + @"\ButtonConfigs\" + b.Index.ToString("D4")))
                {
                    if (bk != null)
                    {
                        WriteButtonToKey(bk, b);
                    }
                }
                }
                }
            catch { }
        }

        private static void WriteButtonToKey(RegistryKey bk, ButtonConfig b)
        {
            bk.SetValue("Initialized", b.Initialized ? 1 : 0, RegistryValueKind.DWord);
            if (b.Initialized)
            {
                bk.SetValue("Kind", b.Kind, RegistryValueKind.DWord);
                bk.SetValue("Description", b.Description ?? "", RegistryValueKind.String);
                bk.SetValue("HotKey", b.HotKey ?? "", RegistryValueKind.String);
                bk.SetValue("IconFile", b.IconFile ?? "", RegistryValueKind.String);
                bk.SetValue("IconNumber", b.IconNumber, RegistryValueKind.DWord);
                if (b.Kind == -1)
                {
                    bk.SetValue("Command", b.Command ?? "", RegistryValueKind.String);
                    bk.SetValue("Parameters", b.Parameters ?? "", RegistryValueKind.String);
                    bk.SetValue("WorkingDir", b.WorkingDir ?? "", RegistryValueKind.String);
                    bk.SetValue("SeparateMemorySpace", b.SeparateMemorySpace ? 1 : 0, RegistryValueKind.DWord);
                    bk.SetValue("DropNLaunch", b.DropNLaunch ? 1 : 0, RegistryValueKind.DWord);
                    bk.SetValue("LaunchOnStartup", b.LaunchOnStartup ? 1 : 0, RegistryValueKind.DWord);
                    bk.SetValue("CloseTurboLaunch", b.CloseTurboLaunch ? 1 : 0, RegistryValueKind.DWord);
                    bk.SetValue("RunAsOtherUser", b.RunAsOtherUser ? 1 : 0, RegistryValueKind.DWord);
                    bk.SetValue("WindowStyle", b.WindowStyle, RegistryValueKind.DWord);
                    bk.SetValue("Priority", b.Priority, RegistryValueKind.DWord);
                }
                else if (b.Kind == -3)
                {
                    bk.SetValue("Action", b.Action, RegistryValueKind.DWord);
                    bk.SetValue("GetConfirmation", b.GetConfirmation ? 1 : 0, RegistryValueKind.DWord);
                }
                else if (b.Kind == -2)
                {
                    bk.SetValue("Connection", b.Connection ?? "", RegistryValueKind.String);
                    bk.SetValue("Login", b.Login ?? "", RegistryValueKind.String);
                    bk.SetValue("Password", b.Password ?? "", RegistryValueKind.String);
                    bk.SetValue("Progress", b.Progress ? 1 : 0, RegistryValueKind.DWord);
                    bk.SetValue("Redial", b.Redial ? 1 : 0, RegistryValueKind.DWord);
                    bk.SetValue("GetConfirmation", b.GetConfirmation ? 1 : 0, RegistryValueKind.DWord);
                }
            }
        }

        public static TurboSettings LoadFromRegistryOrRegFile(string fallbackRegFilePath = null)
        {
            try
            {
                return LoadFromRegistryCore(fallbackRegFilePath);
            }
            catch
            {
                if (!string.IsNullOrEmpty(fallbackRegFilePath) && File.Exists(fallbackRegFilePath))
                {
                    try { return ImportFromRegFile(fallbackRegFilePath); } catch { }
                }
                TurboSettings fallback = new TurboSettings();
                fallback.EnsureGroupsAndButtons();
                return fallback;
            }
        }

        private static TurboSettings LoadFromRegistryCore(string fallbackRegFilePath)
        {
            TurboSettings s = new TurboSettings();
                RegistryKey rk = null;
                try { rk = Registry.CurrentUser.OpenSubKey(BaseKeyPath, false) ?? Registry.CurrentUser.OpenSubKey(LegacyKeyPath, false); } catch { rk = null; }
                using (rk)
            {
                if (rk != null)
                {
                    s.XPosition = ReadInt(rk, "XPosition", s.XPosition);
                    s.YPosition = ReadInt(rk, "YPosition", s.YPosition);
                    s.SnappedLeft = ReadBool(rk, "SnappedLeft", false);
                    s.SnappedTop = ReadBool(rk, "SnappedTop", false);
                    s.SnappedRight = ReadBool(rk, "SnappedRight", false);
                    s.SnappedBottom = ReadBool(rk, "SnappedBottom", true);
                    s.DisplayedGroup = ReadInt(rk, "DisplayedGroup", 1);
                    s.Rows = Math.Max(1, Math.Min(20, ReadInt(rk, "Rows", 3)));
                    s.Columns = Math.Max(1, Math.Min(30, ReadInt(rk, "Columns", 10)));
                    s.Groups = Math.Max(1, Math.Min(30, ReadInt(rk, "Groups", 7)));
                    s.ButtonSpacing = Math.Max(0, Math.Min(32, ReadInt(rk, "ButtonSpacing", 0)));
                    s.FlatButtons = ReadBool(rk, "FlatButtons", false);
                    s.IconSize = Math.Max(16, Math.Min(128, ReadInt(rk, "IconSize", 32)));
                    s.TitleBar = ReadInt(rk, "TitleBar", 0);
                    s.TitleText = CleanStr(rk.GetValue("TitleText"), "QuickLaunch");
                    if (string.IsNullOrWhiteSpace(s.TitleText)) s.TitleText = "QuickLaunch";
                    s.AlwaysOnTop = ReadBool(rk, "AlwaysOnTop", false);
                    s.PreventDoubleRuns = ReadBool(rk, "PreventDoubleRuns", true);
                    s.ShowToolTips = ReadBool(rk, "ShowToolTips", true);
                    s.ShowStatusBar = ReadBool(rk, "ShowStatusBar", true);
                    s.ClockType = ReadInt(rk, "ClockType", 0);
                    s.UseLongTime = ReadBool(rk, "UseLongTime", true);
                    s.UseLongDate = ReadBool(rk, "UseLongDate", true);
                    s.DereferenceShortcutsOnDrop = ReadBool(rk, "DereferenceShortcutsOnDrop", true);
                    s.ShowButtonCaptions = ReadBool(rk, "ShowButtonCaptions", false);
                    s.GlobalHotKey = CleanStr(rk.GetValue("GlobalHotKey"), "Ctrl+Alt+Q");
                    s.GlobalHotKeyCenterToMouse = ReadBool(rk, "GlobalHotKeyCenterToMouse", false);
                    s.DUNRedialMaximum = ReadInt(rk, "DUNRedialMaximum", 10);
                    s.DUNRedialTimeout = ReadInt(rk, "DUNRedialTimeout", 5);
                    s.UseGroupSpinnerInsteadOfIndexTabs = ReadBool(rk, "UseGroupSpinnerInsteadOfIndexTabs", false);
                    s.GroupNavLocation = ReadInt(rk, "Win11GroupNavLocation", 0);
                    s.IndexTabStyle = ReadInt(rk, "IndexTabStyle", 0);

                    s.ProtectChanges = ReadBool(rk, "ProtectChanges", false);
                    s.ProtectionPhrase = CleanStr(rk.GetValue("ProtectionPhrase"), "");
                    s.ProtectionKeepMenus = ReadBool(rk, "ProtectionKeepMenus", false);
                    s.ProtectionKeepDragDrop = ReadBool(rk, "ProtectionKeepDragDrop", false);
                    s.ProtectClosing = ReadBool(rk, "ProtectClosing", false);

                    s.InhibitClose = ReadBool(rk, "InhibitClose", false);
                    s.InhibitMinimize = ReadBool(rk, "InhibitMinimize", false);
                    s.InhibitMove = ReadBool(rk, "InhibitMove", false);
                    s.IgnoreBlankClicks = ReadBool(rk, "IgnoreBlankClicks", false);
                    s.SnapToScreenEdge = ReadBool(rk, "SnapToScreenEdge", true);
                    s.ProcessStartupButtons = ReadBool(rk, "ProcessStartupButtons", true);
                    s.Transparency = Math.Max(64, Math.Min(256, ReadInt(rk, "Transparency", 256)));
                    s.ShowInTaskBar = ReadBool(rk, "ShowInTaskBar", false);
                    s.AutoMinimizeOrRollup = ReadInt(rk, "AutoMinimizeOrRollup", 3);
                    s.PreferredMonitor = Math.Max(1, ReadInt(rk, "PreferredMonitor", 1));

                    s.StatusFont.Name = CleanStr(rk.GetValue("FontName"), "Microsoft YaHei UI");
                    s.StatusFont.Size = Math.Max(6, Math.Min(36, ReadInt(rk, "FontSize", 9)));
                    s.StatusFont.Italic = ReadBool(rk, "FontItalic", false);
                    s.StatusFont.Bold = ReadBool(rk, "FontBold", false);
                    s.StatusFont.Underline = ReadBool(rk, "FontUnderline", false);

                    s.CaptionFont.Name = CleanStr(rk.GetValue("CaptionFontName"), "Microsoft YaHei UI");
                    s.CaptionFont.Size = Math.Max(6, Math.Min(36, ReadInt(rk, "CaptionFontSize", 8)));
                    s.CaptionFont.Italic = ReadBool(rk, "CaptionFontItalic", false);
                    s.CaptionFont.Bold = ReadBool(rk, "CaptionFontBold", false);
                    s.CaptionFont.Underline = ReadBool(rk, "CaptionFontUnderline", false);

                    s.GroupFont.Name = CleanStr(rk.GetValue("GroupFontName"), "Microsoft YaHei UI");
                    s.GroupFont.Size = Math.Max(6, Math.Min(36, ReadInt(rk, "GroupFontSize", 9)));
                    s.GroupFont.Italic = ReadBool(rk, "GroupFontItalic", false);
                    s.GroupFont.Bold = ReadBool(rk, "GroupFontBold", false);
                    s.GroupFont.Underline = ReadBool(rk, "GroupFontUnderline", false);

                    s.DefaultFolderCommands = CleanStr(rk.GetValue("DefaultFolderCommands"), "");
                    s.DefaultFolderParameters = CleanStr(rk.GetValue("DefaultFolderParameters"), "");
                    s.DefaultFolderIcons = CleanStr(rk.GetValue("DefaultFolderIcons"), "");
                    s.DefaultFolderSounds = CleanStr(rk.GetValue("DefaultFolderSounds"), "");
                    s.DefaultFolderBackups = CleanStr(rk.GetValue("DefaultFolderBackups"), "");
                    s.Language = CleanStr(rk.GetValue("Language"), "auto");

                    s.ThemeName = CleanStr(rk.GetValue("Win11Theme"), "FluentDark");
                    s.UIScalePercent = Math.Max(50, Math.Min(250, ReadInt(rk, "Win11UIScalePercent", 100)));

                    using (RegistryKey sk = rk.OpenSubKey("SoundEvents", false))
                    {
                        if (sk != null)
                        {
                            for (int i = 1; i <= 6; i++)
                            {
                                SoundEventSetting se = s.GetSoundEvent(i);
                                int m = ReadInt(sk, i.ToString("D3"), 2);
                                if (m < 1 || m > 3) m = 2;
                                se.Mode = m;
                                string cf = CleanStr(sk.GetValue(i.ToString("D3") + "Name"), "");
                                if (string.IsNullOrEmpty(cf))
                                    cf = CleanStr(sk.GetValue(i.ToString("D3") + "_File"), "");
                                se.CustomFile = cf;
                            }
                        }
                    }

                    using (RegistryKey gk = rk.OpenSubKey("GroupNames", false))
                    {
                        if (gk != null)
                        {
                            for (int g = 1; g <= s.Groups; g++)
                            {
                                string gDefault = string.Format(Loc.T("Pref.Group.DefaultName", "群组 {0}"), g);
                                string gName = CleanStr(gk.GetValue(g.ToString("D3")), gDefault);
                                s.GroupNames.Add(string.IsNullOrEmpty(gName) ? gDefault : gName);
                            }
                        }
                    }

                    using (RegistryKey bkRoot = rk.OpenSubKey("ButtonConfigs", false))
                    {
                        if (bkRoot != null)
                        {
                            foreach (string subName in bkRoot.GetSubKeyNames())
                            {
                                int idx;
                                if (int.TryParse(subName, out idx) && idx >= 1)
                                {
                                    using (RegistryKey bk = bkRoot.OpenSubKey(subName, false))
                                    {
                                        if (bk != null)
                                        {
                                            ButtonConfig b = new ButtonConfig { Index = idx };
                                            b.Initialized = ReadBool(bk, "Initialized", false);
                                            if (b.Initialized)
                                            {
                                                b.Kind = ReadInt(bk, "Kind", -1);
                                                b.Description = CleanStr(bk.GetValue("Description"));
                                                b.HotKey = CleanStr(bk.GetValue("HotKey"));
                                                b.IconFile = CleanStr(bk.GetValue("IconFile"));
                                                b.IconNumber = ReadInt(bk, "IconNumber", 0);
                                                b.Command = CleanStr(bk.GetValue("Command"));
                                                b.Parameters = CleanStr(bk.GetValue("Parameters"));
                                                b.WorkingDir = CleanStr(bk.GetValue("WorkingDir"));
                                                b.SeparateMemorySpace = ReadBool(bk, "SeparateMemorySpace", false);
                                                b.DropNLaunch = ReadBool(bk, "DropNLaunch", false);
                                                b.LaunchOnStartup = ReadBool(bk, "LaunchOnStartup", false);
                                                b.CloseTurboLaunch = ReadBool(bk, "CloseTurboLaunch", false);
                                                b.RunAsOtherUser = ReadBool(bk, "RunAsOtherUser", false);
                                                b.WindowStyle = ReadInt(bk, "WindowStyle", 0);
                                                b.Priority = ReadInt(bk, "Priority", 0);
                                                b.Action = ReadInt(bk, "Action", 1);
                                                b.GetConfirmation = ReadBool(bk, "GetConfirmation", false);
                                                b.Connection = CleanStr(bk.GetValue("Connection"));
                                                b.Login = CleanStr(bk.GetValue("Login"));
                                                b.Password = CleanStr(bk.GetValue("Password"));
                                                b.Progress = ReadBool(bk, "Progress", true);
                                                b.Redial = ReadBool(bk, "Redial", false);
                                            }
                                            if (idx >= 1 && idx <= s.TotalSlots)
                                                s.Buttons[idx] = b;
                                        }
                                    }
                                }
                            }
                        }
                    }

                    s.EnsureGroupsAndButtons();
                    return s;
                }
            }

            if (!string.IsNullOrEmpty(fallbackRegFilePath) && File.Exists(fallbackRegFilePath))
            {
                return ImportFromRegFile(fallbackRegFilePath);
            }

            s.EnsureGroupsAndButtons();
            return s;
        }

        public static void SaveToRegistry(TurboSettings s)
        {
            if (SuppressWrites) return;
            try
            {
                lock (_saveLock)
                {
                s.EnsureGroupsAndButtons();
                using (RegistryKey rk = Registry.CurrentUser.CreateSubKey(BaseKeyPath))
                {
                    if (rk == null) return;
                    rk.SetValue("XPosition", s.XPosition, RegistryValueKind.DWord);
                    rk.SetValue("YPosition", s.YPosition, RegistryValueKind.DWord);
                    rk.SetValue("SnappedLeft", s.SnappedLeft ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("SnappedTop", s.SnappedTop ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("SnappedRight", s.SnappedRight ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("SnappedBottom", s.SnappedBottom ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("DisplayedGroup", s.DisplayedGroup, RegistryValueKind.DWord);
                    rk.SetValue("Rows", s.Rows, RegistryValueKind.DWord);
                    rk.SetValue("Columns", s.Columns, RegistryValueKind.DWord);
                    rk.SetValue("Groups", s.Groups, RegistryValueKind.DWord);
                    rk.SetValue("ButtonSpacing", s.ButtonSpacing, RegistryValueKind.DWord);
                    rk.SetValue("FlatButtons", s.FlatButtons ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("IconSize", s.IconSize, RegistryValueKind.DWord);
                    rk.SetValue("TitleBar", s.TitleBar, RegistryValueKind.DWord);
                    rk.SetValue("TitleText", s.TitleText ?? "QuickLaunch", RegistryValueKind.String);
                    rk.SetValue("AlwaysOnTop", s.AlwaysOnTop ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("PreventDoubleRuns", s.PreventDoubleRuns ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("ShowToolTips", s.ShowToolTips ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("ShowStatusBar", s.ShowStatusBar ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("ClockType", s.ClockType, RegistryValueKind.DWord);
                    rk.SetValue("UseLongTime", s.UseLongTime ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("UseLongDate", s.UseLongDate ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("DereferenceShortcutsOnDrop", s.DereferenceShortcutsOnDrop ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("ShowButtonCaptions", s.ShowButtonCaptions ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("GlobalHotKey", s.GlobalHotKey ?? "", RegistryValueKind.String);
                    rk.SetValue("GlobalHotKeyCenterToMouse", s.GlobalHotKeyCenterToMouse ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("DUNRedialMaximum", s.DUNRedialMaximum, RegistryValueKind.DWord);
                    rk.SetValue("DUNRedialTimeout", s.DUNRedialTimeout, RegistryValueKind.DWord);
                    rk.SetValue("UseGroupSpinnerInsteadOfIndexTabs", s.UseGroupSpinnerInsteadOfIndexTabs ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("GroupNavLocation", s.GroupNavLocation, RegistryValueKind.DWord);
                    rk.SetValue("Win11GroupNavLocation", s.GroupNavLocation, RegistryValueKind.DWord);
                    rk.SetValue("IndexTabStyle", s.IndexTabStyle, RegistryValueKind.DWord);

                    rk.SetValue("ProtectChanges", s.ProtectChanges ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("ProtectionPhrase", s.ProtectionPhrase ?? "", RegistryValueKind.String);
                    rk.SetValue("ProtectionKeepMenus", s.ProtectionKeepMenus ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("ProtectionKeepDragDrop", s.ProtectionKeepDragDrop ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("ProtectClosing", s.ProtectClosing ? 1 : 0, RegistryValueKind.DWord);

                    rk.SetValue("InhibitClose", s.InhibitClose ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("InhibitMinimize", s.InhibitMinimize ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("InhibitMove", s.InhibitMove ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("IgnoreBlankClicks", s.IgnoreBlankClicks ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("SnapToScreenEdge", s.SnapToScreenEdge ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("ProcessStartupButtons", s.ProcessStartupButtons ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("Transparency", s.Transparency, RegistryValueKind.DWord);
                    rk.SetValue("ShowInTaskBar", s.ShowInTaskBar ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("AutoMinimizeOrRollup", s.AutoMinimizeOrRollup, RegistryValueKind.DWord);
                    rk.SetValue("PreferredMonitor", s.PreferredMonitor, RegistryValueKind.DWord);

                    rk.SetValue("FontName", s.StatusFont.Name ?? "Tahoma", RegistryValueKind.String);
                    rk.SetValue("FontSize", s.StatusFont.Size, RegistryValueKind.DWord);
                    rk.SetValue("FontItalic", s.StatusFont.Italic ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("FontBold", s.StatusFont.Bold ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("FontUnderline", s.StatusFont.Underline ? 1 : 0, RegistryValueKind.DWord);

                    rk.SetValue("CaptionFontName", s.CaptionFont.Name ?? "Tahoma", RegistryValueKind.String);
                    rk.SetValue("CaptionFontSize", s.CaptionFont.Size, RegistryValueKind.DWord);
                    rk.SetValue("CaptionFontItalic", s.CaptionFont.Italic ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("CaptionFontBold", s.CaptionFont.Bold ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("CaptionFontUnderline", s.CaptionFont.Underline ? 1 : 0, RegistryValueKind.DWord);

                    rk.SetValue("GroupFontName", s.GroupFont.Name ?? "Tahoma", RegistryValueKind.String);
                    rk.SetValue("GroupFontSize", s.GroupFont.Size, RegistryValueKind.DWord);
                    rk.SetValue("GroupFontItalic", s.GroupFont.Italic ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("GroupFontBold", s.GroupFont.Bold ? 1 : 0, RegistryValueKind.DWord);
                    rk.SetValue("GroupFontUnderline", s.GroupFont.Underline ? 1 : 0, RegistryValueKind.DWord);

                    rk.SetValue("DefaultFolderCommands", s.DefaultFolderCommands ?? "", RegistryValueKind.String);
                    rk.SetValue("DefaultFolderParameters", s.DefaultFolderParameters ?? "", RegistryValueKind.String);
                    rk.SetValue("DefaultFolderIcons", s.DefaultFolderIcons ?? "", RegistryValueKind.String);
                    rk.SetValue("DefaultFolderSounds", s.DefaultFolderSounds ?? "", RegistryValueKind.String);
                    rk.SetValue("DefaultFolderBackups", s.DefaultFolderBackups ?? "", RegistryValueKind.String);
                    rk.SetValue("Language", s.Language ?? "auto", RegistryValueKind.String);

                    rk.SetValue("Win11Theme", s.ThemeName ?? "FluentDark", RegistryValueKind.String);
                    rk.SetValue("Win11UIScalePercent", s.UIScalePercent, RegistryValueKind.DWord);

                    using (RegistryKey sk = rk.CreateSubKey("SoundEvents"))
                    {
                        if (sk != null)
                        {
                            for (int i = 1; i <= 6; i++)
                            {
                                SoundEventSetting se = s.GetSoundEvent(i);
                                sk.SetValue(i.ToString("D3"), se.Mode, RegistryValueKind.DWord);
                                sk.SetValue(i.ToString("D3") + "Name", se.CustomFile ?? "", RegistryValueKind.String);
                            }
                        }
                    }

                    using (RegistryKey gk = rk.CreateSubKey("GroupNames"))
                    {
                        if (gk != null)
                        {
                            for (int g = 1; g <= s.Groups; g++)
                            {
                                gk.SetValue(g.ToString("D3"), s.GetGroupName(g), RegistryValueKind.String);
                            }
                        }
                    }

                    using (RegistryKey bkRoot = rk.CreateSubKey("ButtonConfigs"))
                    {
                        if (bkRoot != null)
                        {
                            int total = s.TotalSlots;
                            for (int i = 1; i <= total; i++)
                            {
                                ButtonConfig b = s.GetButton(i);
                                using (RegistryKey bk = bkRoot.CreateSubKey(i.ToString("D4")))
                                {
                                    if (bk != null)
                                    {
                                        WriteButtonToKey(bk, b);
                                    }
                                }
                            }
                            // Clean up any stale subkeys beyond TotalSlots
                            foreach (string subName in bkRoot.GetSubKeyNames())
                            {
                                int idx;
                                if (int.TryParse(subName, out idx) && idx > total)
                                {
                                    try { bkRoot.DeleteSubKeyTree(subName, false); }
                                    catch { }
                                }
                            }
                        }
                    }
                }
            }
            }
            catch
            {
            }
        }

        public static TurboSettings ImportFromRegFile(string filePath)
        {
            TurboSettings s = new TurboSettings();
            byte[] raw = File.ReadAllBytes(filePath);
            string text;
            if (raw.Length >= 2 && raw[0] == 0xFF && raw[1] == 0xFE)
                text = Encoding.Unicode.GetString(raw, 2, raw.Length - 2);
            else if (raw.Length >= 3 && raw[0] == 0xEF && raw[1] == 0xBB && raw[2] == 0xBF)
                text = Encoding.UTF8.GetString(raw, 3, raw.Length - 3);
            else
                text = Encoding.Default.GetString(raw);

            string currentSection = "";
            var groupDict = new SortedDictionary<int, string>();
            string[] lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            foreach (string rawLine in lines)
            {
                string line = rawLine.Trim();
                if (string.IsNullOrEmpty(line) || line.StartsWith(";")) continue;
                if (line.StartsWith("[") && line.EndsWith("]"))
                {
                    currentSection = line.Substring(1, line.Length - 2).Trim();
                    currentSection = currentSection.Replace("TurboLaunch", "QuickLaunch");
                    continue;
                }
                int eq = line.IndexOf('=');
                if (eq <= 0) continue;
                string k = line.Substring(0, eq).Trim().Trim('"');
                string v = line.Substring(eq + 1).Trim();

                int intVal = 0;
                bool isInt = false;
                string strVal = "";
                if (v.StartsWith("dword:", StringComparison.OrdinalIgnoreCase))
                {
                    uint u;
                    if (uint.TryParse(v.Substring(6), System.Globalization.NumberStyles.HexNumber, null, out u))
                    {
                        intVal = unchecked((int)u);
                        isInt = true;
                    }
                }
                else if (v.StartsWith("\"") && v.EndsWith("\"") && v.Length >= 2)
                {
                    strVal = UnescReg(v.Substring(1, v.Length - 2));
                }

                if (currentSection.Equals(@"HKEY_CURRENT_USER\Software\QuickLaunch", StringComparison.OrdinalIgnoreCase))
                {
                    if (isInt)
                    {
                        switch (k)
                        {
                            case "XPosition": s.XPosition = intVal; break;
                            case "YPosition": s.YPosition = intVal; break;
                            case "SnappedLeft": s.SnappedLeft = intVal != 0; break;
                            case "SnappedTop": s.SnappedTop = intVal != 0; break;
                            case "SnappedRight": s.SnappedRight = intVal != 0; break;
                            case "SnappedBottom": s.SnappedBottom = intVal != 0; break;
                            case "DisplayedGroup": s.DisplayedGroup = intVal; break;
                            case "Rows": s.Rows = Math.Max(1, Math.Min(20, intVal)); break;
                            case "Columns": s.Columns = Math.Max(1, Math.Min(30, intVal)); break;
                            case "Groups": s.Groups = Math.Max(1, Math.Min(30, intVal)); break;
                            case "ButtonSpacing": s.ButtonSpacing = Math.Max(0, Math.Min(32, intVal)); break;
                            case "FlatButtons": s.FlatButtons = intVal != 0; break;
                            case "IconSize": s.IconSize = Math.Max(16, Math.Min(128, intVal)); break;
                            case "TitleBar": s.TitleBar = intVal; break;
                            case "AlwaysOnTop": s.AlwaysOnTop = intVal != 0; break;
                            case "PreventDoubleRuns": s.PreventDoubleRuns = intVal != 0; break;
                            case "ShowToolTips": s.ShowToolTips = intVal != 0; break;
                            case "ShowStatusBar": s.ShowStatusBar = intVal != 0; break;
                            case "ClockType": s.ClockType = intVal; break;
                            case "UseLongTime": s.UseLongTime = intVal != 0; break;
                            case "UseLongDate": s.UseLongDate = intVal != 0; break;
                            case "DereferenceShortcutsOnDrop": s.DereferenceShortcutsOnDrop = intVal != 0; break;
                            case "ShowButtonCaptions": s.ShowButtonCaptions = intVal != 0; break;
                            case "GlobalHotKeyCenterToMouse": s.GlobalHotKeyCenterToMouse = intVal != 0; break;
                            case "DUNRedialMaximum": s.DUNRedialMaximum = intVal; break;
                            case "DUNRedialTimeout": s.DUNRedialTimeout = intVal; break;
                            case "UseGroupSpinnerInsteadOfIndexTabs": s.UseGroupSpinnerInsteadOfIndexTabs = intVal != 0; break;
                            case "GroupNavLocation": if (s.GroupNavLocation == 0) s.GroupNavLocation = Math.Max(0, Math.Min(3, intVal)); break;
                            case "IndexTabStyle": s.IndexTabStyle = intVal; break;
                            case "ProtectChanges": s.ProtectChanges = intVal != 0; break;
                            case "ProtectionKeepMenus": s.ProtectionKeepMenus = intVal != 0; break;
                            case "ProtectionKeepDragDrop": s.ProtectionKeepDragDrop = intVal != 0; break;
                            case "ProtectClosing": s.ProtectClosing = intVal != 0; break;
                            case "InhibitClose": s.InhibitClose = intVal != 0; break;
                            case "InhibitMinimize": s.InhibitMinimize = intVal != 0; break;
                            case "InhibitMove": s.InhibitMove = intVal != 0; break;
                            case "IgnoreBlankClicks": s.IgnoreBlankClicks = intVal != 0; break;
                            case "SnapToScreenEdge": s.SnapToScreenEdge = intVal != 0; break;
                            case "ProcessStartupButtons": s.ProcessStartupButtons = intVal != 0; break;
                            case "Transparency": s.Transparency = Math.Max(64, Math.Min(256, intVal)); break;
                            case "ShowInTaskBar": s.ShowInTaskBar = intVal != 0; break;
                            case "AutoMinimizeOrRollup": s.AutoMinimizeOrRollup = intVal; break;
                            case "PreferredMonitor": s.PreferredMonitor = Math.Max(1, intVal); break;
                            case "Win11UIScalePercent": s.UIScalePercent = Math.Max(50, Math.Min(250, intVal)); break;
                            case "Win11GroupNavLocation": if (intVal > 0 || s.GroupNavLocation == 0) s.GroupNavLocation = Math.Max(0, Math.Min(3, intVal)); break;
                            case "FontSize": s.StatusFont.Size = Math.Max(6, Math.Min(36, intVal)); break;
                            case "FontItalic": s.StatusFont.Italic = intVal != 0; break;
                            case "FontBold": s.StatusFont.Bold = intVal != 0; break;
                            case "FontUnderline": s.StatusFont.Underline = intVal != 0; break;
                            case "CaptionFontSize": s.CaptionFont.Size = Math.Max(6, Math.Min(36, intVal)); break;
                            case "CaptionFontItalic": s.CaptionFont.Italic = intVal != 0; break;
                            case "CaptionFontBold": s.CaptionFont.Bold = intVal != 0; break;
                            case "CaptionFontUnderline": s.CaptionFont.Underline = intVal != 0; break;
                            case "GroupFontSize": s.GroupFont.Size = Math.Max(6, Math.Min(36, intVal)); break;
                            case "GroupFontItalic": s.GroupFont.Italic = intVal != 0; break;
                            case "GroupFontBold": s.GroupFont.Bold = intVal != 0; break;
                            case "GroupFontUnderline": s.GroupFont.Underline = intVal != 0; break;
                        }
                    }
                    else
                    {
                        switch (k)
                        {
                            case "TitleText": if (!string.IsNullOrEmpty(strVal)) s.TitleText = strVal; break;
                            case "GlobalHotKey": s.GlobalHotKey = strVal; break;
                            case "ProtectionPhrase": s.ProtectionPhrase = strVal; break;
                            case "FontName": if (!string.IsNullOrEmpty(strVal)) s.StatusFont.Name = strVal; break;
                            case "CaptionFontName": if (!string.IsNullOrEmpty(strVal)) s.CaptionFont.Name = strVal; break;
                            case "GroupFontName": if (!string.IsNullOrEmpty(strVal)) s.GroupFont.Name = strVal; break;
                            case "DefaultFolderCommands": s.DefaultFolderCommands = strVal; break;
                            case "DefaultFolderParameters": s.DefaultFolderParameters = strVal; break;
                            case "DefaultFolderIcons": s.DefaultFolderIcons = strVal; break;
                            case "DefaultFolderSounds": s.DefaultFolderSounds = strVal; break;
                            case "DefaultFolderBackups": s.DefaultFolderBackups = strVal; break;
                            case "Language": if (!string.IsNullOrEmpty(strVal)) s.Language = strVal; break;
                            case "Win11Theme": if (!string.IsNullOrEmpty(strVal)) s.ThemeName = strVal; break;
                        }
                    }
                }
                else if (currentSection.Equals(@"HKEY_CURRENT_USER\Software\QuickLaunch\GroupNames", StringComparison.OrdinalIgnoreCase))
                {
                    int gIdx;
                    if (int.TryParse(k, out gIdx)) groupDict[gIdx] = strVal;
                }
                else if (currentSection.Equals(@"HKEY_CURRENT_USER\Software\QuickLaunch\SoundEvents", StringComparison.OrdinalIgnoreCase))
                {
                    int sIdx;
                    if (isInt && int.TryParse(k, out sIdx) && sIdx >= 1 && sIdx <= 6)
                        s.GetSoundEvent(sIdx).Mode = (intVal >= 1 && intVal <= 3) ? intVal : 2;
                    else if (!isInt && k.EndsWith("Name", StringComparison.OrdinalIgnoreCase) && int.TryParse(k.Substring(0, k.Length - 4), out sIdx) && sIdx >= 1 && sIdx <= 6)
                        s.GetSoundEvent(sIdx).CustomFile = strVal;
                }
                else if (currentSection.StartsWith(@"HKEY_CURRENT_USER\Software\QuickLaunch\ButtonConfigs\", StringComparison.OrdinalIgnoreCase))
                {
                    string btnIdStr = currentSection.Substring(@"HKEY_CURRENT_USER\Software\QuickLaunch\ButtonConfigs\".Length);
                    int bIdx;
                    if (int.TryParse(btnIdStr, out bIdx) && bIdx >= 1 && bIdx <= s.TotalSlots)
                    {
                        ButtonConfig b = s.GetButton(bIdx);
                        if (isInt)
                        {
                            switch (k)
                            {
                                case "Initialized": b.Initialized = intVal != 0; break;
                                case "Kind": b.Kind = intVal; break;
                                case "IconNumber": b.IconNumber = intVal; break;
                                case "SeparateMemorySpace": b.SeparateMemorySpace = intVal != 0; break;
                                case "DropNLaunch": b.DropNLaunch = intVal != 0; break;
                                case "LaunchOnStartup": b.LaunchOnStartup = intVal != 0; break;
                                case "CloseTurboLaunch": b.CloseTurboLaunch = intVal != 0; break;
                                case "RunAsOtherUser": b.RunAsOtherUser = intVal != 0; break;
                                case "WindowStyle": b.WindowStyle = intVal; break;
                                case "Priority": b.Priority = intVal; break;
                                case "Action": b.Action = intVal; break;
                                case "GetConfirmation": b.GetConfirmation = intVal != 0; break;
                                case "Progress": b.Progress = intVal != 0; break;
                                case "Redial": b.Redial = intVal != 0; break;
                            }
                        }
                        else
                        {
                            switch (k)
                            {
                                case "Description": b.Description = strVal; break;
                                case "HotKey": b.HotKey = strVal; break;
                                case "IconFile": b.IconFile = strVal; break;
                                case "Command": b.Command = strVal; break;
                                case "Parameters": b.Parameters = strVal; break;
                                case "WorkingDir": b.WorkingDir = strVal; break;
                                case "Connection": b.Connection = strVal; break;
                                case "Login": b.Login = strVal; break;
                                case "Password": b.Password = strVal; break;
                            }
                        }
                    }
                }
            }

            for (int g = 1; g <= s.Groups; g++)
            {
                string gn;
                if (groupDict.TryGetValue(g, out gn) && !string.IsNullOrEmpty(gn))
                    s.GroupNames.Add(gn);
                else
                    s.GroupNames.Add(string.Format(Loc.T("Pref.Group.DefaultName", "群组 {0}"), g));
            }

            s.EnsureGroupsAndButtons();
            return s;
        }

        private static string EscReg(string val)
        {
            if (val == null) return "";
            return val.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }

        private static string UnescReg(string val)
        {
            if (val == null) return "";
            StringBuilder sb = new StringBuilder(val.Length);
            for (int i = 0; i < val.Length; i++)
            {
                if (val[i] == '\\' && i + 1 < val.Length)
                {
                    char next = val[++i];
                    sb.Append(next == '\\' || next == '"' ? next.ToString() : "\\" + next.ToString());
                    continue;
                }
                sb.Append(val[i]);
            }
            return sb.ToString();
        }

        private static string DwordHex(int v)
        {
            return unchecked((uint)v).ToString("x8");
        }

        public static void ExportToRegFile(TurboSettings s, string filePath)
        {
            s.EnsureGroupsAndButtons();
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Windows Registry Editor Version 5.00");
            sb.AppendLine();
            sb.AppendLine(@"[HKEY_CURRENT_USER\Software\QuickLaunch]");
            sb.AppendLine(string.Format("\"XPosition\"=dword:{0}", DwordHex(s.XPosition)));
            sb.AppendLine(string.Format("\"YPosition\"=dword:{0}", DwordHex(s.YPosition)));
            sb.AppendLine(string.Format("\"SnappedLeft\"=dword:{0}", DwordHex(s.SnappedLeft ? 1 : 0)));
            sb.AppendLine(string.Format("\"SnappedTop\"=dword:{0}", DwordHex(s.SnappedTop ? 1 : 0)));
            sb.AppendLine(string.Format("\"SnappedRight\"=dword:{0}", DwordHex(s.SnappedRight ? 1 : 0)));
            sb.AppendLine(string.Format("\"SnappedBottom\"=dword:{0}", DwordHex(s.SnappedBottom ? 1 : 0)));
            sb.AppendLine(string.Format("\"DisplayedGroup\"=dword:{0}", DwordHex(s.DisplayedGroup)));
            sb.AppendLine(string.Format("\"Rows\"=dword:{0}", DwordHex(s.Rows)));
            sb.AppendLine(string.Format("\"Columns\"=dword:{0}", DwordHex(s.Columns)));
            sb.AppendLine(string.Format("\"Groups\"=dword:{0}", DwordHex(s.Groups)));
            sb.AppendLine(string.Format("\"ButtonSpacing\"=dword:{0}", DwordHex(s.ButtonSpacing)));
            sb.AppendLine(string.Format("\"FlatButtons\"=dword:{0}", DwordHex(s.FlatButtons ? 1 : 0)));
            sb.AppendLine(string.Format("\"IconSize\"=dword:{0}", DwordHex(s.IconSize)));
            sb.AppendLine(string.Format("\"TitleBar\"=dword:{0}", DwordHex(s.TitleBar)));
            sb.AppendLine(string.Format("\"TitleText\"=\"{0}\"", EscReg(s.TitleText)));
            sb.AppendLine(string.Format("\"AlwaysOnTop\"=dword:{0}", DwordHex(s.AlwaysOnTop ? 1 : 0)));
            sb.AppendLine(string.Format("\"PreventDoubleRuns\"=dword:{0}", DwordHex(s.PreventDoubleRuns ? 1 : 0)));
            sb.AppendLine(string.Format("\"ShowToolTips\"=dword:{0}", DwordHex(s.ShowToolTips ? 1 : 0)));
            sb.AppendLine(string.Format("\"ShowStatusBar\"=dword:{0}", DwordHex(s.ShowStatusBar ? 1 : 0)));
            sb.AppendLine(string.Format("\"ClockType\"=dword:{0}", DwordHex(s.ClockType)));
            sb.AppendLine(string.Format("\"DereferenceShortcutsOnDrop\"=dword:{0}", DwordHex(s.DereferenceShortcutsOnDrop ? 1 : 0)));
            sb.AppendLine(string.Format("\"FontName\"=\"{0}\"", EscReg(s.StatusFont.Name)));
            sb.AppendLine(string.Format("\"FontSize\"=dword:{0}", DwordHex(s.StatusFont.Size)));
            sb.AppendLine(string.Format("\"FontItalic\"=dword:{0}", DwordHex(s.StatusFont.Italic ? 1 : 0)));
            sb.AppendLine(string.Format("\"FontBold\"=dword:{0}", DwordHex(s.StatusFont.Bold ? 1 : 0)));
            sb.AppendLine(string.Format("\"FontUnderline\"=dword:{0}", DwordHex(s.StatusFont.Underline ? 1 : 0)));
            sb.AppendLine(string.Format("\"CaptionFontName\"=\"{0}\"", EscReg(s.CaptionFont.Name)));
            sb.AppendLine(string.Format("\"CaptionFontSize\"=dword:{0}", DwordHex(s.CaptionFont.Size)));
            sb.AppendLine(string.Format("\"CaptionFontItalic\"=dword:{0}", DwordHex(s.CaptionFont.Italic ? 1 : 0)));
            sb.AppendLine(string.Format("\"CaptionFontBold\"=dword:{0}", DwordHex(s.CaptionFont.Bold ? 1 : 0)));
            sb.AppendLine(string.Format("\"CaptionFontUnderline\"=dword:{0}", DwordHex(s.CaptionFont.Underline ? 1 : 0)));
            sb.AppendLine(string.Format("\"GroupFontName\"=\"{0}\"", EscReg(s.GroupFont.Name)));
            sb.AppendLine(string.Format("\"GroupFontSize\"=dword:{0}", DwordHex(s.GroupFont.Size)));
            sb.AppendLine(string.Format("\"GroupFontItalic\"=dword:{0}", DwordHex(s.GroupFont.Italic ? 1 : 0)));
            sb.AppendLine(string.Format("\"GroupFontBold\"=dword:{0}", DwordHex(s.GroupFont.Bold ? 1 : 0)));
            sb.AppendLine(string.Format("\"GroupFontUnderline\"=dword:{0}", DwordHex(s.GroupFont.Underline ? 1 : 0)));
            sb.AppendLine(string.Format("\"DefaultFolderCommands\"=\"{0}\"", EscReg(s.DefaultFolderCommands)));
            sb.AppendLine(string.Format("\"DefaultFolderParameters\"=\"{0}\"", EscReg(s.DefaultFolderParameters)));
            sb.AppendLine(string.Format("\"DefaultFolderIcons\"=\"{0}\"", EscReg(s.DefaultFolderIcons)));
            sb.AppendLine(string.Format("\"DefaultFolderSounds\"=\"{0}\"", EscReg(s.DefaultFolderSounds)));
            sb.AppendLine(string.Format("\"DefaultFolderBackups\"=\"{0}\"", EscReg(s.DefaultFolderBackups)));
            sb.AppendLine(string.Format("\"Language\"=\"{0}\"", EscReg(s.Language ?? "auto")));
            sb.AppendLine(string.Format("\"ShowButtonCaptions\"=dword:{0}", DwordHex(s.ShowButtonCaptions ? 1 : 0)));
            sb.AppendLine(string.Format("\"UseLongTime\"=dword:{0}", DwordHex(s.UseLongTime ? 1 : 0)));
            sb.AppendLine(string.Format("\"UseLongDate\"=dword:{0}", DwordHex(s.UseLongDate ? 1 : 0)));
            sb.AppendLine(string.Format("\"GlobalHotKey\"=\"{0}\"", EscReg(s.GlobalHotKey)));
            sb.AppendLine(string.Format("\"GlobalHotKeyCenterToMouse\"=dword:{0}", DwordHex(s.GlobalHotKeyCenterToMouse ? 1 : 0)));
            sb.AppendLine(string.Format("\"DUNRedialMaximum\"=dword:{0}", DwordHex(s.DUNRedialMaximum)));
            sb.AppendLine(string.Format("\"DUNRedialTimeout\"=dword:{0}", DwordHex(s.DUNRedialTimeout)));
            sb.AppendLine(string.Format("\"UseGroupSpinnerInsteadOfIndexTabs\"=dword:{0}", DwordHex(s.UseGroupSpinnerInsteadOfIndexTabs ? 1 : 0)));
            sb.AppendLine(string.Format("\"GroupNavLocation\"=dword:{0}", DwordHex(s.GroupNavLocation)));
            sb.AppendLine(string.Format("\"IndexTabStyle\"=dword:{0}", DwordHex(s.IndexTabStyle)));
            sb.AppendLine(string.Format("\"ProtectChanges\"=dword:{0}", DwordHex(s.ProtectChanges ? 1 : 0)));
            sb.AppendLine(string.Format("\"ProtectionPhrase\"=\"{0}\"", EscReg(s.ProtectionPhrase)));
            sb.AppendLine(string.Format("\"ProtectionKeepMenus\"=dword:{0}", DwordHex(s.ProtectionKeepMenus ? 1 : 0)));
            sb.AppendLine(string.Format("\"ProtectionKeepDragDrop\"=dword:{0}", DwordHex(s.ProtectionKeepDragDrop ? 1 : 0)));
            sb.AppendLine(string.Format("\"ProtectClosing\"=dword:{0}", DwordHex(s.ProtectClosing ? 1 : 0)));
            sb.AppendLine(string.Format("\"InhibitClose\"=dword:{0}", DwordHex(s.InhibitClose ? 1 : 0)));
            sb.AppendLine(string.Format("\"InhibitMinimize\"=dword:{0}", DwordHex(s.InhibitMinimize ? 1 : 0)));
            sb.AppendLine(string.Format("\"InhibitMove\"=dword:{0}", DwordHex(s.InhibitMove ? 1 : 0)));
            sb.AppendLine(string.Format("\"IgnoreBlankClicks\"=dword:{0}", DwordHex(s.IgnoreBlankClicks ? 1 : 0)));
            sb.AppendLine(string.Format("\"SnapToScreenEdge\"=dword:{0}", DwordHex(s.SnapToScreenEdge ? 1 : 0)));
            sb.AppendLine(string.Format("\"ProcessStartupButtons\"=dword:{0}", DwordHex(s.ProcessStartupButtons ? 1 : 0)));
            sb.AppendLine(string.Format("\"Transparency\"=dword:{0}", DwordHex(s.Transparency)));
            sb.AppendLine(string.Format("\"ShowInTaskBar\"=dword:{0}", DwordHex(s.ShowInTaskBar ? 1 : 0)));
            sb.AppendLine(string.Format("\"AutoMinimizeOrRollup\"=dword:{0}", DwordHex(s.AutoMinimizeOrRollup)));
            sb.AppendLine(string.Format("\"PreferredMonitor\"=dword:{0}", DwordHex(s.PreferredMonitor)));
            sb.AppendLine(string.Format("\"Win11Theme\"=\"{0}\"", EscReg(s.ThemeName)));
            sb.AppendLine(string.Format("\"Win11UIScalePercent\"=dword:{0}", DwordHex(s.UIScalePercent)));
            sb.AppendLine(string.Format("\"Win11GroupNavLocation\"=dword:{0}", DwordHex(s.GroupNavLocation)));
            sb.AppendLine();
            sb.AppendLine(@"[HKEY_CURRENT_USER\Software\QuickLaunch\ButtonConfigs]");
            sb.AppendLine();

            for (int i = 1; i <= s.TotalSlots; i++)
            {
                ButtonConfig b = s.GetButton(i);
                sb.AppendLine(string.Format(@"[HKEY_CURRENT_USER\Software\QuickLaunch\ButtonConfigs\{0:D4}]", i));
                sb.AppendLine(string.Format("\"Initialized\"=dword:{0}", DwordHex(b.Initialized ? 1 : 0)));
                if (b.Initialized)
                {
                    sb.AppendLine(string.Format("\"Kind\"=dword:{0}", DwordHex(b.Kind)));
                    sb.AppendLine(string.Format("\"Description\"=\"{0}\"", EscReg(b.Description)));
                    sb.AppendLine(string.Format("\"HotKey\"=\"{0}\"", EscReg(b.HotKey)));
                    sb.AppendLine(string.Format("\"IconFile\"=\"{0}\"", EscReg(b.IconFile)));
                    sb.AppendLine(string.Format("\"IconNumber\"=dword:{0}", DwordHex(b.IconNumber)));
                    if (b.Kind == -1)
                    {
                        sb.AppendLine(string.Format("\"Command\"=\"{0}\"", EscReg(b.Command)));
                        sb.AppendLine(string.Format("\"Parameters\"=\"{0}\"", EscReg(b.Parameters)));
                        sb.AppendLine(string.Format("\"WorkingDir\"=\"{0}\"", EscReg(b.WorkingDir)));
                        sb.AppendLine(string.Format("\"SeparateMemorySpace\"=dword:{0}", DwordHex(b.SeparateMemorySpace ? 1 : 0)));
                        sb.AppendLine(string.Format("\"DropNLaunch\"=dword:{0}", DwordHex(b.DropNLaunch ? 1 : 0)));
                        sb.AppendLine(string.Format("\"LaunchOnStartup\"=dword:{0}", DwordHex(b.LaunchOnStartup ? 1 : 0)));
                        sb.AppendLine(string.Format("\"CloseTurboLaunch\"=dword:{0}", DwordHex(b.CloseTurboLaunch ? 1 : 0)));
                        sb.AppendLine(string.Format("\"RunAsOtherUser\"=dword:{0}", DwordHex(b.RunAsOtherUser ? 1 : 0)));
                        sb.AppendLine(string.Format("\"WindowStyle\"=dword:{0}", DwordHex(b.WindowStyle)));
                        sb.AppendLine(string.Format("\"Priority\"=dword:{0}", DwordHex(b.Priority)));
                    }
                    else if (b.Kind == -3)
                    {
                        sb.AppendLine(string.Format("\"Action\"=dword:{0}", DwordHex(b.Action)));
                        sb.AppendLine(string.Format("\"GetConfirmation\"=dword:{0}", DwordHex(b.GetConfirmation ? 1 : 0)));
                    }
                    else if (b.Kind == -2)
                    {
                        sb.AppendLine(string.Format("\"Connection\"=\"{0}\"", EscReg(b.Connection)));
                        sb.AppendLine(string.Format("\"Login\"=\"{0}\"", EscReg(b.Login)));
                        sb.AppendLine(string.Format("\"GetConfirmation\"=dword:{0}", DwordHex(b.GetConfirmation ? 1 : 0)));
                        sb.AppendLine(string.Format("\"Password\"=\"{0}\"", EscReg(b.Password)));
                        sb.AppendLine(string.Format("\"Progress\"=dword:{0}", DwordHex(b.Progress ? 1 : 0)));
                        sb.AppendLine(string.Format("\"Redial\"=dword:{0}", DwordHex(b.Redial ? 1 : 0)));
                    }
                }
                sb.AppendLine();
            }

            sb.AppendLine(@"[HKEY_CURRENT_USER\Software\QuickLaunch\GroupNames]");
            for (int g = 1; g <= s.Groups; g++)
            {
                sb.AppendLine(string.Format("\"{0:D3}\"=\"{1}\"", g, EscReg(s.GetGroupName(g))));
            }
            sb.AppendLine();

            sb.AppendLine(@"[HKEY_CURRENT_USER\Software\QuickLaunch\SoundEvents]");
            for (int i = 1; i <= 6; i++)
            {
                SoundEventSetting se = s.GetSoundEvent(i);
                sb.AppendLine(string.Format("\"{0:D3}\"=dword:{1}", i, DwordHex(se.Mode)));
                if (se.Mode == 3 && !string.IsNullOrEmpty(se.CustomFile))
                    sb.AppendLine(string.Format("\"{0:D3}Name\"=\"{1}\"", i, EscReg(se.CustomFile)));
            }
            sb.AppendLine();

            File.WriteAllText(filePath, sb.ToString(), Encoding.Unicode);
        }
    }

    public static class ShortcutHelper
    {
        public static void ResolveShortcut(string lnkPath, out string targetPath, out string arguments, out string workingDir, out string iconLocation, out string description)
        {
            targetPath = lnkPath;
            arguments = "";
            workingDir = "";
            iconLocation = "";
            description = Path.GetFileNameWithoutExtension(lnkPath);
            try
            {
                Type t = Type.GetTypeFromProgID("WScript.Shell");
                if (t == null) return;
                dynamic shell = Activator.CreateInstance(t);
                try
                {
                    dynamic shortcut = shell.CreateShortcut(lnkPath);
                    try
                    {
                        string tp = shortcut.TargetPath as string;
                        if (!string.IsNullOrWhiteSpace(tp)) targetPath = tp;
                        arguments = (shortcut.Arguments as string) ?? "";
                        workingDir = (shortcut.WorkingDirectory as string) ?? "";
                        iconLocation = (shortcut.IconLocation as string) ?? "";
                        string desc = shortcut.Description as string;
                        if (!string.IsNullOrWhiteSpace(desc)) description = desc;
                    }
                    finally
                    {
                        if (shortcut != null) Marshal.FinalReleaseComObject(shortcut);
                    }
                }
                finally
                {
                    if (shell != null) Marshal.FinalReleaseComObject(shell);
                }
            }
            catch { }
        }

        public static bool ResolveInternetShortcut(string urlPath, out string url, out string iconFile, out int iconIndex)
        {
            url = "";
            iconFile = "";
            iconIndex = 0;
            try
            {
                if (!File.Exists(urlPath)) return false;
                string[] lines = File.ReadAllLines(urlPath);
                foreach (string line in lines)
                {
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string k = line.Substring(0, eq).Trim();
                    string v = line.Substring(eq + 1).Trim();
                    if (k.Equals("URL", StringComparison.OrdinalIgnoreCase)) url = v;
                    else if (k.Equals("IconFile", StringComparison.OrdinalIgnoreCase)) iconFile = v;
                    else if (k.Equals("IconIndex", StringComparison.OrdinalIgnoreCase)) int.TryParse(v, out iconIndex);
                }
                return !string.IsNullOrWhiteSpace(url);
            }
            catch
            {
                return false;
            }
        }

        public static void ParseIconLocation(string iconLoc, out string iconFile, out int iconIndex)
        {
            iconFile = "";
            iconIndex = 0;
            if (string.IsNullOrWhiteSpace(iconLoc)) return;
            int comma = iconLoc.LastIndexOf(',');
            if (comma > 0)
            {
                iconFile = iconLoc.Substring(0, comma).Trim().Trim('"');
                int.TryParse(iconLoc.Substring(comma + 1).Trim(), out iconIndex);
            }
            else
            {
                iconFile = iconLoc.Trim().Trim('"');
            }
        }

        public static bool CreateDesktopShortcut(ButtonConfig b)
        {
            try
            {
                string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                string safeName = string.IsNullOrWhiteSpace(b.Description) ? "QuickLaunch 快捷方式" : b.Description;
                foreach (char c in Path.GetInvalidFileNameChars())
                    safeName = safeName.Replace(c, '_');
                safeName = safeName.Trim().TrimEnd('.', ' ');
                if (string.IsNullOrEmpty(safeName)) safeName = "QuickLaunch 快捷方式";

                if (b.Command != null && (b.Command.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                    b.Command.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                    b.Command.StartsWith("steam://", StringComparison.OrdinalIgnoreCase)))
                {
                    string urlFile = Path.Combine(desktop, safeName + ".url");
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("[InternetShortcut]");
                    sb.AppendLine("URL=" + b.Command);
                    if (!string.IsNullOrWhiteSpace(b.IconFile))
                    {
                        sb.AppendLine("IconFile=" + b.IconFile);
                        sb.AppendLine("IconIndex=" + b.IconNumber);
                    }
                    File.WriteAllText(urlFile, sb.ToString(), Encoding.UTF8);
                    return true;
                }

                string lnkFile = Path.Combine(desktop, safeName + ".lnk");
                Type t = Type.GetTypeFromProgID("WScript.Shell");
                if (t == null) return false;
                dynamic shell = Activator.CreateInstance(t);
                try
                {
                    dynamic sc = shell.CreateShortcut(lnkFile);
                    try
                    {
                        sc.TargetPath = b.Command;
                        if (!string.IsNullOrWhiteSpace(b.Parameters)) sc.Arguments = b.Parameters;
                        if (!string.IsNullOrWhiteSpace(b.WorkingDir)) sc.WorkingDirectory = b.WorkingDir;
                        if (!string.IsNullOrWhiteSpace(b.IconFile)) sc.IconLocation = b.IconFile + "," + b.IconNumber;
                        sc.Description = b.Description ?? "";
                        sc.Save();
                        return true;
                    }
                    finally
                    {
                        if (sc != null) Marshal.FinalReleaseComObject(sc);
                    }
                }
                finally
                {
                    if (shell != null) Marshal.FinalReleaseComObject(shell);
                }
            }
            catch
            {
                return false;
            }
        }
    }

    public static class IconHelper
    {
        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern uint ExtractIconExW(string lpszFile, int nIconIndex, IntPtr[] phiconLarge, IntPtr[] phiconSmall, uint nIcons);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SHGetFileInfoW(string pszPath, uint dwFileAttributes, ref SHFILEINFOW psfi, uint cbFileInfo, uint uFlags);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(IntPtr hIcon);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct SHFILEINFOW
        {
            public IntPtr hIcon;
            public int iIcon;
            public uint dwAttributes;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
            public string szDisplayName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
            public string szTypeName;
        }

        private const uint SHGFI_ICON = 0x000000100;
        private const uint SHGFI_LARGEICON = 0x000000000;
        private const uint FILE_ATTRIBUTE_DIRECTORY = 0x00000010;

        
        private static ImageSource _appIconBitmap;
        private static System.Drawing.Icon _appIconGdi;
        public static string AppIconLoadSource { get; private set; }
        public static string AppIconGdiLoadSource { get; private set; }

        public static ImageSource AppIconBitmap
        {
            get
            {
                if (_appIconBitmap == null)
                {
                    // 1. 优先从程序集托管嵌入资源读取原始 256x256 PNG 流 (高分屏视网膜呈现，绝无 32x32 限制)
                    try
                    {
                        Assembly asm = Assembly.GetExecutingAssembly();
                        string[] resNames = asm.GetManifestResourceNames();
                        string matched = resNames != null ? resNames.FirstOrDefault(n => n.EndsWith("logo256.png", StringComparison.OrdinalIgnoreCase)) : null;
                        if (matched != null)
                        {
                            using (Stream s = asm.GetManifestResourceStream(matched))
                            {
                                if (s != null && s.Length > 0)
                                {
                                    BitmapImage bi = new BitmapImage();
                                    bi.BeginInit();
                                    bi.CacheOption = BitmapCacheOption.OnLoad;
                                    bi.StreamSource = s;
                                    bi.EndInit();
                                    bi.Freeze();
                                    _appIconBitmap = bi;
                                    AppIconLoadSource = "Embedded";
                                }
                            }
                        }
                    }
                    catch { }

                    // 2. 二级回退：探测当前运行目录外部 logo256.png 物理文件
                    if (_appIconBitmap == null)
                    {
                        try
                        {
                            string dir = AppDomain.CurrentDomain.BaseDirectory;
                            string logoPng = Path.Combine(dir, "logo256.png");

                            if (File.Exists(logoPng))
                            {
                                BitmapImage bi = new BitmapImage();
                                bi.BeginInit();
                                bi.UriSource = new Uri(logoPng, UriKind.Absolute);
                                bi.CacheOption = BitmapCacheOption.OnLoad;
                                bi.EndInit();
                                bi.Freeze();
                                _appIconBitmap = bi;
                                AppIconLoadSource = "ExternalPng";
                            }
                        }
                        catch { }
                    }

                    // 3. 三级回退：内嵌 app.ico 资源流
                    if (_appIconBitmap == null)
                    {
                        try
                        {
                            Assembly asm = Assembly.GetExecutingAssembly();
                            string[] resNames = asm.GetManifestResourceNames();
                            string matched = resNames != null ? resNames.FirstOrDefault(n => n.EndsWith("app.ico", StringComparison.OrdinalIgnoreCase)) : null;
                            if (matched != null)
                            {
                                using (Stream s = asm.GetManifestResourceStream(matched))
                                {
                                    if (s != null && s.Length > 0)
                                    {
                                        BitmapImage bi = new BitmapImage();
                                        bi.BeginInit();
                                        bi.CacheOption = BitmapCacheOption.OnLoad;
                                        bi.StreamSource = s;
                                        bi.EndInit();
                                        bi.Freeze();
                                        _appIconBitmap = bi;
                                        AppIconLoadSource = "EmbeddedIco";
                                    }
                                }
                            }
                        }
                        catch { }
                    }

                    // 4. 四级回退：外部 app.ico 物理文件
                    if (_appIconBitmap == null)
                    {
                        try
                        {
                            string dir = AppDomain.CurrentDomain.BaseDirectory;
                            string icoPath = Path.Combine(dir, "app.ico");

                            if (File.Exists(icoPath))
                            {
                                BitmapImage bi = new BitmapImage();
                                bi.BeginInit();
                                bi.UriSource = new Uri(icoPath, UriKind.Absolute);
                                bi.CacheOption = BitmapCacheOption.OnLoad;
                                bi.EndInit();
                                bi.Freeze();
                                _appIconBitmap = bi;
                                AppIconLoadSource = "ExternalIco";
                            }
                        }
                        catch { }
                    }

                    // 5. 五级兜底：从运行进程 PE 提取关联图标
                    if (_appIconBitmap == null)
                    {
                        try
                        {
                            string exe;
                            using (Process curProc = Process.GetCurrentProcess())
                            {
                                exe = curProc.MainModule.FileName;
                            }
                            using (System.Drawing.Icon icon = System.Drawing.Icon.ExtractAssociatedIcon(exe))
                            {
                                if (icon != null)
                                {
                                    _appIconBitmap = Imaging.CreateBitmapSourceFromHIcon(
                                        icon.Handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                                    _appIconBitmap.Freeze();
                                    AppIconLoadSource = "PeAssociated";
                                }
                            }
                        }
                        catch { }
                    }
                }
                return _appIconBitmap;
            }
        }

        public static System.Drawing.Icon AppIconGdi
        {
            get
            {
                if (_appIconGdi == null)
                {
                    // 1. 优先从程序集托管嵌入资源流读取 app.ico (精确解码 32x32)
                    try
                    {
                        Assembly asm = Assembly.GetExecutingAssembly();
                        string[] resNames = asm.GetManifestResourceNames();
                        string matchedIco = resNames != null ? resNames.FirstOrDefault(n => n.EndsWith("app.ico", StringComparison.OrdinalIgnoreCase)) : null;
                        if (matchedIco != null)
                        {
                            using (Stream s = asm.GetManifestResourceStream(matchedIco))
                            {
                                if (s != null && s.Length > 0)
                                {
                                    using (var temp = new System.Drawing.Icon(s, 32, 32))
                                    {
                                        _appIconGdi = (System.Drawing.Icon)temp.Clone();
                                        AppIconGdiLoadSource = "EmbeddedIco";
                                    }
                                }
                            }
                        }
                    }
                    catch { }

                    // 2. 二级回退：探测当前运行目录外部 app.ico 物理文件
                    if (_appIconGdi == null)
                    {
                        try
                        {
                            string dir = AppDomain.CurrentDomain.BaseDirectory;
                            string icoPath = Path.Combine(dir, "app.ico");

                            if (File.Exists(icoPath))
                            {
                                byte[] raw = File.ReadAllBytes(icoPath);
                                using (var ms = new MemoryStream(raw))
                                using (var temp = new System.Drawing.Icon(ms, 32, 32))
                                {
                                    _appIconGdi = (System.Drawing.Icon)temp.Clone();
                                    AppIconGdiLoadSource = "ExternalIco";
                                }
                            }
                            else
                            {
                                string exe;
                                using (Process curProc = Process.GetCurrentProcess())
                                {
                                    exe = curProc.MainModule.FileName;
                                }
                                _appIconGdi = System.Drawing.Icon.ExtractAssociatedIcon(exe);
                                AppIconGdiLoadSource = "PeAssociated";
                            }
                        }
                        catch
                        {
                            _appIconGdi = System.Drawing.SystemIcons.Application;
                            AppIconGdiLoadSource = "SystemDefault";
                        }
                    }
                }
                return _appIconGdi;
            }
        }

        private static readonly Dictionary<string, ImageSource> _cache = new Dictionary<string, ImageSource>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, ButtonIconStatus> _statusCache = new Dictionary<string, ButtonIconStatus>(StringComparer.OrdinalIgnoreCase);
        private static readonly object _cacheLock = new object();

        public static void ClearCache()
        {
            lock (_cacheLock)
            {
                _cache.Clear();
                _statusCache.Clear();
            }
        }

        // Rebuild all button icons from scratch: clear every cached icon and status, then reload every initialized button.
        // Returns the number of initialized buttons scanned; also leaves the per-button status available via GetButtonIconStatus.
        public static int RebuildAllIcons(TurboSettings settings, out int validCount, out int missingCount)
        {
            validCount = 0; missingCount = 0;
            ClearCache();
            if (settings == null) return 0;
            int scanned = 0;
            for (int i = 1; i <= settings.TotalSlots; i++)
            {
                ButtonConfig b = settings.GetButton(i);
                if (b == null || !b.Initialized) continue;
                scanned++;
                ButtonIconStatus st;
                GetButtonIconStatus(b, out st);
                // Valid = real icon resolved; NoIconSource = intentional built-in badge (action/network/URL); Missing = invalid
                if (st == ButtonIconStatus.Missing) missingCount++;
                else validCount++;
            }
            return scanned;
        }

        public static void PrewarmAllIcons(TurboSettings settings)
        {
            if (settings == null) return;
            for (int i = 1; i <= settings.TotalSlots; i++)
            {
                ButtonConfig b = settings.GetButton(i);
                if (b != null && b.Initialized)
                {
                    GetButtonIcon(b);
                }
            }
        }

        public static int GetIconCountInFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath)) return 0;
            try
            {
                return (int)ExtractIconExW(filePath, -1, null, null, 0);
            }
            catch
            {
                return 0;
            }
        }

        public static ImageSource GetButtonIcon(ButtonConfig btn)
        {
            ButtonIconStatus status;
            return GetButtonIconStatus(btn, out status);
        }

        // Returns the icon to show for a button and, via status, whether it is a real icon (Valid) or the
        // conspicuous "invalid icon" placeholder (Missing / NoIconSource).
        public static ImageSource GetButtonIconStatus(ButtonConfig btn, out ButtonIconStatus status)
        {
            status = ButtonIconStatus.Valid;
            if (btn == null || !btn.Initialized) return null;

            string descKey = "";
            if (!string.IsNullOrWhiteSpace(btn.Description))
            {
                string dt = btn.Description.Trim();
                if (dt.Length > 0)
                    descKey = (dt.Length > 1 && char.IsHighSurrogate(dt[0])) ? dt.Substring(0, 2) : dt.Substring(0, 1);
            }
            string cacheKey = string.Format("{0}|{1}|{2}|{3}|{4}|{5}", btn.Kind, btn.IconFile, btn.IconNumber, btn.Command, btn.Action, descKey);
            ImageSource cached;
            lock (_cacheLock)
            {
                if (_cache.TryGetValue(cacheKey, out cached))
                {
                    ButtonIconStatus cachedStatus;
                    if (!_statusCache.TryGetValue(cacheKey, out cachedStatus)) cachedStatus = ButtonIconStatus.Valid;
                    status = cachedStatus;
                    return object.ReferenceEquals(cached, MissingIconSentinel) ? null : cached;
                }
            }

            ImageSource result = null;
            bool anySourceTried = false;
            bool anySourceFailed = false;

            if (!string.IsNullOrWhiteSpace(btn.IconFile))
            {
                anySourceTried = true;
                result = TryLoadIconFromPath(btn.IconFile, btn.IconNumber);
                if (result == null) anySourceFailed = true;
            }

            if (result == null && btn.Kind == -1 && !string.IsNullOrWhiteSpace(btn.Command))
            {
                anySourceTried = true;
                result = TryLoadIconFromPath(btn.Command, 0);
                if (result == null) anySourceFailed = true;
            }

            if (result == null && btn.Kind == -3)
            {
                result = CreateActionBadgeIcon(btn.Action);
                status = ButtonIconStatus.NoIconSource;
            }

            if (result == null && btn.Kind == -2)
            {
                result = CreateBadgeBitmap("🌐", System.Drawing.Color.FromArgb(14, 165, 233), System.Drawing.Color.FromArgb(37, 99, 235));
                status = ButtonIconStatus.NoIconSource;
            }

            if (result == null)
            {
                string cmd = btn.Command ?? "";
                if (cmd.StartsWith("steam://", StringComparison.OrdinalIgnoreCase))
                {
                    result = CreateBadgeBitmap("🎮", System.Drawing.Color.FromArgb(30, 64, 175), System.Drawing.Color.FromArgb(17, 24, 39));
                    status = ButtonIconStatus.NoIconSource;
                }
                else if (cmd.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || cmd.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    result = CreateBadgeBitmap("🌐", System.Drawing.Color.FromArgb(2, 132, 199), System.Drawing.Color.FromArgb(30, 58, 138));
                    status = ButtonIconStatus.NoIconSource;
                }
                else if (anySourceTried && anySourceFailed)
                {
                    // The button points at an icon/command path that no longer resolves: show the conspicuous invalid icon.
                    result = CreateInvalidIconBitmap();
                    status = ButtonIconStatus.Missing;
                }
                else
                {
                    string label = "⚡";
                    if (!string.IsNullOrWhiteSpace(btn.Description))
                    {
                        string trimmed = btn.Description.Trim();
                        label = (trimmed.Length > 1 && char.IsHighSurrogate(trimmed[0])) ? trimmed.Substring(0, 2) : trimmed.Substring(0, 1).ToUpperInvariant();
                    }
                    result = CreateBadgeBitmap(label, System.Drawing.Color.FromArgb(59, 130, 246), System.Drawing.Color.FromArgb(109, 40, 217));
                }
            }

            lock (_cacheLock)
            {
                if (_cache.Count > 2048)
                {
                    _cache.Clear();
                    _statusCache.Clear();
                }
                _cache[cacheKey] = result ?? MissingIconSentinel;
                _statusCache[cacheKey] = status;
            }
            return result;
        }

        private static readonly System.Windows.Media.DrawingImage MissingIconSentinel = CreateMissingIconSentinel();

        private static System.Windows.Media.DrawingImage CreateMissingIconSentinel()
        {
            var img = new System.Windows.Media.DrawingImage();
            img.Freeze();
            return img;
        }

        // High-contrast invalid icon: red rounded tile, white border, big white cross (X) and a small warning badge.
        // Drawn with GDI+ (no external image resources) so it works identically on every Windows installation.
        private static ImageSource _invalidIconBitmap = null;
        private static readonly object _invalidIconLock = new object();

        public static ImageSource CreateInvalidIconBitmap()
        {
            if (_invalidIconBitmap != null) return _invalidIconBitmap;
            lock (_invalidIconLock)
            {
                if (_invalidIconBitmap != null) return _invalidIconBitmap;
                _invalidIconBitmap = CreateInvalidIconBitmapCore();
                return _invalidIconBitmap;
            }
        }

        private static ImageSource CreateInvalidIconBitmapCore()
        {
            using (Bitmap bmp = new Bitmap(64, 64))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(System.Drawing.Color.Transparent);

                Rectangle tile = new Rectangle(4, 4, 56, 56);
                using (GraphicsPath path = new GraphicsPath())
                {
                    int r = 14;
                    path.AddArc(tile.X, tile.Y, r, r, 180, 90);
                    path.AddArc(tile.Right - r, tile.Y, r, r, 270, 90);
                    path.AddArc(tile.Right - r, tile.Bottom - r, r, r, 0, 90);
                    path.AddArc(tile.X, tile.Bottom - r, r, r, 90, 90);
                    path.CloseFigure();

                    using (System.Drawing.Drawing2D.LinearGradientBrush br = new System.Drawing.Drawing2D.LinearGradientBrush(tile, System.Drawing.Color.FromArgb(239, 68, 68), System.Drawing.Color.FromArgb(153, 27, 27), LinearGradientMode.ForwardDiagonal))
                    {
                        g.FillPath(br, path);
                    }
                    using (System.Drawing.Pen border = new System.Drawing.Pen(System.Drawing.Color.FromArgb(255, 255, 255), 3f))
                    {
                        g.DrawPath(border, path);
                    }

                    // Bold white cross (X)
                    using (System.Drawing.Pen cross = new System.Drawing.Pen(System.Drawing.Color.White, 8f))
                    {
                        cross.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                        cross.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                        g.DrawLine(cross, 20, 20, 44, 44);
                        g.DrawLine(cross, 44, 20, 20, 44);
                    }
                }

                // Small yellow warning triangle in the bottom-right corner
                using (System.Drawing.SolidBrush warn = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(250, 204, 21)))
                using (System.Drawing.Pen warnEdge = new System.Drawing.Pen(System.Drawing.Color.FromArgb(120, 53, 15), 1.5f))
                {
                    System.Drawing.PointF[] tri = { new System.Drawing.PointF(50, 40), new System.Drawing.PointF(60, 58), new System.Drawing.PointF(40, 58) };
                    g.FillPolygon(warn, tri);
                    g.DrawPolygon(warnEdge, tri);
                    using (System.Drawing.Font wf = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Bold, GraphicsUnit.Pixel))
                    using (System.Drawing.SolidBrush dark = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(60, 30, 10)))
                    {
                        using (StringFormat wfmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                        {
                            g.DrawString("!", wf, dark, new RectangleF(40, 43, 20, 15), wfmt);
                        }
                    }
                }

                IntPtr hBitmap = bmp.GetHbitmap();
                try
                {
                    ImageSource src = Imaging.CreateBitmapSourceFromHBitmap(hBitmap, IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                    src.Freeze();
                    return src;
                }
                finally
                {
                    DeleteObject(hBitmap);
                }
            }
        }

        private static string ResolveMovedPath(string rawPath)
        {
            if (string.IsNullOrWhiteSpace(rawPath)) return rawPath;
            string p = Environment.ExpandEnvironmentVariables(rawPath.Trim().Trim('"'));
            if (File.Exists(p) || Directory.Exists(p)) return p;
            if (p.Length > 3 && p[1] == ':' && p[2] == '\\')
            {
                string rest = p.Substring(2);
                foreach (char drv in new[] { 'C', 'D', 'E', 'F', 'G', 'H' })
                {
                    string candidate = drv + ":" + rest;
                    if (File.Exists(candidate) || Directory.Exists(candidate))
                        return candidate;
                }
            }
            return p;
        }

        public static ImageSource TryLoadIconFromPath(string rawPath, int iconIndex)
        {
            try
            {
                string path = ResolveMovedPath(rawPath);
                if (string.IsNullOrWhiteSpace(path)) return null;

                if (Directory.Exists(path))
                {
                    SHFILEINFOW shfi = new SHFILEINFOW();
                    IntPtr res = SHGetFileInfoW(path, FILE_ATTRIBUTE_DIRECTORY, ref shfi, (uint)Marshal.SizeOf(shfi), SHGFI_ICON | SHGFI_LARGEICON);
                    if (res != IntPtr.Zero && shfi.hIcon != IntPtr.Zero)
                    {
                        try
                        {
                            ImageSource src = Imaging.CreateBitmapSourceFromHIcon(shfi.hIcon, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                            src.Freeze();
                            return src;
                        }
                        finally
                        {
                            DestroyIcon(shfi.hIcon);
                        }
                    }
                }

                if (!File.Exists(path)) return null;

                string ext = Path.GetExtension(path).ToLowerInvariant();
                if (ext == ".png" || ext == ".jpg" || ext == ".jpeg" || ext == ".bmp")
                {
                    BitmapImage bi = new BitmapImage();
                    bi.BeginInit();
                    bi.CacheOption = BitmapCacheOption.OnLoad;
                    bi.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
                    bi.UriSource = new Uri(path, UriKind.Absolute);
                    bi.EndInit();
                    bi.Freeze();
                    return bi;
                }

                if (ext == ".ico" && iconIndex == 0)
                {
                    using (Icon ico = new Icon(path, 48, 48))
                    {
                        ImageSource src = Imaging.CreateBitmapSourceFromHIcon(ico.Handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                        src.Freeze();
                        return src;
                    }
                }

                IntPtr[] largeIcons = new IntPtr[1];
                IntPtr[] smallIcons = new IntPtr[1];
                uint extracted = ExtractIconExW(path, iconIndex, largeIcons, smallIcons, 1);
                try
                {
                    IntPtr hIcon = largeIcons[0] != IntPtr.Zero ? largeIcons[0] : smallIcons[0];
                    if (extracted > 0 && hIcon != IntPtr.Zero)
                    {
                        ImageSource src = Imaging.CreateBitmapSourceFromHIcon(hIcon, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                        src.Freeze();
                        return src;
                    }
                }
                finally
                {
                    if (largeIcons[0] != IntPtr.Zero) DestroyIcon(largeIcons[0]);
                    if (smallIcons[0] != IntPtr.Zero) DestroyIcon(smallIcons[0]);
                }

                using (Icon assoc = Icon.ExtractAssociatedIcon(path))
                {
                    if (assoc != null)
                    {
                        ImageSource src = Imaging.CreateBitmapSourceFromHIcon(assoc.Handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                        src.Freeze();
                        return src;
                    }
                }
            }
            catch
            {
            }
            return null;
        }

        private static readonly ImageSource[] _actionBadgeCache = new ImageSource[13];
        private static readonly object _actionBadgeLock = new object();

        public static ImageSource CreateActionBadgeIcon(int actionId)
        {
            int idx = (actionId >= 1 && actionId <= 11) ? actionId : 0;
            if (_actionBadgeCache[idx] != null) return _actionBadgeCache[idx];
            lock (_actionBadgeLock)
            {
                if (_actionBadgeCache[idx] != null) return _actionBadgeCache[idx];
                ImageSource src = CreateActionBadgeIconCore(actionId);
                _actionBadgeCache[idx] = src;
                return src;
            }
        }

        private static ImageSource CreateActionBadgeIconCore(int actionId)
        {
            switch (actionId)
            {
                case 1: return CreateBadgeBitmap("🖥", System.Drawing.Color.FromArgb(59, 130, 246), System.Drawing.Color.FromArgb(29, 78, 216));
                case 2: return CreateBadgeBitmap("▶", System.Drawing.Color.FromArgb(16, 185, 129), System.Drawing.Color.FromArgb(5, 150, 105));
                case 3: return CreateBadgeBitmap("⚙", System.Drawing.Color.FromArgb(100, 116, 139), System.Drawing.Color.FromArgb(51, 65, 85));
                case 4: return CreateBadgeBitmap("📦", System.Drawing.Color.FromArgb(139, 92, 246), System.Drawing.Color.FromArgb(109, 40, 217));
                case 5: return CreateBadgeBitmap("🔒", System.Drawing.Color.FromArgb(245, 158, 11), System.Drawing.Color.FromArgb(217, 119, 6));
                case 6: return CreateBadgeBitmap("🚪", System.Drawing.Color.FromArgb(234, 88, 12), System.Drawing.Color.FromArgb(194, 65, 12));
                case 7: return CreateBadgeBitmap("⏻", System.Drawing.Color.FromArgb(239, 68, 68), System.Drawing.Color.FromArgb(185, 28, 28));
                case 8: return CreateBadgeBitmap("🔄", System.Drawing.Color.FromArgb(249, 115, 22), System.Drawing.Color.FromArgb(194, 65, 12));
                case 9: return CreateBadgeBitmap("🌙", System.Drawing.Color.FromArgb(99, 102, 241), System.Drawing.Color.FromArgb(67, 56, 202));
                case 10: return CreateBadgeBitmap("❄", System.Drawing.Color.FromArgb(6, 182, 212), System.Drawing.Color.FromArgb(14, 116, 144));
                case 11: return CreateBadgeBitmap("🌑", System.Drawing.Color.FromArgb(71, 85, 105), System.Drawing.Color.FromArgb(15, 23, 42));
                default: return CreateBadgeBitmap("⚡", System.Drawing.Color.FromArgb(59, 130, 246), System.Drawing.Color.FromArgb(37, 99, 235));
            }
        }

        public static ImageSource CreateBadgeBitmap(string glyph, System.Drawing.Color c1, System.Drawing.Color c2)
        {
            using (Bitmap bmp = new Bitmap(64, 64))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                g.Clear(System.Drawing.Color.Transparent);

                using (GraphicsPath path = new GraphicsPath())
                {
                    int r = 16;
                    Rectangle rect = new Rectangle(4, 4, 56, 56);
                    path.AddArc(rect.X, rect.Y, r, r, 180, 90);
                    path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90);
                    path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90);
                    path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90);
                    path.CloseFigure();

                    using (System.Drawing.Drawing2D.LinearGradientBrush br = new System.Drawing.Drawing2D.LinearGradientBrush(rect, c1, c2, LinearGradientMode.ForwardDiagonal))
                    {
                        g.FillPath(br, path);
                    }
                    using (System.Drawing.Pen pen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(90, 255, 255, 255), 1.5f))
                    {
                        g.DrawPath(pen, path);
                    }
                }

                using (Font f = new Font("Segoe UI Emoji", 24f, System.Drawing.FontStyle.Bold, GraphicsUnit.Pixel))
                using (System.Drawing.SolidBrush sb = new System.Drawing.SolidBrush(System.Drawing.Color.White))
                {
                    using (StringFormat sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    })
                    {
                        g.DrawString(glyph, f, sb, new RectangleF(4, 6, 56, 54), sf);
                    }
                }

                IntPtr hBitmap = bmp.GetHbitmap();
                try
                {
                    ImageSource src = Imaging.CreateBitmapSourceFromHBitmap(hBitmap, IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                    src.Freeze();
                    return src;
                }
                finally
                {
                    DeleteObject(hBitmap);
                }
            }
        }

        [DllImport("gdi32.dll")]
        private static extern bool DeleteObject(IntPtr hObject);
    }


    public static class Loc
    {
        public static string CurrentLanguage { get; private set; }
        public static string ConfiguredLanguage { get; private set; }

        public static readonly Dictionary<string, string> SupportedLanguages = new Dictionary<string, string>
        {
            { "auto", "自动匹配 (跟随系统) / Auto (System Default)" },
            { "en", "English (United States)" },
            { "zh-CN", "简体中文 (Simplified Chinese)" },
            { "zh-TW", "繁體中文 (Traditional Chinese)" },
            { "es", "Español (Spanish)" },
            { "fr", "Français (French)" },
            { "ru", "Русский (Russian)" },
            { "pt", "Português (Portuguese)" },
            { "de", "Deutsch (German)" },
            { "ja", "日本語 (Japanese)" },
            { "ko", "한국어 (Korean)" }
        };

        private static readonly Dictionary<string, Dictionary<string, string>> _locales =
            new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

        static Loc()
        {
            RegisterStrings();
            Initialize("auto");
        }

        public static string NormalizeLanguageCode(string lang)
        {
            if (string.IsNullOrWhiteSpace(lang) || lang.Equals("auto", StringComparison.OrdinalIgnoreCase))
                return DetectSystemLanguage();

            string l = lang.Trim();
            if (l.StartsWith("zh", StringComparison.OrdinalIgnoreCase))
            {
                if (l.Equals("zh-TW", StringComparison.OrdinalIgnoreCase) ||
                    l.Equals("zh-HK", StringComparison.OrdinalIgnoreCase) ||
                    l.Equals("zh-MO", StringComparison.OrdinalIgnoreCase) ||
                    l.IndexOf("Hant", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    l.IndexOf("Traditional", StringComparison.OrdinalIgnoreCase) >= 0)
                    return "zh-TW";
                return "zh-CN";
            }
            if (l.StartsWith("es", StringComparison.OrdinalIgnoreCase)) return "es";
            if (l.StartsWith("fr", StringComparison.OrdinalIgnoreCase)) return "fr";
            if (l.StartsWith("ru", StringComparison.OrdinalIgnoreCase)) return "ru";
            if (l.StartsWith("pt", StringComparison.OrdinalIgnoreCase)) return "pt";
            if (l.StartsWith("de", StringComparison.OrdinalIgnoreCase)) return "de";
            if (l.StartsWith("ja", StringComparison.OrdinalIgnoreCase)) return "ja";
            if (l.StartsWith("ko", StringComparison.OrdinalIgnoreCase)) return "ko";
            return "en";
        }

        public static string DetectSystemLanguage()
        {
            try
            {
                string ui = System.Globalization.CultureInfo.CurrentUICulture.Name;
                if (ui.StartsWith("zh", StringComparison.OrdinalIgnoreCase))
                {
                    if (ui.Equals("zh-TW", StringComparison.OrdinalIgnoreCase) ||
                        ui.Equals("zh-HK", StringComparison.OrdinalIgnoreCase) ||
                        ui.Equals("zh-MO", StringComparison.OrdinalIgnoreCase) ||
                        ui.IndexOf("Hant", StringComparison.OrdinalIgnoreCase) >= 0)
                        return "zh-TW";
                    return "zh-CN";
                }
                if (ui.StartsWith("es", StringComparison.OrdinalIgnoreCase)) return "es";
                if (ui.StartsWith("fr", StringComparison.OrdinalIgnoreCase)) return "fr";
                if (ui.StartsWith("ru", StringComparison.OrdinalIgnoreCase)) return "ru";
                if (ui.StartsWith("pt", StringComparison.OrdinalIgnoreCase)) return "pt";
                if (ui.StartsWith("de", StringComparison.OrdinalIgnoreCase)) return "de";
                if (ui.StartsWith("ja", StringComparison.OrdinalIgnoreCase)) return "ja";
                if (ui.StartsWith("ko", StringComparison.OrdinalIgnoreCase)) return "ko";
            }
            catch { }
            return "en";
        }

        public static event Action LanguageChanged;

        public static void Initialize(string languageConfig)
        {
            ConfiguredLanguage = string.IsNullOrWhiteSpace(languageConfig) ? "auto" : languageConfig.Trim();
            CurrentLanguage = NormalizeLanguageCode(ConfiguredLanguage);
            try
            {
                var handler = LanguageChanged;
                if (handler != null) handler();
            }
            catch { }
        }

        public static string T(string key, string fallback = null)
        {
            if (string.IsNullOrEmpty(key)) return fallback ?? "";

            Dictionary<string, string> dict;
            // 1. 优先从当前生效语言检索
            if (_locales.TryGetValue(CurrentLanguage, out dict) && dict != null)
            {
                string val;
                if (dict.TryGetValue(key, out val) && !string.IsNullOrEmpty(val))
                    return val;
            }

            // 2. 回退到英文基准
            if (_locales.TryGetValue("en", out dict) && dict != null)
            {
                string val;
                if (dict.TryGetValue(key, out val) && !string.IsNullOrEmpty(val))
                    return val;
            }

            return fallback ?? key;
        }

                public static string[] GetSystemActionNames()
        {
            string[] res = new string[11];
            for (int i = 0; i < 11; i++) res[i] = T("Action.Full." + (i + 1));
            return res;
        }

        public static string[] GetSystemActionShortNames()
        {
            string[] res = new string[11];
            for (int i = 0; i < 11; i++) res[i] = T("Action.Short." + (i + 1));
            return res;
        }

        public static string GetDefaultBackupFileName(string lang = null)
        {
            // 全面统一采用纯英文命名规范（移除任何中文字符），格式为：QuickLaunch_Backup_yyyyMMdd_HHmmss.reg
            return string.Format("QuickLaunch_Backup_{0:yyyyMMdd_HHmmss}.reg", DateTime.Now);
        }

        private static void Set(string lang, string key, string text)
        {
            if (string.IsNullOrEmpty(lang) || string.IsNullOrEmpty(key) || text == null) return;
            Dictionary<string, string> dict;
            if (!_locales.TryGetValue(lang, out dict))
            {
                dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                _locales[lang] = dict;
            }
            dict[key] = text;
        }

        private static void Add(string key, string en, string zhCn, string zhTw = null, string es = null, string fr = null, string ru = null, string pt = null, string de = null, string ja = null, string ko = null)
        {
            Set("en", key, en);
            Set("zh-CN", key, zhCn ?? en);
            Set("zh-TW", key, zhTw ?? zhCn ?? en);
            Set("es", key, es ?? en);
            Set("fr", key, fr ?? en);
            Set("ru", key, ru ?? en);
            Set("pt", key, pt ?? en);
            Set("de", key, de ?? en);
            Set("ja", key, ja ?? en);
            Set("ko", key, ko ?? en);
        }

        private static void RegisterStrings()
        {
            // Common
            Add("Common.OK", "OK", "确定", "確定", "Aceptar", "OK", "ОК", "OK", "OK", "OK", "확인");
            Add("Common.Cancel", "Cancel", "取消", "取消", "Cancelar", "Annuler", "Отмена", "Cancelar", "Abbrechen", "キャンセル", "취소");
            Add("Common.Apply", "&Apply", "应用(&A)", "套用(&A)", "&Aplicar", "&Appliquer", "&Применить", "&Aplicar", "&Anwenden", "適用(&A)", "적용(&A)");
            Add("Common.Browse", "&Browse...", "浏览(&B)...", "瀏覽(&B)...", "&Examinar...", "&Parcourir...", "&Обзор...", "&Procurar...", "&Durchsuchen...", "参照(&B)...", "찾아보기(&B)...");
            Add("Common.Close", "Close", "关闭", "關閉", "Cerrar", "Fermer", "Закрыть", "Fechar", "Schließen", "閉じる", "닫기");
            Add("Common.None", "(None)", "(无)", "(無)", "(Ninguno)", "(Aucun)", "(Нет)", "(Nenhum)", "(Keine)", "(なし)", "(없음)");

            // TitleBar & Window
            Add("TitleBar.Minimize", "Minimize", "最小化", "最小化", "Minimizar", "Réduire", "Свернуть", "Minimizar", "Minimieren", "最小化", "최소화");
            Add("TitleBar.Close", "Close QuickLaunch", "关闭 QuickLaunch", "關閉 QuickLaunch", "Cerrar QuickLaunch", "Fermer QuickLaunch", "Закрыть QuickLaunch", "Fechar QuickLaunch", "QuickLaunch schließen", "QuickLaunch を閉じる", "QuickLaunch 닫기");
            Add("TitleBar.InhibitCloseMsg", "Close operation is inhibited (Hold Ctrl to force close)", "关闭操作已被禁用 (按住 Ctrl 可强制关闭)", "關閉操作已被禁用 (按住 Ctrl 可強制關閉)", "El cierre está bloqueado (Mantenga presionado Ctrl para forzar)", "La fermeture est verrouillée (Maintenez Ctrl pour forcer)", "Закрытие заблокировано (Удерживайте Ctrl для закрытия)", "O encerramento está bloqueado (Segure Ctrl para forçar)", "Schließen gesperrt (Strg gedrückt halten zum Erzwingen)", "閉じる操作は無効化されています (Ctrlを押しながら強制終了)", "닫기 작업이 비활성화되었습니다 (강제 종료하려면 Ctrl 키를 누르세요)");
            Add("TitleBar.InhibitMinMsg", "Minimize operation is inhibited (Hold Ctrl to force minimize)", "最小化操作已被禁用 (按住 Ctrl 可强制最小化)", "最小化操作已被禁用 (按住 Ctrl 可強制最小化)", "La minimización está bloqueada (Mantenga Ctrl para forzar)", "La réduction est verrouillée (Maintenez Ctrl pour forcer)", "Сворачивание заблокировано (Удерживайте Ctrl для сворачивания)", "A minimização está bloqueada (Segure Ctrl para forçar)", "Minimieren gesperrt (Strg gedrückt halten zum Erzwingen)", "最小化操作は無効化されています (Ctrlを押しながら強制最小化)", "최소화 작업이 비활성화되었습니다 (강제 최소화하려면 Ctrl 키를 누르세요)");

            // Operation Banners
            Add("Banner.Duplicate", "Click an empty slot to duplicate, or press Esc to cancel", "请点击目标空槽位完成复制，或按 Esc 取消", "請點擊目標空位置完成複製，或按 Esc 取消", "Haga clic en una ranura vacía para duplicar o pulse Esc para cancelar", "Cliquez sur un emplacement vide pour dupliquer, ou Échap pour annuler", "Нажмите на пустую ячейку для копирования или Esc для отмены", "Clique em um slot vazio para duplicar ou Esc para cancelar", "Klicken Sie auf einen leeren Platz zum Duplizieren oder Esc zum Abbrechen", "コピー先のスロットをクリックするか、Escキーでキャンセルします", "복제할 빈 슬롯을 클릭하거나 Esc 키를 눌러 취소하세요");
            Add("Banner.Swap", "Click a target slot to swap, or press Esc to cancel", "请点击目标槽位完成互换，或按 Esc 取消", "請點擊目標槽位完成互換，或按 Esc 取消", "Haga clic en una ranura para intercambiar o pulse Esc para cancelar", "Cliquez sur un emplacement cible pour échanger, ou Échap pour annuler", "Нажмите на целевую ячейку для обмена или Esc для отмены", "Clique em um slot para trocar ou Esc para cancelar", "Klicken Sie auf einen Platz zum Tauschen oder Esc zum Abbrechen", "交換先のスロットをクリックするか、Escキーでキャンセルします", "교환할 슬롯을 클릭하거나 Esc 키를 눌러 취소하세요");
            Add("Banner.Arrange", "Click target position to arrange, or press Esc to cancel", "请点击插入位置完成排列，或按 Esc 取消", "請點擊插入位置完成排列，或按 Esc 取消", "Haga clic en la posición para ordenar o pulse Esc para cancelar", "Cliquez sur la position pour réorganiser, ou Échap pour annuler", "Нажмите на позицию для перемещения или Esc для отмены", "Clique na posição para organizar ou Esc para cancelar", "Klicken Sie auf die Position zum Anordnen oder Esc zum Abbrechen", "配置先の位置をクリックするか、Escキーでキャンセルします", "배치할 위치를 클릭하거나 Esc 키를 눌러 취소하세요");
            Add("Banner.CancelBtn", "Cancel (Esc)", "取消 (Esc)", "取消 (Esc)", "Cancelar (Esc)", "Annuler (Échap)", "Отмена (Esc)", "Cancelar (Esc)", "Abbrechen (Esc)", "キャンセル (Esc)", "취소 (Esc)");

            // Status Bar
            Add("Status.Ready", "Ready", "就绪", "就緒", "Listo", "Prêt", "Готов", "Pronto", "Bereit", "準備完了", "준비 완료");
            Add("Status.ShortcutCreated", "Desktop shortcut created: ", "已在桌面创建快捷方式：", "已在桌面建立捷徑：", "Acceso directo creado: ", "Raccourci de bureau créé : ", "Ярлык создан: ", "Atalho criado: ", "Desktop-Verknüpfung erstellt: ", "デスクトップショートカットを作成しました: ", "바탕화면 바로가기 생성 완료: ");
            Add("Status.ScaleFormat", "UI Scale: {0}%", "界面缩放比例: {0}%", "介面縮放比例: {0}%", "Escala de interfaz: {0}%", "Échelle UI : {0}%", "Масштаб интерфейса: {0}%", "Escala da interface: {0}%", "UI-Skalierung: {0}%", "UI倍率: {0}%", "UI 배율: {0}%");
            Add("Status.GroupSwitched", "Switched to group: {0}", "已切换到群组: {0}", "已切換到群組: {0}", "Cambiado al grupo: {0}", "Passé au groupe : {0}", "Переключено на группу: {0}", "Mudou para o grupo: {0}", "Gewechselt zu Gruppe: {0}", "グループを切り替えました: {0}", "그룹 전환 완료: {0}");

            // Main Context Menu
            Add("Menu.Launch", "🚀 &Launch", "🚀 运行(&L)", "🚀 執行(&L)", "🚀 &Ejecutar", "🚀 &Lancer", "🚀 &Запустить", "🚀 &Executar", "🚀 &Starten", "🚀 実行(&L)", "🚀 실행(&L)");
            Add("Menu.OpenFolder", "📂 Open Containing Folder (Ctrl+Click)", "📂 打开所在文件夹 (Ctrl+左键)", "📂 開啟所在資料夾 (Ctrl+左鍵)", "📂 Abrir carpeta contenedora (Ctrl+Clic)", "📂 Ouvrir le dossier contenant (Ctrl+Clic)", "📂 Открыть папку с файлом (Ctrl+Клик)", "📂 Abrir pasta que contém (Ctrl+Clique)", "📂 Speicherort öffnen (Strg+Klick)", "📂 保存先フォルダを開く (Ctrl+左クリック)", "📂 파일 위치 열기 (Ctrl+클릭)");
            Add("Menu.ButtonProps", "⚙ &Properties(&P)...", "⚙ 属性(&P)...", "⚙ 屬性(&P)...", "⚙ &Propiedades(&P)...", "⚙ &Propriétés(&P)...", "⚙ &Свойства(&P)...", "⚙ &Propriedades(&P)...", "⚙ &Eigenschaften(&P)...", "⚙ プロパティ(&P)...", "⚙ 속성(&P)...");
            Add("Menu.Clear", "🗑 &Clear(&C)", "🗑 清除(&C)", "🗑 清除(&C)", "🗑 &Borrar(&C)", "🗑 &Effacer(&C)", "🗑 &Очистить(&C)", "🗑 &Limpar(&C)", "🗑 &Löschen(&C)", "🗑 削除(&C)", "🗑 지우기(&C)");
            Add("Menu.Duplicate", "📋 &Duplicate(&D)...", "📋 复制(&D)...", "📋 複製(&D)...", "📋 &Duplicar(&D)...", "📋 &Dupliquer(&D)...", "📋 &Дублировать(&D)...", "📋 &Duplicar(&D)...", "📋 &Duplizieren(&D)...", "📋 複製(&D)...", "📋 복제(&D)...");
            Add("Menu.Swap", "⇄ &Swap(&S)...", "⇄ 交换按钮(&S)...", "⇄ 交換按鈕(&S)...", "⇄ &Intercambiar(&S)...", "⇄ &Échanger(&S)...", "⇄ &Поменять местами(&S)...", "⇄ &Trocar(&S)...", "⇄ &Tauschen(&S)...", "⇄ 入れ替え(&S)...", "⇄ 맞바꾸기(&S)...");
            Add("Menu.Arrange", "↪ A&rrange(&A)...", "↪ 排列(&A)...", "↪ 排列(&A)...", "↪ &Organizar(&A)...", "↪ &Réorganiser(&A)...", "↪ &Упорядочить(&A)...", "↪ &Organizar(&A)...", "↪ &Anordnen(&A)...", "↪ 配置(&A)...", "↪ 배치(&A)...");
            Add("Menu.CreateShortcut", "🔗 Create Desktop Short&cut(&R)", "🔗 创建快捷方式(&R)", "🔗 建立捷徑(&R)", "🔗 Crear acceso directo(&R)", "🔗 Créer un raccourci(&R)", "🔗 Создать ярлык(&R)", "🔗 Criar atalho(&R)", "🔗 Verknüpfung erstellen(&R)", "🔗 ショートカットを作成(&R)", "🔗 바로가기 생성(&R)");
            Add("Menu.Preferences", "🎨 &Preferences(&P)...", "🎨 参数(&P)...", "🎨 偏好設定(&P)...", "🎨 &Preferencias(&P)...", "🎨 &Préférences(&P)...", "🎨 &Параметры(&P)...", "🎨 &Preferências(&P)...", "🎨 &Einstellungen(&P)...", "🎨 環境設定(&P)...", "🎨 환경 설정(&P)...");
            Add("Menu.RollupUp", "Roll-up Window(&U)", "立即上卷收起(&U)", "立即上捲收合(&U)", "Enrollar ventana(&U)", "Enrouler la fenêtre(&U)", "Свернуть в полосу(&U)", "Enrolar janela(&U)", "Fenster einrollen(&U)", "ウィンドウを巻き上げる(&U)", "창 롤업하기(&U)");
            Add("Menu.RollupDown", "Unroll Window(&U)", "展开窗口(&U)", "展開視窗(&U)", "Desenrollar ventana(&U)", "Dérouler la fenêtre(&U)", "Развернуть окно(&U)", "Desenrolar janela(&U)", "Fenster ausrollen(&U)", "ウィンドウを展開(&U)", "창 펼치기(&U)");
            Add("Menu.ToggleTitleBar", "Toggle Title Bar(&N)", "切换标题栏显示(&N)", "切換標題列顯示(&N)", "Alternar barra de título(&N)", "Basculer la barre de titre(&N)", "Переключить строку заголовка(&N)", "Alternar barra de título(&N)", "Titelleiste umschalten(&N)", "タイトルバーの表示切替(&N)", "제목 표시줄 표시 전환(&N)");
            Add("Menu.Scale", "UI Scale ({0}%)", "界面缩放比例 ({0}%)", "介面縮放比例 ({0}%)", "Escala de interfaz ({0}%)", "Échelle de l'interface ({0}%)", "Масштаб интерфейса ({0}%)", "Escala da interface ({0}%)", "UI-Skalierung ({0}%)", "UIスケーリング ({0}%)", "UI 배율 ({0}%)");
            Add("Menu.Minimize", "&Minimize(&N)", "最小化(&N)", "最小化(&N)", "&Minimizar(&N)", "&Réduire(&N)", "&Свернуть(&N)", "&Minimizar(&N)", "&Minimieren(&N)", "最小化(&N)", "최소화(&N)");
            Add("Menu.CloseApp", "✕ Close QuickLaunch(&C)", "✕ 关闭 QuickLaunch(&C)", "✕ 關閉 QuickLaunch(&C)", "✕ Cerrar QuickLaunch(&C)", "✕ Fermer QuickLaunch(&C)", "✕ Закрыть QuickLaunch(&C)", "✕ Fechar QuickLaunch(&C)", "✕ QuickLaunch schließen(&C)", "✕ QuickLaunch を閉じる(&C)", "✕ QuickLaunch 닫기(&C)");
            Add("Menu.LockToolbar", "&Lock Toolbar", "锁定工具栏(&L)", "鎖定工具列(&L)", "&Bloquear barra de herramientas", "&Verrouiller la barre d'outils", "&Закрепить панель инструментов", "&Bloquear barra de ferramentas", "Symbolleiste &sperren", "ツールバーを固定(&L)", "도구 모음 잠금(&L)");
            Add("Menu.Help", "❓ &Help(&H)", "❓ 帮助(&H)", "❓ 說明(&H)", "❓ &Ayuda(&H)", "❓ &Aide(&H)", "❓ &Справка(&H)", "❓ &Ajuda(&H)", "❓ &Hilfe(&H)", "❓ ヘルプ(&H)", "❓ 도움말(&H)");
            Add("Menu.HelpDoc", "Contents(&C)	F1", "目录(&C)	F1", "目錄(&C)	F1", "Contenido(&C)	F1", "Sommaire(&C)	F1", "Содержание(&C)	F1", "Conteúdo(&C)	F1", "Inhalt(&C)	F1", "目次(&C)	F1", "목차(&C)	F1");
            Add("Menu.About", "ℹ &About(&A)...", "ℹ 关于(&A)...", "ℹ 關於(&A)...", "ℹ &Acerca de(&A)...", "ℹ À &propos(&A)...", "ℹ &О программе(&A)...", "ℹ &Sobre(&A)...", "ℹ Ü&ber(&A)...", "ℹ バージョン情報(&A)...", "ℹ 정보(&A)...");
            Add("Menu.Exit", "✕ E&xit QuickLaunch(&X)", "✕ 退出 QuickLaunch(&X)", "✕ 結束 QuickLaunch(&X)", "✕ &Salir de QuickLaunch(&X)", "✕ &Quitter QuickLaunch(&X)", "✕ &Выход из QuickLaunch(&X)", "✕ &Sair do QuickLaunch(&X)", "✕ QuickLaunch &beenden(&X)", "✕ QuickLaunch を終了(&X)", "✕ QuickLaunch 종료(&X)");

            // Group Context Menu
            Add("Menu.Group.MoveLeft", "Move Tab &Left(&L)", "左移标签(&L)", "左移標籤(&L)", "Mover pestaña a la izquierda(&L)", "Déplacer vers la gauche(&L)", "Переместить вкладку влево(&L)", "Mover aba para esquerda(&L)", "Reiter nach links(&L)", "タブを左へ移動(&L)", "탭을 왼쪽으로 이동(&L)");
            Add("Menu.Group.MoveRight", "Move Tab &Right(&R)", "右移标签(&R)", "右移標籤(&R)", "Mover pestaña a la derecha(&R)", "Déplacer vers la droite(&R)", "Переместить вкладку вправо(&R)", "Mover aba para direita(&R)", "Reiter nach rechts(&R)", "タブを右へ移動(&R)", "탭을 오른쪽으로 이동(&R)");
            Add("Menu.Group.Rename", "R&ename(&E)...", "重命名(&E)...", "重新命名(&E)...", "Cambiar nomb&re(&E)...", "R&enommer(&E)...", "П&ереименовать(&E)...", "R&enomear(&E)...", "Umn&ennen(&E)...", "名前の変更(&E)...", "이름 바꾸기(&E)...");
            Add("Menu.Group.Delete", "&Delete Group(&D)", "删除群组(&D)", "刪除群組(&D)", "&Eliminar grupo(&D)", "&Supprimer le groupe(&D)", "&Удалить группу(&D)", "&Excluir grupo(&D)", "Gruppe &löschen(&D)", "グループの削除(&D)", "그룹 삭제(&D)");
            Add("Menu.Group.Appearance", "Appearance", "外观", "外觀", "Apariencia", "Apparence", "Внешний вид", "Aparência", "Aussehen", "外観", "모양");
            Add("Menu.Group.StyleStandard", "&Standard(&N)", "标准(&N)", "標準(&N)", "E&stándar(&N)", "&Standard(&N)", "&Стандарт(&N)", "&Padrão(&N)", "&Standard(&N)", "標準(&N)", "표준(&N)");
            Add("Menu.Group.StyleButton", "&Buttons(&B)", "按钮(&B)", "按鈕(&B)", "&Botones(&B)", "&Boutons(&B)", "&Кнопки(&B)", "&Botões(&B)", "&Schaltflächen(&B)", "ボタン(&B)", "버튼(&B)");
            Add("Menu.Group.StyleFlat", "&Flat Buttons(&F)", "扁平按钮(&F)", "扁平按鈕(&F)", "Botones &planos(&F)", "Boutons &plats(&F)", "&Плоские кнопки(&F)", "Botões &planos(&F)", "&Flache Schaltflächen(&F)", "フラットボタン(&F)", "플랫 버튼(&F)");

            // Clock Context Menu
            Add("Menu.Clock.Time", "&Time(&T)", "时间(&T)", "時間(&T)", "&Hora(&T)", "&Heure(&T)", "&Время(&T)", "&Hora(&T)", "&Uhrzeit(&T)", "時刻(&T)", "시간(&T)");
            Add("Menu.Clock.Date", "&Date(&D)", "日期(&D)", "日期(&D)", "&Fecha(&D)", "&Date(&D)", "&Дата(&D)", "&Data(&D)", "&Datum(&D)", "日付(&D)", "날짜(&D)");
            Add("Menu.Clock.TimeAndDate", "Time &and Date(&A)", "时间与日期(&A)", "時間與日期(&A)", "Hora y &fecha(&A)", "Heure &et date(&A)", "Время &и дата(&A)", "Hora &e data(&A)", "Uhrzeit &und Datum(&A)", "時刻と日付(&A)", "시간 및 날짜(&A)");
            Add("Menu.Clock.None", "&None(&N)", "无(&N)", "無(&N)", "&Ninguno(&N)", "&Aucun(&N)", "&Нет(&N)", "&Nenhum(&N)", "&Keine(&N)", "なし(&N)", "없음(&N)");

            // Tray Menu
            Add("Tray.ShowQuickLaunch", "🚀 &Show QuickLaunch(&S)", "🚀 显示 QuickLaunch(&S)", "🚀 顯示 QuickLaunch(&S)", "🚀 &Mostrar QuickLaunch(&S)", "🚀 &Afficher QuickLaunch(&S)", "🚀 &Показать QuickLaunch(&S)", "🚀 &Mostrar QuickLaunch(&S)", "🚀 QuickLaunch &anzeigen(&S)", "🚀 QuickLaunch を表示(&S)", "🚀 QuickLaunch 표시(&S)");
            Add("Tray.Preferences", "🎨 &Preferences(&P)...", "🎨 参数设置(&P)...", "🎨 偏好設定(&P)...", "🎨 &Preferencias(&P)...", "🎨 &Préférences(&P)...", "🎨 &Параметры(&P)...", "🎨 &Preferências(&P)...", "🎨 &Einstellungen(&P)...", "🎨 環境設定(&P)...", "🎨 환경 설정(&P)...");
            Add("Tray.About", "ℹ &About(&A)...", "ℹ 关于(&A)...", "ℹ 關於(&A)...", "ℹ &Acerca de(&A)...", "ℹ À &propos(&A)...", "ℹ &О программе(&A)...", "ℹ &Sobre(&A)...", "ℹ Ü&ber(&A)...", "ℹ バージョン情報(&A)...", "ℹ 정보(&A)...");
            Add("Tray.Exit", "✕ E&xit QuickLaunch(&X)", "✕ 退出 QuickLaunch(&X)", "✕ 結束 QuickLaunch(&X)", "✕ &Salir de QuickLaunch(&X)", "✕ &Quitter QuickLaunch(&X)", "✕ &Выход из QuickLaunch(&X)", "✕ &Sair do QuickLaunch(&X)", "✕ QuickLaunch &beenden(&X)", "✕ QuickLaunch を終了(&X)", "✕ QuickLaunch 종료(&X)");

            // Interactive Messages & Dialogs
            Add("Msg.ClearButtonConfirm", "Are you sure you want to clear the configuration for button \"{0}\"?", "确定要清除按钮“{0}”的配置吗？", "確定要清除按鈕「{0}」的設定嗎？", "¿Está seguro de que desea borrar la configuración del botón \"{0}\"?", "Voulez-vous vraiment effacer la configuration du bouton « {0} » ?", "Вы уверены, что хотите очистить конфигурацию кнопки «{0}»?", "Tem certeza de que deseja limpar a configuração do botão \"{0}\"?", "Möchten Sie die Konfiguration für Schaltfläche „{0}“ wirklich löschen?", "ボタン「{0}」の設定を消去してもよろしいですか？", "버튼 \"{0}\"의 설정을 지우시겠습니까?");
            Add("Msg.ClearButtonTitle", "Clear Button", "清除按钮", "清除按鈕", "Borrar botón", "Effacer le bouton", "Очистить кнопку", "Limpar botão", "Schaltfläche löschen", "ボタンの消去", "버튼 지우기");
            Add("Msg.DeleteGroupConfirm", "Are you sure you want to delete group \"{0}\" and all its buttons?", "确定要删除群组“{0}”及其包含的按钮吗？", "確定要刪除群組「{0}」及其包含的所有按鈕嗎？", "¿Está seguro de que desea eliminar el grupo \"{0}\" y todos sus botones?", "Voulez-vous vraiment supprimer le groupe « {0} » et tous ses boutons ?", "Вы уверены, что хотите удалить группу «{0}» и все её кнопки?", "Tem certeza de que deseja excluir o grupo \"{0}\" e todos os seus botões?", "Möchten Sie die Gruppe „{0}“ und alle enthaltenen Schaltflächen wirklich löschen?", "グループ「{0}」と含まれるすべてのボタンを削除してもよろしいですか？", "그룹 \"{0}\" 및 모든 버튼을 삭제하시겠습니까?");
            Add("Msg.DeleteGroupTitle", "Delete Group", "删除群组", "刪除群組", "Eliminar grupo", "Supprimer le groupe", "Удалить группу", "Excluir grupo", "Gruppe löschen", "グループの削除", "그룹 삭제");
            Add("Msg.GroupNameTitle", "Group Name", "群组名称", "群組名稱", "Nombre de grupo", "Nom du groupe", "Имя группы", "Nome do grupo", "Gruppenname", "グループ名", "그룹 이름");
            Add("Msg.GroupNamePrompt", "Please enter the group name:", "请输入群组名称：", "請輸入群組名稱：", "Introduzca el nombre del grupo:", "Veuillez saisir le nom du groupe :", "Пожалуйста, введите имя группы:", "Digite o nome do grupo:", "Bitte Gruppennamen eingeben:", "グループ名を入力してください:", "그룹 이름을 입력하십시오:");
            Add("Banner.OpFormat", "{0} \"{1}\": Click target button to complete (Press Esc to cancel)", "{0} “{1}”: 点击目标按钮完成操作 (按 Esc 取消)", "{0} 「{1}」: 點擊目標按鈕完成操作 (按 Esc 取消)", "{0} \"{1}\": Haga clic en el botón de destino para completar (Pulse Esc para cancelar)", "{0} « {1} » : Cliquez sur le bouton cible pour terminer (Échap pour annuler)", "{0} «{1}»: Нажмите на целевую кнопку для завершения (Нажмите Esc для отмены)", "{0} \"{1}\": Clique no botão de destino para concluir (Pressione Esc para cancelar)", "{0} „{1}“: Auf Zielschaltfläche klicken zum Abschließen (Esc zum Abbrechen)", "{0} 「{1}」: 対象のボタンをクリックして完了 (Escキーでキャンセル)", "{0} \"{1}\": 대상 버튼을 클릭하여 완료 (Esc 키를 눌러 취소)");
            Add("Banner.OpDup", "Duplicating", "正在复制", "正在複製", "Duplicando", "Duplication de", "Копирование", "Duplicando", "Duplizieren", "複製中", "복제 중");
            Add("Banner.OpSwap", "Swapping", "正在交换", "正在交換", "Intercambiando", "Échange de", "Обмен", "Trocando", "Tauschen", "入れ替え中", "맞바꾸는 중");
            Add("Banner.OpArrange", "Arranging", "正在排列", "正在排列", "Organizando", "Réorganisation de", "Упорядочивание", "Organizando", "Anordnen", "配置中", "배치 중");

            // Backup & Restore
            Add("Backup.SaveTitle", "Backup QuickLaunch Settings (.reg)", "备份 QuickLaunch 设置 (.reg)", "備份 QuickLaunch 設定 (.reg)", "Copia de seguridad de QuickLaunch (.reg)", "Sauvegarde des paramètres QuickLaunch (.reg)", "Резервное копирование QuickLaunch (.reg)", "Backup das configurações do QuickLaunch (.reg)", "QuickLaunch-Einstellungen sichern (.reg)", "QuickLaunch 設定のバックアップ (.reg)", "QuickLaunch 설정 백업 (.reg)");
            Add("Backup.RegFilter", "Registry Files (*.reg)|*.reg", "注册表文件 (*.reg)|*.reg", "登錄檔 (*.reg)|*.reg", "Archivos de registro (*.reg)|*.reg", "Fichiers de registre (*.reg)|*.reg", "Файлы реестра (*.reg)|*.reg", "Arquivos de registro (*.reg)|*.reg", "Registrierungsdateien (*.reg)|*.reg", "レジストリ ファイル (*.reg)|*.reg", "레지스트리 파일 (*.reg)|*.reg");
            Add("Backup.SuccessMsg", "Settings successfully backed up to:\n{0}", "设置已备份到：\n{0}", "設定已備份至：\n{0}", "Configuración respaldada con éxito en:\n{0}", "Paramètres sauvegardés avec succès dans :\n{0}", "Настройки успешно сохранены в:\n{0}", "Configurações salvas com sucesso em:\n{0}", "Einstellungen erfolgreich gesichert in:\n{0}", "設定が正常にバックアップされました:\n{0}", "설정이 성공적으로 백업되었습니다:\n{0}");
            Add("Backup.SuccessTitle", "Backup Completed", "备份完成", "備份完成", "Copia completada", "Sauvegarde terminée", "Резервная копия создана", "Backup concluído", "Sicherung abgeschlossen", "バックアップ完了", "백업 완료");
            Add("Backup.ImportTitle", "Import QuickLaunch .reg Backup File", "导入 QuickLaunch .reg 备份文件", "匯入 QuickLaunch .reg 備份檔案", "Importar archivo de copia de seguridad QuickLaunch (.reg)", "Importer une sauvegarde QuickLaunch (.reg)", "Импорт файла резервной копии QuickLaunch (.reg)", "Importar arquivo de backup do QuickLaunch (.reg)", "QuickLaunch-Sicherung importieren (.reg)", "QuickLaunch .reg バックアップのインポート", "QuickLaunch .reg 백업 파일 가져오기");
            Add("Backup.ImportFilter", "Registry Files (*.reg)|*.reg|All Files (*.*)|*.*", "注册表文件 (*.reg)|*.reg|所有文件 (*.*)|*.*", "登錄檔 (*.reg)|*.reg|所有檔案 (*.*)|*.*", "Archivos de registro (*.reg)|*.reg|Todos los archivos (*.*)|*.*", "Fichiers de registre (*.reg)|*.reg|Tous les fichiers (*.*)|*.*", "Файлы реестра (*.reg)|*.reg|Все файлы (*.*)|*.*", "Arquivos de registro (*.reg)|*.reg|Todos os arquivos (*.*)|*.*", "Registrierungsdateien (*.reg)|*.reg|Alle Dateien (*.*)|*.*", "レジストリ ファイル (*.reg)|*.reg|すべてのファイル (*.*)|*.*", "레지스트리 파일 (*.reg)|*.reg|모든 파일 (*.*)|*.*");
            Add("Backup.ImportSuccessMsg", "Settings imported successfully and applied dynamically!", "设置导入成功，已动态应用最新配置！", "設定匯入成功，已即時套用最新設定！", "¡Configuración importada y aplicada dinámicamente!", "Paramètres importés avec succès et appliqués dynamiquement !", "Настройки успешно импортированы и применены динамически!", "Configurações importadas com sucesso e aplicadas dinamicamente!", "Einstellungen erfolgreich importiert und dynamisch angewendet!", "設定がインポートされ、即座に反映されました！", "설정을 성공적으로 가져왔으며 동적으로 적용되었습니다!");
            Add("Backup.ImportSuccessTitle", "Import Successful", "导入成功", "匯入成功", "Importación exitosa", "Importation réussie", "Импорт завершён", "Importação bem-sucedida", "Import erfolgreich", "インポート成功", "가져오기 성공");
            Add("Backup.ErrNotFound", "The specified backup file does not exist.", "指定的备份文件不存在。", "指定的備份檔案不存在。", "El archivo de copia de seguridad no existe.", "Le fichier de sauvegarde spécifié n'existe pas.", "Указанный файл резервной копии не существует.", "O arquivo de backup especificado não existe.", "Die angegebene Sicherungsdatei existiert nicht.", "指定されたバックアップファイルが存在しません。", "지정된 백업 파일이 존재하지 않습니다.");
            Add("Backup.ErrInvalid", "Failed to parse the backup file. The format may be damaged or invalid.", "无法解析该备份文件，格式可能已损坏或无效。", "無法解析該備份檔案，格式可能已損毀或無效。", "No se pudo analizar el archivo de copia de seguridad. El formato puede estar dañado.", "Impossible d'analyser le fichier de sauvegarde. Le format est peut-être endommagé.", "Не удалось разобрать файл резервной копии. Формат может быть поврежден.", "Falha ao analisar o arquivo de backup. O formato pode estar danificado.", "Die Sicherungsdatei konnte nicht analysiert werden. Das Format ist möglicherweise beschädigt.", "バックアップファイルを解析できませんでした。フォーマットが破損している可能性があります。", "백업 파일을 구문 분석하지 못했습니다. 형식이 손상되었을 수 있습니다.");
            Add("Backup.ErrFailed", "An error occurred while importing backup:\n{0}", "导入备份时发生错误：\n{0}", "匯入備份時發生錯誤：\n{0}", "Se produjo un error al importar la copia de seguridad:\n{0}", "Une erreur s'est produite lors de l'importation de la sauvegarde :\n{0}", "Произошла ошибка при импорте резервной копии:\n{0}", "Ocorreu um erro ao importar o backup:\n{0}", "Beim Importieren der Sicherung ist ein Fehler aufgetreten:\n{0}", "バックアップのインポート中にエラーが発生しました:\n{0}", "백업을 가져오는 동안 오류가 발생했습니다:\n{0}");
            Add("Backup.ExportErrFailed", "An error occurred while exporting backup:\n{0}", "导出备份时发生错误：\n{0}", "匯出備份時發生錯誤：\n{0}", "Se produjo un error al exportar la copia de seguridad:\n{0}", "Une erreur s'est produite lors de l'exportation de la sauvegarde :\n{0}", "Произошла ошибка при экспорте резервной копии:\n{0}", "Ocorreu um erro ao exportar o backup:\n{0}", "Beim Exportieren der Sicherung ist ein Fehler aufgetreten:\n{0}", "バックアップのエクスポート中にエラーが発生しました:\n{0}", "백업을 내보내는 동안 오류가 발생했습니다:\n{0}");
            Add("Backup.ErrNotFound", "The specified backup file does not exist.", "指定的备份文件不存在。", "指定的備份檔案不存在。", "El archivo de copia de seguridad no existe.", "Le fichier de sauvegarde spécifié n'existe pas.", "Указанный файл резервной копии не существует.", "O arquivo de backup especificado não existe.", "Die angegebene Sicherungsdatei existiert nicht.", "指定されたバックアップファイルが存在しません。", "지정된 백업 파일이 존재하지 않습니다.");
            Add("Backup.ErrInvalid", "Failed to parse the backup file. The format may be damaged or invalid.", "无法解析该备份文件，格式可能已损坏或无效。", "無法解析該備份檔案，格式可能已損毀或無效。", "No se pudo analizar el archivo de copia de seguridad. El formato puede estar dañado.", "Impossible d'analyser le fichier de sauvegarde. Le format est peut-être endommagé.", "Не удалось разобрать файл резервной копии. Формат может быть поврежден.", "Falha ao analisar o arquivo de backup. O formato pode estar danificado.", "Die Sicherungsdatei konnte nicht analysiert werden. Das Format ist möglicherweise beschädigt.", "バックアップファイルを解析できませんでした。フォーマットが破損している可能性があります。", "백업 파일을 구문 분석하지 못했습니다. 형식이 손상되었을 수 있습니다.");
            Add("Backup.ErrFailed", "An error occurred while importing backup:\n{0}", "导入备份时发生错误：\n{0}", "匯入備份時發生錯誤：\n{0}", "Se produjo un error al importar la copia de seguridad:\n{0}", "Une erreur s'est produite lors de l'importation de la sauvegarde :\n{0}", "Произошла ошибка при импорте резервной копии:\n{0}", "Ocorreu um erro ao importar o backup:\n{0}", "Beim Importieren der Sicherung ist ein Fehler aufgetreten:\n{0}", "バックアップのインポート中にエラーが発生しました:\n{0}", "백업을 가져오는 동안 오류가 발생했습니다:\n{0}");
            Add("Backup.ExportErrFailed", "An error occurred while exporting backup:\n{0}", "导出备份时发生错误：\n{0}", "匯出備份時發生錯誤：\n{0}", "Se produjo un error al exportar la copia de seguridad:\n{0}", "Une erreur s'est produite lors de l'exportation de la sauvegarde :\n{0}", "Произошла ошибка при экспорте резервной копии:\n{0}", "Ocorreu um erro ao exportar o backup:\n{0}", "Beim Exportieren der Sicherung ist ein Fehler aufgetreten:\n{0}", "バックアップのエクスポート中にエラーが発生しました:\n{0}", "백업을 내보내는 동안 오류가 발생했습니다:\n{0}");

            // Preferences Tabs
            Add("Pref.Title", "QuickLaunch Preferences", "QuickLaunch 参数设置", "QuickLaunch 偏好設定", "Preferencias de QuickLaunch", "Préférences de QuickLaunch", "Параметры QuickLaunch", "Preferências do QuickLaunch", "QuickLaunch-Einstellungen", "QuickLaunch 環境設定", "QuickLaunch 환경 설정");
            Add("Pref.Tab.General", " General ", " 常规 ", " 一般 ", " General ", " Général ", " Общие ", " Geral ", " Allgemein ", " 全般 ", " 일반 ");
            Add("Pref.Tab.Appearance", " Appearance ", " 外观 ", " 外觀 ", " Apariencia ", " Apparence ", " Внешний вид ", " Aparência ", " Aussehen ", " 外観 ", " 모양 ");
            Add("Pref.Tab.ButtonsGroups", " Buttons & Groups ", " 按钮与群组 ", " 按鈕與群組 ", " Botones y grupos ", " Boutons et groupes ", " Кнопки и группы ", " Botões e grupos ", " Tasten & Gruppen ", " ボタンとグループ ", " 버튼 및 그룹 ");
            Add("Pref.Tab.Fonts", " Fonts ", " 字体 ", " 字型 ", " Fuentes ", " Polices ", " Шрифты ", " Fontes ", " Schriftarten ", " フォント ", " 글꼴 ");
            Add("Pref.Tab.Sounds", " Sounds ", " 声音 ", " 音效 ", " Sonidos ", " Sons ", " Звуки ", " Sons ", " Töne ", " サウンド ", " 사운드 ");
                        Add("Pref.Tab.Folders", " Default Folders ", " 默认文件夹 ", " 預設資料夾 ", " Carpetas pred. ", " Dossiers par défaut ", " Папки по умолч. ", " Pastas padrão ", " Standardordner ", " 既定フォルダ ", " 기본 폴더 ");
            Add("Pref.Section.Maint", "Maintenance & Backup", "维护与备份", "維護與備份", "Mantenimiento y copia", "Maintenance & Sauvegarde", "Обслуживание и копия", "Manutenção e Backup", "Wartung & Sicherung", "メンテナンスとバックアップ", "유지 관리 및 백업");
Add("Pref.Tab.FoldersLang", " Maintenance & Language ", " 维护与语言 ", " 維護與語言 ", " Mantenimiento e idioma ", " Maintenance et langue ", " Обслуживание и язык ", " Manutenção e idioma ", " Wartung & Sprache ", " メンテナンスと言語 ", " 유지관리 및 언어 ");
            Add("Pref.Tab.Network", " Network ", " 网络连接 ", " 網路連線 ", " Red ", " Réseau ", " Сеть ", " Rede ", " Netzwerk ", " ネットワーク ", " 네트워크 ");
            Add("Pref.Tab.Protection", " Protection ", " 保护 ", " 保護 ", " Protección ", " Protection ", " Защита ", " Proteção ", " Schutz ", " 保護 ", " 보호 ");

            // General Tab
            Add("Pref.General.AutoStart", "Launch automatically when Windows starts", "随 Windows 自动启动", "隨 Windows 自動啟動", "Iniciar automáticamente con Windows", "Démarrer automatiquement avec Windows", "Автозапуск при старте Windows", "Iniciar automaticamente com o Windows", "Automatisch mit Windows starten", "Windows 起動時に自動実行", "Windows 시작 시 자동 실행");
            Add("Pref.General.AlwaysOnTop", "Always on top", "始终保持在其他窗口前端 (置顶)", "始終保持在其他視窗最上層", "Siempre visible", "Toujours au premier plan", "Поверх всех окон", "Sempre no topo", "Immer im Vordergrund", "常に最前面に表示", "항상 위에 표시");
            Add("Pref.General.SnapToEdge", "Snap to screen edge automatically", "靠近屏幕边缘时自动磁吸对齐", "靠近螢幕邊緣時自動吸附對齊", "Alinear automáticamente a los bordes de pantalla", "Aligner automatiquement aux bords de l'écran", "Примагничивать к краям экрана", "Encaixar automaticamente nas bordas da tela", "Automatisch an Bildschirmkanten andocken", "画面端への自動スナップ吸着", "화면 가장자리에 자동 스냅 고정");
            Add("Pref.General.SingleInstance", "Single instance only", "仅允许运行单一实例", "僅允許執行單一執行個體", "Permitir solo una instancia", "Instance unique uniquement", "Разрешить только один экземпляр", "Apenas uma instância", "Nur eine Instanz erlauben", "単一インスタンスのみ実行", "단일 인스턴스만 실행");
            Add("Pref.General.ShowInTaskBar", "Show icon in taskbar", "在任务栏中显示图标", "在工作列中顯示圖示", "Mostrar icono en la barra de tareas", "Afficher l'icône dans la barre des tâches", "Показывать значок на панели задач", "Mostrar ícone na barra de tarefas", "Symbol in Taskleiste anzeigen", "タスクバーにアイコンを表示", "작업 표시줄에 아이콘 표시");
            Add("Pref.General.ShowToolTips", "Show button tooltips", "显示按钮提示信息 (ToolTips)", "顯示按鈕提示資訊 (ToolTips)", "Mostrar sugerencias de botones", "Afficher les info-bulles des boutons", "Показывать всплывающие подсказки кнопок", "Mostrar dicas de botões", "QuickInfos für Schaltflächen anzeigen", "ボタンのツールチップを表示", "버튼 툴팁 표시");
            Add("Pref.General.ShowStatusBar", "Show bottom status bar", "显示底部状态栏", "顯示底部狀態列", "Mostrar barra de estado inferior", "Afficher la barre d'état inférieure", "Показывать нижнюю строку состояния", "Mostrar barra de status inferior", "Statusleiste anzeigen", "ステータスバーを表示", "상태 표시줄 표시");
            Add("Pref.General.GlobalHotKey", "Global HotKey:", "全局激活热键:", "全域啟動快速鍵:", "Tecla de acceso rápido global:", "Raccourci global :", "Глобальная горячая клавиша:", "Atalho global:", "Globaler Hotkey:", "グローバルホットキー:", "전역 단축키:");
            Add("Pref.General.CenterToMouse", "Center to mouse when activated", "唤出时居中对齐鼠标指针", "啟動時對齊滑鼠游標居中", "Centrar en el cursor del ratón al activar", "Centrer sur le curseur de la souris à l'activation", "Центрировать по курсору мыши при активации", "Centralizar no cursor do mouse ao ativar", "Beim Aktivieren am Mauszeiger zentrieren", "起動時にマウス位置へセンタリング", "활성화 시 마우스 커서 위치로 중앙 정렬");
            Add("Pref.General.TitleText", "Window title text:", "窗口标题文本:", "視窗標題文字:", "Texto del título de la ventana:", "Texte du titre de la fenêtre :", "Текст заголовка окна:", "Texto do título da janela:", "Fenstertitel:", "ウィンドウのタイトル:", "창 제목 텍스트:");

            // TitleBar & Rollup Tab
            Add("Pref.TitleBar.Style", "Title Bar Style:", "标题栏模式:", "標題列模式:", "Estilo de barra de título:", "Style de barre de titre :", "Стиль строки заголовка:", "Estilo da barra de título:", "Titelleisten-Stil:", "タイトルバースタイル:", "제목 표시줄 스타일:");
            Add("Pref.TitleBar.Standard", "Standard (Title + Controls)", "标准标题栏 (标题+控制按钮)", "標準標題列 (標題+控制按鈕)", "Estándar (Título + Controles)", "Standard (Titre + Contrôles)", "Стандарт (Заголовок + Кнопки)", "Padrão (Título + Controles)", "Standard (Titel + Steuerelemente)", "標準 (タイトル + コントロール)", "표준 (제목 + 컨트롤)");
            Add("Pref.TitleBar.Minimal", "Minimal (Title text only)", "极简标题栏 (仅显示标题文本)", "極簡標題列 (僅顯示標題文字)", "Mínimo (Solo texto de título)", "Minimal (Texte du titre uniquement)", "Минимальный (Только заголовок)", "Mínimo (Apenas texto do título)", "Minimal (Nur Titeltext)", "ミニマル (タイトルのみ)", "미니멀 (제목 텍스트만)");
            Add("Pref.TitleBar.Hidden", "Hidden completely", "完全隐藏标题栏", "完全隱藏標題列", "Oculto completamente", "Complètement masqué", "Полностью скрыть", "Completamente oculto", "Vollständig ausgeblendet", "完全に非表示", "완전히 숨김");
            Add("Pref.TitleBar.AutoRollup", "Enable auto roll-up (Double-click to toggle)", "启用自动上卷 (双击标题栏展开/收起)", "啟用自動上捲 (按兩下標題列展開/收合)", "Habilitar enrollado automático (Doble clic)", "Activer le masquage auto (Double-clic)", "Включить сворачивание в полосу (Двойной клик)", "Ativar enrolamento automático (Clique duplo)", "Automatisches Einrollen aktivieren (Doppelklick)", "自動ロールアップを有効化 (ダブルクリックで開閉)", "자동 롤업 활성화 (더블 클릭으로 펼치기/접기)");
            Add("Pref.TitleBar.RollupDelay", "Roll-up delay (ms):", "自动上卷延迟 (毫秒):", "自動上捲延遲 (毫秒):", "Retardo de enrollado (ms):", "Délai de masquage (ms) :", "Задержка сворачивания (мс):", "Atraso de enrolamento (ms):", "Einroll-Verzögerung (ms):", "ロールアップ遅延 (ms):", "롤업 지연 시간 (ms):");

            // Appearance Tab
            Add("Pref.Appear.Theme", "Theme Palette:", "主题风格:", "佈景主題風格:", "Paleta de temas:", "Thème :", "Тема оформления:", "Tema:", "Design-Palette:", "テーマ:", "테마:");
            Add("Pref.Appear.ThemeDark", "Fluent Dark (Win11 Default)", "Fluent 暗色 (Windows 11 默认)", "Fluent 深色 (Windows 11 預設)", "Fluent Oscuro", "Fluent Sombre", "Fluent Тёмная", "Fluent Escuro", "Fluent Dunkel", "Fluent ダーク", "Fluent 다크");
            Add("Pref.Appear.ThemeLight", "Fluent Light", "Fluent 浅色 (优雅米白)", "Fluent 淺色 (米白)", "Fluent Claro", "Fluent Clair", "Fluent Светлая", "Fluent Claro", "Fluent Hell", "Fluent ライト", "Fluent 라이트");
            Add("Pref.Appear.ThemeGlass", "Midnight Glass", "午夜玻璃 (半透明深邃)", "午夜玻璃 (半透明深邃)", "Cristal Medianoche", "Verre Minuit", "Полупрозрачное стекло", "Vidro Meia-noite", "Mitternachtsglas", "ミッドナイトガラス", "미드나잇 글래스");
            Add("Pref.Appear.ThemeRetro", "Classic Retro", "经典复古 (Classic)", "經典復古 (Classic)", "Clásico Retro", "Classique Rétro", "Классический ретро", "Clássico Retrô", "Klassisch Retro", "クラシックレトロ", "클래식 레트로");
            Add("Pref.Appear.DwmBlur", "Enable Win11 Mica / Acrylic blur effect", "启用 Win11 原生 Mica / 亚克力磨砂半透明特效", "啟用 Win11 原生 Mica / 壓克力毛玻璃特效", "Habilitar efecto Mica / Acrílico de Win11", "Activer l'effet Mica / Acrylique Win11", "Включить эффект размытия Mica / Acrylic Win11", "Ativar efeito Mica / Acrílico do Win11", "Win11 Mica / Acryl-Effekt aktivieren", "Win11 Mica / アクリル効果を有効化", "Win11 Mica / 아크릴 블러 효과 활성화");
            Add("Pref.Appear.UIScale", "UI Scale Ratio (50% - 200%):", "界面分辨率缩放比例 (50% ~ 200%):", "介面解析度縮放比例 (50% ~ 200%):", "Escala de resolución (50% - 200%):", "Échelle UI (50% - 200%) :", "Масштабирование UI (50% - 200%):", "Escala da UI (50% - 200%):", "Skalierungsverhältnis (50% - 200%):", "UI スケール倍率 (50% - 200%):", "UI 해상도 배율 (50% - 200%):");
            Add("Pref.Appear.FlatButtons", "Flat button cards", "平铺扁平按钮外观", "平鋪扁平按鈕外觀", "Botones planos", "Boutons plats", "Плоские кнопки", "Botões planos", "Flache Schaltflächen", "フラットボタンスタイル", "플랫 버튼 스타일");
            Add("Pref.Appear.ButtonSpacing", "Button spacing (px):", "按钮卡片间距 (像素):", "按鈕卡片間距 (像素):", "Espaciado de botones (px):", "Espacement des boutons (px) :", "Интервал кнопок (пикс):", "Espaçamento dos botões (px):", "Tastenabstand (px):", "ボタン間隔 (px):", "버튼 간격 (px):");
            Add("Pref.Appear.IconSize", "Icon display size (px):", "图标显示尺寸 (像素):", "圖示顯示尺寸 (像素):", "Tamaño de icono (px):", "Taille des icônes (px) :", "Размер значков (пикс):", "Tamanho do ícone (px):", "Symbolgröße (px):", "アイコンサイズ (px):", "아이콘 크기 (px):");

            // Groups Tab
            Add("Pref.Group.Count", "Number of groups (1 - 20):", "群组数量 (1 - 20):", "群組數量 (1 - 20):", "Número de grupos (1 - 20):", "Nombre de groupes (1 - 20) :", "Количество групп (1 - 20):", "Número de grupos (1 - 20):", "Anzahl der Gruppen (1 - 20):", "グループ数 (1 - 20):", "그룹 수 (1 - 20):");
            Add("Pref.Group.Rows", "Grid Rows:", "网格行数:", "網格列數:", "Filas de cuadrícula:", "Lignes de grille :", "Строк в сетке:", "Linhas da grade:", "Rasterzeilen:", "行数:", "행 수:");
            Add("Pref.Group.Cols", "Grid Columns:", "网格列数:", "網格行數:", "Columnas de cuadrícula:", "Colonnes de grille :", "Столбцов в сетке:", "Colunas da grade:", "Rasterspalten:", "列数:", "열 수:");
            Add("Pref.Group.NavLocation", "Group Navigation Location:", "群组导航位置:", "群組導覽位置:", "Ubicación de navegación:", "Position de navigation :", "Расположение вкладок групп:", "Localização de navegação:", "Navigationsposition:", "グループナビゲーション位置:", "그룹 탐색 위치:");
            Add("Pref.Group.NavTop", "Top", "顶部", "頂部", "Superior", "Haut", "Сверху", "Superior", "Oben", "上部", "상단");
            Add("Pref.Group.NavBottom", "Bottom", "底部", "底部", "Inferior", "Bas", "Снизу", "Inferior", "Unten", "下部", "하단");
            Add("Pref.Group.NavLeft", "Left", "左侧", "左側", "Izquierda", "Gauche", "Слева", "Esquerda", "Links", "左側", "좌측");
            Add("Pref.Group.NavRight", "Right", "右侧", "右側", "Derecha", "Droite", "Справа", "Direita", "Rechts", "右側", "우측");
            Add("Pref.Group.UseSpinner", "Use spinner arrows instead of tabs", "使用群组微调箭头替代选项卡", "使用微調箭頭替代群組標籤頁", "Usar flechas en lugar de pestañas", "Utiliser des flèches au lieu d'onglets", "Использовать стрелки вместо вкладок", "Usar setas em vez de abas", "Pfeile statt Registerkarten verwenden", "タブの代わりに矢印ボタンを使用", "탭 대신 화살표 버튼 사용");
            Add("Pref.Group.RenameBtn", "&Rename Current Group...", "重命名当前群组(&R)...", "重新命名目前群組(&R)...", "&Renombrar grupo actual...", "&Renommer le groupe...", "&Переименовать группу...", "&Renomear grupo atual...", "&Aktuelle Gruppe umbenennen...", "現在のグループ名を変更(&R)...", "현재 그룹 이름 변경(&R)...");
            Add("Pref.Group.RenameTitle", "Rename Group", "重命名群组", "重新命名群組", "Renombrar grupo", "Renommer le groupe", "Переименование группы", "Renomear grupo", "Gruppe umbenennen", "グループ名の変更", "그룹 이름 변경");
            Add("Pref.Group.RenamePrompt", "Enter new name for group:", "请输入群组的新名称:", "請輸入群組的新名稱:", "Ingrese nuevo nombre para el grupo:", "Entrez le nouveau nom :", "Введите новое имя группы:", "Digite o novo nome:", "Neuen Namen für die Gruppe eingeben:", "新しいグループ名を入力してください:", "새 그룹 이름을 입력하세요:");

            // Fonts Tab
            Add("Pref.Font.Captions", "Show button captions", "显示按钮表面文字", "顯示按鈕表面文字", "Mostrar títulos de botones", "Afficher les légendes des boutons", "Показывать надписи на кнопках", "Mostrar legendas dos botões", "Tastenbeschriftungen anzeigen", "ボタンテキストを表示", "버튼 캡션 표시");
            Add("Pref.Font.CaptionFont", "Button Caption Font:", "按钮名称字体:", "按鈕名稱字型:", "Fuente del título del botón:", "Police de légende :", "Шрифт надписей кнопок:", "Fonte da legenda do botão:", "Schriftart für Beschriftungen:", "ボタンフォント:", "버튼 글꼴:");
            Add("Pref.Font.GroupFont", "Group Tab Font:", "群组标签字体:", "群組標籤字型:", "Fuente de pestañas de grupos:", "Police des onglets :", "Шрифт вкладок групп:", "Fonte das abas:", "Schriftart für Gruppen:", "グループフォント:", "그룹 탭 글꼴:");
            Add("Pref.Font.StatusFont", "Status Bar Font:", "状态栏字体:", "狀態列字型:", "Fuente de barra de estado:", "Police de barre d'état :", "Шрифт строки состояния:", "Fonte da barra de status:", "Schriftart für Statusleiste:", "ステータスバーフォント:", "상태 표시줄 글꼴:");
            Add("Pref.Font.Size", "Size:", "字号:", "大小:", "Tamaño:", "Taille :", "Размер:", "Tamanho:", "Größe:", "サイズ:", "크기:");
            Add("Pref.Font.Bold", "Bold", "粗体", "粗體", "Negrita", "Gras", "Полужирный", "Negrito", "Fett", "太字", "굵게");
            Add("Pref.Font.Italic", "Italic", "斜体", "斜體", "Cursiva", "Italique", "Курсив", "Itálico", "Kursiv", "斜体", "기울임꼴");
            Add("Pref.Font.Underline", "Underline", "下划线", "底線", "Subrayado", "Souligné", "Подчёркнутый", "Sublinhado", "Unterstrichen", "下線", "밑줄");

            // Sounds Tab
            Add("Pref.Sound.Enable", "Enable sound effects", "启用操作音效反馈", "啟用操作音效反饋", "Activar efectos de sonido", "Activer les effets sonores", "Включить звуковые эффекты", "Ativar efeitos sonoros", "Soundeffekte aktivieren", "効果音を有効化", "사운드 효과 활성화");
            Add("Pref.Sound.TestBtn", "Test", "测试播放", "測試播放", "Probar", "Tester", "Тест", "Testar", "Testen", "テスト再生", "테스트 재생");
            Add("Pref.Sound.Event1", "1. Button Launch", "1. 启动按钮", "1. 啟動按鈕", "1. Iniciar botón", "1. Lancer le bouton", "1. Запуск кнопки", "1. Iniciar botão", "1. Schaltfläche starten", "1. ボタン起動", "1. 버튼 실행");
            Add("Pref.Sound.Event2", "2. Connect Network", "2. 连接网络", "2. 連線網路", "2. Conectar red", "2. Connexion réseau", "2. Подключение к сети", "2. Conectar rede", "2. Netzwerk verbinden", "2. ネットワーク接続", "2. 네트워크 연결");
            Add("Pref.Sound.Event3", "3. Disconnect Network", "3. 断开网络", "3. 中斷網路", "3. Desconectar red", "3. Déconnexion réseau", "3. Отключение от сети", "3. Desconectar rede", "3. Netzwerk trennen", "3. ネットワーク切断", "3. 네트워크 연결 끊기");
            Add("Pref.Sound.Event4", "4. Switch Group", "4. 切换群组", "4. 切換群組", "4. Cambiar de grupo", "4. Changer de groupe", "4. Переключение группы", "4. Trocar de grupo", "4. Gruppe wechseln", "4. グループ切り替え", "4. 그룹 전환");
            Add("Pref.Sound.Event5", "5. Drop Object", "5. 拖放对象", "5. 拖放物件", "5. Soltar objeto", "5. Déposer un objet", "5. Перетаскивание объекта", "5. Soltar objeto", "5. Objekt ablegen", "5. ドロップ", "5. 객체 드롭");
            Add("Pref.Sound.Event6", "6. Button Operation", "6. 按钮操作（复制/交换/排列）", "6. 按鈕操作（複製/交換/排列）", "6. Operación de botón (copiar/intercambiar/ordenar)", "6. Opération sur bouton (copier/échanger/organiser)", "6. Операция с кнопкой (копировать/обменять/упорядочить)", "6. Operação de botão (copiar/trocar/ordenar)", "6. Schaltflächenvorgang (Kopieren/Tauschen/Anordnen)", "6. ボタン操作（複製/交換/配置）", "6. 버튼 작업(복사/교체/정렬)");
            Add("Pref.Sound.TypeHeader", "Sound Type", "声音类型", "聲音類型", "Tipo de sonido", "Type de son", "Тип звука", "Tipo de som", "Soundtyp", "サウンドの種類", "사운드 유형");
            Add("Pref.Sound.TypeNone", "&None", "无(&N)", "無(&N)", "&Ninguno", "&Aucun", "&Нет", "&Nenhum", "&Keiner", "なし(&N)", "없음(&N)");
            Add("Pref.Sound.TypeDefault", "&Default (Built-in sound effects)", "默认(&D) (内置音效)", "預設(&D) (內建音效)", "&Predeterminado (Efectos integrados)", "&Par défaut (Sons intégrés)", "&По умолчанию (Встроенные звуки)", "&Padrão (Efeitos integrados)", "&Standard (Integrierte Effekte)", "デフォルト(&D) (内蔵効果音)", "기본값(&D) (내장 효과음)");
            Add("Pref.Sound.TypeCustom", "&Custom:", "其他(&C):", "其他(&C):", "&Personalizado:", "&Personnalisé :", "&Другой:", "&Personalizado:", "&Benutzerdefiniert:", "カスタム(&C):", "기타(&C):");
            Add("Pref.Sound.BtnTest", "&Test", "测试(&T)", "測試(&T)", "&Probar", "&Tester", "&Тест", "&Testar", "&Testen", "テスト(&T)", "테스트(&T)");
            Add("Pref.Sound.BtnBrowse", "&Browse...", "浏览...", "瀏覽...", "&Examinar...", "&Parcourir...", "&Обзор...", "&Procurar...", "&Durchsuchen...", "参照...", "찾아보기...");
            Add("Pref.Sound.SelectWavTitle", "Select Sound File (.wav)", "选择声音文件 (.wav)", "選擇聲音檔案 (.wav)", "Seleccionar archivo de sonido (.wav)", "Sélectionner un fichier son (.wav)", "Выберите звуковой файл (.wav)", "Selecionar arquivo de som (.wav)", "Audiodatei auswählen (.wav)", "サウンドファイルの選択 (.wav)", "사운드 파일 선택 (.wav)");
            Add("Pref.Sound.WavFilter", "Wave Sound Files (*.wav)|*.wav|All Files (*.*)|*.*", "波形声音文件 (*.wav)|*.wav|所有文件 (*.*)|*.*", "波形聲音檔案 (*.wav)|*.wav|所有檔案 (*.*)|*.*", "Archivos de sonido (*.wav)|*.wav|Todos los archivos (*.*)|*.*", "Fichiers audio (*.wav)|*.wav|Tous les fichiers (*.*)|*.*", "Звуковые файлы (*.wav)|*.wav|Все файлы (*.*)|*.*", "Arquivos de som (*.wav)|*.wav|Todos os arquivos (*.*)|*.*", "Audiodateien (*.wav)|*.wav|Alle Dateien (*.*)|*.*", "サウンドファイル (*.wav)|*.wav|すべてのファイル (*.*)|*.*", "사운드 파일 (*.wav)|*.wav|모든 파일 (*.*)|*.*");

            // Protection Tab
            Add("Pref.Prot.InhibitMove", "Inhibit moving window", "禁止移动窗口", "禁止移動視窗", "Inhibir movimiento de ventana", "Interdire le déplacement", "Запретить перемещение окна", "Impedir movimentação da janela", "Verschieben des Fensters sperren", "ウィンドウの移動を禁止", "창 이동 금지");
            Add("Pref.Prot.InhibitMin", "Inhibit minimize button (Auto-hide minimize button)", "禁用最小化按钮 (自动隐藏右上角最小化按钮)", "停用最小化按鈕 (自動隱藏右上角最小化按鈕)", "Inhibir botón minimizar (Ocultar automáticamente)", "Masquer bouton réduire", "Отключить кнопку сворачивания (Автоскрытие)", "Ocultar botão minimizar", "Minimieren-Schaltfläche sperren", "最小化ボタンを無効化 (自動非表示)", "최소화 버튼 비활성화 (자동 숨김)");
            Add("Pref.Prot.InhibitClose", "Inhibit close button (Auto-hide close button)", "禁用关闭按钮 (自动隐藏右上角关闭按钮)", "停用關閉按鈕 (自動隱藏右上角關閉按鈕)", "Inhibir botón cerrar (Ocultar automáticamente)", "Masquer bouton fermer", "Отключить кнопку закрытия (Автоскрытие)", "Ocultar botão fechar", "Schließen-Schaltfläche sperren", "閉じるボタンを無効化 (自動非表示)", "닫기 버튼 비활성화 (자동 숨김)");
            Add("Pref.Prot.InhibitGroup", "Inhibit group configuration", "禁止修改群组配置", "禁止修改群組設定", "Inhibir configuración de grupos", "Interdire la modification de groupes", "Запретить настройку групп", "Impedir configuração de grupos", "Gruppenkonfiguration sperren", "グループ設定の変更を禁止", "그룹 구성 변경 금지");
            Add("Pref.Prot.InhibitBtn", "Inhibit button properties", "禁止修改按钮属性", "禁止修改按鈕屬性", "Inhibir propiedades de botones", "Interdire la modification de boutons", "Запретить изменение кнопок", "Impedir alteração de botões", "Schaltflächen-Eigenschaften sperren", "ボタンプロパティの変更を禁止", "버튼 속성 변경 금지");
            Add("Pref.Prot.InhibitPref", "Inhibit preferences", "禁止进入参数设置", "禁止進入偏好設定", "Inhibir acceso a preferencias", "Interdire l'accès aux préférences", "Запретить вход в параметры", "Impedir acesso a preferências", "Zugriff auf Einstellungen sperren", "環境設定へのアクセスを禁止", "환경 설정 진입 금지");
            Add("Pref.Prot.Note", "Note: All protection settings allow temporary management by holding Ctrl.", "注：以上保护选项均支持按住 Ctrl 键临时提权管理。", "註：以上保護選項均支援按住 Ctrl 鍵臨時提權管理。", "Nota: Mantenga Ctrl presionado para omitir temporalmente la protección.", "Remarque : Maintenez Ctrl pour contourner temporairement la protection.", "Примечание: Удерживайте Ctrl для временного доступа к управлению.", "Nota: Segure Ctrl para acesso temporário.", "Hinweis: Halten Sie Strg gedrückt für temporäre Freigabe.", "注：Ctrlキーを押しながら操作することで一時的に保護を解除できます。", "참고: Ctrl 키를 누른 상태에서 임시로 권한을 우회할 수 있습니다.");

            // Language & Maintenance Tab
            Add("Pref.Lang.Title", "Interface Language:", "界面语言 (Language):", "介面語言 (Language):", "Idioma de la interfaz:", "Langue de l'interface :", "Язык интерфейса:", "Idioma da interface:", "Sprache der Benutzeroberfläche:", "表示言語:", "인터페이스 언어:");
            Add("Pref.Lang.Auto", "Auto (Follow Windows System)", "自动匹配 (跟随 Windows 操作系统环境)", "自動比對 (跟隨 Windows 作業系統環境)", "Automático (Sistema)", "Automatique (Système)", "Авто (Язык системы Windows)", "Automático (Sistema)", "Automatisch (System)", "自動 (Windows システム準拠)", "자동 (Windows 시스템 기본값)");
            Add("Pref.Lang.Note", "Language change takes effect dynamically without restarting.", "语言切换将即时动态生效，无需重启程序。", "語言切換將即時動態生效，無需重新啟動程式。", "El cambio de idioma se aplica dinámicamente sin reiniciar.", "Le changement de langue prend effet sans redémarrage.", "Смена языка применяется немедленно без перезапуска.", "A alteração do idioma tem efeito imediato sem reiniciar.", "Sprachänderung wird sofort ohne Neustart wirksam.", "言語の変更は再起動なしで即座に反映されます。", "언어 변경은 재시작 없이 즉시 동적으로 적용됩니다.");
            Add("Pref.Maint.BackupBtn", "Backup & Export(&U)...", "备份导出(&U)...", "備份匯出(&U)...", "&Exportar copia de seguridad...", "&Sauvegarder et exporter...", "&Резервное копирование...", "&Fazer backup...", "&Sichern & Exportieren...", "設定のバックアップ(&U)...", "백업 내보내기(&U)...");
            Add("Pref.Maint.RestoreBtn", "Import Backup...", "导入备份...", "匯入備份...", "Importar copia...", "Importer...", "Импорт копии...", "Importar backup...", "Sicherung importieren...", "バックアップを復元...", "백업 가져오기...");
            Add("Pref.Maint.DefBackupDir", "Default Backup Directory:", "默认备份文件夹:", "預設備份資料夾:", "Directorio de copia predeterminado:", "Dossier de sauvegarde par défaut :", "Папка резервных копий по умолчанию:", "Pasta padrão de backup:", "Standard-Sicherungsordner:", "デフォルトのバックアップ先:", "기본 백업 폴더:");
            // Common Dialog Buttons & Actions
            Add("Common.OK", "OK", "确定", "確定", "Aceptar", "OK", "ОК", "OK", "OK", "OK", "확인");
            Add("Common.Apply", "&Apply", "应用(&A)", "套用(&A)", "&Aplicar", "&Appliquer", "&Применить", "&Aplicar", "&Übernehmen", "適用(&A)", "적용(&A)");
            Add("Common.Cancel", "Cancel", "取消", "取消", "Cancelar", "Annuler", "Отмена", "Cancelar", "Abbrechen", "キャンセル", "취소");
            Add("Common.Browse", "&Browse...", "浏览...", "瀏覽...", "&Examinar...", "&Parcourir...", "&Обзор...", "&Procurar...", "&Durchsuchen...", "参照...", "찾아보기...");
            Add("Common.Clear", "&Clear", "清除(&C)", "清除(&C)", "&Borrar", "&Effacer", "&Очистить", "&Limpar", "&Löschen", "クリア(&C)", "지우기(&C)");
            Add("Common.None", "None", "无", "無", "Ninguno", "Aucun", "Нет", "Nenhum", "Keine", "なし", "없음");

            // Section Headers
            Add("Pref.Section.GeneralOptions", "General Options", "常规选项", "一般選項", "Opciones generales", "Options générales", "Общие параметры", "Opções gerais", "Allgemeine Optionen", "全般オプション", "일반 옵션");
            Add("Pref.Section.HotKey", "QuickLaunch Hotkey(&K)", "QuickLaunch 快捷键(&K)", "QuickLaunch 快速鍵(&K)", "Tecla de acceso rápido(&K)", "Raccourci QuickLaunch(&K)", "Горячая клавиша QuickLaunch(&K)", "Atalho do QuickLaunch(&K)", "QuickLaunch-Hotkey(&K)", "QuickLaunch ホットキー(&K)", "QuickLaunch 단축키(&K)");
            Add("Pref.Section.Startup", "Startup Options", "启动选项", "啟動選項", "Opciones de inicio", "Options de démarrage", "Параметры автозапуска", "Opções de inicialização", "Startoptionen", "起動オプション", "시작 옵션");
            Add("Pref.Section.TitleBar", "Title Bar(&T)", "标题栏(&T)", "標題列(&T)", "Barra de título(&T)", "Barre de titre(&T)", "Строка заголовка(&T)", "Barra de título(&T)", "Titelleiste(&T)", "タイトルバー(&T)", "제목 표시줄(&T)");
            Add("Pref.Section.ButtonDesc", "Button Descriptions", "按钮描述", "按鈕描述", "Descripciones de botones", "Descriptions des boutons", "Описания кнопок", "Descrições dos botões", "Tastenbeschreibungen", "ボタン説明", "버튼 설명");
            Add("Pref.Section.AutoMin", "Auto Minimize or Roll-up(&A)", "自动最小化或上卷(&A)", "自動最小化或上捲(&A)", "Minimizar o enrollar auto(&A)", "Réduction ou masquage auto(&A)", "Авто-сворачивание(&A)", "Minimizar ou enrolar auto(&A)", "Automatisches Minimieren/Einrollen(&A)", "自動最小化またはロールアップ(&A)", "자동 최소화 또는 롤업(&A)");
            Add("Pref.Section.Theme", "Color Theme", "界面配色主题", "介面配色主題", "Tema de color", "Thème de couleur", "Цветовая тема", "Tema de cores", "Farbdesign", "カラーテーマ", "색상 테마");
            Add("Pref.Section.Clock", "Status Bar Clock(&S)", "状态栏时钟(&S)", "狀態列時鐘(&S)", "Reloj de barra de estado(&S)", "Horloge de barre d'état(&S)", "Часы строки состояния(&S)", "Relógio da barra de status(&S)", "Statusleistenuhr(&S)", "ステータスバー時計(&S)", "상태 표시줄 시계(&S)");
            Add("Pref.Section.OtherScale", "Other & UI Scaling", "其他与分辨率缩放比例", "其他與解析度縮放比例", "Otros y escala de UI", "Autres & Échelle UI", "Другое и масштаб UI", "Outros e escala da UI", "Sonstiges & UI-Skalierung", "その他・UIスケーリング", "기타 및 UI 배율");
            Add("Pref.Section.Layout", "Layout (Rows / Columns / Groups)", "布局 (行 / 列 / 群组)", "版面配置 (列 / 欄 / 群組)", "Diseño (Filas / Columnas / Grupos)", "Disposition (Lignes / Colonnes / Groupes)", "Макет (Строки / Колонки / Группы)", "Layout (Linhas / Colunas / Grupos)", "Layout (Zeilen / Spalten / Gruppen)", "レイアウト (行 / 列 / グループ)", "레이아웃 (행 / 열 / 그룹)");
            Add("Pref.Section.GroupNav", "Group Navigation", "群组导航", "群組導覽", "Navegación de grupos", "Navigation des groupes", "Навигация по группам", "Navegação de grupos", "Gruppennavigation", "グループナビゲーション", "그룹 탐색");
            Add("Pref.Section.GroupDesc", "Group Descriptions(&D)", "群组描述(&D)", "群組描述(&D)", "Descripciones de grupos(&D)", "Descriptions des groupes(&D)", "Описания групп(&D)", "Descrições dos grupos(&D)", "Gruppenbeschreibungen(&D)", "グループ説明(&D)", "그룹 설명(&D)");

            // General Options Checkboxes
            Add("Pref.General.ResolveLnk", "Resolve .lnk shortcut targets on drop(&V)", "分析拖拽快捷方式(&V)", "解析拖曳捷徑目標(&V)", "Resolver accesos directos al soltar(&V)", "Résoudre les raccourcis au dépôt(&V)", "Разрешать ярлыки при перетаскивании(&V)", "Resolver atalhos ao soltar(&V)", "Verknüpfungsziele beim Ablegen auflösen(&V)", "ショートカットを解析(&V)", "드롭 시 바로 가기 대상 확인(&V)");
            Add("Pref.General.IgnoreBlank", "Ignore clicks on blank buttons(&O)", "忽略点击空白按钮(&O)", "忽略點擊空白按鈕(&O)", "Ignorar clics en botones vacíos(&O)", "Ignorer les clics sur les boutons vides(&O)", "Игнорировать клики по пустым кнопкам(&O)", "Ignorar cliques em botões vazios(&O)", "Klicks auf leere Tasten ignorieren(&O)", "空白ボタンのクリックを無視(&O)", "빈 버튼 클릭 무시(&O)");
            Add("Pref.General.HotKeyCenterMouse", "Show at mouse cursor position(&P)", "显示在鼠标位置(&P)", "顯示於滑鼠位置(&P)", "Mostrar en la posición del ratón(&P)", "Afficher à la position de la souris(&P)", "Показывать в позиции курсора(&P)", "Mostrar na posição do mouse(&P)", "An Mauszeigerposition anzeigen(&P)", "マウスカーソル位置に表示(&P)", "마우스 커서 위치에 표시(&P)");
            Add("Pref.General.RunAtStartup", "Run QuickLaunch at Windows startup(&R)", "启动时运行 QuickLaunch(&R)", "啟動時執行 QuickLaunch(&R)", "Ejecutar al iniciar Windows(&R)", "Lancer au démarrage de Windows(&R)", "Запускать при старте Windows(&R)", "Executar ao iniciar o Windows(&R)", "Beim Windows-Start ausführen(&R)", "Windows 起動時に実行(&R)", "Windows 시작 시 실행(&R)");
            Add("Pref.General.ProcessStartup", "Process startup buttons automatically(&C)", "处理启动按钮(&C)", "處理啟動按鈕(&C)", "Procesar botones de inicio(&C)", "Traiter les boutons de démarrage(&C)", "Обрабатывать кнопки автозапуска(&C)", "Processar botões de inicialização(&C)", "Startschaltflächen verarbeiten(&C)", "スタートボタンを処理(&C)", "시작 버튼 자동 처리(&C)");

            // Maintenance & Backup Items
            Add("Pref.Maint.RebuildIcons", "Rebuild Icons(&B)", "重建图标(&B)", "重建圖示(&B)", "Reconstruir iconos(&B)", "Reconstruire les icônes(&B)", "Перестроить значки(&B)", "Reconstruir ícones(&B)", "Symbole neu aufbauen(&B)", "アイコン再構築(&B)", "아이콘 다시 만들기(&B)");
            Add("Pref.Maint.RebuildDone", "All button icons have been rebuilt!", "已重新建立所有按钮图标！", "已重新建立所有按鈕圖示！", "¡Todos los iconos han sido reconstruidos!", "Toutes les icônes ont été reconstruites !", "Все значки кнопок успешно перестроены!", "Todos os ícones foram reconstruídos!", "Alle Schaltflächensymbole wurden neu aufgebaut!", "すべてのボタンアイコンが再構築されました！", "모든 버튼 아이콘이 다시 작성되었습니다!");
            Add("Pref.Maint.RebuildTitle", "Rebuild Icons", "重建图标", "重建圖示", "Reconstruir iconos", "Reconstruire les icônes", "Перестроить значки", "Reconstruir ícones", "Symbole neu aufbauen", "アイコン再構築", "아이콘 다시 구성");
            Add("Pref.Maint.RebuildSummary", "Rebuilt {0} button icon(s): {1} valid, {2} invalid (marked with a red X).\n\nInvalid icons usually mean the target file or folder was moved or deleted. Hover an invalid button to see its path in the status bar; right-click it and choose Properties to set a new icon or command.", "已重建 {0} 个按钮图标：有效 {1} 个，失效 {2} 个（已用红叉无效图标标记）。\n\n失效通常表示目标文件或文件夹已被移动或删除；将鼠标悬停在失效按钮上可在状态栏查看其路径，右键选择“属性”可重新设置图标或命令。", "已重建 {0} 個按鈕圖示：有效 {1} 個，失效 {2} 個（已用紅叉無效圖示標記）。\n\n失效通常表示目標檔案或資料夾已被移動或刪除；將滑鼠懸停在失效按鈕上可在狀態列查看其路徑，右鍵選擇「屬性」可重新設定圖示或命令。", "Se reconstruyeron {0} icono(s): {1} válidos, {2} no válidos (marcados con una X roja).\n\nUn icono no válido suele indicar que el archivo o carpeta de destino se movió o eliminó. Pase el ratón sobre el botón no válido para ver su ruta en la barra de estado; haga clic derecho y elija Propiedades para asignar otro icono o comando.", "{0} icône(s) reconstruite(s) : {1} valide(s), {2} non valide(s) (marqué(s) d'une croix rouge).\n\nUn icône non valide signifie généralement que le fichier ou dossier cible a été déplacé ou supprimé. Survolez le bouton pour voir son chemin dans la barre d'état ; faites un clic droit puis Propriétés pour définir un autre icône ou commande.", "Перестроено значков: {0} (действительных: {1}, недействительных: {2}, отмечены красным крестом).\n\nНедействительный значок обычно означает, что целевой файл или папка перемещены либо удалены. Наведите курсор на кнопку, чтобы увидеть путь в строке состояния; щёлкните правой кнопкой и выберите «Свойства», чтобы задать другой значок или команду.", "Foram reconstruídos {0} ícone(s): {1} válido(s), {2} inválido(s) (marcados com um X vermelho).\n\nUm ícone inválido geralmente indica que o arquivo ou pasta de destino foi movido ou excluído. Passe o mouse sobre o botão inválido para ver o caminho na barra de status; clique com o botão direito e escolha Propriedades para definir outro ícone ou comando.", "{0} Symbol(e) neu aufgebaut: {1} gültig, {2} ungültig (mit rotem X markiert).\n\nUngültige Symbole bedeuten meist, dass die Zieldatei oder der Ordner verschoben bzw. gelöscht wurde. Fahren Sie mit der Maus über die Schaltfläche, um den Pfad in der Statusleiste zu sehen; Rechtsklick und Eigenschaften wählt ein neues Symbol oder einen neuen Befehl.", "{0} 個のボタンアイコンを再構築しました：有効 {1} 個、無効 {2} 個（赤い×の無効アイコンで表示）。\n\n無効は通常、対象のファイルまたはフォルダーが移動・削除されたことを示します。無効なボタンにマウスを合わせるとステータスバーにパスが表示されます。右クリックして「プロパティ」からアイコンやコマンドを再設定できます。", "{0}개 버튼 아이콘을 다시 만들었습니다: 유효 {1}개, 무효 {2}개(빨간 X 무효 아이콘으로 표시).\n\n무효는 보통 대상 파일이나 폴더가 이동되었거나 삭제되었음을 뜻합니다. 무효 버튼 위에 마우스를 올리면 상태 표시줄에 경로가 표시되며, 마우스 오른쪽 버튼을 눌러 [속성]에서 아이콘이나 명령을 다시 설정할 수 있습니다.");
            Add("BtnProp.IconInvalid", "Invalid icon: the configured icon/command path was not found (red X icon shown).", "图标无效：未找到配置的图标/命令路径（显示红叉无效图标）。", "圖示無效：找不到設定的圖示/命令路徑（顯示紅叉無效圖示）。", "Icono no válido: no se encontró la ruta del icono/comando configurada (se muestra un icono con X roja).", "Icône non valide : le chemin d'icône/commande configuré est introuvable (icône croix rouge affichée).", "Недействительный значок: настроенный путь к значку или команде не найден (показан красный крест).", "Ícone inválido: o caminho do ícone/comando configurado não foi encontrado (exibido ícone com X vermelho).", "Ungültiges Symbol: Der konfigurierte Symbol-/Befehlspfad wurde nicht gefunden (rotes X wird angezeigt).", "アイコンが無効です：設定されたアイコン／コマンドのパスが見つかりません（赤い×のアイコンを表示）。", "아이콘이 무효합니다: 설정된 아이콘/명령 경로를 찾을 수 없습니다(빨간 X 아이콘 표시).");
            Add("BtnProp.IconInvalidShort", "Icon not found", "图标失效", "圖示失效", "Icono no encontrado", "Icône introuvable", "Значок не найден", "Ícone não encontrado", "Symbol nicht gefunden", "アイコンが見つかりません", "아이콘을 찾을 수 없음");
            Add("Pref.Maint.ImportTitle", "Import QuickLaunch .reg Backup File", "导入 QuickLaunch .reg 备份文件", "匯入 QuickLaunch .reg 備份檔案", "Importar archivo de copia de seguridad (.reg)", "Importer une sauvegarde (.reg)", "Импорт файла резервной копии (.reg)", "Importar arquivo de backup (.reg)", "QuickLaunch .reg Sicherungsdatei importieren", "QuickLaunch .reg バックアップのインポート", "QuickLaunch .reg 백업 파일 가져오기");
            Add("Pref.Maint.ImportSuccess", "Settings successfully imported: {0}", "已成功导入配置：{0}", "已成功匯入設定：{0}", "Configuración importada con éxito: {0}", "Paramètres importés avec succès : {0}", "Настройки успешно импортированы: {0}", "Configurações importadas com sucesso: {0}", "Einstellungen erfolgreich importiert: {0}", "設定が正常にインポートされました: {0}", "설정을 성공적으로 가져왔습니다: {0}");

            // TitleBar Dropdown
            Add("Pref.TitleBar.OptNormal", "Standard Window", "常规窗口", "一般視窗", "Ventana normal", "Fenêtre normale", "Обычное окно", "Janela normal", "Normales Fenster", "標準ウィンドウ", "일반 창");
            Add("Pref.TitleBar.OptMin", "Minimized", "最小化", "最小化", "Minimizado", "Réduite", "Свёрнуто", "Minimizado", "Minimiert", "最小化", "최소화");
            Add("Pref.TitleBar.OptNone", "None", "无", "無", "Ninguno", "Aucun", "Нет", "Nenhum", "Keine", "なし", "없음");

            // Button Descriptions Checkboxes
            Add("Pref.Desc.Tooltips", "Show on hover(&P)", "悬停显示(&P)", "懸停顯示(&P)", "Mostrar al pasar el ratón(&P)", "Afficher au survol(&P)", "При наведении курсора(&P)", "Mostrar ao passar o mouse(&P)", "Beim Zeigen anzeigen(&P)", "ホバー時に表示(&P)", "마우스 오버 시 표시(&P)");
            Add("Pref.Desc.StatusBar", "Show in status bar(&B)", "状态栏显示(&B)", "狀態列顯示(&B)", "Mostrar en barra de estado(&B)", "Afficher dans la barre d'état(&B)", "В строке состояния(&B)", "Mostrar na barra de status(&B)", "In Statusleiste anzeigen(&B)", "ステータスバーに表示(&B)", "상태 표시줄에 표시(&B)");
            Add("Pref.Desc.Captions", "Show on button surface(&U)", "按钮表面显示(&U)", "按鈕表面顯示(&U)", "Mostrar en superficie(&U)", "Afficher sur le bouton(&U)", "На поверхности кнопки(&U)", "Mostrar no botão(&U)", "Auf Tastenfläche anzeigen(&U)", "ボタン表面に表示(&U)", "버튼 표면에 표시(&U)");

            // AutoMin Dropdown
            Add("Pref.AutoMin.None", "None", "无", "無", "Ninguno", "Aucun", "Нет", "Nenhum", "Keine", "なし", "없음");
            Add("Pref.AutoMin.AfterLaunch", "Minimize after launch", "启动后最小化", "啟動後最小化", "Minimizar tras iniciar", "Réduire après le lancement", "Сворачивать после запуска", "Minimizar após iniciar", "Nach Start minimieren", "起動後に最小化", "실행 후 최소화");
            Add("Pref.AutoMin.InactiveMin", "Minimize when inactive", "不活动时最小化", "非現用時最小化", "Minimizar al estar inactivo", "Réduire si inactif", "Сворачивать при неактивности", "Minimizar quando inativo", "Bei Inaktivität minimieren", "非アクティブ時に最小化", "비활성 시 최소화");
            Add("Pref.AutoMin.InactiveRoll", "Roll-up when inactive", "不活动时上卷", "非現用時上捲", "Enrollar al estar inactivo", "Masquer si inactif", "Сворачивать в полосу при неактивности", "Enrolar quando inativo", "Bei Inaktivität einrollen", "非アクティブ時にロールアップ", "비활성 시 롤업");

            // Theme Dropdown Options
            Add("Pref.Theme.Dark", "Fluent Dark (Win11 Default)", "Win11 深色云母 (FluentDark)", "Win11 深色雲母 (FluentDark)", "Win11 Mica Oscuro", "Win11 Mica Sombre", "Тёмная Mica Win11", "Win11 Mica Escuro", "Win11 Dunkles Mica", "Win11 ダークマイカ (FluentDark)", "Win11 다크 마이카 (FluentDark)");
            Add("Pref.Theme.Light", "Fluent Light (Win11 Acrylic)", "Win11 浅色亚克力 (FluentLight)", "Win11 淺色壓克力 (FluentLight)", "Win11 Acrílico Claro", "Win11 Acrylique Clair", "Светлый акрил Win11", "Win11 Acrílico Claro", "Win11 Helles Acryl", "Win11 ライトアクリル (FluentLight)", "Win11 라이트 아크릴 (FluentLight)");
            Add("Pref.Theme.Glass", "Midnight Glass", "极夜蓝毛玻璃 (MidnightGlass)", "極夜藍毛玻璃 (MidnightGlass)", "Cristal Medianoche", "Verre Minuit", "Полупрозрачное стекло", "Vidro Meia-noite", "Mitternachtsglas", "ミッドナイトガラス (MidnightGlass)", "미드나잇 글래스 (MidnightGlass)");
            Add("Pref.Theme.Retro", "Classic Retro (Gray)", "经典复古浅灰 (ClassicRetro)", "經典復古淺灰 (ClassicRetro)", "Clásico Retro", "Classique Rétro", "Классический ретро", "Clássico Retrô", "Klassisch Retro", "クラシックレトロ (ClassicRetro)", "클래식 레트로 (ClassicRetro)");

            // Clock Dropdown & Checkboxes
            Add("Pref.Clock.Time", "Time", "时间", "時間", "Hora", "Heure", "Время", "Hora", "Uhrzeit", "時刻", "시간");
            Add("Pref.Clock.Date", "Date", "日期", "日期", "Fecha", "Date", "Дата", "Data", "Datum", "日付", "날짜");
            Add("Pref.Clock.TimeAndDate", "Time & Date", "时间与日期", "時間與日期", "Hora y fecha", "Heure et date", "Время и дата", "Hora e data", "Uhrzeit & Datum", "時刻と日付", "시간 및 날짜");
            Add("Pref.Clock.None", "None", "无", "無", "Ninguno", "Aucun", "Нет", "Nenhum", "Keine", "なし", "없음");
            Add("Pref.Clock.Seconds", "Show seconds(&L)", "显示秒钟(&L)", "顯示秒數(&L)", "Mostrar segundos(&L)", "Afficher les secondes(&L)", "Показывать секунды(&L)", "Mostrar segundos(&L)", "Sekunden anzeigen(&L)", "秒を表示(&L)", "초 표시(&L)");
            Add("Pref.Clock.LongDate", "Show long date format(&N)", "显示完整日期(&N)", "顯示完整日期(&N)", "Mostrar fecha larga(&N)", "Afficher la date complète(&N)", "Полный формат даты(&N)", "Formato de data longa(&N)", "Langes Datumsformat(&N)", "日付を表示(&N)", "자세한 날짜 표시(&N)");

            // Other & UI Scaling
            Add("Pref.Other.Opacity", "Opacity(&V):", "不透明度(&V):", "不透明度(&V):", "Opacidad(&V):", "Opacité(&V) :", "Непрозрачность(&V):", "Opacidade(&V):", "Deckkraft(&V):", "不透明度(&V):", "불투명도(&V):");
            Add("Pref.Other.UIScale", "UI Scale Ratio:", "界面缩放比例:", "介面縮放比例:", "Escala de interfaz:", "Échelle UI :", "Масштаб UI:", "Escala da UI:", "UI-Skalierung:", "表示倍率:", "UI 배율:");
            Add("Pref.Other.Monitor", "Preferred Monitor(&M):", "首选显示器(&M):", "首選顯示器(&M):", "Monitor preferido(&M):", "Écran préféré(&M) :", "Основной монитор(&M):", "Monitor preferido(&M):", "Bevorzugter Monitor(&M):", "優先ディスプレイ(&M):", "기본 모니터(&M):");
            Add("Pref.Other.MonitorItem", "Monitor {0} ({1}x{2})", "显示器 {0} ({1}x{2})", "顯示器 {0} ({1}x{2})", "Monitor {0} ({1}x{2})", "Écran {0} ({1}x{2})", "Монитор {0} ({1}x{2})", "Monitor {0} ({1}x{2})", "Monitor {0} ({1}x{2})", "ディスプレイ {0} ({1}x{2})", "모니터 {0} ({1}x{2})");

            // Buttons & Groups Tab Items
            Add("Pref.Layout.Rows", "Rows(&R):", "行(&R):", "列(&R):", "Filas(&R):", "Lignes(&R) :", "Строк(&R):", "Linhas(&R):", "Zeilen(&R):", "行(&R):", "행(&R):");
            Add("Pref.Layout.Cols", "Columns(&C):", "列(&C):", "欄(&C):", "Columnas(&C):", "Colonnes(&C) :", "Колонок(&C):", "Colunas(&C):", "Spalten(&C):", "列(&C):", "열(&C):");
            Add("Pref.Layout.Groups", "Groups(&G):", "群组(&G):", "群組(&G):", "Grupos(&G):", "Groupes(&G) :", "Групп(&G):", "Grupos(&G):", "Gruppen(&G):", "グループ(&G):", "그룹(&G):");
            Add("Pref.Layout.IconSize", "Icon Size(&I):", "图标大小(&I):", "圖示大小(&I):", "Tamaño de icono(&I):", "Taille d'icône(&I) :", "Размер значка(&I):", "Tamanho do ícone(&I):", "Symbolgröße(&I):", "アイコンサイズ(&I):", "아이콘 크기(&I):");
            Add("Pref.Layout.Spacing", "Spacing(&S):", "间距(&S):", "間距(&S):", "Espaciado(&S):", "Espacement(&S) :", "Интервал(&S):", "Espaçamento(&S):", "Abstand(&S):", "間隔(&S):", "간격(&S):");
            Add("Pref.Layout.FlatButtons", "Flat buttons(&F)", "扁平按钮(&F)", "扁平按鈕(&F)", "Botones planos(&F)", "Boutons plats(&F)", "Плоские кнопки(&F)", "Botões planos(&F)", "Flache Tasten(&F)", "フラットボタン(&F)", "플랫 버튼(&F)");

            // Group Navigation Tab Items
            Add("Pref.Nav.UseTabs", "Use group index tabs", "使用群组标签页", "使用群組標籤頁", "Usar pestañas de grupos", "Utiliser des onglets", "Использовать вкладки групп", "Usar abas de grupos", "Gruppen-Registerkarten verwenden", "グループタブを使用", "그룹 탭 사용");
            Add("Pref.Nav.UseSpinner", "Use spinner arrows", "使用微调移动箭头", "使用微調移動箭頭", "Usar flechas de ajuste", "Utiliser des flèches", "Использовать стрелки прокрутки", "Usar setas de rotação", "Feineinstellungs-Pfeile verwenden", "微調整矢印を使用", "미세 조정 화살표 사용");
            Add("Pref.Nav.TabStyle", "Tab Style(&N):", "标签外观(&N):", "標籤外觀(&N):", "Estilo de pestañas(&N):", "Style d'onglet(&N) :", "Стиль вкладок(&N):", "Estilo da aba(&N):", "Tab-Design(&N):", "タブの外観(&N):", "탭 스타일(&N):");
            Add("Pref.Nav.StyleStandard", "Standard", "常规标准", "標準樣式", "Estándar", "Standard", "Стандартный", "Padrão", "Standard", "標準", "표준");
            Add("Pref.Nav.StyleButtons", "Buttons", "按钮样式", "按鈕樣式", "Botones", "Boutons", "Кнопки", "Botões", "Schaltflächen", "ボタン", "버튼");
            Add("Pref.Nav.StyleFlat", "Flat Buttons", "扁平按钮", "扁平按鈕", "Botones planos", "Boutons plats", "Плоские кнопки", "Botões planos", "Flache Tasten", "フラットボタン", "플랫 버튼");
            Add("Pref.Nav.Location", "Location(&L):", "位置(&L):", "位置(&L):", "Ubicación(&L):", "Position(&L) :", "Положение(&L):", "Localização(&L):", "Position(&L):", "配置(&L):", "위치(&L):");
            Add("Pref.Nav.LocTop", "Top", "顶部", "頂部", "Superior", "Haut", "Сверху", "Superior", "Oben", "上部", "상단");
            Add("Pref.Nav.LocBottom", "Bottom", "底部", "底部", "Inferior", "Bas", "Снизу", "Inferior", "Unten", "下部", "하단");
            Add("Pref.Nav.LocLeft", "Left", "左侧", "左側", "Izquierda", "Gauche", "Слева", "Esquerda", "Links", "左側", "좌측");
            Add("Pref.Nav.LocRight", "Right", "右侧", "右側", "Derecha", "Droite", "Справа", "Direita", "Rechts", "右側", "우측");

            // Group Description Items
            Add("Pref.Group.ItemFormat", "Group {0:D2}:  {1}", "群组 {0:D2}:  {1}", "群組 {0:D2}:  {1}", "Grupo {0:D2}:  {1}", "Groupe {0:D2} :  {1}", "Группа {0:D2}:  {1}", "Grupo {0:D2}:  {1}", "Gruppe {0:D2}:  {1}", "グループ {0:D2}:  {1}", "그룹 {0:D2}:  {1}");
            Add("Pref.Group.BtnRename", "Edit Name...", "修改名称...", "修改名稱...", "Cambiar nombre...", "Modifier le nom...", "Изменить имя...", "Renomear...", "Name bearbeiten...", "名前の変更...", "이름 수정...");
            Add("Pref.Group.BtnUp", "▲ Move Up", "▲ 群组上移", "▲ 群組上移", "▲ Mover arriba", "▲ Monter", "▲ Вверх", "▲ Mover p/ cima", "▲ Nach oben", "▲ 上へ移動", "▲ 위로 이동");
            Add("Pref.Group.BtnDown", "▼ Move Down", "▼ 群组下移", "▼ 群組下移", "▼ Mover abajo", "▼ Descendre", "▼ Вниз", "▼ Mover p/ baixo", "▼ Nach unten", "▼ 下へ移動", "▼ 아래로 이동");
            Add("Pref.Group.ResizeWarning", "You decreased rows, columns or groups. {0} configured buttons will be removed. Continue?", "你减少了行、列或群组的数目，调整后将有 {0} 个已配置的按钮超出容量被删除。\n你确定要继续吗？", "您減少了列、欄或群組的數量，調整後將有 {0} 個已設定的按鈕超出容量被刪除。\n您確定要繼續嗎？", "Ha reducido filas, columnas o grupos. Se eliminarán {0} botones configurados. ¿Continuar?", "Vous avez réduit les lignes, colonnes ou groupes. {0} boutons configurés seront supprimés. Continuer ?", "Уменьшено количество строк, колонок или групп. {0} настроенных кнопок будут удалены. Продолжить?", "Você reduziu linhas, colunas ou grupos. {0} botões configurados serão removidos. Continuar?", "Sie haben Zeilen, Spalten oder Gruppen verringert. {0} Tasten werden entfernt. Fortfahren?", "行・列・グループ数を減らしました。調整後 {0} 個の設定済みボタンが削除されます。\n続行しますか？", "행, 열 또는 그룹 수를 줄였습니다. 구성된 버튼 {0}개가 삭제됩니다. 계속하시겠습니까?");
            Add("Pref.Group.ResizeTitle", "Confirm Layout Change - QuickLaunch", "确认修改布局 - QuickLaunch", "確認修改版面配置 - QuickLaunch", "Confirmar cambio de diseño - QuickLaunch", "Confirmer la disposition - QuickLaunch", "Подтверждение изменения макета - QuickLaunch", "Confirmar alteração de layout - QuickLaunch", "Layoutänderung bestätigen - QuickLaunch", "レイアウト変更の確認 - QuickLaunch", "레이아웃 변경 확인 - QuickLaunch");

            // Fonts Tab Items
            Add("Pref.Font.SelectHeader", "Select font item to modify (Double-click or click 'Change'):", "选择要修改字体的项目 (双击或点“更改”):", "選擇要修改字型的項目 (按兩下或點選「變更」):", "Seleccione el elemento para cambiar fuente:", "Sélectionner l'élément à modifier :", "Выберите элемент для изменения шрифта:", "Selecione o item para modificar a fonte:", "Element zum Ändern der Schriftart auswählen:", "フォントを変更する項目を選択 (ダブルクリックまたは「変更」):", "글꼴을 수정할 항목 선택 (더블 클릭 또는 '변경'):");
            Add("Pref.Font.TargetStatus", "  • Status Bar", "  • 状态栏", "  • 狀態列", "  • Barra de estado", "  • Barre d'état", "  • Строка состояния", "  • Barra de status", "  • Statusleiste", "  • ステータスバー", "  • 상태 표시줄");
            Add("Pref.Font.TargetCaption", "  • Button Captions", "  • 按钮标题", "  • 按鈕標題", "  • Títulos de botones", "  • Légendes des boutons", "  • Надписи на кнопках", "  • Legendas dos botões", "  • Tastenbeschriftungen", "  • ボタンテキスト", "  • 버튼 캡션");
            Add("Pref.Font.TargetGroup", "  • Group Tabs", "  • 群组标签", "  • 群組標籤", "  • Pestañas de grupos", "  • Onglets de groupes", "  • Вкладки групп", "  • Abas de grupos", "  • Gruppen-Registerkarten", "  • グループタブ", "  • 그룹 탭");
            Add("Pref.Font.BtnChange", "&Change...", "更改(&C)...", "變更(&C)...", "&Cambiar...", "&Modifier...", "&Изменить...", "&Alterar...", "Ä&ndern...", "変更(&C)...", "변경(&C)...");
            Add("Pref.Font.BtnDefault", "&Default", "默认(&D)", "預設(&D)", "&Predeterminado", "&Par défaut", "&По умолчанию", "&Padrão", "&Standard", "デフォルト(&D)", "기본값(&D)");
            Add("Pref.Font.SummaryHeader", "Current Font Style: {0}", "当前字体样式：{0}", "目前字型樣式：{0}", "Estilo de fuente actual: {0}", "Style de police actuel : {0}", "Текущий стиль шрифта: {0}", "Estilo de fonte atual: {0}", "Aktuelle Schriftart: {0}", "現在のフォントスタイル: {0}", "현재 글꼴 스타일: {0}");
            Add("Pref.Font.PreviewText", "QuickLaunch · Fast / Clean / Powerful AaBbCc 12345", "QuickLaunch 快速启动栏 · 常用 / 游戏 / 系统 AaBbCc 12345", "QuickLaunch 快速啟動列 · 常用 / 遊戲 / 系統 AaBbCc 12345", "QuickLaunch · Rápido / Limpio / Potente AaBbCc 12345", "QuickLaunch · Rapide / Propre / Puissant AaBbCc 12345", "QuickLaunch · Быстрый / Чистый / Мощный AaBbCc 12345", "QuickLaunch · Rápido / Limpio / Poderoso AaBbCc 12345", "QuickLaunch · Schnell / Sauber / Leistungsstark AaBbCc 12345", "QuickLaunch 高速ランチャー · 常用 / ゲーム / システム AaBbCc 12345", "QuickLaunch 빠른 실행 도구 모음 · 일반 / 게임 / 시스템 AaBbCc 12345");

            // Sounds Tab Items
            Add("Pref.Sound.Header", "QuickLaunch Sound Events:", "QuickLaunch 声音事件:", "QuickLaunch 音效事件:", "Eventos de sonido de QuickLaunch:", "Événements sonores QuickLaunch :", "Звуковые события QuickLaunch:", "Eventos de som do QuickLaunch:", "QuickLaunch-Soundereignisse:", "QuickLaunch サウンドイベント:", "QuickLaunch 사운드 이벤트:");

            // Folders Tab Items
            Add("Pref.Folder.Header", "QuickLaunch Default Folders:", "QuickLaunch 默认文件夹:", "QuickLaunch 預設資料夾:", "Carpetas predeterminadas de QuickLaunch:", "Dossiers par défaut de QuickLaunch :", "Папки по умолчанию QuickLaunch:", "Pastas padrão do QuickLaunch:", "QuickLaunch-Standardordner:", "QuickLaunch デフォルトフォルダ:", "QuickLaunch 기본 폴더:");
            Add("Pref.Folder.ItemCommands", "  • Commands / Programs", "  • 目标位置 (Commands)", "  • 目標位置 (Commands)", "  • Comandos / Programas", "  • Commandes / Programmes", "  • Команды / Программы", "  • Comandos / Programas", "  • Befehle / Programme", "  • コマンド / 実行ファイル", "  • 대상 위치 (명령/프로그램)");
            Add("Pref.Folder.ItemParams", "  • Parameters", "  • 参数 (Parameters)", "  • 參數 (Parameters)", "  • Parámetros", "  • Paramètres", "  • Параметры", "  • Parâmetros", "  • Parameter", "  • パラメータ", "  • 매개변수");
            Add("Pref.Folder.ItemIcons", "  • Icons", "  • 图标 (Icons)", "  • 圖示 (Icons)", "  • Iconos", "  • Icônes", "  • Значки", "  • Ícones", "  • Symbole", "  • アイコン", "  • 아이콘");
            Add("Pref.Folder.ItemSounds", "  • Sounds", "  • 声音 (Sounds)", "  • 聲音 (Sounds)", "  • Sonidos", "  • Sons", "  • Звуки", "  • Sons", "  • Töne", "  • サウンド", "  • 사운드");
            Add("Pref.Folder.ItemBackups", "  • Backups", "  • 备份 (Backups)", "  • 備份 (Backups)", "  • Copias de seguridad", "  • Sauvegardes", "  • Резервные копии", "  • Backups", "  • Sicherungen", "  • バックアップ", "  • 백업");
            Add("Pref.Folder.SectionSettings", "Default Folder Setting", "默认文件夹设置", "預設資料夾設定", "Configuración de carpeta predeterminada", "Paramètre du dossier par défaut", "Настройка папки по умолчанию", "Configuração de pasta padrão", "Standardordner-Einstellung", "デフォルトフォルダ設定", "기본 폴더 설정");
            Add("Pref.Folder.OptDefault", "&Default", "默认(&D)", "預設(&D)", "&Predeterminado", "&Par défaut", "&По умолчанию", "&Padrão", "&Standard", "デフォルト(&D)", "기본값(&D)");
            Add("Pref.Folder.OptCustom", "&Custom Folder:", "其他指定文件夹(&C):", "其他指定資料夾(&C):", "&Carpeta personalizada:", "&Dossier personnalisé :", "&Пользовательская папка:", "&Pasta personalizada:", "&Anderer Ordner:", "その他指定フォルダ(&C):", "기타 지정 폴더(&C):");
            Add("Pref.Folder.BrowseDesc", "Select a folder as the default folder:", "选择一个文件夹作为默认文件夹:", "選擇一個資料夾作為預設資料夾:", "Seleccione una carpeta como predeterminada:", "Sélectionner un dossier par défaut :", "Выберите папку по умолчанию:", "Selecione uma pasta padrão:", "Wählen Sie einen Standardordner:", "デフォルトフォルダとして使用するフォルダを選択:", "기본 폴더로 사용할 폴더 선택:");

            // Network Tab Items
            Add("Pref.Net.SectionRedial", "Redial Settings", "重拨设置", "重撥設定", "Configuración de rellamada", "Paramètres de recomposition", "Параметры автодозвона", "Configurações de rediscagem", "Wahlwiederholungseinstellungen", "リダイヤル設定", "재다이얼 설정");
            Add("Pref.Net.Interval", "Redial interval(&D):", "重拨间隔(&D):", "重撥間隔(&D):", "Intervalo de rellamada(&D):", "Intervalle de recomposition(&D) :", "Интервал дозвона(&D):", "Intervalo de rediscagem(&D):", "Wahlwiederholungsintervall(&D):", "リダイヤル間隔(&D):", "재다이얼 간격(&D):");
            Add("Pref.Net.IntervalNote", "seconds (0 = no wait)", "秒 (0 = 不等待)", "秒 (0 = 不等待)", "segundos (0 = no esperar)", "secondes (0 = sans attente)", "сек (0 = без ожидания)", "segundos (0 = sem espera)", "Sekunden (0 = keine Wartezeit)", "秒 (0 = 待機なし)", "초 (0 = 대기 없음)");
            Add("Pref.Net.MaxRetries", "Max retries(&M):", "最大重拨次数(&M):", "最大重撥次數(&M):", "Reintentos máximos(&M):", "Tentatives max(&M) :", "Макс. попыток(&M):", "Máximo de tentativas(&M):", "Maximale Versuche(&M):", "最大試行回数(&M):", "최대 재시도 횟수(&M):");
            Add("Pref.Net.MaxRetriesNote", "(0 = infinite)", "(0 = 无限次)", "(0 = 無限次)", "(0 = infinito)", "(0 = infini)", "(0 = бесконечно)", "(0 = infinito)", "(0 = unbegrenzt)", "(0 = 無制限)", "(0 = 무제한)");

            // Protection Tab Items
            Add("Pref.Prot.SectionPassword", "Password Settings (Leave empty for no password)", "密码设置 (留空表示不设密码)", "密碼設定 (留空表示不設密碼)", "Configuración de contraseña (vacío para sin contraseña)", "Paramètres de mot de passe (laisser vide pour aucun)", "Пароль (оставьте пустым для отключения)", "Configuração de senha (deixe vazio para sem senha)", "Passworteinstellungen (leer lassen für kein Passwort)", "パスワード設定 (空欄でパスワードなし)", "비밀번호 설정 (비워 두면 비밀번호 없음)");
            Add("Pref.Prot.EnterPassword", "Enter password:", "输入密码:", "輸入密碼:", "Introducir contraseña:", "Entrer le mot de passe :", "Введите пароль:", "Digite a senha:", "Passwort eingeben:", "パスワード入力:", "비밀번호 입력:");
            Add("Pref.Prot.ConfirmPassword", "Re-enter password:", "重输密码:", "重輸密碼:", "Confirmar contraseña:", "Confirmer le mot de passe :", "Повторите пароль:", "Confirme a senha:", "Passwort wiederholen:", "パスワード再入力:", "비밀번호 재입력:");
            Add("Pref.Prot.SectionProtect", "Protection Options", "保护配置与操作", "保護設定與操作", "Opciones de protección", "Options de protection", "Параметры защиты", "Opções de proteção", "Schutzoptionen", "保護オプション", "보호 옵션");
            Add("Pref.Prot.ProtectChanges", "Protect configuration changes(&P) (Password required to modify)", "更改配置保护(&P) (修改设置或按钮属性时需输入密码)", "變更設定保護(&P) (修改設定或按鈕屬性時需輸入密碼)", "Proteger cambios de configuración(&P)", "Protéger les modifications(&P)", "Защита от изменений настроек(&P)", "Proteger alterações de configuração(&P)", "Konfigurationsänderungen sperren(&P)", "設定変更の保護(&P) (設定やボタン変更時にパスワードが必要)", "구성 변경 보호(&P) (설정 또는 버튼 속성 수정 시 비밀번호 필요)");
            Add("Pref.Prot.KeepMenus", "Keep configuration menu items visible(&C)", "保持配置菜单项目(&C)", "保持設定功能表項目(&C)", "Mantener elementos de menú de configuración(&C)", "Conserver les éléments de menu(&C)", "Сохранять элементы меню настроек(&C)", "Manter itens do menu de configuração(&C)", "Konfigurationsmenüpunkte beibehalten(&C)", "設定メニュー項目を保持(&C)", "구성 메뉴 항목 유지(&C)");
            Add("Pref.Prot.KeepDrag", "Keep drag and drop support(&D)", "保持拖曳支持(&D)", "保持拖曳支援(&D)", "Mantener soporte de arrastrar y soltar(&D)", "Conserver le glisser-déposer(&D)", "Сохранять поддержку перетаскивания(&D)", "Manter suporte para arrastar e soltar(&D)", "Drag & Drop-Unterstützung beibehalten(&D)", "ドラッグ＆ドロップを保持(&D)", "드래그 앤 드롭 지원 유지(&D)");
            Add("Pref.Prot.ProtectClosing", "Protect closing QuickLaunch (Password required to exit)", "QuickLaunch 关闭保护 (退出程序时需输入密码)", "QuickLaunch 關閉保護 (結束程式時需輸入密碼)", "Proteger cierre de QuickLaunch (Contraseña requerida)", "Protéger la fermeture (Mot de passe requis)", "Защита закрытия QuickLaunch (Требуется пароль)", "Proteger fechamento do QuickLaunch", "Schließen von QuickLaunch sperren", "QuickLaunch 終了の保護 (プログラム終了時にパスワードが必要)", "QuickLaunch 종료 보호 (종료 시 비밀번호 필요)");
            Add("Pref.Prot.Mismatch", "Passwords do not match. Please re-enter!", "两次输入的保护密码不一致，请重新确认！", "兩次輸入的保護密碼不一致，請重新確認！", "¡Las contraseñas no coinciden!", "Les mots de passe ne correspondent pas !", "Пароли не совпадают. Повторите ввод!", "As senhas não coincidem!", "Passwörter stimmen nicht überein!", "入力されたパスワードが一致しません。再確認してください！", "입력한 비밀번호가 일치하지 않습니다. 다시 확인하세요!");

            // Button Properties Dialog
            Add("BtnProp.Title", "Button Properties", "按钮属性", "按鈕屬性", "Propiedades del botón", "Propriétés du bouton", "Свойства кнопки", "Propriedades do botão", "Schaltflächen-Eigenschaften", "ボタンのプロパティ", "버튼 속성");
            Add("BtnProp.Tab.Program", " Run Program ", " 运行程序 ", " 執行程式 ", " Ejecutar programa ", " Exécuter un programme ", " Запуск программы ", " Executar programa ", " Programm starten ", " プログラム実行 ", " 프로그램 실행 ");
            Add("BtnProp.Tab.Action", " System Action ", " 执行操作 ", " 執行操作 ", " Acción del sistema ", " Action système ", " Системное действие ", " Ação do sistema ", " Systemaktion ", " システム操作 ", " 시스템 작업 ");
            Add("BtnProp.Tab.Network", " Network Connection ", " 建立网络连接 ", " 建立網路連線 ", " Conexión de red ", " Connexion réseau ", " Сетевое подключение ", " Conexão de rede ", " Netzwerkverbindung ", " ネットワーク接続 ", " 네트워크 연결 ");
            Add("BtnProp.File", "File &Name:", "文件名(&N):", "檔案名稱(&N):", "&Nombre de archivo:", "&Nom du fichier :", "&Имя файла:", "&Nome do arquivo:", "Datei&name:", "ファイル名(&N):", "파일 이름(&N):");
            Add("BtnProp.Params", "&Parameters:", "参数(&P):", "參數(&P):", "&Parámetros:", "&Paramètres :", "&Параметры:", "&Parâmetros:", "&Parameter:", "パラメータ(&P):", "매개변수(&P):");
            Add("BtnProp.WorkDir", "&Start in:", "起始位置(&S):", "開始位置(&S):", "&Iniciar en:", "&Démarrer dans :", "&Рабочая папка:", "&Iniciar em:", "&Ausführen in:", "作業フォルダ(&S):", "시작 위치(&S):");
            Add("BtnProp.Hotkey", "Hot&key:", "快捷键(&K):", "快速鍵(&K):", "&Tecla de acceso rápido:", "&Raccourci :", "&Горячая клавиша:", "Te&cla de atalho:", "Tasten&kombination:", "ショートカット(&K):", "단축키(&K):");
            Add("BtnProp.RunStyle", "&Run:", "运行方式(&R):", "執行方式(&R):", "&Ejecutar:", "&Exécuter :", "&Окно запуска:", "&Executar:", "&Fenster:", "実行時の大きさ(&R):", "실행 방식(&R):");
            Add("BtnProp.RunNormal", "Normal Window", "正常窗口", "一般視窗", "Ventana normal", "Fenêtre normale", "Обычное окно", "Janela normal", "Normales Fenster", "通常のウィンドウ", "일반 창");
            Add("BtnProp.RunMin", "Minimized", "最小化", "最小化", "Minimizado", "Réduite", "Свёрнуто", "Minimizado", "Minimiert", "最小化", "최소화");
            Add("BtnProp.RunMax", "Maximized", "最大化", "最大化", "Maximizado", "Agrandie", "Развёрнуто", "Maximizado", "Maximiert", "最大化", "최대화");
            Add("BtnProp.Desc", "&Description:", "描述(&D):", "描述(&D):", "&Descripción:", "&Description :", "&Описание:", "&Descrição:", "&Beschreibung:", "説明(&D):", "설명(&D):");
            Add("BtnProp.IconGroup", "Icon Settings", "图标设置", "圖示設定", "Configuración de icono", "Paramètres d'icône", "Настройки значка", "Configurações de ícone", "Symboleinstellungen", "アイコン設定", "아이콘 설정");
            Add("BtnProp.ChangeIcon", "Change &Icon...", "更改(&I)...", "變更(&I)...", "Cambiar &icono...", "Changer d'&icône...", "Изменить &значок...", "Alterar &ícone...", "&Symbol ändern...", "アイコン変更(&I)...", "아이콘 변경(&I)...");
            Add("BtnProp.ActionLabel", "&Action:", "操作(&A):", "操作(&A):", "&Acción:", "&Action :", "&Действие:", "&Ação:", "&Aktion:", "操作(&A):", "작업(&A):");

            // Actions
            Add("Action.1", "Lock Computer", "锁定计算机", "鎖定電腦", "Bloquear equipo", "Verrouiller l'ordinateur", "Блокировка компьютера", "Bloquear computador", "Computer sperren", "コンピュータのロック", "컴퓨터 잠금");
            Add("Action.2", "Switch User", "切换用户", "切換使用者", "Cambiar de usuario", "Changer d'utilisateur", "Смена пользователя", "Trocar usuário", "Benutzer wechseln", "ユーザーの切り替え", "사용자 전환");
            Add("Action.3", "Log Off", "注销", "登出", "Cerrar sesión", "Fermer la session", "Выход из системы", "Fazer logoff", "Abmelden", "サインアウト", "로그아웃");
            Add("Action.4", "Sleep", "睡眠", "睡眠", "Suspender", "Mettre en veille", "Спящий режим", "Suspender", "Energie sparen", "スリープ", "절전 모드");
            Add("Action.5", "Hibernate", "休眠", "休眠", "Hibernar", "Mettre en veille prolongée", "Гибернация", "Hibernar", "Ruhezustand", "休止状態", "최대 절전 모드");
            Add("Action.6", "Restart", "重新启动", "重新啟動", "Reiniciar", "Redémarrer", "Перезагрузка", "Reiniciar", "Neu starten", "再起動", "다시 시작");
            Add("Action.7", "Shut Down", "关闭计算机", "關機", "Apagar equipo", "Arrêter", "Завершение работы", "Desligar", "Herunterfahren", "シャットダウン", "시스템 종료");
            Add("Action.8", "Empty Recycle Bin", "清空回收站", "清理資源回收筒", "Vaciar papelera de reciclaje", "Vider la corbeille", "Очистить корзину", "Esvaziar lixeira", "Papierkorb leeren", "ごみ箱を空にする", "휴지통 비우기");
            Add("Action.9", "Eject Media", "弹出驱动器", "退出磁碟機", "Expulsar unidad", "Éjecter le lecteur", "Извлечь диск", "Ejetar unidade", "Laufwerk auswerfen", "ドライブの取り出し", "드라이브 꺼내기");
            Add("Action.10", "Screen Saver", "屏幕保护程序", "螢幕保護裝置", "Salvapantallas", "Écran de veille", "Заставка", "Protetor de tela", "Bildschirmschoner", "スクリーンセーバー", "화면 보호기");
            Add("Action.11", "Screen Off", "电脑熄屏", "關閉螢幕", "Apagar pantalla", "Éteindre l'écran", "Отключение экрана", "Desligar tela", "Bildschirm ausschalten", "ディスプレイの電源を切る", "화면 끄기");

            // About Dialog
            Add("About.Title", "About QuickLaunch", "关于 QuickLaunch", "關於 QuickLaunch", "Acerca de QuickLaunch", "À propos de QuickLaunch", "О программе QuickLaunch", "Sobre o QuickLaunch", "Über QuickLaunch", "QuickLaunch について", "QuickLaunch 정보");
            Add("About.Product", "QuickLaunch", "QuickLaunch", "QuickLaunch", "QuickLaunch", "QuickLaunch", "QuickLaunch", "QuickLaunch", "QuickLaunch", "QuickLaunch", "QuickLaunch");
            Add("About.Version", "Version v" + AppInfo.Version + " (64-bit)", "版本 v" + AppInfo.Version + " (64-bit)", "版本 v" + AppInfo.Version + " (64-bit)", "Versión v" + AppInfo.Version + " (64-bit)", "Version v" + AppInfo.Version + " (64-bit)", "Версия v" + AppInfo.Version + " (64-бит)", "Versão v" + AppInfo.Version + " (64-bit)", "Version v" + AppInfo.Version + " (64-Bit)", "バージョン v" + AppInfo.Version + " (64-bit)", "버전 v" + AppInfo.Version + " (64비트)");
            Add("About.Copyright", "Copyright © 2026 QuickLaunch. All rights reserved.", "Copyright © 2026 QuickLaunch. 保留所有权利。", "Copyright © 2026 QuickLaunch. 保留所有權利。", "Copyright © 2026 QuickLaunch. Todos los derechos reservados.", "Copyright © 2026 QuickLaunch. Tous droits réservés.", "Copyright © 2026 QuickLaunch. Все права защищены.", "Copyright © 2026 QuickLaunch. Todos os direitos reservados.", "Copyright © 2026 QuickLaunch. Alle Rechte vorbehalten.", "Copyright © 2026 QuickLaunch. 無断複製・転載を禁じます。", "Copyright © 2026 QuickLaunch. 모든 권리 보유.");
            Add("About.Desc",
                // 1. en
                "• Native 64-bit modernization, fully compatible with original configs\n" +
                "• Unified Windows 11 Fluent visuals with high-fidelity rocket logo\n" +
                "• Edge snapping, auto roll-up, custom fonts & 50%-200% fluid scaling\n" +
                "• Complete 10-Language i18n dynamic hot-switching (EN, ZH-CN, ZH-TW, ES, FR, RU, PT, DE, JA, KO)\n" +
                "• Robust dual-engine sound manager (managed SoundPlayer with winmm fallback)\n" +
                "• 11 system actions, anti-accidental protection & instant switching",
                // 2. zh-CN
                "• 原生 64 位现代化重构，完美向下兼容全部历史配置与热键\n" +
                "• 统一 Windows 11 Fluent 现代视觉与高保真火箭徽标\n" +
                "• 边缘磁吸、自动上卷、自定义字体与界面 50%~200% 平滑缩放\n" +
                "• 完整 10 国多语言动态热切换引擎 (英、简中、繁中、西、法、俄、葡、德、日、韩)\n" +
                "• 双轨音频播放引擎（托管 SoundPlayer + winmm 备援），内置 6 种事件音效\n" +
                "• 支持 11 大快捷系统操作、防误触隐藏规则与瞬时群组切换",
                // 3. zh-TW
                "• 原生 64 位元現代化重構，完美向下相容全部歷史設定與快速鍵\n" +
                "• 統一 Windows 11 Fluent 現代視覺與高保真火箭徽標\n" +
                "• 邊緣磁吸、自動收合、自訂字型與介面 50%~200% 平滑縮放\n" +
                "• 完整 10 國多語言動態即時切換引擎 (英、簡中、繁中、西、法、俄、葡、德、日、韓)\n" +
                "• 雙軌音效播放引擎（託管 SoundPlayer + winmm 備援），內建 6 種事件音效\n" +
                "• 支援 11 大快捷系統操作、防誤觸隱藏規則與瞬時群組切換",
                // 4. es
                "• Modernización nativa de 64 bits, totalmente compatible con configuraciones originales\n" +
                "• Visuales Windows 11 Fluent unificados con logotipo de cohete de alta fidelidad\n" +
                "• Ajuste a bordes, auto-enrollado, fuentes personalizadas y escalado del 50% al 200%\n" +
                "• Cambio dinámico en caliente completo para 10 idiomas (ES, EN, ZH-CN, ZH-TW, FR, RU, PT, DE, JA, KO)\n" +
                "• Motor de sonido de doble vía (SoundPlayer administrado + respaldo winmm) con 6 efectos\n" +
                "• 11 acciones rápidas del sistema, protección contra clics y cambio de grupos instantáneo",
                // 5. fr
                "• Modernisation native 64 bits, entièrement rétrocompatible avec les configurations existantes\n" +
                "• Interface Windows 11 Fluent unifiée avec logo de fusée haute fidélité\n" +
                "• Ancrage aux bords, enroulement automatique, polices personnalisées et échelle 50 %–200 %\n" +
                "• Changement dynamique multilingue complet pour 10 langues (FR, EN, ZH-CN, ZH-TW, ES, RU, PT, DE, JA, KO)\n" +
                "• Moteur audio double voie (SoundPlayer managé + secours winmm) avec 6 effets sonores\n" +
                "• 11 actions système rapides, protection contre les erreurs et basculement instantané de groupes",
                // 6. ru
                "• Нативная 64-битная модернизация с полной обратной совместимостью настроек\n" +
                "• Единый современный интерфейс Windows 11 Fluent и четкий логотип ракеты\n" +
                "• Прилипание к краям, автосворачивание, собственные шрифты и масштабирование 50%–200%\n" +
                "• Динамическое горячее переключение на 10 языков (RU, EN, ZH-CN, ZH-TW, ES, FR, PT, DE, JA, KO)\n" +
                "• Двухдвижковый звуковой менеджер (управляемый SoundPlayer + резерв winmm), 6 событий\n" +
                "• 11 быстрых системных действий, защита от случайных нажатий и мгновенная смена групп",
                // 7. pt
                "• Modernização nativa de 64 bits, totalmente compatível com as configurações originais\n" +
                "• Visuais unificados do Windows 11 Fluent com logotipo de foguete de alta fidelidade\n" +
                "• Encaixe de borda, recolhimento automático, fontes personalizadas e escala de 50% a 200%\n" +
                "• Alternância dinâmica a quente de 10 idiomas (PT, EN, ZH-CN, ZH-TW, ES, FR, RU, DE, JA, KO)\n" +
                "• Motor de som de via dupla (SoundPlayer gerenciado + reserva winmm) com 6 efeitos\n" +
                "• 11 ações rápidas do sistema, proteção contra toques acidentais e troca rápida de grupos",
                // 8. de
                "• Native 64-Bit-Modernisierung, vollständig abwärtskompatibel mit bestehenden Konfigurationen\n" +
                "• Einheitliches Windows 11 Fluent-Design mit hochauflösendem Raketen-Logo\n" +
                "• Kanten-Andocken, automatisches Aufrollen, benutzerdefinierte Schriftarten & 50%–200% Skalierung\n" +
                "• Vollständige dynamische 10-Sprachen-Umschaltung (DE, EN, ZH-CN, ZH-TW, ES, FR, RU, PT, JA, KO)\n" +
                "• Dual-Engine-Soundsystem (verwalteter SoundPlayer + winmm-Fallback) mit 6 Ereignissen\n" +
                "• 11 schnelle Systemaktionen, Fehlbedienungsschutz & blitzschneller Gruppenwechsel",
                // 9. ja
                "• ネイティブ 64 ビット最新化、従来の全設定とショートカットに完全下位互換\n" +
                "• 高精度ロケットロゴと統一された Windows 11 Fluent デザイン\n" +
                "• 画面端スナップ吸着、自動ロールアップ、カスタムフォント、50%〜200% スムーズ拡大縮小\n" +
                "• 10 か国語対応の i18n 動的ホットスイッチングエンジン (日、英、簡中、繁中、西、仏、露、葡、独、韓)\n" +
                "• デュアルエンジン音声再生（マネージド SoundPlayer + winmm フォールバック）、6 種類のイベント効果音\n" +
                "• 11 種類のクイックシステムアクション、誤操作防止ルール、高速グループ切り替え",
                // 10. ko
                "• 네이티브 64비트 최신화, 기존 모든 설정 및 단축키 완벽 하위 호환\n" +
                "• 고해상도 로켓 로고와 통합된 Windows 11 Fluent 디자인\n" +
                "• 화면 모서리 자석 흡착, 자동 롤업, 사용자 정의 글꼴 및 50%~200% 부드러운 배율 조정\n" +
                "• 10개국 다국어 동적 즉시 전환 엔진 (KO, EN, ZH-CN, ZH-TW, ES, FR, RU, PT, DE, JA)\n" +
                "• 듀얼 엔진 사운드 시스템(관리형 SoundPlayer + winmm 폴백), 6가지 이벤트 효과음\n" +
                "• 11가지 빠른 시스템 작업, 오조작 방지 보호 규칙 및 초고속 그룹 전환");

            // Common
            Add("Common.OK", "OK", "确定", "確定", "Aceptar", "OK", "ОК", "OK", "OK", "OK", "확인");
            Add("Common.Cancel", "Cancel", "取消", "取消", "Cancelar", "Annuler", "Отмена", "Cancelar", "Abbrechen", "キャンセル", "취소");
            Add("Common.Confirmation", "Confirmation", "确认", "確認", "Confirmación", "Confirmation", "Подтверждение", "Confirmação", "Bestätigung", "確認", "확인");

            // Button Properties Extended
            Add("BtnProp.Params", "&Parameters(&P):", "参数(&P):", "參數(&P):", "&Parámetros(&P):", "&Paramètres(&P) :", "&Параметры(&P):", "&Parâmetros(&P):", "&Parameter(&P):", "引数(&P):", "매개변수(&P):");
            Add("BtnProp.WorkDir", "&Start In(&S):", "起始位置(&S):", "起始位置(&S):", "&Iniciar en(&S):", "&Démarrer dans(&S) :", "&Рабочая папка(&S):", "&Iniciar em(&S):", "&Ausführen in(&S):", "作業フォルダ(&S):", "시작 위치(&S):");
            Add("BtnProp.ActionLabel", "&Action(&A):", "操作(&A):", "操作(&A):", "&Acción(&A):", "&Action(&A) :", "&Действие(&A):", "&Ação(&A):", "&Aktion(&A):", "操作(&A):", "작업(&A):");
            Add("BtnProp.Desc", "&Description(&D):", "描述(&D):", "描述(&D):", "&Descripción(&D):", "&Description(&D) :", "&Описание(&D):", "&Descrição(&D):", "&Beschreibung(&D):", "説明(&D):", "설명(&D):");
            Add("BtnProp.HotKey", "Hot&key(&K):", "快捷键(&K):", "快速鍵(&K):", "Tecla de &acceso rápido(&K):", "&Raccourci(&K) :", "&Горячая клавиша(&K):", "&Atalho(&K):", "Hot&key(&K):", "ショートカット(&K):", "단축키(&K):");
            Add("BtnProp.HotKeyConflict", "Hotkey {0} is already used by button #{1} ({2}).\n\nYes = move it to this button (clear it there).\nNo = keep it there and clear it here.", "快捷键 {0} 已被按钮 #{1}（{2}）使用。\n\n【是】= 转移到当前按钮（并清空该按钮的快捷键）\n【否】= 保留给该按钮（并清空当前按钮的快捷键）", "快速鍵 {0} 已被按鈕 #{1}（{2}）使用。\n\n【是】= 轉移到目前按鈕（並清空該按鈕的快速鍵）\n【否】= 保留給該按鈕（並清空目前按鈕的快速鍵）", "La tecla {0} ya la usa el botón #{1} ({2}).\n\nSí = moverla a este botón (se borra allí).\nNo = dejarla allí (se borra aquí).", "Le raccourci {0} est déjà utilisé par le bouton #{1} ({2}).\n\nOui = le déplacer vers ce bouton (l'effacer là-bas).\nNon = le laisser là-bas (l'effacer ici).", "Клавиша {0} уже используется кнопкой #{1} ({2}).\n\nДа = перенести на эту кнопку (там очистить).\nНет = оставить там (здесь очистить).", "A tecla {0} já é usada pelo botão #{1} ({2}).\n\nSim = mover para este botão (limpar lá).\nNão = manter lá (limpar aqui).", "Hotkey {0} wird bereits von Schaltfläche #{1} ({2}) verwendet.\n\nJa = hierher verschieben (dort löschen).\nNein = dort lassen (hier löschen).", "ホットキー {0} はボタン #{1}（{2}）で使用済みです。\n\nはい = このボタンに移動（相手のホットキーをクリア）\nいいえ = 相手に残す（このボタンのホットキーをクリア）", "단축키 {0}은(는) 버튼 #{1}({2})에서 이미 사용 중입니다.\n\n예 = 이 버튼으로 이동(상대 단축키 지우기)\n아니요 = 상대에 유지(이 버튼 단축키 지우기)");
            Add("BtnProp.HotKeyTitle", "Hotkey Conflict", "快捷键冲突", "快速鍵衝突", "Conflicto de tecla de acceso rápido", "Conflit de raccourci", "Конфликт горячих клавиш", "Conflito de atalho", "Hotkey-Konflikt", "ホットキーの競合", "단축키 충돌");
            Add("HotKey.RegisterFailTitle", "Hotkey Registration Failed", "快捷键注册失败", "快速鍵註冊失敗", "Error al registrar tecla de acceso rápido", "Échec d'enregistrement du raccourci", "Не удалось зарегистрировать горячую клавишу", "Falha ao registrar atalho", "Hotkey-Registrierung fehlgeschlagen", "ホットキーの登録に失敗", "단축키 등록 실패");
            Add("HotKey.RegisterFail", "The following hotkeys could not be registered (probably already taken by another program):\n\n{0}\n\nChange them in Preferences / Button Properties, or close the conflicting program.", "以下快捷键无法注册（可能已被其他程序占用）：\n\n{0}\n\n请在【参数设置】或【按钮属性】中更换，或关闭占用该快捷键的程序。", "以下快速鍵無法註冊（可能已被其他程式佔用）：\n\n{0}\n\n請在【偏好設定】或【按鈕屬性】中更換，或關閉佔用該快速鍵的程式。", "No se pudieron registrar las siguientes teclas de acceso rápido (probablemente ya están en uso por otro programa):\n\n{0}\n\nCámbielas en Preferencias / Propiedades del botón, o cierre el programa que las usa.", "Les raccourcis suivants n'ont pas pu être enregistrés (probablement déjà utilisés par un autre programme) :\n\n{0}\n\nModifiez-les dans Préférences / Propriétés du bouton, ou fermez le programme en conflit.", "Не удалось зарегистрировать следующие горячие клавиши (вероятно, они уже заняты другой программой):\n\n{0}\n\nИзмените их в Настройках / Свойствах кнопки или закройте конфликтующую программу.", "Não foi possível registrar os seguintes atalhos (provavelmente já usados por outro programa):\n\n{0}\n\nAltere-os em Preferências / Propriedades do botão, ou feche o programa em conflito.", "Folgende Hotkeys konnten nicht registriert werden (vermutlich bereits von einem anderen Programm belegt):\n\n{0}\n\nÄndern Sie sie unter Einstellungen / Schaltflächeneigenschaften oder schließen Sie das konkurrierende Programm.", "次のホットキーを登録できませんでした（他のプログラムで使用中の可能性があります）：\n\n{0}\n\n【環境設定】または【ボタンプロパティ】で変更するか、競合するプログラムを終了してください。", "다음 단축키를 등록할 수 없습니다(다른 프로그램에서 사용 중일 가능성):\n\n{0}\n\n환경 설정 또는 버튼 속성에서 변경하거나 충돌하는 프로그램을 종료하세요.");
            Add("BtnProp.ChangeIcon", "&Change(&I)...", "更改(&I)...", "變更(&I)...", "&Cambiar(&I)...", "&Modifier(&I)...", "&Изменить(&I)...", "&Alterar(&I)...", "Ä&ndern(&I)...", "変更(&I)...", "변경(&I)...");
            Add("BtnProp.SlotFormat", "Group {0} ({1}), Button {2} [#{3:D4}]", "群组 {0} ({1}) ，按钮 {2} [#{3:D4}]", "群組 {0} ({1}) ，按鈕 {2} [#{3:D4}]", "Grupo {0} ({1}), Botón {2} [#{3:D4}]", "Groupe {0} ({1}), Bouton {2} [#{3:D4}]", "Группа {0} ({1}), Кнопка {2} [#{3:D4}]", "Grupo {0} ({1}), Botão {2} [#{3:D4}]", "Gruppe {0} ({1}), Taste {2} [#{3:D4}]", "グループ {0} ({1})，ボタン {2} [#{3:D4}]", "그룹 {0} ({1}), 버튼 {2} [#{3:D4}]");
            Add("BtnProp.Prev", "◀ Previous", "◀ 上一个", "◀ 上一個", "◀ Anterior", "◀ Précédent", "◀ Назад", "◀ Anterior", "◀ Zurück", "◀ 前へ", "◀ 이전");
            Add("BtnProp.Next", "Next ▶", "下一个 ▶", "下一個 ▶", "Siguiente ▶", "Suivant ▶", "Вперёд ▶", "Próximo ▶", "Weiter ▶", "次へ ▶", "다음 ▶");
            Add("BtnProp.Command", "Target &Path(&C):", "目标位置(&C):", "目標位置(&C):", "&Ruta de destino(&C):", "&Cible(&C) :", "&Объект(&C):", "&Destino(&C):", "&Zielpfad(&C):", "リンク先(&C):", "대상 위치(&C):");
            Add("BtnProp.BrowseFile", "Files...", "浏览文件...", "瀏覽檔案...", "Archivos...", "Fichiers...", "Файлы...", "Arquivos...", "Dateien...", "ファイルの参照...", "파일 찾기...");
            Add("BtnProp.BrowseFolder", "Folders...", "文件夹...", "資料夾...", "Carpetas...", "Dossiers...", "Папки...", "Pastas...", "Ordner...", "フォルダの参照...", "폴더 찾기...");
            Add("BtnProp.ParamsTip", "Supports [?] dynamic parameter prompt", "支持 [?] 动态参数占位符", "支援 [?] 動態參數預留位置", "Admite el marcador dinámico [?]", "Prend en charge le paramètre dynamique [?]", "Поддерживает запрос [?] параметров", "Suporta parâmetro dinâmico [?]", "Unterstützt dynamischen Platzhalter [?]", "[?] 動的パラメータプレースホルダーに対応", "[?] 동적 매개변수 프롬프트 지원");
            Add("BtnProp.BrowseParamFile", "Param File...", "选择参数文件...", "選擇參數檔案...", "Archivo de param...", "Fichier param...", "Файл параметров...", "Arquivo de param...", "Parameterdatei...", "引数ファイル...", "매개변수 파일...");
            Add("BtnProp.BrowseDir", "Browse Dir...", "浏览目录...", "瀏覽目錄...", "Examinar...", "Parcourir...", "Обзор папки...", "Procurar pasta...", "Ordner suchen...", "フォルダ参照...", "폴더 찾기...");
            Add("BtnProp.WinStyle", "&Window Style(&W):", "窗口样式(&W):", "視窗樣式(&W):", "Estilo de &ventana(&W):", "Style de &fenêtre(&W) :", "Стиль &окна(&W):", "Estilo de &janela(&W):", "&Fensterstil(&W):", "実行時の大きさ(&W):", "창 스타일(&W):");
            Add("BtnProp.WinStyle.Normal", "Normal Window", "常规窗口", "一般視窗", "Ventana normal", "Fenêtre normale", "Обычное окно", "Janela normal", "Normales Fenster", "通常のウィンドウ", "일반 창");
            Add("BtnProp.WinStyle.Min", "Minimized", "最小化", "最小化", "Minimizado", "Réduite", "Свёрнуто", "Minimizado", "Minimiert", "最小化", "최소화");
            Add("BtnProp.WinStyle.Max", "Maximized", "最大化", "最大化", "Maximizado", "Agrandie", "Развёрнуто", "Maximizado", "Maximiert", "最大化", "최대화");
            Add("BtnProp.WinStyle.Hidden", "Hidden", "隐藏", "隱藏", "Oculto", "Masqué", "Скрытое", "Oculto", "Ausgeblendet", "非表示", "숨김");
            Add("BtnProp.Priority", "Pri&ority(&O):", "优先级(&O):", "優先順位(&O):", "Pri&oridad(&O):", "Pri&orité(&O) :", "При&оритет(&O):", "Pri&oridade(&O):", "Pri&orität(&O):", "優先度(&O):", "우선 순위(&O):");
            Add("BtnProp.Priority.Normal", "Normal", "常规", "標準", "Normal", "Normale", "Обычный", "Normal", "Normal", "通常", "보통");
            Add("BtnProp.Priority.Low", "Low", "低", "低", "Baja", "Basse", "Низкий", "Baixa", "Niedrig", "低", "낮음");
            Add("BtnProp.Priority.High", "High", "高", "高", "Alta", "Haute", "Высокий", "Alta", "Hoch", "高", "높음");
            Add("BtnProp.SepVM", "Separate &Memory Space(&M)", "单独内存空间(&M)", "獨立記憶體空間(&M)", "Espacio de &memoria separado(&M)", "Espace &mémoire séparé(&M)", "Отдельная &память(&M)", "Espaço de &memória separado(&M)", "Separater &Speicherbereich(&M)", "独立したメモリ空間(&M)", "별도의 메모리 공간(&M)");
            Add("BtnProp.DropLaunch", "&Drop and Launch / Drop File(&R)", "拖曳运行 / 拖曳文件(&R)", "拖曳執行 / 拖曳檔案(&R)", "Soltar y ejecu&tar / Pasar archivo(&R)", "&Glisser-déposer / Passer fichier(&R)", "Перетащить и запустить(&R)", "Soltar e executa&r(&R)", "D&rop & Launch / Datei übergeben(&R)", "ドロップ起動 / ファイル受け渡し(&R)", "드롭 실행 / 파일 전달(&R)");
            Add("BtnProp.LaunchStartup", "R&un on Startup(&U)", "启动时运行(&U)", "啟動時執行(&U)", "Ejec&utar al inicio(&U)", "Exéc&uter au démarrage(&U)", "За&пуск при старте(&U)", "Exec&utar na inicialização(&U)", "Beim Start a&usführen(&U)", "起動時に実行(&U)", "시작 시 실행(&U)");
            Add("BtnProp.CloseTL", "Close QuickLaunch on Launch(&T)", "关闭 QuickLaunch(&T)", "關閉 QuickLaunch(&T)", "Cerrar QuickLaunch al iniciar(&T)", "Fermer QuickLaunch après exécution(&T)", "Закрыть QuickLaunch при запуске(&T)", "Fechar QuickLaunch ao executar(&T)", "QuickLaunch nach Start schließen(&T)", "起動後に QuickLaunch を閉じる(&T)", "실행 후 QuickLaunch 닫기(&T)");
            Add("BtnProp.RunAsAdmin", "Run as Administrator / Other User(&N)", "使用其他帐户/管理员运行(&N)", "使用其他帳戶/系統管理員執行(&N)", "Ejecutar como administrador(&N)", "Exécuter en tant qu'administrateur(&N)", "Запуск от имени администратора(&N)", "Executar como administrador(&N)", "Als Administrator ausführen(&N)", "管理者/別のアカウントで実行(&N)", "관리자 권한 / 다른 사용자로 실행(&N)");
            Add("BtnProp.ConfirmAction", "Confirm &Action(&G) (prompt before executing)", "需要确认(&G) (执行操作前发出询问)", "需要確認(&G) (執行操作前發出詢問)", "Confirmar &acción(&G) antes de ejecutar", "Demander &confirmation(&G) avant exécution", "Запрашивать &подтверждение перед выполнением(&G)", "Confirmar &ação(&G) antes de executar", "Vor Ausführung &bestätigen(&G)", "実行前に確認(&G)", "실행 전 확인(&G)");
            Add("BtnProp.NetConn", "Connection:", "连接:", "連線:", "Conexión:", "Connexion :", "Подключение:", "Conexão:", "Verbindung:", "接続:", "연결:");
            Add("BtnProp.NetUser", "User Name:", "帐户:", "帳戶:", "Usuario:", "Utilisateur :", "Имя пользователя:", "Nome de usuário:", "Benutzername:", "ユーザー名:", "사용자 이름:");
            Add("BtnProp.NetPass", "Password:", "密码:", "密碼:", "Contraseña:", "Mot de passe :", "Пароль:", "Senha:", "Passwort:", "パスワード:", "비밀번호:");
            Add("BtnProp.NetProgress", "Show Progress(&W)", "显示进度(&W)", "顯示進度(&W)", "Mostrar progreso(&W)", "Afficher la progression(&W)", "Показывать ход(&W)", "Mostrar progresso(&W)", "Fortschritt anzeigen(&W)", "進行状況を表示(&W)", "진행률 표시(&W)");
            Add("BtnProp.NetRedial", "Redial if Dropped(&R)", "断线重拨(&R)", "斷線重撥(&R)", "Rellamar si se desconecta(&R)", "Recomposer si déconnecté(&R)", "Автодозвон при обрыве(&R)", "Rediscar se desconectar(&R)", "Automatisch wiederwählen(&R)", "切断時に再ダイヤル(&R)", "연결이 끊기면 재다이얼(&R)");
            Add("BtnProp.IconFile", "Icon File:", "图标文件:", "圖示檔案:", "Archivo de icono:", "Fichier d'icône :", "Файл значка:", "Arquivo de ícone:", "Symboldatei:", "アイコンファイル:", "아이콘 파일:");
            Add("BtnProp.IconIndex", "Icon Index:", "图标索引:", "圖示索引:", "Índice de icono:", "Index d'icône :", "Индекс значка:", "Índice do ícone:", "Symbolindex:", "アイコンインデックス:", "아이콘 인덱스:");
            Add("BtnProp.Clear", "Clear Button", "清除按钮", "清除按鈕", "Limpiar botón", "Effacer le bouton", "Очистить кнопку", "Limpar botão", "Taste leeren", "ボタンクリア", "버튼 지우기");

            // System Actions Full (1-11)
            Add("Action.Full.1", "1. Screen Saver - Activate screen saver", "1. 屏保 - 激活屏幕保护程序", "1. 螢幕保護 - 啟動螢幕保護裝置", "1. Salvapantallas - Activar protector de pantalla", "1. Écran de veille - Activer l'économiseur d'écran", "1. Заставка - Включить экранную заставку", "1. Protetor de tela - Ativar descanso de tela", "1. Bildschirmschoner - Bildschirmschoner aktivieren", "1. スクリーンセーバー - 画面保護を起動", "1. 화면 보호기 - 화면 보호기 작동");
            Add("Action.Full.2", "2. Run Dialog - Display Windows Run dialog", "2. 运行程序 - 显示 Windows“运行”对话框", "2. 執行程式 - 顯示 Windows「執行」對話方塊", "2. Ejecutar - Mostrar diálogo Ejecutar de Windows", "2. Exécuter - Afficher la boîte de dialogue Exécuter", "2. Выполнить - Открыть диалог «Выполнить» Windows", "2. Executar - Exibir caixa de diálogo Executar do Windows", "2. Ausführen - Windows-Ausführen-Dialog anzeigen", "2. ファイル名を指定して実行 - Windows の実行ダイアログ", "2. 실행 - Windows 실행 대화 상자 표시");
            Add("Action.Full.3", "3. Control Panel - Open Windows Control Panel", "3. 控制面板 - 打开 Windows 控制面板", "3. 控制台 - 開啟 Windows 控制台", "3. Panel de control - Abrir Panel de control", "3. Panneau de configuration - Ouvrir le panneau de configuration", "3. Панель управления - Открыть панель управления", "3. Painel de controle - Abrir Painel de Controle", "3. Systemsteuerung - Windows-Systemsteuerung öffnen", "3. コントロール パネル - Windows の設定画面を開く", "3. 제어판 - Windows 제어판 열기");
            Add("Action.Full.4", "4. Add/Remove Programs - Open Programs and Features", "4. 添加/删除程序 - 打开“添加/删除程序”对话框", "4. 新增/移除程式 - 開啟「程式和功能」", "4. Agregar o quitar programas - Abrir Programas y características", "4. Ajout/Suppression de programmes - Ouvrir Applications et fonctionnalités", "4. Установка и удаление программ - Открыть программы и компоненты", "4. Adicionar/Remover Programas - Abrir Programas e Recursos", "4. Programme hinzufügen/entfernen - Programme und Features", "4. プログラムの追加と削除 - アプリと機能を開く", "4. 프로그램 추가/제거 - 프로그램 및 기능 열기");
            Add("Action.Full.5", "5. Lock Computer - Lock computer immediately", "5. 锁定屏幕 - 立即锁定计算机 (LockWorkStation)", "5. 鎖定電腦 - 立即鎖定電腦 (LockWorkStation)", "5. Bloquear equipo - Bloquear estación de trabajo", "5. Verrouiller l'ordinateur - Verrouiller la session", "5. Блокировка - Немедленно заблокировать компьютер", "5. Bloquear computador - Bloquear estação de trabalho", "5. Computer sperren - Sofort sperren", "5. コンピュータのロック - ワークステーションを即座にロック", "5. 화면 잠금 - 컴퓨터 즉시 잠금");
            Add("Action.Full.6", "6. Log Off - Log off current Windows user", "6. 注销 - 注销当前 Windows 用户", "6. 登出 - 登出目前 Windows 使用者", "6. Cerrar sesión - Cerrar sesión del usuario actual", "6. Se déconnecter - Fermer la session utilisateur", "6. Выход - Выйти из текущей учётной записи", "6. Fazer logoff - Desconectar o usuário atual", "6. Abmelden - Aktuellen Benutzer abmelden", "6. サインアウト - 現在のユーザーをログオフ", "6. 로그아웃 - 현재 사용자 로그오프");
            Add("Action.Full.7", "7. Shut Down - Turn off computer power", "7. 关闭电脑 - 关闭计算机电源", "7. 關閉電腦 - 關閉電腦電源", "7. Apagar - Apagar el equipo", "7. Arrêter - Mettre l'ordinateur hors tension", "7. Завершение работы - Выключить компьютер", "7. Desligar - Desligar o computador", "7. Herunterfahren - Computer ausschalten", "7. シャットダウン - PC の電源を切る", "7. 시스템 종료 - 컴퓨터 전원 끄기");
            Add("Action.Full.8", "8. Restart - Reboot the computer", "8. 重启电脑 - 重新启动计算机", "8. 重新啟動 - 重新啟動電腦", "8. Reiniciar - Reiniciar el equipo", "8. Redémarrer - Redémarrer l'ordinateur", "8. Перезагрузка - Перезагрузить компьютер", "8. Reiniciar - Reiniciar o computador", "8. Neu starten - Computer neu starten", "8. 再起動 - コンピュータを再起動", "8. 다시 시작 - 컴퓨터 재부팅");
            Add("Action.Full.9", "9. Sleep - Enter low-power sleep state", "9. 待机 - 进入节电睡眠状态", "9. 睡眠 - 進入節電睡眠狀態", "9. Suspender - Entrar en estado de suspensión", "9. Veille - Passer en mode veille basse consommation", "9. Сон - Перевести компьютер в спящий режим", "9. Suspender - Entrar em modo de suspensão", "9. Energie sparen - In den Energiesparmodus wechseln", "9. スリープ - 省電力スリープ状態に移行", "9. 절전 모드 - 저전력 절전 상태 진입");
            Add("Action.Full.10", "10. Hibernate - Suspend to disk", "10. 休眠 - 挂起当前操作到硬盘", "10. 休眠 - 將目前操作儲存至硬碟", "10. Hibernar - Guardar sesión en disco duro", "10. Veille prolongée - Enregistrer la session sur le disque", "10. Гибернация - Сохранить состояние на диск", "10. Hibernar - Salvar estado no disco rígido", "10. Ruhezustand - Zustand auf Festplatte speichern", "10. 休止状態 - 作業内容をハードディスクに退避", "10. 최대 절전 모드 - 현재 작업을 디스크에 저장");
            Add("Action.Full.11", "11. Turn Off Monitor - Power off display to save energy", "11. 电脑熄屏 - 关闭显示器电源/黑屏省电待机", "11. 關閉螢幕 - 關閉顯示器電源/黑屏省電待命", "11. Apagar pantalla - Desactivar pantalla para ahorrar energía", "11. Éteindre l'écran - Mettre l'écran hors tension pour économiser l'énergie", "11. Отключить экран - Выключить питание монитора", "11. Desligar tela - Desligar o monitor para economizar energia", "11. Bildschirm ausschalten - Monitor zur Energieeinsparung ausschalten", "11. 画面オフ - ディスプレイの電源を切って省電力", "11. 화면 끄기 - 절전을 위해 모니터 전원 끄기");

            // System Actions Short (1-11)
            Add("Action.Short.1", "Screen Saver", "屏保", "螢幕保護", "Salvapantallas", "Écran de veille", "Заставка", "Protetor de tela", "Bildschirmschoner", "スクリーンセーバー", "화면 보호기");
            Add("Action.Short.2", "Run Dialog", "运行程序", "執行程式", "Ejecutar", "Exécuter", "Выполнить", "Executar", "Ausführen", "ファイル名を指定して実行", "실행");
            Add("Action.Short.3", "Control Panel", "控制面板", "控制台", "Panel de control", "Panneau de config", "Панель управления", "Painel de controle", "Systemsteuerung", "コントロール パネル", "제어판");
            Add("Action.Short.4", "Add/Remove Programs", "添加/删除程序", "新增/移除程式", "Programas y características", "Ajout/Suppression", "Установка программ", "Adicionar/Remover", "Programme verwalten", "プログラムの追加と削除", "프로그램 추가/제거");
            Add("Action.Short.5", "Lock Screen", "锁定屏幕", "鎖定電腦", "Bloquear equipo", "Verrouiller", "Блокировка", "Bloquear", "Sperren", "画面ロック", "화면 잠금");
            Add("Action.Short.6", "Log Off", "注销", "登出", "Cerrar sesión", "Déconnexion", "Выход", "Logoff", "Abmelden", "サインアウト", "로그아웃");
            Add("Action.Short.7", "Shut Down", "关闭电脑", "關閉電腦", "Apagar", "Arrêter", "Завершение работы", "Desligar", "Herunterfahren", "シャットダウン", "시스템 종료");
            Add("Action.Short.8", "Restart", "重启电脑", "重新啟動", "Reiniciar", "Redémarrer", "Перезагрузка", "Reiniciar", "Neu starten", "再起動", "다시 시작");
            Add("Action.Short.9", "Sleep", "待机", "睡眠", "Suspender", "Veille", "Спящий режим", "Suspender", "Energie sparen", "スリープ", "절전 모드");
            Add("Action.Short.10", "Hibernate", "休眠", "休眠", "Hibernar", "Veille prolongée", "Гибернация", "Hibernar", "Ruhezustand", "休止状態", "최대 절전 모드");
            Add("Action.Short.11", "Turn Off Monitor", "电脑熄屏", "關閉螢幕", "Apagar pantalla", "Éteindre l'écran", "Отключить экран", "Desligar tela", "Bildschirm ausschalten", "画面オフ", "화면 끄기");

            // Dialogs & Prompts
            Add("Dialog.SelectFile", "Select Program or File to Run", "选择要运行的程序或文件", "選擇要執行的程式或檔案", "Seleccionar programa o archivo para ejecutar", "Sélectionner le programme ou fichier à exécuter", "Выберите программу или файл для запуска", "Selecione o programa ou arquivo para executar", "Programm oder Datei zum Ausführen auswählen", "実行するプログラムまたはファイルを選択", "실행할 프로그램 또는 파일 선택");
            Add("Dialog.SelectFolder", "Select Folder as Target", "选择文件夹作为目标位置", "選擇資料夾作為目標位置", "Seleccionar carpeta de destino", "Sélectionner un dossier comme cible", "Выберите папку в качестве объекта", "Selecione a pasta de destino", "Ordner als Ziel auswählen", "リンク先フォルダを選択", "대상 위치로 폴더 선택");
            Add("Dialog.SelectParamFile", "Select Parameter File", "选择作为命令行参数传递的文件", "選擇作為命令列參數傳遞的檔案", "Seleccionar archivo de parámetros", "Sélectionner le fichier de paramètres", "Выберите файл параметров", "Selecione o arquivo de parâmetros", "Parameterdatei auswählen", "引数として渡すファイルを選択", "매개변수로 전달할 파일 선택");
            Add("Dialog.SelectWorkDir", "Select Working Directory", "选择起始工作目录", "選擇開始工作目錄", "Seleccionar directorio de trabajo", "Sélectionner le répertoire de travail", "Выберите рабочую папку", "Selecione a pasta de trabalho", "Arbeitsverzeichnis auswählen", "作業ディレクトリを選択", "작업 디렉터리 선택");
            Add("Dialog.SelectIconFile", "Select Icon File (.ico, .exe, .dll, .icl, .png)", "选择图标文件 (.ico, .exe, .dll, .icl, .png)", "選擇圖示檔案 (.ico, .exe, .dll, .icl, .png)", "Seleccionar archivo de icono (.ico, .exe, .dll, .icl, .png)", "Sélectionner un fichier d'icône (.ico, .exe, .dll, .icl, .png)", "Выберите файл значка (.ico, .exe, .dll, .icl, .png)", "Selecione o arquivo de ícone (.ico, .exe, .dll, .icl, .png)", "Symboldatei auswählen (.ico, .exe, .dll, .icl, .png)", "アイコンファイルを選択 (.ico, .exe, .dll, .icl, .png)", "아이콘 파일 선택 (.ico, .exe, .dll, .icl, .png)");
            Add("Dialog.Password.Title", "Password Protection - QuickLaunch", "密码保护 - QuickLaunch", "密碼保護 - QuickLaunch", "Protección con contraseña - QuickLaunch", "Protection par mot de passe - QuickLaunch", "Защита паролем - QuickLaunch", "Proteção por senha - QuickLaunch", "Passwortschutz - QuickLaunch", "パスワード保護 - QuickLaunch", "비밀번호 보호 - QuickLaunch");
            Add("Dialog.Password.Prompt", "Please enter protection password:", "请输入保护密码：", "請輸入保護密碼：", "Introduzca la contraseña de protección:", "Veuillez entrer le mot de passe de protection :", "Введите пароль защиты:", "Digite a senha de proteção:", "Bitte Schutzpasswort eingeben:", "保護パスワードを入力してください:", "보호 비밀번호를 입력하세요:");
            Add("Dialog.Password.Incorrect", "Incorrect password!", "密码不正确！", "密碼不正確！", "¡Contraseña incorrecta!", "Mot de passe incorrect !", "Неверный пароль!", "Senha incorreta!", "Falsches Passwort!", "パスワードが正しくありません！", "비밀번호가 올바르지 않습니다!");

            // Main Window Messages & Prompts
            Add("Msg.DynamicParamTitle", "Dynamic Parameter - {0}", "动态参数 - {0}", "動態參數 - {0}", "Parámetro dinámico - {0}", "Paramètre dynamique - {0}", "Динамический параметр - {0}", "Parâmetro dinâmico - {0}", "Dynamischer Parameter - {0}", "動的パラメータ - {0}", "동적 매개변수 - {0}");
            Add("Msg.DynamicParamPrompt", "Please enter value for dynamic parameter [?]:", "请输入动态参数 [?] 的内容：", "請輸入動態參數 [?] 的內容：", "Introduzca el valor del parámetro dinámico [?]:", "Veuillez saisir la valeur du paramètre dynamique [?] :", "Введите значение для параметра [?]:", "Digite o valor para o parâmetro dinâmico [?]:", "Bitte Wert für dynamischen Parameter [?] eingeben:", "動的パラメータ [?] の値を入力してください:", "동적 매개변수 [?]의 값을 입력하세요:");
            Add("Msg.DropFilesTitle", "Drop Files - QuickLaunch", "拖放文件 - QuickLaunch", "拖放檔案 - QuickLaunch", "Soltar archivos - QuickLaunch", "Dépôt de fichiers - QuickLaunch", "Перетаскивание файлов - QuickLaunch", "Soltar arquivos - QuickLaunch", "Dateien ablegen - QuickLaunch", "ファイルのドロップ - QuickLaunch", "파일 드롭 - QuickLaunch");
            Add("Msg.DropFilesPartial", "Processed {0} of {1} file(s).\n{2}", "已处理 {0}/{1} 个文件。\n{2}", "已處理 {0}/{1} 個檔案。\n{2}", "Se procesaron {0} de {1} archivo(s).\n{2}", "{0} fichier(s) sur {1} traité(s).\n{2}", "Обработано {0} из {1} файл(ов).\n{2}", "{0} de {1} arquivo(s) processado(s).\n{2}", "{0} von {1} Datei(en) verarbeitet.\n{2}", "{1} 個中 {0} 個のファイルを処理しました。\n{2}", "{1}개 중 {0}개 파일을 처리했습니다.\n{2}");
            Add("Pref.Group.DefaultName", "Group {0}", "群组 {0}", "群組 {0}", "Grupo {0}", "Groupe {0}", "Группа {0}", "Grupo {0}", "Gruppe {0}", "グループ {0}", "그룹 {0}");
            Add("Pref.General.StartupFailed", "Unable to write the startup entry (access to the Run registry key was denied).", "无法写入开机自启动项（注册表 Run 键访问被拒绝）。", "無法寫入開機自啟動項目（登錄檔 Run 鍵存取被拒絕）。", "No se pudo escribir la entrada de inicio (se denegó el acceso a la clave Run del registro).", "Impossible d'écrire l'entrée de démarrage (accès à la clé Run du registre refusé).", "Не удалось записать запись автозапуска (доступ к разделу реестра Run запрещён).", "Não foi possível gravar a entrada de inicialização (acesso à chave Run do registro negado).", "Der Autostart-Eintrag konnte nicht geschrieben werden (Zugriff auf den Registrierungsschlüssel Run verweigert).", "スタートアップ項目を書き込めません（レジストリの Run キーへのアクセスが拒否されました）。", "시작 항목을 쓸 수 없습니다(레지스트리 Run 키 접근이 거부됨).");
            Add("Pref.Common.WarningTitle", "Warning", "警告", "警告", "Advertencia", "Avertissement", "Предупреждение", "Aviso", "Warnung", "警告", "경고");
            Add("Msg.DropFilesConfirm", "Do you want to copy {0} dropped file(s) to folder \"{1}\"?\n\nClick [Yes] to copy, [No] to move, [Cancel] to abort.", "要将拖入的 {0} 个文件复制到文件夹“{1}”吗？\n\n点击【是】复制文件，点击【否】移动文件，点击【取消】中止。", "要將拖入的 {0} 個檔案複製到資料夾「{1}」嗎？\n\n按一下【是】複製檔案，按一下【否】移動檔案，按一下【取消】中止。", "¿Desea copiar {0} archivo(s) a la carpeta \"{1}\"?\n\nHaga clic en [Sí] para copiar, [No] para mover, [Cancelar] para cancelar.", "Voulez-vous copier {0} fichier(s) vers le dossier \"{1}\" ?\n\nCliquez sur [Oui] pour copier, [Non] pour déplacer, [Annuler] pour annuler.", "Скопировать {0} файл(ов) в папку «{1}»?\n\nНажмите [Да] для копирования, [Нет] для перемещения, [Отмена] для отмены.", "Deseja copiar {0} arquivo(s) para a pasta \"{1}\"?\n\nClique em [Sim] para copiar, [Não] para mover, [Cancelar] para cancelar.", "Möchten Sie {0} abgelegte Datei(en) in den Ordner \"{1}\" kopieren?\n\nKlicken Sie auf [Ja] zum Kopieren, [Nein] zum Verschieben, [Abbrechen] zum Abbrechen.", "ドロップされた {0} 個のファイルをフォルダ「{1}」にコピーしますか？\n\n【はい】でコピー、【いいえ】で移動、【キャンセル】で中止します。", "드롭된 {0}개의 파일을 \"{1}\" 폴더로 복사하시겠습니까?\n\n[예]를 클릭하면 복사, [아니요]를 클릭하면 이동, [취소]를 클릭하면 중단합니다.");
            Add("Msg.LaunchFailed", "Unable to launch \"{0}\":\nTarget: {1}\nReason: {2}", "无法启动“{0}”：\n目标：{1}\n原因：{2}", "無法啟動「{0}」：\n目標：{1}\n原因：{2}", "No se puede iniciar \"{0}\":\nRuta: {1}\nMotivo: {2}", "Impossible de lancer \"{0}\" :\nCible : {1}\nRaison : {2}", "Не удалось запустить «{0}»:\nОбъект: {1}\nПричина: {2}", "Não foi possível iniciar \"{0}\":\nDestino: {1}\nMotivo: {2}", "\"{0}\" kann nicht gestartet werden:\nZiel: {1}\nGrund: {2}", "「{0}」を起動できません:\nリンク先: {1}\n原因: {2}", "\"{0}\"을(를) 실행할 수 없습니다:\n대상: {1}\n원인: {2}");
            Add("Msg.SystemActionDefault", "System Action", "系统操作", "系統操作", "Acción del sistema", "Action système", "Системное действие", "Ação do sistema", "Systemaktion", "システム操作", "시스템 작업");
            Add("Msg.ConfirmSystemAction", "Are you sure you want to execute [{0}]?", "确定要执行【{0}】吗？", "確定要執行【{0}】嗎？", "¿Está seguro de que desea ejecutar [{0}]?", "Voulez-vous vraiment exécuter [{0}] ?", "Вы уверены, что хотите выполнить [{0}]?", "Tem certeza de que deseja executar [{0}]?", "Möchten Sie [{0}] wirklich ausführen?", "【{0}】を実行してもよろしいですか？", "[{0}] 작업을 실행하시겠습니까?");
            Add("Msg.ActionFailed", "Failed to execute action: ", "执行操作失败：", "執行操作失敗：", "Error al ejecutar la acción: ", "Échec de l'exécution de l'action : ", "Не удалось выполнить действие: ", "Falha ao executar ação: ", "Aktion konnte nicht ausgeführt werden: ", "操作の実行に失敗しました: ", "작업 실행 실패: ");
            Add("Msg.ConnectFailed", "Failed to establish network connection: ", "建立网络连接失败：", "建立網路連線失敗：", "Error al conectar a la red: ", "Échec de la connexion réseau : ", "Не удалось подключиться к сети: ", "Falha ao conectar à rede: ", "Netzwerkverbindung fehlgeschlagen: ", "ネットワーク接続に失敗しました: ", "네트워크 연결 실패: ");
            Add("Status.ScaleChanged", "UI Scale: {0}%", "界面缩放比例: {0}%", "介面縮放比例: {0}%", "Escala de interfaz: {0}%", "Échelle UI : {0}%", "Масштаб UI: {0}%", "Escala da UI: {0}%", "UI-Skalierung: {0}%", "表示倍率: {0}%", "UI 배율: {0}%");
            Add("Pref.Font.Summary", "Font Style:", "字体样式：", "字型樣式：", "Estilo de fuente:", "Style de police :", "Стиль шрифта:", "Estilo de fonte:", "Schriftstil:", "フォントスタイル:", "글꼴 스타일:");
        }
    }
}
