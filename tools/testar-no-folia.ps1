<#
.SYNOPSIS
  Teste automático do Slimefun num servidor Folia de verdade, sem jogador.

.DESCRIPTION
  Monta um servidor Folia em run/teste-<versão>/ (ignorado pelo git), planta uma cadeia de
  máquinas direto nos dados do Slimefun e roda o servidor por alguns minutos:

    baú (16 minério de ferro) -> cargo -> Fornalha Elétrica -> cargo -> Pulverizadora
    energia: regulador + 7 painéis solares + capacitor

  No fim lê o inventário salvo da Pulverizadora e diz PASSOU se ela tiver 16 Iron Dust,
  e confere se o log tem erros do Slimefun.

  Com -Regioes 3 monta a mesma cadeia em 3 regiões distantes (x=0, 1024, -1024), que o
  Folia roda em paralelo: teste de estresse das threads.

.EXAMPLE
  mvn package
  ./tools/testar-no-folia.ps1 -Versao 26.3 -Java "C:\Program Files\Eclipse Adoptium\jdk-25.0.5.10002-hotspot\bin\java.exe"

.EXAMPLE
  ./tools/testar-no-folia.ps1 -Versao 1.21.11 -Java java -Regioes 3
#>
param(
    [string]$Versao = '26.3',
    # Folia 26.x precisa de Java 25; 1.21.x roda no 21
    [string]$Java = 'java',
    [ValidateRange(1, 3)][int]$Regioes = 1,
    [int]$Segundos = 150
)

$ErrorActionPreference = 'Stop'
$raiz = Split-Path $PSScriptRoot -Parent
$jar = Get-ChildItem "$raiz\target" -Filter 'Slimefun*.jar' | Where-Object { $_.Name -notmatch '^original-|-sources' } | Select-Object -First 1
if (-not $jar) { throw 'Rode "mvn package" antes (o jar sai em target/).' }

$run = Join-Path $raiz "run\teste-$Versao"
if (Test-Path $run) { Remove-Item $run -Recurse -Force }
New-Item -ItemType Directory -Force "$run\plugins\Slimefun" | Out-Null

# 1. Folia oficial, conferindo o SHA-256 informado pela PaperMC
$build = (Invoke-RestMethod "https://fill.papermc.io/v3/projects/folia/versions/$Versao/builds") | Select-Object -First 1
$dl = $build.downloads.'server:default'
Write-Host "Folia $Versao build $($build.id) ($($build.channel))"
Invoke-WebRequest -UseBasicParsing $dl.url -OutFile "$run\folia.jar"
if ((Get-FileHash "$run\folia.jar" -Algorithm SHA256).Hash.ToLower() -ne $dl.checksums.sha256) { throw 'SHA-256 do Folia não confere' }

# Rodar o servidor implica aceitar a EULA do Minecraft: https://aka.ms/MinecraftEULA
'eula=true' | Out-File -Encoding ascii "$run\eula.txt"
"motd=Slimefun teste`nlevel-type=minecraft\:flat`nspawn-protection=0`n# porta propria: nao briga com um servidor de jogo ja aberto na 25565`nserver-port=25570" | Out-File -Encoding ascii "$run\server.properties"
Copy-Item $jar.FullName "$run\plugins\Slimefun.jar"
$cfg = (Get-Content "$raiz\src\main\resources\config.yml" -Raw).Replace('auto-save-delay-in-minutes: 10', 'auto-save-delay-in-minutes: 1')
[IO.File]::WriteAllText("$run\plugins\Slimefun\config.yml", $cfg)

# 2. Máquinas plantadas nos dados do Slimefun (.sfb) e menus só com o preset (.sfi)
$sb = "$run\data-storage\Slimefun\stored-blocks\world"
$si = "$run\data-storage\Slimefun\stored-inventories"
New-Item -ItemType Directory -Force $sb, $si | Out-Null
$comandos = @()
$origens = @(0, 1024, -1024)[0..($Regioes - 1)]

foreach ($ox in $origens) {
    function Bloco($id, $x, $z, $extra = '') { "'world;$($x + $ox);120;$z': '{""id"":""$id""$extra}'" | Out-File -Append -Encoding ascii "$sb\$id.sfb" }
    function Menu($id, $x, $z) { "preset: $id" | Out-File -Encoding ascii "$si\world;$($x + $ox);120;$z.sfi" }

    Bloco ENERGY_REGULATOR 0 12; 1..3 | ForEach-Object { Bloco SOLAR_GENERATOR $_ 12 }; 8..11 | ForEach-Object { Bloco SOLAR_GENERATOR 0 $_ }
    Bloco SMALL_CAPACITOR 4 12
    Bloco ELECTRIC_FURNACE 5 12; Menu ELECTRIC_FURNACE 5 12
    Bloco ELECTRIC_INGOT_PULVERIZER 9 12; Menu ELECTRIC_INGOT_PULVERIZER 9 12
    Bloco CARGO_MANAGER 3 13; Bloco CARGO_NODE 6 13; Bloco CARGO_NODE 10 13
    Bloco CARGO_NODE_INPUT 3 17 ',"frequency":"0"'; Menu CARGO_NODE_INPUT 3 17
    Bloco CARGO_NODE_OUTPUT 5 13 ',"frequency":"0"'; Menu CARGO_NODE_OUTPUT 5 13
    Bloco CARGO_NODE_INPUT 6 12 ',"frequency":"1"'; Menu CARGO_NODE_INPUT 6 12
    Bloco CARGO_NODE_OUTPUT 10 12 ',"frequency":"1"'; Menu CARGO_NODE_OUTPUT 10 12

    $comandos += "forceload add $ox 0"
    $blocos = @(
        '0 120 12 minecraft:player_head', '1 120 12 minecraft:daylight_detector', '2 120 12 minecraft:daylight_detector',
        '3 120 12 minecraft:daylight_detector', '0 120 8 minecraft:daylight_detector', '0 120 9 minecraft:daylight_detector',
        '0 120 10 minecraft:daylight_detector', '0 120 11 minecraft:daylight_detector', '4 120 12 minecraft:player_head',
        '5 120 12 minecraft:furnace', '9 120 12 minecraft:furnace', '3 120 13 minecraft:player_head',
        '6 120 13 minecraft:player_head', '10 120 13 minecraft:player_head',
        '3 120 16 minecraft:chest{Items:[{Slot:0b,id:"minecraft:raw_iron",count:16}]}',
        '3 120 17 minecraft:player_wall_head[facing=south]', '5 120 13 minecraft:player_wall_head[facing=south]',
        '6 120 12 minecraft:player_wall_head[facing=east]', '10 120 12 minecraft:player_wall_head[facing=east]'
    )
    foreach ($b in $blocos) { $p = $b -split ' ', 2; $comandos += "@15 setblock $([int]$p[0] + $ox) $($p[1])" }
}
$comandos += 'time set day'
$comandos += '@70 sf timings'

# 3. Roda o servidor: comandos "@<segundos> <comando>" contados a partir do "Done"
$fila = New-Object System.Collections.ArrayList
foreach ($c in $comandos) { if ($c -match '^@(\d+)\s+(.*)$') { [void]$fila.Add(@([int]$Matches[1], $Matches[2])) } else { [void]$fila.Add(@(0, $c)) } }
[void]$fila.Add(@($Segundos, 'stop'))

$psi = New-Object Diagnostics.ProcessStartInfo $Java, '-Xmx3G -jar folia.jar --nogui'
$psi.WorkingDirectory = $run; $psi.UseShellExecute = $false
$psi.RedirectStandardInput = $true; $psi.RedirectStandardOutput = $true; $psi.RedirectStandardError = $true
$proc = [Diagnostics.Process]::Start($psi)
$null = $proc.StandardError.ReadToEndAsync()
$log = New-Object IO.StreamWriter("$run\teste.log", $false)
$pronto = $null
$limite = (Get-Date).AddSeconds($Segundos + 300)

function Enviar-Devidos {
    if (-not $pronto) { return }
    $passou = ((Get-Date) - $pronto).TotalSeconds
    $devidos = @($fila | Where-Object { $_[0] -le $passou })
    if ($devidos.Count -eq 0) { return }
    # A linha em branco no começo absorve o BOM que o .NET escreve na entrada do processo
    $bytes = [Text.Encoding]::ASCII.GetBytes("`n" + (($devidos | ForEach-Object { $_[1] + "`n" }) -join ''))
    $proc.StandardInput.BaseStream.Write($bytes, 0, $bytes.Length); $proc.StandardInput.BaseStream.Flush()
    foreach ($d in $devidos) { $fila.Remove($d) }
}

Write-Host "Servidor rodando por ~$Segundos s depois de ligar (log: $run\teste.log)..."
while (-not $proc.HasExited) {
    $linha = $proc.StandardOutput.ReadLineAsync()
    while (-not $linha.Wait(500)) {
        Enviar-Devidos
        if ((Get-Date) -gt $limite) { $proc.Kill(); break }
    }
    if ($proc.HasExited -and -not $linha.IsCompleted) { break }
    if ($null -eq $linha.Result) { break }
    $log.WriteLine($linha.Result); $log.Flush()
    if (-not $pronto -and $linha.Result -match 'Done \(') { $pronto = Get-Date }
    Enviar-Devidos
}
$proc.WaitForExit(90000) | Out-Null
$log.Close()

# 4. Resultado
$ok = $true
foreach ($ox in $origens) {
    $arquivo = "$si\world;$(9 + $ox);120;12.sfi"
    $po = (Get-Content $arquivo | Select-String 'count:' | ForEach-Object { [int]($_.Line -replace '\D', '') } | Measure-Object -Sum).Sum
    $passou = $po -eq 16
    if (-not $passou) { $ok = $false }
    Write-Host ("Pulverizadora em x={0}: {1}/16 Iron Dust  {2}" -f (9 + $ox), [int]$po, $(if ($passou) { 'OK' } else { 'FALHOU' }))
}

# Erros do Slimefun no log (ignora o aviso conhecido da dough na 26.x e ruídos do sistema)
$erros = Get-Content "$run\teste.log" | Select-String 'Exception|ERROR' |
    Where-Object { $_.Line -notmatch 'oshi|SystemReport|Win32|dough|semantic version|No key layers|Unknown or incomplete' } |
    Where-Object { $_.Line -match 'Slimefun' }
if ($erros) { $ok = $false; Write-Host 'Erros do Slimefun no log:'; $erros | Select-Object -First 10 | ForEach-Object { Write-Host "  $($_.Line)" } }

if ($ok) { Write-Host "`nPASSOU (Folia $Versao, $Regioes região(ões))" -ForegroundColor Green; exit 0 }
Write-Host "`nFALHOU (Folia $Versao) - veja $run\teste.log" -ForegroundColor Red
exit 1
