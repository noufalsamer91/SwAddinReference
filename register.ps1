$ErrorActionPreference = "Stop"

$dll    = Join-Path $PSScriptRoot "SwAddinReference\bin\Debug\SwAddinReference.dll"
$regasm = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\RegAsm.exe"
$guid   = "{6F2A91E5-4D8B-43C7-8E15-7C2D9A6B4F11}"

if (-not (Test-Path $dll)) {
    Write-Host "DLL not found: $dll" -ForegroundColor Red
    Write-Host "Build the solution in Debug configuration first."
    exit 1
}

Write-Host "=== Step 1: Unregister ===" -ForegroundColor Yellow
& $regasm $dll /unregister
Write-Host ""

Write-Host "=== Step 2: Clean registry entries ===" -ForegroundColor Yellow
Remove-Item "HKLM:\SOFTWARE\SolidWorks\AddIns\$guid" -Recurse -ErrorAction SilentlyContinue
Remove-Item "HKCU:\SOFTWARE\SolidWorks\AddIns\$guid" -Recurse -ErrorAction SilentlyContinue
Remove-Item "HKCU:\SOFTWARE\Classes\CLSID\$guid"     -Recurse -ErrorAction SilentlyContinue

New-PSDrive -Name HKCR -PSProvider Registry -Root HKEY_CLASSES_ROOT -ErrorAction SilentlyContinue | Out-Null
Remove-Item "HKCR:\CLSID\$guid" -Recurse -ErrorAction SilentlyContinue
Write-Host "Registry cleaned."
Write-Host ""

Write-Host "=== Step 3: Re-register with /codebase ===" -ForegroundColor Yellow
& $regasm $dll /codebase
Write-Host ""

Write-Host "=== Step 4: Verify ===" -ForegroundColor Yellow
Write-Host ""
Write-Host "COM (HKCR):" -ForegroundColor Cyan
Get-ItemProperty "HKCR:\CLSID\$guid\InprocServer32" -ErrorAction SilentlyContinue |
    Select-Object CodeBase, Class, Assembly | Format-List

Write-Host "SolidWorks HKLM:" -ForegroundColor Cyan
Get-ItemProperty "HKLM:\SOFTWARE\SolidWorks\AddIns\$guid" -ErrorAction SilentlyContinue |
    Select-Object "(Default)", Title, Description | Format-List

Write-Host "SolidWorks HKCU:" -ForegroundColor Cyan
Get-ItemProperty "HKCU:\SOFTWARE\SolidWorks\AddIns\$guid" -ErrorAction SilentlyContinue |
    Select-Object "(Default)" | Format-List

Write-Host "=== Done ===" -ForegroundColor Green
Write-Host "Restart SolidWorks and check Tools > Add-Ins."
Read-Host "Press Enter to close"
