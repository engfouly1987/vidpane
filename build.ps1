# Builds build\Vidpane\ (ready to run) and, when Inno Setup 6 is installed, dist\Vidpane-Setup.exe.
$ErrorActionPreference = 'Stop'; Set-Location $PSScriptRoot
New-Item -ItemType Directory -Force build\Vidpane, dist | Out-Null
Copy-Item src\page.js, src\icon.ico, lib\*.dll build\Vidpane
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /out:build\Vidpane\Vidpane.exe /win32icon:src\icon.ico /resource:docs\icon.png,icon.png /r:lib\Microsoft.Web.WebView2.WinForms.dll /r:lib\Microsoft.Web.WebView2.Core.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll src\Vidpane.cs
if ($LASTEXITCODE) { throw 'compile failed' }
$iscc = "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe"
if (Test-Path $iscc) { & $iscc /Q installer\vidpane.iss; if ($LASTEXITCODE) { throw 'setup build failed' }; Get-FileHash dist\Vidpane-Setup.exe | Format-List Path, Hash }
else { 'Inno Setup 6 not found: only build\Vidpane was made.' }
