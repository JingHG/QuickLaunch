@echo off
chcp 65001 >nul
title QuickLaunch 一键自动化发布工具
cd /d "%~dp0"

echo [QuickLaunch] 正在启动一键自动化发布流程...
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0publish.ps1" %*

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo [ERROR] 发布流程遇到错误，退出代码: %ERRORLEVEL%
) else (
    echo.
    echo [SUCCESS] 自动化发布流程全部完成！
)
pause