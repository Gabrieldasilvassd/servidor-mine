# Compila o launcher (ServidorMine.exe) com o csc do .NET Framework 4, que já vem no Windows 10/11.
# Uso: .\tools\launcher\compilar.ps1
$ErrorActionPreference = 'Stop'
$fw = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$csc = Join-Path $fw 'csc.exe'
if (-not (Test-Path $csc)) { throw "csc.exe não encontrado em $csc" }
$here = $PSScriptRoot
$fontes = Get-ChildItem $here -Filter *.cs | ForEach-Object { $_.FullName }
& $csc /nologo /codepage:65001 /optimize /target:winexe "/out:$here\ServidorMine.exe" `
    /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Core.dll /r:Microsoft.VisualBasic.dll `
    "/r:$fw\System.IO.Compression.dll" "/r:$fw\System.IO.Compression.FileSystem.dll" `
    $fontes
if ($LASTEXITCODE -ne 0) { throw "falhou ao compilar" }
Write-Host "OK: $here\ServidorMine.exe"