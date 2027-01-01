<#
.SYNOPSIS
  Zero-dependency 1-click build script for VGN X68 Hub & Setup Installer.
  Version & screen counts come from src\AppMeta.cs (Single Source of Truth).
  Uses Windows' built-in .NET Framework 4.x x64 C# compiler (csc.exe) — no Visual Studio required!
#>
$ErrorActionPreference = "Stop"
$root  = Split-Path -Parent $MyInvocation.MyCommand.Path
$csc   = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$winmd = "C:\Windows\System32\WinMetadata"
if (!(Test-Path $csc)) { throw "csc.exe not found at $csc" }
New-Item -ItemType Directory -Force -Path "$root\dist" | Out-Null

Write-Host "[1/2] Compiling VGN_X68_Hub.exe (x64, embedding v13/v12/v11/stock firmwares)..." -ForegroundColor Cyan
& $csc /nologo /target:winexe /platform:x64 /codepage:65001 /optimize+ /warn:4 `
  /out:"$root\dist\VGN_X68_Hub.exe" /win32icon:"$root\assets\vgn_x68_hub.ico" `
  /res:"$root\assets\vgn_x68_hub_logo.png,vgn_x68_hub_logo.png" `
  /res:"$root\firmware\stock-v0113-TR-v13.bin,stock-v0113-TR-v13.bin" `
  /res:"$root\firmware\stock-v0113-TR-v12.bin,stock-v0113-TR-v12.bin" `
  /res:"$root\firmware\stock-v0113-TR-v11.bin,stock-v0113-TR-v11.bin" `
  /res:"$root\firmware\stock-v0113.bin,stock-v0113.bin" `
  /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Management.dll `
  /r:"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Runtime.dll" `
  /r:"$winmd\Windows.Foundation.winmd" /r:"$winmd\Windows.Media.winmd" /r:"$winmd\Windows.Storage.winmd" `
  "$root\src\AppMeta.cs" "$root\src\AssemblyInfo.cs" "$root\src\VGN_X68_Hub.cs" "$root\src\X68Protocol.cs" "$root\src\KeyboardControl.cs" `
  "$root\src\LiveRenderers.cs" "$root\src\LiveRenderers2.cs" "$root\src\LiveRenderers3.cs" "$root\src\LiveRenderers4.cs" "$root\src\LiveRenderers5.cs" "$root\src\LiveRenderers6.cs" "$root\src\LiveRenderers7.cs" "$root\src\LiveRgbEngine.cs" "$root\src\TelemetryEngine.cs" "$root\src\Localization.cs"
if ($LASTEXITCODE -ne 0) { throw "Hub compile failed!" }

Write-Host "[2/2] Compiling VGN_X68_Hub_Setup.exe (single-file UAC installer)..." -ForegroundColor Cyan
& $csc /nologo /target:winexe /platform:x64 /codepage:65001 /optimize+ /warn:4 `
  /out:"$root\dist\VGN_X68_Hub_Setup.exe" /win32icon:"$root\assets\vgn_x68_hub.ico" `
  /win32manifest:"$root\src\setup.manifest" `
  /res:"$root\dist\VGN_X68_Hub.exe,VGN_X68_Hub.exe" `
  /r:System.Windows.Forms.dll /r:System.Drawing.dll `
  "$root\src\AppMeta.cs" "$root\src\AssemblyInfo.cs" "$root\src\VGN_X68_Hub_Setup.cs"
if ($LASTEXITCODE -ne 0) { throw "Setup compile failed!" }

Write-Host "Build succeeded!" -ForegroundColor Green
Get-Item "$root\dist\*.exe" | Format-Table Name, Length -AutoSize
