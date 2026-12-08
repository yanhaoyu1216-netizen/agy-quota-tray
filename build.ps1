param([switch]$CompileOnly)

$ErrorActionPreference = 'Stop'
$dir = $PSScriptRoot
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $csc)) {
    $csc = 'C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe'
}
if (-not (Test-Path -LiteralPath $csc)) {
    throw "Cannot find .NET Framework 4 csc.exe"
}
$ico = Join-Path $dir 'app.ico'
$src = Join-Path $dir 'Program.cs'
$exe = Join-Path $dir 'AgyQuotaTray.exe'

# Stop existing instance if rebuilding
Get-Process -Name 'AgyQuotaTray' -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue

# 1. Generate multi-size icon
& (Join-Path $dir 'make-icon.ps1') -OutIco $ico

# 2. Compile WinForms tray executable
$cscArgs = @(
    '/nologo',
    '/target:winexe',
    '/utf8output',
    '/optimize+',
    "/win32icon:$ico",
    "/out:$exe",
    '/r:System.Windows.Forms.dll',
    '/r:System.Drawing.dll',
    '/r:System.Web.Extensions.dll',
    $src
)
foreach ($sheet in 'clawd_sheet.png', 'cloudling_sheet.png', 'byteghost_sheet.png') {
    $sheetPath = Join-Path $dir "pets\$sheet"
    if (Test-Path -LiteralPath $sheetPath -PathType Leaf) {
        $cscArgs += "/resource:$sheetPath,$sheet"
    } else {
        Write-Warning "Missing pet sheet: $sheet"
    }
}
& $csc @cscArgs
if ($LASTEXITCODE -ne 0) {
    throw "csc.exe failed with exit code $LASTEXITCODE"
}
Write-Host ("Compiled: {0} ({1} bytes)" -f $exe, (Get-Item $exe).Length)

if ($CompileOnly) { return }

# 3. Create Desktop and Startup shortcuts (non-fatal if Desktop is restricted)
try {
    $wsh = New-Object -ComObject WScript.Shell

    $oldDesktopLnk = Join-Path ([Environment]::GetFolderPath('Desktop')) 'AGY 额度监控.lnk'
    if (Test-Path $oldDesktopLnk) { Remove-Item $oldDesktopLnk -Force -ErrorAction SilentlyContinue }
    $desktopLnk = Join-Path ([Environment]::GetFolderPath('Desktop')) '麦金塔小屏.lnk'
    $sc1 = $wsh.CreateShortcut($desktopLnk)
    $sc1.TargetPath = $exe
    $sc1.Arguments = '--settings'
    $sc1.WorkingDirectory = $dir
    $sc1.IconLocation = "$exe,0"
    $sc1.Description = '打开麦金塔小屏基础设置 / 唤起托盘'
    $sc1.Save()
    Write-Host "Desktop shortcut: $desktopLnk"

    $startupLnk = Join-Path ([Environment]::GetFolderPath('Startup')) 'AGYQuotaTray.lnk'
    $sc2 = $wsh.CreateShortcut($startupLnk)
    $sc2.TargetPath = $exe
    $sc2.Arguments = '--startup'
    $sc2.WorkingDirectory = $dir
    $sc2.IconLocation = "$exe,0"
    $sc2.Description = 'AGY 额度监控（开机自启后台驻留）'
    $sc2.Save()
    Write-Host "Startup shortcut: $startupLnk"
} catch {
    Write-Warning "Shortcut creation skipped: $($_.Exception.Message)"
}
