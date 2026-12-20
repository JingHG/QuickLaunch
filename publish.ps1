# QuickLaunch automated build, test and publish script
[CmdletBinding()]
param(
    [string]$RepoUrl = '',
    [string]$Version = 'v2.0',
    [switch]$SkipPush = $false
)

$ErrorActionPreference = 'Stop'
$rootDir = $PSScriptRoot
Set-Location $rootDir

Write-Host '==========================================================' -ForegroundColor Cyan
Write-Host "   QuickLaunch $Version 一键自动化发布工具箱" -ForegroundColor Cyan
Write-Host '==========================================================' -ForegroundColor Cyan

# 1. 自动化编译验证
Write-Host ''
Write-Host '[1/6] 正在执行全量静态编译 (compile.bat)...' -ForegroundColor Yellow
& cmd.exe /c compile.bat
if ($LASTEXITCODE -ne 0) {
    Write-Error '编译失败，返回非零退出代码！'
    exit 1
}
if (-not (Test-Path 'QuickLaunch.exe')) {
    Write-Error '未检测到生成的 QuickLaunch.exe！'
    exit 1
}
Write-Host '  -> 编译通过！QuickLaunch.exe 成功生成。' -ForegroundColor Green

# 2. 自动化质量自检门禁 (30 项 Self-Test)
Write-Host ''
Write-Host '[2/6] 正在执行 30 项严苛自动化回归测试套件 (--self-test)...' -ForegroundColor Yellow
& .\QuickLaunch.exe --self-test
if ($LASTEXITCODE -ne 0) {
    Write-Error '自动化测试未全部通过！'
    exit 1
}
Write-Host '  -> 30 项自动化自检 100% 通过！质量门禁校验成功。' -ForegroundColor Green

# 3. 重新打包便携版 Release 资产
Write-Host ''
Write-Host '[3/6] 正在构建本地便携版资产 (release/QuickLaunch-$Version-Portable.zip)...' -ForegroundColor Yellow
if (-not (Test-Path 'release')) {
    New-Item -ItemType Directory -Path 'release' | Out-Null
}

$zipPath = "release\QuickLaunch-$Version-Portable.zip"
if (Test-Path $zipPath) {
    Remove-Item -Path $zipPath -Force
}

Compress-Archive -Path 'QuickLaunch.exe', 'Help.html', 'LICENSE' -DestinationPath $zipPath -Force
$zipItem = Get-Item $zipPath
$zipSizeKb = [math]::Round($zipItem.Length / 1024, 1)

$hashExe = (Get-FileHash 'QuickLaunch.exe' -Algorithm SHA256).Hash
$hashHelp = (Get-FileHash 'Help.html' -Algorithm SHA256).Hash
$hashZip = (Get-FileHash $zipPath -Algorithm SHA256).Hash

Write-Host "  -> 便携包大小: $zipSizeKb KB" -ForegroundColor Green
Write-Host "  -> 便携包 SHA-256: $hashZip" -ForegroundColor Gray

# 4. 同步更新发布说明中的哈希和文件大小
Write-Host ''
Write-Host '[4/6] 正在校准更新 release/RELEASE_NOTES_$Version.md...' -ForegroundColor Yellow
$notesFile = "release\RELEASE_NOTES_$Version.md"
if (Test-Path $notesFile) {
    $notes = Get-Content $notesFile -Raw -Encoding utf8
    $q = [char]96
    $codeZip = $q + $hashZip + $q
    $codeExe = $q + $hashExe + $q
    $codeHelp = $q + $hashHelp + $q
    $notes = [regex]::Replace($notes, '(?<=\| )(`?[A-Fa-f0-9]{64}`?)(?= \|\r?\n\| `QuickLaunch\.exe`)', $codeZip)
    $notes = [regex]::Replace($notes, '(?<=\| )(`?[A-Fa-f0-9]{64}`?)(?= \|\r?\n\| `Help\.html`)', $codeExe)
    $notes = [regex]::Replace($notes, '(?<=\| )(`?[A-Fa-f0-9]{64}`?)(?= \|\r?\n---)', $codeHelp)
    [System.IO.File]::WriteAllText((Resolve-Path $notesFile).Path, $notes, [System.Text.Encoding]::UTF8)
    Write-Host '  -> 发布日志哈希已精确校准更新。' -ForegroundColor Green
}

# 5. Git 仓库同步与打标
Write-Host ''
Write-Host '[5/6] 正在同步本地 Git 提交与发布标签 ($Version)...' -ForegroundColor Yellow
$git = 'git'
if (Get-Command 'git' -ErrorAction SilentlyContinue) {
    $git = 'git'
} elseif (Test-Path "$env:LOCALAPPDATA\Programs\Git\cmd\git.exe") {
    $git = "$env:LOCALAPPDATA\Programs\Git\cmd\git.exe"
} elseif (Test-Path "$env:ProgramFiles\Git\cmd\git.exe") {
    $git = "$env:ProgramFiles\Git\cmd\git.exe"
} elseif (Test-Path "${env:ProgramFiles(x86)}\Git\cmd\git.exe") {
    $git = "${env:ProgramFiles(x86)}\Git\cmd\git.exe"
}
& $git add -A
$status = & $git status --porcelain
if ($status) {
    & $git commit -m "chore(release): prepare assets and release notes for $Version"
    Write-Host '  -> 已完成本地最新改动提交。' -ForegroundColor Green
} else {
    Write-Host '  -> 本地工作区干净，无需重复提交。' -ForegroundColor Gray
}
$existingTag = & $git tag -l $Version
if ($existingTag) { & $git tag -d $Version | Out-Null }
& $git tag -a $Version -m "Release ${Version}: QuickLaunch Portable Edition (x64)"
Write-Host "  -> Git 标签 $Version 打标完成。" -ForegroundColor Green

# 6. 推送至 GitHub
Write-Host ''
Write-Host '[6/6] 检查远端仓库配置并准备推送...' -ForegroundColor Yellow
$hasOrigin = (& $git remote) -contains 'origin'
$currentRemote = if ($hasOrigin) { (& $git remote get-url origin).Trim() } else { $null }
if (-not $currentRemote) {
    if ([string]::IsNullOrWhiteSpace($RepoUrl)) {
        $defaultRepo = 'https://github.com/JingHG/QuickLaunch.git'
        Write-Host '当前未绑定 GitHub 远程仓库 (origin)。' -ForegroundColor Yellow
        Write-Host "默认仓库地址: $defaultRepo" -ForegroundColor Cyan
        if ($SkipPush) {
            $RepoUrl = $defaultRepo
        } else {
            $userInput = Read-Host '按回车键使用默认仓库，或粘贴您的 GitHub 仓库地址 (输入 S 跳过推送)'
            if ($userInput.Trim().ToUpper() -eq 'S') {
                $SkipPush = $true
            } elseif (-not [string]::IsNullOrWhiteSpace($userInput)) {
                $RepoUrl = $userInput.Trim()
            } else {
                $RepoUrl = $defaultRepo
            }
        }
    }
    if (-not $SkipPush) {
        Write-Host "正在添加远端仓库: $RepoUrl ..." -ForegroundColor Cyan
        & $git remote add origin $RepoUrl
        $currentRemote = $RepoUrl
    }
}
if ($SkipPush) {
    Write-Host ''
    Write-Host '已跳过推送到远端仓库。本地已完成编译、自检、打包与打标！' -ForegroundColor Yellow
} else {
    Write-Host "正在推送到远程仓库 origin (main 分支与 $Version 标签)..." -ForegroundColor Cyan
    
    # 探测本地代理端口，优先处理常见代理 (如 7897, 7890, 10808)
    $candidateProxy = $null
    foreach ($p in 7897, 7890, 10808, 10809, 1080) {
        $listening = Get-NetTCPConnection -LocalPort $p -State Listen -ErrorAction SilentlyContinue
        if ($listening) {
            $candidateProxy = "http://127.0.0.1:$p"
            break
        }
    }
    
    # 首次尝试直连推送
    & $git push -u origin main --tags --force
    $pushOk = ($LASTEXITCODE -eq 0)
    
    # 若直连失败且探测到本地代理，则自动使用代理智能重试
    if (-not $pushOk -and $candidateProxy) {
        Write-Host "直连 GitHub 超时，自动切换至检测到的本地代理 $candidateProxy 重试推送..." -ForegroundColor Yellow
        & $git -c "http.proxy=$candidateProxy" -c "https.proxy=$candidateProxy" push -u origin main --tags --force
        $pushOk = ($LASTEXITCODE -eq 0)
        if ($pushOk) {
            Write-Host "提示: 已通过代理 $candidateProxy 成功推送。建议执行 git config --global http.proxy $candidateProxy 固化设置。" -ForegroundColor Cyan
        }
    }
    
    if ($pushOk) {
        Write-Host ''
        Write-Host '  -> 推送成功！代码与版本标签已同步至 GitHub。' -ForegroundColor Green
        Write-Host ''
        Write-Host '提示: 项目已配置 .github/workflows/release.yml 自动化工作流。' -ForegroundColor Yellow
        Write-Host "推送标签 ($Version) 后，GitHub Actions 云端将自动触发构建并创建 Release 资产！" -ForegroundColor Yellow
        Write-Host '可在浏览器中访问以下地址查看仓库与发布页面：' -ForegroundColor Cyan
        $webUrl = $currentRemote -replace '\.git$', '' -replace '^git@github\.com:', 'https://github.com/'
        Write-Host "👉 $webUrl" -ForegroundColor White
        Write-Host "👉 $webUrl/releases" -ForegroundColor White
    } else {
        Write-Host ''
        Write-Host '[ERROR] 推送到 GitHub 失败！' -ForegroundColor Red
        Write-Host '主要可能原因：网络连接 GitHub (443端口) 受到限制，或尚未配置 Git 代理。' -ForegroundColor Yellow
        if ($candidateProxy) {
            Write-Host "请尝试在终端中执行以下命令为 Git 设置本地代理：" -ForegroundColor Cyan
            Write-Host "git config --global http.proxy $candidateProxy" -ForegroundColor White
            Write-Host "git config --global https.proxy $candidateProxy" -ForegroundColor White
        }
    }
}
Write-Host '==========================================================' -ForegroundColor Green
Write-Host "   QuickLaunch $Version 发布流程执行完毕！" -ForegroundColor Green
Write-Host '==========================================================' -ForegroundColor Green