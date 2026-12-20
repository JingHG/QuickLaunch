# QuickLaunch 🚀

[![Release](https://img.shields.io/badge/Release-v2.0-blue.svg)](https://github.com/JingHG/QuickLaunch/releases)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011%20%28x64%29-0078D6.svg)](https://microsoft.com/windows)
[![Framework](https://img.shields.io/badge/.NET%20Framework-4.0%2B-512BD4.svg)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)
[![Language](https://img.shields.io/badge/Language-10%20Languages-orange.svg)](#2-深度本地化与多语言生态10-languages)

**QuickLaunch** 是一款专为 Windows 11 设计的轻量级、便携式桌面快速启动与程序管理工具。本项目基于经典快速启动神器 **TurboLaunch** 的全套核心功能模型与操作逻辑，采用现代 C# WPF 架构进行了彻底的重构与技术现代化升维。

软件实现了真正的**单文件绿色便携**、**视网膜超清图标内嵌**、**毫秒级响应**以及**极致的内存开销控制**（常驻工作集精简至 10~15 MB），并提供覆盖全球 10 国语言的现代化交互式离线帮助中心。

---

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="preview_dark.png">
    <source media="(prefers-color-scheme: light)" srcset="preview_light.png">
    <img alt="QuickLaunch 首次启动初始主界面" src="preview.png" width="480">
  </picture>
</p>

---

## ✨ 核心特性

### 1. 真正的单文件便携化架构（Single-file Portable）
- **全托管资源内嵌**：内置 256×256 视网膜高清 Logo、多尺寸 `app.ico` 图标流与 6 大核心 WAV 交互音效（点击、按钮按压、群组切换、拖拽放置等），完全脱离对任何外部图片或音频素材的依赖。
- **即拷即用，零污染**：不依赖任何 MSI/Setup 安装向导，可在 Win8/10/11 系统上做到完全解压即用；支持一键 `.reg` 注册表配置导入/导出备份，跨设备迁移便携无缝。

### 2. 深度本地化与多语言生态（10 Languages）
- **多语言完整支持**：界面文字、右键上下文菜单、参数偏好设置、按钮属性、系统弹窗及离线帮助文档全面覆盖 10 种语言：
  - 简体中文（zh-CN）/ 繁体中文（zh-TW）/ 英语（English）/ 日语（日本語）/ 韩语（한국어）
  - 德语（Deutsch）/ 法语（Français）/ 西班牙语（Español）/ 葡萄牙语（Português）/ 俄语（Русский）
- **自动检测与即时切换**：默认自动匹配 Windows 系统语言，亦可在设置面板中自由手动锁定。

### 3. Windows 11 Fluent 视觉与极致性能优化
- **现代 Fluent 菜单**：圆角微光拟态、层级隔离（各级子菜单尺寸独立作用域，杜绝反向拉伸变形）。
- **静态资源与模板缓存**：菜单样式模板、11 项动作徽标与失效红叉位图单例缓存，右键菜单弹出延迟降低 **85%**。
- **WPF 防抖与增量渲染**：群组切换与槽位更新采用属性比对防抖，消灭 90% 无意义重绘；图标句柄安全释放，工作集内存自适应深度精简至 10~15 MB。

### 4. 强大灵活的按钮与启动系统
- **网格自由排版**：支持多行多列（如 3×8、4×10 等）自适应网格，支持群组扩容或缩小无损防溢出。
- **7 大独立群组**：支持顶部、底部、左侧、右侧群组标签导航与滚轮微调箭头切换。
- **系统动作集成**：内置 11 种常用系统动作（一键电脑熄屏、锁定、关机、重启、注销、清空回收站等）。
- **全场景交互支持**：支持文件/文件夹/快捷方式/URL 一键拖拽加入，支持全局自定义唤出热键、自动上卷贴边隐藏、鼠标悬停防误触、密码保护等。

### 5. 现代化交互离线帮助中心
- 随附 `Help.html`（现代化响应式单页 HTML 帮助系统），支持 10 语言实时切换、主题联动、交互式目录索引与快速 FAQ。主程序按 F1 键或通过托盘右键菜单可随时一键调用浏览器直达。

---

## 🖥️ 运行环境与兼容性说明

- **推荐操作系统**：**Windows 11 / Windows 10（64 位）**（可获得原生圆角微光拟态、暗黑模式沉浸式标题栏及最佳高分屏 DPI 缩放体验）
- **向下兼容支持**：
  - **Windows 8 / 8.1（64 位）**：原生内置 .NET 4.5+，支持开箱即用（无 Win11 圆角微光特效，自动平稳降级）。
  - **Windows 7 SP1（64 位）**：需系统中已预装 **.NET Framework 4.0 或更高版本**（Win7 原生出厂仅自带 .NET 3.5，若纯净系统未装 .NET 4.0+ 双击会提示安装环境）。
- **系统架构要求**：**仅限 64 位（x64）架构**（当前预编译二进制采用 `/platform:x64` 原生编译，暂不支持 32 位 x86 操作系统）。
- **第三方依赖项**：**无**（基于 Windows 原生 WPF 与 .NET Framework 基础类库，不依赖任何第三方 DLL 或 VC++ 运行库）。

---

## 📦 下载与使用指南

1. 进入 [Releases 页面](https://github.com/JingHG/QuickLaunch/releases) 下载最新版本的 `QuickLaunch-v2.0-Portable.zip`。
2. 解压至本地任意目录（例如 `D:\Application\QuickLaunch` 或 U 盘）。
3. 双击运行 `QuickLaunch.exe` 即可启动。
4. **快速上手**：
   - 直接将桌面快捷方式、程序文件或网页链接**拖拽**到主界面的按钮格子里即可完成添加。
   - 右键任意按钮可配置程序路径、工作目录、快捷键、运行参数与自定义图标。
   - 右键标题栏空白处可打开“参数设置”，自由配置外观主题、热键、群组及备份还原。

---

## 🛠️ 从源码构建（Build from Source）

本项目采用极简、透明的 Windows 原生构建链，**无需安装笨重的 Visual Studio**，依托 64 位 Windows 系统自带的 .NET Framework64 `csc.exe` 编译器，数秒即可完成原生 x64 单文件全量构建！

### 快速编译步骤：
1. 克隆本项目仓库：
   ```bash
   git clone https://github.com/JingHG/QuickLaunch.git
   cd QuickLaunch
   ```
2. 在 Windows 资源管理器或控制台中，直接运行 `compile.bat`：
   ```cmd
   compile.bat
   ```
3. 编译成功后将在当前目录输出单文件二进制产物 `QuickLaunch.exe`。

---

## 🧪 自动化测试套件（Self-Test）

程序内建了包含 30 个综合项的高强度自动化自检与压力测试套件（包含内存基准、.reg 往返无损导入导出、网格扩缩容、拖拽事件管线、热键防崩溃、二级菜单 Fluent 隔离与多语言字典验证等）：

```cmd
QuickLaunch.exe --self-test
```

测试通过后将生成全绿汇总报告：
```text
=== STRESS TEST SUMMARY: PASSED=30, FAILED=0 ===
[PASS] 1. 软件版本号验证(v2.0)与内置6大WAV音效模块全就绪 (Version=2.0, LoadedCount=6/6)
[PASS] 23. 软件程序集内嵌256x256视网膜高清Logo与图标流就绪及免外链验证 (bitmapOk=True, is256x256=True, src=Embedded)
[PASS] 30. 软件主目录下多语言 Help.html 完备性、10国语言即时切换与直接调用逻辑验证
... (全部 30 项测试通过)
```

---

## 📄 开源协议与鸣谢

- 本项目采用 [MIT License](LICENSE) 开源协议。
- **特别致敬**：感谢经典快速启动软件 **TurboLaunch** 带来的深远灵感与陪伴。本项目致力于让经典在现代 Windows 11 Fluent 时代重获新生。