using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;

namespace TurboLaunchWin11
{
    public static class DwmHelper
    {
        [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        public static void ApplyWin11WindowAttributes(Window win, bool darkTheme)
        {
            try
            {
                IntPtr hwnd = new WindowInteropHelper(win).Handle;
                if (hwnd == IntPtr.Zero) return;
                int dark = darkTheme ? 1 : 0;
                DwmSetWindowAttribute(hwnd, 20, ref dark, sizeof(int));
                int corner = 2;
                DwmSetWindowAttribute(hwnd, 33, ref corner, sizeof(int));
            }
            catch { }
        }
    }

    public class ThemePalette
    {
        public string Name;
        public bool IsDark;
        public Brush WindowBg;
        public Brush WindowBorder;
        public Brush HeaderBg;
        public Brush CardBg;
        public Brush CardHoverBg;
        public Brush CardBorder;
        public Brush EmptySlotBg;
        public Brush EmptySlotBorder;
        public Brush PrimaryText;
        public Brush SecondaryText;
        public Brush SectionTitleBrush;
        public Brush AccentBrush;
        public Brush AccentText;
        public Brush StatusBarBg;
        public Brush InputBg;
        public Brush InputBorder;
        public Brush SecondaryBtnBg;
        public Brush SecondaryBtnText;
        public Brush MenuBg;
        public Brush MenuBorder;
        public Brush MenuText;
        public Brush MenuHover;
        public Brush MenuSeparator;

        private static Brush Hex(string hex)
        {
            var b = (SolidColorBrush)new BrushConverter().ConvertFromString(hex);
            b.Freeze();
            return b;
        }

        public static ThemePalette Get(string themeName)
        {
            switch (themeName)
            {
                case "FluentLight":
                    return new ThemePalette
                    {
                        Name = "FluentLight",
                        IsDark = false,
                        WindowBg = Hex("#F4F6F9"),
                        WindowBorder = Hex("#CBD5E1"),
                        HeaderBg = Hex("#E9EEF5"),
                        CardBg = Hex("#EDF1F7"),
                        CardHoverBg = Hex("#DCE7F3"),
                        CardBorder = Hex("#D5DFEC"),
                        EmptySlotBg = Hex("#EDF1F7"),
                        EmptySlotBorder = Hex("#D5DFEC"),
                        PrimaryText = Hex("#0F172A"),
                        SecondaryText = Hex("#475569"),
                        SectionTitleBrush = Hex("#1D4ED8"),
                        AccentBrush = Hex("#2563EB"),
                        AccentText = Hex("#FFFFFF"),
                        StatusBarBg = Hex("#E2E8F0"),
                        InputBg = Hex("#FFFFFF"),
                        InputBorder = Hex("#94A3B8"),
                        SecondaryBtnBg = Hex("#E2E8F0"),
                        SecondaryBtnText = Hex("#0F172A"),
                        MenuBg = Hex("#FCFDFE"),
                        MenuBorder = Hex("#CBD5E1"),
                        MenuText = Hex("#0F172A"),
                        MenuHover = Hex("#E2E8F0"),
                        MenuSeparator = Hex("#E2E8F0")
                    };
                case "MidnightGlass":
                    return new ThemePalette
                    {
                        Name = "MidnightGlass",
                        IsDark = true,
                        WindowBg = Hex("#0F172A"),
                        WindowBorder = Hex("#38BDF8"),
                        HeaderBg = Hex("#1E293B"),
                        CardBg = Hex("#141D30"),
                        CardHoverBg = Hex("#233350"),
                        CardBorder = Hex("#1F2C45"),
                        EmptySlotBg = Hex("#141D30"),
                        EmptySlotBorder = Hex("#1F2C45"),
                        PrimaryText = Hex("#F8FAFC"),
                        SecondaryText = Hex("#94A3B8"),
                        SectionTitleBrush = Hex("#38BDF8"),
                        AccentBrush = Hex("#0EA5E9"),
                        AccentText = Hex("#FFFFFF"),
                        StatusBarBg = Hex("#0B1120"),
                        InputBg = Hex("#1E293B"),
                        InputBorder = Hex("#475569"),
                        SecondaryBtnBg = Hex("#334155"),
                        SecondaryBtnText = Hex("#F8FAFC"),
                        MenuBg = Hex("#131C31"),
                        MenuBorder = Hex("#24324D"),
                        MenuText = Hex("#F8FAFC"),
                        MenuHover = Hex("#1E293B"),
                        MenuSeparator = Hex("#1E293B")
                    };
                case "ClassicRetro":
                    return new ThemePalette
                    {
                        Name = "ClassicRetro",
                        IsDark = false,
                        WindowBg = Hex("#F0F0F0"),
                        WindowBorder = Hex("#ACA899"),
                        HeaderBg = Hex("#D4D0C8"),
                        CardBg = Hex("#E6E4DC"),
                        CardHoverBg = Hex("#D8D5CC"),
                        CardBorder = Hex("#C6C3B6"),
                        EmptySlotBg = Hex("#E6E4DC"),
                        EmptySlotBorder = Hex("#C6C3B6"),
                        PrimaryText = Hex("#111827"),
                        SecondaryText = Hex("#374151"),
                        SectionTitleBrush = Hex("#0054E3"),
                        AccentBrush = Hex("#0054E3"),
                        AccentText = Hex("#FFFFFF"),
                        StatusBarBg = Hex("#E4E2DC"),
                        InputBg = Hex("#FFFFFF"),
                        InputBorder = Hex("#888888"),
                        SecondaryBtnBg = Hex("#DCD9D0"),
                        SecondaryBtnText = Hex("#111827"),
                        MenuBg = Hex("#F4F3EE"),
                        MenuBorder = Hex("#ACA899"),
                        MenuText = Hex("#111827"),
                        MenuHover = Hex("#D4D0C8"),
                        MenuSeparator = Hex("#D4D0C8")
                    };
                default: // FluentDark
                    return new ThemePalette
                    {
                        Name = "FluentDark",
                        IsDark = true,
                        WindowBg = Hex("#181A20"),
                        WindowBorder = Hex("#2E3440"),
                        HeaderBg = Hex("#1F232C"),
                        CardBg = Hex("#1E222A"),
                        CardHoverBg = Hex("#2D3442"),
                        CardBorder = Hex("#2A303D"),
                        EmptySlotBg = Hex("#1E222A"),
                        EmptySlotBorder = Hex("#2A303D"),
                        PrimaryText = Hex("#F3F4F6"),
                        SecondaryText = Hex("#9CA3AF"),
                        SectionTitleBrush = Hex("#60A5FA"),
                        AccentBrush = Hex("#3B82F6"),
                        AccentText = Hex("#FFFFFF"),
                        StatusBarBg = Hex("#14161B"),
                        InputBg = Hex("#282D38"),
                        InputBorder = Hex("#475569"),
                        SecondaryBtnBg = Hex("#334155"),
                        SecondaryBtnText = Hex("#FFFFFF"),
                        MenuBg = Hex("#1F232C"),
                        MenuBorder = Hex("#343B4A"),
                        MenuText = Hex("#F3F4F6"),
                        MenuHover = Hex("#323846"),
                        MenuSeparator = Hex("#2A303D")
                    };
            }
        }

        public static void ApplyToDialogWindow(Window win, ThemePalette t)
        {
            if (win == null || t == null) return;
            win.Background = t.WindowBg;
            win.Foreground = t.PrimaryText;
            DwmHelper.ApplyWin11WindowAttributes(win, t.IsDark);
            ApplyToElementRecursive(win.Content as DependencyObject, t);
        }

        public static void ApplyToElementRecursive(DependencyObject obj, ThemePalette t)
        {
            if (obj == null || t == null) return;

            string tag = (obj as FrameworkElement) != null ? ((obj as FrameworkElement).Tag as string) : null;

            if (obj is TabControl)
            {
                var tc = (TabControl)obj;
                tc.Background = t.CardBg;
                tc.BorderBrush = t.CardBorder;
                tc.Foreground = t.PrimaryText;
                foreach (object item in tc.Items)
                {
                    var ti = item as TabItem;
                    if (ti != null)
                    {
                        ti.Foreground = Brushes.Black;
                        ApplyToElementRecursive(ti.Content as DependencyObject, t);
                    }
                }
                return;
            }

            if (obj is Border)
            {
                var bd = (Border)obj;
                if (tag == "HeaderBox")
                {
                    bd.Background = t.HeaderBg;
                    bd.BorderBrush = t.CardBorder;
                }
                else if (tag == "CardBox" || tag == "PreviewBox")
                {
                    bd.Background = t.CardBg;
                    bd.BorderBrush = t.CardBorder;
                }
            }
            else if (obj is TextBlock)
            {
                var tb = (TextBlock)obj;
                if (tag == "SectionHeader")
                    tb.Foreground = t.SectionTitleBrush;
                else if (tag == "MutedText")
                    tb.Foreground = t.SecondaryText;
                else
                    tb.Foreground = t.PrimaryText;
            }
            else if (obj is CheckBox)
            {
                ((CheckBox)obj).Foreground = t.PrimaryText;
            }
            else if (obj is RadioButton)
            {
                ((RadioButton)obj).Foreground = t.PrimaryText;
            }
            else if (obj is TextBox)
            {
                var txt = (TextBox)obj;
                txt.Background = t.InputBg;
                txt.Foreground = t.PrimaryText;
                txt.BorderBrush = t.InputBorder;
                txt.CaretBrush = t.PrimaryText;
            }
            else if (obj is PasswordBox)
            {
                var pb = (PasswordBox)obj;
                pb.Background = t.InputBg;
                pb.Foreground = t.PrimaryText;
                pb.BorderBrush = t.InputBorder;
            }
            else if (obj is ListBox)
            {
                var lb = (ListBox)obj;
                lb.Background = t.InputBg;
                lb.Foreground = t.PrimaryText;
                lb.BorderBrush = t.InputBorder;
            }
            else if (obj is ComboBox)
            {
                var cb = (ComboBox)obj;
                cb.Foreground = Brushes.Black;
            }
            else if (obj is Button)
            {
                var btn = (Button)obj;
                if (tag == "PrimaryBtn")
                {
                    btn.Background = t.AccentBrush;
                    btn.Foreground = t.AccentText;
                }
                else if (tag == "DangerBtn")
                {
                    btn.Background = new SolidColorBrush(Color.FromRgb(220, 38, 38));
                    btn.Foreground = Brushes.White;
                }
                else
                {
                    btn.Background = t.SecondaryBtnBg;
                    btn.Foreground = t.SecondaryBtnText;
                    btn.BorderBrush = t.InputBorder;
                    btn.BorderThickness = new Thickness(1);
                }
            }

            if (obj is Panel)
            {
                var p = (Panel)obj;
                foreach (UIElement ch in p.Children)
                {
                    ApplyToElementRecursive(ch, t);
                }
            }
            else if (obj is Decorator)
            {
                var dec = (Decorator)obj;
                if (dec.Child != null)
                    ApplyToElementRecursive(dec.Child, t);
            }
        }
    }

    public static class InputBoxDialog
    {
        public static string Show(Window owner, TurboSettings settings, string title, string prompt, string defaultValue = "", bool isPassword = false)
        {
            ThemePalette theme = ThemePalette.Get(settings != null ? settings.ThemeName : "FluentDark");

            Window w = new Window
            {
                Title = title,
                Width = 400,
                Height = 185,
                WindowStartupLocation = owner != null ? WindowStartupLocation.CenterOwner : WindowStartupLocation.CenterScreen,
                Owner = owner,
                ResizeMode = ResizeMode.NoResize,
                WindowStyle = WindowStyle.SingleBorderWindow
            };
            w.SourceInitialized += (s, e) => DwmHelper.ApplyWin11WindowAttributes(w, theme.IsDark);

            Grid root = new Grid { Margin = new Thickness(16) };
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            TextBlock lbl = new TextBlock
            {
                Text = prompt,
                FontSize = 13,
                Margin = new Thickness(0, 0, 0, 10),
                TextWrapping = TextWrapping.Wrap
            };
            Grid.SetRow(lbl, 0);
            root.Children.Add(lbl);

            TextBox tb = null;
            PasswordBox pb = null;
            if (isPassword)
            {
                pb = new PasswordBox
                {
                    Password = defaultValue ?? "",
                    FontSize = 13,
                    Padding = new Thickness(8, 5, 8, 5)
                };
                Grid.SetRow(pb, 1);
                root.Children.Add(pb);
            }
            else
            {
                tb = new TextBox
                {
                    Text = defaultValue ?? "",
                    FontSize = 13,
                    Padding = new Thickness(8, 5, 8, 5)
                };
                Grid.SetRow(tb, 1);
                root.Children.Add(tb);
            }

            StackPanel sp = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Bottom
            };
            Button btnOk = new Button
            {
                Content = Loc.T("Common.OK", "确定"),
                Width = 84,
                Height = 30,
                IsDefault = true,
                Tag = "PrimaryBtn",
                Margin = new Thickness(0, 0, 8, 0),
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand
            };
            Button btnCancel = new Button
            {
                Content = Loc.T("Common.Cancel", "取消"),
                Width = 84,
                Height = 30,
                IsCancel = true,
                Cursor = Cursors.Hand
            };

            string result = null;
            btnOk.Click += (s, e) =>
            {
                result = isPassword ? pb.Password : tb.Text;
                w.DialogResult = true;
            };
            sp.Children.Add(btnOk);
            sp.Children.Add(btnCancel);
            Grid.SetRow(sp, 2);
            root.Children.Add(sp);

            w.Content = root;
            ThemePalette.ApplyToDialogWindow(w, theme);

            w.Loaded += (s, e) =>
            {
                if (isPassword) pb.Focus();
                else { tb.Focus(); tb.SelectAll(); }
            };
            return w.ShowDialog() == true ? result : null;
        }

        public static bool VerifyProtectionPassword(Window owner, TurboSettings settings, bool forClosing)
        {
            if (settings == null) return true;
            bool needCheck = forClosing ? settings.ProtectClosing : settings.ProtectChanges;
            if (!needCheck) return true;
            string phrase = settings.ProtectionPhrase ?? "";
            if (string.IsNullOrEmpty(phrase) || phrase == "<TL>") return true;

            string entered = Show(owner, settings, Loc.T("Dialog.Password.Title", "密码保护 - QuickLaunch"), Loc.T("Dialog.Password.Prompt", "请输入保护密码："), "", true);
            if (entered == null) return false;
            if (entered == phrase) return true;
            // Legacy registry format stored "<TL>" + password; only fall back when the stored phrase carries that prefix
            // and the user did not type it (otherwise a password that itself starts with <TL> would be matched by its suffix).
            if (phrase.StartsWith("<TL>", StringComparison.Ordinal) && !entered.StartsWith("<TL>", StringComparison.Ordinal) && ("<TL>" + entered) == phrase)
                return true;

            MessageBox.Show(owner, Loc.T("Dialog.Password.Incorrect", "密码不正确！"), "QuickLaunch", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
    }

    public class ButtonPropertiesDialog : Window
    {
        private readonly TurboSettings _settings;
        private int _currentButtonIndex;
        private readonly Action _onModified;
        private bool _isLoadingUI = false;
        private DispatcherTimer _iconPreviewTimer;

        private TextBlock _headerSlotLabel;
        private TabControl _typeTabs;

        private TextBox _txtCommand;
        private TextBox _txtParams;
        private TextBox _txtWorkDir;
        private TextBox _txtDesc;
        private TextBox _txtHotKey;
        private ComboBox _cmbWinStyle;
        private ComboBox _cmbPriority;
        private CheckBox _chkSepVM;
        private CheckBox _chkDropLaunch;
        private CheckBox _chkRunAsAdmin;
        private CheckBox _chkLaunchStartup;
        private CheckBox _chkCloseTL;

        private ComboBox _cmbAction;
        private CheckBox _chkConfirmAction;

        private TextBox _txtConnName;
        private TextBox _txtLogin;
        private PasswordBox _txtPassword;
        private CheckBox _chkProgress;
        private CheckBox _chkRedial;

        private Image _imgPreview;
        private TextBox _txtIconFile;
        private TextBox _txtIconIndex;
        private TextBlock _lblIconCount;

        public static string[] SystemActionNames
        {
            get { return Loc.GetSystemActionNames(); }
        }

        public static string[] SystemActionShortNames
        {
            get { return Loc.GetSystemActionShortNames(); }
        }

        public ButtonPropertiesDialog(Window owner, TurboSettings settings, int buttonIndex1Based, Action onModified)
        {
            Owner = owner;
            _settings = settings;
            _currentButtonIndex = buttonIndex1Based;
            _onModified = onModified;

            Title = Loc.T("BtnProp.Title", "按钮属性");
            this.Icon = IconHelper.AppIconBitmap;
            Width = 620;
            Height = 560;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ResizeMode = ResizeMode.NoResize;

            BuildUI();
            ThemePalette theme = ThemePalette.Get(_settings.ThemeName);
            SourceInitialized += (s, e) => DwmHelper.ApplyWin11WindowAttributes(this, theme.IsDark);
            ThemePalette.ApplyToDialogWindow(this, theme);
            LoadButtonToUI(_currentButtonIndex);
        }

        private void BuildUI()
        {
            Grid root = new Grid { Margin = new Thickness(16) };
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            Border topBar = new Border
            {
                Tag = "HeaderBox",
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(7),
                Padding = new Thickness(12, 7, 12, 7),
                Margin = new Thickness(0, 0, 0, 10)
            };
            DockPanel topDock = new DockPanel();
            StackPanel navBtns = new StackPanel { Orientation = Orientation.Horizontal };
            DockPanel.SetDock(navBtns, Dock.Right);

            Button btnPrev = CreateStyledButton(Loc.T("BtnProp.Prev", "◀ 上一个"), 96, 26, false);
            btnPrev.Margin = new Thickness(0, 0, 6, 0);
            btnPrev.Click += (s, e) =>
            {
                SaveCurrentFromUI();
                if (_currentButtonIndex > 1) _currentButtonIndex--;
                else _currentButtonIndex = _settings.TotalSlots;
                LoadButtonToUI(_currentButtonIndex);
            };

            Button btnNext = CreateStyledButton(Loc.T("BtnProp.Next", "下一个 ▶"), 96, 26, false);
            btnNext.Click += (s, e) =>
            {
                SaveCurrentFromUI();
                if (_currentButtonIndex < _settings.TotalSlots) _currentButtonIndex++;
                else _currentButtonIndex = 1;
                LoadButtonToUI(_currentButtonIndex);
            };
            navBtns.Children.Add(btnPrev);
            navBtns.Children.Add(btnNext);
            topDock.Children.Add(navBtns);

            _headerSlotLabel = new TextBlock
            {
                Tag = "SectionHeader",
                FontSize = 13.5,
                FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center
            };
            topDock.Children.Add(_headerSlotLabel);
            topBar.Child = topDock;
            Grid.SetRow(topBar, 0);
            root.Children.Add(topBar);

            _typeTabs = new TabControl
            {
                Margin = new Thickness(0, 0, 0, 10)
            };

            TabItem tabProg = new TabItem { Header = "  " + Loc.T("Menu.Launch", "运行程序") + "  ", Padding = new Thickness(10, 4, 10, 4) };
            Grid progGrid = new Grid { Margin = new Thickness(12) };
            for (int r = 0; r < 5; r++) progGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            progGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(118) });
            progGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            progGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            AddRowLabel(progGrid, 0, Loc.T("BtnProp.Command", "目标位置(&C):"));
            _txtCommand = CreateDarkTextBox();
            _txtCommand.AllowDrop = true;
            _txtCommand.PreviewDragOver += (s, e) => { e.Effects = DragDropEffects.Copy; e.Handled = true; };
            _txtCommand.Drop += (s, e) =>
            {
                if (e.Data.GetDataPresent(DataFormats.FileDrop))
                {
                    string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                    if (files != null && files.Length > 0) ApplyPickedCommandPath(files[0]);
                }
            };
            Grid.SetRow(_txtCommand, 0); Grid.SetColumn(_txtCommand, 1);
            progGrid.Children.Add(_txtCommand);

            StackPanel cmdBrowsePanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(6, 0, 0, 6) };
            Button btnBrowseFile = CreateStyledButton(Loc.T("BtnProp.BrowseFile", "浏览文件..."), 104, 26, false);
            btnBrowseFile.Margin = new Thickness(0, 0, 4, 0);
            btnBrowseFile.Click += (s, e) =>
            {
                OpenFileDialog ofd = new OpenFileDialog
                {
                    Title = Loc.T("Dialog.SelectFile", "选择要运行的程序或文件"),
                    Filter = "所有文件 (*.*)|*.*|可执行程序 (*.exe;*.bat;*.cmd)|*.exe;*.bat;*.cmd"
                };
                if (!string.IsNullOrWhiteSpace(_settings.DefaultFolderCommands) && Directory.Exists(_settings.DefaultFolderCommands))
                    ofd.InitialDirectory = _settings.DefaultFolderCommands;
                if (ofd.ShowDialog(this) == true) ApplyPickedCommandPath(ofd.FileName);
            };
            Button btnBrowseFolder = CreateStyledButton(Loc.T("BtnProp.BrowseFolder", "文件夹..."), 96, 26, false);
            btnBrowseFolder.Click += (s, e) =>
            {
                using (var fbd = new System.Windows.Forms.FolderBrowserDialog { Description = Loc.T("Dialog.SelectFolder", "选择文件夹作为目标位置") })
                {
                    if (!string.IsNullOrWhiteSpace(_settings.DefaultFolderCommands) && Directory.Exists(_settings.DefaultFolderCommands))
                        fbd.SelectedPath = _settings.DefaultFolderCommands;
                    if (fbd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                        ApplyPickedCommandPath(fbd.SelectedPath);
                }
            };
            cmdBrowsePanel.Children.Add(btnBrowseFile);
            cmdBrowsePanel.Children.Add(btnBrowseFolder);
            Grid.SetRow(cmdBrowsePanel, 0); Grid.SetColumn(cmdBrowsePanel, 2);
            progGrid.Children.Add(cmdBrowsePanel);

            AddRowLabel(progGrid, 1, Loc.T("BtnProp.Params", "参数(&P):"));
            _txtParams = CreateDarkTextBox();
            _txtParams.ToolTip = Loc.T("BtnProp.ParamsTip", "支持 [?] 动态参数占位符");
            Grid.SetRow(_txtParams, 1); Grid.SetColumn(_txtParams, 1);
            progGrid.Children.Add(_txtParams);

            Button btnParamBrowse = CreateStyledButton(Loc.T("BtnProp.BrowseParamFile", "选择参数文件..."), 124, 26, false);
            btnParamBrowse.Margin = new Thickness(6, 0, 0, 6);
            btnParamBrowse.Click += (s, e) =>
            {
                OpenFileDialog ofd = new OpenFileDialog { Title = Loc.T("Dialog.SelectParamFile", "选择作为命令行参数传递的文件"), Filter = "所有文件 (*.*)|*.*" };
                if (!string.IsNullOrWhiteSpace(_settings.DefaultFolderParameters) && Directory.Exists(_settings.DefaultFolderParameters))
                    ofd.InitialDirectory = _settings.DefaultFolderParameters;
                if (ofd.ShowDialog(this) == true)
                    _txtParams.Text = "\"" + ofd.FileName + "\"";
            };
            Grid.SetRow(btnParamBrowse, 1); Grid.SetColumn(btnParamBrowse, 2);
            progGrid.Children.Add(btnParamBrowse);

            AddRowLabel(progGrid, 2, Loc.T("BtnProp.WorkDir", "起始位置(&S):"));
            _txtWorkDir = CreateDarkTextBox();
            Grid.SetRow(_txtWorkDir, 2); Grid.SetColumn(_txtWorkDir, 1);
            progGrid.Children.Add(_txtWorkDir);

            Button btnWorkDir = CreateStyledButton(Loc.T("BtnProp.BrowseDir", "浏览目录..."), 124, 26, false);
            btnWorkDir.Margin = new Thickness(6, 0, 0, 6);
            btnWorkDir.Click += (s, e) =>
            {
                using (var fbd = new System.Windows.Forms.FolderBrowserDialog { Description = Loc.T("Dialog.SelectWorkDir", "选择起始工作目录") })
                {
                    if (fbd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                        _txtWorkDir.Text = fbd.SelectedPath;
                }
            };
            Grid.SetRow(btnWorkDir, 2); Grid.SetColumn(btnWorkDir, 2);
            progGrid.Children.Add(btnWorkDir);

            AddRowLabel(progGrid, 3, Loc.T("BtnProp.WinStyle", "窗口样式(&W):"));
            StackPanel stylePrioPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 2, 0, 6) };
            _cmbWinStyle = new ComboBox { Width = 120, Height = 26, Margin = new Thickness(0, 0, 18, 0) };
            _cmbWinStyle.Items.Add(Loc.T("BtnProp.WinStyle.Normal", "常规窗口"));
            _cmbWinStyle.Items.Add(Loc.T("BtnProp.WinStyle.Min", "最小化"));
            _cmbWinStyle.Items.Add(Loc.T("BtnProp.WinStyle.Max", "最大化"));
            _cmbWinStyle.Items.Add(Loc.T("BtnProp.WinStyle.Hidden", "隐藏"));
            stylePrioPanel.Children.Add(_cmbWinStyle);

            stylePrioPanel.Children.Add(new TextBlock { Text = Loc.T("BtnProp.Priority", "优先级(&O):"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) });
            _cmbPriority = new ComboBox { Width = 110, Height = 26 };
            _cmbPriority.Items.Add(Loc.T("BtnProp.Priority.Normal", "常规"));
            _cmbPriority.Items.Add(Loc.T("BtnProp.Priority.Low", "低"));
            _cmbPriority.Items.Add(Loc.T("BtnProp.Priority.High", "高"));
            stylePrioPanel.Children.Add(_cmbPriority);
            Grid.SetRow(stylePrioPanel, 3); Grid.SetColumn(stylePrioPanel, 1); Grid.SetColumnSpan(stylePrioPanel, 2);
            progGrid.Children.Add(stylePrioPanel);

            WrapPanel chkWrap = new WrapPanel { Margin = new Thickness(0, 4, 0, 0) };
            _chkSepVM = CreateDarkCheckBox(Loc.T("BtnProp.SepVM", "单独内存空间(&M)"));
            _chkDropLaunch = CreateDarkCheckBox(Loc.T("BtnProp.DropLaunch", "拖曳运行 / 拖曳文件(&R)"));
            _chkLaunchStartup = CreateDarkCheckBox(Loc.T("BtnProp.LaunchStartup", "启动时运行(&U)"));
            _chkCloseTL = CreateDarkCheckBox(Loc.T("BtnProp.CloseTL", "关闭 QuickLaunch(&T)"));
            _chkRunAsAdmin = CreateDarkCheckBox(Loc.T("BtnProp.RunAsAdmin", "使用其他帐户/管理员运行(&N)"));
            chkWrap.Children.Add(_chkSepVM);
            chkWrap.Children.Add(_chkDropLaunch);
            chkWrap.Children.Add(_chkLaunchStartup);
            chkWrap.Children.Add(_chkCloseTL);
            chkWrap.Children.Add(_chkRunAsAdmin);
            Grid.SetRow(chkWrap, 4); Grid.SetColumn(chkWrap, 1); Grid.SetColumnSpan(chkWrap, 2);
            progGrid.Children.Add(chkWrap);

            tabProg.Content = progGrid;
            _typeTabs.Items.Add(tabProg);

            TabItem tabAct = new TabItem { Header = "  " + Loc.T("Msg.SystemActionDefault", "执行操作") + "  ", Padding = new Thickness(10, 4, 10, 4) };
            StackPanel actPanel = new StackPanel { Margin = new Thickness(16) };
            actPanel.Children.Add(new TextBlock { Text = Loc.T("BtnProp.ActionLabel", "操作(&A):"), Margin = new Thickness(0, 0, 0, 8) });
            _cmbAction = new ComboBox { Height = 30, FontSize = 13, Margin = new Thickness(0, 0, 0, 14) };
            foreach (string actName in SystemActionNames) _cmbAction.Items.Add(actName);
            _cmbAction.SelectionChanged += (s, e) =>
            {
                if (_isLoadingUI) return;
                if (_typeTabs.SelectedIndex == 1 && _cmbAction.SelectedIndex >= 0 && _cmbAction.SelectedIndex < SystemActionShortNames.Length)
                {
                    if (string.IsNullOrWhiteSpace(_txtDesc.Text) || SystemActionShortNames.Contains(_txtDesc.Text))
                        _txtDesc.Text = SystemActionShortNames[_cmbAction.SelectedIndex];
                    UpdateIconPreview();
                }
            };
            actPanel.Children.Add(_cmbAction);
            _chkConfirmAction = CreateDarkCheckBox(Loc.T("BtnProp.ConfirmAction", "需要确认(&G) (执行操作前发出询问)"));
            actPanel.Children.Add(_chkConfirmAction);
            tabAct.Content = actPanel;
            _typeTabs.Items.Add(tabAct);

            TabItem tabNet = new TabItem { Header = Loc.T("BtnProp.Tab.Network", "  建立网络连接  "), Padding = new Thickness(10, 4, 10, 4) };
            Grid netGrid = new Grid { Margin = new Thickness(16) };
            for (int r = 0; r < 4; r++) netGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            netGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(86) });
            netGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            AddRowLabel(netGrid, 0, Loc.T("BtnProp.NetConn", "连接:"));
            _txtConnName = CreateDarkTextBox();
            Grid.SetRow(_txtConnName, 0); Grid.SetColumn(_txtConnName, 1);
            netGrid.Children.Add(_txtConnName);

            AddRowLabel(netGrid, 1, Loc.T("BtnProp.NetUser", "帐户:"));
            _txtLogin = CreateDarkTextBox();
            Grid.SetRow(_txtLogin, 1); Grid.SetColumn(_txtLogin, 1);
            netGrid.Children.Add(_txtLogin);

            AddRowLabel(netGrid, 2, Loc.T("BtnProp.NetPass", "密码:"));
            _txtPassword = new PasswordBox
            {
                Height = 26,
                Margin = new Thickness(0, 0, 0, 6)
            };
            Grid.SetRow(_txtPassword, 2); Grid.SetColumn(_txtPassword, 1);
            netGrid.Children.Add(_txtPassword);

            StackPanel netOpts = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 6, 0, 0) };
            _chkProgress = CreateDarkCheckBox(Loc.T("BtnProp.NetProgress", "显示进度(&W)"));
            _chkRedial = CreateDarkCheckBox(Loc.T("BtnProp.NetRedial", "断线重拨(&R)"));
            netOpts.Children.Add(_chkProgress);
            netOpts.Children.Add(_chkRedial);
            Grid.SetRow(netOpts, 3); Grid.SetColumn(netOpts, 1);
            netGrid.Children.Add(netOpts);

            tabNet.Content = netGrid;
            _typeTabs.Items.Add(tabNet);

            Grid.SetRow(_typeTabs, 1);
            root.Children.Add(_typeTabs);

            Border commonBorder = new Border
            {
                Tag = "CardBox",
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(7),
                Padding = new Thickness(12),
                Margin = new Thickness(0, 0, 0, 12)
            };
            Grid commonGrid = new Grid();
            commonGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            commonGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            commonGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(80) });
            commonGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            commonGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(118) });
            commonGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(170) });

            AddRowLabel(commonGrid, 0, Loc.T("BtnProp.Desc", "描述(&D):"));
            _txtDesc = CreateDarkTextBox();
            _txtDesc.Margin = new Thickness(0, 0, 10, 6);
            Grid.SetRow(_txtDesc, 0); Grid.SetColumn(_txtDesc, 1);
            commonGrid.Children.Add(_txtDesc);

            TextBlock lblHk = new TextBlock { Text = Loc.T("BtnProp.HotKey", "快捷键(&K):"), VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 0, 8, 6) };
            Grid.SetRow(lblHk, 0); Grid.SetColumn(lblHk, 2);
            commonGrid.Children.Add(lblHk);

            DockPanel hkDock = new DockPanel { Margin = new Thickness(0, 0, 0, 6) };
            Button btnClearHk = CreateStyledButton("×", 26, 26, false);
            DockPanel.SetDock(btnClearHk, Dock.Right);
            btnClearHk.Click += (s, e) => _txtHotKey.Text = "";
            _txtHotKey = CreateDarkTextBox();
            _txtHotKey.Margin = new Thickness(0, 0, 4, 0);
            _txtHotKey.IsReadOnly = true;
            _txtHotKey.PreviewKeyDown += OnHotKeyBoxKeyDown;
            hkDock.Children.Add(btnClearHk);
            hkDock.Children.Add(_txtHotKey);
            Grid.SetRow(hkDock, 0); Grid.SetColumn(hkDock, 3);
            commonGrid.Children.Add(hkDock);

            StackPanel iconRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 4, 0, 0) };
            Border iconBox = new Border
            {
                Tag = "PreviewBox",
                Width = 44,
                Height = 44,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(6),
                Margin = new Thickness(0, 0, 10, 0)
            };
            _imgPreview = new Image { Width = 32, Height = 32, Stretch = Stretch.Uniform };
            iconBox.Child = _imgPreview;
            iconRow.Children.Add(iconBox);

            StackPanel iconRight = new StackPanel { Width = 510 };
            DockPanel iconFileDock = new DockPanel { Margin = new Thickness(0, 0, 0, 4) };
            TextBlock lblIco = new TextBlock { Text = Loc.T("BtnProp.IconFile", "图标文件:"), Width = 118, VerticalAlignment = VerticalAlignment.Center };
            DockPanel.SetDock(lblIco, Dock.Left);
            Button btnPickIcon = CreateStyledButton(Loc.T("BtnProp.ChangeIcon", "更改(&I)..."), 86, 26, false);
            DockPanel.SetDock(btnPickIcon, Dock.Right);
            btnPickIcon.Margin = new Thickness(6, 0, 0, 0);
            btnPickIcon.Click += (s, e) =>
            {
                OpenFileDialog ofd = new OpenFileDialog
                {
                    Title = Loc.T("Dialog.SelectIconFile", "选择图标文件 (.ico, .exe, .dll, .icl, .png)"),
                    Filter = "图标文件 (*.ico;*.exe;*.dll;*.icl;*.png)|*.ico;*.exe;*.dll;*.icl;*.png|所有文件 (*.*)|*.*"
                };
                if (!string.IsNullOrWhiteSpace(_settings.DefaultFolderIcons) && Directory.Exists(_settings.DefaultFolderIcons))
                    ofd.InitialDirectory = _settings.DefaultFolderIcons;
                if (ofd.ShowDialog(this) == true)
                {
                    _txtIconFile.Text = ofd.FileName;
                    _txtIconIndex.Text = "0";
                    UpdateIconPreview();
                }
            };
            _txtIconFile = CreateDarkTextBox();
            _txtIconFile.Height = 26;
            _txtIconFile.Margin = new Thickness(0);
            _txtIconFile.TextChanged += (s, e) => UpdateIconPreview();
            iconFileDock.Children.Add(lblIco);
            iconFileDock.Children.Add(btnPickIcon);
            iconFileDock.Children.Add(_txtIconFile);
            iconRight.Children.Add(iconFileDock);

            StackPanel iconIdxPanel = new StackPanel { Orientation = Orientation.Horizontal };
            iconIdxPanel.Children.Add(new TextBlock { Text = Loc.T("BtnProp.IconIndex", "图标索引:"), Width = 118, VerticalAlignment = VerticalAlignment.Center });
            _txtIconIndex = CreateDarkTextBox();
            _txtIconIndex.Width = 50;
            _txtIconIndex.Height = 24;
            _txtIconIndex.Margin = new Thickness(0, 0, 6, 0);
            _txtIconIndex.Text = "0";
            _txtIconIndex.TextChanged += (s, e) => UpdateIconPreview();
            this.Closed += (s, e) => { if (_iconPreviewTimer != null) _iconPreviewTimer.Stop(); };
            iconIdxPanel.Children.Add(_txtIconIndex);

            Button btnIdxPrev = CreateStyledButton("-", 26, 24, false);
            btnIdxPrev.Margin = new Thickness(0, 0, 4, 0);
            btnIdxPrev.Click += (s, e) =>
            {
                int idx = 0; int.TryParse(_txtIconIndex.Text, out idx);
                if (idx > 0) _txtIconIndex.Text = (idx - 1).ToString();
            };
            Button btnIdxNext = CreateStyledButton("+", 26, 24, false);
            btnIdxNext.Margin = new Thickness(0, 0, 10, 0);
            btnIdxNext.Click += (s, e) =>
            {
                int idx = 0; int.TryParse(_txtIconIndex.Text, out idx);
                int cnt = IconHelper.GetIconCountInFile(_txtIconFile.Text);
                if (cnt <= 0 || idx < cnt - 1)
                    _txtIconIndex.Text = (idx + 1).ToString();
            };
            iconIdxPanel.Children.Add(btnIdxPrev);
            iconIdxPanel.Children.Add(btnIdxNext);

            _lblIconCount = new TextBlock { Tag = "MutedText", Text = "", VerticalAlignment = VerticalAlignment.Center };
            iconIdxPanel.Children.Add(_lblIconCount);

            iconRight.Children.Add(iconIdxPanel);
            iconRow.Children.Add(iconRight);

            Grid.SetRow(iconRow, 1); Grid.SetColumn(iconRow, 0); Grid.SetColumnSpan(iconRow, 4);
            commonGrid.Children.Add(iconRow);

            commonBorder.Child = commonGrid;
            Grid.SetRow(commonBorder, 2);
            root.Children.Add(commonBorder);

            DockPanel bottomBar = new DockPanel();
            Button btnClearSlot = CreateStyledButton(Loc.T("BtnProp.Clear", "清除按钮"), 108, 32, false);
            btnClearSlot.Tag = "DangerBtn";
            btnClearSlot.Click += (s, e) =>
            {
                ButtonConfig b = _settings.GetButton(_currentButtonIndex);
                b.Clear();
                RegistryStorage.SaveSingleButtonOnly(b);
                LoadButtonToUI(_currentButtonIndex);
                if (_onModified != null) _onModified();
            };
            DockPanel.SetDock(btnClearSlot, Dock.Left);
            bottomBar.Children.Add(btnClearSlot);

            StackPanel rightBtns = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            Button btnOk = CreateStyledButton(Loc.T("Common.OK", "确定"), 92, 32, true);
            btnOk.IsDefault = true;
            btnOk.Margin = new Thickness(0, 0, 8, 0);
            btnOk.Click += (s, e) =>
            {
                SaveCurrentFromUI();
                DialogResult = true;
            };
            Button btnCancel = CreateStyledButton(Loc.T("Common.Cancel", "取消"), 88, 32, false);
            btnCancel.IsCancel = true;
            rightBtns.Children.Add(btnOk);
            rightBtns.Children.Add(btnCancel);
            bottomBar.Children.Add(rightBtns);

            Grid.SetRow(bottomBar, 3);
            root.Children.Add(bottomBar);

            Content = root;
        }

        private void ApplyPickedCommandPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;
            if (_settings.DereferenceShortcutsOnDrop && path.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase))
            {
                string target, args, workDir, iconLoc, desc;
                ShortcutHelper.ResolveShortcut(path, out target, out args, out workDir, out iconLoc, out desc);
                _txtCommand.Text = target;
                if (!string.IsNullOrWhiteSpace(args)) _txtParams.Text = args;
                if (!string.IsNullOrWhiteSpace(workDir)) _txtWorkDir.Text = workDir;
                _txtDesc.Text = Path.GetFileNameWithoutExtension(path);

                string customIconFile; int customIconIdx;
                ShortcutHelper.ParseIconLocation(iconLoc, out customIconFile, out customIconIdx);
                if (!string.IsNullOrWhiteSpace(customIconFile) && File.Exists(customIconFile))
                {
                    _txtIconFile.Text = customIconFile;
                    _txtIconIndex.Text = customIconIdx.ToString();
                }
                else
                {
                    _txtIconFile.Text = target;
                    _txtIconIndex.Text = "0";
                }
            }
            else if (_settings.DereferenceShortcutsOnDrop && path.EndsWith(".url", StringComparison.OrdinalIgnoreCase))
            {
                string url, iconFile; int iconIndex;
                if (ShortcutHelper.ResolveInternetShortcut(path, out url, out iconFile, out iconIndex))
                {
                    _txtCommand.Text = url;
                    _txtIconFile.Text = !string.IsNullOrWhiteSpace(iconFile) ? iconFile : url;
                    _txtIconIndex.Text = iconIndex.ToString();
                    _txtDesc.Text = Path.GetFileNameWithoutExtension(path);
                }
                else
                {
                    _txtCommand.Text = path;
                    _txtIconFile.Text = path;
                    _txtIconIndex.Text = "0";
                    _txtDesc.Text = Path.GetFileNameWithoutExtension(path);
                }
            }
            else
            {
                _txtCommand.Text = path;
                if (File.Exists(path))
                {
                    _txtWorkDir.Text = Path.GetDirectoryName(path) ?? "";
                    _txtDesc.Text = Path.GetFileNameWithoutExtension(path);
                }
                else if (Directory.Exists(path))
                {
                    _txtDesc.Text = new DirectoryInfo(path).Name;
                }
                _txtIconFile.Text = path;
                _txtIconIndex.Text = "0";
            }
            UpdateIconPreview();
        }

        private void OnHotKeyBoxKeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = true;
            Key key = (e.Key == Key.System ? e.SystemKey : e.Key);
            if (key == Key.LeftCtrl || key == Key.RightCtrl ||
                key == Key.LeftAlt || key == Key.RightAlt ||
                key == Key.LeftShift || key == Key.RightShift ||
                key == Key.LWin || key == Key.RWin)
                return;
            if (key == Key.Back || key == Key.Delete || key == Key.Escape)
            {
                _txtHotKey.Text = "";
                return;
            }
            List<string> parts = new List<string>();
            if ((Keyboard.Modifiers & ModifierKeys.Control) != 0) parts.Add("Ctrl");
            if ((Keyboard.Modifiers & ModifierKeys.Alt) != 0) parts.Add("Alt");
            if ((Keyboard.Modifiers & ModifierKeys.Shift) != 0) parts.Add("Shift");
            parts.Add(key.ToString());
            _txtHotKey.Text = string.Join("+", parts);
        }

        private void LoadButtonToUI(int index1Based)
        {
            _isLoadingUI = true;
            try
            {
            LoadButtonToUIInner(index1Based);
            }
            finally { _isLoadingUI = false; }
        }

        private void LoadButtonToUIInner(int index1Based)
        {
            ButtonConfig b = _settings.GetButton(index1Based);
            int slotsPerGroup = Math.Max(1, _settings.Rows * _settings.Columns);
            int groupNum = ((index1Based - 1) / slotsPerGroup) + 1;
            int localSlot = ((index1Based - 1) % slotsPerGroup) + 1;

            _headerSlotLabel.Text = string.Format(Loc.T("BtnProp.SlotFormat", "群组 {0} ({1}) ，按钮 {2} [#{3:D4}]"),
                groupNum, _settings.GetGroupName(groupNum), localSlot, index1Based);

            if (b.Kind == -3) _typeTabs.SelectedIndex = 1;
            else if (b.Kind == -2) _typeTabs.SelectedIndex = 2;
            else _typeTabs.SelectedIndex = 0;

            _txtCommand.Text = b.Command ?? "";
            _txtParams.Text = b.Parameters ?? "";
            _txtWorkDir.Text = b.WorkingDir ?? "";
            _txtDesc.Text = b.Description ?? "";
            _txtHotKey.Text = b.HotKey ?? "";
            _cmbWinStyle.SelectedIndex = Math.Max(0, Math.Min(3, b.WindowStyle));
            _cmbPriority.SelectedIndex = Math.Max(0, Math.Min(2, b.Priority));
            _chkSepVM.IsChecked = b.SeparateMemorySpace;
            _chkDropLaunch.IsChecked = b.DropNLaunch;
            _chkRunAsAdmin.IsChecked = b.RunAsOtherUser;
            _chkLaunchStartup.IsChecked = b.LaunchOnStartup;
            _chkCloseTL.IsChecked = b.CloseQuickLaunch;

            _cmbAction.SelectedIndex = Math.Max(0, Math.Min(SystemActionNames.Length - 1, b.Action - 1));
            _chkConfirmAction.IsChecked = b.GetConfirmation;

            _txtConnName.Text = b.Connection ?? "";
            _txtLogin.Text = b.Login ?? "";
            _txtPassword.Password = b.Password ?? "";
            _chkProgress.IsChecked = b.Progress;
            _chkRedial.IsChecked = b.Redial;

            _txtIconFile.Text = b.IconFile ?? "";
            _txtIconIndex.Text = b.IconNumber.ToString();
            UpdateIconPreview();
        }

        private void UpdateIconPreview()
        {
            if (_iconPreviewTimer == null)
            {
                _iconPreviewTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(180) };
                _iconPreviewTimer.Tick += (s, e) => { _iconPreviewTimer.Stop(); UpdateIconPreviewNow(); };
            }
            _iconPreviewTimer.Stop();
            _iconPreviewTimer.Start();
        }

        private void UpdateIconPreviewNow()
        {
            if (_imgPreview == null || _txtIconFile == null) return;
            ButtonConfig temp = BuildTempConfigFromUI();
            if (!temp.Initialized && !string.IsNullOrWhiteSpace(temp.IconFile))
                temp.Initialized = true;
            ButtonIconStatus iconStatus = ButtonIconStatus.Valid;
            _imgPreview.Source = temp.Initialized ? IconHelper.GetButtonIconStatus(temp, out iconStatus) : null;

            string rawIcon = (_txtIconFile.Text ?? "").Trim().Trim('"');
            try { rawIcon = Environment.ExpandEnvironmentVariables(rawIcon); } catch { }
            int cnt = IconHelper.GetIconCountInFile(rawIcon);
            bool missing = (temp.Initialized && iconStatus == ButtonIconStatus.Missing);
            ThemePalette palette = ThemePalette.Get(_settings != null ? _settings.ThemeName : "FluentDark");
            if (missing)
            {
                _lblIconCount.Text = "/ 0  ⚠ " + Loc.T("BtnProp.IconInvalidShort", "图标失效");
                _lblIconCount.ToolTip = Loc.T("BtnProp.IconInvalid", "图标无效：未找到配置的图标/命令路径（显示红叉无效图标）。");
                _lblIconCount.Foreground = palette.IsDark ? new SolidColorBrush(Color.FromRgb(255, 107, 107)) : new SolidColorBrush(Color.FromRgb(198, 40, 40));
            }
            else
            {
                _lblIconCount.Text = cnt > 0 ? string.Format("/ {0}", cnt) : "/ 0";
                _lblIconCount.ToolTip = null;
                _lblIconCount.Foreground = palette.SecondaryText;
            }
        }

        private ButtonConfig BuildTempConfigFromUI()
        {
            ButtonConfig b = new ButtonConfig { Index = _currentButtonIndex };
            if (_typeTabs.SelectedIndex == 1) b.Kind = -3;
            else if (_typeTabs.SelectedIndex == 2) b.Kind = -2;
            else b.Kind = -1;

            b.Command = (_txtCommand.Text ?? "").Trim();
            b.Parameters = (_txtParams.Text ?? "").Trim();
            b.WorkingDir = (_txtWorkDir.Text ?? "").Trim();
            b.Description = (_txtDesc.Text ?? "").Trim();
            b.HotKey = (_txtHotKey.Text ?? "").Trim();
            b.WindowStyle = Math.Max(0, _cmbWinStyle.SelectedIndex);
            b.Priority = Math.Max(0, _cmbPriority.SelectedIndex);
            b.SeparateMemorySpace = _chkSepVM.IsChecked == true;
            b.DropNLaunch = _chkDropLaunch.IsChecked == true;
            b.RunAsOtherUser = _chkRunAsAdmin.IsChecked == true;
            b.LaunchOnStartup = _chkLaunchStartup.IsChecked == true;
            b.CloseQuickLaunch = _chkCloseTL.IsChecked == true;

            b.Action = Math.Max(1, _cmbAction.SelectedIndex + 1);
            b.GetConfirmation = _chkConfirmAction.IsChecked == true;

            b.Connection = (_txtConnName.Text ?? "").Trim();
            b.Login = (_txtLogin.Text ?? "").Trim();
            b.Password = _txtPassword.Password ?? "";
            b.Progress = _chkProgress.IsChecked == true;
            b.Redial = _chkRedial.IsChecked == true;

            b.IconFile = (_txtIconFile.Text ?? "").Trim();
            int icoNum = 0;
            int.TryParse(_txtIconIndex.Text, out icoNum);
            b.IconNumber = Math.Max(0, icoNum);

            b.Initialized = (b.Kind == -3) ||
                            (b.Kind == -2 && !string.IsNullOrWhiteSpace(b.Connection)) ||
                            (b.Kind == -1 && !string.IsNullOrWhiteSpace(b.Command));

            if (b.Initialized && string.IsNullOrWhiteSpace(b.Description))
            {
                if (b.Kind == -3 && b.Action >= 1 && b.Action <= SystemActionShortNames.Length)
                    b.Description = SystemActionShortNames[b.Action - 1];
                else if (b.Kind == -2)
                    b.Description = b.Connection;
                else
                    b.Description = Path.GetFileNameWithoutExtension(b.Command);
            }
            return b;
        }

        private void SaveCurrentFromUI()
        {
            ButtonConfig updated = BuildTempConfigFromUI();
            if (!string.IsNullOrWhiteSpace(updated.HotKey))
            {
                // Resolve duplicate hotkey on other buttons explicitly instead of silently clearing it.
                for (int i = 1; i <= _settings.TotalSlots; i++)
                {
                    if (i != _currentButtonIndex)
                    {
                        ButtonConfig other = _settings.GetButton(i);
                        if (other.Initialized && string.Equals(other.HotKey, updated.HotKey, StringComparison.OrdinalIgnoreCase))
                        {
                            string desc = string.IsNullOrEmpty(other.Description) ? "-" : other.Description;
                            MessageBoxResult choice = System.Windows.MessageBox.Show(this,
                                string.Format(Loc.T("BtnProp.HotKeyConflict", "快捷键 {0} 已被按钮 #{1}（{2}）使用。\n\n【是】= 转移到当前按钮（并清空该按钮的快捷键）\n【否】= 保留给该按钮（并清空当前按钮的快捷键）"), updated.HotKey, i, desc),
                                Loc.T("BtnProp.HotKeyTitle", "快捷键冲突"), MessageBoxButton.YesNo, MessageBoxImage.Warning);
                            if (choice == MessageBoxResult.Yes)
                            {
                                other.HotKey = "";
                                RegistryStorage.SaveSingleButtonOnly(other);
                            }
                            else
                            {
                                updated.HotKey = "";
                            }
                        }
                    }
                }
            }
            _settings.Buttons[_currentButtonIndex] = updated;
            RegistryStorage.SaveSingleButtonOnly(updated);
            if (_onModified != null) _onModified();
        }

        private static void AddRowLabel(Grid g, int row, string text)
        {
            TextBlock tb = new TextBlock
            {
                Text = text,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 8, 6)
            };
            Grid.SetRow(tb, row);
            Grid.SetColumn(tb, 0);
            g.Children.Add(tb);
        }

        internal static TextBox CreateDarkTextBox()
        {
            return new TextBox
            {
                Height = 26,
                Padding = new Thickness(6, 2, 6, 2),
                Margin = new Thickness(0, 0, 0, 6)
            };
        }

        internal static CheckBox CreateDarkCheckBox(string text)
        {
            return new CheckBox
            {
                Content = text,
                Margin = new Thickness(0, 4, 16, 4),
                VerticalContentAlignment = VerticalAlignment.Center
            };
        }

        internal static Button CreateStyledButton(string text, double width, double height, bool primary)
        {
            return new Button
            {
                Content = text,
                Width = width,
                Height = height,
                Tag = primary ? "PrimaryBtn" : "SecondaryBtn",
                BorderThickness = new Thickness(primary ? 0 : 1),
                Cursor = Cursors.Hand
            };
        }
    }

    public class PreferencesDialog : Window
    {
        private readonly TurboSettings _settings;
        private readonly Action _onApply;
        private bool _isLoadingUI = false;
        private TabControl _tabControl;

        private ComboBox _cmbLanguage;
        private CheckBox _chkAlwaysOnTop;
        private CheckBox _chkDerefLnk;
        private CheckBox _chkInhibitClose;
        private CheckBox _chkInhibitMin;
        private CheckBox _chkInhibitMove;
        private CheckBox _chkSnapEdge;
        private CheckBox _chkIgnoreBlank;
        private CheckBox _chkPreventDbl;
        private TextBox _txtGlobalHotKey;
        private CheckBox _chkHotKeyMouse;
        private CheckBox _chkRunAtStartup;
        private CheckBox _chkProcessStartup;

        private ComboBox _cmbTitleBar;
        private TextBox _txtTitleText;
        private CheckBox _chkToolTips;
        private CheckBox _chkStatusBar;
        private CheckBox _chkCaptions;
        private ComboBox _cmbAutoMin;
        private ComboBox _cmbClock;
        private CheckBox _chkLongTime;
        private CheckBox _chkLongDate;
        private CheckBox _chkShowInTaskBar;
        private Slider _sliderOpacity;
        private TextBlock _lblOpacityVal;
        private ComboBox _cmbMonitor;
        private Slider _sliderUIScale;
        private TextBlock _lblUIScaleVal;
        private ComboBox _cmbTheme;

        private TextBox _txtRows;
        private TextBox _txtCols;
        private TextBox _txtGroups;
        private ComboBox _cmbIconSize;
        private TextBox _txtSpacing;
        private CheckBox _chkFlatButtons;
        private ListBox _lstGroups;
        private RadioButton _rbUseTabs;
        private RadioButton _rbUseSpinner;
        private ComboBox _cmbTabStyle;
        private ComboBox _cmbNavLoc;

        private ListBox _lstFontTargets;
        private TextBlock _lblFontSummary;
        private TextBlock _txtFontPreview;
        private FontSetting _editStatusFont;
        private FontSetting _editCaptionFont;
        private FontSetting _editGroupFont;

        private ListBox _lstSoundEvents;
        private RadioButton _rbSoundNone;
        private RadioButton _rbSoundDefault;
        private RadioButton _rbSoundCustom;
        private TextBox _txtSoundFile;
        private bool _updatingSoundUI;

        private ListBox _lstFolderItems;
        private RadioButton _rbFolderDefault;
        private RadioButton _rbFolderCustom;
        private TextBox _txtFolderPath;
        private string[] _editFolders = new string[5];
        private bool _updatingFolderUI;

        private TextBox _txtRedialTimeout;
        private TextBox _txtRedialMax;

        private PasswordBox _txtProtPw1;
        private PasswordBox _txtProtPw2;
        private CheckBox _chkProtChanges;
        private CheckBox _chkProtKeepMenus;
        private CheckBox _chkProtKeepDrag;
        private CheckBox _chkProtClosing;

        private TurboSettings _backupOnOpen;
        private bool _runAtStartupOnOpen = false;
        private bool _dirtyLive = false;
        private string _selectedLanguageTag = "auto";
        private bool _restoringOnClose = false;

        public PreferencesDialog(Window owner, TurboSettings settings, Action onApply)
        {
            Owner = owner;
            _settings = settings;
            _onApply = onApply;
            _backupOnOpen = SnapshotSettings(settings);

            Title = Loc.T("Pref.Title", "QuickLaunch 参数设置");
            Width = 650;
            Height = 560;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ResizeMode = ResizeMode.NoResize;

            BuildUI();
            LoadFromSettings();

            ThemePalette theme = ThemePalette.Get(_settings.ThemeName);
            SourceInitialized += (s, e) => DwmHelper.ApplyWin11WindowAttributes(this, theme.IsDark);
            ThemePalette.ApplyToDialogWindow(this, theme);
            this.Closed += (s, e) =>
            {
                // Cancel/close without OK/Apply: discard everything the dialog touched on the shared settings object
                // (live theme preview, TempSaveUIState on language switch, auto-applied theme, group rename/swap edits).
                if (_restoringOnClose) return;
                _restoringOnClose = true;
                try
                {
                    if (_dirtyLive && _backupOnOpen != null && _settings != null)
                    {
                        // _backupOnOpen always mirrors the last committed state (opening state, or the state at the last OK/Apply).
                        // Anything written to the shared settings after that (live theme preview, TempSaveUIState on language switch,
                        // group rename/swap) is discarded here unless it was committed.
                        CopyAllSettings(_backupOnOpen, _settings);
                        _settings.Language = _backupOnOpen.Language;
                        // Undo a language preview (Loc is global and was switched live by the language combo)
                        try { Loc.Initialize(string.IsNullOrEmpty(_settings.Language) ? "auto" : _settings.Language); } catch { }
                        if (_onApply != null) _onApply();
                    }
                }
                finally { _restoringOnClose = false; }
            };
        }

        private static TurboSettings SnapshotSettings(TurboSettings src)
        {
            if (src == null) return null;
            TurboSettings snap = new TurboSettings();
            CopyAllSettings(src, snap);
            snap.Language = src.Language;
            return snap;
        }

        private void CommitFromBackup()
        {
            _dirtyLive = false;
            if (_backupOnOpen != null && _settings != null)
            {
                CopyAllSettings(_settings, _backupOnOpen);
                _backupOnOpen.Language = _settings.Language;
            }
        }

        private string GetSelectedThemeName()
        {
            switch (_cmbTheme.SelectedIndex)
            {
                case 1: return "FluentLight";
                case 2: return "MidnightGlass";
                case 3: return "ClassicRetro";
                default: return "FluentDark";
            }
        }

        private void RebuildPreferencesUI()
        {
            int curTab = _tabControl != null ? _tabControl.SelectedIndex : 0;
            // Keep the pending (uncommitted) language selection across the rebuild; LoadFromSettings would otherwise
            // reset it to the persisted settings language.
            string pendingLang = _selectedLanguageTag;
            Title = Loc.T("Pref.Title", "QuickLaunch 参数设置");
            BuildUI();
            LoadFromSettings();
            if (!string.IsNullOrEmpty(pendingLang))
            {
                _selectedLanguageTag = pendingLang;
                if (_cmbLanguage != null)
                {
                    for (int i = 0; i < _cmbLanguage.Items.Count; i++)
                    {
                        var item = _cmbLanguage.Items[i] as ComboBoxItem;
                        if (item != null && string.Equals(item.Tag as string, pendingLang, StringComparison.OrdinalIgnoreCase)) { _cmbLanguage.SelectedIndex = i; break; }
                    }
                }
            }
            if (_tabControl != null && curTab >= 0 && curTab < _tabControl.Items.Count)
            {
                _tabControl.SelectedIndex = curTab;
            }
            ThemePalette.ApplyToDialogWindow(this, ThemePalette.Get(_settings.ThemeName));
        }

        private void TempSaveUIState()
        {
            if (_isLoadingUI) return;
            int rows = _settings.Rows, cols = _settings.Columns, grps = _settings.Groups, sp = _settings.ButtonSpacing, icoSz = _settings.IconSize;
            if (_txtRows != null) int.TryParse(_txtRows.Text, out rows);
            if (_txtCols != null) int.TryParse(_txtCols.Text, out cols);
            if (_txtGroups != null) int.TryParse(_txtGroups.Text, out grps);
            if (_cmbIconSize != null) int.TryParse(_cmbIconSize.Text, out icoSz);
            if (_txtSpacing != null) int.TryParse(_txtSpacing.Text, out sp);

            _settings.Rows = Math.Max(1, Math.Min(15, rows));
            _settings.Columns = Math.Max(1, Math.Min(25, cols));
            _settings.Groups = Math.Max(1, Math.Min(25, grps));
            _settings.IconSize = Math.Max(16, Math.Min(64, icoSz));
            _settings.ButtonSpacing = Math.Max(0, Math.Min(16, sp));
            if (_chkFlatButtons != null) _settings.FlatButtons = _chkFlatButtons.IsChecked == true;

            if (_chkAlwaysOnTop != null) _settings.AlwaysOnTop = _chkAlwaysOnTop.IsChecked == true;
            if (_chkDerefLnk != null) _settings.DereferenceShortcutsOnDrop = _chkDerefLnk.IsChecked == true;
            if (_chkInhibitClose != null) _settings.InhibitClose = _chkInhibitClose.IsChecked == true;
            if (_chkInhibitMin != null) _settings.InhibitMinimize = _chkInhibitMin.IsChecked == true;
            if (_chkInhibitMove != null) _settings.InhibitMove = _chkInhibitMove.IsChecked == true;
            if (_chkSnapEdge != null) _settings.SnapToScreenEdge = _chkSnapEdge.IsChecked == true;
            if (_chkIgnoreBlank != null) _settings.IgnoreBlankClicks = _chkIgnoreBlank.IsChecked == true;
            if (_chkPreventDbl != null) _settings.PreventDoubleRuns = _chkPreventDbl.IsChecked == true;
            if (_txtGlobalHotKey != null) _settings.GlobalHotKey = (_txtGlobalHotKey.Text ?? "").Trim();
            if (_chkHotKeyMouse != null) _settings.GlobalHotKeyCenterToMouse = _chkHotKeyMouse.IsChecked == true;
            if (_chkProcessStartup != null) _settings.ProcessStartupButtons = _chkProcessStartup.IsChecked == true;

            if (_cmbTitleBar != null) _settings.TitleBar = Math.Max(0, _cmbTitleBar.SelectedIndex);
            if (_txtTitleText != null && !string.IsNullOrWhiteSpace(_txtTitleText.Text)) _settings.TitleText = _txtTitleText.Text.Trim();
            if (_chkToolTips != null) _settings.ShowToolTips = _chkToolTips.IsChecked == true;
            if (_chkStatusBar != null) _settings.ShowStatusBar = _chkStatusBar.IsChecked == true;
            if (_chkCaptions != null) _settings.ShowButtonCaptions = _chkCaptions.IsChecked == true;
            if (_cmbAutoMin != null) _settings.AutoMinimizeOrRollup = Math.Max(0, _cmbAutoMin.SelectedIndex);
            if (_cmbClock != null) _settings.ClockType = Math.Max(0, _cmbClock.SelectedIndex);
            if (_chkLongTime != null) _settings.UseLongTime = _chkLongTime.IsChecked == true;
            if (_chkLongDate != null) _settings.UseLongDate = _chkLongDate.IsChecked == true;
            if (_chkShowInTaskBar != null) _settings.ShowInTaskBar = _chkShowInTaskBar.IsChecked == true;
            if (_sliderOpacity != null) _settings.Transparency = (int)Math.Round(_sliderOpacity.Value);
            if (_sliderUIScale != null) _settings.UIScalePercent = (int)Math.Round(_sliderUIScale.Value);
            if (_cmbMonitor != null) _settings.PreferredMonitor = Math.Max(1, _cmbMonitor.SelectedIndex + 1);
            if (_rbUseSpinner != null) _settings.UseGroupSpinnerInsteadOfIndexTabs = (_rbUseSpinner.IsChecked == true);
            if (_cmbTabStyle != null) _settings.IndexTabStyle = Math.Max(0, _cmbTabStyle.SelectedIndex);
            if (_cmbNavLoc != null) _settings.GroupNavLocation = Math.Max(0, _cmbNavLoc.SelectedIndex);

            SaveSelectedSoundEventFromUI();
            SaveSelectedFolderFromUI();

            if (_editFolders[0] != null) _settings.DefaultFolderCommands = _editFolders[0];
            if (_editFolders[1] != null) _settings.DefaultFolderParameters = _editFolders[1];
            if (_editFolders[2] != null) _settings.DefaultFolderIcons = _editFolders[2];
            if (_editFolders[3] != null) _settings.DefaultFolderSounds = _editFolders[3];
            if (_editFolders[4] != null) _settings.DefaultFolderBackups = _editFolders[4];

            int rTimeout = 5, rMax = 10;
            if (_txtRedialTimeout != null) int.TryParse(_txtRedialTimeout.Text, out rTimeout);
            if (_txtRedialMax != null) int.TryParse(_txtRedialMax.Text, out rMax);
            _settings.DUNRedialTimeout = Math.Max(0, rTimeout);
            _settings.DUNRedialMaximum = Math.Max(0, rMax);

            if (_txtProtPw1 != null) _settings.ProtectionPhrase = _txtProtPw1.Password ?? "";
            if (_chkProtChanges != null) _settings.ProtectChanges = _chkProtChanges.IsChecked == true;
            if (_chkProtKeepMenus != null) _settings.ProtectionKeepMenus = _chkProtKeepMenus.IsChecked == true;
            if (_chkProtKeepDrag != null) _settings.ProtectionKeepDragDrop = _chkProtKeepDrag.IsChecked == true;
            if (_chkProtClosing != null) _settings.ProtectClosing = _chkProtClosing.IsChecked == true;
        }

        private void BuildUI()
        {
            Grid root = new Grid { Margin = new Thickness(16) };
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            _tabControl = new TabControl
            {
                Margin = new Thickness(0, 0, 0, 12)
            };

            _tabControl.Items.Add(BuildTabGeneral());
            _tabControl.Items.Add(BuildTabAppearance());
            _tabControl.Items.Add(BuildTabButtonsGroups());
            _tabControl.Items.Add(BuildTabFonts());
            _tabControl.Items.Add(BuildTabSounds());
            _tabControl.Items.Add(BuildTabFolders());
            _tabControl.Items.Add(BuildTabNetwork());
            _tabControl.Items.Add(BuildTabProtection());

            Grid.SetRow(_tabControl, 0);
            root.Children.Add(_tabControl);

            StackPanel bottomBtns = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            Button btnOk = ButtonPropertiesDialog.CreateStyledButton(Loc.T("Common.OK", "确定"), 96, 32, true);
            btnOk.IsDefault = true;
            btnOk.Margin = new Thickness(0, 0, 8, 0);
            btnOk.Click += (s, e) =>
            {
                if (!SaveToSettings()) return;
                RegistryStorage.SaveToRegistry(_settings);
                CommitFromBackup();
                if (_onApply != null) _onApply();
                DialogResult = true;
            };
            Button btnApply = ButtonPropertiesDialog.CreateStyledButton(Loc.T("Common.Apply", "应用(&A)"), 96, 32, false);
            btnApply.Margin = new Thickness(0, 0, 8, 0);
            btnApply.Click += (s, e) =>
            {
                if (!SaveToSettings()) return;
                RegistryStorage.SaveToRegistry(_settings);
                CommitFromBackup();
                ThemePalette.ApplyToDialogWindow(this, ThemePalette.Get(_settings.ThemeName));
                if (_onApply != null) _onApply();
                bool prevLoading = _isLoadingUI;
                _isLoadingUI = true;
                try
                {
                    _txtRows.Text = _settings.Rows.ToString();
                    _txtCols.Text = _settings.Columns.ToString();
                    _txtGroups.Text = _settings.Groups.ToString();
                }
                finally { _isLoadingUI = prevLoading; }
            };
            Button btnCancel = ButtonPropertiesDialog.CreateStyledButton(Loc.T("Common.Cancel", "取消"), 90, 32, false);
            btnCancel.IsCancel = true;
            bottomBtns.Children.Add(btnOk);
            bottomBtns.Children.Add(btnApply);
            bottomBtns.Children.Add(btnCancel);
            Grid.SetRow(bottomBtns, 1);
            root.Children.Add(bottomBtns);

            Content = root;
        }

        private TabItem BuildTabGeneral()
        {
            TabItem tab = new TabItem { Header = Loc.T("Pref.Tab.General", " 常规 "), Padding = new Thickness(8, 4, 8, 4) };
            Grid g = new Grid { Margin = new Thickness(14) };
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            StackPanel leftCol = new StackPanel { Margin = new Thickness(0, 0, 12, 0) };
            leftCol.Children.Add(CreateSectionHeader(Loc.T("Pref.Section.GeneralOptions", "常规选项")));
            _chkAlwaysOnTop = ButtonPropertiesDialog.CreateDarkCheckBox(Loc.T("Pref.General.AlwaysOnTop", "总在最前(&T)"));
            _chkDerefLnk = ButtonPropertiesDialog.CreateDarkCheckBox(Loc.T("Pref.General.ResolveLnk", "分析拖拽快捷方式(&V)"));
            _chkInhibitClose = ButtonPropertiesDialog.CreateDarkCheckBox(Loc.T("Pref.Prot.InhibitClose", "禁用关闭按钮(&I)"));
            _chkInhibitMin = ButtonPropertiesDialog.CreateDarkCheckBox(Loc.T("Pref.Prot.InhibitMin", "禁止最小化(&Z) (按住 Ctrl 可最小化)"));
            _chkInhibitMove = ButtonPropertiesDialog.CreateDarkCheckBox(Loc.T("Pref.Prot.InhibitMove", "禁止移动(&N) (按住 Ctrl 可移动)"));
            _chkSnapEdge = ButtonPropertiesDialog.CreateDarkCheckBox(Loc.T("Pref.General.SnapToEdge", "禁止移出屏幕 / 贴靠屏幕边缘(&A)"));
            _chkIgnoreBlank = ButtonPropertiesDialog.CreateDarkCheckBox(Loc.T("Pref.General.IgnoreBlank", "忽略点击空白按钮(&O)"));
            _chkPreventDbl = ButtonPropertiesDialog.CreateDarkCheckBox(Loc.T("Pref.General.SingleInstance", "防止多次运行(&D)"));
            leftCol.Children.Add(_chkAlwaysOnTop);
            leftCol.Children.Add(_chkDerefLnk);
            leftCol.Children.Add(_chkInhibitClose);
            leftCol.Children.Add(_chkInhibitMin);
            leftCol.Children.Add(_chkInhibitMove);
            leftCol.Children.Add(_chkSnapEdge);
            leftCol.Children.Add(_chkIgnoreBlank);
            leftCol.Children.Add(_chkPreventDbl);
            Grid.SetColumn(leftCol, 0);
            g.Children.Add(leftCol);

            StackPanel rightCol = new StackPanel();
            rightCol.Children.Add(CreateSectionHeader(Loc.T("Pref.Section.HotKey", "QuickLaunch 快捷键(&K)")));
            DockPanel hkDock = new DockPanel { Margin = new Thickness(0, 0, 0, 6) };
            Button btnClearHk = ButtonPropertiesDialog.CreateStyledButton(Loc.T("Common.Clear", "清除(&C)"), 64, 26, false);
            DockPanel.SetDock(btnClearHk, Dock.Right);
            btnClearHk.Margin = new Thickness(6, 0, 0, 0);
            _txtGlobalHotKey = ButtonPropertiesDialog.CreateDarkTextBox();
            _txtGlobalHotKey.Margin = new Thickness(0);
            _txtGlobalHotKey.IsReadOnly = true;
            btnClearHk.Click += (s, e) => _txtGlobalHotKey.Text = "";
            _txtGlobalHotKey.PreviewKeyDown += (s, e) =>
            {
                e.Handled = true;
                Key key = (e.Key == Key.System ? e.SystemKey : e.Key);
                if (key == Key.LeftCtrl || key == Key.RightCtrl || key == Key.LeftAlt || key == Key.RightAlt || key == Key.LeftShift || key == Key.RightShift) return;
                if (key == Key.Escape || key == Key.Delete || key == Key.Back) { _txtGlobalHotKey.Text = ""; return; }
                List<string> mods = new List<string>();
                if ((Keyboard.Modifiers & ModifierKeys.Control) != 0) mods.Add("Ctrl");
                if ((Keyboard.Modifiers & ModifierKeys.Alt) != 0) mods.Add("Alt");
                if ((Keyboard.Modifiers & ModifierKeys.Shift) != 0) mods.Add("Shift");
                mods.Add(key.ToString());
                _txtGlobalHotKey.Text = string.Join("+", mods);
            };
            hkDock.Children.Add(btnClearHk);
            hkDock.Children.Add(_txtGlobalHotKey);
            rightCol.Children.Add(hkDock);

            _chkHotKeyMouse = ButtonPropertiesDialog.CreateDarkCheckBox(Loc.T("Pref.General.HotKeyCenterMouse", "显示在鼠标位置(&P)"));
            rightCol.Children.Add(_chkHotKeyMouse);

            rightCol.Children.Add(CreateSectionHeader(Loc.T("Pref.Section.Startup", "启动选项")));
            _chkRunAtStartup = ButtonPropertiesDialog.CreateDarkCheckBox(Loc.T("Pref.General.RunAtStartup", "启动时运行 QuickLaunch(&R)"));
            _chkProcessStartup = ButtonPropertiesDialog.CreateDarkCheckBox(Loc.T("Pref.General.ProcessStartup", "处理启动按钮(&C)"));
            rightCol.Children.Add(_chkRunAtStartup);
            rightCol.Children.Add(_chkProcessStartup);

            rightCol.Children.Add(CreateSectionHeader(Loc.T("Pref.Lang.Title", "界面多语言 (Language):")));
            _cmbLanguage = new ComboBox { Height = 28, FontSize = 12.5, Margin = new Thickness(0, 2, 0, 8) };
            foreach (var kvp in Loc.SupportedLanguages)
            {
                _cmbLanguage.Items.Add(new ComboBoxItem { Content = kvp.Value, Tag = kvp.Key });
            }
            _cmbLanguage.SelectionChanged += (s, e) =>
            {
                if (_isLoadingUI) return;
                ComboBoxItem sel = _cmbLanguage.SelectedItem as ComboBoxItem;
                if (sel != null)
                {
                    string langTag = sel.Tag as string ?? "auto";
                    if (!string.Equals(_selectedLanguageTag, langTag, StringComparison.OrdinalIgnoreCase))
                    {
                        TempSaveUIState();
                        _selectedLanguageTag = langTag;
                        _dirtyLive = true;
                        Loc.Initialize(langTag);
                        Dispatcher.BeginInvoke(new Action(() => { try { RebuildPreferencesUI(); } catch { } }), DispatcherPriority.Background);
                    }
                }
            };
            rightCol.Children.Add(_cmbLanguage);

            rightCol.Children.Add(CreateSectionHeader(Loc.T("Pref.Section.Maint", "维护与备份")));
            StackPanel maintBtns = new StackPanel { Margin = new Thickness(0, 4, 0, 0) };
            Grid row1 = new Grid { Margin = new Thickness(0, 0, 0, 6) };
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8) });
            row1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Button btnRebuild = ButtonPropertiesDialog.CreateStyledButton(Loc.T("Pref.Maint.RebuildIcons", "重建图标(&B)"), double.NaN, 28, false);
            btnRebuild.Click += (s, e) =>
            {
                try
                {
                    // Rebuild: clear every cached icon/status, reload all initialized buttons from disk, then refresh the main window.
                    // Read-only with respect to _settings: nothing is written to the shared object or the registry, so Cancel keeps the rebuilt view.
                    int validCount, missingCount;
                    int scanned = IconHelper.RebuildAllIcons(_settings, out validCount, out missingCount);
                    if (_onApply != null) _onApply();
                    string summary = string.Format(Loc.T("Pref.Maint.RebuildSummary",
                        "已重建 {0} 个按钮图标：有效 {1} 个，失效 {2} 个（已用红叉无效图标标记）。\n\n失效通常表示目标文件或文件夹已被移动或删除；将鼠标悬停在失效按钮上可在状态栏查看其路径，右键选择“属性”可重新设置图标或命令。"),
                        scanned, validCount, missingCount);
                    MessageBox.Show(this, summary, Loc.T("Pref.Maint.RebuildTitle", "重建图标"), MessageBoxButton.OK, missingCount > 0 ? MessageBoxImage.Warning : MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "QuickLaunch", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            };
            Grid.SetColumn(btnRebuild, 0);
            row1.Children.Add(btnRebuild);

            Button btnRestore = ButtonPropertiesDialog.CreateStyledButton(Loc.T("Pref.Maint.RestoreBtn", "导入备份..."), double.NaN, 28, false);
            btnRestore.Click += (s, e) =>
            {
                try
                {
                    OpenFileDialog ofd = new OpenFileDialog
                    {
                        Title = Loc.T("Pref.Maint.ImportTitle", "导入 QuickLaunch .reg 备份文件"),
                        Filter = Loc.T("Backup.ImportFilter", "注册表文件 (*.reg)|*.reg|所有文件 (*.*)|*.*")
                    };
                    if (!string.IsNullOrWhiteSpace(_settings.DefaultFolderBackups) && Directory.Exists(_settings.DefaultFolderBackups))
                        ofd.InitialDirectory = _settings.DefaultFolderBackups;
                    else if (Directory.Exists(@"D:\Application\QuickLaunch"))
                        ofd.InitialDirectory = @"D:\Application\QuickLaunch";
                    else if (Directory.Exists(@"D:\Application\TurboLaunch"))
                        ofd.InitialDirectory = @"D:\Application\TurboLaunch";

                    if (ofd.ShowDialog(this) == true)
                    {
                        if (!File.Exists(ofd.FileName))
                        {
                            MessageBox.Show(this, Loc.T("Backup.ErrNotFound", "指定的备份文件不存在。"), "QuickLaunch", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        // Safety net: export the current configuration before overwriting it with the imported one.
                        try
                        {
                            string bakDir = _settings.DefaultFolderBackups;
                            if (string.IsNullOrWhiteSpace(bakDir) || !Directory.Exists(bakDir))
                                bakDir = Path.GetDirectoryName(ofd.FileName);
                            if (!string.IsNullOrWhiteSpace(bakDir) && Directory.Exists(bakDir))
                                RegistryStorage.ExportToRegFile(_settings, Path.Combine(bakDir, "QuickLaunch_PreImport_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".reg"));
                        }
                        catch { }

                        TurboSettings imp = RegistryStorage.ImportFromRegFile(ofd.FileName);
                        if (imp == null)
                        {
                            MessageBox.Show(this, Loc.T("Backup.ErrInvalid", "无法解析该备份文件，格式可能已损坏或无效。"), "QuickLaunch", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        CopyAllSettings(imp, _settings);
                        LoadFromSettings();
                        RegistryStorage.SaveToRegistry(_settings);
                        IconHelper.ClearCache();
                        IconHelper.PrewarmAllIcons(_settings);
                        // Import is applied immediately and persisted; treat it as the new committed baseline so Cancel does not revert it.
                        CommitFromBackup();
                        if (_onApply != null) _onApply();
                        MessageBox.Show(this, string.Format(Loc.T("Pref.Maint.ImportSuccess", "已成功导入配置：{0}"), Path.GetFileName(ofd.FileName)), Loc.T("Backup.ImportSuccessTitle", "导入成功"), MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, string.Format(Loc.T("Backup.ErrFailed", "导入备份时发生错误：\n{0}"), ex.Message), "QuickLaunch", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            };
            Grid.SetColumn(btnRestore, 2);
            row1.Children.Add(btnRestore);
            maintBtns.Children.Add(row1);

            Button btnBackup = ButtonPropertiesDialog.CreateStyledButton(Loc.T("Pref.Maint.BackupBtn", "备份导出(&U)..."), double.NaN, 28, false);
            btnBackup.HorizontalAlignment = HorizontalAlignment.Stretch;
            btnBackup.Click += (s, e) =>
            {
                try
                {
                    SaveFileDialog sfd = new SaveFileDialog
                    {
                        Title = Loc.T("Backup.SaveTitle", "备份 QuickLaunch 设置 (.reg)"),
                        Filter = Loc.T("Backup.RegFilter", "注册表文件 (*.reg)|*.reg"),
                        FileName = Loc.GetDefaultBackupFileName()
                    };
                    if (!string.IsNullOrWhiteSpace(_settings.DefaultFolderBackups) && Directory.Exists(_settings.DefaultFolderBackups))
                        sfd.InitialDirectory = _settings.DefaultFolderBackups;
                    else if (Directory.Exists(@"D:\Application\QuickLaunch"))
                        sfd.InitialDirectory = @"D:\Application\QuickLaunch";
                    else if (Directory.Exists(@"D:\Application\TurboLaunch"))
                        sfd.InitialDirectory = @"D:\Application\TurboLaunch";

                    if (sfd.ShowDialog(this) == true)
                    {
                        SaveToSettings();
                        RegistryStorage.ExportToRegFile(_settings, sfd.FileName);
                        MessageBox.Show(this, string.Format(Loc.T("Backup.SuccessMsg", "设置已备份到：\n{0}"), sfd.FileName), Loc.T("Backup.SuccessTitle", "备份完成"), MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, string.Format(Loc.T("Backup.ExportErrFailed", "导出备份时发生错误：\n{0}"), ex.Message), "QuickLaunch", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            };
            maintBtns.Children.Add(btnBackup);
            rightCol.Children.Add(maintBtns);

            Grid.SetColumn(rightCol, 1);
            g.Children.Add(rightCol);
            tab.Content = g;
            return tab;
        }

        private TabItem BuildTabAppearance()
        {
            TabItem tab = new TabItem { Header = Loc.T("Pref.Tab.Appearance", " 外观 "), Padding = new Thickness(8, 4, 8, 4) };
            Grid g = new Grid { Margin = new Thickness(14) };
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            StackPanel leftCol = new StackPanel { Margin = new Thickness(0, 0, 14, 0) };
            leftCol.Children.Add(CreateSectionHeader(Loc.T("Pref.Section.TitleBar", "标题栏(&T)")));
            DockPanel titleRow = new DockPanel { Margin = new Thickness(0, 0, 0, 8) };
            _cmbTitleBar = new ComboBox { Width = 110, Height = 26, Margin = new Thickness(0, 0, 8, 0) };
            _cmbTitleBar.Items.Add(Loc.T("Pref.TitleBar.OptNormal", "常规窗口"));
            _cmbTitleBar.Items.Add(Loc.T("Pref.TitleBar.OptMin", "最小化"));
            _cmbTitleBar.Items.Add(Loc.T("Pref.TitleBar.OptNone", "无"));
            _txtTitleText = ButtonPropertiesDialog.CreateDarkTextBox();
            _txtTitleText.Margin = new Thickness(0);
            titleRow.Children.Add(_cmbTitleBar);
            titleRow.Children.Add(_txtTitleText);
            leftCol.Children.Add(titleRow);

            leftCol.Children.Add(CreateSectionHeader(Loc.T("Pref.Section.ButtonDesc", "按钮描述")));
            _chkToolTips = ButtonPropertiesDialog.CreateDarkCheckBox(Loc.T("Pref.Desc.Tooltips", "悬停显示(&P)"));
            _chkStatusBar = ButtonPropertiesDialog.CreateDarkCheckBox(Loc.T("Pref.Desc.StatusBar", "状态栏显示(&B)"));
            _chkCaptions = ButtonPropertiesDialog.CreateDarkCheckBox(Loc.T("Pref.Desc.Captions", "按钮表面显示(&U)"));
            leftCol.Children.Add(_chkToolTips);
            leftCol.Children.Add(_chkStatusBar);
            leftCol.Children.Add(_chkCaptions);

            leftCol.Children.Add(CreateSectionHeader(Loc.T("Pref.Section.AutoMin", "自动最小化或上卷(&A)")));
            _cmbAutoMin = new ComboBox { Height = 26, Margin = new Thickness(0, 0, 0, 10) };
            _cmbAutoMin.Items.Add(Loc.T("Pref.AutoMin.None", "无"));
            _cmbAutoMin.Items.Add(Loc.T("Pref.AutoMin.AfterLaunch", "启动后最小化"));
            _cmbAutoMin.Items.Add(Loc.T("Pref.AutoMin.InactiveMin", "不活动时最小化"));
            _cmbAutoMin.Items.Add(Loc.T("Pref.AutoMin.InactiveRoll", "不活动时上卷"));
            leftCol.Children.Add(_cmbAutoMin);

            leftCol.Children.Add(CreateSectionHeader(Loc.T("Pref.Section.Theme", "界面配色主题")));
            _cmbTheme = new ComboBox { Height = 26 };
            _cmbTheme.Items.Add(Loc.T("Pref.Theme.Dark", "Win11 深色云母 (FluentDark)"));
            _cmbTheme.Items.Add(Loc.T("Pref.Theme.Light", "Win11 浅色亚克力 (FluentLight)"));
            _cmbTheme.Items.Add(Loc.T("Pref.Theme.Glass", "极夜蓝毛玻璃 (MidnightGlass)"));
            _cmbTheme.Items.Add(Loc.T("Pref.Theme.Retro", "经典复古浅灰 (ClassicRetro)"));
            _cmbTheme.SelectionChanged += (s, e) =>
            {
                if (_isLoadingUI) return;
                _settings.ThemeName = GetSelectedThemeName();
                ThemePalette.ApplyToDialogWindow(this, ThemePalette.Get(_settings.ThemeName));
                if (_onApply != null) _onApply();
                // 记录一次待提交的主题变更：若最终点“取消”则由 Closed 回滚到最近提交的快照
                if (!_isLoadingUI) _dirtyLive = true;
            };
            leftCol.Children.Add(_cmbTheme);

            Grid.SetColumn(leftCol, 0);
            g.Children.Add(leftCol);

            StackPanel rightCol = new StackPanel();
            rightCol.Children.Add(CreateSectionHeader(Loc.T("Pref.Section.Clock", "状态栏时钟(&S)")));
            _cmbClock = new ComboBox { Height = 26, Margin = new Thickness(0, 0, 0, 6) };
            _cmbClock.Items.Add(Loc.T("Pref.Clock.Time", "时间"));
            _cmbClock.Items.Add(Loc.T("Pref.Clock.Date", "日期"));
            _cmbClock.Items.Add(Loc.T("Pref.Clock.TimeAndDate", "时间与日期"));
            _cmbClock.Items.Add(Loc.T("Pref.Clock.None", "无"));
            rightCol.Children.Add(_cmbClock);
            _chkLongTime = ButtonPropertiesDialog.CreateDarkCheckBox(Loc.T("Pref.Clock.Seconds", "显示秒钟(&L)"));
            _chkLongDate = ButtonPropertiesDialog.CreateDarkCheckBox(Loc.T("Pref.Clock.LongDate", "显示完整日期(&N)"));
            rightCol.Children.Add(_chkLongTime);
            rightCol.Children.Add(_chkLongDate);

            rightCol.Children.Add(CreateSectionHeader(Loc.T("Pref.Section.OtherScale", "其他与分辨率缩放比例")));
            _chkShowInTaskBar = ButtonPropertiesDialog.CreateDarkCheckBox(Loc.T("Pref.General.ShowInTaskBar", "任务栏显示(&W)"));
            rightCol.Children.Add(_chkShowInTaskBar);

            DockPanel opRow = new DockPanel { Margin = new Thickness(0, 6, 0, 6) };
            opRow.Children.Add(new TextBlock { Text = Loc.T("Pref.Other.Opacity", "不透明度(&V):"), Width = 86, VerticalAlignment = VerticalAlignment.Center });
            _lblOpacityVal = new TextBlock { Text = "100%", Width = 44, TextAlignment = TextAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
            DockPanel.SetDock(_lblOpacityVal, Dock.Right);
            _sliderOpacity = new Slider { Minimum = 64, Maximum = 256, VerticalAlignment = VerticalAlignment.Center };
            _sliderOpacity.ValueChanged += (s, e) =>
            {
                if (_lblOpacityVal != null)
                    _lblOpacityVal.Text = Math.Round(_sliderOpacity.Value / 256.0 * 100.0) + "%";
            };
            opRow.Children.Add(_lblOpacityVal);
            opRow.Children.Add(_sliderOpacity);
            rightCol.Children.Add(opRow);

            DockPanel scaleRow = new DockPanel { Margin = new Thickness(0, 4, 0, 6) };
            scaleRow.Children.Add(new TextBlock { Text = Loc.T("Pref.Other.UIScale", "界面缩放比例:"), Width = 86, VerticalAlignment = VerticalAlignment.Center });
            _lblUIScaleVal = new TextBlock { Text = "100%", Width = 44, TextAlignment = TextAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
            DockPanel.SetDock(_lblUIScaleVal, Dock.Right);
            _sliderUIScale = new Slider { Minimum = 50, Maximum = 200, TickFrequency = 5, IsSnapToTickEnabled = true, VerticalAlignment = VerticalAlignment.Center };
            _sliderUIScale.ValueChanged += (s, e) =>
            {
                if (_lblUIScaleVal != null)
                    _lblUIScaleVal.Text = Math.Round(_sliderUIScale.Value) + "%";
            };
            scaleRow.Children.Add(_lblUIScaleVal);
            scaleRow.Children.Add(_sliderUIScale);
            rightCol.Children.Add(scaleRow);

            DockPanel monRow = new DockPanel { Margin = new Thickness(0, 6, 0, 0) };
            monRow.Children.Add(new TextBlock { Text = Loc.T("Pref.Other.Monitor", "首选显示器(&M):"), Width = 96, VerticalAlignment = VerticalAlignment.Center });
            _cmbMonitor = new ComboBox { Height = 26 };
            System.Windows.Forms.Screen[] allScreens = System.Windows.Forms.Screen.AllScreens ?? new System.Windows.Forms.Screen[0];
            int screenCount = allScreens.Length;
            for (int m = 1; m <= Math.Max(1, screenCount); m++)
            {
                if (screenCount > 0)
                {
                    var scr = allScreens[Math.Min(m - 1, screenCount - 1)];
                    _cmbMonitor.Items.Add(string.Format(Loc.T("Pref.Other.MonitorItem", "显示器 {0} ({1}x{2})"), m, scr.Bounds.Width, scr.Bounds.Height));
                }
                else
                {
                    _cmbMonitor.Items.Add(string.Format(Loc.T("Pref.Other.MonitorItem", "显示器 {0} ({1}x{2})"), m, 0, 0));
                }
            }
            monRow.Children.Add(_cmbMonitor);
            rightCol.Children.Add(monRow);

            Grid.SetColumn(rightCol, 1);
            g.Children.Add(rightCol);
            tab.Content = g;
            return tab;
        }

        private TabItem BuildTabButtonsGroups()
        {
            TabItem tab = new TabItem { Header = Loc.T("Pref.Tab.ButtonsGroups", " 按钮与群组 "), Padding = new Thickness(8, 4, 8, 4) };
            Grid g = new Grid { Margin = new Thickness(14) };
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(250) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            StackPanel leftCol = new StackPanel { Margin = new Thickness(0, 0, 14, 0) };
            leftCol.Children.Add(CreateSectionHeader(Loc.T("Pref.Section.Layout", "布局 (行 / 列 / 群组)")));

            Grid numGrid = new Grid();
            for (int r = 0; r < 5; r++) numGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            numGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(110) });
            numGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            AddLabel(numGrid, 0, Loc.T("Pref.Layout.Rows", "行(&R):"));
            _txtRows = ButtonPropertiesDialog.CreateDarkTextBox();
            Grid.SetRow(_txtRows, 0); Grid.SetColumn(_txtRows, 1); numGrid.Children.Add(_txtRows);

            AddLabel(numGrid, 1, Loc.T("Pref.Layout.Cols", "列(&C):"));
            _txtCols = ButtonPropertiesDialog.CreateDarkTextBox();
            Grid.SetRow(_txtCols, 1); Grid.SetColumn(_txtCols, 1); numGrid.Children.Add(_txtCols);

            AddLabel(numGrid, 2, Loc.T("Pref.Layout.Groups", "群组(&G):"));
            _txtGroups = ButtonPropertiesDialog.CreateDarkTextBox();
            _txtGroups.TextChanged += (s, e) =>
            {
                if (_isLoadingUI || _lstGroups == null) return;
                int gCount;
                if (int.TryParse(_txtGroups.Text, out gCount) && gCount >= 1 && gCount <= 25)
                {
                    RefreshGroupsListBox(gCount);
                }
            };
            Grid.SetRow(_txtGroups, 2); Grid.SetColumn(_txtGroups, 1); numGrid.Children.Add(_txtGroups);

            AddLabel(numGrid, 3, Loc.T("Pref.Layout.IconSize", "图标大小(&I):"));
            _cmbIconSize = new ComboBox { Height = 26, Margin = new Thickness(0, 0, 0, 6) };
            foreach (int sz in new[] { 16, 24, 32, 40, 48, 64 }) _cmbIconSize.Items.Add(sz.ToString());
            Grid.SetRow(_cmbIconSize, 3); Grid.SetColumn(_cmbIconSize, 1); numGrid.Children.Add(_cmbIconSize);

            AddLabel(numGrid, 4, Loc.T("Pref.Layout.Spacing", "间距(&S):"));
            _txtSpacing = ButtonPropertiesDialog.CreateDarkTextBox();
            Grid.SetRow(_txtSpacing, 4); Grid.SetColumn(_txtSpacing, 1); numGrid.Children.Add(_txtSpacing);

            leftCol.Children.Add(numGrid);
            _chkFlatButtons = ButtonPropertiesDialog.CreateDarkCheckBox(Loc.T("Pref.Layout.FlatButtons", "扁平按钮(&F)"));
            leftCol.Children.Add(_chkFlatButtons);

            leftCol.Children.Add(CreateSectionHeader(Loc.T("Pref.Section.GroupNav", "群组导航")));
            _rbUseTabs = new RadioButton { Content = Loc.T("Pref.Nav.UseTabs", "使用群组标签页"), Margin = new Thickness(0, 2, 0, 4) };
            _rbUseSpinner = new RadioButton { Content = Loc.T("Pref.Nav.UseSpinner", "使用微调移动箭头"), Margin = new Thickness(0, 2, 0, 6) };
            leftCol.Children.Add(_rbUseTabs);
            leftCol.Children.Add(_rbUseSpinner);

            DockPanel styleRow = new DockPanel { Margin = new Thickness(0, 2, 0, 6) };
            styleRow.Children.Add(new TextBlock { Text = Loc.T("Pref.Nav.TabStyle", "标签外观(&N):"), Width = 86, VerticalAlignment = VerticalAlignment.Center });
            _cmbTabStyle = new ComboBox { Height = 26 };
            _cmbTabStyle.Items.Add(Loc.T("Pref.Nav.StyleStandard", "常规标准"));
            _cmbTabStyle.Items.Add(Loc.T("Pref.Nav.StyleButtons", "按钮样式"));
            _cmbTabStyle.Items.Add(Loc.T("Pref.Nav.StyleFlat", "扁平按钮"));
            styleRow.Children.Add(_cmbTabStyle);
            leftCol.Children.Add(styleRow);

            DockPanel locRow = new DockPanel();
            locRow.Children.Add(new TextBlock { Text = Loc.T("Pref.Nav.Location", "位置(&L):"), Width = 86, VerticalAlignment = VerticalAlignment.Center });
            _cmbNavLoc = new ComboBox { Height = 26 };
            _cmbNavLoc.Items.Add(Loc.T("Pref.Nav.LocTop", "顶部"));
            _cmbNavLoc.Items.Add(Loc.T("Pref.Nav.LocBottom", "底部"));
            _cmbNavLoc.Items.Add(Loc.T("Pref.Nav.LocLeft", "左侧"));
            _cmbNavLoc.Items.Add(Loc.T("Pref.Nav.LocRight", "右侧"));
            locRow.Children.Add(_cmbNavLoc);
            leftCol.Children.Add(locRow);

            Grid.SetColumn(leftCol, 0);
            g.Children.Add(leftCol);

            DockPanel rightCol = new DockPanel();
            TextBlock grpHdr = CreateSectionHeader(Loc.T("Pref.Section.GroupDesc", "群组描述(&D)"));
            DockPanel.SetDock(grpHdr, Dock.Top);
            rightCol.Children.Add(grpHdr);

            StackPanel grpBtns = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 8, 0, 0) };
            DockPanel.SetDock(grpBtns, Dock.Bottom);
            Button btnRename = ButtonPropertiesDialog.CreateStyledButton(Loc.T("Pref.Group.BtnRename", "修改名称..."), 108, 28, false);
            btnRename.Margin = new Thickness(0, 0, 6, 0);
            btnRename.Click += (s, e) =>
            {
                EnsureGroupNamesCapacity();
                int idx = _lstGroups.SelectedIndex;
                if (idx >= 0 && idx < _settings.GroupNames.Count)
                {
                    string n = InputBoxDialog.Show(this, _settings, Loc.T("Pref.Group.RenameTitle", "群组名称"), Loc.T("Pref.Group.RenamePrompt", "请输入群组描述："), _settings.GroupNames[idx]);
                    if (n != null)
                    {
                        _settings.GroupNames[idx] = string.IsNullOrWhiteSpace(n) ? string.Format(Loc.T("Pref.Group.DefaultName", "群组 {0}"), idx + 1) : n.Trim();
                        _dirtyLive = true;
                        RefreshGroupsListBox();
                        _lstGroups.SelectedIndex = idx;
                    }
                }
            };
            Button btnUp = ButtonPropertiesDialog.CreateStyledButton(Loc.T("Pref.Group.BtnUp", "▲ 群组上移"), 102, 28, false);
            btnUp.Margin = new Thickness(0, 0, 6, 0);
            btnUp.Click += (s, e) =>
            {
                EnsureGroupNamesCapacity();
                int idx = _lstGroups.SelectedIndex;
                if (idx > 0)
                {
                    SwapGroupsInSettings(idx + 1, idx);
                    _dirtyLive = true;
                    RefreshGroupsListBox();
                    _lstGroups.SelectedIndex = idx - 1;
                }
            };
            Button btnDown = ButtonPropertiesDialog.CreateStyledButton(Loc.T("Pref.Group.BtnDown", "▼ 群组下移"), 102, 28, false);
            btnDown.Click += (s, e) =>
            {
                EnsureGroupNamesCapacity();
                int idx = _lstGroups.SelectedIndex;
                if (idx >= 0 && idx < _settings.GroupNames.Count - 1)
                {
                    SwapGroupsInSettings(idx + 1, idx + 2);
                    _dirtyLive = true;
                    RefreshGroupsListBox();
                    _lstGroups.SelectedIndex = idx + 1;
                }
            };
            grpBtns.Children.Add(btnRename);
            grpBtns.Children.Add(btnUp);
            grpBtns.Children.Add(btnDown);
            rightCol.Children.Add(grpBtns);

            _lstGroups = new ListBox
            {
                FontSize = 13
            };
            _lstGroups.MouseDoubleClick += (s, e) => btnRename.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            rightCol.Children.Add(_lstGroups);

            Grid.SetColumn(rightCol, 1);
            g.Children.Add(rightCol);
            tab.Content = g;
            return tab;
        }

        private TabItem BuildTabFonts()
        {
            TabItem tab = new TabItem { Header = Loc.T("Pref.Tab.Fonts", " 字体 "), Padding = new Thickness(8, 4, 8, 4) };
            Grid g = new Grid { Margin = new Thickness(16) };
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(190) });
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            DockPanel topArea = new DockPanel();
            StackPanel rightBtns = new StackPanel { Width = 120, Margin = new Thickness(14, 24, 0, 0) };
            DockPanel.SetDock(rightBtns, Dock.Right);

            Button btnChangeFont = ButtonPropertiesDialog.CreateStyledButton(Loc.T("Pref.Font.BtnChange", "更改(&C)..."), 110, 32, true);
            btnChangeFont.Margin = new Thickness(0, 0, 0, 10);
            btnChangeFont.Click += (s, e) =>
            {
                FontSetting target = GetSelectedFontSetting();
                if (target == null) return;
                using (var fd = new System.Windows.Forms.FontDialog())
                {
                    fd.ShowEffects = true;
                    System.Drawing.FontStyle fs = System.Drawing.FontStyle.Regular;
                    if (target.Bold) fs |= System.Drawing.FontStyle.Bold;
                    if (target.Italic) fs |= System.Drawing.FontStyle.Italic;
                    if (target.Underline) fs |= System.Drawing.FontStyle.Underline;
                    try
                    {
                        fd.Font = new System.Drawing.Font(target.Name, Math.Max(6, target.Size), fs);
                    }
                    catch { }
                    if (fd.ShowDialog() == System.Windows.Forms.DialogResult.OK && fd.Font != null)
                    {
                        target.Name = fd.Font.Name;
                        target.Size = (int)Math.Round(fd.Font.SizeInPoints);
                        target.Bold = fd.Font.Bold;
                        target.Italic = fd.Font.Italic;
                        target.Underline = fd.Font.Underline;
                        UpdateFontPreviewUI();
                    }
                }
            };

            Button btnDefaultFont = ButtonPropertiesDialog.CreateStyledButton(Loc.T("Pref.Font.BtnDefault", "默认(&D)"), 110, 32, false);
            btnDefaultFont.Click += (s, e) =>
            {
                FontSetting target = GetSelectedFontSetting();
                if (target == null) return;
                target.ResetDefault();
                UpdateFontPreviewUI();
            };

            rightBtns.Children.Add(btnChangeFont);
            rightBtns.Children.Add(btnDefaultFont);
            topArea.Children.Add(rightBtns);

            DockPanel listDock = new DockPanel();
            TextBlock lblTree = CreateSectionHeader(Loc.T("Pref.Font.SelectHeader", "选择要修改字体的项目 (双击或点“更改”):"));
            DockPanel.SetDock(lblTree, Dock.Top);
            listDock.Children.Add(lblTree);

            _lstFontTargets = new ListBox
            {
                FontSize = 13.5
            };
            _lstFontTargets.Items.Add(Loc.T("Pref.Font.TargetStatus", "  • 状态栏"));
            _lstFontTargets.Items.Add(Loc.T("Pref.Font.TargetCaption", "  • 按钮标题"));
            _lstFontTargets.Items.Add(Loc.T("Pref.Font.TargetGroup", "  • 群组标签"));
            _lstFontTargets.SelectionChanged += (s, e) => UpdateFontPreviewUI();
            _lstFontTargets.MouseDoubleClick += (s, e) => btnChangeFont.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            listDock.Children.Add(_lstFontTargets);
            topArea.Children.Add(listDock);

            Grid.SetRow(topArea, 0);
            g.Children.Add(topArea);

            _lblFontSummary = new TextBlock
            {
                Tag = "SectionHeader",
                Text = Loc.T("Pref.Font.Summary", "字体样式："),
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 14, 0, 6)
            };
            Grid.SetRow(_lblFontSummary, 1);
            g.Children.Add(_lblFontSummary);

            Border previewBox = new Border
            {
                Tag = "PreviewBox",
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(14)
            };
            _txtFontPreview = new TextBlock
            {
                Text = Loc.T("Pref.Font.PreviewText", "QuickLaunch 快速启动栏 · 常用 / 游戏 / 系统 AaBbCc 12345"),
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                TextWrapping = TextWrapping.Wrap
            };
            previewBox.Child = _txtFontPreview;
            Grid.SetRow(previewBox, 2);
            g.Children.Add(previewBox);

            tab.Content = g;
            return tab;
        }

        private TabItem BuildTabSounds()
        {
            TabItem tab = new TabItem { Header = Loc.T("Pref.Tab.Sounds", " 声音 "), Padding = new Thickness(8, 4, 8, 4) };
            Grid g = new Grid { Margin = new Thickness(16) };
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(190) });
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            DockPanel topDock = new DockPanel();
            TextBlock hdr = CreateSectionHeader(Loc.T("Pref.Sound.Header", "QuickLaunch 声音事件:"));
            DockPanel.SetDock(hdr, Dock.Top);
            topDock.Children.Add(hdr);

            _lstSoundEvents = new ListBox
            {
                FontSize = 13
            };
            for (int i = 0; i < SoundHelper.EventNames.Length; i++)
            {
                string evText = Loc.T("Pref.Sound.Event" + (i + 1), SoundHelper.EventNames[i]);
                _lstSoundEvents.Items.Add("  • " + evText);
            }
            _lstSoundEvents.SelectionChanged += (s, e) => LoadSelectedSoundEventToUI();
            topDock.Children.Add(_lstSoundEvents);
            Grid.SetRow(topDock, 0);
            g.Children.Add(topDock);

            StackPanel botPanel = new StackPanel { Margin = new Thickness(0, 14, 0, 0) };
            botPanel.Children.Add(CreateSectionHeader(Loc.T("Pref.Sound.TypeHeader", "声音类型")));

            _rbSoundNone = new RadioButton { Content = Loc.T("Pref.Sound.TypeNone", "无(&N)"), Margin = new Thickness(0, 4, 0, 6) };
            _rbSoundDefault = new RadioButton { Content = Loc.T("Pref.Sound.TypeDefault", "默认(&D) (内置音效)"), Margin = new Thickness(0, 4, 0, 6) };
            _rbSoundCustom = new RadioButton { Content = Loc.T("Pref.Sound.TypeCustom", "其他(&C):"), Margin = new Thickness(0, 4, 0, 6) };

            RoutedEventHandler soundChanged = (s, e) => SaveSelectedSoundEventFromUI();
            _rbSoundNone.Checked += soundChanged;
            _rbSoundDefault.Checked += soundChanged;
            _rbSoundCustom.Checked += soundChanged;

            botPanel.Children.Add(_rbSoundNone);
            botPanel.Children.Add(_rbSoundDefault);
            botPanel.Children.Add(_rbSoundCustom);

            DockPanel fileDock = new DockPanel { Margin = new Thickness(20, 2, 0, 0) };
            Button btnTest = ButtonPropertiesDialog.CreateStyledButton(Loc.T("Pref.Sound.BtnTest", "测试(&T)"), 76, 26, false);
            DockPanel.SetDock(btnTest, Dock.Right);
            btnTest.Margin = new Thickness(6, 0, 0, 0);
            btnTest.Click += (s, e) =>
            {
                SaveSelectedSoundEventFromUI();
                int idx = _lstSoundEvents.SelectedIndex + 1;
                if (idx >= 1 && idx <= SoundHelper.EventNames.Length)
                    SoundHelper.PlayEvent(_settings, idx);
            };

            Button btnBrowseWav = ButtonPropertiesDialog.CreateStyledButton(Loc.T("Pref.Sound.BtnBrowse", "浏览..."), 72, 26, false);
            DockPanel.SetDock(btnBrowseWav, Dock.Right);
            btnBrowseWav.Margin = new Thickness(6, 0, 0, 0);
            btnBrowseWav.Click += (s, e) =>
            {
                OpenFileDialog ofd = new OpenFileDialog
                {
                    Title = Loc.T("Pref.Sound.SelectWavTitle", "选择声音文件 (.wav)"),
                    Filter = Loc.T("Pref.Sound.WavFilter", "波形声音文件 (*.wav)|*.wav|所有文件 (*.*)|*.*")
                };
                if (!string.IsNullOrWhiteSpace(_settings.DefaultFolderSounds) && Directory.Exists(_settings.DefaultFolderSounds))
                    ofd.InitialDirectory = _settings.DefaultFolderSounds;
                if (ofd.ShowDialog(this) == true)
                {
                    _rbSoundCustom.IsChecked = true;
                    _txtSoundFile.Text = ofd.FileName;
                    SaveSelectedSoundEventFromUI();
                }
            };

            _txtSoundFile = ButtonPropertiesDialog.CreateDarkTextBox();
            _txtSoundFile.Margin = new Thickness(0);
            _txtSoundFile.TextChanged += (s, e) => SaveSelectedSoundEventFromUI();
            fileDock.Children.Add(btnTest);
            fileDock.Children.Add(btnBrowseWav);
            fileDock.Children.Add(_txtSoundFile);
            botPanel.Children.Add(fileDock);

            Grid.SetRow(botPanel, 1);
            g.Children.Add(botPanel);
            tab.Content = g;
            return tab;
        }

        private TabItem BuildTabFolders()
        {
            TabItem tab = new TabItem { Header = Loc.T("Pref.Tab.Folders", " 默认文件夹 "), Padding = new Thickness(8, 4, 8, 4) };
            Grid g = new Grid { Margin = new Thickness(16) };
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(190) });
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            DockPanel topDock = new DockPanel();
            TextBlock hdr = CreateSectionHeader(Loc.T("Pref.Folder.Header", "QuickLaunch 默认文件夹:"));
            DockPanel.SetDock(hdr, Dock.Top);
            topDock.Children.Add(hdr);

            _lstFolderItems = new ListBox
            {
                FontSize = 13
            };
            _lstFolderItems.Items.Add(Loc.T("Pref.Folder.ItemCommands", "  • 目标位置 (Commands)"));
            _lstFolderItems.Items.Add(Loc.T("Pref.Folder.ItemParams", "  • 参数 (Parameters)"));
            _lstFolderItems.Items.Add(Loc.T("Pref.Folder.ItemIcons", "  • 图标 (Icons)"));
            _lstFolderItems.Items.Add(Loc.T("Pref.Folder.ItemSounds", "  • 声音 (Sounds)"));
            _lstFolderItems.Items.Add(Loc.T("Pref.Folder.ItemBackups", "  • 备份 (Backups)"));
            _lstFolderItems.SelectionChanged += (s, e) => LoadSelectedFolderToUI();
            topDock.Children.Add(_lstFolderItems);
            Grid.SetRow(topDock, 0);
            g.Children.Add(topDock);

            StackPanel botPanel = new StackPanel { Margin = new Thickness(0, 14, 0, 0) };
            botPanel.Children.Add(CreateSectionHeader(Loc.T("Pref.Folder.SectionSettings", "默认文件夹设置")));

            _rbFolderDefault = new RadioButton { Content = Loc.T("Pref.Folder.OptDefault", "默认(&D)"), Margin = new Thickness(0, 4, 0, 6) };
            _rbFolderCustom = new RadioButton { Content = Loc.T("Pref.Folder.OptCustom", "其他指定文件夹(&C):"), Margin = new Thickness(0, 4, 0, 6) };

            RoutedEventHandler folderChanged = (s, e) => SaveSelectedFolderFromUI();
            _rbFolderDefault.Checked += folderChanged;
            _rbFolderCustom.Checked += folderChanged;

            botPanel.Children.Add(_rbFolderDefault);
            botPanel.Children.Add(_rbFolderCustom);

            DockPanel dirDock = new DockPanel { Margin = new Thickness(20, 2, 0, 0) };
            Button btnBrowseDir = ButtonPropertiesDialog.CreateStyledButton(Loc.T("Common.Browse", "浏览..."), 80, 26, false);
            DockPanel.SetDock(btnBrowseDir, Dock.Right);
            btnBrowseDir.Margin = new Thickness(6, 0, 0, 0);
            btnBrowseDir.Click += (s, e) =>
            {
                using (var fbd = new System.Windows.Forms.FolderBrowserDialog { Description = Loc.T("Pref.Folder.BrowseDesc", "选择一个文件夹作为默认文件夹:") })
                {
                    if (fbd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        _rbFolderCustom.IsChecked = true;
                        _txtFolderPath.Text = fbd.SelectedPath;
                        SaveSelectedFolderFromUI();
                    }
                }
            };
            _txtFolderPath = ButtonPropertiesDialog.CreateDarkTextBox();
            _txtFolderPath.Margin = new Thickness(0);
            _txtFolderPath.TextChanged += (s, e) => SaveSelectedFolderFromUI();
            dirDock.Children.Add(btnBrowseDir);
            dirDock.Children.Add(_txtFolderPath);
            botPanel.Children.Add(dirDock);

            Grid.SetRow(botPanel, 1);
            g.Children.Add(botPanel);
            tab.Content = g;
            return tab;
        }

        private TabItem BuildTabNetwork()
        {
            TabItem tab = new TabItem { Header = Loc.T("Pref.Tab.Network", " 网络连接 "), Padding = new Thickness(8, 4, 8, 4) };
            StackPanel sp = new StackPanel { Margin = new Thickness(18) };
            sp.Children.Add(CreateSectionHeader(Loc.T("Pref.Net.SectionRedial", "重拨设置")));

            StackPanel r1 = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 8, 0, 12) };
            r1.Children.Add(new TextBlock { Text = Loc.T("Pref.Net.Interval", "重拨间隔(&D):"), Width = 140, VerticalAlignment = VerticalAlignment.Center });
            _txtRedialTimeout = ButtonPropertiesDialog.CreateDarkTextBox();
            _txtRedialTimeout.Width = 70;
            _txtRedialTimeout.Margin = new Thickness(0, 0, 8, 0);
            r1.Children.Add(_txtRedialTimeout);
            r1.Children.Add(new TextBlock { Tag = "MutedText", Text = Loc.T("Pref.Net.IntervalNote", "秒 (0 = 不等待)"), VerticalAlignment = VerticalAlignment.Center });
            sp.Children.Add(r1);

            StackPanel r2 = new StackPanel { Orientation = Orientation.Horizontal };
            r2.Children.Add(new TextBlock { Text = Loc.T("Pref.Net.MaxRetries", "最大重拨次数(&M):"), Width = 140, VerticalAlignment = VerticalAlignment.Center });
            _txtRedialMax = ButtonPropertiesDialog.CreateDarkTextBox();
            _txtRedialMax.Width = 70;
            _txtRedialMax.Margin = new Thickness(0, 0, 8, 0);
            r2.Children.Add(_txtRedialMax);
            r2.Children.Add(new TextBlock { Tag = "MutedText", Text = Loc.T("Pref.Net.MaxRetriesNote", "(0 = 无限次)"), VerticalAlignment = VerticalAlignment.Center });
            sp.Children.Add(r2);

            tab.Content = sp;
            return tab;
        }

        private TabItem BuildTabProtection()
        {
            TabItem tab = new TabItem { Header = Loc.T("Pref.Tab.Protection", " 保护 "), Padding = new Thickness(8, 4, 8, 4) };
            StackPanel sp = new StackPanel { Margin = new Thickness(18) };
            sp.Children.Add(CreateSectionHeader(Loc.T("Pref.Prot.SectionPassword", "密码设置 (留空表示不设密码)")));

            StackPanel p1 = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 6, 0, 8) };
            p1.Children.Add(new TextBlock { Text = Loc.T("Pref.Prot.EnterPassword", "输入密码:"), Width = 110, VerticalAlignment = VerticalAlignment.Center });
            _txtProtPw1 = new PasswordBox { Width = 200, Height = 26 };
            p1.Children.Add(_txtProtPw1);
            sp.Children.Add(p1);

            StackPanel p2 = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 14) };
            p2.Children.Add(new TextBlock { Text = Loc.T("Pref.Prot.ConfirmPassword", "重输密码:"), Width = 110, VerticalAlignment = VerticalAlignment.Center });
            _txtProtPw2 = new PasswordBox { Width = 200, Height = 26 };
            p2.Children.Add(_txtProtPw2);
            sp.Children.Add(p2);

            sp.Children.Add(CreateSectionHeader(Loc.T("Pref.Prot.SectionProtect", "保护配置与操作")));
            _chkProtChanges = ButtonPropertiesDialog.CreateDarkCheckBox(Loc.T("Pref.Prot.ProtectChanges", "更改配置保护(&P) (修改设置或按钮属性时需输入密码)"));
            _chkProtKeepMenus = ButtonPropertiesDialog.CreateDarkCheckBox(Loc.T("Pref.Prot.KeepMenus", "保持配置菜单项目(&C)"));
            _chkProtKeepDrag = ButtonPropertiesDialog.CreateDarkCheckBox(Loc.T("Pref.Prot.KeepDrag", "保持拖曳支持(&D)"));
            _chkProtClosing = ButtonPropertiesDialog.CreateDarkCheckBox(Loc.T("Pref.Prot.ProtectClosing", "QuickLaunch 关闭保护 (退出程序时需输入密码)"));
            sp.Children.Add(_chkProtChanges);
            sp.Children.Add(_chkProtKeepMenus);
            sp.Children.Add(_chkProtKeepDrag);
            sp.Children.Add(_chkProtClosing);

            tab.Content = sp;
            return tab;
        }

        private FontSetting GetSelectedFontSetting()
        {
            if (_lstFontTargets == null) return _editStatusFont;
            switch (_lstFontTargets.SelectedIndex)
            {
                case 1: return _editCaptionFont;
                case 2: return _editGroupFont;
                default: return _editStatusFont;
            }
        }

        private void UpdateFontPreviewUI()
        {
            FontSetting f = GetSelectedFontSetting();
            if (f == null || _txtFontPreview == null) return;
            _lblFontSummary.Text = string.Format(Loc.T("Pref.Font.SummaryHeader", "当前字体样式：{0}"), f.ToString());
            _txtFontPreview.FontFamily = f.ToWpfFontFamily();
            _txtFontPreview.FontSize = f.ToWpfFontSize();
            _txtFontPreview.FontWeight = f.ToWpfFontWeight();
            _txtFontPreview.FontStyle = f.ToWpfFontStyle();
            _txtFontPreview.TextDecorations = f.ToWpfTextDecorations();
        }

        private void LoadSelectedSoundEventToUI()
        {
            if (_lstSoundEvents == null || _lstSoundEvents.SelectedIndex < 0) return;
            _updatingSoundUI = true;
            SoundEventSetting se = _settings.GetSoundEvent(_lstSoundEvents.SelectedIndex + 1);
            _rbSoundNone.IsChecked = (se.Mode <= 1);
            _rbSoundDefault.IsChecked = (se.Mode == 2);
            _rbSoundCustom.IsChecked = (se.Mode == 3);
            _txtSoundFile.Text = se.CustomFile ?? "";
            _updatingSoundUI = false;
        }

        private void SaveSelectedSoundEventFromUI()
        {
            if (_updatingSoundUI || _lstSoundEvents == null || _lstSoundEvents.SelectedIndex < 0) return;
            SoundEventSetting se = _settings.GetSoundEvent(_lstSoundEvents.SelectedIndex + 1);
            if (_rbSoundNone.IsChecked == true) se.Mode = 1;
            else if (_rbSoundCustom.IsChecked == true) se.Mode = 3;
            else se.Mode = 2;
            se.CustomFile = (_txtSoundFile.Text ?? "").Trim();
        }

        private void LoadSelectedFolderToUI()
        {
            if (_lstFolderItems == null || _lstFolderItems.SelectedIndex < 0) return;
            _updatingFolderUI = true;
            string path = _editFolders[_lstFolderItems.SelectedIndex] ?? "";
            if (string.IsNullOrWhiteSpace(path))
            {
                _rbFolderDefault.IsChecked = true;
                _txtFolderPath.Text = "";
            }
            else
            {
                _rbFolderCustom.IsChecked = true;
                _txtFolderPath.Text = path;
            }
            _updatingFolderUI = false;
        }

        private void SaveSelectedFolderFromUI()
        {
            if (_updatingFolderUI || _lstFolderItems == null || _lstFolderItems.SelectedIndex < 0) return;
            if (_rbFolderDefault.IsChecked == true)
                _editFolders[_lstFolderItems.SelectedIndex] = "";
            else
                _editFolders[_lstFolderItems.SelectedIndex] = (_txtFolderPath.Text ?? "").Trim();
        }

        private void EnsureGroupNamesCapacity()
        {
            while (_settings.GroupNames.Count < _settings.Groups)
                _settings.GroupNames.Add(string.Format(Loc.T("Pref.Group.DefaultName", "群组 {0}"), _settings.GroupNames.Count + 1));
        }

        private void SwapGroupsInSettings(int groupA, int groupB)
        {
            EnsureGroupNamesCapacity();
            if (groupA < 1 || groupB < 1 || groupA > _settings.GroupNames.Count || groupB > _settings.GroupNames.Count || groupA == groupB) return;
            if (groupA < 1 || groupB < 1 || groupA > _settings.Groups || groupB > _settings.Groups || groupA == groupB) return;
            string tmpName = _settings.GroupNames[groupA - 1];
            _settings.GroupNames[groupA - 1] = _settings.GroupNames[groupB - 1];
            _settings.GroupNames[groupB - 1] = tmpName;

            int slotsPerGroup = _settings.Rows * _settings.Columns;
            int baseA = (groupA - 1) * slotsPerGroup + 1;
            int baseB = (groupB - 1) * slotsPerGroup + 1;
            for (int i = 0; i < slotsPerGroup; i++)
            {
                ButtonConfig a = _settings.GetButton(baseA + i).Clone();
                ButtonConfig b = _settings.GetButton(baseB + i).Clone();
                a.Index = baseB + i;
                b.Index = baseA + i;
                _settings.Buttons[baseA + i] = b;
                _settings.Buttons[baseB + i] = a;
            }
        }

        private void RefreshGroupsListBox(int? overrideCount = null)
        {
            if (_lstGroups == null) return;
            int cnt = overrideCount.HasValue ? overrideCount.Value : _settings.Groups;
            cnt = Math.Max(1, Math.Min(25, cnt));
            _lstGroups.Items.Clear();
            for (int i = 0; i < cnt; i++)
            {
                string nm = (i < _settings.GroupNames.Count && !string.IsNullOrWhiteSpace(_settings.GroupNames[i]))
                    ? _settings.GroupNames[i] : string.Format(Loc.T("Pref.Group.DefaultName", "群组 {0}"), i + 1);
                _lstGroups.Items.Add(string.Format(Loc.T("Pref.Group.ItemFormat", "群组 {0:D2}:  {1}"), i + 1, nm));
            }
        }

        private static void CopyAllSettings(TurboSettings src, TurboSettings dst)
        {
            dst.Rows = src.Rows;
            dst.Columns = src.Columns;
            dst.Groups = src.Groups;
            dst.DisplayedGroup = src.DisplayedGroup;
            dst.ButtonSpacing = src.ButtonSpacing;
            dst.FlatButtons = src.FlatButtons;
            dst.IconSize = src.IconSize;
            dst.TitleBar = src.TitleBar;
            dst.TitleText = src.TitleText;
            dst.AlwaysOnTop = src.AlwaysOnTop;
            dst.PreventDoubleRuns = src.PreventDoubleRuns;
            dst.ShowToolTips = src.ShowToolTips;
            dst.ShowStatusBar = src.ShowStatusBar;
            dst.ClockType = src.ClockType;
            dst.UseLongTime = src.UseLongTime;
            dst.UseLongDate = src.UseLongDate;
            dst.DereferenceShortcutsOnDrop = src.DereferenceShortcutsOnDrop;
            dst.ShowButtonCaptions = src.ShowButtonCaptions;
            dst.GlobalHotKey = src.GlobalHotKey;
            dst.GlobalHotKeyCenterToMouse = src.GlobalHotKeyCenterToMouse;
            dst.DUNRedialMaximum = src.DUNRedialMaximum;
            dst.DUNRedialTimeout = src.DUNRedialTimeout;
            dst.UseGroupSpinnerInsteadOfIndexTabs = src.UseGroupSpinnerInsteadOfIndexTabs;
            dst.GroupNavLocation = src.GroupNavLocation;
            dst.IndexTabStyle = src.IndexTabStyle;
            dst.ThemeName = src.ThemeName;
            dst.UIScalePercent = src.UIScalePercent;
            dst.XPosition = src.XPosition;
            dst.YPosition = src.YPosition;
            dst.SnappedTop = src.SnappedTop;
            dst.SnappedBottom = src.SnappedBottom;
            dst.SnappedLeft = src.SnappedLeft;
            dst.SnappedRight = src.SnappedRight;
            dst.ProtectChanges = src.ProtectChanges;
            dst.ProtectionPhrase = src.ProtectionPhrase;
            dst.ProtectionKeepMenus = src.ProtectionKeepMenus;
            dst.ProtectionKeepDragDrop = src.ProtectionKeepDragDrop;
            dst.ProtectClosing = src.ProtectClosing;
            dst.InhibitClose = src.InhibitClose;
            dst.InhibitMinimize = src.InhibitMinimize;
            dst.InhibitMove = src.InhibitMove;
            dst.IgnoreBlankClicks = src.IgnoreBlankClicks;
            dst.SnapToScreenEdge = src.SnapToScreenEdge;
            dst.ProcessStartupButtons = src.ProcessStartupButtons;
            dst.Transparency = src.Transparency;
            dst.ShowInTaskBar = src.ShowInTaskBar;
            dst.AutoMinimizeOrRollup = src.AutoMinimizeOrRollup;
            dst.PreferredMonitor = src.PreferredMonitor;
            dst.StatusFont = src.StatusFont.Clone();
            dst.CaptionFont = src.CaptionFont.Clone();
            dst.GroupFont = src.GroupFont.Clone();
            dst.DefaultFolderCommands = src.DefaultFolderCommands;
            dst.DefaultFolderParameters = src.DefaultFolderParameters;
            dst.DefaultFolderIcons = src.DefaultFolderIcons;
            dst.DefaultFolderSounds = src.DefaultFolderSounds;
            dst.DefaultFolderBackups = src.DefaultFolderBackups;
            dst.GroupNames.Clear();
            dst.GroupNames.AddRange(src.GroupNames);
            dst.SoundEvents.Clear();
            for (int i = 1; i <= 6; i++)
            {
                SoundEventSetting srcSe = src.GetSoundEvent(i);
                dst.SoundEvents[i] = new SoundEventSetting { EventId = i, Mode = srcSe.Mode, CustomFile = srcSe.CustomFile ?? "" };
            }
            dst.Buttons.Clear();
            foreach (var kv in src.Buttons)
                dst.Buttons[kv.Key] = kv.Value;
            dst.EnsureGroupsAndButtons();
        }

        private void LoadFromSettings()
        {
            _isLoadingUI = true;
            try
            {
                string curLang = string.IsNullOrEmpty(_settings.Language) ? "auto" : _settings.Language;
                _selectedLanguageTag = curLang;
                if (_cmbLanguage != null)
                {
                    int selIdx = 0;
                    for (int i = 0; i < _cmbLanguage.Items.Count; i++)
                    {
                        var item = _cmbLanguage.Items[i] as ComboBoxItem;
                        if (item != null && string.Equals(item.Tag as string, curLang, StringComparison.OrdinalIgnoreCase))
                        {
                            selIdx = i;
                            break;
                        }
                    }
                    _cmbLanguage.SelectedIndex = selIdx;
                }
                _chkAlwaysOnTop.IsChecked = _settings.AlwaysOnTop;
                _chkDerefLnk.IsChecked = _settings.DereferenceShortcutsOnDrop;
                _chkInhibitClose.IsChecked = _settings.InhibitClose;
                _chkInhibitMin.IsChecked = _settings.InhibitMinimize;
                _chkInhibitMove.IsChecked = _settings.InhibitMove;
                _chkSnapEdge.IsChecked = _settings.SnapToScreenEdge;
                _chkIgnoreBlank.IsChecked = _settings.IgnoreBlankClicks;
                _chkPreventDbl.IsChecked = _settings.PreventDoubleRuns;
                _txtGlobalHotKey.Text = _settings.GlobalHotKey ?? "";
                _chkHotKeyMouse.IsChecked = _settings.GlobalHotKeyCenterToMouse;
                _chkRunAtStartup.IsChecked = StartupHelper.IsRunAtStartupEnabled();
                _runAtStartupOnOpen = _chkRunAtStartup.IsChecked == true;
                _chkProcessStartup.IsChecked = _settings.ProcessStartupButtons;

                _cmbTitleBar.SelectedIndex = Math.Max(0, Math.Min(2, _settings.TitleBar));
                _txtTitleText.Text = _settings.TitleText ?? "QuickLaunch";
                _chkToolTips.IsChecked = _settings.ShowToolTips;
                _chkStatusBar.IsChecked = _settings.ShowStatusBar;
                _chkCaptions.IsChecked = _settings.ShowButtonCaptions;
                _cmbAutoMin.SelectedIndex = Math.Max(0, Math.Min(3, _settings.AutoMinimizeOrRollup));
                _cmbClock.SelectedIndex = Math.Max(0, Math.Min(3, _settings.ClockType));
                _chkLongTime.IsChecked = _settings.UseLongTime;
                _chkLongDate.IsChecked = _settings.UseLongDate;
                _chkShowInTaskBar.IsChecked = _settings.ShowInTaskBar;
                _sliderOpacity.Value = Math.Max(64, Math.Min(256, _settings.Transparency));
                _lblOpacityVal.Text = Math.Round(_sliderOpacity.Value / 256.0 * 100.0) + "%";
                _sliderUIScale.Value = Math.Max(50, Math.Min(200, _settings.UIScalePercent));
                _lblUIScaleVal.Text = _settings.UIScalePercent + "%";
                _cmbMonitor.SelectedIndex = Math.Max(0, Math.Min(_cmbMonitor.Items.Count - 1, _settings.PreferredMonitor - 1));

                switch (_settings.ThemeName)
                {
                    case "FluentLight": _cmbTheme.SelectedIndex = 1; break;
                    case "MidnightGlass": _cmbTheme.SelectedIndex = 2; break;
                    case "ClassicRetro": _cmbTheme.SelectedIndex = 3; break;
                    default: _cmbTheme.SelectedIndex = 0; break;
                }

                _txtRows.Text = _settings.Rows.ToString();
                _txtCols.Text = _settings.Columns.ToString();
                _txtGroups.Text = _settings.Groups.ToString();
                _cmbIconSize.Text = _settings.IconSize.ToString();
                if (_cmbIconSize.SelectedIndex < 0) _cmbIconSize.SelectedIndex = 2;
                _txtSpacing.Text = _settings.ButtonSpacing.ToString();
                _chkFlatButtons.IsChecked = _settings.FlatButtons;
                _rbUseTabs.IsChecked = !_settings.UseGroupSpinnerInsteadOfIndexTabs;
                _rbUseSpinner.IsChecked = _settings.UseGroupSpinnerInsteadOfIndexTabs;
                _cmbTabStyle.SelectedIndex = Math.Max(0, Math.Min(2, _settings.IndexTabStyle));
                _cmbNavLoc.SelectedIndex = Math.Max(0, Math.Min(3, _settings.GroupNavLocation));
                RefreshGroupsListBox();
                if (_lstGroups.Items.Count > 0) _lstGroups.SelectedIndex = 0;

                _editStatusFont = _settings.StatusFont.Clone();
                _editCaptionFont = _settings.CaptionFont.Clone();
                _editGroupFont = _settings.GroupFont.Clone();
                _lstFontTargets.SelectedIndex = 0;
                UpdateFontPreviewUI();

                _lstSoundEvents.SelectedIndex = 0;
                LoadSelectedSoundEventToUI();

                _editFolders[0] = _settings.DefaultFolderCommands ?? "";
                _editFolders[1] = _settings.DefaultFolderParameters ?? "";
                _editFolders[2] = _settings.DefaultFolderIcons ?? "";
                _editFolders[3] = _settings.DefaultFolderSounds ?? "";
                _editFolders[4] = _settings.DefaultFolderBackups ?? "";
                _lstFolderItems.SelectedIndex = 0;
                LoadSelectedFolderToUI();

                _txtRedialTimeout.Text = _settings.DUNRedialTimeout.ToString();
                _txtRedialMax.Text = _settings.DUNRedialMaximum.ToString();

                string cleanPw = (_settings.ProtectionPhrase ?? "");
                if (cleanPw == "<TL>") cleanPw = "";
                _txtProtPw1.Password = cleanPw;
                _txtProtPw2.Password = cleanPw;
                _chkProtChanges.IsChecked = _settings.ProtectChanges;
                _chkProtKeepMenus.IsChecked = _settings.ProtectionKeepMenus;
                _chkProtKeepDrag.IsChecked = _settings.ProtectionKeepDragDrop;
                _chkProtClosing.IsChecked = _settings.ProtectClosing;
            }
            finally
            {
                _isLoadingUI = false;
            }
        }

        private bool SaveToSettings()
        {
            if (_txtProtPw1.Password != _txtProtPw2.Password)
            {
                MessageBox.Show(this, Loc.T("Pref.Prot.Mismatch", "两次输入的保护密码不一致，请重新确认！"), "QuickLaunch", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            int rows = _settings.Rows, cols = _settings.Columns, grps = _settings.Groups, sp = _settings.ButtonSpacing, icoSz = _settings.IconSize;
            int.TryParse(_txtRows.Text, out rows);
            int.TryParse(_txtCols.Text, out cols);
            int.TryParse(_txtGroups.Text, out grps);
            int.TryParse(_cmbIconSize.Text, out icoSz);
            int.TryParse(_txtSpacing.Text, out sp);

            int newRows = Math.Max(1, Math.Min(15, rows));
            int newCols = Math.Max(1, Math.Min(25, cols));
            int newGroups = Math.Max(1, Math.Min(25, grps));

            int lostBtns = _settings.CountButtonsLostOnResize(newRows, newCols, newGroups);
            if (lostBtns > 0)
            {
                if (MessageBox.Show(this,
                    string.Format(Loc.T("Pref.Group.ResizeWarning", "你减少了行、列或群组的数目，调整后将有 {0} 个已配置的按钮超出容量被删除。\n你确定要继续吗？"), lostBtns),
                    Loc.T("Pref.Group.ResizeTitle", "确认修改布局 - QuickLaunch"), MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                {
                    return false;
                }
            }

            _settings.ResizeGridLayout(newRows, newCols, newGroups);
            RefreshGroupsListBox();

            _settings.AlwaysOnTop = _chkAlwaysOnTop.IsChecked == true;
            _settings.DereferenceShortcutsOnDrop = _chkDerefLnk.IsChecked == true;
            _settings.InhibitClose = _chkInhibitClose.IsChecked == true;
            _settings.InhibitMinimize = _chkInhibitMin.IsChecked == true;
            _settings.InhibitMove = _chkInhibitMove.IsChecked == true;
            _settings.SnapToScreenEdge = _chkSnapEdge.IsChecked == true;
            _settings.IgnoreBlankClicks = _chkIgnoreBlank.IsChecked == true;
            _settings.PreventDoubleRuns = _chkPreventDbl.IsChecked == true;
            _settings.GlobalHotKey = (_txtGlobalHotKey.Text ?? "").Trim();
            _settings.GlobalHotKeyCenterToMouse = _chkHotKeyMouse.IsChecked == true;
            bool wantStartup = _chkRunAtStartup.IsChecked == true;
            if (wantStartup != _runAtStartupOnOpen)
            {
                bool startupOk = StartupHelper.SetRunAtStartup(wantStartup);
                if (!startupOk)
                {
                    _chkRunAtStartup.IsChecked = _runAtStartupOnOpen;
                    MessageBox.Show(this, Loc.T("Pref.General.StartupFailed", "无法写入开机自启动项（注册表 Run 键访问被拒绝）。"), Loc.T("Pref.Common.WarningTitle", "QuickLaunch"), MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    _runAtStartupOnOpen = wantStartup;
                }
            }
            _settings.ProcessStartupButtons = _chkProcessStartup.IsChecked == true;

            _settings.TitleBar = Math.Max(0, _cmbTitleBar.SelectedIndex);
            _settings.TitleText = string.IsNullOrWhiteSpace(_txtTitleText.Text) ? "QuickLaunch" : _txtTitleText.Text.Trim();
            _settings.ShowToolTips = _chkToolTips.IsChecked == true;
            _settings.ShowStatusBar = _chkStatusBar.IsChecked == true;
            _settings.ShowButtonCaptions = _chkCaptions.IsChecked == true;
            _settings.AutoMinimizeOrRollup = Math.Max(0, _cmbAutoMin.SelectedIndex);
            _settings.ClockType = Math.Max(0, _cmbClock.SelectedIndex);
            _settings.UseLongTime = _chkLongTime.IsChecked == true;
            _settings.UseLongDate = _chkLongDate.IsChecked == true;
            _settings.ShowInTaskBar = _chkShowInTaskBar.IsChecked == true;
            _settings.Transparency = (int)Math.Round(_sliderOpacity.Value);
            _settings.UIScalePercent = (int)Math.Round(_sliderUIScale.Value);
            _settings.PreferredMonitor = Math.Max(1, _cmbMonitor.SelectedIndex + 1);
            _settings.ThemeName = GetSelectedThemeName();

            _settings.IconSize = Math.Max(16, Math.Min(64, icoSz));
            _settings.ButtonSpacing = Math.Max(0, Math.Min(16, sp));
            _settings.FlatButtons = _chkFlatButtons.IsChecked == true;
            _settings.UseGroupSpinnerInsteadOfIndexTabs = (_rbUseSpinner.IsChecked == true);
            _settings.IndexTabStyle = Math.Max(0, _cmbTabStyle.SelectedIndex);
            _settings.GroupNavLocation = Math.Max(0, _cmbNavLoc.SelectedIndex);

            _settings.StatusFont = _editStatusFont.Clone();
            _settings.CaptionFont = _editCaptionFont.Clone();
            _settings.GroupFont = _editGroupFont.Clone();

            SaveSelectedSoundEventFromUI();
            SaveSelectedFolderFromUI();

            _settings.DefaultFolderCommands = _editFolders[0];
            _settings.DefaultFolderParameters = _editFolders[1];
            _settings.DefaultFolderIcons = _editFolders[2];
            _settings.DefaultFolderSounds = _editFolders[3];
            _settings.DefaultFolderBackups = _editFolders[4];

            int rTimeout = 5, rMax = 10;
            int.TryParse(_txtRedialTimeout.Text, out rTimeout);
            int.TryParse(_txtRedialMax.Text, out rMax);
            _settings.DUNRedialTimeout = Math.Max(0, rTimeout);
            _settings.DUNRedialMaximum = Math.Max(0, rMax);

            if (!string.IsNullOrEmpty(_selectedLanguageTag))
            {
                _settings.Language = _selectedLanguageTag;
                Loc.Initialize(_selectedLanguageTag);
            }
            _settings.ProtectionPhrase = _txtProtPw1.Password ?? "";
            _settings.ProtectChanges = _chkProtChanges.IsChecked == true;
            _settings.ProtectionKeepMenus = _chkProtKeepMenus.IsChecked == true;
            _settings.ProtectionKeepDragDrop = _chkProtKeepDrag.IsChecked == true;
            _settings.ProtectClosing = _chkProtClosing.IsChecked == true;

            _settings.EnsureGroupsAndButtons();
            return true;
        }

        private static TextBlock CreateSectionHeader(string text)
        {
            return new TextBlock
            {
                Tag = "SectionHeader",
                Text = text,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 6, 0, 6)
            };
        }

        private static void AddLabel(Grid g, int row, string text)
        {
            TextBlock tb = new TextBlock
            {
                Text = text,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 8, 6)
            };
            Grid.SetRow(tb, row);
            Grid.SetColumn(tb, 0);
            g.Children.Add(tb);
        }
    }
    public class AboutDialog : Window
    {
        private TextBlock _txtName;
        private TextBlock _txtVer;
        private TextBlock _txtDesc;
        private TextBlock _txtCopy;
        private Button _btnOk;

        public void RefreshLocalizedText()
        {
            Title = Loc.T("About.Title", "About QuickLaunch");
            if (_txtName != null)
                _txtName.Text = Loc.T("About.Product", "QuickLaunch");
            if (_txtVer != null)
                _txtVer.Text = Loc.T("About.Version", "Version v" + AppInfo.Version + " (64-bit)");
            if (_txtDesc != null)
                _txtDesc.Text = Loc.T("About.Desc");
            if (_txtCopy != null)
                _txtCopy.Text = Loc.T("About.Copyright", "Copyright © 2026 QuickLaunch. All rights reserved.");
            if (_btnOk != null)
                _btnOk.Content = Loc.T("Common.OK", "OK");
        }

        public AboutDialog(Window owner, ThemePalette theme)
        {
            Owner = owner;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Icon = IconHelper.AppIconBitmap;
            Width = 460;
            SizeToContent = SizeToContent.Height;
            ResizeMode = ResizeMode.NoResize;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            FontFamily = new FontFamily("Segoe UI, Microsoft YaHei UI");

            SourceInitialized += (s, e) => DwmHelper.ApplyWin11WindowAttributes(this, theme.IsDark);

            Border outer = new Border
            {
                Background = theme.CardBg,
                BorderBrush = theme.CardBorder,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(24)
            };

            StackPanel root = new StackPanel();

            // Header Row: Logo + App Name + Close button
            DockPanel topDock = new DockPanel();
            Button btnClose = new Button
            {
                Content = "✕",
                Width = 28,
                Height = 28,
                Background = Brushes.Transparent,
                Foreground = theme.PrimaryText,
                BorderThickness = new Thickness(0),
                FontSize = 13,
                Cursor = Cursors.Hand
            };
            btnClose.Click += (s, e) => Close();
            DockPanel.SetDock(btnClose, Dock.Right);
            topDock.Children.Add(btnClose);

            StackPanel brandStack = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Border logoBorder = new Border
            {
                Width = 48,
                Height = 48,
                CornerRadius = new CornerRadius(8),
                Background = Brushes.Transparent,
                Margin = new Thickness(0, 0, 14, 0),
                Child = new Image
                {
                    Source = IconHelper.AppIconBitmap
                }
            };
            brandStack.Children.Add(logoBorder);

            StackPanel nameStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            _txtName = new TextBlock
            {
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = theme.PrimaryText
            };
            _txtVer = new TextBlock
            {
                FontSize = 12,
                Foreground = theme.SecondaryText,
                Margin = new Thickness(0, 2, 0, 0)
            };
            nameStack.Children.Add(_txtName);
            nameStack.Children.Add(_txtVer);
            brandStack.Children.Add(nameStack);
            topDock.Children.Add(brandStack);
            root.Children.Add(topDock);

            // Divider
            Border div = new Border
            {
                Height = 1,
                Background = theme.CardBorder,
                Margin = new Thickness(0, 16, 0, 16)
            };
            root.Children.Add(div);

            // Features Card
            Border featCard = new Border
            {
                Background = theme.IsDark ? new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)) : new SolidColorBrush(Color.FromArgb(20, 0, 0, 0)),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(14)
            };
            _txtDesc = new TextBlock
            {
                FontSize = 12,
                LineHeight = 20,
                Foreground = theme.SecondaryText,
                TextWrapping = TextWrapping.Wrap
            };
            featCard.Child = _txtDesc;
            root.Children.Add(featCard);

            // Copyright
            _txtCopy = new TextBlock
            {
                FontSize = 11,
                Foreground = theme.SecondaryText,
                Margin = new Thickness(0, 14, 0, 14),
                HorizontalAlignment = HorizontalAlignment.Center
            };
            root.Children.Add(_txtCopy);

            // OK Button
            _btnOk = ButtonPropertiesDialog.CreateStyledButton(Loc.T("Common.OK", "OK"), 90, 28, true);
            _btnOk.HorizontalAlignment = HorizontalAlignment.Center;
            _btnOk.Click += (s, e) => Close();
            root.Children.Add(_btnOk);

            outer.Child = root;
            Content = outer;

            RefreshLocalizedText();

            Action onLangChanged = () =>
            {
                if (Dispatcher.CheckAccess())
                    RefreshLocalizedText();
                else
                    Dispatcher.BeginInvoke(new Action(RefreshLocalizedText));
            };
            Loc.LanguageChanged += onLangChanged;
            Closed += (s, e) =>
            {
                Loc.LanguageChanged -= onLangChanged;
            };

            PreviewKeyDown += (s, e) =>
            {
                if (e.Key == Key.Escape || e.Key == Key.Enter) Close();
            };
        }
    }

    public class HelpViewerDialog : Window
    {
        private ThemePalette _theme;
        private ListBox _navBox;
        private TextBlock _txtTitle;
        private TextBlock _txtContent;
        private ComboBox _cmbHelpLang;
        private TextBlock _txtHeaderTitle;
        private string _activeLang = "en";

        public HelpViewerDialog(Window owner, ThemePalette theme)
        {
            Owner = owner;
            _theme = theme;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Title = "QuickLaunch Help Documentation v" + AppInfo.Version;
            Icon = IconHelper.AppIconBitmap;
            Width = 820;
            Height = 580;
            MinWidth = 640;
            MinHeight = 440;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            FontFamily = new FontFamily("Segoe UI, Microsoft YaHei UI");

            SourceInitialized += (s, e) => DwmHelper.ApplyWin11WindowAttributes(this, theme.IsDark);

            Border outer = new Border
            {
                Background = theme.CardBg,
                BorderBrush = theme.CardBorder,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(16)
            };

            Grid mainGrid = new Grid();
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            // Title Bar Row
            DockPanel headerDock = new DockPanel { Margin = new Thickness(0, 0, 0, 12) };
            headerDock.MouseLeftButtonDown += (s, e) =>
            {
                DependencyObject src = e.OriginalSource as DependencyObject;
                while (src != null && src != headerDock)
                {
                    if (src is Button || src is ComboBox || src is TextBox) return;
                    src = VisualTreeHelper.GetParent(src);
                }
                if (e.ButtonState == MouseButtonState.Pressed) { try { DragMove(); } catch { } }
            };

            StackPanel rightBtns = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            DockPanel.SetDock(rightBtns, Dock.Right);

            // 10-Language Selector Dropdown ComboBox
            _cmbHelpLang = new ComboBox
            {
                Width = 130,
                Height = 26,
                FontSize = 12,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 8, 0)
            };
            string[,] langs = new string[,]
            {
                { "en", "English" },
                { "zh-CN", "简体中文" },
                { "zh-TW", "繁體中文" },
                { "es", "Español" },
                { "fr", "Français" },
                { "ru", "Русский" },
                { "pt", "Português" },
                { "de", "Deutsch" },
                { "ja", "日本語" },
                { "ko", "한국어" }
            };
            for (int i = 0; i < 10; i++)
            {
                _cmbHelpLang.Items.Add(new ComboBoxItem { Tag = langs[i, 0], Content = langs[i, 1] });
            }
            _cmbHelpLang.SelectionChanged += (s, e) =>
            {
                ComboBoxItem sel = _cmbHelpLang.SelectedItem as ComboBoxItem;
                if (sel != null)
                {
                    string langCode = sel.Tag as string;
                    if (!string.IsNullOrEmpty(langCode))
                    {
                        ApplyLanguage(langCode);
                    }
                }
            };
            rightBtns.Children.Add(_cmbHelpLang);

            Button btnClose = new Button
            {
                Content = "✕",
                Width = 28,
                Height = 26,
                Background = Brushes.Transparent,
                Foreground = theme.PrimaryText,
                BorderThickness = new Thickness(0),
                FontSize = 13,
                Cursor = Cursors.Hand
            };
            btnClose.Click += (s, e) => Close();
            rightBtns.Children.Add(btnClose);
            headerDock.Children.Add(rightBtns);

            StackPanel titleStack = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Border miniLogo = new Border
            {
                Width = 20,
                Height = 20,
                CornerRadius = new CornerRadius(4),
                Background = Brushes.Transparent,
                Margin = new Thickness(0, 0, 8, 0),
                Child = new Image { Source = IconHelper.AppIconBitmap }
            };
            titleStack.Children.Add(miniLogo);
            _txtHeaderTitle = new TextBlock
            {
                Text = "QuickLaunch Help Documentation v" + AppInfo.Version,
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                Foreground = theme.PrimaryText,
                VerticalAlignment = VerticalAlignment.Center
            };
            titleStack.Children.Add(_txtHeaderTitle);
            headerDock.Children.Add(titleStack);
            Grid.SetRow(headerDock, 0);
            mainGrid.Children.Add(headerDock);

            // Body: Nav ListBox on Left, Content Viewer on Right
            Grid bodyGrid = new Grid();
            bodyGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(200) });
            bodyGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            _navBox = new ListBox
            {
                Background = theme.IsDark ? new SolidColorBrush(Color.FromArgb(30, 255, 255, 255)) : new SolidColorBrush(Color.FromArgb(15, 0, 0, 0)),
                BorderBrush = theme.CardBorder,
                BorderThickness = new Thickness(1),
                FontSize = 12.5,
                Margin = new Thickness(0, 0, 12, 0)
            };
            _navBox.SelectionChanged += (s, e) => UpdateHelpContent();
            Grid.SetColumn(_navBox, 0);
            bodyGrid.Children.Add(_navBox);

            Border contentCard = new Border
            {
                Background = theme.IsDark ? new SolidColorBrush(Color.FromArgb(20, 255, 255, 255)) : new SolidColorBrush(Color.FromArgb(10, 0, 0, 0)),
                BorderBrush = theme.CardBorder,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(16)
            };
            ScrollViewer sv = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            StackPanel spContent = new StackPanel();

            _txtTitle = new TextBlock
            {
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Foreground = theme.PrimaryText,
                Margin = new Thickness(0, 0, 0, 12)
            };
            _txtContent = new TextBlock
            {
                FontSize = 12.5,
                LineHeight = 22,
                Foreground = theme.SecondaryText,
                TextWrapping = TextWrapping.Wrap
            };
            spContent.Children.Add(_txtTitle);
            spContent.Children.Add(_txtContent);
            sv.Content = spContent;
            contentCard.Child = sv;
            Grid.SetColumn(contentCard, 1);
            bodyGrid.Children.Add(contentCard);

            Grid.SetRow(bodyGrid, 1);
            mainGrid.Children.Add(bodyGrid);

            outer.Child = mainGrid;
            Content = outer;

            // Match current active language by default
            string initialLang = NormalizeHelpLanguage(Loc.CurrentLanguage);
            SelectLanguage(initialLang);

            PreviewKeyDown += (s, e) => { if (e.Key == Key.Escape) Close(); };
        }

        public void SelectLanguage(string langCode)
        {
            string norm = NormalizeHelpLanguage(langCode);
            if (_cmbHelpLang != null)
            {
                for (int i = 0; i < _cmbHelpLang.Items.Count; i++)
                {
                    ComboBoxItem item = _cmbHelpLang.Items[i] as ComboBoxItem;
                    if (item != null && string.Equals(item.Tag as string, norm, StringComparison.OrdinalIgnoreCase))
                    {
                        _cmbHelpLang.SelectedIndex = i;
                        return;
                    }
                }
                _cmbHelpLang.SelectedIndex = 0;
            }
            else
            {
                ApplyLanguage(norm);
            }
        }

        public void ToggleLanguage()
        {
            if (_cmbHelpLang == null) return;
            int cur = _cmbHelpLang.SelectedIndex;
            int next = (cur + 1) % _cmbHelpLang.Items.Count;
            _cmbHelpLang.SelectedIndex = next;
        }

        public string GetCurrentButtonText()
        {
            if (_cmbHelpLang != null)
            {
                ComboBoxItem item = _cmbHelpLang.SelectedItem as ComboBoxItem;
                if (item != null && item.Content != null)
                    return item.Content.ToString();
            }
            return _activeLang;
        }

        public string GetCurrentHeaderText()
        {
            return _txtHeaderTitle != null ? _txtHeaderTitle.Text : "";
        }

        public string GetActiveLanguage()
        {
            return _activeLang;
        }

        private static string NormalizeHelpLanguage(string lang)
        {
            if (string.IsNullOrEmpty(lang)) return "en";
            string l = lang.Trim().ToLowerInvariant();
            if (l.StartsWith("zh-tw") || l.StartsWith("zh-hk") || l.StartsWith("zh-hant") || l.StartsWith("zh-mo")) return "zh-TW";
            if (l.StartsWith("zh")) return "zh-CN";
            if (l.StartsWith("es")) return "es";
            if (l.StartsWith("fr")) return "fr";
            if (l.StartsWith("ru")) return "ru";
            if (l.StartsWith("pt")) return "pt";
            if (l.StartsWith("de")) return "de";
            if (l.StartsWith("ja")) return "ja";
            if (l.StartsWith("ko")) return "ko";
            return "en";
        }

        private void ApplyLanguage(string langCode)
        {
            _activeLang = NormalizeHelpLanguage(langCode);

            string headerBase = GetHelpHeaderTitle(_activeLang);
            string headerText = headerBase + " v" + AppInfo.Version;
            if (_txtHeaderTitle != null)
                _txtHeaderTitle.Text = headerText;
            Title = headerText;

            int savedIndex = _navBox != null ? _navBox.SelectedIndex : 0;
            if (savedIndex < 0) savedIndex = 0;

            PopulateNavItems();

            if (_navBox != null)
            {
                if (savedIndex >= _navBox.Items.Count) savedIndex = 0;
                _navBox.SelectedIndex = savedIndex;
            }

            UpdateHelpContent();
        }

        private string GetHelpHeaderTitle(string lang)
        {
            switch (lang)
            {
                case "zh-CN": return "QuickLaunch 帮助文档";
                case "zh-TW": return "QuickLaunch 說明文件";
                case "es": return "Documentación de ayuda de QuickLaunch";
                case "fr": return "Documentation d'aide de QuickLaunch";
                case "ru": return "Справочная документация QuickLaunch";
                case "pt": return "Documentação de ajuda do QuickLaunch";
                case "de": return "QuickLaunch Hilfe-Dokumentation";
                case "ja": return "QuickLaunch ヘルプドキュメント";
                case "ko": return "QuickLaunch 도움말 문서";
                default: return "QuickLaunch Help Documentation";
            }
        }

        private void PopulateNavItems()
        {
            if (_navBox == null) return;
            _navBox.Items.Clear();
            string[] items = GetNavItemsForLanguage(_activeLang);
            for (int i = 0; i < items.Length; i++)
            {
                _navBox.Items.Add(items[i]);
            }
        }

        private string[] GetNavItemsForLanguage(string lang)
        {
            switch (lang)
            {
                case "zh-CN":
                    return new[]
                    {
                        "1. 快速入门与概述",
                        "2. 鼠标手势与交互逻辑",
                        "3. 控制按钮隐藏与保护规则",
                        "4. 参数设置选项全解析",
                        "5. 多语言切换与备份导出",
                        "6. 11 大系统快捷操作",
                        "7. 常用快捷键与常见问题"
                    };
                case "zh-TW":
                    return new[]
                    {
                        "1. 快速入門與概述",
                        "2. 滑鼠手勢與互動邏輯",
                        "3. 控制按鈕隱藏與保護規則",
                        "4. 參數設定選項全解析",
                        "5. 多語言切換與備份匯出",
                        "6. 11 大系統快捷操作",
                        "7. 常用快捷鍵與常見問題"
                    };
                case "es":
                    return new[]
                    {
                        "1. Introducción y visión general",
                        "2. Gestos del ratón e interacción",
                        "3. Reglas de protección de botones",
                        "4. Guía de preferencias",
                        "5. Multilingüe y copia de seguridad",
                        "6. 11 Acciones del sistema",
                        "7. Atajos y preguntas frecuentes"
                    };
                case "fr":
                    return new[]
                    {
                        "1. Prise en main et vue d'ensemble",
                        "2. Gestes de souris et interaction",
                        "3. Règles de protection des boutons",
                        "4. Guide des préférences",
                        "5. Multilingue et sauvegarde",
                        "6. 11 Actions système",
                        "7. Raccourcis et FAQ"
                    };
                case "ru":
                    return new[]
                    {
                        "1. Начало работы и обзор",
                        "2. Жесты мыши и взаимодействие",
                        "3. Правила защиты кнопок",
                        "4. Руководство по параметрам",
                        "5. Многоязычность и бэкап",
                        "6. 11 системных действий",
                        "7. Горячие клавиши и FAQ"
                    };
                case "pt":
                    return new[]
                    {
                        "1. Primeiros passos e visão geral",
                        "2. Gestos do mouse e interação",
                        "3. Regras de proteção de botões",
                        "4. Guia de preferências",
                        "5. Multi-idioma e backup",
                        "6. 11 Ações do sistema",
                        "7. Teclas de atalho e FAQ"
                    };
                case "de":
                    return new[]
                    {
                        "1. Erste Schritte & Übersicht",
                        "2. Mausgesten & Interaktion",
                        "3. Schutzregeln für Schaltflächen",
                        "4. Leitfaden zu Einstellungen",
                        "5. Mehrsprachigkeit & Datensicherung",
                        "6. 11 Systemaktionen",
                        "7. Tastenkombinationen & FAQ"
                    };
                case "ja":
                    return new[]
                    {
                        "1. クイックスタートと概要",
                        "2. マウスジェスチャーと操作ロジック",
                        "3. 制御ボタンの非表示と保護規則",
                        "4. 環境設定ガイド",
                        "5. 多言語切り替えとバックアップ",
                        "6. 11種類のシステムショートカット",
                        "7. ショートカットキーとよくある質問"
                    };
                case "ko":
                    return new[]
                    {
                        "1. 시작하기 및 개요",
                        "2. 마우스 제스처 및 상호작용",
                        "3. 제어 버튼 숨김 및 보호 규칙",
                        "4. 환경 설정 안내",
                        "5. 다국어 전환 및 백업 내보내기",
                        "6. 11가지 시스템 바로가기 작업",
                        "7. 단축키 및 자주 묻는 질문"
                    };
                default:
                    return new[]
                    {
                        "1. Getting Started & Overview",
                        "2. Mouse Gestures & Interaction",
                        "3. Button Inhibit Rules",
                        "4. Preferences Guide",
                        "5. Multi-Language & Backup",
                        "6. 11 System Actions",
                        "7. Hotkeys & FAQ"
                    };
            }
        }

        private void UpdateHelpContent()
        {
            if (_navBox == null || _txtTitle == null || _txtContent == null) return;
            int idx = _navBox.SelectedIndex;
            if (idx < 0) idx = 0;

            string title;
            string content;
            HelpRepository.GetChapter(idx, _activeLang, out title, out content);
            _txtTitle.Text = title;
            _txtContent.Text = content;
        }
    }

    public static class HelpRepository
    {
        public static void GetChapter(int index, string lang, out string title, out string content)
        {
            title = "";
            content = "";
            switch (index)
            {
                case 0:
                    GetChapter0(lang, out title, out content);
                    break;
                case 1:
                    GetChapter1(lang, out title, out content);
                    break;
                case 2:
                    GetChapter2(lang, out title, out content);
                    break;
                case 3:
                    GetChapter3(lang, out title, out content);
                    break;
                case 4:
                    GetChapter4(lang, out title, out content);
                    break;
                case 5:
                    GetChapter5(lang, out title, out content);
                    break;
                case 6:
                    GetChapter6(lang, out title, out content);
                    break;
                default:
                    GetChapter0(lang, out title, out content);
                    break;
            }
        }

        private static void GetChapter0(string lang, out string title, out string content)
        {
            switch (lang)
            {
                case "zh-CN":
                    title = "快速入门与概述";
                    content = "QuickLaunch Win11 是一款专为 Windows 11 打造的高性能现代化超级工具栏与快速启动器。\n\n" +
                              "核心功能亮点：\n" +
                              "• 原生 64 位高性能架构，无缝兼容经典版所有注册表配置与备份数据；\n" +
                              "• 四套现代配色主题：Fluent Dark（暗色）、Fluent Light（浅色）、Midnight Glass（午夜玻璃）与 Classic Retro（经典复古），支持整体不透明度与圆角窗口；\n" +
                              "• 拖拽即用：从桌面或文件资源管理器拖拽任意程序、文件、文件夹或网址快捷方式到按钮槽位即可完成配置；\n" +
                              "• 零延迟极速群组切换：支持最多 25 个独立群组与标签四向导航；\n" +
                              "• 内置操作音效、50%~200% 界面无级缩放、边缘磁吸对齐与全局热键唤出。";
                    break;
                case "zh-TW":
                    title = "快速入門與概述";
                    content = "QuickLaunch Win11 是一款專為 Windows 11 打造的高效能現代化超級工具列與快速啟動器。\n\n" +
                              "核心功能亮點：\n" +
                              "• 原生 64 位元高效能架構，無縫相容經典版所有登錄檔設定與備份資料；\n" +
                              "• 四套現代配色主題：Fluent Dark（深色）、Fluent Light（淺色）、Midnight Glass（午夜玻璃）與 Classic Retro（經典復古），支援整體不透明度與圓角視窗；\n" +
                              "• 拖曳即用：從桌面或檔案總管拖曳任意程式、檔案、資料夾或網址捷徑至按鈕槽位即可完成設定；\n" +
                              "• 零延遲極速群組切換：支援最多 25 個獨立群組與標籤四向導航；\n" +
                              "• 內建操作音效、50%~200% 介面無級縮放、邊緣磁吸對齊與全域快速鍵喚出。";
                    break;
                case "ja":
                    title = "クイックスタートと概要";
                    content = "QuickLaunch Win11 は、Windows 11 向けに特別に設計された高性能でモダンなスーパースイートツールバーおよび高速ランチャーです。\n\n" +
                              "主な機能と特徴：\n" +
                              "• ネイティブ 64 ビットアーキテクチャにより、以前のレジストリ設定やバックアップデータと完全な下位互換性を保持；\n" +
                              "• 4つのモダンカラーテーマ（Fluent Dark / Fluent Light / Midnight Glass / Classic Retro）と不透明度・角丸ウィンドウに対応；\n" +
                              "• ドラッグ＆ドロップで簡単配置：デスクトップやエクスプローラーからアプリ、ファイル、フォルダ、URLをスロットに落とすだけで登録完了；\n" +
                              "• 最大 25 個の個別グループを瞬時に切り替え（タブは上下左右に配置可能）；\n" +
                              "• 内蔵サウンドエフェクト、50%〜200% のスムーズUIスケーリング、画面端への自動吸着、グローバルホットキー呼び出し。";
                    break;
                case "ko":
                    title = "시작하기 및 개요";
                    content = "QuickLaunch Win11은 Windows 11용으로 정밀하게 제작된 고성능 모던 툴바 및 빠른 실행기입니다.\n\n" +
                              "주요 기능 요약:\n" +
                              "• 네이티브 64비트 아키텍처 지원, 모든 이전 레지스트리 설정 및 백업 데이터 완벽 호환;\n" +
                              "• 4가지 모던 컬러 테마(Fluent Dark / Fluent Light / Midnight Glass / Classic Retro), 창 투명도 및 둥근 모서리 지원;\n" +
                              "• 드래그 앤 드롭 간편 등록: 바탕화면이나 파일 탐색기에서 프로그램, 파일, 폴더 또는 URL을 슬롯으로 끌어다 놓기만 하면 즉시 설정;\n" +
                              "• 최대 25개 독립 그룹 지연 없는 초고속 전환 및 4방향 탭 내비게이션;\n" +
                              "• 내장 인터랙티브 사운드, 50%~200% 매끄러운 UI 스케일링, 화면 모서리 자석 스냅 및 전역 핫키 지원.";
                    break;
                case "es":
                    title = "Introducción y visión general";
                    content = "QuickLaunch Win11 es una barra de herramientas moderna y lanzador rápido de alto rendimiento diseñado para Windows 11.\n\n" +
                              "Características destacadas:\n" +
                              "• Arquitectura nativa de 64 bits con compatibilidad total hacia atrás con configuraciones anteriores del registro.\n" +
                              "• Cuatro temas de color modernos (Fluent Dark, Fluent Light, Midnight Glass, Classic Retro) con opacidad y esquinas redondeadas.\n" +
                              "• Arrastrar y soltar: configure accesos directos arrastrando aplicaciones, archivos, carpetas o URLs a cualquier ranura.\n" +
                              "• Cambio instantáneo entre hasta 25 grupos independientes con pestañas en las 4 direcciones.\n" +
                              "• Efectos de sonido integrados, escala de interfaz suave (50%-200%), acoplamiento automático a bordes y atajo global.";
                    break;
                case "fr":
                    title = "Prise en main et vue d'ensemble";
                    content = "QuickLaunch Win11 est une barre d'outils moderne et un lanceur rapide haute performance conçu pour Windows 11.\n\n" +
                              "Points forts :\n" +
                              "• Architecture 64 bits native avec rétrocompatibilité totale avec toutes les configurations de registre antérieures.\n" +
                              "• Quatre thèmes de couleur modernes (Fluent Dark, Fluent Light, Midnight Glass, Classic Retro) avec opacité et coins arrondis.\n" +
                              "• Glisser-déposer intuitif : glissez tout programme, fichier, dossier ou URL sur un emplacement pour le configurer.\n" +
                              "• Navigation ultra-rapide jusqu'à 25 groupes avec onglets configurables dans 4 directions.\n" +
                              "• Effets sonores intégrés, redimensionnement fluide de l'interface (50%-200%), magnétisme des bords et raccourci global.";
                    break;
                case "ru":
                    title = "Начало работы и обзор";
                    content = "QuickLaunch Win11 — это современная высокопроизводительная панель инструментов и панель быстрого запуска для Windows 11.\n\n" +
                              "Ключевые возможности:\n" +
                              "• Нативная 64-битная архитектура с полной обратной совместимостью со всеми предыдущими настройками реестра.\n" +
                              "• Четыре современные цветовые темы (Fluent Dark, Fluent Light, Midnight Glass, Classic Retro) с регулировкой прозрачности и скруглёнными углами.\n" +
                              "• Перетаскивание (Drag & Drop): перетащите любую программу, файл, папку или URL-ссылку в ячейку для настройки.\n" +
                              "• Мгновенное переключение между до 25 группами с навигацией в любом из 4 направлений.\n" +
                              "• Встроенные звуковые эффекты, плавное масштабирование интерфейса (50%-200%), прилипание к краям и глобальная горячая клавиша.";
                    break;
                case "pt":
                    title = "Primeiros passos e visão geral";
                    content = "O QuickLaunch Win11 é uma barra de ferramentas moderna e inicializador rápido de alto desempenho para Windows 11.\n\n" +
                              "Destaques principais:\n" +
                              "• Arquitetura nativa de 64 bits com total retrocompatibilidade com todas as configurações do registro anteriores.\n" +
                              "• Quatro temas de cor modernos (Fluent Dark, Fluent Light, Midnight Glass, Classic Retro) com opacidade e cantos arredondados.\n" +
                              "• Arraste e solte: configure atalhos arrastando programas, arquivos, pastas ou URLs diretamente para qualquer slot.\n" +
                              "• Troca instantânea entre até 25 grupos independentes com abas nas 4 direções.\n" +
                              "• Efeitos sonoros integrados, dimensionamento suave da interface (50%-200%), encaixe automático nas bordas e atalho global.";
                    break;
                case "de":
                    title = "Erste Schritte & Übersicht";
                    content = "QuickLaunch Win11 ist eine moderne Hochleistungs-Symbolleiste und ein Schnellstarter für Windows 11.\n\n" +
                              "Hauptfunktionen:\n" +
                              "• Native 64-Bit-Architektur mit nahtloser Abwärtskompatibilität zu allen bisherigen Registry-Einstellungen.\n" +
                              "• Vier moderne Farbdesigns (Fluent Dark, Fluent Light, Midnight Glass, Classic Retro) mit Deckkraft und abgerundeten Ecken.\n" +
                              "• Drag & Drop: Ziehen Sie beliebige Programme, Dateien, Ordner oder URLs auf ein Feld zur sofortigen Konfiguration.\n" +
                              "• Blitzschnelles Umschalten zwischen bis zu 25 unabhängigen Gruppen mit Registerkarten in 4 Richtungen.\n" +
                              "• Integrierte Soundeffekte, stufenlose Oberflächenskalierung (50%-200%), automatisches Andocken und globaler Hotkey.";
                    break;
                default:
                    title = "Getting Started & Overview";
                    content = "QuickLaunch Win11 is a high-performance modern desktop launcher designed for Windows 11.\n\n" +
                              "Key Features:\n" +
                              "• Native 64-bit architecture with seamless backwards compatibility with previous configurations.\n" +
                              "• Four modern color themes (Fluent Dark, Fluent Light, Midnight Glass, Classic Retro) with opacity and rounded corners.\n" +
                              "• Drag & drop any program, file, folder, or URL directly onto any slot to configure.\n" +
                              "• Instant group switching across up to 25 customizable groups with 4-direction tab navigation.\n" +
                              "• Built-in sound effects, smooth UI scaling (50% - 200%), automatic edge snapping, and global hotkey.";
                    break;
            }
        }

        private static void GetChapter1(string lang, out string title, out string content)
        {
            switch (lang)
            {
                case "zh-CN":
                    title = "鼠标手势与交互逻辑";
                    content = "日常高效手势与交互操作：\n\n" +
                              "1. 双击标题栏上卷/展开：\n" +
                              "   双击主界面顶部标题栏，可在全展开状态与微型上卷栏之间瞬间切换。\n\n" +
                              "2. 自动上卷防误触与恢复手势：\n" +
                              "   上卷状态下，鼠标快速滑过不会误触展开；只有当用户明确点击上卷条，或向其拖放文件时，才会自动平滑展开窗口。\n\n" +
                              "3. Ctrl + 鼠标滚轮界面平滑缩放：\n" +
                              "   在主界面任意位置按住 Ctrl 键并滚动鼠标滚轮，即可在 50% ~ 200% 之间无级平滑缩放整个软件界面。\n\n" +
                              "4. 屏幕边缘磁吸对齐：\n" +
                              "   拖动窗口靠近屏幕上、下、左、右边缘时，窗口会自动磁吸贴边，保持桌面整洁。\n\n" +
                              "5. 复制 / 交换 / 排列操作：\n" +
                              "   右键点击任意按钮选择复制、互换或排列，主界面顶部会出现操作横幅引导操作，点击目标卡片即可完成，按 Esc 键可随时安全取消。";
                    break;
                case "zh-TW":
                    title = "滑鼠手勢與互動邏輯";
                    content = "日常高效手勢與互動操作：\n\n" +
                              "1. 雙擊標題列上捲/展開：\n" +
                              "   按兩下主介面頂部標題列，可在全展開狀態與微型上捲列之間瞬間切換。\n\n" +
                              "2. 自動上捲防誤觸與恢復手勢：\n" +
                              "   上捲狀態下，滑鼠快速滑過不會誤觸展開；只有當使用者明確點擊上捲條，或向其拖放檔案時，才會自動平滑展開視窗。\n\n" +
                              "3. Ctrl + 滑鼠滾輪介面平滑縮放：\n" +
                              "   在主介面任意位置按住 Ctrl 鍵並滾動滑鼠滾輪，即可在 50% ~ 200% 之間無級平滑縮放整個軟體介面。\n\n" +
                              "4. 螢幕邊緣磁吸對齊：\n" +
                              "   拖動視窗靠近螢幕上、下、左、右邊緣時，視窗會自動磁吸貼邊，保持桌面整潔。\n\n" +
                              "5. 複製 / 交換 / 排列操作：\n" +
                              "   右鍵點擊任意按鈕選擇複製、互換或排列，主介面頂部會出現操作橫幅引導操作，點擊目標卡片即可完成，按 Esc 鍵可隨時安全取消。";
                    break;
                case "ja":
                    title = "マウスジェスチャーと操作ロジック";
                    content = "日常の快適なジェスチャーと操作ロジック：\n\n" +
                              "1. タイトルバーのダブルクリックでロールアップ／展開：\n" +
                              "   タイトルバーをダブルクリックすることで、展開状態と細いロールアップバーを瞬時に切り替えます。\n\n" +
                              "2. 誤操作防止ロールアップと復元：\n" +
                              "   ロールアップバー上をマウスが通過するだけでは誤展開しません。明示的にバーをクリックするかファイルをドラッグ＆ドロップしたときのみ安全に復元展開されます。\n\n" +
                              "3. Ctrl + マウスホイールによる無段階UIスケーリング：\n" +
                              "   ウィンドウ上の任意の場所で Ctrl キーを押しながらホイールを回すと、50%〜200% の間でUI全体のサイズをスムーズに拡大・縮小できます。\n\n" +
                              "4. 画面端への自動スナップ吸着：\n" +
                              "   ウィンドウを画面の端（上下左右）に近づけると自動的に吸着し、デスクトップをすっきりと整理できます。\n\n" +
                              "5. スロットの複製／入れ替え／並べ替え：\n" +
                              "   ボタンを右クリックして「複製」「入れ替え」「配置」を選択すると、上部に操作案内バナーが表示され、目的のスロットをクリックして完了できます（Escでキャンセル可能）。";
                    break;
                case "ko":
                    title = "마우스 제스처 및 상호작용";
                    content = "효율적인 일상 마우스 제스처 및 상호작용:\n\n" +
                              "1. 제목 표시줄 더블 클릭 롤업/펼치기:\n" +
                              "   제목 표시줄을 더블 클릭하여 전체 펼침 상태와 소형 롤업 막대 사이를 즉시 전환할 수 있습니다.\n\n" +
                              "2. 오작동 방지 롤업 및 안전한 복원:\n" +
                              "   롤업 상태에서 마우스가 스쳐 지나가도 실수로 창이 열리지 않습니다. 롤업 막대를 명확히 클릭하거나 파일을 끌어다 놓을 때만 안전하게 펼쳐집니다.\n\n" +
                              "3. Ctrl + 마우스 휠 부드러운 UI 확대/축소:\n" +
                              "   창 내부 어디에서나 Ctrl 키를 누른 채 마우스 휠을 굴리면 50%~200% 범위에서 UI 크기를 매끄럽게 조절할 수 있습니다.\n\n" +
                              "4. 화면 가장자리 자석 스냅 도킹:\n" +
                              "   창을 화면의 4방향 모서리에 가까이 드래그하면 자동으로 가장자리에 붙어 바탕화면을 정돈합니다.\n\n" +
                              "5. 버튼 복제 / 맞바꾸기 / 배치 작업:\n" +
                              "   버튼을 마우스 오른쪽 버튼으로 클릭하고 복제, 맞바꾸기 또는 배치를 선택한 뒤 안내 배너에 따라 대상 슬롯을 클릭하면 완료됩니다 (Esc로 언제든 취소 가능).";
                    break;
                default:
                    title = "Mouse Gestures & Interaction";
                    content = "Convenient Gestures for Daily Workflow:\n\n" +
                              "1. Double-Click Title Bar:\n" +
                              "   Toggles between Auto Roll-up and Expanded view.\n\n" +
                              "2. Roll-up Protection & Restore:\n" +
                              "   Hovering mouse over the rolled-up bar does NOT accidentally unroll. Only clicking or dropping a file will safely restore the window.\n\n" +
                              "3. Ctrl + Mouse Wheel UI Scaling:\n" +
                              "   Hold Ctrl and scroll your mouse wheel anywhere on the window to smoothly scale the interface between 50% and 200%.\n\n" +
                              "4. Snap to Screen Edge:\n" +
                              "   Moving the window near any of the 4 screen borders smoothly snaps and docks it in place.\n\n" +
                              "5. Slot Operations (Duplicate / Swap / Arrange):\n" +
                              "   Right-click any button and select Duplicate, Swap, or Arrange, then click target slot. Press Esc anytime to cancel.";
                    break;
            }
        }

        private static void GetChapter2(string lang, out string title, out string content)
        {
            switch (lang)
            {
                case "zh-CN":
                    title = "控制按钮隐藏与保护规则";
                    content = "Windows 11 安全防误触与按钮隐藏规则：\n\n" +
                              "1. 禁用最小化按钮（自动隐藏）：\n" +
                              "   在【参数设置】->【常规】勾选“禁用最小化按钮”后，右上角最小化按钮 (─) 自动隐藏；按住 Ctrl 再点击原位置可临时最小化。\n\n" +
                              "2. 禁用关闭按钮（自动隐藏）：\n" +
                              "   勾选“禁用关闭按钮”后，右上角关闭按钮 (✕) 自动隐藏；按住 Ctrl 再点击原位置可临时关闭。\n\n" +
                              "3. 禁止移动窗口：\n" +
                              "   勾选“禁止移动”后，拖动标题栏/状态栏不会移动窗口；按住 Ctrl 拖拽可临时移动。\n\n" +
                              "4. 保护选项的 Ctrl 临时提权范围：\n" +
                              "   Ctrl 仅对上述“禁止移动 / 禁用最小化 / 禁用关闭”三项生效。密码保护（更改配置保护、关闭保护）必须输入正确密码，不能通过 Ctrl 绕过。";
                    break;
                case "zh-TW":
                    title = "控制按鈕隱藏與保護規則";
                    content = "Windows 11 安全防誤觸與按鈕隱藏規則：\n\n" +
                              "1. 禁用最小化按鈕（自動隱藏）：\n" +
                              "   在【參數設定】->【一般】勾選「禁用最小化按鈕」後，右上角最小化按鈕 (─) 自動隱藏；按住 Ctrl 再點擊原位置可臨時最小化。\n\n" +
                              "2. 禁用關閉按鈕（自動隱藏）：\n" +
                              "   勾選「禁用關閉按鈕」後，右上角關閉按鈕 (✕) 自動隱藏；按住 Ctrl 再點擊原位置可臨時關閉。\n\n" +
                              "3. 禁止移動視窗：\n" +
                              "   勾選「禁止移動」後，拖曳標題列/狀態列不會移動視窗；按住 Ctrl 拖曳可臨時移動。\n\n" +
                              "4. 保護選項的 Ctrl 臨時提權範圍：\n" +
                              "   Ctrl 僅對上述「禁止移動 / 禁用最小化 / 禁用關閉」三項生效。密碼保護（變更設定保護、關閉保護）必須輸入正確密碼，無法以 Ctrl 繞過。";
                    break;
                case "ja":
                    title = "制御ボタンの非表示と保護規則";
                    content = "Windows 11 セーフティガードとボタン自動非表示のルール：\n\n" +
                              "1. 最小化ボタンの無効化（自動非表示）：\n" +
                              "   【環境設定】->【全般】で「最小化を無効にする」を有効にすると、右上の最小化ボタン(─)が自動的に非表示になります。Ctrl キーを押しながらクリックすると一時的に最小化できます。\n\n" +
                              "2. 閉じるボタンの無効化（自動非表示）：\n" +
                              "   「閉じるボタンを無効にする」を有効にすると、右上の閉じるボタン(✕)が自動的に非表示になります。Ctrl キーを押しながらクリックすると一時的に閉じられます。\n\n" +
                              "3. ウィンドウ移動の禁止：\n" +
                              "   「移動を禁止」を選択すると、タイトルバー/ステータスバーをドラッグしても移動できません。Ctrl キーを押しながらドラッグすると一時的に移動できます。\n\n" +
                              "4. Ctrl 一時バイパスの適用範囲：\n" +
                              "   Ctrl が有効なのは上記の「移動禁止 / 最小化禁止 / 閉じる禁止」の 3 項目のみです。パスワード保護（変更保護・終了保護）は正しいパスワード入力が必要で、Ctrl では回避できません。";
                    break;
                case "ko":
                    title = "제어 버튼 숨김 및 보호 규칙";
                    content = "Windows 11 안전 가드 및 버튼 자동 숨김 규칙:\n\n" +
                              "1. 최소화 버튼 비활성화 (자동 숨김):\n" +
                              "   【환경 설정】->【일반】에서 [최소화 금지]를 켜면 우측 상단 최소화 버튼(─)이 자동으로 숨겨집니다. Ctrl 키를 누른 채 클릭하면 임시로 최소화됩니다.\n\n" +
                              "2. 닫기 버튼 비활성화 (자동 숨김):\n" +
                              "   [닫기 버튼 금지]를 켜면 우측 상단 닫기 버튼(✕)이 자동으로 숨겨집니다. Ctrl 키를 누른 채 클릭하면 임시로 닫을 수 있습니다.\n\n" +
                              "3. 창 이동 금지:\n" +
                              "   [이동 금지]를 켜면 제목 표시줄/상태 표시줄을 드래그해도 창이 이동하지 않습니다. Ctrl 키를 누른 채 드래그하면 임시로 이동됩니다.\n\n" +
                              "4. Ctrl 임시 우회 적용 범위:\n" +
                              "   Ctrl은 위의 '이동 금지 / 최소화 금지 / 닫기 금지' 세 항목에만 적용됩니다. 비밀번호 보호(설정 변경 보호, 종료 보호)는 올바른 비밀번호 입력이 필요하며 Ctrl로 우회할 수 없습니다.";
                    break;
                default:
                    title = "Button Inhibit & Protection Rules";
                    content = "Windows 11 Safety Inhibit & Auto-Hide Rules:\n\n" +
                              "1. Inhibit Minimize Button (Auto-Hide):\n" +
                              "   When 'Inhibit Minimize' is enabled in Preferences -> General, the minimize button (─) is automatically hidden. Hold Ctrl and click its position to minimize temporarily.\n\n" +
                              "2. Inhibit Close Button (Auto-Hide):\n" +
                              "   When 'Inhibit Close' is enabled, the close button (✕) is automatically hidden. Hold Ctrl and click its position to close temporarily.\n\n" +
                              "3. Inhibit Move Window:\n" +
                              "   Dragging the title/status bar will not move the window. Hold Ctrl while dragging to move it temporarily.\n\n" +
                              "4. Scope of the Ctrl Override:\n" +
                              "   Ctrl only applies to the three options above (Inhibit Move / Minimize / Close). Password protection (Protect Changes / Protect Closing) always requires the correct password and cannot be bypassed with Ctrl.";
                    break;
            }
        }

        private static void GetChapter3(string lang, out string title, out string content)
        {
            switch (lang)
            {
                case "zh-CN":
                    title = "参数设置选项全解析";
                    content = "参数设置面板包含 8 个页签：\n\n" +
                              "• 常规：开机自启、总在最前、边缘磁吸、禁止最小化/关闭/移动、防止重复启动同一程序、托盘图标、全局热键；右栏含界面多语言与维护备份（重建图标、导入备份、备份导出）。其中“重建图标”会清空图标缓存并重新读取全部按钮图标，找不到目标文件的按钮将显示红叉无效图标（鼠标悬停可在状态栏/工具提示看到“图标失效”）。\n" +
                              "• 外观：4 套主题（Fluent Dark / Fluent Light / Midnight Glass / Classic Retro）、透明度、界面缩放 (50%~200%)、首选显示器、扁平按钮。\n" +
                              "• 按钮与群组：行列 (1~15 × 1~25)、群组数 (1~25)、图标大小、间距、群组导航（标签/微调箭头、位置四向）。\n" +
                              "• 字体：状态栏、按钮标题、群组标签三套独立字体（族、字号 6~36、粗体/斜体/下划线）。\n" +
                              "• 声音：6 个交互事件（启动按钮、连接网络、断开网络、切换群组、拖放对象、按钮操作），每个可设为 无 / 默认内置 / 自定义 WAV 并试听。\n" +
                              "• 文件夹：命令、参数、图标、声音、备份五类默认目录。\n" +
                              "• 网络：拨号重拨间隔（秒）与最大重拨次数。\n" +
                              "• 保护：管理密码、更改配置保护、保留配置菜单、保留拖曳支持、关闭保护。";
                    break;
                case "zh-TW":
                    title = "參數設定選項全解析";
                    content = "參數設定面板包含 8 個分頁：\n\n" +
                              "• 一般：開機自啟、總在最前、邊緣磁吸、禁止最小化/關閉/移動、防止重複啟動同一程式、系統匣圖示、全域快速鍵；右欄含介面多語言與維護備份（重建圖示、匯入備份、備份匯出）。其中「重建圖示」會清空圖示快取並重新讀取全部按鈕圖示，找不到目標檔案的按鈕將顯示紅叉無效圖示（滑鼠懸停可在狀態列/工具提示看到「圖示失效」）。\n" +
                              "• 外觀：4 套主題（Fluent Dark / Fluent Light / Midnight Glass / Classic Retro）、透明度、介面縮放 (50%~200%)、首選顯示器、扁平按鈕。\n" +
                              "• 按鈕與群組：行列 (1~15 × 1~25)、群組數 (1~25)、圖示大小、間距、群組導覽（分頁/微調箭頭、位置四向）。\n" +
                              "• 字型：狀態列、按鈕標題、群組標籤三套獨立字型（族、字號 6~36、粗體/斜體/底線）。\n" +
                              "• 聲音：6 個互動事件（啟動按鈕、連線網路、中斷網路、切換群組、拖放物件、按鈕操作），每個可設為 無 / 預設內建 / 自訂 WAV 並試聽。\n" +
                              "• 資料夾：命令、參數、圖示、聲音、備份五類預設目錄。\n" +
                              "• 網路：撥號重撥間隔（秒）與最大重撥次數。\n" +
                              "• 保護：管理密碼、變更設定保護、保留設定選單、保留拖放支援、關閉保護。";
                    break;
                case "ja":
                    title = "環境設定ガイド";
                    content = "環境設定ダイアログは 8 つのタブで構成されています：\n\n" +
                              "• 全般：自動起動、常に最前面、画面端スナップ、最小化/閉じる/移動の禁止、同一プログラムの重複起動防止、トレイアイコン、グローバルホットキー。右欄に言語切替とメンテナンス（アイコン再構築・バックアップのインポート/エクスポート）。「アイコン再構築」はアイコンキャッシュをクリアして全ボタンのアイコンを再読み込みし、対象ファイルが見つからないボタンには赤い×の無効アイコンを表示します（ホバー時にステータスバー/ツールチップへ「アイコンが見つかりません」と表示）。\n" +
                              "• 外観：4 テーマ（Fluent Dark / Fluent Light / Midnight Glass / Classic Retro）、透明度、UI スケール (50%~200%)、優先モニター、フラットボタン。\n" +
                              "• ボタンとグループ：行・列 (1~15 × 1~25)、グループ数 (1~25)、アイコンサイズ、間隔、グループナビ（タブ/スピナー、上下左右）。\n" +
                              "• フォント：ステータスバー・ボタン見出し・グループタブの 3 種類（フォント、サイズ 6~36、太字/斜体/下線）。\n" +
                              "• サウンド：6 つのイベント（ボタン起動、ネットワーク接続、ネットワーク切断、グループ切り替え、ドロップ、ボタン操作）。なし / 既定 / カスタム WAV を選択し試聴可能。\n" +
                              "• フォルダー：コマンド、引数、アイコン、サウンド、バックアップの 5 種類の既定フォルダー。\n" +
                              "• ネットワーク：再ダイヤル間隔（秒）と最大回数。\n" +
                              "• 保護：管理パスワード、変更保護、設定メニューの保持、ドラッグ＆ドロップの保持、終了保護。";
                    break;
                case "ko":
                    title = "환경 설정 안내";
                    content = "환경 설정 패널은 8개 탭으로 구성됩니다:\n\n" +
                              "• 일반: 자동 실행, 항상 위, 화면 가장자리 스냅, 최소화/닫기/이동 금지, 동일 프로그램 중복 실행 방지, 트레이 아이콘, 전역 단축키. 오른쪽에 언어 전환과 유지 관리(아이콘 재구성, 백업 가져오기/내보내기). [아이콘 재구성]은 아이콘 캐시를 비우고 모든 버튼 아이콘을 다시 읽으며, 대상 파일을 찾을 수 없는 버튼에는 빨간 X 무효 아이콘을 표시합니다(마우스를 올리면 상태 표시줄/도구 설명에 '아이콘을 찾을 수 없음' 표시).\n" +
                              "• 모양: 4가지 테마(Fluent Dark / Fluent Light / Midnight Glass / Classic Retro), 투명도, UI 배율(50%~200%), 기본 모니터, 플랫 버튼.\n" +
                              "• 버튼 및 그룹: 행/열(1~15 × 1~25), 그룹 수(1~25), 아이콘 크기, 간격, 그룹 탐색(탭/스피너, 상하좌우).\n" +
                              "• 글꼴: 상태 표시줄·버튼 캡션·그룹 탭 3종(글꼴, 크기 6~36, 굵게/기울임/밑줄).\n" +
                              "• 사운드: 6개 이벤트(버튼 실행, 네트워크 연결, 네트워크 연결 끊기, 그룹 전환, 객체 드롭, 버튼 작업). 없음 / 기본 / 사용자 지정 WAV 선택 및 미리 듣기.\n" +
                              "• 폴더: 명령, 인수, 아이콘, 사운드, 백업 5종 기본 폴더.\n" +
                              "• 네트워크: 재연결 간격(초)과 최대 재연결 횟수.\n" +
                              "• 보호: 관리 비밀번호, 변경 보호, 설정 메뉴 유지, 끌어다 놓기 유지, 종료 보호.";
                    break;
                default:
                    title = "Preferences Settings Guide";
                    content = "Preferences Dialog (8 Tabs):\n\n" +
                              "• General: auto-start with Windows, always on top, snap to edges, inhibit minimize/close/move, prevent duplicate launches of the same program, tray icon, global hotkey. The right column holds the UI language selector and maintenance (rebuild icons, import/export backup). 'Rebuild Icons' clears the icon cache and reloads every button icon; buttons whose target file cannot be found are shown with a red-X invalid icon (hover to see 'Icon not found' in the status bar/tooltip).\n" +
                              "• Appearance: 4 themes (Fluent Dark / Fluent Light / Midnight Glass / Classic Retro), opacity, UI scaling (50%~200%), preferred monitor, flat buttons.\n" +
                              "• Buttons & Groups: rows/columns (1~15 × 1~25), groups (1~25), icon size, spacing, group navigation (tabs or spinner, 4 positions).\n" +
                              "• Fonts: independent fonts for status bar, button captions and group tabs (family, size 6~36, bold/italic/underline).\n" +
                              "• Sounds: 6 events (Button Launch, Connect Network, Disconnect Network, Switch Group, Drop Object, Button Operation); each can be None / built-in default / custom WAV with test playback.\n" +
                              "• Folders: default folders for commands, parameters, icons, sounds and backups.\n" +
                              "• Network: redial interval (seconds) and maximum redial attempts.\n" +
                              "• Protection: admin password, protect changes, keep config menus, keep drag-and-drop, protect closing.";
                    break;
            }
        }

        private static void GetChapter4(string lang, out string title, out string content)
        {
            switch (lang)
            {
                case "zh-CN":
                    title = "多语言切换与纯英文备份规范";
                    content = "1. 全新多语言 (i18n) 动态国际化引擎：\n" +
                              "• 默认/自动策略：根据当前 Windows 操作系统的语言环境自动识别并加载对应语言界面；\n" +
                              "• 10 国语言支持：支持英语、简体中文、繁体中文、西班牙语、法语、俄语、葡萄牙语、德语、日语、韩语共 10 大主流语言；\n" +
                              "• 动态热切换：在【参数设置】->【常规】右栏的“界面多语言”下拉框切换语言后，对话框自动重建并即刻全量生效，所有菜单、二级子菜单、提示、状态栏与对话框全方位即时重绘，完全无需重启软件！\n\n" +
                              "2. 纯英文规范备份导出文件名：\n" +
                              "• 全局统一规范：导出备份时默认文件名完全统一为纯英文命名 'QuickLaunch_Backup_yyyyMMdd_HHmmss.reg'；\n" +
                              "• 移除所有中文字符：彻底消除非 ASCII 字符，避免在云盘同步、命令行管理或跨语言操作系统中出现编码乱码；\n" +
                              "• 高精度时间戳：精确至秒级的时间标记（yyyyMMdd_HHmmss），有效防止同名覆盖，方便版本追溯。";
                    break;
                case "zh-TW":
                    title = "多語言切換與純英文備份規範";
                    content = "1. 全新多語言 (i18n) 動態國際化引擎：\n" +
                              "• 預設/自動策略：根據目前 Windows 作業系統的語言環境自動識別並載入對應語言介面；\n" +
                              "• 10 國語言支援：支援英語、簡體中文、繁體中文、西班牙語、法語、俄語、葡萄牙語、德語、日語、韓語共 10 大主流語言；\n" +
                              "• 動態熱切換：在【參數設定】->【一般】右欄的「介面多語言」下拉選單切換語言後，對話方塊自動重建並即刻全量生效，所有功能表、二級子選單、提示、狀態列與對話方塊全方位即時重繪，完全無需重啟軟體！\n\n" +
                              "2. 純英文規範備份匯出檔案名稱：\n" +
                              "• 全域統一規範：匯出備份時預設檔案名稱完全統一為純英文命名 'QuickLaunch_Backup_yyyyMMdd_HHmmss.reg'；\n" +
                              "• 移除所有中文字元：徹底消除非 ASCII 字元，避免在雲端硬碟同步、命令列管理或跨語言作業系統中出現編碼亂碼；\n" +
                              "• 高精度時間戳記：精確至秒級的時間標記（yyyyMMdd_HHmmss），有效防止同名覆蓋，方便版本追溯。";
                    break;
                case "ja":
                    title = "多言語切り替えと純粋な英語バックアップ仕様";
                    content = "1. 多言語（i18n）動的国際化エンジン：\n" +
                              "• 自動／デフォルト設定：お使いの Windows オペレーティングシステムの言語環境を自動検出して最適な言語を表示します。\n" +
                              "• 10カ国語を完全サポート：英語、簡体字中国語、繁体字中国語、スペイン語、フランス語、ロシア語、ポルトガル語、ドイツ語、日本語、韓国語の10言語に対応。\n" +
                              "• 動的ホットスイッチング：環境設定で言語を変更すると、メインメニュー、サブメニュー、ツールチップ、ダイアログすべてが再起動不要で即座に切り替わります！\n\n" +
                              "2. 標準化された純粋な英語バックアップファイル名規則：\n" +
                              "• グローバル ASCII 仕様：デフォルトのバックアップファイル名は常に 'QuickLaunch_Backup_yyyyMMdd_HHmmss.reg' の英数字形式で生成されます。\n" +
                              "• クラウド同期やスクリプトに完全対応：非ASCII文字を含まないため、異なる言語のOSやクラウドアカウント間でも文字化けの心配が一切ありません。\n" +
                              "• 秒単位の高精度タイムスタンプ：作成日時が秒単位で記録され、意図しない上書きを確実に防ぎます。";
                    break;
                case "ko":
                    title = "다국어 전환 및 순수 영문 백업 파일명 규격";
                    content = "1. 새로운 다국어(i18n) 동적 국제화 엔진:\n" +
                              "• 기본/자동 감지: 현재 Windows 운영체제의 언어 설정을 자동으로 감지하여 적절한 언어를 표시합니다.\n" +
                              "• 10개국 언어 완벽 지원: 영어, 중국어 간체, 중국어 번체, 스페인어, 프랑스어, 러시아어, 포르투갈어, 독일어, 일본어, 한국어 지원.\n" +
                              "• 즉각적인 동적 전환: 환경 설정에서 언어를 바꾸는 즉시 모든 메뉴, 하위 팝업 메뉴, 배너, 상태 표시줄 및 대화상자가 소프트웨어 재시작 없이 즉시 적용됩니다!\n\n" +
                              "2. 순수 영문 표준 백업 파일 이름 지정:\n" +
                              "• 글로벌 표준 규격: 백업 파일 생성 시 기본 파일명이 항상 순수 영문 형태인 'QuickLaunch_Backup_yyyyMMdd_HHmmss.reg'로 통일됩니다.\n" +
                              "• 크로스 플랫폼 및 클라우드 친화적: 비-ASCII 문자를 완전히 제거하여 다른 언어 환경의 OS, 클라우드 드라이브 또는 스크립트에서도 인코딩 깨짐 현상이 전혀 없습니다.\n" +
                              "• 초 단위 고정밀 타임스탬프: 초 단위 날짜 및 시간이 포함되어 동일한 날짜에 여러 번 백업해도 덮어쓰이지 않습니다.";
                    break;
                default:
                    title = "Multi-Language & Standardized Backup Export";
                    content = "1. Multi-Language (i18n) Dynamic Localization Engine:\n" +
                              "• Auto / Default Mode: Automatically detects and matches your Windows operating system locale.\n" +
                              "• 10 Languages Supported: English, Simplified Chinese, Traditional Chinese, Spanish, French, Russian, Portuguese, German, Japanese, and Korean.\n" +
                              "• Dynamic Hot-Switching: Switching language updates all main menus, nested submenus, tooltips, banners, and dialogs instantly without restarting!\n\n" +
                              "2. Standardized English Backup File Naming:\n" +
                              "• Global ASCII Specification: Default backup files strictly follow the pure English format 'QuickLaunch_Backup_yyyyMMdd_HHmmss.reg'.\n" +
                              "• Cross-Platform & Script Friendly: Eliminates any non-ASCII characters, preventing encoding issues across cloud drives and batch backup scripts.\n" +
                              "• High-Precision Timestamp: Includes precise date and time down to seconds, preventing unintended overwrites.";
                    break;
            }
        }

        private static void GetChapter5(string lang, out string title, out string content)
        {
            switch (lang)
            {
                case "zh-CN":
                    title = "11 大系统快捷操作";
                    content = "在按钮属性的【系统操作】页签中，可为按钮分配 11 种系统级操作：\n\n" +
                              "1. 屏保 — 激活屏幕保护程序\n" +
                              "2. 运行程序 — 打开 Windows“运行”对话框\n" +
                              "3. 控制面板 — 打开控制面板\n" +
                              "4. 添加/删除程序 — 打开程序和功能（appwiz.cpl）\n" +
                              "5. 锁定屏幕 — 立即锁定计算机\n" +
                              "6. 注销 — 注销当前用户\n" +
                              "7. 关闭电脑 — 立即关机（shutdown /s /t 0）\n" +
                              "8. 重启电脑 — 立即重启（shutdown /r /t 0）\n" +
                              "9. 待机 — 进入睡眠状态\n" +
                              "10. 休眠 — 休眠到硬盘\n" +
                              "11. 电脑熄屏 — 关闭显示器省电（移动鼠标即可恢复）";
                    break;
                case "zh-TW":
                    title = "11 大系統快捷操作";
                    content = "在按鈕屬性的【系統操作】分頁中，可為按鈕分配 11 種系統級操作：\n\n" +
                              "1. 螢幕保護 — 啟動螢幕保護程式\n" +
                              "2. 執行程式 — 開啟 Windows「執行」對話方塊\n" +
                              "3. 控制台 — 開啟控制台\n" +
                              "4. 新增/移除程式 — 開啟程式和功能（appwiz.cpl）\n" +
                              "5. 鎖定電腦 — 立即鎖定電腦\n" +
                              "6. 登出 — 登出目前使用者\n" +
                              "7. 關閉電腦 — 立即關機（shutdown /s /t 0）\n" +
                              "8. 重新啟動 — 立即重新啟動（shutdown /r /t 0）\n" +
                              "9. 睡眠 — 進入睡眠狀態\n" +
                              "10. 休眠 — 休眠至硬碟\n" +
                              "11. 關閉螢幕 — 關閉顯示器省電（移動滑鼠即可恢復）";
                    break;
                case "ja":
                    title = "11種類のシステム操作";
                    content = "ボタンプロパティの【システム操作】タブで、11種類のシステム操作を割り当てられます：\n\n" +
                              "1. スクリーンセーバー — スクリーンセーバーを起動\n" +
                              "2. ファイル名を指定して実行 — Windows の「実行」ダイアログを表示\n" +
                              "3. コントロール パネル — コントロール パネルを開く\n" +
                              "4. プログラムの追加と削除 — 「プログラムと機能」(appwiz.cpl) を開く\n" +
                              "5. 画面ロック — コンピューターを即座にロック\n" +
                              "6. サインアウト — 現在のユーザーをサインアウト\n" +
                              "7. シャットダウン — 即座に電源をオフ (shutdown /s /t 0)\n" +
                              "8. 再起動 — 即座に再起動 (shutdown /r /t 0)\n" +
                              "9. スリープ — スリープ状態へ移行\n" +
                              "10. 休止状態 — ハードディスクへ休止\n" +
                              "11. ディスプレイ消灯 — モニターの電源をオフにして省電力 (マウス操作で復帰)";
                    break;
                case "ko":
                    title = "11가지 시스템 바로가기 작업";
                    content = "버튼 속성의 [시스템 작업] 탭에서 11가지 시스템 작업을 할당할 수 있습니다:\n\n" +
                              "1. 화면 보호기 — 화면 보호기 실행\n" +
                              "2. 실행 — Windows '실행' 대화 상자 표시\n" +
                              "3. 제어판 — 제어판 열기\n" +
                              "4. 프로그램 추가/제거 — 프로그램 및 기능(appwiz.cpl) 열기\n" +
                              "5. 화면 잠금 — 컴퓨터 즉시 잠금\n" +
                              "6. 로그아웃 — 현재 사용자 로그아웃\n" +
                              "7. 시스템 종료 — 즉시 종료(shutdown /s /t 0)\n" +
                              "8. 다시 시작 — 즉시 다시 시작(shutdown /r /t 0)\n" +
                              "9. 절전 — 절전 모드로 전환\n" +
                              "10. 최대 절전 — 최대 절전 모드로 전환\n" +
                              "11. 모니터 끄기 — 모니터 전원을 꺼서 절전(마우스 이동으로 복귀)";
                    break;
                default:
                    title = "11 Built-in System Actions";
                    content = "In Button Properties -> System Actions tab, assign any slot one of 11 system commands:\n\n" +
                              "1. Screen Saver — Activate the screen saver\n" +
                              "2. Run Dialog — Show the Windows Run dialog\n" +
                              "3. Control Panel — Open Control Panel\n" +
                              "4. Add/Remove Programs — Open Programs and Features (appwiz.cpl)\n" +
                              "5. Lock Computer — Lock the workstation immediately\n" +
                              "6. Log Off — Log off the current user\n" +
                              "7. Shut Down — Shut down immediately (shutdown /s /t 0)\n" +
                              "8. Restart — Restart immediately (shutdown /r /t 0)\n" +
                              "9. Sleep — Enter sleep state\n" +
                              "10. Hibernate — Hibernate to disk\n" +
                              "11. Turn Off Monitor — Power off the display (move the mouse to wake)";
                    break;
            }
        }

        private static void GetChapter6(string lang, out string title, out string content)
        {
            switch (lang)
            {
                case "zh-CN":
                    title = "常用快捷键与常见问题";
                    content = "常用快捷键：\n" +
                              "• F1：打开多语言帮助文档\n" +
                              "• Ctrl + Tab：极速切换到下一个群组\n" +
                              "• Ctrl + Shift + Tab：切换到上一个群组\n" +
                              "• Ctrl + 鼠标滚轮：无级调节界面缩放比例 (50% ~ 200%)\n" +
                              "• Esc：退出或取消当前复制/交换/排列操作\n" +
                              "• Alt + 单击槽位：直接打开该按钮的属性对话框\n\n" +
                              "常见问题解答 (FAQ)：\n" +
                              "问：如何迁移或备份我的按钮配置？\n" +
                              "答：右键点击任意空白处选择【参数】-> 在【常规】页签右栏“维护与备份”区点击【备份导出】，将生成标准的 .reg 注册表备份文件；还原时点击【导入备份】。\n\n" +
                              "问：为什么主界面右上角的关闭按钮或最小化按钮消失了？\n" +
                              "答：这是因为开启了【禁用关闭按钮】或【禁止最小化】安全保护，系统自动隐藏了对应按钮以防误触；按住 Ctrl 键点击右上角仍可执行关闭或最小化。\n\n" +
                              "问：切换语言后菜单如何刷新？\n" +
                              "答：在参数设置中选择任意语言后点击确定，所有主菜单、二级子菜单、托盘及对话框均会即时重绘更新。";
                    break;
                case "zh-TW":
                    title = "常用快捷鍵與常見問題";
                    content = "常用快捷鍵：\n" +
                              "• F1：開啟多語言說明文件\n" +
                              "• Ctrl + Tab：極速切換至下一個群組\n" +
                              "• Ctrl + Shift + Tab：切換至上一個群組\n" +
                              "• Ctrl + 滑鼠滾輪：無級調節介面縮放比例 (50% ~ 200%)\n" +
                              "• Esc：退出或取消目前複製/交換/排列操作\n" +
                              "• Alt + 單擊槽位：直接開啟該按鈕的屬性對話方塊\n\n" +
                              "常見問題解答 (FAQ)：\n" +
                              "問：如何遷移或備份我的按鈕設定？\n" +
                              "答：右鍵點擊任意空白處選擇【參數】-> 在【一般】分頁右欄「維護與備份」區點擊【備份匯出】，將生成標準的 .reg 登錄檔備份檔案；還原時點擊【匯入備份】。\n\n" +
                              "問：為什麼主介面右上角的關閉按鈕或最小化按鈕消失了？\n" +
                              "答：這是因為開啟了【禁用關閉按鈕】或【禁止最小化】安全保護，系統自動隱藏了對應按鈕以防誤觸；按住 Ctrl 鍵點擊右上角仍可執行關閉或最小化。\n\n" +
                              "問：切換語言後功能表如何重新整理？\n" +
                              "答：在參數設定中選擇任意語言後點擊確定，所有主功能表、二級子選單、工具列及對話方塊均會即時重繪更新。";
                    break;
                case "ja":
                    title = "ショートカットキーとよくある質問";
                    content = "よく使うショートカットキー：\n" +
                              "• F1：多言語ヘルプドキュメントを開く\n" +
                              "• Ctrl + Tab：次のグループへ瞬時に切り替え\n" +
                              "• Ctrl + Shift + Tab：前のグループへ切り替え\n" +
                              "• Ctrl + マウスホイール：UIスケーリングを無段階調整 (50%〜200%)\n" +
                              "• Esc：複製・入れ替え・並べ替えのキャンセル\n" +
                              "• Alt + スロットをクリック：そのボタンのプロパティを開く\n\n" +
                              "よくある質問 (FAQ)：\n" +
                              "Q: ボタン設定のバックアップや移行はどうすればいいですか？\n" +
                              "A: 右クリックメニューから [設定] を開き、[全般] タブ右側の [メンテナンスとバックアップ] にある [バックアップのエクスポート] をクリックすると標準の .reg ファイルが生成されます。復元は [バックアップのインポート] から行います。\n\n" +
                              "Q: なぜ右上にある「閉じる」や「最小化」ボタンが消えたのですか？\n" +
                              "A: 環境設定で「閉じるボタンの無効化」または「最小化の無効化」がオンになっているため、誤操作防止として自動的に非表示になっています。Ctrl キーを押しながらクリックすることで操作可能です。\n\n" +
                              "Q: 言語を変更した場合、メニューは更新されますか？\n" +
                              "A: はい。設定画面で言語を選んでOKを押すと、メインメニュー、サブメニュー、タスクトレイメニューすべてが即座に選択した言語で再構築されます。";
                    break;
                case "ko":
                    title = "단축키 및 자주 묻는 질문";
                    content = "자주 사용하는 바로가기 키:\n" +
                              "• F1: 다국어 도움말 문서 열기\n" +
                              "• Ctrl + Tab: 다음 그룹으로 초고속 전환\n" +
                              "• Ctrl + Shift + Tab: 이전 그룹으로 전환\n" +
                              "• Ctrl + 마우스 휠: UI 확대/축소 비율 무단계 조절 (50% ~ 200%)\n" +
                              "• Esc: 복제, 맞바꾸기 또는 배치 작업 즉시 취소\n" +
                              "• Alt + 슬롯 클릭: 해당 버튼의 속성 대화 상자 열기\n\n" +
                              "자주 묻는 질문 (FAQ):\n" +
                              "Q: 버튼 설정을 백업하거나 다른 PC로 이전하려면 어떻게 하나요?\n" +
                              "A: 마우스 오른쪽 버튼을 클릭하여 [환경 설정]을 연 뒤 [일반] 탭 오른쪽 [유지 관리 및 백업] 영역에서 [백업 내보내기]를 클릭하면 표준 .reg 레지스트리 백업 파일이 생성됩니다. 복원은 [백업 가져오기]에서 합니다.\n\n" +
                              "Q: 제목 표시줄 우측 상단의 닫기 또는 최소화 버튼이 왜 사라졌나요?\n" +
                              "A: [닫기 금지] 또는 [최소화 금지] 안전 보호 기능이 활성화되어 실수 방지를 위해 자동으로 숨겨졌기 때문입니다. Ctrl 키를 누른 채 클릭하면 언제든 동작합니다.\n\n" +
                              "Q: 언어를 변경하면 메뉴가 즉시 반영되나요?\n" +
                              "A: 네, 환경 설정에서 원하는 언어를 선택하고 확인을 누르면 모든 메인 메뉴, 2차 하위 메뉴, 트레이 메뉴 및 대화상자가 소프트웨어 재시작 없이 즉시 새 언어로 다시 그려집니다.";
                    break;
                default:
                    title = "Hotkeys & Frequently Asked Questions";
                    content = "Hotkeys:\n" +
                              "• F1: Open Help Documentation\n" +
                              "• Ctrl + Tab: Switch to next group\n" +
                              "• Ctrl + Shift + Tab: Switch to previous group\n" +
                              "• Ctrl + Mouse Wheel: Adjust UI scale percentage (50% - 200%)\n" +
                              "• Esc: Cancel pending Duplicate / Swap / Arrange operation\n" +
                              "• Alt + Click a slot: Open that button's Properties dialog directly\n\n" +
                              "FAQ:\n" +
                              "Q: How do I backup my configuration?\n" +
                              "A: Right-click -> Preferences -> General tab -> Maintenance & Backup section -> Backup & Export (.reg). To restore, click Import Backup.\n\n" +
                              "Q: Why did the close button disappear?\n" +
                              "A: You have 'Inhibit Close' enabled. Hold Ctrl and click to close, or uncheck it in Preferences.\n\n" +
                              "Q: Do menus update immediately when changing languages?\n" +
                              "A: Yes, all main context menus, nested submenus, tray menus, and dialogs are rebuilt dynamically without restarting.";
                    break;
            }
        }
    }
}
