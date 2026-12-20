@echo off
cd /d "%~dp0"
set FRAMEWORK=C:\Windows\Microsoft.NET\Framework64\v4.0.30319
set WPF=%FRAMEWORK%\WPF

%FRAMEWORK%\csc.exe /target:winexe /platform:x64 /optimize+ /warn:0 ^
  /win32icon:app.ico ^
  /resource:logo256.png,logo256.png ^
  /resource:app.ico,app.ico ^
  /resource:WAVE_BUTTON.wav,WAVE_BUTTON.wav ^
  /resource:WAVE_CLICK.wav,WAVE_CLICK.wav ^
  /resource:WAVE_CONNECT.wav,WAVE_CONNECT.wav ^
  /resource:WAVE_DISCONNECT.wav,WAVE_DISCONNECT.wav ^
  /resource:WAVE_DROP.wav,WAVE_DROP.wav ^
  /resource:WAVE_GROUP.wav,WAVE_GROUP.wav ^
  /r:"%WPF%\PresentationCore.dll" ^
  /r:"%WPF%\PresentationFramework.dll" ^
  /r:"%WPF%\WindowsBase.dll" ^
  /r:"%FRAMEWORK%\System.Xaml.dll" ^
  /r:"%FRAMEWORK%\System.dll" ^
  /r:"%FRAMEWORK%\System.Core.dll" ^
  /r:"%FRAMEWORK%\System.Drawing.dll" ^
  /r:"%FRAMEWORK%\System.Windows.Forms.dll" ^
  /r:"%FRAMEWORK%\System.Xml.dll" ^
  /r:"%FRAMEWORK%\System.Xml.Linq.dll" ^
  /r:"%FRAMEWORK%\System.Data.dll" ^
  /r:"%FRAMEWORK%\System.Data.DataSetExtensions.dll" ^
  /out:QuickLaunch.exe ^
  ModelsAndConfig.cs Dialogs.cs MainWindowAndProgram.cs

if %ERRORLEVEL% EQU 0 (
  echo COMPILE_OK: QuickLaunch.exe built successfully.
  if defined QUICKLAUNCH_DEPLOY_DIR (
    if exist "%QUICKLAUNCH_DEPLOY_DIR%" (
      copy /y QuickLaunch.exe "%QUICKLAUNCH_DEPLOY_DIR%\QuickLaunch.exe" >nul
      copy /y Help.html "%QUICKLAUNCH_DEPLOY_DIR%\Help.html" >nul
      echo Deployed to %QUICKLAUNCH_DEPLOY_DIR%
    )
  )
) else (
  echo COMPILE_FAILED
)
