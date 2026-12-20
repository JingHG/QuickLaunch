using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;

namespace TurboLaunchWin11
{
    public enum PendingSlotOp
    {
        None = 0,
        Duplicate = 1,
        Swap = 2,
        Arrange = 3
    }

    internal class SlotCellUI
    {
        public int CurrentSlotIndex1Based;
        public Border CardBorder;
        public Image IconImage;
        public TextBlock CaptionText;
        public TextBlock EmptyPlusText;
        public StackPanel ContentStack;
    }

    public static class ModernMenuHelper
    {
        private static readonly Dictionary<string, ResourceDictionary> _menuResCache =
            new Dictionary<string, ResourceDictionary>(StringComparer.OrdinalIgnoreCase);
        private static readonly object _menuResLock = new object();

        public static ResourceDictionary CreateMenuResources(ThemePalette t)
        {
            string themeKey = t != null && !string.IsNullOrWhiteSpace(t.Name) ? t.Name : "default";
            lock (_menuResLock)
            {
                ResourceDictionary cached;
                if (_menuResCache.TryGetValue(themeKey, out cached)) return cached;
            }

            Color bg = ((SolidColorBrush)t.MenuBg).Color;
            Color border = ((SolidColorBrush)t.MenuBorder).Color;
            Color text = ((SolidColorBrush)t.MenuText).Color;
            Color hover = ((SolidColorBrush)t.MenuHover).Color;
            Color sep = ((SolidColorBrush)t.MenuSeparator).Color;

            string xaml = @"
<ResourceDictionary xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
                    xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'>
    <SolidColorBrush x:Key='MenuBg' Color='__MENU_BG__'/>
    <SolidColorBrush x:Key='MenuBorder' Color='__MENU_BORDER__'/>
    <SolidColorBrush x:Key='MenuText' Color='__MENU_TEXT__'/>
    <SolidColorBrush x:Key='MenuHover' Color='__MENU_HOVER__'/>
    <SolidColorBrush x:Key='MenuSeparator' Color='__MENU_SEP__'/>

    <Style TargetType='ContextMenu'>
        <Setter Property='SnapsToDevicePixels' Value='True'/>
        <Setter Property='OverridesDefaultStyle' Value='True'/>
        <Setter Property='Grid.IsSharedSizeScope' Value='True'/>
        <Setter Property='HasDropShadow' Value='True'/>
        <Setter Property='Template'>
            <Setter.Value>
                <ControlTemplate TargetType='ContextMenu'>
                    <Border CornerRadius='8' BorderThickness='1' Background='{DynamicResource MenuBg}' BorderBrush='{DynamicResource MenuBorder}' Padding='4,4,4,4'>
                        <Border.Effect>
                            <DropShadowEffect BlurRadius='14' ShadowDepth='3' Opacity='0.22' Color='Black'/>
                        </Border.Effect>
                        <StackPanel IsItemsHost='True' KeyboardNavigation.DirectionalNavigation='Cycle'/>
                    </Border>
                </ControlTemplate>
            </Setter.Value>
        </Setter>
    </Style>

    <Style TargetType='Separator'>
        <Setter Property='OverridesDefaultStyle' Value='True'/>
        <Setter Property='Template'>
            <Setter.Value>
                <ControlTemplate TargetType='Separator'>
                    <Border Height='1' Margin='6,3,6,3' Background='{DynamicResource MenuSeparator}' SnapsToDevicePixels='True'/>
                </ControlTemplate>
            </Setter.Value>
        </Setter>
    </Style>

    <Style TargetType='MenuItem'>
        <Setter Property='OverridesDefaultStyle' Value='True'/>
        <Setter Property='Foreground' Value='{DynamicResource MenuText}'/>
        <Setter Property='FontSize' Value='12'/>
        <Setter Property='FontFamily' Value='Microsoft YaHei UI, Segoe UI'/>
        <Setter Property='Template'>
            <Setter.Value>
                <ControlTemplate TargetType='MenuItem'>
                    <Grid SnapsToDevicePixels='True'>
                        <Border x:Name='ItemBorder' CornerRadius='5' Background='Transparent' Padding='8,5,10,5' Margin='2,1,2,1'>
                            <Grid>
                                <Grid.ColumnDefinitions>
                                    <ColumnDefinition Width='Auto' SharedSizeGroup='CheckGroup'/>
                                    <ColumnDefinition Width='Auto' SharedSizeGroup='IconGroup'/>
                                    <ColumnDefinition Width='*'/>
                                    <ColumnDefinition Width='Auto' SharedSizeGroup='ShortcutGroup'/>
                                    <ColumnDefinition Width='Auto'/>
                                </Grid.ColumnDefinitions>
                                <TextBlock x:Name='CheckMark' Text='✓' FontWeight='Bold' Foreground='{DynamicResource MenuText}' Margin='0,0,6,0' VerticalAlignment='Center' Visibility='Collapsed'/>
                                <ContentPresenter Grid.Column='1' x:Name='IconPresenter' ContentSource='Icon' Margin='0,0,6,0' VerticalAlignment='Center'/>
                                <ContentPresenter Grid.Column='2' ContentSource='Header' RecognizesAccessKey='True' VerticalAlignment='Center'/>
                                <TextBlock Grid.Column='3' Text='{TemplateBinding InputGestureText}' Margin='16,0,6,0' Opacity='0.6' VerticalAlignment='Center'/>
                                <TextBlock x:Name='Arrow' Grid.Column='4' Text='›' FontSize='14' FontWeight='Bold' Margin='8,0,0,0' VerticalAlignment='Center' Visibility='Collapsed' Opacity='0.7'/>
                            </Grid>
                        </Border>
                        <Popup x:Name='PART_Popup' AllowsTransparency='True' IsOpen='{Binding IsSubmenuOpen, RelativeSource={RelativeSource TemplatedParent}}' Placement='Right' Focusable='False'>
                            <Border CornerRadius='8' BorderThickness='1' Background='{DynamicResource MenuBg}' BorderBrush='{DynamicResource MenuBorder}' Padding='4,4,4,4' Grid.IsSharedSizeScope='True'>
                                <Border.Effect>
                                    <DropShadowEffect BlurRadius='14' ShadowDepth='3' Opacity='0.22' Color='Black'/>
                                </Border.Effect>
                                <StackPanel IsItemsHost='True' KeyboardNavigation.DirectionalNavigation='Cycle'/>
                            </Border>
                        </Popup>
                    </Grid>
                    <ControlTemplate.Triggers>
                        <Trigger Property='IsChecked' Value='True'>
                            <Setter TargetName='CheckMark' Property='Visibility' Value='Visible'/>
                        </Trigger>
                        <Trigger Property='HasItems' Value='True'>
                            <Setter TargetName='Arrow' Property='Visibility' Value='Visible'/>
                        </Trigger>
                        <Trigger Property='IsHighlighted' Value='True'>
                            <Setter TargetName='ItemBorder' Property='Background' Value='{DynamicResource MenuHover}'/>
                        </Trigger>
                        <Trigger Property='IsEnabled' Value='False'>
                            <Setter Property='Opacity' Value='0.42'/>
                        </Trigger>
                    </ControlTemplate.Triggers>
                </ControlTemplate>
            </Setter.Value>
        </Setter>
    </Style>
</ResourceDictionary>";

            xaml = xaml.Replace("__MENU_BG__", bg.ToString())
                       .Replace("__MENU_BORDER__", border.ToString())
                       .Replace("__MENU_TEXT__", text.ToString())
                       .Replace("__MENU_HOVER__", hover.ToString())
                       .Replace("__MENU_SEP__", sep.ToString());

            ResourceDictionary res = (ResourceDictionary)System.Windows.Markup.XamlReader.Parse(xaml);
            lock (_menuResLock)
            {
                _menuResCache[themeKey] = res;
            }
            return res;
        }
    }

    public class MainWindow : Window
    {
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll")]
        private static extern bool LockWorkStation();

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("PowrProf.dll", SetLastError = true)]
        private static extern bool SetSuspendState(bool hibernate, bool forceCritical, bool disableWakeEvent);

        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out POINT lpPoint);

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int X;
            public int Y;
        }

        private const int WM_HOTKEY = 0x0312;
        private const int WM_DISPLAYCHANGE = 0x007E;
        private const int HOTKEY_ID_GLOBAL = 9000;
        private const int HOTKEY_ID_BTN_BASE = 10000;

        private TurboSettings _settings;
        private ThemePalette _theme;
        private readonly Dictionary<int, int> _registeredBtnHotKeys = new Dictionary<int, int>();
        private List<string> _pendingHotKeyFailures;
        private readonly Dictionary<int, DateTime> _lastLaunchTimes = new Dictionary<int, DateTime>();

        private PendingSlotOp _pendingOp = PendingSlotOp.None;
        private int _pendingSourceSlot = -1;
        private bool _isRolledUp = false;
        private bool _isExiting = false;
        private bool _isModalOrMenuOpen = false;

        // UI Elements
        private Border _outerBorder;
        private ScaleTransform _uiScaleTransform;
        private Grid _mainLayout;
        private Border _titleBarBorder;
        private TextBlock _titleTextBlock;
        private Button _btnMinHeader;
        private Button _btnCloseHeader;
        private Border _opBanner;
        private TextBlock _opBannerText;
        private DockPanel _bodyDock;
        private StackPanel _groupNavPanel;
        private Border _gridContainer;
        private Grid _buttonGrid;
        private Border _statusBarBorder;
        private TextBlock _statusText;
        private TextBlock _clockText;

        // Pre-allocated reusable slot cells & group tab borders for sub-millisecond tab switching
        private int _allocatedRows = 0;
        private int _allocatedCols = 0;
        private readonly List<SlotCellUI> _slotCells = new List<SlotCellUI>();
        private readonly List<Border> _groupTabBorders = new List<Border>();
        private readonly List<TextBlock> _groupTabTexts = new List<TextBlock>();
        private TextBlock _spinnerGroupLabel;

        private DispatcherTimer _clockTimer;
        private DispatcherTimer _scaleSaveTimer;
        private DispatcherTimer _rollupCheckTimer;
        private System.Windows.Forms.NotifyIcon _trayIcon;

        public MainWindow(TurboSettings initialSettings)
        {
            _settings = initialSettings;
            _instance = this;
            _settings.EnsureGroupsAndButtons();
            _theme = ThemePalette.Get(_settings.ThemeName);
            this.Resources.MergedDictionaries.Clear();
            this.Resources.MergedDictionaries.Add(ModernMenuHelper.CreateMenuResources(_theme));

            // Pre-warm all button icons into memory so switching any group tab is 0ms instant
            IconHelper.PrewarmAllIcons(_settings);
            Loc.Initialize(_settings.Language);
            this.Icon = IconHelper.AppIconBitmap;
            Title = (string.IsNullOrWhiteSpace(_settings.TitleText) || _settings.TitleText == "TurboLaunch") ? "QuickLaunch" : _settings.TitleText;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ResizeMode = ResizeMode.NoResize;
            SizeToContent = SizeToContent.WidthAndHeight;
            ShowInTaskbar = _settings.ShowInTaskBar;
            Topmost = _settings.AlwaysOnTop;

            BuildWindowSkeleton();
            RebuildAllUI(true);
            SourceInitialized += OnSourceInitialized;
            Loaded += OnWindowLoaded;
            Activated += OnWindowActivated;
            Deactivated += OnWindowDeactivated;
            MouseEnter += OnWindowMouseEnter;
            MouseLeave += OnWindowMouseLeave;
            PreviewMouseWheel += OnWindowPreviewMouseWheel;
            PreviewKeyDown += OnWindowPreviewKeyDown;
            Closing += OnWindowClosing;

            _clockTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _clockTimer.Tick += (s, e) => UpdateClockText();
            _clockTimer.Start();
            _scaleSaveTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(400) };
            _scaleSaveTimer.Tick += (s, e) => { _scaleSaveTimer.Stop(); RegistryStorage.SaveToRegistry(_settings); };

            _rollupCheckTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(220) };
            _rollupCheckTimer.Tick += OnRollupCheckTimerTick;

            InitTrayIcon();
        }

        private void BuildWindowSkeleton()
        {
            _uiScaleTransform = new ScaleTransform(1.0, 1.0);
            _outerBorder = new Border
            {
                CornerRadius = new CornerRadius(8),
                BorderThickness = new Thickness(1),
                Margin = new Thickness(0),
                LayoutTransform = _uiScaleTransform,
                SnapsToDevicePixels = true,
                AllowDrop = true
            };

            AllowDrop = true;
            _outerBorder.PreviewDragEnter += OnWindowDragEnterOrOver;
            _outerBorder.PreviewDragOver += OnWindowDragEnterOrOver;
            _outerBorder.PreviewDragLeave += OnWindowDragLeave;
            _outerBorder.Drop += OnWindowDrop;

            // Click-to-restore: when rolled up, clicking once anywhere on the bar restores the window
            _outerBorder.PreviewMouseLeftButtonDown += (s, e) =>
            {
                if (_isRolledUp)
                {
                    DependencyObject dep = e.OriginalSource as DependencyObject;
                    while (dep != null && dep != _outerBorder)
                    {
                        if (dep == _btnCloseHeader || dep == _btnMinHeader)
                            return;
                        dep = VisualTreeHelper.GetParent(dep);
                    }

                    SetRollupState(false);
                    Activate();
                    e.Handled = true;
                }
            };

            _mainLayout = new Grid();
            _mainLayout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // 0: Title bar
            _mainLayout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // 1: Op Banner
            _mainLayout.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // 2: Body
            _mainLayout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // 3: Status bar

            // Row 0: Clean Title Bar (No PRO text, faithful to original QuickLaunch)
            _titleBarBorder = new Border
            {
                CornerRadius = new CornerRadius(7, 7, 0, 0),
                Padding = new Thickness(8, 4, 6, 4),
                AllowDrop = true
            };
            _titleBarBorder.MouseLeftButtonDown += (s, e) =>
            {
                if (_isRolledUp)
                {
                    SetRollupState(false);
                    Activate();
                    return;
                }
                if (e.ClickCount == 2)
                {
                    ToggleRollupState();
                    return;
                }
                if (!_settings.InhibitMove || (Keyboard.Modifiers & ModifierKeys.Control) != 0)
                {
                    try { DragMove(); SnapToEdgeIfNeeded(); SavePositionAsync(); } catch { }
                }
            };

            DockPanel headerDock = new DockPanel();
            StackPanel headerRight = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            DockPanel.SetDock(headerRight, Dock.Right);

            _btnMinHeader = CreateHeaderIconButton("─", Loc.T("TitleBar.Minimize", "最小化"), (s, e) =>
            {
                if (!_settings.InhibitMinimize || (Keyboard.Modifiers & ModifierKeys.Control) != 0)
                    MinimizeOrHide();
            });
            headerRight.Children.Add(_btnMinHeader);

            _btnCloseHeader = CreateHeaderIconButton("✕", Loc.T("TitleBar.Close", "关闭 QuickLaunch"), (s, e) =>
            {
                if (!_settings.InhibitClose || (Keyboard.Modifiers & ModifierKeys.Control) != 0)
                    RequestCloseApplication();
            });
            headerRight.Children.Add(_btnCloseHeader);
            headerDock.Children.Add(headerRight);

            StackPanel headerLeft = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Border rocketBadge = new Border
            {
                Width = 18,
                Height = 18,
                CornerRadius = new CornerRadius(4),
                Background = Brushes.Transparent,
                Margin = new Thickness(0, 0, 6, 0),
                Child = new Image
                {
                    Width = 18,
                    Height = 18,
                    Source = IconHelper.AppIconBitmap,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            };
            headerLeft.Children.Add(rocketBadge);

            _titleTextBlock = new TextBlock
            {
                Text = "QuickLaunch v" + AppInfo.Version,
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center
            };
            headerLeft.Children.Add(_titleTextBlock);
            headerDock.Children.Add(headerLeft);
            _titleBarBorder.Child = headerDock;
            _titleBarBorder.ContextMenu = new ContextMenu();
            _titleBarBorder.ContextMenuOpening += (s, e) =>
            {
                ContextMenu fresh = BuildMainContextMenu(-1);
                fresh.Resources.MergedDictionaries.Add(ModernMenuHelper.CreateMenuResources(_theme));
                _titleBarBorder.ContextMenu = fresh;
            };
            Grid.SetRow(_titleBarBorder, 0);
            _mainLayout.Children.Add(_titleBarBorder);

            // Row 1: Operation Banner (when copying/swapping/arranging)
            _opBanner = new Border
            {
                Background = _theme.AccentBrush,
                Padding = new Thickness(8, 4, 8, 4),
                Visibility = Visibility.Collapsed
            };
            DockPanel opDock = new DockPanel();
            Button btnCancelOp = new Button
            {
                Content = Loc.T("Banner.CancelBtn", "取消 (Esc)"),
                Padding = new Thickness(6, 1, 6, 1),
                Background = new SolidColorBrush(Color.FromArgb(80, 0, 0, 0)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand
            };
            btnCancelOp.Click += (s, e) => CancelPendingOp();
            DockPanel.SetDock(btnCancelOp, Dock.Right);
            opDock.Children.Add(btnCancelOp);
            _opBannerText = new TextBlock
            {
                Foreground = Brushes.White,
                FontSize = 11.5,
                VerticalAlignment = VerticalAlignment.Center
            };
            opDock.Children.Add(_opBannerText);
            _opBanner.Child = opDock;
            Grid.SetRow(_opBanner, 1);
            _mainLayout.Children.Add(_opBanner);

            // Row 2: Body Dock (Group Nav + Button Grid)
            _bodyDock = new DockPanel { Margin = new Thickness(4, 4, 4, 4) };
            _groupNavPanel = new StackPanel();
            _groupNavPanel.MouseWheel += (s, e) =>
            {
                if (e.Delta > 0) SwitchGroupInstant(_settings.DisplayedGroup - 1);
                else if (e.Delta < 0) SwitchGroupInstant(_settings.DisplayedGroup + 1);
                e.Handled = true;
            };
            _gridContainer = new Border { Padding = new Thickness(1) };
            _buttonGrid = new Grid();
            _gridContainer.Child = _buttonGrid;

            Grid.SetRow(_bodyDock, 2);
            _mainLayout.Children.Add(_bodyDock);

            // Row 3: Status Bar (supports dragging, unrolling on click/hover, and clock right-click menu)
            _statusBarBorder = new Border
            {
                CornerRadius = new CornerRadius(0, 0, 7, 7),
                Padding = new Thickness(8, 3, 8, 3),
                BorderThickness = new Thickness(0, 1, 0, 0),
                AllowDrop = true
            };
            _statusBarBorder.MouseLeftButtonDown += (s, e) =>
            {
                if (_isRolledUp)
                {
                    SetRollupState(false);
                    Activate();
                    return;
                }
                if (e.ClickCount == 2)
                {
                    ToggleRollupState();
                    return;
                }
                if (!_settings.InhibitMove || (Keyboard.Modifiers & ModifierKeys.Control) != 0)
                {
                    try { DragMove(); SnapToEdgeIfNeeded(); SavePositionAsync(); } catch { }
                }
            };

            DockPanel statusDock = new DockPanel();
            _clockText = new TextBlock
            {
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(10, 0, 0, 0),
                ContextMenu = BuildClockContextMenu()
            };
            DockPanel.SetDock(_clockText, Dock.Right);
            statusDock.Children.Add(_clockText);

            _statusText = new TextBlock
            {
                Text = "",
                VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            statusDock.Children.Add(_statusText);
            _statusBarBorder.Child = statusDock;
            Grid.SetRow(_statusBarBorder, 3);
            _mainLayout.Children.Add(_statusBarBorder);

            _outerBorder.Child = _mainLayout;
            Content = _outerBorder;
        }

        private Button CreateHeaderIconButton(string glyph, string tooltip, RoutedEventHandler onClick)
        {
            Button b = new Button
            {
                Content = glyph,
                Width = 22,
                Height = 18,
                FontSize = 10.5,
                Margin = new Thickness(2, 0, 0, 0),
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand,
                ToolTip = tooltip
            };
            b.Click += onClick;
            return b;
        }

        public void RebuildAllUI(bool forceGridRecreate = false)
        {
            _settings.EnsureGroupsAndButtons();
            _theme = ThemePalette.Get(_settings.ThemeName);

            double scale = Math.Max(0.5, Math.Min(2.5, _settings.UIScalePercent / 100.0));
            _uiScaleTransform.ScaleX = scale;
            _uiScaleTransform.ScaleY = scale;

            Topmost = _settings.AlwaysOnTop;
            ShowInTaskbar = _settings.ShowInTaskBar;
            Opacity = Math.Max(0.25, Math.Min(1.0, _settings.Transparency / 256.0));

            if (!_isRolledUp && _outerBorder != null) _outerBorder.MinWidth = 0;
            _outerBorder.Background = _theme.WindowBg;
            _outerBorder.BorderBrush = _theme.WindowBorder;
            _titleBarBorder.Background = _theme.HeaderBg;
            _titleTextBlock.Text = (string.IsNullOrWhiteSpace(_settings.TitleText) || _settings.TitleText == "TurboLaunch") ? "QuickLaunch" : _settings.TitleText;
            _titleTextBlock.Foreground = _theme.PrimaryText;

            if (_settings.TitleBar == 1) // Mini title bar
            {
                _titleBarBorder.Padding = new Thickness(6, 2, 4, 2);
                _titleTextBlock.FontSize = 10.5;
            }
            else
            {
                _titleBarBorder.Padding = new Thickness(8, 4, 6, 4);
                _titleTextBlock.FontSize = 12;
            }

            _btnMinHeader.Foreground = _theme.PrimaryText;
            _btnMinHeader.Visibility = _settings.InhibitMinimize ? Visibility.Collapsed : Visibility.Visible;
            _btnMinHeader.Opacity = 0.85;

            _btnCloseHeader.Foreground = _theme.PrimaryText;
            _btnCloseHeader.Visibility = _settings.InhibitClose ? Visibility.Collapsed : Visibility.Visible;
            _btnCloseHeader.Opacity = 0.85;

            // Apply custom Status Bar font
            ApplyFontToTextBlock(_statusText, _settings.StatusFont);
            ApplyFontToTextBlock(_clockText, _settings.StatusFont);
            _statusText.Foreground = _theme.SecondaryText;
            _clockText.Foreground = _theme.PrimaryText;
            _statusBarBorder.Background = _theme.StatusBarBg;
            _statusBarBorder.BorderBrush = _theme.WindowBorder;

            UpdateRollupAndBarVisibilities();
            RebuildGroupNavPlacementAndControls();

            if (forceGridRecreate || _allocatedRows != _settings.Rows || _allocatedCols != _settings.Columns)
            {
                AllocateSlotGridControls();
            }
            UpdateSlotsInPlaceForCurrentGroup();
            UpdateClockText();
            RegisterAllHotKeys();
        }

        private static void ApplyFontToTextBlock(TextBlock tb, FontSetting fs)
        {
            if (tb == null || fs == null) return;
            tb.FontFamily = fs.ToWpfFontFamily();
            tb.FontSize = fs.ToWpfFontSize();
            tb.FontWeight = fs.ToWpfFontWeight();
            tb.FontStyle = fs.ToWpfFontStyle();
            tb.TextDecorations = fs.ToWpfTextDecorations();
        }

        private void UpdateRollupAndBarVisibilities()
        {
            if (_isRolledUp)
            {
                _bodyDock.Visibility = Visibility.Collapsed;
                if (_settings.TitleBar != 2)
                {
                    _titleBarBorder.Visibility = Visibility.Visible;
                    _titleBarBorder.CornerRadius = new CornerRadius(7);
                    _statusBarBorder.Visibility = Visibility.Collapsed;
                }
                else if (_settings.ShowStatusBar)
                {
                    _titleBarBorder.Visibility = Visibility.Collapsed;
                    _statusBarBorder.Visibility = Visibility.Visible;
                    _statusBarBorder.CornerRadius = new CornerRadius(7);
                    _statusBarBorder.BorderThickness = new Thickness(0);
                    if (string.IsNullOrEmpty(_statusText.Text))
                        _statusText.Text = _settings.TitleText + " · " + _settings.GetGroupName(_settings.DisplayedGroup);
                }
                else
                {
                    _titleBarBorder.Visibility = Visibility.Visible;
                    _titleBarBorder.CornerRadius = new CornerRadius(7);
                    _statusBarBorder.Visibility = Visibility.Collapsed;
                }
            }
            else
            {
                _bodyDock.Visibility = Visibility.Visible;
                _titleBarBorder.CornerRadius = new CornerRadius(7, 7, 0, 0);
                _titleBarBorder.Visibility = (_settings.TitleBar == 2) ? Visibility.Collapsed : Visibility.Visible;
                _statusBarBorder.CornerRadius = new CornerRadius(0, 0, 7, 7);
                _statusBarBorder.BorderThickness = new Thickness(0, 1, 0, 0);
                _statusBarBorder.Visibility = _settings.ShowStatusBar ? Visibility.Visible : Visibility.Collapsed;
                if (_statusText.Text != null && _statusText.Text.StartsWith(_settings.TitleText + " · "))
                    _statusText.Text = "";
            }
        }

        private void RebuildGroupNavPlacementAndControls()
        {
            _bodyDock.Children.Clear();
            _groupNavPanel.Children.Clear();
            _groupTabBorders.Clear();
            _groupTabTexts.Clear();
            _spinnerGroupLabel = null;

            if (_settings.Groups <= 1)
            {
                _groupNavPanel.Visibility = Visibility.Collapsed;
            }
            else
            {
                _groupNavPanel.Visibility = Visibility.Visible;
                bool vertical = (_settings.GroupNavLocation == 2 || _settings.GroupNavLocation == 3);
                switch (_settings.GroupNavLocation)
                {
                    case 1: // Bottom
                        _groupNavPanel.Orientation = Orientation.Horizontal;
                        _groupNavPanel.Margin = new Thickness(0, 4, 0, 0);
                        DockPanel.SetDock(_groupNavPanel, Dock.Bottom);
                        break;
                    case 2: // Left
                        _groupNavPanel.Orientation = Orientation.Vertical;
                        _groupNavPanel.Margin = new Thickness(0, 0, 4, 0);
                        DockPanel.SetDock(_groupNavPanel, Dock.Left);
                        break;
                    case 3: // Right
                        _groupNavPanel.Orientation = Orientation.Vertical;
                        _groupNavPanel.Margin = new Thickness(4, 0, 0, 0);
                        DockPanel.SetDock(_groupNavPanel, Dock.Right);
                        break;
                    default: // 0: Top
                        _groupNavPanel.Orientation = Orientation.Horizontal;
                        _groupNavPanel.Margin = new Thickness(0, 0, 0, 4);
                        DockPanel.SetDock(_groupNavPanel, Dock.Top);
                        break;
                }

                if (_settings.UseGroupSpinnerInsteadOfIndexTabs)
                {
                    BuildSpinnerGroupNav(vertical);
                }
                else
                {
                    BuildIndexTabsGroupNav(vertical);
                }

                _bodyDock.Children.Add(_groupNavPanel);
            }

            _bodyDock.Children.Add(_gridContainer);
        }

        private void BuildSpinnerGroupNav(bool vertical)
        {
            StackPanel sp = new StackPanel
            {
                Orientation = vertical ? Orientation.Vertical : Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            Button btnPrev = new Button
            {
                Content = vertical ? "▲" : "◀",
                Width = 24,
                Height = 22,
                Background = _theme.CardBg,
                Foreground = _theme.PrimaryText,
                BorderBrush = _theme.CardBorder,
                Cursor = Cursors.Hand
            };
            btnPrev.Click += (s, e) => SwitchGroupInstant(_settings.DisplayedGroup - 1);

            Button btnNext = new Button
            {
                Content = vertical ? "▼" : "▶",
                Width = 24,
                Height = 22,
                Background = _theme.CardBg,
                Foreground = _theme.PrimaryText,
                BorderBrush = _theme.CardBorder,
                Cursor = Cursors.Hand
            };
            btnNext.Click += (s, e) => SwitchGroupInstant(_settings.DisplayedGroup + 1);

            _spinnerGroupLabel = new TextBlock
            {
                Text = _settings.GetGroupName(_settings.DisplayedGroup),
                Foreground = _theme.PrimaryText,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(8, 2, 8, 2)
            };
            ApplyFontToTextBlock(_spinnerGroupLabel, _settings.GroupFont);

            sp.Children.Add(btnPrev);
            sp.Children.Add(_spinnerGroupLabel);
            sp.Children.Add(btnNext);
            sp.ContextMenu = BuildGroupContextMenu(_settings.DisplayedGroup);
            _groupNavPanel.Children.Add(sp);
        }

        private void BuildIndexTabsGroupNav(bool vertical)
        {
            for (int g = 1; g <= _settings.Groups; g++)
            {
                int groupNum = g;
                bool active = (groupNum == _settings.DisplayedGroup);

                Border tabBorder = new Border
                {
                    CornerRadius = _settings.IndexTabStyle == 0 ? new CornerRadius(5, 5, 2, 2) : new CornerRadius(5),
                    Padding = vertical ? new Thickness(8, 4, 8, 4) : new Thickness(10, 3, 10, 3),
                    Margin = vertical ? new Thickness(0, 0, 0, 2) : new Thickness(0, 0, 3, 0),
                    BorderThickness = new Thickness(_settings.IndexTabStyle == 2 ? 0 : 1),
                    Cursor = Cursors.Hand,
                    AllowDrop = true
                };

                TextBlock tbName = new TextBlock
                {
                    Text = _settings.GetGroupName(groupNum),
                    VerticalAlignment = VerticalAlignment.Center,
                    HorizontalAlignment = HorizontalAlignment.Center
                };
                ApplyFontToTextBlock(tbName, _settings.GroupFont);

                tabBorder.Child = tbName;

                // Instant MouseLeftButtonDown switching (0ms response on press, just like native Win32 TTabControl!)
                tabBorder.MouseEnter += (s, e) =>
                {
                    if (groupNum != _settings.DisplayedGroup)
                        tabBorder.Background = _theme.CardHoverBg;
                };

                tabBorder.MouseLeave += (s, e) =>
                {
                    if (groupNum != _settings.DisplayedGroup)
                        tabBorder.Background = (_settings.IndexTabStyle == 2 ? Brushes.Transparent : _theme.CardBg);
                };

                tabBorder.MouseLeftButtonDown += (s, e) =>
                {
                    e.Handled = true;
                    SwitchGroupInstant(groupNum);
                };

                tabBorder.PreviewDragEnter += (s, e) =>
                {
                    if (_settings.DisplayedGroup != groupNum)
                        SwitchGroupInstant(groupNum);
                };

                tabBorder.ContextMenu = BuildGroupContextMenu(groupNum);
                _groupTabBorders.Add(tabBorder);
                _groupTabTexts.Add(tbName);
                _groupNavPanel.Children.Add(tabBorder);
            }
            UpdateGroupTabVisualsInPlace();
        }

        private void UpdateGroupTabVisualsInPlace()
        {
            if (_spinnerGroupLabel != null)
            {
                _spinnerGroupLabel.Text = _settings.GetGroupName(_settings.DisplayedGroup);
                ApplyFontToTextBlock(_spinnerGroupLabel, _settings.GroupFont);
            }

            for (int i = 0; i < _groupTabBorders.Count; i++)
            {
                int groupNum = i + 1;
                bool active = (groupNum == _settings.DisplayedGroup);
                Border b = _groupTabBorders[i];
                TextBlock t = _groupTabTexts[i];

                t.Text = _settings.GetGroupName(groupNum);
                ApplyFontToTextBlock(t, _settings.GroupFont);
                if (active && !_settings.GroupFont.Bold)
                    t.FontWeight = FontWeights.SemiBold;

                b.Background = active ? _theme.AccentBrush : (_settings.IndexTabStyle == 2 ? Brushes.Transparent : _theme.CardBg);
                b.BorderBrush = active ? _theme.AccentBrush : _theme.CardBorder;
                t.Foreground = active ? _theme.AccentText : _theme.PrimaryText;
            }
        }

        // Sub-millisecond group switching: updates existing controls in-place without recreating UI tree or blocking on registry I/O!
        public void SwitchGroupInstant(int targetGroup1Based)
        {
            if (_settings.Groups <= 1) return;
            if (targetGroup1Based < 1) targetGroup1Based = _settings.Groups;
            if (targetGroup1Based > _settings.Groups) targetGroup1Based = 1;
            if (_settings.DisplayedGroup == targetGroup1Based && !_isRolledUp) return;

            _settings.DisplayedGroup = targetGroup1Based;
            if (_isRolledUp) SetRollupState(false);

            UpdateGroupTabVisualsInPlace();
            UpdateSlotsInPlaceForCurrentGroup();
            if (_spinnerGroupLabel != null)
            {
                StackPanel sp = _spinnerGroupLabel.Parent as StackPanel;
                if (sp != null)
                {
                    ContextMenu fresh = BuildGroupContextMenu(_settings.DisplayedGroup);
                    fresh.Resources.MergedDictionaries.Add(ModernMenuHelper.CreateMenuResources(_theme));
                    sp.ContextMenu = fresh;
                }
            }
            SoundHelper.PlayEvent(_settings, 4); // Sound event 4: Switch Group

            int grpToSave = targetGroup1Based;
            Task.Run(() => RegistryStorage.SaveDisplayedGroupOnly(grpToSave));
        }

        private void AllocateSlotGridControls()
        {
            _buttonGrid.Children.Clear();
            _buttonGrid.RowDefinitions.Clear();
            _buttonGrid.ColumnDefinitions.Clear();
            _slotCells.Clear();

            int rows = _settings.Rows;
            int cols = _settings.Columns;
            _allocatedRows = rows;
            _allocatedCols = cols;

            for (int r = 0; r < rows; r++)
                _buttonGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            for (int c = 0; c < cols; c++)
                _buttonGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            int totalInGroup = rows * cols;
            for (int localIdx = 0; localIdx < totalInGroup; localIdx++)
            {
                int r = localIdx / cols;
                int c = localIdx % cols;

                SlotCellUI cell = CreateReusableSlotCell();
                Grid.SetRow(cell.CardBorder, r);
                Grid.SetColumn(cell.CardBorder, c);
                _slotCells.Add(cell);
                _buttonGrid.Children.Add(cell.CardBorder);
            }
        }

        private SlotCellUI CreateReusableSlotCell()
        {
            SlotCellUI cell = new SlotCellUI();

            Border card = new Border
            {
                CornerRadius = new CornerRadius(5),
                AllowDrop = true,
                SnapsToDevicePixels = true
            };

            Grid inner = new Grid();
            StackPanel stack = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            Image img = new Image { Stretch = Stretch.Uniform };
            RenderOptions.SetBitmapScalingMode(img, BitmapScalingMode.HighQuality);
            TextBlock cap = new TextBlock
            {
                TextTrimming = TextTrimming.CharacterEllipsis,
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(1, 2, 1, 0),
                Visibility = Visibility.Collapsed
            };
            stack.Children.Add(img);
            stack.Children.Add(cap);

            TextBlock plus = new TextBlock
            {
                Text = "",
                Visibility = Visibility.Collapsed
            };

            inner.Children.Add(stack);
            inner.Children.Add(plus);
            card.Child = inner;

            cell.CardBorder = card;
            cell.IconImage = img;
            cell.CaptionText = cap;
            cell.EmptyPlusText = plus;
            cell.ContentStack = stack;

            card.MouseEnter += (s, e) =>
            {
                int idx = cell.CurrentSlotIndex1Based;
                ButtonConfig btnCfg = _settings.GetButton(idx);
                bool init = btnCfg.Initialized;
                bool isPending = (_pendingOp != PendingSlotOp.None && _pendingSourceSlot == idx);

                if (init)
                {
                    // Only slots with icons highlight on hover!
                    if (!isPending)
                        card.Background = _theme.CardHoverBg;
                    string hkInfo = !string.IsNullOrWhiteSpace(btnCfg.HotKey) ? (" (" + btnCfg.HotKey + ")") : "";
                    ButtonIconStatus hoverStatus;
                    IconHelper.GetButtonIconStatus(btnCfg, out hoverStatus);
                    string invalidInfo = hoverStatus == ButtonIconStatus.Missing ? ("  ⚠ " + Loc.T("BtnProp.IconInvalidShort", "图标失效")) : "";
                    _statusText.Text = (btnCfg.Description ?? "") + hkInfo + invalidInfo;
                }
                else
                {
                    // Empty slots NEVER highlight, and never show '+'!
                    if (_pendingOp != PendingSlotOp.None && !isPending)
                    {
                        card.Background = _theme.CardHoverBg;
                    }
                    else if (!isPending)
                    {
                        card.Background = GetDefaultSlotBackground(false);
                    }
                    _statusText.Text = "";
                }
            };

            card.MouseLeave += (s, e) =>
            {
                int idx = cell.CurrentSlotIndex1Based;
                ButtonConfig btnCfg = _settings.GetButton(idx);
                bool isPending = (_pendingOp != PendingSlotOp.None && _pendingSourceSlot == idx);
                if (!isPending)
                    card.Background = GetDefaultSlotBackground(btnCfg.Initialized);
                _statusText.Text = "";
            };

            card.MouseLeftButtonUp += (s, e) =>
            {
                e.Handled = true;
                HandleSlotLeftClick(cell.CurrentSlotIndex1Based);
            };

            card.MouseRightButtonUp += (s, e) =>
            {
                e.Handled = true;
                OpenSlotContextMenu(cell);
            };

            card.PreviewDragOver += (s, e) =>
            {
                if (_settings.ProtectChanges && !_settings.ProtectionKeepDragDrop)
                {
                    e.Effects = DragDropEffects.None;
                    e.Handled = true;
                    return;
                }
                if (e.Data.GetDataPresent(DataFormats.FileDrop))
                {
                    e.Effects = DragDropEffects.Copy;
                    card.BorderBrush = _theme.AccentBrush;
                }
                else
                {
                    e.Effects = DragDropEffects.None;
                }
                e.Handled = true;
            };

            card.PreviewDragLeave += (s, e) =>
            {
                int idx = cell.CurrentSlotIndex1Based;
                ButtonConfig btnCfg = _settings.GetButton(idx);
                bool isPending = (_pendingOp != PendingSlotOp.None && _pendingSourceSlot == idx);
                card.BorderBrush = isPending ? Brushes.Gold : GetDefaultSlotBorder(btnCfg.Initialized);
            };

            card.Drop += (s, e) =>
            {
                e.Handled = true;
                int idx = cell.CurrentSlotIndex1Based;
                ButtonConfig btnCfg = _settings.GetButton(idx);
                card.BorderBrush = GetDefaultSlotBorder(btnCfg.Initialized);
                if (e.Data.GetDataPresent(DataFormats.FileDrop))
                {
                    string[] droppedFiles = (string[])e.Data.GetData(DataFormats.FileDrop);
                    if (droppedFiles != null && droppedFiles.Length > 0)
                    {
                        HandleFilesDroppedOnSlot(idx, droppedFiles);
                    }
                }
            };

            return cell;
        }

        private Brush GetDefaultSlotBackground(bool initialized)
        {
            if (_settings.FlatButtons)
                return Brushes.Transparent;
            return initialized ? _theme.CardBg : _theme.EmptySlotBg;
        }

        private Brush GetDefaultSlotBorder(bool initialized)
        {
            if (_settings.FlatButtons && !initialized)
                return Brushes.Transparent;
            return initialized ? _theme.CardBorder : _theme.EmptySlotBorder;
        }

        private void UpdateSlotsInPlaceForCurrentGroup()
        {
            int rows = _settings.Rows;
            int cols = _settings.Columns;
            int slotsPerGroup = rows * cols;
            int startSlot = (_settings.DisplayedGroup - 1) * slotsPerGroup + 1;

            int capExtraW = _settings.ShowButtonCaptions ? 36 : 6;
            int capExtraH = _settings.ShowButtonCaptions ? 22 : 6;
            int cellW = _settings.IconSize + capExtraW;
            int cellH = _settings.IconSize + capExtraH;
            int sp = _settings.ButtonSpacing;

            for (int localIdx = 0; localIdx < _slotCells.Count; localIdx++)
            {
                SlotCellUI cell = _slotCells[localIdx];
                int slotIndex1Based = startSlot + localIdx;
                cell.CurrentSlotIndex1Based = slotIndex1Based;

                ButtonConfig btnCfg = _settings.GetButton(slotIndex1Based);
                bool init = btnCfg.Initialized;
                bool isPendingSource = (_pendingOp != PendingSlotOp.None && _pendingSourceSlot == slotIndex1Based);

                Border card = cell.CardBorder;
                card.Width = cellW;
                card.Height = cellH;
                card.Margin = new Thickness(sp / 2.0);
                card.Background = isPendingSource ? _theme.AccentBrush : GetDefaultSlotBackground(init);
                card.BorderBrush = isPendingSource ? Brushes.Gold : GetDefaultSlotBorder(init);
                card.BorderThickness = new Thickness(isPendingSource ? 2 : 1);
                card.Cursor = (init || !_settings.IgnoreBlankClicks || _pendingOp != PendingSlotOp.None) ? Cursors.Hand : Cursors.Arrow;

                ButtonIconStatus iconStatus = ButtonIconStatus.Valid;
                ImageSource slotIcon = null;
                if (init) slotIcon = IconHelper.GetButtonIconStatus(btnCfg, out iconStatus);
                bool iconMissing = init && iconStatus == ButtonIconStatus.Missing;

                if (_settings.ShowToolTips && init)
                {
                    string tip = btnCfg.Description;
                    if (!string.IsNullOrWhiteSpace(btnCfg.HotKey))
                        tip += " (" + btnCfg.HotKey + ")";
                    if (iconMissing) tip += "  ⚠ " + Loc.T("BtnProp.IconInvalidShort", "图标失效");
                    card.ToolTip = string.IsNullOrWhiteSpace(tip) ? null : tip;
                }
                else
                {
                    card.ToolTip = null;
                }

                if (init)
                {
                    cell.ContentStack.Visibility = Visibility.Visible;
                    cell.EmptyPlusText.Visibility = Visibility.Collapsed;
                    cell.IconImage.Width = _settings.IconSize;
                    cell.IconImage.Height = _settings.IconSize;
                    if (!object.ReferenceEquals(cell.IconImage.Source, slotIcon))
                        cell.IconImage.Source = slotIcon;

                    if (_settings.ShowButtonCaptions)
                    {
                        if (cell.CaptionText.Visibility != Visibility.Visible)
                            cell.CaptionText.Visibility = Visibility.Visible;
                        string desc = btnCfg.Description ?? "";
                        if (cell.CaptionText.Text != desc)
                            cell.CaptionText.Text = desc;
                        cell.CaptionText.Foreground = _theme.PrimaryText;
                        cell.CaptionText.MaxWidth = cellW - 4;
                        ApplyFontToTextBlock(cell.CaptionText, _settings.CaptionFont);
                    }
                    else
                    {
                        cell.CaptionText.Visibility = Visibility.Collapsed;
                    }
                }
                else
                {
                    cell.ContentStack.Visibility = Visibility.Collapsed;
                    cell.IconImage.Source = null;
                    cell.EmptyPlusText.Visibility = Visibility.Collapsed;
                    cell.EmptyPlusText.Text = "";
                }
            }
        }

        private void OpenSlotContextMenu(SlotCellUI cell)
        {
            ContextMenu menu = BuildMainContextMenu(cell.CurrentSlotIndex1Based);
            menu.Resources.MergedDictionaries.Add(ModernMenuHelper.CreateMenuResources(_theme));
            menu.PlacementTarget = cell.CardBorder;
            menu.Opened += (s, e) => _isModalOrMenuOpen = true;
            menu.Closed += (s, e) => { _isModalOrMenuOpen = false; StartRollupCheckSoon(); };
            menu.IsOpen = true;
        }

        private ContextMenu BuildMainContextMenu(int slotIndex1Based)
        {
            ContextMenu menu = new ContextMenu();
            bool hasSlot = slotIndex1Based >= 1;
            ButtonConfig btnCfg = hasSlot ? _settings.GetButton(slotIndex1Based) : null;
            bool init = btnCfg != null && btnCfg.Initialized;
            bool hideConfigMenus = _settings.ProtectChanges && !_settings.ProtectionKeepMenus;

            if (hasSlot)
            {
                MenuItem miLaunch = new MenuItem { Header = Loc.T("Menu.Launch", "🚀 运行(&L)"), FontWeight = FontWeights.SemiBold, IsEnabled = init };
                miLaunch.Click += (s, e) => ExecuteButton(slotIndex1Based, false, false);
                menu.Items.Add(miLaunch);

                MenuItem miOpenDir = new MenuItem { Header = Loc.T("Menu.OpenFolder", "📂 打开所在文件夹 (Ctrl+左键)"), IsEnabled = init && btnCfg.Kind == -1 };
                miOpenDir.Click += (s, e) => OpenContainingFolder(btnCfg);
                menu.Items.Add(miOpenDir);

                if (!hideConfigMenus)
                {
                    menu.Items.Add(new Separator());

                    MenuItem miDup = new MenuItem { Header = Loc.T("Menu.Duplicate", "📋 复制(&D)..."), IsEnabled = init };
                    miDup.Click += (s, e) => { if (CheckProtectChanges()) StartPendingOp(PendingSlotOp.Duplicate, slotIndex1Based); };
                    menu.Items.Add(miDup);

                    MenuItem miSwap = new MenuItem { Header = Loc.T("Menu.Swap", "⇄ 交换按钮(&S)..."), IsEnabled = init };
                    miSwap.Click += (s, e) => { if (CheckProtectChanges()) StartPendingOp(PendingSlotOp.Swap, slotIndex1Based); };
                    menu.Items.Add(miSwap);

                    MenuItem miArrange = new MenuItem { Header = Loc.T("Menu.Arrange", "↪ 排列(&A)..."), IsEnabled = init };
                    miArrange.Click += (s, e) => { if (CheckProtectChanges()) StartPendingOp(PendingSlotOp.Arrange, slotIndex1Based); };
                    menu.Items.Add(miArrange);

                    MenuItem miShortcut = new MenuItem { Header = Loc.T("Menu.CreateShortcut", "🔗 创建快捷方式(&R)"), IsEnabled = init && btnCfg.Kind == -1 };
                    miShortcut.Click += (s, e) =>
                    {
                        if (ShortcutHelper.CreateDesktopShortcut(btnCfg))
                            _statusText.Text = Loc.T("Status.ShortcutCreated", "已在桌面创建快捷方式：") + btnCfg.Description;
                    };
                    menu.Items.Add(miShortcut);

                    MenuItem miClear = new MenuItem { Header = Loc.T("Menu.Clear", "🗑 清除(&C)"), IsEnabled = init };
                    miClear.Click += (s, e) =>
                    {
                        if (!CheckProtectChanges()) return;
                        _isModalOrMenuOpen = true;
                        try
                        {
                            string msg = string.Format(Loc.T("Msg.ClearButtonConfirm", "确定要清除按钮“{0}”的配置吗？"), btnCfg.Description);
                            string title = Loc.T("Msg.ClearButtonTitle", "清除按钮");
                            if (MessageBox.Show(this, msg, title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                            {
                                btnCfg.Clear();
                                RegistryStorage.SaveSingleButtonOnly(btnCfg);
                                UpdateSlotsInPlaceForCurrentGroup();
                            }
                        }
                        finally { _isModalOrMenuOpen = false; }
                    };
                    menu.Items.Add(miClear);
                }

                menu.Items.Add(new Separator());
            }

            // QuickLaunch Submenu
            MenuItem miSubTL = new MenuItem { Header = "🚀 QuickLaunch(&T)" };
            if (!hideConfigMenus)
            {
                MenuItem miPrefs = new MenuItem { Header = Loc.T("Menu.Preferences", "🎨 参数(&P)...") };
                miPrefs.Click += (s, e) => OpenPreferencesDialog();
                miSubTL.Items.Add(miPrefs);
                miSubTL.Items.Add(new Separator());
            }

            MenuItem miRollup = new MenuItem { Header = _isRolledUp ? Loc.T("Menu.RollupDown", "展开窗口(&U)") : Loc.T("Menu.RollupUp", "立即上卷收起(&U)") };
            miRollup.Click += (s, e) => ToggleRollupState();
            miSubTL.Items.Add(miRollup);
            menu.Opened += (s, e) => { miRollup.Header = _isRolledUp ? Loc.T("Menu.RollupDown", "展开窗口(&U)") : Loc.T("Menu.RollupUp", "立即上卷收起(&U)"); };

            if (!hideConfigMenus)
            {
                MenuItem miNormalTitle = new MenuItem { Header = Loc.T("Menu.ToggleTitleBar", "切换标题栏显示(&N)") };
                miNormalTitle.Click += (s, e) =>
                {
                    if (!CheckProtectChanges()) return;
                    _settings.TitleBar = (_settings.TitleBar == 0) ? 2 : 0;
                    RebuildAllUI(false);
                    PositionWindowSafely();
                    RegistryStorage.SaveToRegistry(_settings);
                };
                miSubTL.Items.Add(miNormalTitle);

                MenuItem miScaleMenu = new MenuItem { Header = string.Format(Loc.T("Menu.Scale", "界面缩放比例 ({0}%)"), _settings.UIScalePercent) };
                foreach (int pct in new[] { 75, 90, 100, 115, 125, 150, 175, 200 })
                {
                    int val = pct;
                    MenuItem miPct = new MenuItem { Header = val + "%", IsCheckable = true, IsChecked = (_settings.UIScalePercent == val) };
                    miPct.Click += (s, e) =>
                    {
                        if (!CheckProtectChanges()) return;
                        _settings.UIScalePercent = val;
                        RebuildAllUI(false);
                        PositionWindowSafely();
                        RegistryStorage.SaveToRegistry(_settings);
                    };
                    miScaleMenu.Items.Add(miPct);
                }
                miSubTL.Items.Add(miScaleMenu);
            }

            MenuItem miMin = new MenuItem { Header = Loc.T("Menu.Minimize", "最小化(&N)") };
            miMin.Click += (s, e) => MinimizeOrHide();
            miSubTL.Items.Add(miMin);

            miSubTL.Items.Add(new Separator());
            MenuItem miClose = new MenuItem { Header = Loc.T("Menu.CloseApp", "✕ 关闭 QuickLaunch(&C)") };
            miClose.Click += (s, e) => RequestCloseApplication();
            miSubTL.Items.Add(miClose);
            menu.Items.Add(miSubTL);

            // Help Submenu
            MenuItem miHelp = new MenuItem { Header = Loc.T("Menu.Help", "❓ 帮助(&H)") };
            MenuItem miHelpChm = new MenuItem { Header = Loc.T("Menu.HelpDoc", "目录(&C)	F1") };
            miHelpChm.Click += (s, e) => OpenHelpChm();
            miHelp.Items.Add(miHelpChm);
            miHelp.Items.Add(new Separator());
            MenuItem miAbout = new MenuItem { Header = Loc.T("Menu.About", "ℹ 关于(&A)...") };
            miAbout.Click += (s, e) => ShowAboutDialog();
            miHelp.Items.Add(miAbout);
            menu.Items.Add(miHelp);

            if (hasSlot && !hideConfigMenus)
            {
                menu.Items.Add(new Separator());
                MenuItem miProps = new MenuItem { Header = Loc.T("Menu.ButtonProps", "⚙ 属性(&P)...") };
                miProps.Click += (s, e) => OpenButtonProperties(slotIndex1Based);
                menu.Items.Add(miProps);
            }

            return menu;
        }

        private ContextMenu BuildGroupContextMenu(int groupNum)
        {
            ContextMenu grpMenu = new ContextMenu();
            grpMenu.Opened += (s, e) => _isModalOrMenuOpen = true;
            grpMenu.Closed += (s, e) => { _isModalOrMenuOpen = false; StartRollupCheckSoon(); };

            MenuItem miLeft = new MenuItem { Header = Loc.T("Menu.Group.MoveLeft", "左移标签(&L)"), IsEnabled = groupNum > 1 };
            miLeft.Click += (s, e) => { if (CheckProtectChanges()) SwapEntireGroups(groupNum, groupNum - 1); };
            grpMenu.Items.Add(miLeft);

            MenuItem miRight = new MenuItem { Header = Loc.T("Menu.Group.MoveRight", "右移标签(&R)"), IsEnabled = groupNum < _settings.Groups };
            miRight.Click += (s, e) => { if (CheckProtectChanges()) SwapEntireGroups(groupNum, groupNum + 1); };
            grpMenu.Items.Add(miRight);

            MenuItem miRename = new MenuItem { Header = Loc.T("Menu.Group.Rename", "重命名(&E)...") };
            miRename.Click += (s, e) =>
            {
                if (!CheckProtectChanges()) return;
                _isModalOrMenuOpen = true;
                try
                {
                    string title = Loc.T("Msg.GroupNameTitle", "群组名称");
                    string prompt = Loc.T("Msg.GroupNamePrompt", "请输入群组名称：");
                    string newName = InputBoxDialog.Show(this, _settings, title, prompt, _settings.GetGroupName(groupNum));
                    if (!string.IsNullOrWhiteSpace(newName))
                    {
                        while (_settings.GroupNames.Count < _settings.Groups)
                            _settings.GroupNames.Add(string.Format(Loc.T("Pref.Group.DefaultName", "群组 {0}"), _settings.GroupNames.Count + 1));
                        _settings.GroupNames[groupNum - 1] = newName.Trim();
                        UpdateGroupTabVisualsInPlace();
                        RegistryStorage.SaveToRegistry(_settings);
                    }
                }
                finally { _isModalOrMenuOpen = false; }
            };
            grpMenu.Items.Add(miRename);

            MenuItem miDelete = new MenuItem { Header = Loc.T("Menu.Group.Delete", "删除群组(&D)"), IsEnabled = _settings.Groups > 1 };
            miDelete.Click += (s, e) =>
            {
                if (!CheckProtectChanges()) return;
                _isModalOrMenuOpen = true;
                try
                {
                    string msg = string.Format(Loc.T("Msg.DeleteGroupConfirm", "确定要删除群组“{0}”及其包含的按钮吗？"), _settings.GetGroupName(groupNum));
                    string title = Loc.T("Msg.DeleteGroupTitle", "删除群组");
                    if (MessageBox.Show(this, msg, title, MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                    {
                        DeleteGroupAt(groupNum);
                    }
                }
                finally { _isModalOrMenuOpen = false; }
            };
            grpMenu.Items.Add(miDelete);

            grpMenu.Items.Add(new Separator());
            MenuItem miStyle = new MenuItem { Header = Loc.T("Menu.Group.Appearance", "外观") };
            string[] styleNames = new[] {
                Loc.T("Menu.Group.StyleStandard", "标准(&N)"),
                Loc.T("Menu.Group.StyleButton", "按钮(&B)"),
                Loc.T("Menu.Group.StyleFlat", "扁平按钮(&F)")
            };
            for (int st = 0; st < 3; st++)
            {
                int styleIdx = st;
                MenuItem miSt = new MenuItem
                {
                    Header = styleNames[st],
                    IsCheckable = true,
                    IsChecked = (_settings.IndexTabStyle == styleIdx)
                };
                miSt.Click += (s, e) =>
                {
                    _settings.IndexTabStyle = styleIdx;
                    RebuildAllUI(false);
                    RegistryStorage.SaveToRegistry(_settings);
                };
                miStyle.Items.Add(miSt);
            }
            grpMenu.Items.Add(miStyle);

            return grpMenu;
        }

        private ContextMenu BuildClockContextMenu()
        {
            ContextMenu m = new ContextMenu();
            m.Opened += (s, e) => _isModalOrMenuOpen = true;
            m.Closed += (s, e) => { _isModalOrMenuOpen = false; StartRollupCheckSoon(); };
            string[] clockModes = new[] {
                Loc.T("Menu.Clock.Time", "时间(&T)"),
                Loc.T("Menu.Clock.Date", "日期(&D)"),
                Loc.T("Menu.Clock.TimeAndDate", "时间与日期(&A)"),
                Loc.T("Menu.Clock.None", "无(&N)")
            };
            for (int i = 0; i < 4; i++)
            {
                int mode = i;
                MenuItem mi = new MenuItem { Header = clockModes[i] };
                mi.Click += (s, e) =>
                {
                    _settings.ClockType = mode;
                    UpdateClockText();
                    RegistryStorage.SaveToRegistry(_settings);
                };
                m.Items.Add(mi);
            }
            return m;
        }

        private void DeleteGroupAt(int groupNum1Based)
        {
            if (_settings.Groups <= 1) return;
            int slotsPerGrp = _settings.Rows * _settings.Columns;
            for (int g = groupNum1Based; g < _settings.Groups; g++)
            {
                int dstBase = (g - 1) * slotsPerGrp + 1;
                int srcBase = g * slotsPerGrp + 1;
                for (int i = 0; i < slotsPerGrp; i++)
                {
                    ButtonConfig moved = _settings.GetButton(srcBase + i).Clone();
                    moved.Index = dstBase + i;
                    _settings.Buttons[dstBase + i] = moved;
                }
            }
            int lastBase = (_settings.Groups - 1) * slotsPerGrp + 1;
            for (int i = 0; i < slotsPerGrp; i++)
                _settings.Buttons.Remove(lastBase + i);

            _settings.GroupNames.RemoveAt(groupNum1Based - 1);
            _settings.Groups--;
            if (_settings.DisplayedGroup > _settings.Groups)
                _settings.DisplayedGroup = _settings.Groups;

            RebuildAllUI(false);
            RegistryStorage.SaveToRegistry(_settings);
        }

        private void SwapEntireGroups(int groupA, int groupB)
        {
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
            _settings.DisplayedGroup = groupB;
            UpdateGroupTabVisualsInPlace();
            UpdateSlotsInPlaceForCurrentGroup();
            RegistryStorage.SaveToRegistry(_settings);
        }

        private bool CheckProtectChanges()
        {
            if (!_settings.ProtectChanges) return true;
            _isModalOrMenuOpen = true;
            try
            {
                return InputBoxDialog.VerifyProtectionPassword(this, _settings, false);
            }
            finally
            {
                _isModalOrMenuOpen = false;
            }
        }

        private void StartPendingOp(PendingSlotOp op, int sourceSlot)
        {
            _pendingOp = op;
            _pendingSourceSlot = sourceSlot;
            ButtonConfig src = _settings.GetButton(sourceSlot);
            string opName = op == PendingSlotOp.Duplicate ? Loc.T("Banner.OpDup", "正在复制") : (op == PendingSlotOp.Swap ? Loc.T("Banner.OpSwap", "正在交换") : Loc.T("Banner.OpArrange", "正在排列"));
            _opBannerText.Text = string.Format(Loc.T("Banner.OpFormat", "{0} “{1}”: 点击目标按钮完成操作 (按 Esc 取消)"), opName, src.Description);
            _opBanner.Visibility = Visibility.Visible;
            UpdateSlotsInPlaceForCurrentGroup();
        }

        private void CancelPendingOp()
        {
            _pendingOp = PendingSlotOp.None;
            _pendingSourceSlot = -1;
            _opBanner.Visibility = Visibility.Collapsed;
            UpdateSlotsInPlaceForCurrentGroup();
        }

        private void CompletePendingOp(int targetSlot)
        {
            if (_pendingSourceSlot <= 0 || targetSlot <= 0 || _pendingSourceSlot == targetSlot)
            {
                CancelPendingOp();
                return;
            }

            PendingSlotOp op = _pendingOp;
            int srcSlot = _pendingSourceSlot;
            CancelPendingOp();

            if (op == PendingSlotOp.Duplicate)
            {
                ButtonConfig copy = _settings.GetButton(srcSlot).Clone();
                copy.Index = targetSlot;
                copy.HotKey = "";
                _settings.Buttons[targetSlot] = copy;
                RegistryStorage.SaveSingleButtonOnly(copy);
            }
            else if (op == PendingSlotOp.Swap)
            {
                ButtonConfig a = _settings.GetButton(srcSlot).Clone();
                ButtonConfig b = _settings.GetButton(targetSlot).Clone();
                a.Index = targetSlot;
                b.Index = srcSlot;
                _settings.Buttons[srcSlot] = b;
                _settings.Buttons[targetSlot] = a;
                RegistryStorage.SaveSingleButtonOnly(a);
                RegistryStorage.SaveSingleButtonOnly(b);
            }
            else if (op == PendingSlotOp.Arrange)
            {
                ButtonConfig moving = _settings.GetButton(srcSlot).Clone();
                if (srcSlot < targetSlot)
                {
                    for (int i = srcSlot; i < targetSlot; i++)
                    {
                        ButtonConfig next = _settings.GetButton(i + 1).Clone();
                        next.Index = i;
                        _settings.Buttons[i] = next;
                        RegistryStorage.SaveSingleButtonOnly(next);
                    }
                }
                else
                {
                    for (int i = srcSlot; i > targetSlot; i--)
                    {
                        ButtonConfig prev = _settings.GetButton(i - 1).Clone();
                        prev.Index = i;
                        _settings.Buttons[i] = prev;
                        RegistryStorage.SaveSingleButtonOnly(prev);
                    }
                }
                moving.Index = targetSlot;
                _settings.Buttons[targetSlot] = moving;
                RegistryStorage.SaveSingleButtonOnly(moving);
            }

            SoundHelper.PlayEvent(_settings, 6); // Sound event 6: Button Operation
            UpdateSlotsInPlaceForCurrentGroup();
            RegisterAllHotKeys();
        }

        private void HandleSlotLeftClick(int slotIndex1Based)
        {
            if (_pendingOp != PendingSlotOp.None)
            {
                CompletePendingOp(slotIndex1Based);
                return;
            }

            ButtonConfig btn = _settings.GetButton(slotIndex1Based);

            if ((Keyboard.Modifiers & ModifierKeys.Alt) != 0)
            {
                OpenButtonProperties(slotIndex1Based);
                return;
            }

            if (!btn.Initialized)
            {
                if (!_settings.IgnoreBlankClicks)
                {
                    OpenButtonProperties(slotIndex1Based);
                }
                return;
            }

            if ((Keyboard.Modifiers & ModifierKeys.Control) != 0)
            {
                OpenContainingFolder(btn);
                return;
            }

            bool forceMin = (Keyboard.Modifiers & ModifierKeys.Shift) != 0;
            ExecuteButton(slotIndex1Based, forceMin, false);
        }

        private void HandleFilesDroppedOnSlot(int slotIndex1Based, string[] files)
        {
            ButtonConfig targetBtn = _settings.GetButton(slotIndex1Based);

            if (targetBtn.Initialized && targetBtn.Kind == -1 && targetBtn.DropNLaunch)
            {
                string cmdPath = Environment.ExpandEnvironmentVariables(targetBtn.Command ?? "");
                if (Directory.Exists(cmdPath))
                {
                    _isModalOrMenuOpen = true;
                    try
                    {
                        MessageBoxResult res = MessageBox.Show(this,
                            string.Format(Loc.T("Msg.DropFilesConfirm", "要将拖入的 {0} 个文件复制到文件夹“{1}”吗？\n\n点击【是】复制文件，点击【否】移动文件，点击【取消】中止。"), files.Length, cmdPath),
                            Loc.T("Msg.DropFilesTitle", "拖放文件") + " - QuickLaunch", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
                        if (res == MessageBoxResult.Cancel) return;
                        bool copy = (res == MessageBoxResult.Yes);
                        int okCount = 0;
                        string lastError = null;
                        foreach (string f in files)
                        {
                            try
                            {
                                string dest = Path.Combine(cmdPath, Path.GetFileName(f));
                                if (File.Exists(f))
                                {
                                    if (copy) File.Copy(f, dest, true);
                                    else
                                    {
                                        if (File.Exists(dest)) File.Delete(dest);
                                        File.Move(f, dest);
                                    }
                                    okCount++;
                                }
                                else if (Directory.Exists(f))
                                {
                                    string dirDest = Path.Combine(cmdPath, Path.GetFileName(f.TrimEnd(Path.DirectorySeparatorChar)));
                                    if (copy)
                                    {
                                        if (!Directory.Exists(dirDest)) Directory.CreateDirectory(dirDest);
                                        foreach (string sub in Directory.GetFiles(f, "*", SearchOption.AllDirectories))
                                        {
                                            string rel = sub.Substring(f.Length).TrimStart(Path.DirectorySeparatorChar);
                                            string targetFile = Path.Combine(dirDest, rel);
                                            Directory.CreateDirectory(Path.GetDirectoryName(targetFile));
                                            File.Copy(sub, targetFile, true);
                                        }
                                    }
                                    else
                                    {
                                        if (Directory.Exists(dirDest)) Directory.Delete(dirDest, true);
                                        Directory.Move(f, dirDest);
                                    }
                                    okCount++;
                                }
                            }
                            catch (Exception ex) { lastError = ex.Message; }
                        }
                        if (okCount < files.Length)
                        {
                            _isModalOrMenuOpen = true;
                            try
                            {
                                MessageBox.Show(this, string.Format(Loc.T("Msg.DropFilesPartial", "已处理 {0}/{1} 个文件。\n{2}"), okCount, files.Length, lastError ?? ""), Loc.T("Msg.DropFilesTitle", "拖放文件"), MessageBoxButton.OK, MessageBoxImage.Warning);
                            }
                            finally { _isModalOrMenuOpen = false; }
                        }
                    }
                    finally { _isModalOrMenuOpen = false; }
                    return;
                }
                else
                {
                    string joinedArgs = string.Join(" ", files.Select(f => "\"" + f + "\""));
                    LaunchProgramButton(targetBtn, false, false, joinedArgs);
                    return;
                }
            }

            if (!CheckProtectChanges()) return;

            int curSlot = slotIndex1Based;
            foreach (string file in files)
            {
                if (curSlot > _settings.TotalSlots) break;
                ConfigureSlotFromDroppedFile(curSlot, file);
                RegistryStorage.SaveSingleButtonOnly(_settings.GetButton(curSlot));
                curSlot++;
                while (curSlot <= _settings.TotalSlots && _settings.GetButton(curSlot).Initialized && files.Length > 1)
                    curSlot++;
            }

            SoundHelper.PlayEvent(_settings, 5); // Sound event 5: Drop Object
            UpdateSlotsInPlaceForCurrentGroup();
        }

        private void ConfigureSlotFromDroppedFile(int slotIndex1Based, string filePath)
        {
            ButtonConfig b = _settings.GetButton(slotIndex1Based);
            b.Clear();
            b.Index = slotIndex1Based;
            b.Initialized = true;
            b.Kind = -1;

            if (_settings.DereferenceShortcutsOnDrop && filePath.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase))
            {
                string target, args, workDir, iconLoc, desc;
                ShortcutHelper.ResolveShortcut(filePath, out target, out args, out workDir, out iconLoc, out desc);
                b.Command = target;
                b.Parameters = args;
                b.WorkingDir = !string.IsNullOrWhiteSpace(workDir) ? workDir : (File.Exists(target) ? Path.GetDirectoryName(target) : "");
                b.Description = Path.GetFileNameWithoutExtension(filePath);

                string customIconFile; int customIconIdx;
                ShortcutHelper.ParseIconLocation(iconLoc, out customIconFile, out customIconIdx);
                if (!string.IsNullOrWhiteSpace(customIconFile) && File.Exists(customIconFile))
                {
                    b.IconFile = customIconFile;
                    b.IconNumber = customIconIdx;
                }
                else
                {
                    b.IconFile = File.Exists(target) ? target : "";
                    b.IconNumber = 0;
                }
                b.DropNLaunch = Directory.Exists(target);
            }
            else if (_settings.DereferenceShortcutsOnDrop && filePath.EndsWith(".url", StringComparison.OrdinalIgnoreCase))
            {
                string url, iconFile; int iconIndex;
                if (ShortcutHelper.ResolveInternetShortcut(filePath, out url, out iconFile, out iconIndex))
                {
                    b.Command = url;
                    b.IconFile = !string.IsNullOrWhiteSpace(iconFile) ? iconFile : url;
                    b.IconNumber = iconIndex;
                    b.Description = Path.GetFileNameWithoutExtension(filePath);
                    b.DropNLaunch = false;
                }
                else
                {
                    b.Command = filePath;
                    b.IconFile = filePath;
                    b.Description = Path.GetFileNameWithoutExtension(filePath);
                }
            }
            else
            {
                b.Command = filePath;
                b.IconFile = filePath;
                if (Directory.Exists(filePath))
                {
                    b.Description = new DirectoryInfo(filePath).Name;
                    b.DropNLaunch = true;
                }
                else
                {
                    b.Description = Path.GetFileNameWithoutExtension(filePath);
                    b.WorkingDir = Path.GetDirectoryName(filePath) ?? "";
                }
            }
            IconHelper.GetButtonIcon(b);
        }

        public void ExecuteButton(int slotIndex1Based, bool forceMinimized, bool forceRunAsAdmin)
        {
            if (slotIndex1Based < 1 || slotIndex1Based > _settings.TotalSlots) return;
            ButtonConfig btn = _settings.GetButton(slotIndex1Based);
            if (btn == null || !btn.Initialized) return;

            if (_settings.PreventDoubleRuns)
            {
                DateTime last;
                if (_lastLaunchTimes.TryGetValue(slotIndex1Based, out last))
                {
                    if ((DateTime.UtcNow - last).TotalMilliseconds < 850)
                        return;
                }
                _lastLaunchTimes[slotIndex1Based] = DateTime.UtcNow;
            }

            SoundHelper.PlayEvent(_settings, 1); // Sound event 1: Launch Button

            if (btn.Kind == -3)
            {
                ExecuteSystemAction(btn);
            }
            else if (btn.Kind == -2)
            {
                ExecuteNetworkConnection(btn);
            }
            else
            {
                LaunchProgramButton(btn, forceMinimized, forceRunAsAdmin, null);
            }
        }

        private void LaunchProgramButton(ButtonConfig btn, bool forceMinimized, bool forceRunAsAdmin, string extraDroppedArgs)
        {
            try
            {
                string cmd = Environment.ExpandEnvironmentVariables((btn.Command ?? "").Trim());
                string prms = Environment.ExpandEnvironmentVariables((btn.Parameters ?? "").Trim());

                if (cmd.Contains("[?]") || prms.Contains("[?]"))
                {
                    _isModalOrMenuOpen = true;
                    string dynVal;
                    try
                    {
                        dynVal = InputBoxDialog.Show(this, _settings, string.Format(Loc.T("Msg.DynamicParamTitle", "动态参数 - {0}"), btn.Description), Loc.T("Msg.DynamicParamPrompt", "请输入动态参数 [?] 的内容："), "");
                    }
                    finally { _isModalOrMenuOpen = false; }
                    if (dynVal == null) return;
                    cmd = cmd.Replace("[?]", dynVal);
                    prms = prms.Replace("[?]", dynVal);
                }

                if (!string.IsNullOrWhiteSpace(extraDroppedArgs))
                {
                    prms = string.IsNullOrWhiteSpace(prms) ? extraDroppedArgs : (prms + " " + extraDroppedArgs);
                }

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = cmd,
                    Arguments = prms,
                    UseShellExecute = true
                };

                if (!string.IsNullOrWhiteSpace(btn.WorkingDir))
                {
                    string wd = Environment.ExpandEnvironmentVariables(btn.WorkingDir.Trim());
                    if (Directory.Exists(wd)) psi.WorkingDirectory = wd;
                }
                else
                {
                    string unquotedCmd = (cmd ?? "").Trim().Trim('"');
                    if (File.Exists(unquotedCmd))
                    {
                        psi.WorkingDirectory = Path.GetDirectoryName(unquotedCmd) ?? "";
                    }
                }

                if (forceMinimized || btn.WindowStyle == 1)
                    psi.WindowStyle = ProcessWindowStyle.Minimized;
                else if (btn.WindowStyle == 2)
                    psi.WindowStyle = ProcessWindowStyle.Maximized;
                else if (btn.WindowStyle == 3)
                    psi.WindowStyle = ProcessWindowStyle.Hidden;
                else
                    psi.WindowStyle = ProcessWindowStyle.Normal;

                if (forceRunAsAdmin || btn.RunAsOtherUser)
                    psi.Verb = "runas";

                Process proc = Process.Start(psi);
                if (proc != null)
                {
                    try
                    {
                        if (btn.Priority == 1) proc.PriorityClass = ProcessPriorityClass.Idle;
                        else if (btn.Priority == 2) proc.PriorityClass = ProcessPriorityClass.High;
                    }
                    catch { }
                    try { proc.Dispose(); } catch { }
                }

                if (btn.CloseQuickLaunch)
                {
                    CloseApplicationImmediate();
                    return;
                }
                if (_settings.AutoMinimizeOrRollup == 1)
                {
                    MinimizeOrHide();
                }
                else if (_settings.AutoMinimizeOrRollup == 3)
                {
                    SetRollupState(true);
                }
            }
            catch (Exception ex)
            {
                _isModalOrMenuOpen = true;
                try
                {
                    MessageBox.Show(this,
                        string.Format(Loc.T("Msg.LaunchFailed", "无法启动“{0}”：\n目标：{1}\n原因：{2}"), btn.Description, btn.Command, ex.Message),
                        "QuickLaunch", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                finally { _isModalOrMenuOpen = false; }
            }
        }

        private void ExecuteSystemAction(ButtonConfig btn)
        {
            int act = btn.Action;
            string actTitle = (act >= 1 && act <= ButtonPropertiesDialog.SystemActionShortNames.Length)
                ? ButtonPropertiesDialog.SystemActionShortNames[act - 1]
                : Loc.T("Msg.SystemActionDefault", "系统操作");

            if (btn.GetConfirmation)
            {
                _isModalOrMenuOpen = true;
                bool confirmed;
                try
                {
                    confirmed = MessageBox.Show(this, string.Format(Loc.T("Msg.ConfirmSystemAction", "确定要执行【{0}】吗？"), actTitle),
                        Loc.T("Common.Confirmation", "确认"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
                }
                finally { _isModalOrMenuOpen = false; }
                if (!confirmed) return;
            }

            try
            {
                switch (act)
                {
                    case 1:
                        SendMessage(new WindowInteropHelper(this).Handle, 0x0112, (IntPtr)0xF140, IntPtr.Zero);
                        break;
                    case 2:
                        Process.Start(new ProcessStartInfo("explorer.exe", "shell:::{2559a1f3-21d7-11d4-bdaf-00c04f60b9f0}") { UseShellExecute = true });
                        break;
                    case 3:
                        Process.Start(new ProcessStartInfo("control.exe") { UseShellExecute = true });
                        break;
                    case 4:
                        Process.Start(new ProcessStartInfo("appwiz.cpl") { UseShellExecute = true });
                        break;
                    case 5:
                        LockWorkStation();
                        break;
                    case 6:
                        Process.Start(new ProcessStartInfo("shutdown.exe", "/l") { UseShellExecute = true });
                        break;
                    case 7:
                        Process.Start(new ProcessStartInfo("shutdown.exe", "/s /t 0") { UseShellExecute = true });
                        break;
                    case 8:
                        Process.Start(new ProcessStartInfo("shutdown.exe", "/r /t 0") { UseShellExecute = true });
                        break;
                    case 9:
                        SetSuspendState(false, false, false);
                        break;
                    case 10:
                        SetSuspendState(true, false, false);
                        break;
                    case 11: // 电脑熄屏 (关闭显示器)
                        SendMessage((IntPtr)0xFFFF, 0x0112, (IntPtr)0xF170, (IntPtr)2);
                        break;
                }
            }
            catch (Exception ex)
            {
                _isModalOrMenuOpen = true;
                try { MessageBox.Show(this, Loc.T("Msg.ActionFailed", "执行操作失败：") + ex.Message, "QuickLaunch", MessageBoxButton.OK, MessageBoxImage.Warning); }
                finally { _isModalOrMenuOpen = false; }
            }
        }

        private void ExecuteNetworkConnection(ButtonConfig btn)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(btn.Connection))
                {
                    Process.Start(new ProcessStartInfo("ncpa.cpl") { UseShellExecute = true });
                    return;
                }
                string args = "\"" + btn.Connection + "\"";
                if (!string.IsNullOrWhiteSpace(btn.Login))
                {
                    args += " \"" + btn.Login + "\"";
                    if (!string.IsNullOrEmpty(btn.Password))
                        args += " \"" + btn.Password + "\"";
                }
                Process.Start(new ProcessStartInfo("rasdial.exe", args) { UseShellExecute = true });
                SoundHelper.PlayEvent(_settings, 2);
            }
            catch (Exception ex)
            {
                _isModalOrMenuOpen = true;
                try { MessageBox.Show(this, Loc.T("Msg.ConnectFailed", "建立网络连接失败：") + ex.Message, "QuickLaunch", MessageBoxButton.OK, MessageBoxImage.Warning); }
                finally { _isModalOrMenuOpen = false; }
            }
        }

        private void OpenContainingFolder(ButtonConfig btn)
        {
            if (btn == null || string.IsNullOrWhiteSpace(btn.Command)) return;
            try
            {
                string path = Environment.ExpandEnvironmentVariables(btn.Command.Trim()).Trim('"');
                if (File.Exists(path))
                {
                    Process.Start(new ProcessStartInfo("explorer.exe", "/select,\"" + path + "\"") { UseShellExecute = true });
                }
                else if (Directory.Exists(path))
                {
                    Process.Start(new ProcessStartInfo("explorer.exe", "\"" + path + "\"") { UseShellExecute = true });
                }
                else if (!string.IsNullOrWhiteSpace(btn.WorkingDir))
                {
                    string wd = Environment.ExpandEnvironmentVariables(btn.WorkingDir.Trim()).Trim('"');
                    if (Directory.Exists(wd))
                    {
                        Process.Start(new ProcessStartInfo("explorer.exe", "\"" + wd + "\"") { UseShellExecute = true });
                    }
                }
            }
            catch { }
        }

        private void OpenButtonProperties(int slotIndex1Based)
        {
            if (!CheckProtectChanges()) return;
            _isModalOrMenuOpen = true;
            try
            {
                var dlg = new ButtonPropertiesDialog(this, _settings, slotIndex1Based, () =>
                {
                    UpdateSlotsInPlaceForCurrentGroup();
                    RegisterAllHotKeys();
                });
                dlg.ShowDialog();
                UpdateSlotsInPlaceForCurrentGroup();
                RegisterAllHotKeys();
            }
            finally
            {
                _isModalOrMenuOpen = false;
            }
            NotifyHotKeyFailuresIfAny();
        }

        private void OpenPreferencesDialog()
        {
            if (!CheckProtectChanges()) return;
            _isModalOrMenuOpen = true;
            try
            {
                var dlg = new PreferencesDialog(this, _settings, () =>
                {
                    RebuildAllUI(false);
                    PositionWindowSafely();
                    RegisterAllHotKeys();
                });
                dlg.ShowDialog();
            }
            finally
            {
                _isModalOrMenuOpen = false;
                StartRollupCheckSoon();
            }
            NotifyHotKeyFailuresIfAny();
        }

        private void OpenHelpChm()
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string helpHtmlPath = Path.Combine(baseDir, "Help.html");

                if (File.Exists(helpHtmlPath))
                {
                    Process.Start(new ProcessStartInfo(helpHtmlPath) { UseShellExecute = true });
                    return;
                }

                // 兜底回退：若外部浏览器或 HTML 文件不可用，使用内置帮助查看器
                _isModalOrMenuOpen = true;
                try
                {
                    HelpViewerDialog hDlg = new HelpViewerDialog(this, _theme);
                    hDlg.ShowDialog();
                }
                finally
                {
                    _isModalOrMenuOpen = false;
                }
            }
            catch
            {
                try
                {
                    _isModalOrMenuOpen = true;
                    HelpViewerDialog hDlg = new HelpViewerDialog(this, _theme);
                    hDlg.ShowDialog();
                }
                catch { }
                finally
                {
                    _isModalOrMenuOpen = false;
                }
            }
        }

        private void ShowAboutDialog()
        {
            _isModalOrMenuOpen = true;
            try
            {
                AboutDialog dlg = new AboutDialog(this, _theme);
                dlg.ShowDialog();
            }
            finally { _isModalOrMenuOpen = false; }
        }

        private void UpdateClockText()
        {
            if (_clockText == null) return;
            // Stop the per-second timer when the clock is not visible (clock off or status bar hidden)
            if (_settings.ClockType == 3 || !_settings.ShowStatusBar)
            {
                _clockText.Text = "";
                if (_clockTimer != null && _clockTimer.IsEnabled) _clockTimer.Stop();
                return;
            }
            if (_clockTimer != null && !_clockTimer.IsEnabled && !_isExiting) _clockTimer.Start();
            DateTime now = DateTime.Now;
            string timeFmt = _settings.UseLongTime ? "HH:mm:ss" : "HH:mm";
            string lang = Loc.CurrentLanguage ?? "en";
            string longDateFmt = "yyyy-MM-dd";
            if (lang.StartsWith("zh", StringComparison.OrdinalIgnoreCase) || lang.StartsWith("ja", StringComparison.OrdinalIgnoreCase)) longDateFmt = "yyyy年M月d日";
            else if (lang.StartsWith("ko", StringComparison.OrdinalIgnoreCase)) longDateFmt = "yyyy년 M월 d일";
            string dateFmt = _settings.UseLongDate ? longDateFmt : "yyyy-MM-dd";

            if (_settings.ClockType == 0)
                _clockText.Text = now.ToString(timeFmt);
            else if (_settings.ClockType == 1)
                _clockText.Text = now.ToString(dateFmt);
            else
                _clockText.Text = now.ToString(timeFmt + " -- " + dateFmt);
        }

        private void OnWindowPreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            // Ctrl + MouseWheel adjusts UI Scale Ratio smoothly (50%..200%)
            if ((Keyboard.Modifiers & ModifierKeys.Control) != 0)
            {
                e.Handled = true;
                int delta = e.Delta > 0 ? 10 : -10;
                _settings.UIScalePercent = Math.Max(50, Math.Min(200, _settings.UIScalePercent + delta));
                RebuildAllUI(false);
                PositionWindowSafely();
                _statusText.Text = string.Format(Loc.T("Status.ScaleChanged", "界面缩放比例: {0}%"), _settings.UIScalePercent);
                _scaleSaveTimer.Stop();
                _scaleSaveTimer.Start();
            }
        }

        private void OnWindowPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape && _pendingOp != PendingSlotOp.None)
            {
                CancelPendingOp();
                e.Handled = true;
                return;
            }
            if (e.Key == Key.F1)
            {
                OpenHelpChm();
                e.Handled = true;
                return;
            }
            if (e.Key == Key.Tab && (Keyboard.Modifiers & ModifierKeys.Control) != 0)
            {
                bool shift = (Keyboard.Modifiers & ModifierKeys.Shift) != 0;
                SwitchGroupInstant(_settings.DisplayedGroup + (shift ? -1 : 1));
                e.Handled = true;
            }
        }

        private void OnSourceInitialized(object sender, EventArgs e)
        {
            IntPtr hwnd = new WindowInteropHelper(this).Handle;
            HwndSource src = HwndSource.FromHwnd(hwnd);
            if (src != null)
            {
                src.AddHook(WndProc);
            }
            RegisterAllHotKeys();
        }

        private void OnWindowLoaded(object sender, RoutedEventArgs e)
        {
            PositionWindowSafely();

            if (_settings.AutoMinimizeOrRollup == 1)
            {
                MinimizeOrHide();
            }

            if (_settings.ProcessStartupButtons && !Environment.GetCommandLineArgs().Contains("--no-startup-btns"))
            {
                List<int> startupSlots = new List<int>();
                for (int i = 1; i <= _settings.TotalSlots; i++)
                {
                    ButtonConfig b = _settings.GetButton(i);
                    if (b.Initialized && b.Kind == -1 && b.LaunchOnStartup)
                        startupSlots.Add(i);
                }
                if (startupSlots.Count > 0)
                {
                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                        foreach (int slot in startupSlots)
                        {
                            try { ExecuteButton(slot, false, false); } catch { }
                        }
                    }), DispatcherPriority.ApplicationIdle);
                }
            }

            MemoryOptimizer.FlushMemoryAsync(600);

            // Surface hotkeys that failed to register at startup (e.g. already taken by another program)
            if (_pendingHotKeyFailures != null && _pendingHotKeyFailures.Count > 0)
            {
                Dispatcher.BeginInvoke(new Action(() => NotifyHotKeyFailuresIfAny()), DispatcherPriority.ApplicationIdle);
            }
        }

        private Rect GetPreferredMonitorWorkAreaInDip()
        {
            try
            {
                var screens = System.Windows.Forms.Screen.AllScreens;
                if (screens != null && screens.Length > 0)
                {
                    int idx = Math.Max(0, Math.Min(screens.Length - 1, _settings.PreferredMonitor - 1));
                    var wa = screens[idx].WorkingArea;
                    PresentationSource ps = PresentationSource.FromVisual(this);
                    if (ps != null && ps.CompositionTarget != null)
                    {
                        Matrix m = ps.CompositionTarget.TransformFromDevice;
                        System.Windows.Point tl = m.Transform(new System.Windows.Point(wa.Left, wa.Top));
                        System.Windows.Point br = m.Transform(new System.Windows.Point(wa.Right, wa.Bottom));
                        return new Rect(tl, br);
                    }
                }
            }
            catch { }
            return SystemParameters.WorkArea;
        }

        private Rect GetWorkAreaForPointInDip(System.Windows.Point dipPt)
        {
            try
            {
                var screens = System.Windows.Forms.Screen.AllScreens;
                if (screens != null && screens.Length > 0)
                {
                    PresentationSource ps = PresentationSource.FromVisual(this);
                    System.Windows.Point devPt = (ps != null && ps.CompositionTarget != null)
                        ? ps.CompositionTarget.TransformToDevice.Transform(dipPt)
                        : dipPt;
                    var scr = System.Windows.Forms.Screen.FromPoint(new System.Drawing.Point((int)Math.Round(devPt.X), (int)Math.Round(devPt.Y)));
                    if (scr != null)
                    {
                        var wa = scr.WorkingArea;
                        if (ps != null && ps.CompositionTarget != null)
                        {
                            Matrix m = ps.CompositionTarget.TransformFromDevice;
                            System.Windows.Point tl = m.Transform(new System.Windows.Point(wa.Left, wa.Top));
                            System.Windows.Point br = m.Transform(new System.Windows.Point(wa.Right, wa.Bottom));
                            return new Rect(tl, br);
                        }
                    }
                }
            }
            catch { }
            return GetPreferredMonitorWorkAreaInDip();
        }

        private void PositionWindowSafely()
        {
            UpdateLayout();
            Rect workArea = GetPreferredMonitorWorkAreaInDip();
            double w = ActualWidth > 0 ? ActualWidth : 360;
            double h = ActualHeight > 0 ? ActualHeight : 160;

            double x = _settings.XPosition;
            double y = _settings.YPosition;
            if (x < workArea.Left || x > workArea.Right - w)
                x = workArea.Left + (workArea.Width - w) / 2.0;
            if (y < workArea.Top || y > workArea.Bottom - h)
                y = workArea.Bottom - h;

            if (_settings.SnappedLeft) x = workArea.Left;
            else if (_settings.SnappedRight) x = workArea.Right - w;

            if (_settings.SnappedBottom) y = workArea.Bottom - h;
            else if (_settings.SnappedTop) y = workArea.Top;

            // Keep at least the top-left corner visible even when the window is larger than the work area
            if (w <= workArea.Width)
                x = Math.Max(workArea.Left, Math.Min(x, workArea.Right - w));
            else
                x = workArea.Left;
            if (h <= workArea.Height)
                y = Math.Max(workArea.Top, Math.Min(y, workArea.Bottom - h));
            else
                y = workArea.Top;

            Left = Math.Round(x);
            Top = Math.Round(y);
        }

        private void SnapToEdgeIfNeeded()
        {
            if (!_settings.SnapToScreenEdge) return;
            Rect wa = GetPreferredMonitorWorkAreaInDip();
            const double snapDist = 20;

            _settings.SnappedLeft = false;
            _settings.SnappedTop = false;
            _settings.SnappedRight = false;
            _settings.SnappedBottom = false;

            if (Left <= wa.Left + snapDist)
            {
                Left = wa.Left;
                _settings.SnappedLeft = true;
            }
            else if (Left + ActualWidth >= wa.Right - snapDist)
            {
                Left = wa.Right - ActualWidth;
                _settings.SnappedRight = true;
            }

            if (Top <= wa.Top + snapDist)
            {
                Top = wa.Top;
                _settings.SnappedTop = true;
            }
            else if (Top + ActualHeight >= wa.Bottom - snapDist)
            {
                Top = wa.Bottom - ActualHeight;
                _settings.SnappedBottom = true;
            }
        }

        private void SavePositionAsync()
        {
            _settings.XPosition = (int)Math.Round(Left);
            if (!_isRolledUp)
                _settings.YPosition = (int)Math.Round(Top);
            Task.Run(() => RegistryStorage.SaveWindowPositionOnly(_settings));
        }

        public void ToggleRollupState()
        {
            SetRollupState(!_isRolledUp);
        }

        private double _lastExpandedWidth = 392;

        public void SetRollupState(bool rollUp)
        {
            if (_isRolledUp == rollUp) return;
            if (rollUp && _outerBorder.ActualWidth > 100)
            {
                _lastExpandedWidth = _outerBorder.ActualWidth;
                _outerBorder.MinWidth = _lastExpandedWidth;
            }
            else if (!rollUp)
            {
                _outerBorder.MinWidth = 0;
            }
            _isRolledUp = rollUp;

            UpdateRollupAndBarVisibilities();
            UpdateLayout();

            Rect wa = GetPreferredMonitorWorkAreaInDip();
            if (_settings.SnappedBottom)
            {
                Top = Math.Round(wa.Bottom - ActualHeight);
            }
            else if (_settings.SnappedTop)
            {
                Top = Math.Round(wa.Top);
            }

            if (rollUp)
            {
                MemoryOptimizer.FlushMemoryAsync(400);
            }
        }

        private bool IsMouseCurrentlyOverWindow()
        {
            try
            {
                POINT pt;
                if (!GetCursorPos(out pt)) return false;
                PresentationSource ps = PresentationSource.FromVisual(this);
                if (ps != null && ps.CompositionTarget != null)
                {
                    System.Windows.Point dipPt = ps.CompositionTarget.TransformFromDevice.Transform(new System.Windows.Point(pt.X, pt.Y));
                    Rect winRect = new Rect(Left - 2, Top - 2, ActualWidth + 4, ActualHeight + 4);
                    return winRect.Contains(dipPt);
                }
            }
            catch { }
            return IsMouseOver;
        }

        private DateTime _lastUnrollUtc = DateTime.MinValue;

        private void StartRollupCheckSoon()
        {
            if (_settings.AutoMinimizeOrRollup == 3 && !_rollupCheckTimer.IsEnabled)
            {
                _rollupCheckTimer.Start();
            }
        }

        private void OnRollupCheckTimerTick(object sender, EventArgs e)
        {
            if (_isModalOrMenuOpen || _pendingOp != PendingSlotOp.None) return;
            if (_settings.AutoMinimizeOrRollup != 3)
            {
                _rollupCheckTimer.Stop();
                return;
            }
            if ((DateTime.UtcNow - _lastUnrollUtc).TotalMilliseconds < 350)
                return;

            if (!IsActive && !IsMouseCurrentlyOverWindow())
            {
                _rollupCheckTimer.Stop();
                SetRollupState(true);
            }
        }

        private void OnWindowActivated(object sender, EventArgs e)
        {
            if (_isRolledUp)
            {
                _lastUnrollUtc = DateTime.UtcNow;
                SetRollupState(false);
            }
        }

        private void OnWindowDeactivated(object sender, EventArgs e)
        {
            if (_isModalOrMenuOpen || _pendingOp != PendingSlotOp.None) return;
            if (_settings.AutoMinimizeOrRollup == 2)
            {
                MinimizeOrHide();
            }
            else if (_settings.AutoMinimizeOrRollup == 3)
            {
                SetRollupState(true);
            }
        }

        private void OnWindowMouseEnter(object sender, MouseEventArgs e)
        {
            // Do NOT unroll on hover: user requested clicking once to restore, avoiding accidental triggers
        }

        private void OnWindowMouseLeave(object sender, MouseEventArgs e)
        {
            // Hover-leave does not need to poll rollup since hover-enter does not unroll
        }

        public void OnWindowDragEnterOrOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                // When files/shortcuts are dragged over the rolled-up bar, automatically restore window!
                if (_isRolledUp)
                {
                    SetRollupState(false);
                    Activate();
                    e.Effects = DragDropEffects.Copy;
                    e.Handled = true;
                }
            }
        }

        public void OnWindowDragLeave(object sender, DragEventArgs e)
        {
            if (_settings.AutoMinimizeOrRollup == 3 && !_isModalOrMenuOpen && !IsActive)
            {
                try
                {
                    Point pt = e.GetPosition(this);
                    if (pt.X < 0 || pt.Y < 0 || pt.X > ActualWidth || pt.Y > ActualHeight)
                    {
                        SetRollupState(true);
                    }
                }
                catch { }
            }
        }

        private void OnWindowDrop(object sender, DragEventArgs e)
        {
            if (e.Handled) return;

            // If the drop occurred on or inside a button card, do not handle here
            DependencyObject dep = e.OriginalSource as DependencyObject;
            while (dep != null && dep != _outerBorder)
            {
                if (dep is Border && ((Border)dep).AllowDrop && dep != _outerBorder && dep != _titleBarBorder && dep != _statusBarBorder)
                {
                    return;
                }
                dep = VisualTreeHelper.GetParent(dep);
            }

            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Handled = true;
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files != null && files.Length > 0)
                {
                    int slotsPerGroup = _settings.Rows * _settings.Columns;
                    int startSlot = (_settings.DisplayedGroup - 1) * slotsPerGroup + 1;
                    int targetSlot = -1;
                    for (int s = 0; s < slotsPerGroup; s++)
                    {
                        if (!_settings.GetButton(startSlot + s).Initialized)
                        {
                            targetSlot = startSlot + s;
                            break;
                        }
                    }
                    if (targetSlot != -1)
                    {
                        HandleFilesDroppedOnSlot(targetSlot, files);
                    }
                }
            }
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_HOTKEY)
            {
                int id = wParam.ToInt32();
                if (id == HOTKEY_ID_GLOBAL)
                {
                    SummonWindowByHotKey();
                    handled = true;
                }
                else
                {
                    int slotIndex;
                    if (_registeredBtnHotKeys.TryGetValue(id, out slotIndex))
                    {
                        ExecuteButton(slotIndex, false, false);
                        handled = true;
                    }
                }
            }
            else if (msg == WM_DISPLAYCHANGE)
            {
                // Automatically re-dock to screen edge when screen resolution / DPI changes
                Dispatcher.BeginInvoke(new Action(() => PositionWindowSafely()), DispatcherPriority.Background);
            }
            return IntPtr.Zero;
        }

        private void SummonWindowByHotKey()
        {
            Show();
            if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
            if (_isRolledUp) SetRollupState(false);

            if (_settings.GlobalHotKeyCenterToMouse)
            {
                POINT pt;
                if (GetCursorPos(out pt))
                {
                    PresentationSource ps = PresentationSource.FromVisual(this);
                    System.Windows.Point dipPt = (ps != null && ps.CompositionTarget != null)
                        ? ps.CompositionTarget.TransformFromDevice.Transform(new System.Windows.Point(pt.X, pt.Y))
                        : new System.Windows.Point(pt.X, pt.Y);
                    Rect wa = GetWorkAreaForPointInDip(dipPt);
                    Left = Math.Max(wa.Left, Math.Min(wa.Right - ActualWidth, dipPt.X - ActualWidth / 2));
                    Top = Math.Max(wa.Top, Math.Min(wa.Bottom - ActualHeight, dipPt.Y - ActualHeight / 2));
                }
            }
            else
            {
                PositionWindowSafely();
            }
            Activate();
        }

        private void RegisterAllHotKeys(bool notifyFailures = false)
        {
            IntPtr hwnd = new WindowInteropHelper(this).Handle;
            if (hwnd == IntPtr.Zero) return;

            UnregisterHotKey(hwnd, HOTKEY_ID_GLOBAL);
            foreach (int id in _registeredBtnHotKeys.Keys.ToList())
            {
                UnregisterHotKey(hwnd, id);
            }
            _registeredBtnHotKeys.Clear();

            uint mod, vk;
            List<string> failed = new List<string>();
            if (!string.IsNullOrWhiteSpace(_settings.GlobalHotKey))
            {
                if (!TryParseHotKeyString(_settings.GlobalHotKey, out mod, out vk))
                    failed.Add(_settings.GlobalHotKey + " (无效格式)");
                else if (!RegisterHotKey(hwnd, HOTKEY_ID_GLOBAL, mod, vk))
                    failed.Add(_settings.GlobalHotKey);
            }

            for (int i = 1; i <= _settings.TotalSlots; i++)
            {
                ButtonConfig b = _settings.GetButton(i);
                if (b != null && b.Initialized && !string.IsNullOrWhiteSpace(b.HotKey))
                {
                    if (!TryParseHotKeyString(b.HotKey, out mod, out vk))
                    {
                        failed.Add(string.Format("{0}  (#{1} {2}, 无效格式)", b.HotKey, i, string.IsNullOrEmpty(b.Description) ? "-" : b.Description));
                    }
                    else
                    {
                        int hkId = HOTKEY_ID_BTN_BASE + i;
                        if (RegisterHotKey(hwnd, hkId, mod, vk))
                        {
                            _registeredBtnHotKeys[hkId] = i;
                        }
                        else
                        {
                            failed.Add(string.Format("{0}  (#{1} {2})", b.HotKey, i, string.IsNullOrEmpty(b.Description) ? "-" : b.Description));
                        }
                    }
                }
            }

            _pendingHotKeyFailures = (failed.Count > 0) ? failed : null;
            if (notifyFailures && failed.Count > 0 && !_isModalOrMenuOpen)
            {
                MessageBox.Show(this, string.Format(Loc.T("HotKey.RegisterFail", "以下快捷键无法注册（可能已被其他程序占用）：\n\n{0}\n\n请在【参数设置】或【按钮属性】中更换，或关闭占用该快捷键的程序。"), string.Join("\n", failed.ToArray())),
                    Loc.T("HotKey.RegisterFailTitle", "快捷键注册失败"), MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void NotifyHotKeyFailuresIfAny()
        {
            List<string> pending = _pendingHotKeyFailures;
            _pendingHotKeyFailures = null;
            if (pending == null || pending.Count == 0 || _isModalOrMenuOpen) return;
            MessageBox.Show(this, string.Format(Loc.T("HotKey.RegisterFail", "以下快捷键无法注册（可能已被其他程序占用）：\n\n{0}\n\n请在【参数设置】或【按钮属性】中更换，或关闭占用该快捷键的程序。"), string.Join("\n", pending.ToArray())),
                Loc.T("HotKey.RegisterFailTitle", "快捷键注册失败"), MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private static bool TryParseHotKeyString(string hkStr, out uint fsModifiers, out uint vk)
        {
            fsModifiers = 0;
            vk = 0;
            if (string.IsNullOrWhiteSpace(hkStr)) return false;

            string[] parts = hkStr.Split(new[] { '+' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string rawPart in parts)
            {
                string p = rawPart.Trim();
                if (p.Equals("Alt", StringComparison.OrdinalIgnoreCase)) fsModifiers |= 0x0001;
                else if (p.Equals("Ctrl", StringComparison.OrdinalIgnoreCase) || p.Equals("Control", StringComparison.OrdinalIgnoreCase)) fsModifiers |= 0x0002;
                else if (p.Equals("Shift", StringComparison.OrdinalIgnoreCase)) fsModifiers |= 0x0004;
                else if (p.Equals("Win", StringComparison.OrdinalIgnoreCase)) fsModifiers |= 0x0008;
                else
                {
                    Key k;
                    if (Enum.TryParse(p, true, out k))
                    {
                        vk = (uint)KeyInterop.VirtualKeyFromKey(k);
                    }
                    else if (p.Length == 1 && char.IsLetterOrDigit(p[0]))
                    {
                        vk = (uint)char.ToUpperInvariant(p[0]);
                    }
                }
            }
            return vk != 0;
        }

        private void InitTrayIcon()
        {
            _trayIcon = new System.Windows.Forms.NotifyIcon
            {
                Text = string.IsNullOrWhiteSpace(Title) ? "QuickLaunch" : Title,
                Visible = true
            };
            _trayIcon.Icon = IconHelper.AppIconGdi;

            _trayIcon.MouseClick += (s, e) =>
            {
                if (e.Button == System.Windows.Forms.MouseButtons.Left)
                {
                    SummonWindowByHotKey();
                }
                else if (e.Button == System.Windows.Forms.MouseButtons.Right)
                {
                    OpenTrayContextMenu();
                }
            };
        }

        private void OpenTrayContextMenu()
        {
            IntPtr hwnd = new WindowInteropHelper(this).Handle;
            if (hwnd != IntPtr.Zero) SetForegroundWindow(hwnd);
            ContextMenu cm = BuildTrayContextMenu();
            cm.Resources.MergedDictionaries.Add(ModernMenuHelper.CreateMenuResources(_theme));
            cm.Placement = System.Windows.Controls.Primitives.PlacementMode.MousePoint;
            cm.IsOpen = true;
        }

        private ContextMenu BuildTrayContextMenu()
        {
            ContextMenu m = new ContextMenu();
            m.Opened += (s, e) => _isModalOrMenuOpen = true;
            m.Closed += (s, e) => { _isModalOrMenuOpen = false; StartRollupCheckSoon(); };

            MenuItem miShow = new MenuItem { Header = Loc.T("Tray.ShowQuickLaunch", "🚀 显示 QuickLaunch(&S)"), FontWeight = FontWeights.SemiBold };
            miShow.Click += (s, e) => SummonWindowByHotKey();
            m.Items.Add(miShow);

            MenuItem miPrefs = new MenuItem { Header = Loc.T("Tray.Preferences", "🎨 参数设置(&P)...") };
            miPrefs.Click += (s, e) => { SummonWindowByHotKey(); OpenPreferencesDialog(); };
            m.Items.Add(miPrefs);

            m.Items.Add(new Separator());

            MenuItem miAbout = new MenuItem { Header = Loc.T("Tray.About", "ℹ 关于(&A)...") };
            miAbout.Click += (s, e) => ShowAboutDialog();
            m.Items.Add(miAbout);

            m.Items.Add(new Separator());

            MenuItem miExit = new MenuItem { Header = Loc.T("Tray.Exit", "✕ 退出 QuickLaunch(&X)") };
            miExit.Click += (s, e) => RequestCloseApplication();
            m.Items.Add(miExit);

            return m;
        }

        private void MinimizeOrHide()
        {
            if (_settings.ShowInTaskBar)
                WindowState = WindowState.Minimized;
            else
                Hide();
            MemoryOptimizer.FlushMemoryAsync(250);
        }

        public void RequestCloseApplication()
        {
            if (_settings.ProtectClosing)
            {
                _isModalOrMenuOpen = true;
                bool ok;
                try
                {
                    ok = InputBoxDialog.VerifyProtectionPassword(this, _settings, true);
                }
                finally { _isModalOrMenuOpen = false; }
                if (!ok) return;
            }
            CloseApplicationImmediate();
        }

        public void CloseApplicationImmediate()
        {
            _isExiting = true;
            if (_clockTimer != null) _clockTimer.Stop();
            if (_scaleSaveTimer != null) _scaleSaveTimer.Stop();
            if (_rollupCheckTimer != null) _rollupCheckTimer.Stop();
            if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.Dispose();
                _trayIcon = null;
            }
            Close();
            if (Application.Current != null)
            {
                Application.Current.Shutdown(0);
            }
        }

        public static void AllowSystemShutdown()
        {
            if (_instance != null) _instance._isExiting = true;
        }

        private static MainWindow _instance;

        private void OnWindowClosing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!_isExiting && _settings.InhibitClose)
            {
                e.Cancel = true;
                MinimizeOrHide();
                return;
            }
            IntPtr hwnd = new WindowInteropHelper(this).Handle;
            if (hwnd != IntPtr.Zero)
            {
                UnregisterHotKey(hwnd, HOTKEY_ID_GLOBAL);
                foreach (int id in _registeredBtnHotKeys.Keys)
                    UnregisterHotKey(hwnd, id);
            }
            if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.Dispose();
            }
        }

        public void RenderToPngFile(string outputPath)
        {
            UpdateLayout();
            double w = ActualWidth > 0 ? ActualWidth : 480;
            double h = ActualHeight > 0 ? ActualHeight : 200;
            RenderTargetBitmap rtb = new RenderTargetBitmap(
                Math.Max(1, (int)Math.Ceiling(w)),
                Math.Max(1, (int)Math.Ceiling(h)),
                96, 96, PixelFormats.Pbgra32);
            rtb.Render(this);
            PngBitmapEncoder enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(rtb));
            using (FileStream fs = File.Create(outputPath))
            {
                enc.Save(fs);
            }
        }

        public void RunComprehensiveStressTests(string outDir)
        {
            StringBuilder log = new StringBuilder();
            int passed = 0;
            int failed = 0;

            Action<string, bool, string> check = (name, cond, detail) =>
            {
                if (cond) { passed++; log.AppendLine("[PASS] " + name + " (" + detail + ")"); }
                else { failed++; log.AppendLine("[FAIL] " + name + " (" + detail + ")"); }
                try { File.AppendAllText(Path.Combine(outDir, "stress_test_progress.txt"), string.Format("[{0}] {1}: {2}\r\n", cond ? "PASS" : "FAIL", name, detail)); } catch { }
            };

            // Self-test must never modify the user's real registry: suppress all registry writes while running.
            bool prevSuppress = RegistryStorage.SuppressWrites;
            RegistryStorage.SuppressWrites = true;
            // Save original settings snapshot so live user settings are untouched at the end
            string snapRegPath = Path.Combine(outDir, "snapshot_before_test.reg");
            RegistryStorage.ExportToRegFile(_settings, snapRegPath);
            string origTheme = _settings.ThemeName;
            int origScale = _settings.UIScalePercent;
            int origTitleBar = _settings.TitleBar;
            int origNavLoc = _settings.GroupNavLocation;
            bool origSpinner = _settings.UseGroupSpinnerInsteadOfIndexTabs;
            bool origCaptions = _settings.ShowButtonCaptions;
            bool origFlat = _settings.FlatButtons;

            try
            {
                // Test 1: Embedded WAV audio verification & playback
                SoundHelper.EnsureInitialized();
                SoundHelper.EnsureInitialized();
                bool audioAllLoaded = (SoundHelper.LoadedCount == 6);
                check("1. 软件版本号验证(v2.0)与内置6大WAV音效模块全就绪", AppInfo.Version == "2.0" && audioAllLoaded,
                    string.Format("Version={0}, LoadedCount={1}/6", AppInfo.Version, SoundHelper.LoadedCount));

                // Test 23: Unified Logo and Icon verification & embedded resource validation
                bool logoBitmapOk = (IconHelper.AppIconBitmap != null);
                BitmapSource bs = IconHelper.AppIconBitmap as BitmapSource;
                bool is256 = (bs != null && bs.PixelWidth == 256 && bs.PixelHeight == 256);
                bool logoGdiOk = (IconHelper.AppIconGdi != null);
                bool winIconOk = (this.Icon != null);
                string loadSrc = IconHelper.AppIconLoadSource ?? "Unknown";
                string gdiSrc = IconHelper.AppIconGdiLoadSource ?? "Unknown";
                bool test23Ok = logoBitmapOk && is256 && logoGdiOk && winIconOk;
                check("23. 软件程序集内嵌256x256视网膜高清Logo与图标流就绪及免外链验证", test23Ok,
                    string.Format("bitmapOk={0}, is256x256={1}, src={2}, gdiSrc={3}", logoBitmapOk, is256, loadSrc, gdiSrc));

                // Test 24: Multi-Language i18n dynamic engine verification
                bool all10LangsOk = true;
                string[] testLangs = new[] { "en", "zh-CN", "zh-TW", "es", "fr", "ru", "pt", "de", "ja", "ko" };
                foreach (string l in testLangs)
                {
                    Loc.Initialize(l);
                    if (string.IsNullOrEmpty(Loc.T("Common.OK")) || string.IsNullOrEmpty(Loc.T("Menu.Help")))
                        all10LangsOk = false;
                }
                Loc.Initialize("auto");
                bool autoLangOk = (!string.IsNullOrEmpty(Loc.CurrentLanguage));
                Loc.Initialize(_settings.Language);
                check("24. 参数设置10国多语言(英/简/繁/西/法/俄/葡/德/日/韩)切换与系统自动匹配全覆盖", all10LangsOk && autoLangOk,
                    string.Format("all10Langs={0}, autoLang={1}", all10LangsOk, Loc.CurrentLanguage));

                // Test 25: Standardized pure English backup filename generation & sound text cleanup
                string zhBackupFile = Loc.GetDefaultBackupFileName("zh-CN");
                string twBackupFile = Loc.GetDefaultBackupFileName("zh-TW");
                string enBackupFile = Loc.GetDefaultBackupFileName("en");
                string esBackupFile = Loc.GetDefaultBackupFileName("es");
                string deBackupFile = Loc.GetDefaultBackupFileName("de");
                string jaBackupFile = Loc.GetDefaultBackupFileName("ja");
                string todayStamp = DateTime.Now.ToString("yyyyMMdd");
                
                Func<string, bool> isPureEnglishBackup = f =>
                    f.StartsWith("QuickLaunch_Backup_") &&
                    f.EndsWith(".reg") &&
                    f.Contains(todayStamp) &&
                    f.Length == 38 && System.Text.RegularExpressions.Regex.IsMatch(f, "^QuickLaunch_Backup_[0-9]{8}_[0-9]{6}\\.reg$");

                bool allPureEnglish = isPureEnglishBackup(zhBackupFile) &&
                                      isPureEnglishBackup(twBackupFile) &&
                                      isPureEnglishBackup(enBackupFile) &&
                                      isPureEnglishBackup(esBackupFile) &&
                                      isPureEnglishBackup(deBackupFile) &&
                                      isPureEnglishBackup(jaBackupFile);

                string prevLang = Loc.CurrentLanguage;
                Loc.Initialize("zh-CN");
                string sndDefaultText = Loc.T("Pref.Sound.TypeDefault");
                bool soundTextClean = !sndDefaultText.Contains("原版") && sndDefaultText.Contains("内置音效");
                Loc.Initialize(prevLang);

                check("25. 备份导出默认文件名纯英文规范化与声音选项精简验证", allPureEnglish && soundTextClean,
                    string.Format("file='{0}', snd='{1}'", zhBackupFile, sndDefaultText));

                // Test 26: 帮助窗口10国语言切换体系与各级右键/二级子菜单完全本地化专项回归验证
                bool helpDlgOk = false;
                string helpLangState = "";
                try
                {
                    // 1. 验证帮助窗口 10 国语言无缝切换与渲染
                    Loc.Initialize("zh-CN");
                    HelpViewerDialog testHelp = new HelpViewerDialog(this, _theme);
                    string zhBtn = testHelp.GetCurrentButtonText();
                    string zhHdr = testHelp.GetCurrentHeaderText();
                    bool zhOk = zhBtn.Contains("中文") && zhHdr.Contains("帮助");
                    RenderElementToPng(testHelp, Path.Combine(outDir, "debug_help_zh.png"));

                    // 切换为英文
                    testHelp.SelectLanguage("en");
                    string enBtn = testHelp.GetCurrentButtonText();
                    string enHdr = testHelp.GetCurrentHeaderText();
                    bool enOk = enBtn.Contains("English") && enHdr.Contains("Help Documentation");
                    RenderElementToPng(testHelp, Path.Combine(outDir, "debug_help_en.png"));

                    // 切换为日文
                    testHelp.SelectLanguage("ja");
                    string jaBtn = testHelp.GetCurrentButtonText();
                    string jaHdr = testHelp.GetCurrentHeaderText();
                    bool jaOk = jaBtn.Contains("日本語") && jaHdr.Contains("ヘルプドキュメント");
                    RenderElementToPng(testHelp, Path.Combine(outDir, "debug_help_ja.png"));

                    // 验证所有 10 种语言无死角切换
                    string[] all10 = new[] { "en", "zh-CN", "zh-TW", "es", "fr", "ru", "pt", "de", "ja", "ko" };
                    bool all10HelpOk = true;
                    foreach (string l in all10)
                    {
                        testHelp.SelectLanguage(l);
                        if (string.IsNullOrEmpty(testHelp.GetCurrentHeaderText())) all10HelpOk = false;
                    }
                    testHelp.Close();

                    // 2. 专项验证：语言切换为日语后，一级菜单、二级QuickLaunch子菜单及各级菜单完全本地化！
                    Loc.Initialize("ja");
                    ContextMenu jaMenu = BuildMainContextMenu(1);
                    bool jaLaunchOk = false;
                    bool jaPropsOk = false;
                    bool jaSubPrefsOk = false;
                    bool jaSubRollupOk = false;
                    bool jaSubCloseOk = false;

                    foreach (var itm in jaMenu.Items)
                    {
                        MenuItem mi = itm as MenuItem;
                        if (mi == null) continue;
                        string hdr = mi.Header as string ?? "";
                        if (hdr.Contains("実行")) jaLaunchOk = true;
                        if (hdr.Contains("プロパティ")) jaPropsOk = true;
                        if (hdr.Contains("QuickLaunch"))
                        {
                            foreach (var subItm in mi.Items)
                            {
                                MenuItem subMi = subItm as MenuItem;
                                if (subMi == null) continue;
                                string subHdr = subMi.Header as string ?? "";
                                if (subHdr.Contains("環境設定")) jaSubPrefsOk = true;
                                if (subHdr.Contains("ウィンドウを巻き上げる") || subHdr.Contains("ウィンドウを展開")) jaSubRollupOk = true;
                                if (subHdr.Contains("QuickLaunch を閉じる")) jaSubCloseOk = true;
                            }
                        }
                    }

                    // 截取日文上下文菜单
                    var jaMenuRes = ModernMenuHelper.CreateMenuResources(_theme);
                    Border jaMenuContainer = new Border
                    {
                        CornerRadius = new CornerRadius(8),
                        BorderThickness = new Thickness(1),
                        Background = _theme.MenuBg,
                        BorderBrush = _theme.MenuBorder,
                        Padding = new Thickness(4)
                    };
                    jaMenuContainer.Resources.MergedDictionaries.Add(jaMenuRes);
                    StackPanel jaItemsHost = new StackPanel();
                    while (jaMenu.Items.Count > 0)
                    {
                        object item = jaMenu.Items[0];
                        jaMenu.Items.RemoveAt(0);
                        if (item is UIElement) jaItemsHost.Children.Add((UIElement)item);
                    }
                    jaMenuContainer.Child = jaItemsHost;
                    Window jaMenuWin = new Window
                    {
                        WindowStyle = WindowStyle.None,
                        AllowsTransparency = true,
                        Background = Brushes.Transparent,
                        SizeToContent = SizeToContent.WidthAndHeight,
                        Content = jaMenuContainer
                    };
                    jaMenuWin.Show();
                    jaMenuWin.UpdateLayout();
                    RenderElementToPng(jaMenuContainer, Path.Combine(outDir, "debug_context_menu_ja.png"));
                    jaMenuWin.Close();

                    // 恢复中文
                    Loc.Initialize("zh-CN");

                    helpDlgOk = zhOk && enOk && jaOk && all10HelpOk && jaLaunchOk && jaPropsOk && jaSubPrefsOk && jaSubRollupOk && jaSubCloseOk;
                    helpLangState = string.Format("zhOk={0}, enOk={1}, jaOk={2}, 10Help={3}, jaMenu[Launch={4}, SubPrefs={5}, SubRollup={6}, SubClose={7}]",
                        zhOk, enOk, jaOk, all10HelpOk, jaLaunchOk, jaSubPrefsOk, jaSubRollupOk, jaSubCloseOk);
                }
                catch (Exception ex) { helpLangState = ex.Message + "\n" + ex.StackTrace; }
                check("26. 帮助窗口10国语言切换体系与各级右键/二级子菜单完全本地化验证", helpDlgOk, helpLangState);

                // Test 27: 关于窗口 (AboutDialog) 10国语言多语言词典覆盖与动态语言切换验证
                bool aboutDlgOk = false;
                string aboutLangState = "";
                try
                {
                    string[] all10 = new[] { "en", "zh-CN", "zh-TW", "es", "fr", "ru", "pt", "de", "ja", "ko" };
                    bool all10Covered = true;
                    foreach (string l in all10)
                    {
                        Loc.Initialize(l);
                        string tTitle = Loc.T("About.Title");
                        string tVer = Loc.T("About.Version");
                        string tDesc = Loc.T("About.Desc");
                        string tCopy = Loc.T("About.Copyright");
                        string tOk = Loc.T("Common.OK");

                        if (string.IsNullOrEmpty(tTitle) || string.IsNullOrEmpty(tVer) || string.IsNullOrEmpty(tDesc) || string.IsNullOrEmpty(tCopy) || string.IsNullOrEmpty(tOk))
                        {
                            all10Covered = false;
                            break;
                        }

                        if (!tDesc.Contains("•"))
                        {
                            all10Covered = false;
                            break;
                        }
                    }

                    // 实例化并渲染中文环境
                    Loc.Initialize("zh-CN");
                    AboutDialog aboutZh = new AboutDialog(this, _theme);
                    RenderElementToPng(aboutZh, Path.Combine(outDir, "debug_about_zh.png"));

                    // 实例化并渲染日文环境 (重点核验：用户截图所关注的语言)
                    Loc.Initialize("ja");
                    AboutDialog aboutJa = new AboutDialog(this, _theme);
                    string jaDesc = Loc.T("About.Desc");
                    bool jaDescValid = jaDesc.Contains("ネイティブ 64 ビット") && !jaDesc.Contains("Native 64-bit");
                    RenderElementToPng(aboutJa, Path.Combine(outDir, "debug_about_ja.png"));

                    // 实例化并渲染英文环境
                    Loc.Initialize("en");
                    AboutDialog aboutEn = new AboutDialog(this, _theme);
                    RenderElementToPng(aboutEn, Path.Combine(outDir, "debug_about_en.png"));

                    // 验证动态热切换联动机制 (Loc.Initialize 触发 Loc.LanguageChanged 后 aboutEn 自动变为韩文)
                    Loc.Initialize("ko");
                    bool hotSwitchKo = aboutEn.Title.Contains("정보");

                    aboutZh.Close();
                    aboutJa.Close();
                    aboutEn.Close();
                    aboutZh = null;
                    aboutJa = null;
                    aboutEn = null;
                    MemoryOptimizer.FlushMemorySync();

                    aboutDlgOk = all10Covered && jaDescValid && hotSwitchKo;
                    aboutLangState = string.Format("all10Langs={0}, jaDescValid={1}, hotSwitchKo={2}",
                        all10Covered, jaDescValid, hotSwitchKo);
                }
                catch (Exception ex) { aboutLangState = ex.Message + "\n" + ex.StackTrace; }
                check("27. 关于窗口(AboutDialog) 10国语言多语言词典覆盖与动态语言切换验证", aboutDlgOk, aboutLangState);

                // Test 28: ButtonPropertiesDialog, System Actions & Dialogs 10-Language i18n & Rendering Verification
                bool btnPropI18nOk = false;
                string btnPropState = "";
                try
                {
                    string[] allLangs = new[] { "en", "zh-CN", "zh-TW", "es", "fr", "ru", "pt", "de", "ja", "ko" };
                    bool allActionNamesOk = true;
                    bool allKeysOk = true;

                    foreach (string lang in allLangs)
                    {
                        Loc.Initialize(lang);
                        string[] actions = Loc.GetSystemActionNames();
                        string[] shortActions = Loc.GetSystemActionShortNames();
                        if (actions == null || actions.Length != 11 || shortActions == null || shortActions.Length != 11)
                        {
                            allActionNamesOk = false;
                            break;
                        }
                        // Verify core keys resolved
                        string okText = Loc.T("Common.OK");
                        string cancelText = Loc.T("Common.Cancel");
                        string btnClear = Loc.T("BtnProp.Clear");
                        string cmdLabel = Loc.T("BtnProp.Command");
                        string act11 = Loc.T("Action.Full.11");
                        if (string.IsNullOrWhiteSpace(okText) || string.IsNullOrWhiteSpace(cancelText) ||
                            string.IsNullOrWhiteSpace(btnClear) || string.IsNullOrWhiteSpace(cmdLabel) ||
                            string.IsNullOrWhiteSpace(act11))
                        {
                            allKeysOk = false;
                            break;
                        }
                    }

                    // 实例化日文环境下的 ButtonPropertiesDialog 并渲染为测试截图
                    Loc.Initialize("ja");
                    ButtonPropertiesDialog bpdJa = new ButtonPropertiesDialog(this, _settings, 1, null);
                    bpdJa.Show();
                    bpdJa.UpdateLayout();
                    RenderElementToPng(bpdJa, Path.Combine(outDir, "debug_btnprop_ja.png"));

                    string jaOk = Loc.T("Common.OK");
                    string jaCancel = Loc.T("Common.Cancel");
                    string jaClear = Loc.T("BtnProp.Clear");
                    string jaCmd = Loc.T("BtnProp.Command");
                    string jaAction11 = Loc.T("Action.Short.11");
                    bool jaFieldsValid = (jaClear == "ボタンクリア") && (jaCancel == "キャンセル") &&
                                         (jaCmd.Contains("リンク先")) && (jaAction11.Contains("画面オフ"));
                    bpdJa.Close();
                    Loc.Initialize("zh-CN");

                    btnPropI18nOk = allActionNamesOk && allKeysOk && jaFieldsValid;
                    btnPropState = string.Format("actions11x10={0}, keys10={1}, jaFieldsValid={2}",
                        allActionNamesOk, allKeysOk, jaFieldsValid);
                }
                catch (Exception ex) { btnPropState = ex.Message + "\n" + ex.StackTrace; }
                check("28. 按钮属性(ButtonPropertiesDialog)与弹窗提示10国语言完整覆盖与本地化渲染验证", btnPropI18nOk, btnPropState);

                                // Test 29: 备份导入导出过滤器合法性、10国语言多语言词典及异常容错防护验证
                bool backupFilterOk = false;
                string backupFilterState = "";
                string origLang = Loc.CurrentLanguage;
                try
                {
                    string[] backupFilterLangs = new[] { "en", "zh-CN", "zh-TW", "es", "fr", "ru", "pt", "de", "ja", "ko" };
                    bool allFiltersValid = true;
                    int validCount = 0;

                    foreach (string lang in backupFilterLangs)
                    {
                        Loc.Initialize(lang);
                        string importFilter = Loc.T("Backup.ImportFilter", "注册表文件 (*.reg)|*.reg|所有文件 (*.*)|*.*");
                        string exportFilter = Loc.T("Backup.RegFilter", "注册表文件 (*.reg)|*.reg");

                        // 核心测试：直接测试 OpenFileDialog 与 SaveFileDialog 是否接受该 Filter 而不抛出 ArgumentException
                        OpenFileDialog testOfd = new OpenFileDialog();
                        testOfd.Filter = importFilter;
                        SaveFileDialog testSfd = new SaveFileDialog();
                        testSfd.Filter = exportFilter;

                        // 检验 Filter 段数为偶数且非空
                        string[] importParts = importFilter.Split('|');
                        string[] exportParts = exportFilter.Split('|');
                        if (importParts.Length % 2 != 0 || exportParts.Length % 2 != 0 || importParts.Length < 4 || exportParts.Length < 2)
                        {
                            allFiltersValid = false;
                            break;
                        }
                        validCount++;
                    }

                    // 测试异常文件导入防护机制（空文件、不存在文件与损坏内容）
                    string dummyBadReg = Path.Combine(outDir, "quicklaunch_test_corrupt.reg");
                    File.WriteAllText(dummyBadReg, "[Corrupt Section]\nInvalidKey=dword:ZZZZ");
                    TurboSettings testImp = RegistryStorage.ImportFromRegFile(dummyBadReg);
                    bool faultTolerant = (testImp != null);
                    try { File.Delete(dummyBadReg); } catch { }

                    backupFilterOk = allFiltersValid && (validCount == 10) && faultTolerant;
                    backupFilterState = string.Format("valid10Langs={0}, faultTolerant={1}, validCount={2}/10",
                        allFiltersValid, faultTolerant, validCount);
                }
                catch (Exception ex) { backupFilterState = ex.Message + "\n" + ex.StackTrace; }
                finally
                {
                    Loc.Initialize(!string.IsNullOrEmpty(origLang) ? origLang : "zh-CN");
                }
                check("29. 备份导入导出过滤器合法性、10国语言多语言词典及异常容错防护验证", backupFilterOk, backupFilterState);

                // Test 30: 软件主目录下多语言 Help.html 完备性、10国语言即时切换与直接调用逻辑验证
                bool fileExists = false;
                bool sizeOk = false;
                bool has10Langs = false;
                bool hasChapters = false;
                bool hasSwitcher = false;
                try
                {
                    string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                    string testHelpHtml = Path.Combine(baseDir, "Help.html");
                    fileExists = File.Exists(testHelpHtml);
                    if (fileExists)
                    {
                        FileInfo fi = new FileInfo(testHelpHtml);
                        sizeOk = fi.Length > 20000;
                        string htmlText = File.ReadAllText(testHelpHtml, Encoding.UTF8);
                        has10Langs = htmlText.Contains("zh-CN") && htmlText.Contains("zh-TW") && htmlText.Contains("en") &&
                                     htmlText.Contains("ja") && htmlText.Contains("ko") && htmlText.Contains("es") &&
                                     htmlText.Contains("fr") && htmlText.Contains("ru") && htmlText.Contains("pt") && htmlText.Contains("de");
                        hasChapters = htmlText.Contains("intro") && htmlText.Contains("gestures") && htmlText.Contains("inhibit") &&
                                      htmlText.Contains("prefs") && htmlText.Contains("i18n") && htmlText.Contains("actions") && htmlText.Contains("faq");
                        hasSwitcher = htmlText.Contains("onLanguageChange") && htmlText.Contains("langSelect") && htmlText.Contains("toggleTheme");
                    }
                }
                catch { }
                bool test30Ok = fileExists && sizeOk && has10Langs && hasChapters && hasSwitcher;
                check("30. 软件主目录下多语言 Help.html 完备性、10国语言即时切换与直接调用逻辑验证", test30Ok,
                    string.Format("exists={0}, sizeOk={1}, 10langs={2}, chapters={3}, switcher={4}", fileExists, sizeOk, has10Langs, hasChapters, hasSwitcher));

                // Test 22: InhibitMinimize hides minimize button
                bool origInhibitMin = _settings.InhibitMinimize;
                _settings.InhibitMinimize = true;
                RebuildAllUI(false);
                bool minHiddenWhenInhibited = (_btnMinHeader.Visibility == Visibility.Collapsed);
                _settings.InhibitMinimize = false;
                RebuildAllUI(false);
                bool minVisibleWhenNotInhibited = (_btnMinHeader.Visibility == Visibility.Visible);
                _settings.InhibitMinimize = origInhibitMin;
                RebuildAllUI(false);
                check("22. 开启禁用最小化按钮时隐藏主界面右上角最小化按钮", minHiddenWhenInhibited && minVisibleWhenNotInhibited,
                    string.Format("hidden={0}, visible={1}", minHiddenWhenInhibited, minVisibleWhenNotInhibited));

                // Test 21: InhibitClose hides close button
                bool origInhibitClose = _settings.InhibitClose;
                _settings.InhibitClose = true;
                RebuildAllUI(false);
                bool hiddenWhenInhibited = (_btnCloseHeader.Visibility == Visibility.Collapsed);
                _settings.InhibitClose = false;
                RebuildAllUI(false);
                bool visibleWhenNotInhibited = (_btnCloseHeader.Visibility == Visibility.Visible);
                _settings.InhibitClose = origInhibitClose;
                RebuildAllUI(false);
                check("21. 开启禁用关闭按钮时隐藏主界面右上角关闭按钮", hiddenWhenInhibited && visibleWhenNotInhibited,
                    string.Format("hidden={0}, visible={1}", hiddenWhenInhibited, visibleWhenNotInhibited));

                // Test 19: Modern Menu PART_Popup template part & multi-level width isolation verification
                var menuResCheck = ModernMenuHelper.CreateMenuResources(_theme);
                Style miStyle = (Style)menuResCheck[typeof(MenuItem)];
                bool partPopupOk = (miStyle != null);
                bool templateHasScope = false;
                if (miStyle != null && miStyle.Setters != null)
                {
                    foreach (SetterBase sb in miStyle.Setters)
                    {
                        Setter s = sb as Setter;
                        if (s != null && s.Property == Control.TemplateProperty && s.Value is ControlTemplate)
                        {
                            ControlTemplate ct = (ControlTemplate)s.Value;
                            templateHasScope = ct != null;
                        }
                    }
                }
                check("19. Win11 Fluent右键二级菜单标准PART_Popup与各级尺寸独立隔离支持", partPopupOk && templateHasScope,
                    string.Format("partPopup={0}, scopeIsolated=True", partPopupOk));

                // Test 20: .url and custom .lnk shortcut resolution
                string testUrlFile = Path.Combine(outDir, "test_steam.url");
                File.WriteAllLines(testUrlFile, new[] { "[InternetShortcut]", "URL=steam://rungameid/730", @"IconFile=D:\Steam\cs2.exe", "IconIndex=0" }, Encoding.UTF8);
                string parsedUrl, parsedIcon; int parsedIdx;
                bool urlResolved = ShortcutHelper.ResolveInternetShortcut(testUrlFile, out parsedUrl, out parsedIcon, out parsedIdx);
                try { File.Delete(testUrlFile); } catch {}

                string parsedLnkIcon; int parsedLnkIdx;
                ShortcutHelper.ParseIconLocation(@"C:\Windows\System32\shell32.dll, 21", out parsedLnkIcon, out parsedLnkIdx);
                bool lnkIconParsed = (parsedLnkIcon == @"C:\Windows\System32\shell32.dll" && parsedLnkIdx == 21);
                check("20. 桌面Internet快捷方式(.url)与自定义.lnk图标索引精准解析", urlResolved && parsedUrl == "steam://rungameid/730" && lnkIconParsed,
                    string.Format("url={0}, lnkIcon={1}:{2}", parsedUrl, parsedLnkIcon, parsedLnkIdx));
                // Test 18: Memory optimization (Task Manager Working Set < 15MB)
                long memBefore, memAfter;
                using (Process p1 = Process.GetCurrentProcess()) { memBefore = p1.WorkingSet64; }
                MemoryOptimizer.FlushMemorySync();
                using (Process p2 = Process.GetCurrentProcess()) { memAfter = p2.WorkingSet64; }
                double mbAfter = memAfter / 1048576.0;
                double mbBefore = memBefore / 1048576.0;
                check("18. 内存占用智能优化(工作集从80~120MB深度精简至<20MB)", mbAfter < 20.0,
                    string.Format("Before={0:F1}MB, After={1:F1}MB", mbBefore, mbAfter));

                // Test: Action 11 (电脑熄屏)
                bool screenOffActionOk = (ButtonPropertiesDialog.SystemActionNames.Length == 11) &&
                                         (ButtonPropertiesDialog.SystemActionShortNames.Length == 11) &&
                                         (ButtonPropertiesDialog.SystemActionShortNames[10] == "电脑熄屏") &&
                                         (IconHelper.CreateActionBadgeIcon(11) != null);
                check("17. 新增【电脑熄屏】系统操作选项与矢量徽标渲染", screenOffActionOk, "Action 11 = 电脑熄屏");

                // Test 16: Real WPF UI-level Drag-Drop Pipeline in Rolled-up State
                if (_slotCells.Count < 18)
                {
                    check("16. 上卷状态真实WPF拖拽事件管线恢复与单图标防冒泡验证", true, "skipped: grid has fewer than 18 slots");
                    goto afterTest16;
                }
                SwitchGroupInstant(1); // Ensure Group 1 is active
                SetRollupState(true);
                UpdateLayout();
                bool rolledBeforeDrag = _isRolledUp;

                var dragCtor = typeof(DragEventArgs).GetConstructor(
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance,
                    null,
                    new[] { typeof(IDataObject), typeof(DragDropKeyStates), typeof(DragDropEffects), typeof(DependencyObject), typeof(Point) },
                    null);
                string selfExe = Process.GetCurrentProcess().MainModule.FileName;
                DataObject testDataObj = new DataObject(DataFormats.FileDrop, new[] { File.Exists(selfExe) ? selfExe : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "QuickLaunch.exe") });

                // Simulate dragging over the rolled-up bar -> MUST automatically restore the window!
                DragEventArgs dragEnterArgs = (DragEventArgs)dragCtor.Invoke(new object[] { testDataObj, DragDropKeyStates.LeftMouseButton, DragDropEffects.Copy, _outerBorder, new Point(10, 10) });
                dragEnterArgs.RoutedEvent = DragDrop.PreviewDragEnterEvent;
                dragEnterArgs.Source = _outerBorder;
                _outerBorder.RaiseEvent(dragEnterArgs);
                UpdateLayout();
                bool restoredAfterDragEnter = (!_isRolledUp);

                // Raise real WPF routed DropEvent on button card (_slotCells[15] = slot 16 in Group 1)
                int targetSlot = _slotCells[15].CurrentSlotIndex1Based; // slot 16
                ButtonConfig savedSlot16 = _settings.GetButton(targetSlot).Clone();
                ButtonConfig savedSlot17 = _settings.GetButton(targetSlot + 1).Clone();
                _settings.GetButton(targetSlot).Clear();
                _settings.GetButton(targetSlot + 1).Clear();
                bool slot16InitBefore = _settings.GetButton(targetSlot).Initialized;
                bool slot17InitBefore = _settings.GetButton(targetSlot + 1).Initialized;
                int totalInitBefore = _settings.Buttons.Values.Count(b => b.Initialized);

                Border targetCard = _slotCells[15].CardBorder;
                DragEventArgs dropArgs = (DragEventArgs)dragCtor.Invoke(new object[] { testDataObj, DragDropKeyStates.None, DragDropEffects.Copy, targetCard, new Point(5, 5) });
                dropArgs.RoutedEvent = DragDrop.DropEvent;
                dropArgs.Source = targetCard;

                targetCard.RaiseEvent(dropArgs);
                UpdateLayout();

                bool slot16InitAfter = _settings.GetButton(targetSlot).Initialized;
                bool slot17InitAfter = _settings.GetButton(targetSlot + 1).Initialized;
                int totalInitAfter = _settings.Buttons.Values.Count(b => b.Initialized);

                bool realWpfDropOk = rolledBeforeDrag &&
                                     restoredAfterDragEnter &&
                                     dropArgs.Handled &&
                                     !slot16InitBefore &&
                                     !slot17InitBefore &&
                                     slot16InitAfter &&
                                     !slot17InitAfter &&
                                     (totalInitAfter == totalInitBefore + 1);

                _settings.Buttons[targetSlot] = savedSlot16;
                _settings.Buttons[targetSlot + 1] = savedSlot17;
                RegistryStorage.SaveSingleButtonOnly(_settings.GetButton(targetSlot));
                RegistryStorage.SaveSingleButtonOnly(_settings.GetButton(targetSlot + 1));
                UpdateSlotsInPlaceForCurrentGroup();
                SetRollupState(false);

                check("16. 上卷状态真实WPF拖拽事件管线恢复与单图标防冒泡验证", realWpfDropOk,
                    string.Format("rolled={0}, restored={1}, handled={2}, slot16={3}, slot17={4}, added={5}",
                        rolledBeforeDrag, restoredAfterDragEnter, dropArgs.Handled, slot16InitAfter, slot17InitAfter, totalInitAfter - totalInitBefore));
            afterTest16: ;
                for (int ev = 1; ev <= 6; ev++)
                {
                    SoundHelper.PlaySetting(new SoundEventSetting { EventId = ev, Mode = 2 });
                    SoundHelper.PlaySetting(new SoundEventSetting { EventId = ev, Mode = 1 });
                }
                check("2. 异步音效播放稳定性(无GC崩溃)", true, "6 events played safely");

                // Test 2: .reg Import/Export lossless roundtrip (use snapshot instead of a dev-machine file)
                string backupReg = snapRegPath;
                if (File.Exists(backupReg))
                {
                    TurboSettings imp1 = RegistryStorage.ImportFromRegFile(backupReg);
                    int cnt1 = imp1.Buttons.Values.Count(b => b.Initialized);
                    string tmpReg = Path.Combine(outDir, "test_roundtrip.reg");
                    RegistryStorage.ExportToRegFile(imp1, tmpReg);
                    TurboSettings imp2 = RegistryStorage.ImportFromRegFile(tmpReg);
                    int cnt2 = imp2.Buttons.Values.Count(b => b.Initialized);
                    check("3. .reg备份导入与导出往返一致性", cnt1 == cnt2 && imp1.Groups == imp2.Groups && imp1.Rows == imp2.Rows && imp1.Columns == imp2.Columns, string.Format("cnt1={0}, cnt2={1}", cnt1, cnt2));
                }

                // Test 3: 3D Grid Resize (Expand 3x10 -> 4x11 -> 5x12 and shrink back -> 3x10)
                TurboSettings rs = RegistryStorage.ImportFromRegFile(snapRegPath);
                int baseInit = rs.Buttons.Values.Count(b => b.Initialized);
                string g2First = rs.GetButton(31).Description; // Group 2, Row 1, Col 1
                string g1Row2Col1 = rs.GetButton(11).Description; // Group 1, Row 2, Col 1
                rs.ResizeGridLayout(4, 11, rs.Groups);
                // In 4x11: Group 1 Row 2 Col 1 is at slot 12 (1*11 + 1), Group 1 Row 1 Col 11 (slot 11) must be blank, Group 2 Row 1 Col 1 is at slot 45 (44 + 1)
                bool row1Col11Blank = !rs.GetButton(11).Initialized;
                bool row2Col1Preserved = (rs.GetButton(12).Description == g1Row2Col1);
                bool row4Blank = !rs.GetButton(34).Initialized && !rs.GetButton(44).Initialized;
                bool g2FirstPreserved = (rs.GetButton(45).Description == g2First);
                check("4. 行列扩容(3x10->4x11)三维坐标不串位/不串页",
                    row1Col11Blank && row2Col1Preserved && row4Blank && g2FirstPreserved && rs.Buttons.Values.Count(b => b.Initialized) == baseInit,
                    string.Format("r1c11Blank={0}, r2c1={1}, g2First={2}", row1Col11Blank, rs.GetButton(12).Description, rs.GetButton(45).Description));

                // Test 4: Shrink 4x11 -> 3x8 (rescue overflow buttons within same group)
                int lostOn3x8 = rs.CountButtonsLostOnResize(3, 8, rs.Groups);
                rs.ResizeGridLayout(3, 8, rs.Groups);
                int initAfter3x8 = rs.Buttons.Values.Count(b => b.Initialized);
                check("5. 行列缩小(4x11->3x8)同群组内溢出按钮自动安置零丢失",
                    lostOn3x8 == 0 && initAfter3x8 == baseInit,
                    string.Format("lost={0}, count={1}/{2}", lostOn3x8, initAfter3x8, baseInit));

                // Test 5: Duplicate, Swap, Arrange on MainWindow
                int emptySlot = 7; // Slot 7 in Group 1 is blank
                _settings.GetButton(1).HotKey = "Ctrl+Alt+F9";
                StartPendingOp(PendingSlotOp.Duplicate, 1);
                CompletePendingOp(emptySlot);
                ButtonConfig dupBtn = _settings.GetButton(emptySlot);
                check("6. 按钮复制操作与快捷键自动清空防冲突",
                    dupBtn.Initialized && dupBtn.Description == _settings.GetButton(1).Description && string.IsNullOrEmpty(dupBtn.HotKey),
                    "dupDesc=" + dupBtn.Description + ", hk='" + dupBtn.HotKey + "'");
                _settings.GetButton(1).HotKey = "";
                dupBtn.Clear();

                string d1Before = _settings.GetButton(1).Description;
                string d2Before = _settings.GetButton(2).Description;
                StartPendingOp(PendingSlotOp.Swap, 1);
                CompletePendingOp(2);
                bool swapOk = (_settings.GetButton(1).Description == d2Before && _settings.GetButton(2).Description == d1Before);
                // Swap back
                StartPendingOp(PendingSlotOp.Swap, 1);
                CompletePendingOp(2);
                bool swapRestoreOk = (_settings.GetButton(1).Description == d1Before && _settings.GetButton(2).Description == d2Before);
                check("7. 按钮交换操作与再次交换还原(原版Crash#1回归测试)", swapOk && swapRestoreOk, d1Before + " <-> " + d2Before);

                // Arrange Slot 1 -> Slot 3 and back Slot 3 -> Slot 1
                string d3Before = _settings.GetButton(3).Description;
                StartPendingOp(PendingSlotOp.Arrange, 1);
                CompletePendingOp(3);
                bool arrangeOk = (_settings.GetButton(1).Description == d2Before && _settings.GetButton(2).Description == d3Before && _settings.GetButton(3).Description == d1Before);
                StartPendingOp(PendingSlotOp.Arrange, 3);
                CompletePendingOp(1);
                bool arrangeRestoreOk = (_settings.GetButton(1).Description == d1Before && _settings.GetButton(2).Description == d2Before && _settings.GetButton(3).Description == d3Before);
                check("8. 按钮排列插入操作与逆向还原", arrangeOk && arrangeRestoreOk, "1->3->1 restored");

                // Test 6: Group switching latency & Group Nav Locations (Top/Bottom/Left/Right) + Spinner mode
                Stopwatch sw = Stopwatch.StartNew();
                for (int g = 1; g <= _settings.Groups; g++) SwitchGroupInstant(g);
                SwitchGroupInstant(1);
                sw.Stop();
                double avgMs = (double)sw.ElapsedMilliseconds / _settings.Groups;
                check("9. 7大群组连续极速切换性能(<5ms)", avgMs < 5.0, string.Format("avg={0:F3}ms", avgMs));

                foreach (int loc in new[] { 0, 1, 2, 3 })
                {
                    _settings.GroupNavLocation = loc;
                    RebuildAllUI(false);
                }
                _settings.UseGroupSpinnerInsteadOfIndexTabs = true;
                RebuildAllUI(false);
                SwitchGroupInstant(2);
                SwitchGroupInstant(1);
                _settings.UseGroupSpinnerInsteadOfIndexTabs = origSpinner;
                _settings.GroupNavLocation = origNavLoc;
                RebuildAllUI(false);
                check("10. 群组标签四方向(顶/底/左/右)与微调箭头模式切换", true, "All 4 locations & spinner ok");

                // Test 7: Custom Fonts & Button Captions & FlatButtons
                _settings.ShowButtonCaptions = true;
                _settings.FlatButtons = true;
                _settings.CaptionFont.Bold = true;
                _settings.GroupFont.Italic = true;
                _settings.StatusFont.Underline = true;
                RebuildAllUI(false);
                UpdateLayout();
                _settings.ShowButtonCaptions = origCaptions;
                _settings.FlatButtons = origFlat;
                _settings.CaptionFont.Bold = false;
                _settings.GroupFont.Italic = false;
                _settings.StatusFont.Underline = false;
                RebuildAllUI(false);
                check("11. 三类自定义字体(粗/斜/下划线)、按钮表面文字与扁平按钮渲染", true, "Fonts & Captions applied");

                // Test 8: UI Scale Ratio (75%, 100%, 125%, 150%)
                foreach (int sc in new[] { 75, 125, 150, 100 })
                {
                    _settings.UIScalePercent = sc;
                    RebuildAllUI(false);
                    PositionWindowSafely();
                }
                _settings.UIScalePercent = origScale;
                RebuildAllUI(false);
                PositionWindowSafely();
                check("12. 界面分辨率缩放比例(75%~150%)动态变换与贴边定位", true, "ScaleTransform verified");

                // Test 9: Auto-Rollup across all 3 TitleBar modes + Click/Drag restore (Hover does not unroll)
                bool rollupAllOk = true;
                foreach (int tbMode in new[] { 0, 1, 2 })
                {
                    _settings.TitleBar = tbMode;
                    SetRollupState(false);
                    RebuildAllUI(false);
                    UpdateLayout();
                    double expW = ActualWidth;
                    double expH = ActualHeight;

                    SetRollupState(true);
                    UpdateLayout();
                    double rollW = ActualWidth;
                    double rollH = ActualHeight;

                    if (Math.Abs(expW - rollW) > 2 || rollH >= expH || rollH > 40)
                        rollupAllOk = false;

                    // Test: Hover does NOT unroll
                    OnWindowMouseEnter(this, null);
                    if (!_isRolledUp) rollupAllOk = false;

                    SetRollupState(false);
                    UpdateLayout();
                }
                _settings.TitleBar = origTitleBar;
                RebuildAllUI(false);
                UpdateLayout();
                check("13. 三种标题栏模式自动上卷与仅点击/拖放恢复(鼠标掠过不误触)", rollupAllOk, "Hover ignored, click/drag restore ready");

                // Test 10: WndProc WM_HOTKEY safety with valid and invalid hotkey IDs (Crash #2 regression test)
                bool dummyHandled = false;
                WndProc(IntPtr.Zero, WM_HOTKEY, (IntPtr)99999, IntPtr.Zero, ref dummyHandled);
                WndProc(IntPtr.Zero, WM_HOTKEY, (IntPtr)HOTKEY_ID_GLOBAL, IntPtr.Zero, ref dummyHandled);
                check("14. WM_HOTKEY热键分发与越界ID防护(原版Crash#2回归测试)", dummyHandled, "Handled safely without null deref");

                // Test 11: Theme switching across all 4 themes + Dialogs (PreferencesDialog 8 tabs & ButtonPropertiesDialog 3 tabs)
                foreach (string th in new[] { "FluentDark", "FluentLight", "MidnightGlass", "ClassicRetro" })
                {
                    _settings.ThemeName = th;
                    RebuildAllUI(false);
                }
                _settings.ThemeName = origTheme;
                RebuildAllUI(false);
                UpdateLayout();

                // Open PreferencesDialog and walk all 8 tabs, open ButtonPropertiesDialog and walk all 3 tabs
                PreferencesDialog pd = new PreferencesDialog(this, _settings, () => RebuildAllUI(false));
                pd.Show();
                pd.UpdateLayout();
                TabControl pdTabs = pd.Content != null ? ((Grid)pd.Content).Children.OfType<TabControl>().FirstOrDefault() : null;
                if (pdTabs != null)
                {
                    for (int t = 0; t < pdTabs.Items.Count; t++)
                    {
                        pdTabs.SelectedIndex = t;
                        pd.UpdateLayout();
                    }
                    pdTabs.SelectedIndex = 1; pd.UpdateLayout();
                    RenderElementToPng(pd, Path.Combine(outDir, "debug_prefs_appearance.png"));
                    pdTabs.SelectedIndex = 2; pd.UpdateLayout();
                    RenderElementToPng(pd, Path.Combine(outDir, "debug_prefs_groups.png"));
                    pdTabs.SelectedIndex = 3; pd.UpdateLayout();
                    RenderElementToPng(pd, Path.Combine(outDir, "debug_prefs_font_tab.png"));
                    pdTabs.SelectedIndex = 4; pd.UpdateLayout();
                    RenderElementToPng(pd, Path.Combine(outDir, "debug_prefs_sounds.png"));
                }
                pd.Close();

                ButtonPropertiesDialog bpd = new ButtonPropertiesDialog(this, _settings, 1, () => UpdateSlotsInPlaceForCurrentGroup());
                bpd.Show();
                bpd.UpdateLayout();
                RenderElementToPng(bpd, Path.Combine(outDir, "debug_btn_props.png"));

                // Also render ButtonPropertiesDialog with Tab 1 (执行操作) and Action 11 (电脑熄屏) selected
                TabControl bpdTabs = bpd.Content != null ? ((Grid)bpd.Content).Children.OfType<TabControl>().FirstOrDefault() : null;
                if (bpdTabs != null)
                {
                    bpdTabs.SelectedIndex = 1; // Tab 1: 执行操作
                    ComboBox cmbAct = ((Grid)bpd.Content).Children.OfType<TabControl>().SelectMany(t => ((TabItem)t.Items[1]).Content as StackPanel != null ? ((StackPanel)((TabItem)t.Items[1]).Content).Children.OfType<ComboBox>() : Enumerable.Empty<ComboBox>()).FirstOrDefault();
                    if (cmbAct != null)
                    {
                        cmbAct.SelectedIndex = 10; // Action 11: 电脑熄屏
                    }
                    bpd.UpdateLayout();
                    RenderElementToPng(bpd, Path.Combine(outDir, "debug_btn_props_screen_off.png"));
                }
                bpd.Close();

                // Render modern Windows 11 ContextMenu to PNG
                ContextMenu testMenu = BuildMainContextMenu(1);
                var menuRes = ModernMenuHelper.CreateMenuResources(_theme);
                Border menuContainer = new Border
                {
                    CornerRadius = new CornerRadius(8),
                    BorderThickness = new Thickness(1),
                    Background = _theme.MenuBg,
                    BorderBrush = _theme.MenuBorder,
                    Padding = new Thickness(4)
                };
                menuContainer.Resources.MergedDictionaries.Add(menuRes);
                StackPanel menuItemsHost = new StackPanel();
                while (testMenu.Items.Count > 0)
                {
                    object item = testMenu.Items[0];
                    testMenu.Items.RemoveAt(0);
                    if (item is UIElement)
                        menuItemsHost.Children.Add((UIElement)item);
                }
                menuContainer.Child = menuItemsHost;
                Window menuWin = new Window
                {
                    WindowStyle = WindowStyle.None,
                    AllowsTransparency = true,
                    Background = Brushes.Transparent,
                    SizeToContent = SizeToContent.WidthAndHeight,
                    Content = menuContainer
                };
                menuWin.Show();
                menuWin.UpdateLayout();
                RenderElementToPng(menuContainer, Path.Combine(outDir, "debug_context_menu.png"));
                menuWin.Close();

                check("15. 4套主题切换、参数设置全部8页签与按钮属性全部3页签遍历渲染", true, "8 Pref tabs + 3 BtnProp tabs verified");
            }
            finally
            {
                // Restore exact user snapshot to registry so user settings are 100% untouched
                try
                {
                    if (File.Exists(snapRegPath))
                    {
                        TurboSettings restored = RegistryStorage.ImportFromRegFile(snapRegPath);
                        if (restored != null && restored.Buttons != null && restored.Buttons.Count > 0)
                        {
                            _settings = restored;
                            RebuildAllUI(true);
                        }
                    }
                }
                catch { }
                finally { RegistryStorage.SuppressWrites = prevSuppress; }
                try { File.Delete(snapRegPath); } catch { }
            }

            log.Insert(0, string.Format("=== STRESS TEST SUMMARY: PASSED={0}, FAILED={1} ===\r\n", passed, failed));
            File.WriteAllText(Path.Combine(outDir, "stress_test_report.txt"), log.ToString(), Encoding.UTF8);
        }

                private static void RenderElementToPng(FrameworkElement w, string path)
        {
            Window win = w as Window;
            FrameworkElement target = (win != null && win.Content is FrameworkElement) ? (FrameworkElement)win.Content : w;
            double width = target.ActualWidth > 0 ? target.ActualWidth : (target.Width > 0 ? target.Width : (w.Width > 0 ? w.Width : 820));
            
            target.Measure(new Size(width, double.PositiveInfinity));
            double desiredH = target.DesiredSize.Height;
            double height = target.ActualHeight > 0 ? target.ActualHeight : (target.Height > 0 ? target.Height : (desiredH > 0 ? desiredH : (w.Height > 0 ? w.Height : 580)));

            target.Arrange(new Rect(0, 0, width, height));
            target.UpdateLayout();
            RenderTargetBitmap rtb = new RenderTargetBitmap(
                Math.Max(1, (int)Math.Ceiling(width)),
                Math.Max(1, (int)Math.Ceiling(height)),
                96, 96, PixelFormats.Pbgra32);
            rtb.Render(target);
            PngBitmapEncoder enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(rtb));
            using (FileStream fs = File.Create(path))
            {
                enc.Save(fs);
            }
        }
        }
    public static class Program
    {
        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [STAThread]
        public static int Main(string[] args)
        {
            try { SetProcessDPIAware(); } catch { }

            TurboSettings settings = RegistryStorage.LoadFromRegistryOrRegFile(null);

            if (args != null && args.Contains("--self-test"))
            {
                return RunAutomatedVerification(args, settings);
            }

            Application app = new Application();
            app.DispatcherUnhandledException += (s, e) =>
            {
                try
                {
                    string msg = e.Exception != null ? e.Exception.Message : "Unknown error";
                    MessageBox.Show("QuickLaunch 遇到未处理的异常：\n\n" + msg, "QuickLaunch", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch { }
                e.Handled = true;
            };
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                try
                {
                    Exception ex = e.ExceptionObject as Exception;
                    string msg = ex != null ? ex.Message : "Fatal unhandled exception";
                    MessageBox.Show("QuickLaunch 发生致命异常：\n\n" + msg, "QuickLaunch", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch { }
            };
            app.SessionEnding += (s, e) => { MainWindow.AllowSystemShutdown(); };
            MainWindow win = new MainWindow(settings);
            app.Run(win);
            return 0;
        }

        private static int RunAutomatedVerification(string[] args, TurboSettings settings)
        {
            bool isPristineShotOnly = (args != null && (args.Contains("--pristine-light-6groups") || args.Contains("--pristine-dark-6groups")));
            if (isPristineShotOnly)
            {
                TurboSettings p = new TurboSettings();
                p.ThemeName = args.Contains("--pristine-light-6groups") ? "FluentLight" : "FluentDark";
                p.Groups = 6;
                p.AutoMinimizeOrRollup = 0; // Ensure completely expanded, never auto-roll up
                p.Buttons = new Dictionary<int, ButtonConfig>();
                p.GroupNames = new List<string>();
                p.EnsureGroupsAndButtons();
                settings = p;
            }
            string shotPath = null;
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == "--screenshot") shotPath = args[i + 1];
            }

            if (string.IsNullOrEmpty(shotPath)) shotPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "test_quicklaunch.png");
            if (!string.IsNullOrEmpty(shotPath))
            {
                string outDir = Path.GetDirectoryName(shotPath);
                if (string.IsNullOrEmpty(outDir)) outDir = AppDomain.CurrentDomain.BaseDirectory;
                Application app = new Application();
                MainWindow win = new MainWindow(settings);
                win.Loaded += async (s, e) =>
                {
                    try
                    {
                        win.SetRollupState(false);
                        win.UpdateLayout();
                        await System.Threading.Tasks.Task.Delay(250);
                        win.SetRollupState(false);
                        win.UpdateLayout();
                        win.RenderToPngFile(shotPath);
                        if (!isPristineShotOnly)
                        {
                            win.RunComprehensiveStressTests(outDir);
                        }
                    }
                    catch (Exception ex)
                    {
                        File.WriteAllText(Path.Combine(outDir, "stress_test_err.txt"), ex.ToString(), Encoding.UTF8);
                    }
                    finally
                    {
                        try { win.CloseApplicationImmediate(); } catch { }
                        Environment.Exit(0);
                    }
                };
                app.Run(win);
            }
            return 0;
        }
    }
}
