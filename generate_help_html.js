
const fs = require('fs');
const path = require('path');

// 7 Chapters data across 10 languages
const docData = {
  "zh-CN": {
    "meta": {
      "langName": "🇨🇳 简体中文 (Simplified Chinese)",
      "pageTitle": "QuickLaunch Win11 - 用户帮助文档与使用指南",
      "brand": "QuickLaunch Win11",
      "badge": "v2.0 官方文档",
      "subtitle": "专为 Windows 11 设计的现代化桌面超级工具栏与极速启动器",
      "searchPlaceholder": "搜索功能、热键、系统操作 (例如: 熄屏, 缩放, 备份)...",
      "navTitle": "快速导航",
      "themeToggle": "切换深浅模式",
      "footer": "© 2026 QuickLaunch Win11 项目组. 兼容经典版本配置与备份. 原生 64 位高性能构建."
    },
    "nav": [
      {
        "id": "intro",
        "icon": "🚀",
        "title": "1. 快速入门与概述"
      },
      {
        "id": "gestures",
        "icon": "🖱️",
        "title": "2. 鼠标手势与日常交互"
      },
      {
        "id": "inhibit",
        "icon": "🛡️",
        "title": "3. 按钮隐藏与安全保护"
      },
      {
        "id": "prefs",
        "icon": "⚙️",
        "title": "4. 参数设置 (8大Tab解析)"
      },
      {
        "id": "i18n",
        "icon": "🌐",
        "title": "5. 多语言与纯英文备份规范"
      },
      {
        "id": "actions",
        "icon": "⚡",
        "title": "6. 11大系统级快捷操作"
      },
      {
        "id": "faq",
        "icon": "❓",
        "title": "7. 常用热键与常见问题"
      }
    ],
    "sections": {
      "intro": {
        "title": "1. 快速入门与概述",
        "subtitle": "Windows 11 原生现代化桌面启动器与系统超级工具栏",
        "desc": "QuickLaunch Win11 是一款专为 Windows 11 深度打造的高性能桌面启动器与工具栏，完全复刻经典工具栏的核心功能，同时全面引入 64 位原生多线程架构、Mica 云母亚克力视觉与 10 国语言国际化体系。",
        "cards": [
          {
            "icon": "⚡",
            "title": "原生 64 位高性能",
            "desc": "基于 .NET Framework 原生 x64 构建，内置内存智能精简机制，工作集自动优化至 15MB 以内，长久运行轻巧流畅。"
          },
          {
            "icon": "🎨",
            "title": "Mica 与亚克力特效",
            "desc": "深度适配 Windows 11 设计语言，提供 Fluent Dark、Fluent Light、Midnight Glass 及 Classic Retro 四套主题风格。"
          },
          {
            "icon": "📂",
            "title": "拖拽即配零门槛",
            "desc": "从桌面、资源管理器或浏览器直接将任意程序、文件、文件夹或 URL 快捷方式拖拽至按钮槽位即可瞬间完成添加。"
          },
          {
            "icon": "🚀",
            "title": "多群组极速切换",
            "desc": "支持最多 25 个独立群组，群组标签支持上、下、左、右四向自由布局，毫秒级无感知切换。"
          }
        ]
      },
      "gestures": {
        "title": "2. 鼠标手势与日常交互逻辑",
        "subtitle": "精心设计的效率手势，令桌面管理行云流水",
        "items": [
          {
            "badge": "双击",
            "title": "双击标题栏折叠/展开",
            "desc": "双击主窗口顶部标题栏，可在完整窗口与极简上卷条之间极速切换。"
          },
          {
            "badge": "防误触",
            "title": "自动上卷防误触机制",
            "desc": "窗口自动上卷后，鼠标掠过不会误触发展开；唯有在明确点击上卷条或拖拽文件至上卷条时，窗口才会平滑恢复展开。"
          },
          {
            "badge": "滚轮",
            "title": "Ctrl + 滚轮无级缩放",
            "desc": "按住 Ctrl 键并在主界面任意位置滚动鼠标滚轮，可在 50% 至 200% 之间实时无级缩放整个软件界面，高分屏适配极佳。"
          },
          {
            "badge": "吸附",
            "title": "屏幕边缘智能磁吸",
            "desc": "拖动主界面靠近屏幕上、下、左、右边缘时，窗口将自动吸附对齐，支持贴边自动隐藏。"
          },
          {
            "badge": "排布",
            "title": "复制、互换与插入排列",
            "desc": "右键按钮可进行复制、交换或排列操作；点击操作横幅引导下的目标位置即可完成，按 Esc 键随时安全退出。"
          }
        ]
      },
      "inhibit": {
        "title": "3. 控制按钮隐藏规则与安全保护机制",
        "subtitle": "防止意外关闭或误触退出，打造坚如磐石的常驻工作台",
        "items": [
          {
            "badge": "隐藏",
            "title": "隐藏最小化按钮",
            "desc": "在【参数设置】中开启“禁用最小化按钮”后，主窗口右上角的最小化按钮将被彻底隐藏，标题栏布局紧凑美观。"
          },
          {
            "badge": "保护",
            "title": "隐藏关闭按钮",
            "desc": "开启“禁用关闭按钮”后，右上角的关闭按钮将自动隐藏，彻底杜绝在日常多任务操作中误点关闭导致托盘退出的意外。"
          },
          {
            "badge": "密码",
            "title": "参数设置密码保护",
            "desc": "可在【保护】标签页中设置独立管理密码。开启后，打开参数设置、修改按钮属性或退出程序均需输入正确密码校验。"
          },
          {
            "badge": "标题栏",
            "title": "三种标题栏呈现模式",
            "desc": "支持“正常标题栏”、“迷你标题栏”与“完全隐藏标题栏（极简模式）”三种呈现方式。可通过主菜单“切换标题栏显示”在正常与隐藏之间一键切换；迷你标题栏可在导入的配置文件或注册表中设置。"
          }
        ]
      },
      "prefs": {
        "title": "4. 参数设置 (Preferences) 8 大标签页全解析",
        "subtitle": "八大专属设置面板，支持全部配置的个性化调优",
        "tabs": [
          {
            "name": "常规 (General)",
            "desc": "开机自动启动、托盘图标显示、防止重复启动同一程序、上卷条贴边自动折叠时延等基础运行策略。"
          },
          {
            "name": "外观 (Appearance)",
            "desc": "Fluent Dark、Fluent Light、Midnight Glass 与 Classic Retro 四套主题切换，亚克力半透明特效与圆角边框调优。"
          },
          {
            "name": "按钮与群组 (Buttons & Groups)",
            "desc": "支持自定义网格行列（最高 15 行 × 25 列）、扩容按钮槽位，配置群组数量与四向标签位置。"
          },
          {
            "name": "字体 (Fonts)",
            "desc": "按钮表面标题、状态栏提示与群组标签各自独立的字体、字号与粗体/斜体/下划线自定义。"
          },
          {
            "name": "声音 (Sounds)",
            "desc": "内置 6 大交互音频模块（点击、连接、断开、切换群组、拖放、常规按钮），支持原生托管与多媒体音频引擎双轨播放，可单独开关或自定义音频文件。"
          },
          {
            "name": "文件夹 (Folders)",
            "desc": "默认工作路径、图标缓存目录与临时文件维护管理。"
          },
          {
            "name": "网络 (Network)",
            "desc": "网络连接状态挂起与网络目标延时容错探测策略。"
          },
          {
            "name": "保护 (Protection)",
            "desc": "设置管理密码；开启“更改配置保护”后修改设置或按钮属性需输入密码，开启“关闭保护”后退出程序需输入密码；可保留配置菜单与拖放支持。"
          }
        ]
      },
      "i18n": {
        "title": "5. 多语言切换与备份导出国际化规则",
        "subtitle": "多语言国际化体系与跨平台无乱码备份规范",
        "desc": "QuickLaunch Win11 内置强大的 Loc 动态本地化引擎，涵盖所有界面元素、各级右键菜单、二级子菜单、按钮属性与帮助文档。",
        "rules": [
          {
            "title": "10 国语言无缝切换",
            "desc": "完整支持：简体中文 (zh-CN)、繁体中文 (zh-TW)、英语 (en)、日语 (ja)、韩语 (ko)、西班牙语 (es)、法语 (fr)、俄语 (ru)、葡萄牙语 (pt)、德语 (de)。"
          },
          {
            "title": "系统自动匹配策略 (Auto)",
            "desc": "默认选择“自动 (Auto)”模式时，软件将实时感知 Windows 操作系统的区域与语言首选项，自动匹配呈现最佳本地化界面。"
          },
          {
            "title": "纯英文备份导出规范",
            "desc": "配置备份导出文件名采用纯英文规范生成：形如 QuickLaunch_Backup_20261220_120000.reg，彻底消除跨语言或非 Unicode 操作系统下的编码乱码风险。"
          },
          {
            "title": "合规筛选器与安全容错",
            "desc": "导入/导出采用严格成对的文件筛选器标准，拦截无效文件格式并提供多语言友好弹窗提示，杜绝任何程序崩溃。"
          }
        ]
      },
      "actions": {
        "title": "6. 11 大系统级快捷操作",
        "subtitle": "一键触发常用 Windows 运维与电源管理操作",
        "table": [
          {
            "id": "1",
            "name": "打开控制面板",
            "en": "Open Control Panel",
            "desc": "快速唤出 Windows 经典控制面板"
          },
          {
            "id": "2",
            "name": "打开任务管理器",
            "en": "Open Task Manager",
            "desc": "直接启动系统任务管理器"
          },
          {
            "id": "3",
            "name": "运行对话框",
            "en": "Run Dialog",
            "desc": "唤出 Windows 原生 Win+R 运行窗口"
          },
          {
            "id": "4",
            "name": "屏幕保护程序",
            "en": "Screen Saver",
            "desc": "立即激活当前配置的屏幕保护程序"
          },
          {
            "id": "5",
            "name": "锁定计算机",
            "en": "Lock Workstation",
            "desc": "立即锁定桌面屏幕 (Win+L)"
          },
          {
            "id": "6",
            "name": "注销当前用户",
            "en": "Log Off",
            "desc": "注销当前登录的 Windows 用户会话"
          },
          {
            "id": "7",
            "name": "关闭计算机",
            "en": "Shut Down",
            "desc": "执行系统关机流程"
          },
          {
            "id": "8",
            "name": "重新启动计算机",
            "en": "Restart",
            "desc": "执行系统重启操作"
          },
          {
            "id": "9",
            "name": "睡眠 (待机)",
            "en": "Sleep",
            "desc": "使计算机进入低功耗睡眠挂起状态"
          },
          {
            "id": "10",
            "name": "休眠",
            "en": "Hibernate",
            "desc": "将内存数据写入磁盘并完全切断电源休眠"
          },
          {
            "id": "11",
            "name": "电脑熄屏 (关闭显示器)",
            "en": "Turn Off Monitor",
            "desc": "通过系统广播立即关闭显示器电源节能，晃动鼠标即可点亮"
          }
        ]
      },
      "faq": {
        "title": "7. 常用热键与常见问题 (FAQ)",
        "subtitle": "高频热键清单与疑难问题解决方案",
        "hotkeys": [
          {
            "key": "F1",
            "desc": "在任何位置按下即可直接打开本多语言帮助文档"
          },
          {
            "key": "Ctrl + Tab",
            "desc": "按顺时针方向快速切换至下一个群组"
          },
          {
            "key": "Ctrl + Shift + Tab",
            "desc": "按逆时针方向快速切换至上一个群组"
          },
          {
            "key": "Ctrl + 滚轮",
            "desc": "在主界面任意位置平滑调整 UI 缩放比例 (50%~200%)"
          },
          {
            "key": "Esc",
            "desc": "退出复制、交换、排列操作，或关闭当前弹窗"
          },
          {
            "key": "Alt + 单击槽位",
            "desc": "快速打开选定槽位目标的属性对话框"
          }
        ],
        "faqs": [
          {
            "q": "Q: 软件如何实现开机自启动？",
            "a": "A: 在【参数设置】->【常规】中勾选“Windows 启动时自动运行”即可，系统将在 HKCUSoftwareMicrosoftWindowsCurrentVersionRun 中写入标准启动项。"
          },
          {
            "q": "Q: 为什么部分管理员权限程序拖拽后无法正常启动？",
            "a": "A: 如果目标程序以管理员权限安装或需要 UAC 提升，请在按钮属性中勾选“以管理员身份运行”，或右键 QuickLaunch.exe 属性设置为以管理员权限运行。"
          },
          {
            "q": "Q: 如何将老版本的配置导入新版？",
            "a": "A: QuickLaunch 启动时会自动读取并平滑迁移注册表老键 SoftwareTurboLaunch 中的全部历史槽位与群组，亦可通过【参数设置】->【常规】->【导入备份...】导入 .reg 备份文件。"
          }
        ]
      }
    }
  },
  "en": {
    "meta": {
      "langName": "🇺🇸 English (US)",
      "pageTitle": "QuickLaunch Win11 - User Guide & Documentation",
      "brand": "QuickLaunch Win11",
      "badge": "v2.0 Official Guide",
      "subtitle": "Modern Desktop Super Toolbar & High-Speed Launcher Built for Windows 11",
      "searchPlaceholder": "Search features, hotkeys, system actions (e.g. screen off, scaling, backup)...",
      "navTitle": "Navigation",
      "themeToggle": "Toggle Theme",
      "footer": "© 2026 QuickLaunch Win11 Team. Seamless backwards compatibility. Native 64-bit high performance build."
    },
    "nav": [
      {
        "id": "intro",
        "icon": "🚀",
        "title": "1. Getting Started & Overview"
      },
      {
        "id": "gestures",
        "icon": "🖱️",
        "title": "2. Mouse Gestures & Interactions"
      },
      {
        "id": "inhibit",
        "icon": "🛡️",
        "title": "3. Button Inhibit & Safety"
      },
      {
        "id": "prefs",
        "icon": "⚙️",
        "title": "4. Preferences Guide (8 Tabs)"
      },
      {
        "id": "i18n",
        "icon": "🌐",
        "title": "5. Multi-Language & Pure English Backup"
      },
      {
        "id": "actions",
        "icon": "⚡",
        "title": "6. 11 Built-in System Actions"
      },
      {
        "id": "faq",
        "icon": "❓",
        "title": "7. Hotkeys & Frequently Asked Questions"
      }
    ],
    "sections": {
      "intro": {
        "title": "1. Getting Started & Overview",
        "subtitle": "Native Modern Desktop Launcher & System Toolbar for Windows 11",
        "desc": "QuickLaunch Win11 is a modern desktop toolbar & launcher designed for Windows 11, fully preserving legacy configurations while bringing 64-bit native multi-threaded performance, Mica/Acrylic visual aesthetics, and full 10-language internationalization.",
        "cards": [
          {
            "icon": "⚡",
            "title": "Native 64-Bit Performance",
            "desc": "Engineered with native x64 .NET runtime and automatic working set trimming, keeping memory footprint comfortably under 15MB."
          },
          {
            "icon": "🎨",
            "title": "Mica & Acrylic Effects",
            "desc": "Deeply tailored for Windows 11, featuring Fluent Dark, Fluent Light, Midnight Glass, and Classic Retro visual themes."
          },
          {
            "icon": "📂",
            "title": "Drag & Drop Simplicity",
            "desc": "Drop any application, document, folder, or internet shortcut directly onto a button slot to configure it immediately."
          },
          {
            "icon": "🚀",
            "title": "Instant Group Switching",
            "desc": "Supports up to 25 customizable groups with 4-direction tab layouts (Top, Bottom, Left, Right) and zero-latency switching."
          }
        ]
      },
      "gestures": {
        "title": "2. Mouse Gestures & Daily Interaction Logic",
        "subtitle": "Carefully designed efficiency gestures for effortless desktop management",
        "items": [
          {
            "badge": "Double Click",
            "title": "Double-click Title Bar to Roll Up/Down",
            "desc": "Double-click the top title bar to toggle instantly between full view and a compact collapsed rollup bar."
          },
          {
            "badge": "No Misfire",
            "title": "Anti-Misfire Rollup Recovery",
            "desc": "While rolled up, fast cursor movement will never accidentally unfold the window; it smoothly restores only upon an intentional click or when dragging a file over it."
          },
          {
            "badge": "Wheel",
            "title": "Ctrl + Wheel Smooth Scaling",
            "desc": "Hold Ctrl and scroll the mouse wheel anywhere over the main interface to seamlessly scale between 50% and 200%."
          },
          {
            "badge": "Snapping",
            "title": "Magnetic Edge Snapping",
            "desc": "Dragging the window near any desktop edge (Top, Bottom, Left, Right) automatically snaps it into alignment with auto-hide support."
          },
          {
            "badge": "Arranging",
            "title": "Copy, Swap & Insert Placement",
            "desc": "Right-click any slot to Copy, Swap, or Arrange buttons; follow the guide banner and click the target slot, or press Esc to cancel."
          }
        ]
      },
      "inhibit": {
        "title": "3. Control Button Inhibit & Security Rules",
        "subtitle": "Prevent accidental closing or misclicks, creating an unshakeable desktop companion",
        "items": [
          {
            "badge": "Inhibit",
            "title": "Inhibit Minimize Button",
            "desc": "When 'Inhibit Minimize Button' is enabled in Preferences, the top-right minimize button is completely hidden for a clean layout."
          },
          {
            "badge": "Safety",
            "title": "Inhibit Close Button",
            "desc": "Enabling 'Inhibit Close Button' hides the close button, preventing accidental exits or tray dismissals during busy multi-tasking."
          },
          {
            "badge": "Password",
            "title": "Password Protection",
            "desc": "Set an administrative password in the Protection tab. When active, viewing preferences, modifying slots, or closing the app requires password verification."
          },
          {
            "badge": "Title Bar",
            "title": "Three title bar modes",
            "desc": "Supports \"Normal\", \"Mini\" and \"Hidden\" (minimal mode) title bars. Use the main menu \"Toggle Title Bar\" to switch between normal and hidden; the mini title bar can be set via an imported configuration file or the registry."
          }
        ]
      },
      "prefs": {
        "title": "4. Preferences Guide (8 Dedicated Tabs)",
        "subtitle": "Eight comprehensive preference tabs for thorough customization",
        "tabs": [
          {
            "name": "General",
            "desc": "Auto-start with Windows, tray icon display, duplicate-launch prevention for target programs, and rollup edge auto-collapse delays."
          },
          {
            "name": "Appearance",
            "desc": "Fluent Dark, Fluent Light, Midnight Glass, and Classic Retro themes, with acrylic blur and rounded corners."
          },
          {
            "name": "Buttons & Groups",
            "desc": "Customize grid rows and columns (up to 15 rows × 25 cols), expand slots, and set tab position across all 4 borders."
          },
          {
            "name": "Fonts",
            "desc": "Individual font family, size, and bold/italic/underline styling for button captions, tooltips, and group tabs."
          },
          {
            "name": "Sounds",
            "desc": "6 built-in audio event modules (Click, Connect, Disconnect, Switch Group, Drop, Button) powered by dual managed/native winmm engines."
          },
          {
            "name": "Folders",
            "desc": "Configure default working directories, custom icon cache paths, and temporary scratch locations."
          },
          {
            "name": "Network",
            "desc": "Network connection state polling, auto-hangup rules, and network path timeout tolerance."
          },
          {
            "name": "Protection",
            "desc": "Set an admin password; with \"Protect changes\" enabled, changing settings or button properties requires the password, and with \"Protect closing\" enabled, exiting requires it. Config menus and drag-and-drop can be kept available."
          }
        ]
      },
      "i18n": {
        "title": "5. Multi-Language & Pure English Backup Rules",
        "subtitle": "Global internationalization and cross-system compatibility standards",
        "desc": "QuickLaunch Win11 features a powerful dynamic Loc i18n engine across all dialogs, menus, submenus, button properties, and documentation.",
        "rules": [
          {
            "title": "10 Full Languages Supported",
            "desc": "English (en), Simplified Chinese (zh-CN), Traditional Chinese (zh-TW), Japanese (ja), Korean (ko), Spanish (es), French (fr), Russian (ru), Portuguese (pt), German (de)."
          },
          {
            "title": "Auto OS Language Detection",
            "desc": "When set to 'Auto', the application inspects the current Windows user culture and instantly applies the most accurate matching locale."
          },
          {
            "title": "Pure English Backup Naming",
            "desc": "Exported backup files follow a strict pure English naming convention: QuickLaunch_Backup_yyyyMMdd_HHmmss.reg, completely eliminating cross-locale encoding issues."
          },
          {
            "title": "Safe Filter Validation",
            "desc": "Import and Export dialogs employ strictly paired OpenFileDialog filters with built-in error interception and localized error dialogs."
          }
        ]
      },
      "actions": {
        "title": "6. 11 Built-in System Actions",
        "subtitle": "One-click shortcuts for essential Windows management and power operations",
        "table": [
          {
            "id": "1",
            "name": "Open Control Panel",
            "en": "Open Control Panel",
            "desc": "Launch the classic Windows Control Panel"
          },
          {
            "id": "2",
            "name": "Open Task Manager",
            "en": "Open Task Manager",
            "desc": "Open Windows Task Manager directly"
          },
          {
            "id": "3",
            "name": "Run Dialog",
            "en": "Run Dialog",
            "desc": "Bring up the native Windows Win+R Run dialog"
          },
          {
            "id": "4",
            "name": "Screen Saver",
            "en": "Screen Saver",
            "desc": "Instantly trigger the active Windows screensaver"
          },
          {
            "id": "5",
            "name": "Lock Workstation",
            "en": "Lock Workstation",
            "desc": "Lock desktop workstation immediately (Win+L)"
          },
          {
            "id": "6",
            "name": "Log Off",
            "en": "Log Off",
            "desc": "Sign out of the current Windows user session"
          },
          {
            "id": "7",
            "name": "Shut Down",
            "en": "Shut Down",
            "desc": "Initiate system shutdown sequence"
          },
          {
            "id": "8",
            "name": "Restart",
            "en": "Restart",
            "desc": "Perform clean system restart"
          },
          {
            "id": "9",
            "name": "Sleep",
            "en": "Sleep",
            "desc": "Place the PC into low-power sleep state"
          },
          {
            "id": "10",
            "name": "Hibernate",
            "en": "Hibernate",
            "desc": "Save memory contents to disk and power off"
          },
          {
            "id": "11",
            "name": "Turn Off Monitor",
            "en": "Turn Off Monitor",
            "desc": "Instantly turn off monitor displays via system broadcast; move mouse to wake"
          }
        ]
      },
      "faq": {
        "title": "7. Hotkeys & Frequently Asked Questions (FAQ)",
        "subtitle": "Everyday shortcuts and troubleshooting tips",
        "hotkeys": [
          {
            "key": "F1",
            "desc": "Press F1 anywhere to open this multi-language documentation"
          },
          {
            "key": "Ctrl + Tab",
            "desc": "Quickly advance clockwise to the next group"
          },
          {
            "key": "Ctrl + Shift + Tab",
            "desc": "Quickly cycle counter-clockwise to the previous group"
          },
          {
            "key": "Ctrl + Wheel",
            "desc": "Smoothly adjust UI scaling between 50% and 200%"
          },
          {
            "key": "Esc",
            "desc": "Cancel Copy, Swap, or Arrange operations, or close active dialogs"
          },
          {
            "key": "Alt + Click",
            "desc": "Quickly open Button Properties for the selected slot"
          }
        ],
        "faqs": [
          {
            "q": "Q: How do I enable auto-start on Windows boot?",
            "a": "A: Check 'Run on Windows startup' under Preferences -> General. It registers an entry in HKCUSoftwareMicrosoftWindowsCurrentVersionRun."
          },
          {
            "q": "Q: Why do some elevated programs fail to start after drag & drop?",
            "a": "A: If a program requires administrator privileges, enable 'Run as Administrator' in Button Properties, or configure QuickLaunch.exe to run as admin."
          },
          {
            "q": "Q: How do I import old configurations into this version?",
            "a": "A: QuickLaunch automatically migrates legacy settings from SoftwareTurboLaunch. You can also manually import backup files via Preferences -> General -> Restore Backup."
          }
        ]
      }
    }
  },
  "zh-TW": {
    "meta": {
      "langName": "🇭🇰 繁體中文 (Traditional Chinese)",
      "pageTitle": "QuickLaunch Win11 - 使用者說明文件與操作指南",
      "brand": "QuickLaunch Win11",
      "badge": "v2.0 官方文件",
      "subtitle": "專為 Windows 11 打造的現代化桌面超級工具列與極速啟動器",
      "searchPlaceholder": "搜尋功能、快速鍵、系統操作 (例如: 關閉螢幕, 縮放, 備份)...",
      "navTitle": "快速導航",
      "themeToggle": "切換深淺模式",
      "footer": "© 2026 QuickLaunch Win11 團隊. 完全相容經典版本設定與備份. 原生 64 位元高效能建構."
    },
    "nav": [
      {
        "id": "intro",
        "icon": "🚀",
        "title": "1. 快速入門與概述"
      },
      {
        "id": "gestures",
        "icon": "🖱️",
        "title": "2. 滑鼠手勢與日常互動"
      },
      {
        "id": "inhibit",
        "icon": "🛡️",
        "title": "3. 按鈕隱藏與安全保護"
      },
      {
        "id": "prefs",
        "icon": "⚙️",
        "title": "4. 偏好設定 (8大Tab解析)"
      },
      {
        "id": "i18n",
        "icon": "🌐",
        "title": "5. 多語言與純英文備份規範"
      },
      {
        "id": "actions",
        "icon": "⚡",
        "title": "6. 11大系統級捷徑操作"
      },
      {
        "id": "faq",
        "icon": "❓",
        "title": "7. 常用快速鍵與常見問題"
      }
    ],
    "sections": {
      "intro": {
        "title": "1. 快速入門與概述",
        "subtitle": "Windows 11 原生現代化桌面啟動器與系統超級工具列",
        "desc": "QuickLaunch Win11 是一款專為 Windows 11 深度打造的高效能桌面啟動器與工具列，完整復刻經典工具列的核心功能，同時全面導入 64 位元原生多執行緒架構、Mica 雲母壓克力視覺與 10 國語言國際化體系。",
        "cards": [
          {
            "icon": "⚡",
            "title": "原生 64 位元高效能",
            "desc": "基於 .NET Framework 原生 x64 建構，內建記憶體智慧精簡機制，工作集自動最佳化至 15MB 以內，長久執行輕巧流暢。"
          },
          {
            "icon": "🎨",
            "title": "Mica 與壓克力特效",
            "desc": "深度適配 Windows 11 設計語言，提供 Fluent Dark、Fluent Light、Midnight Glass 及 Classic Retro 四套主題風格。"
          },
          {
            "icon": "📂",
            "title": "拖曳即用零門檻",
            "desc": "從桌面、檔案總管或瀏覽器直接將任意程式、檔案、資料夾或網址捷徑拖曳至按鈕槽位即可瞬間完成設定。"
          },
          {
            "icon": "🚀",
            "title": "多群組極速切換",
            "desc": "支援最多 25 個獨立群組，群組標籤支援上、下、左、右四向自由佈局，毫秒級無感知切換。"
          }
        ]
      },
      "gestures": {
        "title": "2. 滑鼠手勢與日常互動邏輯",
        "subtitle": "精心設計的效率手勢，讓桌面管理行雲流水",
        "items": [
          {
            "badge": "按兩下",
            "title": "按兩下標題列上捲/展開",
            "desc": "按兩下主視窗頂部標題列，可在完整視窗與極簡上捲列之間極速切換。"
          },
          {
            "badge": "防誤觸",
            "title": "自動上捲防誤觸機制",
            "desc": "視窗自動上捲後，滑鼠掠過不會誤觸發展開；唯有在明確點擊上捲條或拖曳檔案至上捲條時，視窗才會平滑恢復展開。"
          },
          {
            "badge": "滾輪",
            "title": "Ctrl + 滾輪無級縮放",
            "desc": "按住 Ctrl 鍵並在主介面任意位置滾動滑鼠滾輪，可在 50% 至 200% 之間即時無級縮放整個軟體介面，高解析度螢幕適配極佳。"
          },
          {
            "badge": "吸附",
            "title": "螢幕邊緣智慧磁吸",
            "desc": "拖動主介面靠近螢幕上、下、左、右邊緣時，視窗將自動吸附對齊，支援貼邊自動隱藏。"
          },
          {
            "badge": "排布",
            "title": "複製、互換與插入排列",
            "desc": "右鍵按鈕可進行複製、交換或排列操作；點擊操作橫幅引導下的目標位置即可完成，按 Esc 鍵隨時安全退出。"
          }
        ]
      },
      "inhibit": {
        "title": "3. 控制按鈕隱藏規則與安全保護機制",
        "subtitle": "防止意外關閉或誤觸退出，打造堅如磐石的常駐工作台",
        "items": [
          {
            "badge": "隱藏",
            "title": "隱藏最小化按鈕",
            "desc": "在【偏好設定】中開啟「停用最小化按鈕」後，主視窗右上角的最小化按鈕將被徹底隱藏，標題列佈局緊湊美觀。"
          },
          {
            "badge": "保護",
            "title": "隱藏關閉按鈕",
            "desc": "開啟「停用關閉按鈕」後，右上角的關閉按鈕將自動隱藏，徹底杜絕在日常多工操作中誤點關閉導致常駐退出的意外。"
          },
          {
            "badge": "密碼",
            "title": "偏好設定密碼保護",
            "desc": "可在【保護】標籤頁中設定獨立管理密碼。開啟後，開啟偏好設定、修改按鈕屬性或退出程式均需輸入正確密碼校驗。"
          },
          {
            "badge": "標題列",
            "title": "三種標題欄呈現模式",
            "desc": "支援「正常標題欄」、「迷你標題欄」與「完全隱藏標題欄（極簡模式）」三種呈現方式。可透過主選單「切換標題欄顯示」在正常與隱藏之間一鍵切換；迷你標題欄可在匯入的設定檔或登錄檔中設定。"
          }
        ]
      },
      "prefs": {
        "title": "4. 偏好設定 (Preferences) 8 大標籤頁全解析",
        "subtitle": "八大專屬設定面板，支援全部設定的個人化調優",
        "tabs": [
          {
            "name": "一般 (General)",
            "desc": "開機自動啟動、系統匣圖示顯示、防止重複啟動同一程式、上捲條貼邊自動折疊時延等基礎執行策略。"
          },
          {
            "name": "外觀 (Appearance)",
            "desc": "Fluent Dark、Fluent Light、Midnight Glass 與 Classic Retro 四套主題切換，壓克力半透明特效與圓角邊框調優。"
          },
          {
            "name": "按鈕與群組 (Buttons & Groups)",
            "desc": "支援自訂網格行列（最高 15 列 × 25 欄）、擴充按鈕槽位，設定群組數量與四向標籤位置。"
          },
          {
            "name": "字型 (Fonts)",
            "desc": "按鈕表面標題、狀態列提示與群組標籤各自獨立的字型、字號與粗體/斜體/底線自訂。"
          },
          {
            "name": "聲音 (Sounds)",
            "desc": "內建 6 大互動音訊模組（點擊、連接、中斷連線、切換群組、拖曳、常規按鈕），支援原生受控與多媒體音訊引擎雙軌播放，可單獨開關或自訂音訊檔案。"
          },
          {
            "name": "資料夾 (Folders)",
            "desc": "預設工作路徑、圖示快取目錄與暫存檔案維護管理。"
          },
          {
            "name": "網路 (Network)",
            "desc": "網路連線狀態暫停與網路目標延遲容錯探測策略。"
          },
          {
            "name": "保護 (Protection)",
            "desc": "設定管理密碼；開啟「變更設定保護」後修改設定或按鈕屬性需輸入密碼，開啟「關閉保護」後結束程式需輸入密碼；可保留設定選單與拖放支援。"
          }
        ]
      },
      "i18n": {
        "title": "5. 多語言切換與備份匯出國際化規則",
        "subtitle": "多語言國際化體系與跨平台無亂碼備份規範",
        "desc": "QuickLaunch Win11 內建強大的 Loc 動態本地化引擎，涵蓋所有介面元素、各級滑鼠右鍵選單、次級子選單、按鈕屬性與說明文件。",
        "rules": [
          {
            "title": "10 國語言無縫切換",
            "desc": "完整支援：繁體中文 (zh-TW)、簡體中文 (zh-CN)、英語 (en)、日語 (ja)、韓語 (ko)、西班牙語 (es)、法語 (fr)、俄語 (ru)、葡萄牙語 (pt)、德語 (de)。"
          },
          {
            "title": "系統自動比對策略 (Auto)",
            "desc": "預設選擇「自動 (Auto)」模式時，軟體將即時感知 Windows 作業系統的地區與語言偏好，自動比對呈現最佳本地化介面。"
          },
          {
            "title": "純英文備份匯出規範",
            "desc": "設定備份匯出檔名採用純英文規範產生：形如 QuickLaunch_Backup_20261220_120000.reg，徹底消除跨語言或非 Unicode 作業系統下的編碼亂碼風險。"
          },
          {
            "title": "合規篩選器與安全容錯",
            "desc": "匯入/匯出採用嚴格成對的檔案篩選器標準，攔截無效檔案格式並提供多語言自訂彈跳視窗提示，杜絕任何程式崩潰。"
          }
        ]
      },
      "actions": {
        "title": "6. 11 大系統級捷徑操作",
        "subtitle": "一鍵觸發常用 Windows 運維與電源管理操作",
        "table": [
          {
            "id": "1",
            "name": "開啟控制台",
            "en": "Open Control Panel",
            "desc": "快速喚出 Windows 傳統控制台"
          },
          {
            "id": "2",
            "name": "開啟工作管理員",
            "en": "Open Task Manager",
            "desc": "直接啟動系統工作管理員"
          },
          {
            "id": "3",
            "name": "執行對話方塊",
            "en": "Run Dialog",
            "desc": "喚出 Windows 原生 Win+R 執行視窗"
          },
          {
            "id": "4",
            "name": "螢幕保護裝置",
            "en": "Screen Saver",
            "desc": "立即啟動目前設定的螢幕保護裝置"
          },
          {
            "id": "5",
            "name": "鎖定電腦",
            "en": "Lock Workstation",
            "desc": "立即鎖定桌面螢幕 (Win+L)"
          },
          {
            "id": "6",
            "name": "登出目前使用者",
            "en": "Log Off",
            "desc": "登出目前登入的 Windows 使用者工作階段"
          },
          {
            "id": "7",
            "name": "關閉電腦",
            "en": "Shut Down",
            "desc": "執行系統關機流程"
          },
          {
            "id": "8",
            "name": "重新啟動電腦",
            "en": "Restart",
            "desc": "執行系統重啟操作"
          },
          {
            "id": "9",
            "name": "睡眠 (待命)",
            "en": "Sleep",
            "desc": "使電腦進入低功耗睡眠掛起狀態"
          },
          {
            "id": "10",
            "name": "休眠",
            "en": "Hibernate",
            "desc": "將記憶體資料寫入磁碟並完全切斷電源休眠"
          },
          {
            "id": "11",
            "name": "電腦熄屏 (關閉螢幕)",
            "en": "Turn Off Monitor",
            "desc": "透過系統廣播立即關閉螢幕電源節能，晃動滑鼠即可點亮"
          }
        ]
      },
      "faq": {
        "title": "7. 常用快速鍵與常見問題 (FAQ)",
        "subtitle": "高頻快速鍵清單與疑難問題解決方案",
        "hotkeys": [
          {
            "key": "F1",
            "desc": "在任何位置按下即可直接開啟本多語言說明文件"
          },
          {
            "key": "Ctrl + Tab",
            "desc": "按順時針方向快速切換至下一個群組"
          },
          {
            "key": "Ctrl + Shift + Tab",
            "desc": "按逆時針方向快速切換至上一個群組"
          },
          {
            "key": "Ctrl + 滾輪",
            "desc": "在主介面任意位置平滑調整 UI 縮放比例 (50%~200%)"
          },
          {
            "key": "Esc",
            "desc": "退出複製、交換、排列操作，或關閉目前彈跳視窗"
          },
          {
            "key": "Alt + 單擊槽位",
            "desc": "快速開啟選定槽位目標的屬性對話方塊"
          }
        ],
        "faqs": [
          {
            "q": "Q: 軟體如何實現開機自動啟動？",
            "a": "A: 在【偏好設定】->【一般】中勾選「Windows 啟動時自動執行」即可，系統將在 HKCUSoftwareMicrosoftWindowsCurrentVersionRun 中寫入標準啟動項目。"
          },
          {
            "q": "Q: 為什麼部分系統管理員權限程式拖曳後無法正常啟動？",
            "a": "A: 如果目標程式以管理員權限安裝或需要 UAC 權限提升，請在按鈕屬性中勾選「以系統管理員身分執行」，或右鍵 QuickLaunch.exe 屬性設定為以管理員權限執行。"
          },
          {
            "q": "Q: 如何將老版本的設定匯入新版？",
            "a": "A: QuickLaunch 啟動時會自動讀取並平滑遷移登錄檔老鍵 SoftwareTurboLaunch 中的全部歷史槽位與群組，亦可透過【偏好設定】->【一般】->【匯入備份...】匯入 .reg 備份檔案。"
          }
        ]
      }
    }
  },
  "ja": {
    "meta": {
      "langName": "🇯🇵 日本語 (Japanese)",
      "pageTitle": "QuickLaunch Win11 - ユーザーヘルプ＆ドキュメント",
      "brand": "QuickLaunch Win11",
      "badge": "v2.0 公式ガイド",
      "subtitle": "Windows 11 向けモダンデスクトップツールバー＆高速ランチャー",
      "searchPlaceholder": "機能、ショートカット、操作を検索 (例: 画面オフ, スケーリング, バックアップ)...",
      "navTitle": "目次ナビゲーション",
      "themeToggle": "テーマ切り替え",
      "footer": "© 2026 QuickLaunch Win11 Team. 以前のバージョンと完全互換. ネイティブ 64 ビットビルド."
    },
    "nav": [
      {
        "id": "intro",
        "icon": "🚀",
        "title": "1. クイックスタートと概要"
      },
      {
        "id": "gestures",
        "icon": "🖱️",
        "title": "2. マウスジェスチャーと操作ロジック"
      },
      {
        "id": "inhibit",
        "icon": "🛡️",
        "title": "3. ボタン非表示と保護ルール"
      },
      {
        "id": "prefs",
        "icon": "⚙️",
        "title": "4. 環境設定ガイド (8つのタブ)"
      },
      {
        "id": "i18n",
        "icon": "🌐",
        "title": "5. 多言語＆純英語バックアップ仕様"
      },
      {
        "id": "actions",
        "icon": "⚡",
        "title": "6. 11種類のシステム操作"
      },
      {
        "id": "faq",
        "icon": "❓",
        "title": "7. ショートカットとよくある質問"
      }
    ],
    "sections": {
      "intro": {
        "title": "1. クイックスタートと概要",
        "subtitle": "Windows 11 のためのネイティブ＆モダンなデスクトップランチャー",
        "desc": "QuickLaunch Win11 は、Windows 11 専用にゼロから設計された高性能デスクトップツールバーです。従来の直感的な操作感と設定データを100%継承しながら、ネイティブ 64 ビットアーキテクチャ、Mica アクリルエフェクト、10カ国の多言語UIを搭載しています。",
        "cards": [
          {
            "icon": "⚡",
            "title": "ネイティブ 64 ビット",
            "desc": "x64 ネイティブ実行と自動ワーキングセット最適化により、常時 15MB 以下の極小メモリ占有率を実現。"
          },
          {
            "icon": "🎨",
            "title": "Mica＆アクリル効果",
            "desc": "Windows 11 デザインに調和する Fluent Dark、Fluent Light、Midnight Glass、Classic Retro の4テーマ。"
          },
          {
            "icon": "📂",
            "title": "簡単ドラッグ＆ドロップ",
            "desc": "エクスプローラーやデスクトップからファイル、フォルダ、アプリ、URLをスロットへ落とすだけで即座に登録。"
          },
          {
            "icon": "🚀",
            "title": "グループの瞬間切り替え",
            "desc": "最大 25 の独立グループをタブ（上下左右配置対応）で遅延なく超高速にスイッチ可能。"
          }
        ]
      },
      "gestures": {
        "title": "2. マウスジェスチャーと操作ロジック",
        "subtitle": "日常の操作をスムーズにする直感的な効率ジェスチャー",
        "items": [
          {
            "badge": "ダブルクリック",
            "title": "タイトルバーをダブルクリックで折りたたみ/展開",
            "desc": "上部のタイトルバーをダブルクリックするだけで、全画面展開とコンパクトなバー表示を切り替えられます。"
          },
          {
            "badge": "誤作動防止",
            "title": "折りたたみ時の誤展開防止",
            "desc": "折りたたみバー上をマウスが通過しても誤って展開しません。バーを直接クリックするか、ファイルをドロップした時のみスムーズに展開します。"
          },
          {
            "badge": "ホイール",
            "title": "Ctrl + ホイールで無段階スケーリング",
            "desc": "Ctrlキーを押しながらマウスホイールを回転させると、UI全体を 50% から 200% まで無段階に拡大縮小できます。"
          },
          {
            "badge": "吸着",
            "title": "画面端への自動マグネット吸着",
            "desc": "ウィンドウを画面の端（上下左右）に近づけると自動的に整列吸着し、自動隠蔽モードもサポートします。"
          },
          {
            "badge": "整理",
            "title": "複製・入れ替え・整列配置",
            "desc": "スロットを右クリックして複製や交換を選択し、ガイドバナーの指示に従って対象スロットをクリックするだけで直感的に配置変更できます。"
          }
        ]
      },
      "inhibit": {
        "title": "3. 制御ボタンの非表示と安全保護ルール",
        "subtitle": "誤操作による終了を防ぎ、確実な常駐環境を実現",
        "items": [
          {
            "badge": "非表示",
            "title": "最小化ボタンの非表示",
            "desc": "設定で「最小化ボタンを無効化」をオンにすると、右上の最小化ボタンが完全に非表示になりスッキリしたデザインになります。"
          },
          {
            "badge": "保護",
            "title": "閉じるボタンの非表示",
            "desc": "「閉じるボタンを無効化」を有効にすることで、マルチタスク中の誤クリックによるアプリ終了を未然に防止します。"
          },
          {
            "badge": "パスワード",
            "title": "環境設定のパスワード保護",
            "desc": "【保護】タブでパスワードを設定すると、設定の変更やボタン属性の編集、アプリの終了時にパスワード確認が要求されます。"
          },
          {
            "badge": "タイトルバー",
            "title": "3 種類のタイトルバー表示モード",
            "desc": "「通常」「ミニ」「非表示（ミニマルモード）」の 3 種類に対応。メインメニューの「タイトルバー表示切り替え」で通常と非表示をワンクリックで切り替えられます。ミニタイトルバーはインポートした設定ファイルまたはレジストリで設定できます。"
          }
        ]
      },
      "prefs": {
        "title": "4. 環境設定 (Preferences) 8 つのタブ全解説",
        "subtitle": "あらゆるニーズに応える充実のカスタマイズ機能",
        "tabs": [
          {
            "name": "全般 (General)",
            "desc": "Windows 起動時の自動起動、トレイアイコン表示、同一プログラムの重複起動防止、自動折りたたみ時間の設定。"
          },
          {
            "name": "外観 (Appearance)",
            "desc": "4つのデザインテーマ選択、アクリル透明度、ウィンドウの角丸エフェクトの調整。"
          },
          {
            "name": "ボタンとグループ (Buttons & Groups)",
            "desc": "最大 15行 × 25列のグリッド拡張、グループ数の増減、4方向のタブ位置設定。"
          },
          {
            "name": "フォント (Fonts)",
            "desc": "ボタンのテキスト、状態表示、グループタブそれぞれ個別のフォントファミリ、サイズ、装飾指定。"
          },
          {
            "name": "サウンド (Sounds)",
            "desc": "内蔵の 6 種類の操作サウンドエフェクト（クリック、接続、切断、グループ切り替え、ドロップ、ボタン音）の個別切り替え。"
          },
          {
            "name": "フォルダ (Folders)",
            "desc": "既定の作業フォルダ、アイコンキャッシュ、一時ファイルのパス設定。"
          },
          {
            "name": "ネットワーク (Network)",
            "desc": "ネットワーク接続の自動検出、切断時の待機時間ポリシー。"
          },
          {
            "name": "保護 (Protection)",
            "desc": "管理パスワードを設定します。「変更の保護」を有効にすると設定やボタンプロパティの変更に、「終了の保護」を有効にするとアプリ終了時にパスワードが必要になります。設定メニューとドラッグ＆ドロップは維持できます。"
          }
        ]
      },
      "i18n": {
        "title": "5. 多言語切り替えと純英語バックアップ仕様",
        "subtitle": "グローバルな多言語対応と文字化けのない安全なバックアップ",
        "desc": "QuickLaunch Win11 は強力な多言語エンジン Loc を内蔵しており、すべてのUI、右クリックメニュー、属性設定、ヘルプドキュメントが完全にローカライズされます。",
        "rules": [
          {
            "title": "10カ国語のシームレスな切り替え",
            "desc": "日本語 (ja)、英語 (en)、簡体字中国語 (zh-CN)、繁体字中国語 (zh-TW)、韓国語 (ko)、スペイン語 (es)、フランス語 (fr)、ロシア語 (ru)、ポルトガル語 (pt)、ドイツ語 (de) に対応。"
          },
          {
            "title": "OS 言語の自動検出 (Auto)",
            "desc": "「自動」を選択すると、Windows のシステム言語環境を自動判別し、最適な言語で表示します。"
          },
          {
            "title": "純英語バックアップファイル名",
            "desc": "設定のエクスポート時は QuickLaunch_Backup_yyyyMMdd_HHmmss.reg という英数字のみのファイル名を生成し、異なる言語環境間での文字化けを完全に防止します。"
          },
          {
            "title": "堅牢なフィルタとエラーハンドリング",
            "desc": "インポート/エクスポートダイアログは標準的なペアフィルタを採用し、不正なファイルや予期せぬ例外を安全に処理します。"
          }
        ]
      },
      "actions": {
        "title": "6. 11種類のシステムショートカット操作",
        "subtitle": "日常の Windows メンテナンスと電源管理をワンクリックで実行",
        "table": [
          {
            "id": "1",
            "name": "コントロール パネルを開く",
            "en": "Open Control Panel",
            "desc": "クラシックな Windows コントロール パネルを起動"
          },
          {
            "id": "2",
            "name": "タスク マネージャーを開く",
            "en": "Open Task Manager",
            "desc": "タスク マネージャーを直接起動"
          },
          {
            "id": "3",
            "name": "ファイル名を指定して実行",
            "en": "Run Dialog",
            "desc": "Win+R の「ファイル名を指定して実行」ダイアログを呼び出し"
          },
          {
            "id": "4",
            "name": "スクリーン セーバー",
            "en": "Screen Saver",
            "desc": "設定されているスクリーン セーバーを直ちに開始"
          },
          {
            "id": "5",
            "name": "コンピューターのロック",
            "en": "Lock Workstation",
            "desc": "画面を即座にロック (Win+L)"
          },
          {
            "id": "6",
            "name": "サインアウト",
            "en": "Log Off",
            "desc": "現在の Windows ユーザーセッションをサインアウト"
          },
          {
            "id": "7",
            "name": "シャットダウン",
            "en": "Shut Down",
            "desc": "PC のシャットダウンシーケンスを開始"
          },
          {
            "id": "8",
            "name": "再起動",
            "en": "Restart",
            "desc": "PC をクリーンに再起動"
          },
          {
            "id": "9",
            "name": "スリープ",
            "en": "Sleep",
            "desc": "低消費電力のスリープ状態に移行"
          },
          {
            "id": "10",
            "name": "休止状態",
            "en": "Hibernate",
            "desc": "メモリ内容をストレージに保存して完全に電源オフ"
          },
          {
            "id": "11",
            "name": "画面オフ (ディスプレイ消灯)",
            "en": "Turn Off Monitor",
            "desc": "システムブロードキャストで即座にモニターの電源をオフ（マウスを動かすと復帰）"
          }
        ]
      },
      "faq": {
        "title": "7. ショートカットキーとよくある質問 (FAQ)",
        "subtitle": "高効率ショートカット一覧とトラブルシューティング",
        "hotkeys": [
          {
            "key": "F1",
            "desc": "どこからでも本多言語ヘルプドキュメントを表示"
          },
          {
            "key": "Ctrl + Tab",
            "desc": "時計回りに次のグループへ瞬時に切り替え"
          },
          {
            "key": "Ctrl + Shift + Tab",
            "desc": "反時計回りに前のグループへ切り替え"
          },
          {
            "key": "Ctrl + ホイール",
            "desc": "メインUIのスケーリングを 50%〜200% で無段階調整"
          },
          {
            "key": "Esc",
            "desc": "複製・移動・整列モードを安全にキャンセル、またはダイアログを閉じる"
          },
          {
            "key": "Alt + シングルクリック",
            "desc": "選択したスロットのボタン属性ダイアログを素早く開く"
          }
        ],
        "faqs": [
          {
            "q": "Q: Windows 起動時に自動で立ち上げるには？",
            "a": "A: 【環境設定】->【全般】の「Windows 起動時に自動実行」にチェックを入れてください。"
          },
          {
            "q": "Q: 管理者権限が必要なアプリが起動しない場合は？",
            "a": "A: ボタン属性ダイアログで「管理者として実行」にチェックを入れるか、QuickLaunch.exe 自体を管理者として実行してください。"
          },
          {
            "q": "Q: 以前のバージョンの設定を引き継ぐには？",
            "a": "A: 起動時に旧レジストリ（SoftwareTurboLaunch）から自動移行されます。また、【環境設定】->【全般】->【バックアップの復元...】から .reg ファイルを取り込むことも可能です。"
          }
        ]
      }
    }
  },
  "ko": {
    "meta": {
      "langName": "🇰🇷 한국어 (Korean)",
      "pageTitle": "QuickLaunch Win11 - 사용자 도움말 및 설명서",
      "brand": "QuickLaunch Win11",
      "badge": "v2.0 공식 가이드",
      "subtitle": "Windows 11용 모던 데스크톱 슈퍼 툴바 및 빠른 실행기",
      "searchPlaceholder": "기능, 단축키, 시스템 작업 검색 (예: 화면 끄기, 배율, 백업)...",
      "navTitle": "목차 탐색",
      "themeToggle": "테마 전환",
      "footer": "© 2026 QuickLaunch Win11 Team. 이전 버전 완벽 호환. 네이티브 64비트 고성능 빌드."
    },
    "nav": [
      {
        "id": "intro",
        "icon": "🚀",
        "title": "1. 시작하기 및 개요"
      },
      {
        "id": "gestures",
        "icon": "🖱️",
        "title": "2. 마우스 제스처 및 상호 작용"
      },
      {
        "id": "inhibit",
        "icon": "🛡️",
        "title": "3. 버튼 숨김 및 안전 보호"
      },
      {
        "id": "prefs",
        "icon": "⚙️",
        "title": "4. 환경 설정 가이드 (8대 탭)"
      },
      {
        "id": "i18n",
        "icon": "🌐",
        "title": "5. 다국어 및 순수 영문 백업 규칙"
      },
      {
        "id": "actions",
        "icon": "⚡",
        "title": "6. 11대 시스템 바로 가기 작업"
      },
      {
        "id": "faq",
        "icon": "❓",
        "title": "7. 단축키 및 자주 묻는 질문"
      }
    ],
    "sections": {
      "intro": {
        "title": "1. 시작하기 및 개요",
        "subtitle": "Windows 11을 위한 네이티브 모던 데스크톱 런처 및 툴바",
        "desc": "QuickLaunch Win11은 Windows 11에 최적화된 고성능 데스크톱 슈퍼 툴바입니다. 이전 버전의 검증된 사용자 환경을 100% 보존하면서 네이티브 64비트 멀티스레드 구조, Mica 아크릴 효과 및 10개국 다국어 인터페이스를 지원합니다.",
        "cards": [
          {
            "icon": "⚡",
            "title": "네이티브 64비트 성능",
            "desc": "x64 네이티브 빌드와 지능형 메모리 절감 기술로 작업 메모리를 15MB 이하로 초경량 유지."
          },
          {
            "icon": "🎨",
            "title": "Mica 및 아크릴 테마",
            "desc": "Windows 11의 세련된 미학을 담은 Fluent Dark, Fluent Light, Midnight Glass, Classic Retro 4대 테마 제공."
          },
          {
            "icon": "📂",
            "title": "간편한 드래그 앤 드롭",
            "desc": "바탕화면이나 탐색기에서 앱, 문서, 폴더, URL을 슬롯에 끌어다 놓기만 하면 즉시 등록 완료."
          },
          {
            "icon": "🚀",
            "title": "초고속 그룹 전환",
            "desc": "최대 25개 독립 그룹을 4방향 탭 레이아웃(상/하/좌/우)으로 지연 없이 즉각 전환 가능."
          }
        ]
      },
      "gestures": {
        "title": "2. 마우스 제스처 및 상호 작용 로직",
        "subtitle": "데스크톱 관리를 더욱 편리하게 만드는 고효율 제스처",
        "items": [
          {
            "badge": "더블 클릭",
            "title": "제목 표시줄 더블 클릭으로 접기/펼치기",
            "desc": "상단 제목 표시줄을 더블 클릭하여 전체 창과 슬림한 롤업 바 사이를 빠르게 전환합니다."
          },
          {
            "badge": "오작동 방지",
            "title": "스마트 롤업 오작동 방지",
            "desc": "접힌 상태에서 마우스가 스쳐 지나가도 펼쳐지지 않으며, 롤업 바를 직접 클릭하거나 파일을 드래그할 때만 부드럽게 복원됩니다."
          },
          {
            "badge": "휠",
            "title": "Ctrl + 휠 무단계 크기 조절",
            "desc": "Ctrl 키를 누른 상태에서 마우스 휠을 굴려 50%부터 200%까지 UI 전체를 부드럽게 확대/축소할 수 있습니다."
          },
          {
            "badge": "자석 흡착",
            "title": "화면 가장자리 스마트 스냅",
            "desc": "창을 화면의 가장자리(상/하/좌/우)에 가져가면 자석처럼 자동 정렬 흡착되며 가장자리 자동 숨김을 지원합니다."
          },
          {
            "badge": "정리",
            "title": "복사, 교환 및 정렬 배치",
            "desc": "슬롯을 마우스 우클릭하여 복사나 교환을 선택하고 상단 안내 배너에 따라 대상 슬롯을 클릭하면 손쉽게 재배치됩니다."
          }
        ]
      },
      "inhibit": {
        "title": "3. 컨트롤 버튼 숨김 규칙 및 보안 보호",
        "subtitle": "실수로 인한 종료를 방지하고 견고한 작업 환경 제공",
        "items": [
          {
            "badge": "숨김",
            "title": "최소화 버튼 숨김",
            "desc": "환경 설정에서 '최소화 버튼 비활성화'를 켜면 우측 상단의 최소화 버튼이 완전히 숨겨져 깔끔해집니다."
          },
          {
            "badge": "보호",
            "title": "닫기 버튼 숨김",
            "desc": "'닫기 버튼 비활성화'를 활성화하면 닫기 버튼이 숨겨져 작업 중 실수로 앱이 종료되는 문제를 완벽 차단합니다."
          },
          {
            "badge": "비밀번호",
            "title": "환경 설정 비밀번호 보호",
            "desc": "【보호】 탭에서 관리자 비밀번호를 설정하면 설정 변경, 슬롯 수정, 앱 종료 시 비밀번호 인증이 요구됩니다."
          },
          {
            "badge": "제목 표시줄",
            "title": "3가지 제목 표시줄 모드",
            "desc": "\"일반\", \"미니\", \"숨김\"(미니멀 모드) 제목 표시줄을 지원합니다. 메인 메뉴의 \"제목 표시줄 전환\"으로 일반과 숨김을 원클릭 전환할 수 있으며, 미니 제목 표시줄은 가져온 구성 파일 또는 레지스트리에서 설정할 수 있습니다."
          }
        ]
      },
      "prefs": {
        "title": "4. 환경 설정 (Preferences) 8대 탭 상세 안내",
        "subtitle": "사용자 맞춤형 정밀 튜닝을 위한 8가지 독립 설정 패널",
        "tabs": [
          {
            "name": "일반 (General)",
            "desc": "Windows 시작 시 자동 실행, 트레이 아이콘 표시, 동일 프로그램 중복 실행 방지, 자동 접기 딜레이 설정."
          },
          {
            "name": "모양 (Appearance)",
            "desc": "4가지 Fluent 테마 선택, 아크릴 반투명 효과 및 둥근 모서리 조정."
          },
          {
            "name": "버튼 및 그룹 (Buttons & Groups)",
            "desc": "최대 15행 × 25열 격자 확장, 그룹 수 추가 및 4방향 탭 배치."
          },
          {
            "name": "글꼴 (Fonts)",
            "desc": "버튼 캡션, 상태 표시줄 및 그룹 탭 각각의 폰트, 크기, 스타일 독립 설정."
          },
          {
            "name": "소리 (Sounds)",
            "desc": "내장된 6가지 인터랙티브 사운드(클릭, 연결, 해제, 그룹 전환, 드롭, 일반 버튼) 개별 제어."
          },
          {
            "name": "폴더 (Folders)",
            "desc": "기본 작업 폴더, 아이콘 캐시 경로 및 임시 파일 디렉터리 관리."
          },
          {
            "name": "네트워크 (Network)",
            "desc": "네트워크 연결 상태 감지 및 경로 지연 허용 정책."
          },
          {
            "name": "보호 (Protection)",
            "desc": "관리 비밀번호를 설정합니다. \"변경 보호\"를 켜면 설정 또는 버튼 속성 변경 시, \"종료 보호\"를 켜면 프로그램 종료 시 비밀번호가 필요합니다. 설정 메뉴와 끌어다 놓기는 유지할 수 있습니다."
          }
        ]
      },
      "i18n": {
        "title": "5. 다국어 전환 및 순수 영문 백업 파일 규칙",
        "subtitle": "글로벌 다국어 지원 및 문자 깨짐 없는 크로스 플랫폼 백업",
        "desc": "QuickLaunch Win11은 Loc 다국어 엔진을 내장하여 모든 대화 상자, 메뉴, 서브 메뉴, 버튼 속성 및 도움말 문서를 완벽 현지화했습니다.",
        "rules": [
          {
            "title": "10개국 언어 지원",
            "desc": "한국어 (ko), 영어 (en), 중국어 간체 (zh-CN), 중국어 번체 (zh-TW), 일본어 (ja), 스페인어 (es), 프랑스어 (fr), 러시아어 (ru), 포르투갈어 (pt), 독일어 (de)."
          },
          {
            "title": "OS 언어 자동 감지 (Auto)",
            "desc": "'자동' 모드 선택 시 Windows 시스템 로캘을 감지하여 최적의 언어로 자동 설정됩니다."
          },
          {
            "title": "순수 영문 백업 명명 규칙",
            "desc": "백업 내보내기 시 QuickLaunch_Backup_yyyyMMdd_HHmmss.reg 형태의 순수 영문 파일명을 사용하여 다국어 시스템 간 인코딩 깨짐을 완전히 예방합니다."
          },
          {
            "title": "안전한 필터 검증",
            "desc": "가져오기/내보내기 시 완벽한 짝수 필터 형식을 준수하여 대화 상자 충돌을 원천 차단했습니다."
          }
        ]
      },
      "actions": {
        "title": "6. 11대 시스템 바로 가기 작업",
        "subtitle": "필수적인 Windows 관리 및 전원 제어를 원클릭으로 실행",
        "table": [
          {
            "id": "1",
            "name": "제어판 열기",
            "en": "Open Control Panel",
            "desc": "Windows 클래식 제어판 즉시 실행"
          },
          {
            "id": "2",
            "name": "작업 관리자 열기",
            "en": "Open Task Manager",
            "desc": "시스템 작업 관리자 직접 실행"
          },
          {
            "id": "3",
            "name": "실행 대화 상자",
            "en": "Run Dialog",
            "desc": "Windows 기본 Win+R 실행 창 호출"
          },
          {
            "id": "4",
            "name": "화면 보호기",
            "en": "Screen Saver",
            "desc": "설정된 화면 보호기 즉시 활성화"
          },
          {
            "id": "5",
            "name": "컴퓨터 잠금",
            "en": "Lock Workstation",
            "desc": "화면 즉시 잠금 (Win+L)"
          },
          {
            "id": "6",
            "name": "로그아웃",
            "en": "Log Off",
            "desc": "현재 Windows 사용자 세션 로그아웃"
          },
          {
            "id": "7",
            "name": "시스템 종료",
            "en": "Shut Down",
            "desc": "컴퓨터 시스템 종료 시퀀스 진행"
          },
          {
            "id": "8",
            "name": "다시 시작",
            "en": "Restart",
            "desc": "시스템을 안전하게 재부팅"
          },
          {
            "id": "9",
            "name": "절전 모드",
            "en": "Sleep",
            "desc": "저전력 대기 절전 상태로 전환"
          },
          {
            "id": "10",
            "name": "최대 절전 모드",
            "en": "Hibernate",
            "desc": "메모리 데이터를 저장하고 전원을 완전히 차단"
          },
          {
            "id": "11",
            "name": "화면 끄기 (모니터 끄기)",
            "en": "Turn Off Monitor",
            "desc": "시스템 브로드캐스트로 모니터 전원을 즉시 차단 절전 (마우스를 움직이면 켜짐)"
          }
        ]
      },
      "faq": {
        "title": "7. 단축키 및 자주 묻는 질문 (FAQ)",
        "subtitle": "주요 단축키 목록 및 문제 해결 팁",
        "hotkeys": [
          {
            "key": "F1",
            "desc": "언제 어디서나 본 다국어 도움말 문서를 즉시 엽니다"
          },
          {
            "key": "Ctrl + Tab",
            "desc": "다음 그룹으로 순차 전환"
          },
          {
            "key": "Ctrl + Shift + Tab",
            "desc": "이전 그룹으로 역순 전환"
          },
          {
            "key": "Ctrl + 휠",
            "desc": "메인 인터페이스 크기를 50%~200% 사이에서 부드럽게 확대/축소"
          },
          {
            "key": "Esc",
            "desc": "복사, 교환, 정렬 작업을 취소하거나 대화 상자 닫기"
          },
          {
            "key": "Alt + 클릭",
            "desc": "선택한 슬롯의 버튼 속성 대화 상자 빠르게 열기"
          }
        ],
        "faqs": [
          {
            "q": "Q: 부팅 시 자동 실행하려면 어떻게 하나요?",
            "a": "A: 【환경 설정】->【일반】에서 'Windows 시작 시 자동 실행'을 체크하십시오."
          },
          {
            "q": "Q: 관리자 권한 앱이 드래그 후 실행되지 않는다면?",
            "a": "A: 해당 슬롯의 속성에서 '관리자 권한으로 실행'을 체크하거나 QuickLaunch.exe 자체를 관리자 권한으로 실행하십시오."
          },
          {
            "q": "Q: 이전 버전 설정을 가져오려면?",
            "a": "A: 실행 시 기존 레지스트리(SoftwareTurboLaunch)에서 자동 이전됩니다. 또는 환경 설정에서 백업 파일을 불러오실 수 있습니다."
          }
        ]
      }
    }
  },
  "es": {
    "meta": {
      "langName": "🇪🇸 Español (Spanish)",
      "pageTitle": "QuickLaunch Win11 - Guía del Usuario y Documentación",
      "brand": "QuickLaunch Win11",
      "badge": "v2.0 Guía Oficial",
      "subtitle": "Barra de herramientas de escritorio moderna y lanzador de alta velocidad para Windows 11",
      "searchPlaceholder": "Buscar funciones, atajos, acciones (p. ej. apagar pantalla, escala, respaldo)...",
      "navTitle": "Navegación",
      "themeToggle": "Cambiar Tema",
      "footer": "© 2026 QuickLaunch Win11 Team. Compatibilidad total. Compilación nativa de 64 bits."
    },
    "nav": [
      {
        "id": "intro",
        "icon": "🚀",
        "title": "1. Introducción y Visión General"
      },
      {
        "id": "gestures",
        "icon": "🖱️",
        "title": "2. Gestos de Ratón e Interacción"
      },
      {
        "id": "inhibit",
        "icon": "🛡️",
        "title": "3. Inhibición de Botones y Seguridad"
      },
      {
        "id": "prefs",
        "icon": "⚙️",
        "title": "4. Guía de Preferencias (8 Pestañas)"
      },
      {
        "id": "i18n",
        "icon": "🌐",
        "title": "5. Multilingüe y Respaldo en Inglés Puro"
      },
      {
        "id": "actions",
        "icon": "⚡",
        "title": "6. 11 Acciones de Sistema Integradas"
      },
      {
        "id": "faq",
        "icon": "❓",
        "title": "7. Atajos y Preguntas Frecuentes"
      }
    ],
    "sections": {
      "intro": {
        "title": "1. Introducción y Visión General",
        "subtitle": "Lanzador moderno nativo y barra de herramientas para Windows 11",
        "desc": "QuickLaunch Win11 es una barra de herramientas moderna diseñada para Windows 11, que conserva el 100% de las configuraciones heredadas con arquitectura nativa de 64 bits, efectos visuales Mica/Acrílico y soporte para 10 idiomas.",
        "cards": [
          {
            "icon": "⚡",
            "title": "Rendimiento x64 Nativo",
            "desc": "Construido en 64 bits nativos con optimización automática de memoria, manteniendo el consumo por debajo de 15MB."
          },
          {
            "icon": "🎨",
            "title": "Efectos Mica y Acrílico",
            "desc": "Adaptado para Windows 11 con 4 temas visuales: Fluent Dark, Fluent Light, Midnight Glass y Classic Retro."
          },
          {
            "icon": "📂",
            "title": "Arrastrar y Soltar",
            "desc": "Suelte cualquier programa, documento, carpeta o acceso directo web en una ranura para configurarlo al instante."
          },
          {
            "icon": "🚀",
            "title": "Cambio Rápido de Grupos",
            "desc": "Soporte para hasta 25 grupos independientes con pestañas en 4 direcciones (Superior, Inferior, Izquierda, Derecha)."
          }
        ]
      },
      "gestures": {
        "title": "2. Gestos de Ratón e Interacción Diaria",
        "subtitle": "Gestos diseñados para una administración de escritorio fluida y eficiente",
        "items": [
          {
            "badge": "Doble Clic",
            "title": "Doble clic en la barra de título para enrollar/desplegar",
            "desc": "Haga doble clic en la barra de título superior para alternar entre la ventana completa y la barra enrollada compacta."
          },
          {
            "badge": "Antierror",
            "title": "Recuperación inteligente anti-disparo",
            "desc": "Al estar enrollada, el paso rápido del cursor no desplegará la ventana; solo se restaura al hacer clic o arrastrar un archivo."
          },
          {
            "badge": "Rueda",
            "title": "Ctrl + Rueda: Escala Fluida",
            "desc": "Mantenga Ctrl y gire la rueda del ratón para ajustar la escala de la interfaz entre 50% y 200% de forma continua."
          },
          {
            "badge": "Ajuste",
            "title": "Ajuste Magnético a Bordes",
            "desc": "Al acercar la ventana a cualquier borde de la pantalla, se alinea magnéticamente y admite auto-ocultación."
          },
          {
            "badge": "Organizar",
            "title": "Copiar, Intercambiar y Organizar",
            "desc": "Haga clic derecho en una ranura para Copiar, Intercambiar o Reordenar con un banner interactivo; pulse Esc para cancelar."
          }
        ]
      },
      "inhibit": {
        "title": "3. Inhibición de Botones de Control y Reglas de Seguridad",
        "subtitle": "Evite cierres accidentales y mantenga un espacio de trabajo sólido",
        "items": [
          {
            "badge": "Ocultar",
            "title": "Inhibir Botón Minimizar",
            "desc": "Oculta el botón minimizar de la esquina superior derecha para un diseño limpio."
          },
          {
            "badge": "Proteger",
            "title": "Inhibir Botón Cerrar",
            "desc": "Oculta el botón cerrar para evitar salidas accidentales durante jornadas de multitarea intensa."
          },
          {
            "badge": "Contraseña",
            "title": "Protección por Contraseña",
            "desc": "Establezca una contraseña en la pestaña Protección para bloquear cambios de configuración o cierre del programa."
          },
          {
            "badge": "Barra",
            "title": "Tres modos de barra de título",
            "desc": "Admite barra de título \"Normal\", \"Mini\" y \"Oculta\" (modo mínimo). Use el menú principal \"Alternar barra de título\" para cambiar entre normal y oculta; la barra mini puede configurarse mediante un archivo de configuración importado o el registro."
          }
        ]
      },
      "prefs": {
        "title": "4. Guía de Preferencias (8 Pestañas Exclusivas)",
        "subtitle": "Ocho paneles completos para una personalización minuciosa",
        "tabs": [
          {
            "name": "General",
            "desc": "Inicio automático con Windows, icono en bandeja del sistema y retardo de auto-ocultación."
          },
          {
            "name": "Apariencia",
            "desc": "Selección de temas Mica, desenfoque acrílico y bordes redondeados."
          },
          {
            "name": "Botones y Grupos",
            "desc": "Cuadrícula de hasta 15 filas × 25 columnas, número de grupos y pestañas en 4 bordes."
          },
          {
            "name": "Fuentes",
            "desc": "Configuración tipográfica independiente para botones, barra de estado y pestañas de grupo."
          },
          {
            "name": "Sonidos",
            "desc": "6 módulos de sonido interactivos con motor dual (administrado y winmm nativo)."
          },
          {
            "name": "Carpetas",
            "desc": "Directorios de trabajo por defecto, caché de iconos y rutas temporales."
          },
          {
            "name": "Red",
            "desc": "Detección de estado de red y tolerancia a demoras en rutas de red."
          },
          {
            "name": "Protección (Protection)",
            "desc": "Defina una contraseña de administrador; con \"Proteger cambios\" activado, modificar ajustes o propiedades de botones requiere la contraseña, y con \"Proteger cierre\" activado, salir también la requiere. Los menús de configuración y el arrastrar y soltar pueden mantenerse disponibles."
          }
        ]
      },
      "i18n": {
        "title": "5. Multilingüe y Nomenclatura de Respaldo en Inglés Puro",
        "subtitle": "Estándares de internacionalización y respaldo sin problemas de codificación",
        "desc": "QuickLaunch Win11 incluye un motor Loc dinámico en todos los diálogos, menús, propiedades y ayuda.",
        "rules": [
          {
            "title": "10 Idiomas Completos",
            "desc": "Español (es), Inglés (en), Chino Simplificado (zh-CN), Chino Tradicional (zh-TW), Japonés (ja), Coreano (ko), Francés (fr), Ruso (ru), Portugués (pt), Alemán (de)."
          },
          {
            "title": "Detección Automática de Idioma",
            "desc": "En modo 'Auto', detecta el idioma de Windows y aplica la traducción más adecuada."
          },
          {
            "title": "Respaldo en Inglés Puro",
            "desc": "Los archivos exportados siguen la convención QuickLaunch_Backup_yyyyMMdd_HHmmss.reg para evitar caracteres extraños."
          },
          {
            "title": "Filtros Seguros de Diálogo",
            "desc": "Cumple la norma de pares de filtros en OpenFileDialog para evitar excepciones de sistema."
          }
        ]
      },
      "actions": {
        "title": "6. 11 Acciones de Sistema Integradas",
        "subtitle": "Accesos directos con un solo clic para administración y energía",
        "table": [
          {
            "id": "1",
            "name": "Abrir Panel de Control",
            "en": "Open Control Panel",
            "desc": "Abre el Panel de Control clásico de Windows"
          },
          {
            "id": "2",
            "name": "Abrir Administrador de Tareas",
            "en": "Open Task Manager",
            "desc": "Inicia directamente el Administrador de Tareas"
          },
          {
            "id": "3",
            "name": "Diálogo Ejecutar",
            "en": "Run Dialog",
            "desc": "Muestra la ventana de ejecución Win+R"
          },
          {
            "id": "4",
            "name": "Protector de Pantalla",
            "en": "Screen Saver",
            "desc": "Activa inmediatamente el protector de pantalla actual"
          },
          {
            "id": "5",
            "name": "Bloquear Equipo",
            "en": "Lock Workstation",
            "desc": "Bloquea la estación de trabajo al instante (Win+L)"
          },
          {
            "id": "6",
            "name": "Cerrar Sesión",
            "en": "Log Off",
            "desc": "Cierra la sesión del usuario actual de Windows"
          },
          {
            "id": "7",
            "name": "Apagar",
            "en": "Shut Down",
            "desc": "Inicia la secuencia de apagado del equipo"
          },
          {
            "id": "8",
            "name": "Reiniciar",
            "en": "Restart",
            "desc": "Reinicia el equipo de forma limpia"
          },
          {
            "id": "9",
            "name": "Suspender",
            "en": "Sleep",
            "desc": "Pone el equipo en estado de suspensión de bajo consumo"
          },
          {
            "id": "10",
            "name": "Hibernar",
            "en": "Hibernate",
            "desc": "Guarda la memoria en disco y apaga la alimentación"
          },
          {
            "id": "11",
            "name": "Apagar Pantalla (Desactivar Monitor)",
            "en": "Turn Off Monitor",
            "desc": "Apaga los monitores mediante difusión del sistema para ahorrar energía (mueva el ratón para encender)"
          }
        ]
      },
      "faq": {
        "title": "7. Atajos de Teclado y Preguntas Frecuentes (FAQ)",
        "subtitle": "Lista de atajos cotidianos y solución de problemas",
        "hotkeys": [
          {
            "key": "F1",
            "desc": "Pulse F1 para abrir esta documentación multilingüe"
          },
          {
            "key": "Ctrl + Tab",
            "desc": "Cambia en sentido horario al siguiente grupo"
          },
          {
            "key": "Ctrl + Shift + Tab",
            "desc": "Cambia en sentido antihorario al grupo anterior"
          },
          {
            "key": "Ctrl + Rueda",
            "desc": "Ajusta la escala de la interfaz entre 50% y 200%"
          },
          {
            "key": "Esc",
            "desc": "Cancela operaciones de copia/reordenamiento o cierra diálogos"
          },
          {
            "key": "Alt + Clic",
            "desc": "Abre rápidamente las Propiedades del Botón en la ranura"
          }
        ],
        "faqs": [
          {
            "q": "¿Cómo inicio la aplicación al arrancar Windows?",
            "a": "Marque 'Ejecutar al iniciar Windows' en Preferencias -> General."
          },
          {
            "q": "¿Por qué algunos programas elevados no inician tras arrastrarlos?",
            "a": "Active 'Ejecutar como administrador' en las propiedades del botón correspondiente."
          },
          {
            "q": "¿Cómo migrar configuraciones de versiones anteriores?",
            "a": "QuickLaunch migra automáticamente los datos de SoftwareTurboLaunch en el primer inicio."
          }
        ]
      }
    }
  },
  "fr": {
    "meta": {
      "langName": "🇫🇷 Français (French)",
      "pageTitle": "QuickLaunch Win11 - Guide Utilisateur & Documentation",
      "brand": "QuickLaunch Win11",
      "badge": "v2.0 Guide Officiel",
      "subtitle": "Barre d'outils de bureau moderne et lanceur ultra-rapide pour Windows 11",
      "searchPlaceholder": "Rechercher fonctions, raccourcis, actions (ex: éteindre écran, échelle)...",
      "navTitle": "Navigation",
      "themeToggle": "Changer de Thème",
      "footer": "© 2026 QuickLaunch Win11 Team. Rétrocompatibilité totale. Architecture x64 native."
    },
    "nav": [
      {
        "id": "intro",
        "icon": "🚀",
        "title": "1. Prise en Main & Vue d'Ensemble"
      },
      {
        "id": "gestures",
        "icon": "🖱️",
        "title": "2. Gestes de la Souris & Interactions"
      },
      {
        "id": "inhibit",
        "icon": "🛡️",
        "title": "3. Masquage des Boutons & Sécurité"
      },
      {
        "id": "prefs",
        "icon": "⚙️",
        "title": "4. Guide des Préférences (8 Onglets)"
      },
      {
        "id": "i18n",
        "icon": "🌐",
        "title": "5. Multilingue & Sauvegarde en Anglais Pur"
      },
      {
        "id": "actions",
        "icon": "⚡",
        "title": "6. 11 Actions Système Intégrées"
      },
      {
        "id": "faq",
        "icon": "❓",
        "title": "7. Raccourcis & Foire Aux Questions"
      }
    ],
    "sections": {
      "intro": {
        "title": "1. Prise en Main & Vue d'Ensemble",
        "subtitle": "Lanceur de bureau moderne natif et barre d'outils pour Windows 11",
        "desc": "QuickLaunch Win11 est une barre d'outils moderne conçue pour Windows 11, préservant 100% des configurations antérieures avec une architecture 64 bits native, des effets Mica/Acrylique et 10 langues internationales.",
        "cards": [
          {
            "icon": "⚡",
            "title": "Performance x64 Native",
            "desc": "Optimisation mémoire automatique maintenant l'empreinte sous les 15 Mo."
          },
          {
            "icon": "🎨",
            "title": "Effets Mica & Acrylique",
            "desc": "4 thèmes soignés : Fluent Dark, Fluent Light, Midnight Glass et Classic Retro."
          },
          {
            "icon": "📂",
            "title": "Glisser-Déposer Intuitif",
            "desc": "Glissez tout programme, fichier, dossier ou URL sur un bouton pour le configurer."
          },
          {
            "icon": "🚀",
            "title": "Navigation Rapide de Groupes",
            "desc": "Jusqu'à 25 groupes personnalisables avec onglets orientables dans les 4 directions."
          }
        ]
      },
      "gestures": {
        "title": "2. Gestes de la Souris & Interactions Quotidiennes",
        "subtitle": "Des gestes étudiés pour une gestion de bureau fluide et productive",
        "items": [
          {
            "badge": "Double-clic",
            "title": "Double-clic sur la barre de titre pour enrouler",
            "desc": "Basculez instantanément entre la vue complète et la barre d'enroulement compacte."
          },
          {
            "badge": "Anti-erreur",
            "title": "Protection contre les déploiements involontaires",
            "desc": "Le survol rapide du curseur n'ouvre pas la barre ; seul un clic franc ou un glisser-déposer la déploie."
          },
          {
            "badge": "Molette",
            "title": "Ctrl + Molette : Redimensionnement Fluide",
            "desc": "Ajustez l'échelle de l'interface de 50% à 200% de manière continue et sans à-coups."
          },
          {
            "badge": "Magnétisme",
            "title": "Alignement Magnétique aux Bords",
            "desc": "La fenêtre s'aligne magnétiquement aux bords de l'écran avec option de masquage automatique."
          },
          {
            "badge": "Organisation",
            "title": "Copier, Échanger et Agencer",
            "desc": "Faites un clic droit pour réorganiser facilement vos boutons ; appuyez sur Échap pour annuler."
          }
        ]
      },
      "inhibit": {
        "title": "3. Masquage des Boutons de Contrôle & Sécurité",
        "subtitle": "Prévenez les fermetures accidentelles et sécurisez votre barre",
        "items": [
          {
            "badge": "Masquer",
            "title": "Désactiver le Bouton Réduire",
            "desc": "Masque le bouton de réduction pour une barre de titre épurée."
          },
          {
            "badge": "Sécurité",
            "title": "Désactiver le Bouton Fermer",
            "desc": "Empêche toute fermeture inopinée lors de sessions de multitâche intenses."
          },
          {
            "badge": "Mot de passe",
            "title": "Protection par Mot de Passe",
            "desc": "Verrouillez l'accès aux préférences, à l'édition et à la fermeture par mot de passe."
          },
          {
            "badge": "Barre",
            "title": "Trois modes de barre de titre",
            "desc": "Prend en charge les barres de titre \"Normale\", \"Mini\" et \"Masquée\" (mode minimal). Utilisez le menu principal \"Basculer la barre de titre\" pour passer de normale à masquée ; la barre mini se définit via un fichier de configuration importé ou le registre."
          }
        ]
      },
      "prefs": {
        "title": "4. Guide des Préférences (8 Onglets Dédiés)",
        "subtitle": "Huit panneaux de configuration exhaustifs",
        "tabs": [
          {
            "name": "Général",
            "desc": "Démarrage avec Windows, icône en zone de notification et délais d'enroulement."
          },
          {
            "name": "Apparence",
            "desc": "Thèmes Mica, transparence acrylique et bordures arrondies."
          },
          {
            "name": "Boutons & Groupes",
            "desc": "Grille jusqu'à 15 lignes × 25 colonnes et position des onglets."
          },
          {
            "name": "Polices",
            "desc": "Police, taille et style indépendants pour boutons, statut et onglets."
          },
          {
            "name": "Sons",
            "desc": "6 modules audio interactifs avec double moteur natif et managé."
          },
          {
            "name": "Dossiers",
            "desc": "Répertoires de travail, cache d'icônes et fichiers temporaires."
          },
          {
            "name": "Réseau",
            "desc": "Surveillance de l'état réseau et tolérance aux latences."
          },
          {
            "name": "Protection",
            "desc": "Définissez un mot de passe administrateur ; avec « Protéger les modifications » activé, modifier les paramètres ou les propriétés des boutons exige le mot de passe, et avec « Protéger la fermeture » activé, quitter aussi. Les menus de configuration et le glisser-déposer peuvent rester disponibles."
          }
        ]
      },
      "i18n": {
        "title": "5. Multilingue & Sauvegarde en Anglais Pur",
        "subtitle": "Internationalisation intégrale et compatibilité sans faille",
        "desc": "QuickLaunch Win11 dispose d'un moteur Loc couvrant tous les menus, fenêtres, propriétés et aides.",
        "rules": [
          {
            "title": "10 Langues Prises en Charge",
            "desc": "Français (fr), Anglais (en), Chinois Simplifié (zh-CN), Chinois Traditionnel (zh-TW), Japonais (ja), Coréen (ko), Espagnol (es), Russe (ru), Portugais (pt), Allemand (de)."
          },
          {
            "title": "Détection Automatique de l'OS",
            "desc": "Applique automatiquement la langue de votre système Windows."
          },
          {
            "title": "Fichiers de Sauvegarde en Anglais Pur",
            "desc": "Nommage sous la forme QuickLaunch_Backup_yyyyMMdd_HHmmss.reg sans caractères spéciaux."
          },
          {
            "title": "Filtres Sécurisés",
            "desc": "Filtres de dialogue strictement conformes pour éviter tout plantage du système."
          }
        ]
      },
      "actions": {
        "title": "6. 11 Actions Système Intégrées",
        "subtitle": "Raccourcis essentiels de gestion Windows et d'alimentation",
        "table": [
          {
            "id": "1",
            "name": "Ouvrir le Panneau de Configuration",
            "en": "Open Control Panel",
            "desc": "Ouvre le Panneau de Configuration classique"
          },
          {
            "id": "2",
            "name": "Ouvrir le Gestionnaire des Tâches",
            "en": "Open Task Manager",
            "desc": "Lance directement le Gestionnaire des Tâches"
          },
          {
            "id": "3",
            "name": "Boîte de Dialogue Exécuter",
            "en": "Run Dialog",
            "desc": "Affiche la boîte Exécuter (Win+R)"
          },
          {
            "id": "4",
            "name": "Écran de Veille",
            "en": "Screen Saver",
            "desc": "Active immédiatement l'économiseur d'écran"
          },
          {
            "id": "5",
            "name": "Verrouiller l'Ordinateur",
            "en": "Lock Workstation",
            "desc": "Verrouille l'écran instantanément (Win+L)"
          },
          {
            "id": "6",
            "name": "Déconnexion",
            "en": "Log Off",
            "desc": "Ferme la session de l'utilisateur actif"
          },
          {
            "id": "7",
            "name": "Arrêter",
            "en": "Shut Down",
            "desc": "Lance la procédure d'arrêt du système"
          },
          {
            "id": "8",
            "name": "Redémarrer",
            "en": "Restart",
            "desc": "Redémarre l'ordinateur proprement"
          },
          {
            "id": "9",
            "name": "Veille",
            "en": "Sleep",
            "desc": "Passe l'ordinateur en mode veille basse consommation"
          },
          {
            "id": "10",
            "name": "Veille Prolongée",
            "en": "Hibernate",
            "desc": "Enregistre la mémoire sur disque et coupe l'alimentation"
          },
          {
            "id": "11",
            "name": "Éteindre l'Écran (Désactiver le Moniteur)",
            "en": "Turn Off Monitor",
            "desc": "Éteint immédiatement les écrans pour économiser l'énergie (bougez la souris pour rallumer)"
          }
        ]
      },
      "faq": {
        "title": "7. Raccourcis Clavier & Foire Aux Questions (FAQ)",
        "subtitle": "Raccourcis utiles et résolution des problèmes courants",
        "hotkeys": [
          {
            "key": "F1",
            "desc": "Ouvre cette documentation multilingue"
          },
          {
            "key": "Ctrl + Tab",
            "desc": "Passe au groupe suivant"
          },
          {
            "key": "Ctrl + Shift + Tab",
            "desc": "Revient au groupe précédent"
          },
          {
            "key": "Ctrl + Molette",
            "desc": "Modifie l'échelle de l'interface (50% à 200%)"
          },
          {
            "key": "Échap",
            "desc": "Annule l'opération en cours ou ferme la boîte active"
          },
          {
            "key": "Alt + Clic",
            "desc": "Ouvre les propriétés du bouton sélectionné"
          }
        ],
        "faqs": [
          {
            "q": "Comment lancer l'application au démarrage de Windows ?",
            "a": "Cochez 'Exécuter au démarrage de Windows' dans Préférences -> Général."
          },
          {
            "q": "Pourquoi une application exécutée en admin ne démarre-t-elle pas ?",
            "a": "Cochez 'Exécuter en tant qu'administrateur' dans les propriétés du bouton."
          },
          {
            "q": "Comment restaurer d'anciennes configurations ?",
            "a": "La migration est automatique depuis SoftwareTurboLaunch. Vous pouvez aussi importer un fichier .reg."
          }
        ]
      }
    }
  },
  "ru": {
    "meta": {
      "langName": "🇷🇺 Русский (Russian)",
      "pageTitle": "QuickLaunch Win11 - Руководство пользователя и документация",
      "brand": "QuickLaunch Win11",
      "badge": "v2.0 Официальное руководство",
      "subtitle": "Современная панель инструментов и быстрый запуск для Windows 11",
      "searchPlaceholder": "Поиск функций, горячих клавиш (напр. отключение экрана, масштаб)...",
      "navTitle": "Навигация",
      "themeToggle": "Сменить тему",
      "footer": "© 2026 QuickLaunch Win11 Team. Полная совместимость. Нативная 64-битная архитектура."
    },
    "nav": [
      {
        "id": "intro",
        "icon": "🚀",
        "title": "1. Начало работы и обзор"
      },
      {
        "id": "gestures",
        "icon": "🖱️",
        "title": "2. Жесты мыши и взаимодействие"
      },
      {
        "id": "inhibit",
        "icon": "🛡️",
        "title": "3. Скрытие кнопок и защита"
      },
      {
        "id": "prefs",
        "icon": "⚙️",
        "title": "4. Параметры (8 вкладок)"
      },
      {
        "id": "i18n",
        "icon": "🌐",
        "title": "5. Мультиязычность и резервные копии"
      },
      {
        "id": "actions",
        "icon": "⚡",
        "title": "6. 11 встроенных системных действий"
      },
      {
        "id": "faq",
        "icon": "❓",
        "title": "7. Горячие клавиши и частые вопросы"
      }
    ],
    "sections": {
      "intro": {
        "title": "1. Начало работы и обзор",
        "subtitle": "Современный нативный лаунчер и панель инструментов для Windows 11",
        "desc": "QuickLaunch Win11 — это высокопроизводительная панель быстрого запуска для Windows 11 с нативной 64-битной архитектурой, визуальными эффектами Mica/Acrylic и поддержкой 10 языков.",
        "cards": [
          {
            "icon": "⚡",
            "title": "Нативная x64 производительность",
            "desc": "Умное управление памятью удерживает рабочий набор в пределах 15 МБ."
          },
          {
            "icon": "🎨",
            "title": "Эффекты Mica и Acrylic",
            "desc": "4 темы: Fluent Dark, Fluent Light, Midnight Glass и Classic Retro."
          },
          {
            "icon": "📂",
            "title": "Drag & Drop",
            "desc": "Перетащите любую программу, файл, папку или URL в ячейку для мгновенной настройки."
          },
          {
            "icon": "🚀",
            "title": "Мгновенное переключение групп",
            "desc": "До 25 настраиваемых групп с вкладками в любом из 4 направлений."
          }
        ]
      },
      "gestures": {
        "title": "2. Жесты мыши и повседневное взаимодействие",
        "subtitle": "Интуитивные жесты для удобного управления рабочим столом",
        "items": [
          {
            "badge": "Двойной клик",
            "title": "Двойной клик по заголовку: свернуть/развернуть",
            "desc": "Мгновенное переключение между полным окном и компактной панелью."
          },
          {
            "badge": "Защита",
            "title": "Защита от случайного разворачивания",
            "desc": "Быстрое движение курсора не раскрывает панель; требуется клик или перетаскивание."
          },
          {
            "badge": "Колесо",
            "title": "Ctrl + Колесо мыши: плавный масштаб",
            "desc": "Плавное масштабирование интерфейса от 50% до 200%."
          },
          {
            "badge": "Магнит",
            "title": "Магнитное прилипание к краям",
            "desc": "Окно аккуратно фиксируется у краев экрана с поддержкой автоскрытия."
          },
          {
            "badge": "Порядок",
            "title": "Копирование, обмен и перестановка",
            "desc": "Правый клик по ячейке для изменения расположения кнопок; Esc для отмены."
          }
        ]
      },
      "inhibit": {
        "title": "3. Скрытие кнопок управления и правила безопасности",
        "subtitle": "Предотвращение случайного закрытия программы",
        "items": [
          {
            "badge": "Скрыть",
            "title": "Скрыть кнопку сворачивания",
            "desc": "Убирает кнопку сворачивания для более строгого вида."
          },
          {
            "badge": "Защита",
            "title": "Скрыть кнопку закрытия",
            "desc": "Исключает случайное завершение программы во время работы."
          },
          {
            "badge": "Пароль",
            "title": "Защита паролем",
            "desc": "Блокировка доступа к настройкам и закрытию программы паролем."
          },
          {
            "badge": "Заголовок",
            "title": "Три режима заголовка окна",
            "desc": "Поддерживаются режимы «Обычный», «Мини» и «Скрытый» (минималистичный). Пункт главного меню «Переключить строку заголовка» переключает обычный и скрытый режимы; мини-режим задаётся через импортированный файл конфигурации или реестр."
          }
        ]
      },
      "prefs": {
        "title": "4. Руководство по параметрам (8 вкладок)",
        "subtitle": "Подробные панели настроек для индивидуальной конфигурации",
        "tabs": [
          {
            "name": "Общие",
            "desc": "Автозагрузка с Windows, значок в трее и задержка автосворачивания."
          },
          {
            "name": "Внешний вид",
            "desc": "Выбор тем Mica, прозрачность акрила и скругление углов."
          },
          {
            "name": "Кнопки и группы",
            "desc": "Сетка до 15 строк × 25 столбцов и расположение вкладок."
          },
          {
            "name": "Шрифты",
            "desc": "Индивидуальные настройки шрифтов для кнопок, строки состояния и вкладок."
          },
          {
            "name": "Звуки",
            "desc": "6 встроенных звуковых событий с надежным двойным аудиодвижком."
          },
          {
            "name": "Папки",
            "desc": "Рабочие каталоги, кэш значков и временные файлы."
          },
          {
            "name": "Сеть",
            "desc": "Мониторинг сетевых подключений и тайм-ауты."
          },
          {
            "name": "Защита (Protection)",
            "desc": "Установите пароль администратора; при включённой «Защите изменений» изменение настроек или свойств кнопок требует пароля, при включённой «Защите закрытия» — выход из программы. Меню настройки и перетаскивание можно оставить доступными."
          }
        ]
      },
      "i18n": {
        "title": "5. Мультиязычность и резервные копии на чистом английском",
        "subtitle": "Глобальные стандарты совместимости без искажения кодировок",
        "desc": "QuickLaunch Win11 полностью локализован на 10 языков.",
        "rules": [
          {
            "title": "10 поддерживаемых языков",
            "desc": "Русский (ru), Английский (en), Китайский упр. (zh-CN), Китайский трад. (zh-TW), Японский (ja), Корейский (ko), Испанский (es), Французский (fr), Португальский (pt), Немецкий (de)."
          },
          {
            "title": "Автоопределение языка ОС",
            "desc": "Автоматически подстраивается под системный язык Windows."
          },
          {
            "title": "Имена файлов на чистом английском",
            "desc": "Файлы резервных копий QuickLaunch_Backup_yyyyMMdd_HHmmss.reg исключают сбои кодировок."
          },
          {
            "title": "Безопасные фильтры диалогов",
            "desc": "Строго парные фильтры предотвращают ошибки в проводнике Windows."
          }
        ]
      },
      "actions": {
        "title": "6. 11 встроенных системных действий",
        "subtitle": "Быстрый доступ к управлению питанием и обслуживанию системы",
        "table": [
          {
            "id": "1",
            "name": "Открыть панель управления",
            "en": "Open Control Panel",
            "desc": "Запуск классической панели управления"
          },
          {
            "id": "2",
            "name": "Открыть диспетчер задач",
            "en": "Open Task Manager",
            "desc": "Прямой вызов диспетчера задач"
          },
          {
            "id": "3",
            "name": "Диалог «Выполнить»",
            "en": "Run Dialog",
            "desc": "Окно «Выполнить» (Win+R)"
          },
          {
            "id": "4",
            "name": "Заставка",
            "en": "Screen Saver",
            "desc": "Немедленный запуск экранной заставки"
          },
          {
            "id": "5",
            "name": "Заблокировать компьютер",
            "en": "Lock Workstation",
            "desc": "Мгновенная блокировка экрана (Win+L)"
          },
          {
            "id": "6",
            "name": "Выход из системы",
            "en": "Log Off",
            "desc": "Завершение текущего сеанса пользователя"
          },
          {
            "id": "7",
            "name": "Завершение работы",
            "en": "Shut Down",
            "desc": "Штатное выключение компьютера"
          },
          {
            "id": "8",
            "name": "Перезагрузка",
            "en": "Restart",
            "desc": "Перезагрузка системы"
          },
          {
            "id": "9",
            "name": "Спящий режим",
            "en": "Sleep",
            "desc": "Переход в энергосберегающий режим сна"
          },
          {
            "id": "10",
            "name": "Гибернация",
            "en": "Hibernate",
            "desc": "Сохранение памяти на диск и отключение питания"
          },
          {
            "id": "11",
            "name": "Отключить экран (Выключить монитор)",
            "en": "Turn Off Monitor",
            "desc": "Мгновенное выключение мониторов системным сигналом для экономии энергии"
          }
        ]
      },
      "faq": {
        "title": "7. Горячие клавиши и частые вопросы (FAQ)",
        "subtitle": "Полезные комбинации клавиш и решение проблем",
        "hotkeys": [
          {
            "key": "F1",
            "desc": "Открыть эту мультиязычную справку"
          },
          {
            "key": "Ctrl + Tab",
            "desc": "Переход к следующей группе"
          },
          {
            "key": "Ctrl + Shift + Tab",
            "desc": "Переход к предыдущей группе"
          },
          {
            "key": "Ctrl + Колесо",
            "desc": "Масштабирование интерфейса от 50% до 200%"
          },
          {
            "key": "Esc",
            "desc": "Отмена действия или закрытие окна"
          },
          {
            "key": "Alt + Клик",
            "desc": "Быстрый вызов свойств кнопки"
          }
        ],
        "faqs": [
          {
            "q": "Как включить автозагрузку с Windows?",
            "a": "Отметьте 'Запускать при старте Windows' в меню Параметры -> Общие."
          },
          {
            "q": "Почему некоторые программы не запускаются после перетаскивания?",
            "a": "Включите 'Запуск от имени администратора' в свойствах кнопки."
          },
          {
            "q": "Как перенести старые настройки?",
            "a": "Настройки из SoftwareTurboLaunch мигрируют автоматически при первом запуске."
          }
        ]
      }
    }
  },
  "pt": {
    "meta": {
      "langName": "🇵🇹 Português (Portuguese)",
      "pageTitle": "QuickLaunch Win11 - Guia do Usuário e Documentação",
      "brand": "QuickLaunch Win11",
      "badge": "v2.0 Guia Oficial",
      "subtitle": "Barra de ferramentas moderna e inicializador rápido para Windows 11",
      "searchPlaceholder": "Pesquisar recursos, atalhos, ações (ex: desligar tela, escala)...",
      "navTitle": "Navegação",
      "themeToggle": "Alternar Tema",
      "footer": "© 2026 QuickLaunch Win11 Team. Compatibilidade total. Compilação x64 nativa."
    },
    "nav": [
      {
        "id": "intro",
        "icon": "🚀",
        "title": "1. Primeiros Passos & Visão Geral"
      },
      {
        "id": "gestures",
        "icon": "🖱️",
        "title": "2. Gestos do Mouse & Interação"
      },
      {
        "id": "inhibit",
        "icon": "🛡️",
        "title": "3. Ocultação de Botões & Segurança"
      },
      {
        "id": "prefs",
        "icon": "⚙️",
        "title": "4. Guia de Preferências (8 Abas)"
      },
      {
        "id": "i18n",
        "icon": "🌐",
        "title": "5. Multilíngue & Backup em Inglês Puro"
      },
      {
        "id": "actions",
        "icon": "⚡",
        "title": "6. 11 Ações de Sistema Integradas"
      },
      {
        "id": "faq",
        "icon": "❓",
        "title": "7. Atalhos & Perguntas Frequentes"
      }
    ],
    "sections": {
      "intro": {
        "title": "1. Primeiros Passos & Visão Geral",
        "subtitle": "Lançador moderno nativo e barra de ferramentas para Windows 11",
        "desc": "O QuickLaunch Win11 é uma barra de ferramentas moderna desenvolvida para o Windows 11, mantendo 100% das configurações legadas com arquitetura nativa de 64 bits, efeitos Mica/Acrílico e 10 idiomas.",
        "cards": [
          {
            "icon": "⚡",
            "title": "Desempenho x64 Nativo",
            "desc": "Otimização automática de memória mantendo o consumo abaixo de 15MB."
          },
          {
            "icon": "🎨",
            "title": "Efeitos Mica & Acrílico",
            "desc": "4 temas elegantes: Fluent Dark, Fluent Light, Midnight Glass e Classic Retro."
          },
          {
            "icon": "📂",
            "title": "Arrastar e Soltar",
            "desc": "Solte qualquer programa, arquivo, pasta ou URL em um slot para configurar na hora."
          },
          {
            "icon": "🚀",
            "title": "Troca Rápida de Grupos",
            "desc": "Até 25 grupos com abas posicionáveis nas 4 direções sem lentidão."
          }
        ]
      },
      "gestures": {
        "title": "2. Gestos do Mouse & Interação Diária",
        "subtitle": "Gestos inteligentes para gerenciar sua área de trabalho com fluidez",
        "items": [
          {
            "badge": "Duplo Clique",
            "title": "Duplo clique no título para enrolar/desenrolar",
            "desc": "Alterne instantaneamente entre a visualização completa e a barra compacta."
          },
          {
            "badge": "Anti-erro",
            "title": "Proteção contra aberturas acidentais",
            "desc": "A passagem rápida do cursor não desenrola a barra; somente clique ou arrasto."
          },
          {
            "badge": "Roda",
            "title": "Ctrl + Roda: Escala Suave",
            "desc": "Ajuste a escala da interface de 50% a 200% de forma contínua."
          },
          {
            "badge": "Magnético",
            "title": "Encaixe Magnético nas Bordas",
            "desc": "Alinha-se magneticamente às bordas da tela com suporte a ocultação automática."
          },
          {
            "badge": "Organizar",
            "title": "Copiar, Trocar e Reordenar",
            "desc": "Clique com o botão direito para organizar seus botões com um banner interativo."
          }
        ]
      },
      "inhibit": {
        "title": "3. Ocultação de Botões de Controle & Segurança",
        "subtitle": "Evite fechamentos acidentais e garanta estabilidade",
        "items": [
          {
            "badge": "Ocultar",
            "title": "Inibir Botão Minimizar",
            "desc": "Oculta o botão minimizar para um visual mais limpo."
          },
          {
            "badge": "Segurança",
            "title": "Inibir Botão Fechar",
            "desc": "Evita saídas acidentais durante tarefas intensas."
          },
          {
            "badge": "Senha",
            "title": "Proteção por Senha",
            "desc": "Bloqueie o acesso a configurações e fechamento com senha."
          },
          {
            "badge": "Barra",
            "title": "Três modos de barra de título",
            "desc": "Suporta barra de título \"Normal\", \"Mini\" e \"Oculta\" (modo mínimo). Use o menu principal \"Alternar barra de título\" para alternar entre normal e oculta; a barra mini pode ser definida em um arquivo de configuração importado ou no registro."
          }
        ]
      },
      "prefs": {
        "title": "4. Guia de Preferências (8 Abas Dedicadas)",
        "subtitle": "Oito painéis completos para personalização total",
        "tabs": [
          {
            "name": "Geral",
            "desc": "Inicialização com o Windows, ícone na bandeja e atraso de auto-ocultação."
          },
          {
            "name": "Aparência",
            "desc": "Temas Mica, transparência acrílica e cantos arredondados."
          },
          {
            "name": "Botões e Grupos",
            "desc": "Grade de até 15 linhas × 25 colunas e posição das abas."
          },
          {
            "name": "Fontes",
            "desc": "Ajuste de fontes independente para botões, status e abas."
          },
          {
            "name": "Sons",
            "desc": "6 módulos de áudio com motor duplo gerenciado e nativo."
          },
          {
            "name": "Pastas",
            "desc": "Diretórios de trabalho padrão, cache de ícones e temporários."
          },
          {
            "name": "Rede",
            "desc": "Detecção de estado de rede e tolerância a atrasos."
          },
          {
            "name": "Proteção (Protection)",
            "desc": "Defina uma senha de administrador; com \"Proteger alterações\" ativado, modificar configurações ou propriedades de botões exige a senha, e com \"Proteger fechamento\" ativado, sair também a exige. Os menus de configuração e o arrastar e soltar podem ser mantidos."
          }
        ]
      },
      "i18n": {
        "title": "5. Multilíngue & Nomenclatura de Backup em Inglês Puro",
        "subtitle": "Padrões globais de internacionalização sem falhas de codificação",
        "desc": "O QuickLaunch Win11 possui localização completa em 10 idiomas.",
        "rules": [
          {
            "title": "10 Idiomas Nativos",
            "desc": "Português (pt), Inglês (en), Chinês Simplificado (zh-CN), Chinês Tradicional (zh-TW), Japonês (ja), Coreano (ko), Espanhol (es), Francês (fr), Russo (ru), Alemão (de)."
          },
          {
            "title": "Detecção Automática do SO",
            "desc": "Adapta-se automaticamente ao idioma do Windows."
          },
          {
            "title": "Backups em Inglês Puro",
            "desc": "Arquivos no formato QuickLaunch_Backup_yyyyMMdd_HHmmss.reg eliminam incompatibilidades de caracteres."
          },
          {
            "title": "Filtros Seguros de Diálogo",
            "desc": "Filtros rigorosamente pareados garantem abertura sem falhas."
          }
        ]
      },
      "actions": {
        "title": "6. 11 Ações de Sistema Integradas",
        "subtitle": "Atalhos rápidos para manutenção do Windows e energia",
        "table": [
          {
            "id": "1",
            "name": "Abrir Painel de Controle",
            "en": "Open Control Panel",
            "desc": "Abre o Painel de Controle clássico"
          },
          {
            "id": "2",
            "name": "Abrir Gerenciador de Tarefas",
            "en": "Open Task Manager",
            "desc": "Inicia diretamente o Gerenciador de Tarefas"
          },
          {
            "id": "3",
            "name": "Diálogo Executar",
            "en": "Run Dialog",
            "desc": "Abre a janela Executar (Win+R)"
          },
          {
            "id": "4",
            "name": "Protetor de Tela",
            "en": "Screen Saver",
            "desc": "Ativa imediatamente a proteção de tela"
          },
          {
            "id": "5",
            "name": "Bloquear Computador",
            "en": "Lock Workstation",
            "desc": "Bloqueia a área de trabalho na hora (Win+L)"
          },
          {
            "id": "6",
            "name": "Desconectar (Logoff)",
            "en": "Log Off",
            "desc": "Encerra a sessão do usuário atual"
          },
          {
            "id": "7",
            "name": "Desligar",
            "en": "Shut Down",
            "desc": "Inicia o desligamento do sistema"
          },
          {
            "id": "8",
            "name": "Reiniciar",
            "en": "Restart",
            "desc": "Reinicia o computador de forma limpa"
          },
          {
            "id": "9",
            "name": "Suspender",
            "en": "Sleep",
            "desc": "Coloca o computador em suspensão de baixo consumo"
          },
          {
            "id": "10",
            "name": "Hibernar",
            "en": "Hibernate",
            "desc": "Salva a memória no disco e desliga a energia"
          },
          {
            "id": "11",
            "name": "Desligar Tela (Apagar Monitor)",
            "en": "Turn Off Monitor",
            "desc": "Desliga os monitores imediatamente para economizar energia (mova o mouse para religar)"
          }
        ]
      },
      "faq": {
        "title": "7. Teclas de Atalho & Perguntas Frequentes (FAQ)",
        "subtitle": "Atalhos práticos e solução de problemas",
        "hotkeys": [
          {
            "key": "F1",
            "desc": "Abre esta documentação multilíngue"
          },
          {
            "key": "Ctrl + Tab",
            "desc": "Avança para o próximo grupo"
          },
          {
            "key": "Ctrl + Shift + Tab",
            "desc": "Retorna ao grupo anterior"
          },
          {
            "key": "Ctrl + Roda",
            "desc": "Ajusta a escala da interface de 50% a 200%"
          },
          {
            "key": "Esc",
            "desc": "Cancela operações em andamento ou fecha diálogos"
          },
          {
            "key": "Alt + Clique",
            "desc": "Abre as propriedades do botão selecionado"
          }
        ],
        "faqs": [
          {
            "q": "Como iniciar junto com o Windows?",
            "a": "Marque 'Executar ao iniciar o Windows' em Preferências -> Geral."
          },
          {
            "q": "Por que aplicativos elevados não abrem?",
            "a": "Ative 'Executar como Administrador' nas propriedades do botão."
          },
          {
            "q": "Como migrar configurações antigas?",
            "a": "A migração de SoftwareTurboLaunch ocorre automaticamente no primeiro uso."
          }
        ]
      }
    }
  },
  "de": {
    "meta": {
      "langName": "🇩🇪 Deutsch (German)",
      "pageTitle": "QuickLaunch Win11 - Benutzerhandbuch & Dokumentation",
      "brand": "QuickLaunch Win11",
      "badge": "v2.0 Offizieller Leitfaden",
      "subtitle": "Moderne Desktop-Symbolleiste und Schnellstarter für Windows 11",
      "searchPlaceholder": "Funktionen, Tastenkombinationen, Aktionen suchen (z. B. Bildschirm aus, Skalierung)...",
      "navTitle": "Inhaltsverzeichnis",
      "themeToggle": "Design umschalten",
      "footer": "© 2026 QuickLaunch Win11 Team. Volle Abwärtskompatibilität. Native 64-Bit-Architektur."
    },
    "nav": [
      {
        "id": "intro",
        "icon": "🚀",
        "title": "1. Erste Schritte & Übersicht"
      },
      {
        "id": "gestures",
        "icon": "🖱️",
        "title": "2. Mausgesten & Interaktionen"
      },
      {
        "id": "inhibit",
        "icon": "🛡️",
        "title": "3. Schaltflächenschutz & Sicherheit"
      },
      {
        "id": "prefs",
        "icon": "⚙️",
        "title": "4. Einstellungen (8 Registerkarten)"
      },
      {
        "id": "i18n",
        "icon": "🌐",
        "title": "5. Mehrsprachigkeit & Backups"
      },
      {
        "id": "actions",
        "icon": "⚡",
        "title": "6. 11 Integrierte Systemaktionen"
      },
      {
        "id": "faq",
        "icon": "❓",
        "title": "7. Hotkeys & Häufige Fragen"
      }
    ],
    "sections": {
      "intro": {
        "title": "1. Erste Schritte & Übersicht",
        "subtitle": "Nativer moderner Desktop-Starter und Symbolleiste für Windows 11",
        "desc": "QuickLaunch Win11 ist eine moderne Desktop-Symbolleiste für Windows 11, die bisherige Konfigurationen vollständig übernimmt und native 64-Bit-Leistung, Mica/Acryl-Effekte und 10 Sprachen bietet.",
        "cards": [
          {
            "icon": "⚡",
            "title": "Native x64-Leistung",
            "desc": "Automatische Speicherbereinigung hält den Arbeitssatz unter 15 MB."
          },
          {
            "icon": "🎨",
            "title": "Mica- und Acryleffekte",
            "desc": "4 Stile: Fluent Dark, Fluent Light, Midnight Glass und Classic Retro."
          },
          {
            "icon": "📂",
            "title": "Einfaches Drag & Drop",
            "desc": "Ziehen Sie Programme, Dateien, Ordner oder Web-Links direkt auf ein Feld."
          },
          {
            "icon": "🚀",
            "title": "Schneller Gruppenwechsel",
            "desc": "Bis zu 25 unabhängige Gruppen mit Registerkarten in 4 Richtungen."
          }
        ]
      },
      "gestures": {
        "title": "2. Mausgesten & Tägliche Bedienung",
        "subtitle": "Praktische Gesten für effiziente Desktop-Organisation",
        "items": [
          {
            "badge": "Doppelklick",
            "title": "Doppelklick auf Titelleiste: Einrollen/Ausrollen",
            "desc": "Wechselt blitzschnell zwischen Vollansicht und kompakter Leiste."
          },
          {
            "badge": "Fehlschutz",
            "title": "Schutz vor unbeabsichtigtem Ausrollen",
            "desc": "Schnelles Überstreichen rollt die Leiste nicht aus; nur Klick oder Ziehen."
          },
          {
            "badge": "Mausrad",
            "title": "Strg + Mausrad: Stufenlose Skalierung",
            "desc": "Skalieren Sie die gesamte Oberfläche nahtlos von 50% bis 200%."
          },
          {
            "badge": "Andocken",
            "title": "Magnetisches Andocken an Bildschirmränder",
            "desc": "Richtet sich automatisch an Rändern aus mit optionalem automatischem Verbergen."
          },
          {
            "badge": "Anordnen",
            "title": "Kopieren, Tauschen und Neuanordnen",
            "desc": "Rechtsklick auf ein Feld zum Neuanordnen mit interaktivem Banner; Esc zum Abbrechen."
          }
        ]
      },
      "inhibit": {
        "title": "3. Schaltflächenschutz & Sicherheitsregeln",
        "subtitle": "Verhindern Sie versehentliches Schließen der Anwendung",
        "items": [
          {
            "badge": "Verbergen",
            "title": "Minimieren-Schaltfläche ausblenden",
            "desc": "Blendet die Minimieren-Schaltfläche für ein klares Design aus."
          },
          {
            "badge": "Sicherheit",
            "title": "Schließen-Schaltfläche ausblenden",
            "desc": "Verhindert versehentliches Beenden bei Multitasking."
          },
          {
            "badge": "Passwort",
            "title": "Passwortschutz",
            "desc": "Sperrt Einstellungen, Feldänderungen und Beenden mit einem Passwort."
          },
          {
            "badge": "Titelleiste",
            "title": "Drei Titelleisten-Modi",
            "desc": "Unterstützt \"Normale\", \"Mini\" und \"Ausgeblendete\" Titelleisten (Minimalmodus). Über das Hauptmenü \"Titelleiste umschalten\" wechseln Sie zwischen normal und ausgeblendet; die Mini-Titelleiste lässt sich über eine importierte Konfigurationsdatei oder die Registrierung festlegen."
          }
        ]
      },
      "prefs": {
        "title": "4. Leitfaden zu den Einstellungen (8 Registerkarten)",
        "subtitle": "Acht umfassende Konfigurationsbereiche für individuelle Anpassung",
        "tabs": [
          {
            "name": "Allgemein",
            "desc": "Autostart mit Windows, Infobereichssymbol und Verzögerung beim automatischen Einrollen."
          },
          {
            "name": "Erscheinungsbild",
            "desc": "Mica-Designs, Acryl-Transparenz und abgerundete Ecken."
          },
          {
            "name": "Schaltflächen & Gruppen",
            "desc": "Raster bis zu 15 Zeilen × 25 Spalten und Position der Registerkarten."
          },
          {
            "name": "Schriftarten",
            "desc": "Separate Schriftarteinstellungen für Schaltflächen, Statuszeile und Reiter."
          },
          {
            "name": "Sounds",
            "desc": "6 interaktive Audioereignisse mit zuverlässiger Doppel-Audio-Engine."
          },
          {
            "name": "Ordner",
            "desc": "Standard-Arbeitsverzeichnisse, Symbol-Cache und temporäre Pfade."
          },
          {
            "name": "Netzwerk",
            "desc": "Netzwerkstatusüberwachung und Wartezeiten."
          },
          {
            "name": "Schutz (Protection)",
            "desc": "Legen Sie ein Administratorkennwort fest; mit „Änderungen schützen“ erfordert das Ändern von Einstellungen oder Schaltflächeneigenschaften das Kennwort, mit „Schließen schützen“ auch das Beenden. Konfigurationsmenüs und Drag & Drop können verfügbar bleiben."
          }
        ]
      },
      "i18n": {
        "title": "5. Mehrsprachigkeit & Backups in reinem Englisch",
        "subtitle": "Globale Standards für maximale Kompatibilität ohne Zeichensatzfehler",
        "desc": "QuickLaunch Win11 ist in allen Menüs, Dialogen und Hilfen komplett in 10 Sprachen lokalisiert.",
        "rules": [
          {
            "title": "10 Vollwertige Sprachen",
            "desc": "Deutsch (de), Englisch (en), Vereinfachtes Chinesisch (zh-CN), Traditionelles Chinesisch (zh-TW), Japanisch (ja), Koreanisch (ko), Spanisch (es), Französisch (fr), Russisch (ru), Portugiesisch (pt)."
          },
          {
            "title": "Automatische Erkennung der Systemsprache",
            "desc": "Passt sich automatisch an Ihre Windows-Sprache an."
          },
          {
            "title": "Dateinamen in reinem Englisch",
            "desc": "Dateien wie QuickLaunch_Backup_yyyyMMdd_HHmmss.reg vermeiden Kodierungsfehler."
          },
          {
            "title": "Sichere Dateifilter",
            "desc": "Exakt gepaarte Dateifilter verhindern Abstürze in Dialogfenstern."
          }
        ]
      },
      "actions": {
        "title": "6. 11 Integrierte Systemaktionen",
        "subtitle": "Praktische Schnellzugriffe für Windows-Verwaltung und Energieoptionen",
        "table": [
          {
            "id": "1",
            "name": "Systemsteuerung öffnen",
            "en": "Open Control Panel",
            "desc": "Öffnet die klassische Windows-Systemsteuerung"
          },
          {
            "id": "2",
            "name": "Task-Manager öffnen",
            "en": "Open Task Manager",
            "desc": "Startet direkt den Windows Task-Manager"
          },
          {
            "id": "3",
            "name": "Ausführen-Dialog",
            "en": "Run Dialog",
            "desc": "Öffnet das Ausführen-Fenster (Win+R)"
          },
          {
            "id": "4",
            "name": "Bildschirmschoner",
            "en": "Screen Saver",
            "desc": "Aktiviert sofort den aktuellen Bildschirmschoner"
          },
          {
            "id": "5",
            "name": "Computer sperren",
            "en": "Lock Workstation",
            "desc": "Sperrt sofort den Bildschirm (Win+L)"
          },
          {
            "id": "6",
            "name": "Abmelden",
            "en": "Log Off",
            "desc": "Meldet den aktuellen Benutzer ab"
          },
          {
            "id": "7",
            "name": "Herunterfahren",
            "en": "Shut Down",
            "desc": "Fährt das System ordnungsgemäß herunter"
          },
          {
            "id": "8",
            "name": "Neu starten",
            "en": "Restart",
            "desc": "Startet den Computer sauber neu"
          },
          {
            "id": "9",
            "name": "Energie sparen",
            "en": "Sleep",
            "desc": "Versetzt den PC in den stromsparenden Standby-Modus"
          },
          {
            "id": "10",
            "name": "Ruhezustand",
            "en": "Hibernate",
            "desc": "Speichert den RAM auf die Festplatte und schaltet den PC ab"
          },
          {
            "id": "11",
            "name": "Bildschirm ausschalten (Monitor deaktivieren)",
            "en": "Turn Off Monitor",
            "desc": "Schaltet die Monitore sofort energiesparend aus (Mausbewegung schaltet sie wieder ein)"
          }
        ]
      },
      "faq": {
        "title": "7. Tastenkombinationen & Häufige Fragen (FAQ)",
        "subtitle": "Wichtige Hotkeys und Tipps zur Fehlerbehebung",
        "hotkeys": [
          {
            "key": "F1",
            "desc": "Öffnet diese mehrsprachige Dokumentation"
          },
          {
            "key": "Strg + Tab",
            "desc": "Wechselt zur nächsten Gruppe"
          },
          {
            "key": "Strg + Umschalt + Tab",
            "desc": "Wechselt zur vorherigen Gruppe"
          },
          {
            "key": "Strg + Mausrad",
            "desc": "Skaliert die Oberfläche von 50% bis 200%"
          },
          {
            "key": "Esc",
            "desc": "Bricht Aktionen ab oder schließt Dialoge"
          },
          {
            "key": "Alt + Klick",
            "desc": "Öffnet die Eigenschaften des Feldes"
          }
        ],
        "faqs": [
          {
            "q": "Wie aktiviere ich den Autostart?",
            "a": "Aktivieren Sie 'Mit Windows starten' unter Einstellungen -> Allgemein."
          },
          {
            "q": "Warum starten manche Admin-Programme nicht?",
            "a": "Aktivieren Sie 'Als Administrator ausführen' in den Schaltflächeneigenschaften."
          },
          {
            "q": "Wie übernehme ich alte Einstellungen?",
            "a": "Alte Daten aus SoftwareTurboLaunch werden beim ersten Start automatisch migriert."
          }
        ]
      }
    }
  }
};

// HTML Template builder
function buildHtml() {
  const defaultLang = "zh-CN";
  return `<!DOCTYPE html>
<html lang="zh-CN" data-theme="dark">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title id="docTitle">QuickLaunch Win11 - 用户帮助文档与使用指南</title>
    <style>
        :root {
            --bg-color: #0f172a;
            --card-bg: rgba(30, 41, 59, 0.75);
            --card-hover: rgba(51, 65, 85, 0.85);
            --sidebar-bg: #1e293b;
            --text-primary: #f8fafc;
            --text-secondary: #94a3b8;
            --accent: #3b82f6;
            --accent-hover: #2563eb;
            --border-color: rgba(255, 255, 255, 0.1);
            --code-bg: #090d16;
            --tag-bg: rgba(59, 130, 246, 0.18);
            --badge-bg: #1d4ed8;
            --shadow: 0 10px 25px -5px rgba(0, 0, 0, 0.3), 0 8px 10px -6px rgba(0, 0, 0, 0.3);
        }
        [data-theme="light"] {
            --bg-color: #f1f5f9;
            --card-bg: rgba(255, 255, 255, 0.88);
            --card-hover: rgba(248, 250, 252, 0.98);
            --sidebar-bg: #ffffff;
            --text-primary: #0f172a;
            --text-secondary: #475569;
            --accent: #2563eb;
            --accent-hover: #1d4ed8;
            --border-color: rgba(0, 0, 0, 0.1);
            --code-bg: #e2e8f0;
            --tag-bg: rgba(37, 99, 235, 0.12);
            --badge-bg: #2563eb;
            --shadow: 0 10px 25px -5px rgba(0, 0, 0, 0.08), 0 8px 10px -6px rgba(0, 0, 0, 0.04);
        }
        * { box-sizing: border-box; margin: 0; padding: 0; }
        html { scroll-behavior: smooth; }
        body {
            font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif;
            background-color: var(--bg-color);
            color: var(--text-primary);
            line-height: 1.65;
            display: flex;
            min-height: 100vh;
            transition: background-color 0.25s ease, color 0.25s ease;
        }

        /* Sidebar Navigation */
        .sidebar {
            width: 320px;
            background-color: var(--sidebar-bg);
            border-right: 1px solid var(--border-color);
            padding: 24px 18px;
            position: fixed;
            top: 0;
            bottom: 0;
            left: 0;
            overflow-y: auto;
            z-index: 100;
            display: flex;
            flex-direction: column;
            backdrop-filter: blur(20px);
            box-shadow: var(--shadow);
            transition: background-color 0.25s ease;
        }
        .brand {
            display: flex;
            align-items: center;
            gap: 12px;
            margin-bottom: 20px;
            padding-bottom: 16px;
            border-bottom: 1px solid var(--border-color);
        }
        .brand .logo {
            font-size: 28px;
            line-height: 1;
        }
        .brand-text h1 {
            font-size: 18px;
            font-weight: 700;
            letter-spacing: -0.3px;
        }
        .brand-text .badge {
            display: inline-block;
            font-size: 11px;
            font-weight: 600;
            background-color: var(--badge-bg);
            color: #fff;
            padding: 2px 8px;
            border-radius: 999px;
            margin-top: 3px;
        }

        /* Search input in sidebar */
        .search-box {
            margin-bottom: 20px;
            position: relative;
        }
        .search-input {
            width: 100%;
            padding: 9px 12px 9px 34px;
            border-radius: 8px;
            border: 1px solid var(--border-color);
            background: var(--code-bg);
            color: var(--text-primary);
            font-size: 13px;
            outline: none;
            transition: border-color 0.2s ease, box-shadow 0.2s ease;
        }
        .search-input:focus {
            border-color: var(--accent);
            box-shadow: 0 0 0 2px rgba(59, 130, 246, 0.25);
        }
        .search-icon {
            position: absolute;
            left: 11px;
            top: 50%;
            transform: translateY(-50%);
            font-size: 14px;
            color: var(--text-secondary);
            pointer-events: none;
        }

        /* Nav Links */
        .nav-title {
            font-size: 12px;
            font-weight: 700;
            text-transform: uppercase;
            letter-spacing: 0.8px;
            color: var(--text-secondary);
            margin-bottom: 10px;
            padding-left: 6px;
        }
        .nav-links {
            list-style: none;
            display: flex;
            flex-direction: column;
            gap: 4px;
            flex: 1;
        }
        .nav-link {
            display: flex;
            align-items: center;
            gap: 10px;
            padding: 10px 12px;
            border-radius: 8px;
            color: var(--text-secondary);
            text-decoration: none;
            font-size: 14px;
            font-weight: 500;
            transition: all 0.18s ease;
        }
        .nav-link:hover {
            color: var(--text-primary);
            background-color: var(--tag-bg);
        }
        .nav-link.active {
            color: #fff;
            background-color: var(--accent);
            font-weight: 600;
        }

        /* Main Content */
        .main-content {
            margin-left: 320px;
            flex: 1;
            padding: 36px 48px 60px;
            max-width: 1100px;
        }

        /* Top Bar */
        .top-bar {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 32px;
            padding-bottom: 16px;
            border-bottom: 1px solid var(--border-color);
            gap: 16px;
            flex-wrap: wrap;
        }
        .top-bar .subtitle {
            font-size: 14px;
            color: var(--text-secondary);
            font-weight: 500;
        }
        .top-controls {
            display: flex;
            align-items: center;
            gap: 12px;
        }
        .lang-select {
            padding: 8px 14px;
            border-radius: 8px;
            background-color: var(--card-bg);
            color: var(--text-primary);
            border: 1px solid var(--border-color);
            font-size: 13px;
            font-weight: 600;
            cursor: pointer;
            outline: none;
            transition: border-color 0.2s ease;
        }
        .lang-select:hover, .lang-select:focus {
            border-color: var(--accent);
        }
        .theme-btn {
            background-color: var(--card-bg);
            border: 1px solid var(--border-color);
            color: var(--text-primary);
            padding: 8px 12px;
            border-radius: 8px;
            cursor: pointer;
            font-size: 15px;
            display: flex;
            align-items: center;
            justify-content: center;
            transition: background-color 0.2s, border-color 0.2s;
        }
        .theme-btn:hover {
            border-color: var(--accent);
            background-color: var(--tag-bg);
        }

        /* Section & Cards */
        section {
            margin-bottom: 48px;
            scroll-margin-top: 24px;
        }
        .section-header {
            margin-bottom: 20px;
        }
        .section-header h2 {
            font-size: 24px;
            font-weight: 700;
            color: var(--text-primary);
            display: flex;
            align-items: center;
            gap: 10px;
        }
        .section-header p {
            color: var(--text-secondary);
            font-size: 14px;
            margin-top: 4px;
        }

        .card {
            background-color: var(--card-bg);
            border: 1px solid var(--border-color);
            border-radius: 12px;
            padding: 22px 24px;
            margin-bottom: 16px;
            box-shadow: var(--shadow);
            backdrop-filter: blur(12px);
            transition: transform 0.18s ease, box-shadow 0.18s ease, border-color 0.18s ease;
        }
        .card:hover {
            border-color: var(--accent);
        }

        .grid-2 {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
            gap: 16px;
            margin-top: 16px;
        }
        .feature-box {
            background: var(--card-bg);
            border: 1px solid var(--border-color);
            border-radius: 10px;
            padding: 18px 20px;
            transition: transform 0.2s ease, border-color 0.2s ease;
        }
        .feature-box:hover {
            border-color: var(--accent);
            transform: translateY(-2px);
        }
        .feature-box .icon {
            font-size: 24px;
            margin-bottom: 8px;
        }
        .feature-box h4 {
            font-size: 16px;
            font-weight: 600;
            margin-bottom: 6px;
            color: var(--text-primary);
        }
        .feature-box p {
            font-size: 13px;
            color: var(--text-secondary);
            line-height: 1.55;
        }

        /* Step / List Items */
        .item-row {
            display: flex;
            gap: 14px;
            align-items: flex-start;
            padding: 12px 0;
            border-bottom: 1px solid var(--border-color);
        }
        .item-row:last-child { border-bottom: none; }
        .item-badge {
            display: inline-block;
            background: var(--tag-bg);
            color: var(--accent);
            font-weight: 700;
            font-size: 11px;
            padding: 4px 10px;
            border-radius: 6px;
            min-width: 60px;
            text-align: center;
            flex-shrink: 0;
        }
        .item-body h4 {
            font-size: 15px;
            font-weight: 600;
            margin-bottom: 3px;
        }
        .item-body p {
            font-size: 13px;
            color: var(--text-secondary);
        }

        /* Table */
        .table-wrap {
            overflow-x: auto;
            margin-top: 12px;
            border-radius: 8px;
            border: 1px solid var(--border-color);
        }
        table {
            width: 100%;
            border-collapse: collapse;
            text-align: left;
            font-size: 13px;
        }
        th, td {
            padding: 12px 16px;
            border-bottom: 1px solid var(--border-color);
        }
        th {
            background-color: var(--tag-bg);
            color: var(--text-primary);
            font-weight: 600;
        }
        tr:last-child td { border-bottom: none; }
        tr:hover td { background-color: var(--tag-bg); }
        .kbd {
            display: inline-block;
            background-color: var(--code-bg);
            border: 1px solid var(--border-color);
            padding: 3px 8px;
            border-radius: 5px;
            font-family: monospace;
            font-weight: 600;
            font-size: 12px;
            color: var(--accent);
        }

        /* Footer */
        footer {
            margin-top: 60px;
            padding-top: 20px;
            border-top: 1px solid var(--border-color);
            text-align: center;
            font-size: 13px;
            color: var(--text-secondary);
        }

        /* Responsive */
        @media (max-width: 860px) {
            body { flex-direction: column; }
            .sidebar {
                width: 100%;
                position: relative;
                border-right: none;
                border-bottom: 1px solid var(--border-color);
            }
            .main-content { margin-left: 0; padding: 20px; }
        }
    </style>
</head>
<body>
    <!-- Sidebar -->
    <aside class="sidebar">
        <div class="brand">
            <span class="logo">🚀</span>
            <div class="brand-text">
                <h1 id="brandName">QuickLaunch Win11</h1>
                <span class="badge" id="brandBadge">v2.0 官方文档</span>
            </div>
        </div>

        <div class="search-box">
            <span class="search-icon">🔍</span>
            <input type="text" id="searchInput" class="search-input" placeholder="搜索功能、热键、操作..." oninput="onSearch(this.value)" />
        </div>

        <div class="nav-title" id="navTitle">快速导航</div>
        <ul class="nav-links" id="navLinks">
            <!-- Dynamically populated by JS -->
        </ul>
    </aside>

    <!-- Main Content -->
    <main class="main-content">
        <!-- Top Bar -->
        <div class="top-bar">
            <div class="subtitle" id="topSubtitle">Windows 11 现代化桌面超级工具栏与极速启动器</div>
            <div class="top-controls">
                <select id="langSelect" class="lang-select" onchange="onLanguageChange(this.value)">
                    <option value="zh-CN">🇨🇳 简体中文 (Simplified Chinese)</option>
                    <option value="zh-TW">🇭🇰 繁體中文 (Traditional Chinese)</option>
                    <option value="en">🇺🇸 English (US)</option>
                    <option value="ja">🇯🇵 日本語 (Japanese)</option>
                    <option value="ko">🇰🇷 한국어 (Korean)</option>
                    <option value="es">🇪🇸 Español (Spanish)</option>
                    <option value="fr">🇫🇷 Français (French)</option>
                    <option value="ru">🇷🇺 Русский (Russian)</option>
                    <option value="pt">🇵🇹 Português (Portuguese)</option>
                    <option value="de">🇩🇪 Deutsch (German)</option>
                </select>
                <button class="theme-btn" id="themeBtn" onclick="toggleTheme()" title="切换深浅主题">🌓</button>
            </div>
        </div>

        <!-- Rendered Sections Container -->
        <div id="sectionsContainer">
            <!-- Rendered via JS -->
        </div>

        <footer id="footerText">
            © 2026 QuickLaunch Win11 项目组. 兼容经典版本配置与备份. 原生 64 位高性能构建.
        </footer>
    </main>

    <script>
        const docData = ` + JSON.stringify(docData) + `;

        let currentLang = 'zh-CN';

        // Detect initial language from localStorage or navigator.language
        function detectInitialLanguage() {
            const saved = localStorage.getItem('quicklaunch_help_lang');
            if (saved && docData[saved]) return saved;

            const navLang = (navigator.language || navigator.userLanguage || '').toLowerCase();
            if (navLang.startsWith('zh-tw') || navLang.startsWith('zh-hk')) return 'zh-TW';
            if (navLang.startsWith('zh')) return 'zh-CN';
            if (navLang.startsWith('ja')) return 'ja';
            if (navLang.startsWith('ko')) return 'ko';
            if (navLang.startsWith('es')) return 'es';
            if (navLang.startsWith('fr')) return 'fr';
            if (navLang.startsWith('ru')) return 'ru';
            if (navLang.startsWith('pt')) return 'pt';
            if (navLang.startsWith('de')) return 'de';
            return 'en';
        }

        function renderPage(lang) {
            currentLang = lang;
            const data = docData[lang] || docData['en'];

            // Meta & Headers
            document.title = data.meta.pageTitle;
            document.getElementById('docTitle').innerText = data.meta.pageTitle;
            document.getElementById('brandName').innerText = data.meta.brand;
            document.getElementById('brandBadge').innerText = data.meta.badge;
            document.getElementById('topSubtitle').innerText = data.meta.subtitle;
            document.getElementById('navTitle').innerText = data.meta.navTitle;
            document.getElementById('searchInput').placeholder = data.meta.searchPlaceholder;
            document.getElementById('footerText').innerText = data.meta.footer;
            document.getElementById('langSelect').value = lang;

            // Nav Links
            const navEl = document.getElementById('navLinks');
            navEl.innerHTML = data.nav.map(n => `
                <li>
                    <a href="#${n.id}" class="nav-link" id="nav-${n.id}" onclick="onNavClick('${n.id}')">
                        <span>${n.icon}</span>
                        <span>${n.title}</span>
                    </a>
                </li>
            `).join('');

            // Render Sections
            const container = document.getElementById('sectionsContainer');
            const sec = data.sections;
            let html = '';

            // Section 1: Intro
            html += `
                <section id="intro">
                    <div class="section-header">
                        <h2>🚀 ${sec.intro.title}</h2>
                        <p>${sec.intro.subtitle}</p>
                    </div>
                    <div class="card">
                        <p style="font-size: 15px; margin-bottom: 12px;">${sec.intro.desc}</p>
                        <div class="grid-2">
                            ${sec.intro.cards.map(c => `
                                <div class="feature-box">
                                    <div class="icon">${c.icon}</div>
                                    <h4>${c.title}</h4>
                                    <p>${c.desc}</p>
                                </div>
                            `).join('')}
                        </div>
                    </div>
                </section>
            `;

            // Section 2: Gestures
            html += `
                <section id="gestures">
                    <div class="section-header">
                        <h2>🖱️ ${sec.gestures.title}</h2>
                        <p>${sec.gestures.subtitle}</p>
                    </div>
                    <div class="card">
                        ${sec.gestures.items.map(it => `
                            <div class="item-row">
                                <span class="item-badge">${it.badge}</span>
                                <div class="item-body">
                                    <h4>${it.title}</h4>
                                    <p>${it.desc}</p>
                                </div>
                            </div>
                        `).join('')}
                    </div>
                </section>
            `;

            // Section 3: Inhibit & Safety
            html += `
                <section id="inhibit">
                    <div class="section-header">
                        <h2>🛡️ ${sec.inhibit.title}</h2>
                        <p>${sec.inhibit.subtitle}</p>
                    </div>
                    <div class="card">
                        ${sec.inhibit.items.map(it => `
                            <div class="item-row">
                                <span class="item-badge">${it.badge}</span>
                                <div class="item-body">
                                    <h4>${it.title}</h4>
                                    <p>${it.desc}</p>
                                </div>
                            </div>
                        `).join('')}
                    </div>
                </section>
            `;

            // Section 4: Preferences (8 Tabs)
            html += `
                <section id="prefs">
                    <div class="section-header">
                        <h2>⚙️ ${sec.prefs.title}</h2>
                        <p>${sec.prefs.subtitle}</p>
                    </div>
                    <div class="card">
                        <div class="grid-2">
                            ${sec.prefs.tabs.map((tb, idx) => `
                                <div class="feature-box">
                                    <div class="icon">🏷️</div>
                                    <h4>${tb.name}</h4>
                                    <p>${tb.desc}</p>
                                </div>
                            `).join('')}
                        </div>
                    </div>
                </section>
            `;

            // Section 5: i18n & Pure English Backup
            html += `
                <section id="i18n">
                    <div class="section-header">
                        <h2>🌐 ${sec.i18n.title}</h2>
                        <p>${sec.i18n.subtitle}</p>
                    </div>
                    <div class="card">
                        <p style="font-size: 14px; margin-bottom: 14px;">${sec.i18n.desc}</p>
                        ${sec.i18n.rules.map(r => `
                            <div class="item-row">
                                <span class="item-badge" style="min-width: 70px;">i18n</span>
                                <div class="item-body">
                                    <h4>${r.title}</h4>
                                    <p>${r.desc}</p>
                                </div>
                            </div>
                        `).join('')}
                    </div>
                </section>
            `;

            // Section 6: 11 System Actions
            html += `
                <section id="actions">
                    <div class="section-header">
                        <h2>⚡ ${sec.actions.title}</h2>
                        <p>${sec.actions.subtitle}</p>
                    </div>
                    <div class="card">
                        <div class="table-wrap">
                            <table>
                                <thead>
                                    <tr>
                                        <th style="width: 50px;">#</th>
                                        <th style="width: 200px;">Action Name</th>
                                        <th>Description</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    ${sec.actions.table.map(row => `
                                        <tr>
                                            <td><span class="kbd">${row.id}</span></td>
                                            <td><strong>${row.name}</strong></td>
                                            <td style="color: var(--text-secondary);">${row.desc}</td>
                                        </tr>
                                    `).join('')}
                                </tbody>
                            </table>
                        </div>
                    </div>
                </section>
            `;

            // Section 7: FAQ & Hotkeys
            html += `
                <section id="faq">
                    <div class="section-header">
                        <h2>❓ ${sec.faq.title}</h2>
                        <p>${sec.faq.subtitle}</p>
                    </div>
                    <div class="card" style="margin-bottom: 16px;">
                        <div class="table-wrap">
                            <table>
                                <thead>
                                    <tr>
                                        <th style="width: 180px;">Hotkey</th>
                                        <th>Function</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    ${sec.faq.hotkeys.map(h => `
                                        <tr>
                                            <td><span class="kbd">${h.key}</span></td>
                                            <td>${h.desc}</td>
                                        </tr>
                                    `).join('')}
                                </tbody>
                            </table>
                        </div>
                    </div>
                    <div class="card">
                        ${sec.faq.faqs.map(f => `
                            <div style="margin-bottom: 16px;">
                                <h4 style="color: var(--accent); margin-bottom: 4px;">${f.q}</h4>
                                <p style="color: var(--text-secondary); font-size: 13px;">${f.a}</p>
                            </div>
                        `).join('')}
                    </div>
                </section>
            `;

            container.innerHTML = html;
            updateActiveNav();
        }

        function onLanguageChange(lang) {
            localStorage.setItem('quicklaunch_help_lang', lang);
            renderPage(lang);
        }

        function toggleTheme() {
            const current = document.documentElement.getAttribute('data-theme') || 'dark';
            const next = current === 'dark' ? 'light' : 'dark';
            document.documentElement.setAttribute('data-theme', next);
            localStorage.setItem('quicklaunch_help_theme', next);
        }

        function onSearch(query) {
            const q = query.trim().toLowerCase();
            const sections = document.querySelectorAll('#sectionsContainer section');
            sections.forEach(sec => {
                if (!q) {
                    sec.style.display = '';
                    return;
                }
                const text = sec.innerText.toLowerCase();
                sec.style.display = text.includes(q) ? '' : 'none';
            });
        }

        function onNavClick(id) {
            document.querySelectorAll('.nav-link').forEach(a => a.classList.remove('active'));
            const target = document.getElementById('nav-' + id);
            if (target) target.classList.add('active');
        }

        function updateActiveNav() {
            const sections = document.querySelectorAll('#sectionsContainer section');
            let current = '';
            sections.forEach(sec => {
                const top = sec.getBoundingClientRect().top;
                if (top <= 120) current = sec.id;
            });
            if (current) {
                document.querySelectorAll('.nav-link').forEach(a => a.classList.remove('active'));
                const activeEl = document.getElementById('nav-' + current);
                if (activeEl) activeEl.classList.add('active');
            }
        }

        window.addEventListener('scroll', updateActiveNav);

        // Init
        document.addEventListener('DOMContentLoaded', () => {
            const savedTheme = localStorage.getItem('quicklaunch_help_theme');
            if (savedTheme) document.documentElement.setAttribute('data-theme', savedTheme);
            const initialLang = detectInitialLanguage();
            renderPage(initialLang);
        });
    </script>
</body>
</html>`;
}

const htmlContent = buildHtml();

// Write to both workspace and deploy directory
const targetPaths = [
  path.join(__dirname, "Help.html"),
  path.join("D:/Application/QuickLaunch", "Help.html")
];

for (const tp of targetPaths) {
  fs.writeFileSync(tp, htmlContent, 'utf8');
  console.log("Written Help.html to:", tp, "Size:", htmlContent.length, "bytes");
}
