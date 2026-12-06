# Compila o launcher (ServidorMine.exe) com o csc do .NET Framework 4, que já vem no Windows 10/11.
# Uso: .\tools\launcher\compilar.ps1
$ErrorActionPreference = 'Stop'
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) { throw "csc.exe não encontrado em $csc" }
$here = $PSScriptRoot
$fw = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
& $csc /nologo /codepage:65001 /optimize /target:winexe "/out:$here\ServidorMine.exe" `
    /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Core.dll `
    "/r:$fw\System.IO.Compression.dll" "/r:$fw\System.IO.Compression.FileSystem.dll" `
    "$here\ServidorMine.cs"
if ($LASTEXITCODE -ne 0) { throw "falhou ao compilar" }
Write-Host "OK: $here\ServidorMine.exe"
