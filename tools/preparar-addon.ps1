<#
.SYNOPSIS
  Faz a parte mecânica do port de um addon em addons/<Nome>/ e lista o que falta portar à mão.

.DESCRIPTION
  1. Remove auto-updaters (dough GitHubBuildsUpdater/BlobBuildUpdater, DrakesLabsReleaseUpdate)
     e o bStats (Metrics): baixariam outra build por cima / não rodam no Folia.
  2. Gera um pom.xml que compila contra o NOSSO Slimefun (com.github.slimefun:Slimefun:4.9-UNOFFICIAL).
  3. Marca "folia-supported: true" no plugin.yml.
  4. Lista as linhas que o Folia não aceita e precisam de port manual.

  Rode na raiz do repositório, depois de copiar o código do addon para addons/<Nome>/.

.EXAMPLE
  ./tools/preparar-addon.ps1 -Nome SoulJars
#>
param(
    [Parameter(Mandatory)][string]$Nome,
    [string]$Versao = '1.0.0-folia',
    # Dependências extras de compilação (provided), ex.: 'com.google.code.gson:gson:2.11.0'
    [string[]]$Extras = @(),
    # Embute a InfinityLib (libs/InfinityLib, mvn install) renomeada para <pacote do addon>.infinitylib
    [switch]$InfinityLib,
    # Repositórios Maven extras, ex.: 'https://repo.codemc.io/repository/maven-public/'
    [string[]]$Repos = @()
)

$ErrorActionPreference = 'Stop'
$raiz = Split-Path $PSScriptRoot -Parent
$dir = Join-Path $raiz "addons\$Nome"
if (-not (Test-Path "$dir\src")) { throw "Não achei $dir\src" }
$utf8 = New-Object Text.UTF8Encoding $false

# 1. Updaters e bStats
foreach ($f in Get-ChildItem "$dir\src\main\java" -Recurse -Filter *.java) {
    $t = [IO.File]::ReadAllText($f.FullName)
    $o = $t
    $t = [regex]::Replace($t, '(?m)^\s*import\s+(org\.bstats\.[\w.*]+|io\.github\.thebusybiscuit\.slimefun4\.libraries\.dough\.updater\.[\w.*]+|com\.github\.drakescraft_labs\.labupdate\.[\w.*]+);\r?\n', '')
    $t = [regex]::Replace($t, '(?s)\s*if\s*\([^{;]*auto-update[^{;]*\)\s*\{\s*new\s+\w*Updater\([^;]*\)\.start\(\);\s*\}', '')
    $t = [regex]::Replace($t, '(?m)^\s*new\s+\w*(GitHubBuildsUpdater|BlobBuildUpdater)\([^;]*\)\.start\(\);\s*\r?\n', '')
    $t = [regex]::Replace($t, '(?m)^\s*DrakesLabsReleaseUpdate\.\w+\([^;]*\);\s*\r?\n', '')
    $t = [regex]::Replace($t, '(?m)^\s*new\s+Metrics\(this,\s*\d+\);\s*\r?\n', '')
    # Cabeças da dough (PlayerSkin herda de GameProfile, que é final na 26.x): usar o HeadUtils do nosso Slimefun
    if ($t -match 'PlayerHead\.getItemStack\(\s*PlayerSkin\s*\.fromHashCode\(') {
        $t = [regex]::Replace($t, 'PlayerHead\.getItemStack\((\s*)PlayerSkin\s*\.fromHashCode\(', 'HeadUtils.getItemStack($1HeadUtils.fromHash(')
        $t = [regex]::Replace($t, '(?m)^import io\.github\.thebusybiscuit\.slimefun4\.libraries\.dough\.skins\.(PlayerHead|PlayerSkin);\r?\n', '')
        if ($t -notmatch 'import io\.github\.thebusybiscuit\.slimefun4\.utils\.HeadUtils;') {
            $t = [regex]::Replace($t, '(?m)^(package [\w.]+;\r?\n)', "`$1
import io.github.thebusybiscuit.slimefun4.utils.HeadUtils;
")
        }
    }
    # Na 26.x a dough devolve "unknown" para o nome de todo item vanilla: usar o helper corrigido do nosso Slimefun
    if ($t -match 'ItemUtils\.getItemName\(') {
        $t = $t.Replace('ItemUtils.getItemName(', 'SlimefunUtils.getItemName(')
        if ($t -notmatch 'import io\.github\.thebusybiscuit\.slimefun4\.utils\.SlimefunUtils;') {
            $t = [regex]::Replace($t, '(?m)^(package [\w.]+;\r?\n)', "`$1
import io.github.thebusybiscuit.slimefun4.utils.SlimefunUtils;
", 1)
        }
    }
    if ($t -ne $o) { [IO.File]::WriteAllText($f.FullName, $t, $utf8); Write-Host "limpo: $($f.Name)" }
}

# 2. pom.xml
$reposXml = ($Repos | ForEach-Object -Begin { $i = 0 } -Process { $i++; "        <repository><id>extra$i</id><url>$_</url></repository>" }) -join "`n"
$shadeDep = ''
$shadeBuild = ''
if ($InfinityLib) {
    $main = (Select-String "$dir\src\main\resources\plugin.yml" -Pattern '^main:\s*([\w.]+)').Matches[0].Groups[1].Value
    $pkg = $main.Substring(0, $main.LastIndexOf('.'))
    $shadeDep = "        <dependency><groupId>servidor-mine.libs</groupId><artifactId>infinitylib</artifactId><version>1.3.11-folia</version><scope>compile</scope></dependency>"
    $shadeBuild = @"
        <plugins>
            <plugin>
                <groupId>org.apache.maven.plugins</groupId>
                <artifactId>maven-shade-plugin</artifactId>
                <version>3.6.0</version>
                <executions>
                    <execution>
                        <phase>package</phase>
                        <goals><goal>shade</goal></goals>
                        <configuration>
                            <createDependencyReducedPom>false</createDependencyReducedPom>
                            <relocations>
                                <relocation>
                                    <pattern>dev.drake.infinitylib</pattern>
                                    <shadedPattern>$pkg.infinitylib</shadedPattern>
                                </relocation>
                            </relocations>
                        </configuration>
                    </execution>
                </executions>
            </plugin>
        </plugins>
"@
    Write-Host "InfinityLib embutida em $pkg.infinitylib"
}
$extrasXml = ($Extras | ForEach-Object {
    $g, $a, $v = $_ -split ':'
    "        <dependency><groupId>$g</groupId><artifactId>$a</artifactId><version>$v</version><scope>provided</scope></dependency>"
}) -join "`n"
$pom = @"
<?xml version="1.0" encoding="UTF-8"?>
<project xmlns="http://maven.apache.org/POM/4.0.0"
         xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
         xsi:schemaLocation="http://maven.apache.org/POM/4.0.0 http://maven.apache.org/xsd/maven-4.0.0.xsd">
    <modelVersion>4.0.0</modelVersion>

    <!-- servidor-mine: $Nome portado para Folia, compilado contra o nosso Slimefun -->
    <groupId>servidor-mine.addons</groupId>
    <artifactId>$Nome</artifactId>
    <version>$Versao</version>

    <properties>
        <project.build.sourceEncoding>UTF-8</project.build.sourceEncoding>
        <maven.compiler.release>21</maven.compiler.release>
    </properties>

    <repositories>
        <repository>
            <id>papermc</id>
            <url>https://repo.papermc.io/repository/maven-public/</url>
        </repository>
$reposXml
    </repositories>

    <dependencies>
        <dependency>
            <groupId>io.papermc.paper</groupId>
            <artifactId>paper-api</artifactId>
            <version>1.21.11-R0.1-SNAPSHOT</version>
            <scope>provided</scope>
        </dependency>
        <!-- O nosso Slimefun: na raiz do repositório, "mvn install -DskipTests" -->
        <dependency>
            <groupId>com.github.slimefun</groupId>
            <artifactId>Slimefun</artifactId>
            <version>4.9-UNOFFICIAL</version>
            <scope>provided</scope>
            <exclusions>
                <exclusion><groupId>*</groupId><artifactId>*</artifactId></exclusion>
            </exclusions>
        </dependency>
$extrasXml
$shadeDep
    </dependencies>

    <build>
        <finalName>$Nome-`${project.version}</finalName>
        <resources>
            <resource>
                <directory>src/main/resources</directory>
                <filtering>true</filtering>
            </resource>
        </resources>
$shadeBuild    </build>
</project>
"@
[IO.File]::WriteAllText("$dir\pom.xml", $pom, $utf8)
Write-Host 'pom.xml gerado'

# 3. plugin.yml
$py = "$dir\src\main\resources\plugin.yml"
$t = [IO.File]::ReadAllText($py)
if ($t -notmatch 'folia-supported') {
    $t = $t.TrimEnd() + "`n`n# servidor-mine: roda no Folia`nfolia-supported: true`n"
    [IO.File]::WriteAllText($py, $t, $utf8)
    Write-Host 'plugin.yml: folia-supported: true'
}

# 4. O que falta portar à mão
$padroes = @{
    '(Bukkit|getServer\(\))\.getScheduler\(\)|BukkitRunnable|runTaskLater|runTaskTimer|runTaskAsynchronously|scheduleSync|scheduleAsync|callSyncMethod' = 'scheduler do Bukkit -> região/entidade/global/async'
    '\.teleport\('                                                                   = 'teleport síncrono -> teleportAsync'
    'dough\.skins\.(PlayerHead|PlayerSkin)'                                          = 'cabeça da dough (quebra na 26.x) -> HeadUtils'
    'io\.papermc\.lib\.PaperLib'                                                     = 'PaperLib sem relocação -> API do Paper'
    'Metrics|bstats'                                                                 = 'bStats ainda usado'
    'getOnlinePlayers\(\)'                                                           = 'conferir: mexe no jogador fora da thread dele?'
    'getEntities\(\)|getLivingEntities\(\)'                                          = 'conferir: busca de entidades do mundo inteiro'
    'EnumMap<Biome|EnumSet<Biome|Biome\.valueOf'                                     = 'Biome não é enum na 26.x -> Registry.BIOME'
}
$achou = $false
foreach ($f in Get-ChildItem "$dir\src\main\java" -Recurse -Filter *.java) {
    $n = 0
    foreach ($linha in [IO.File]::ReadAllLines($f.FullName)) {
        $n++
        foreach ($p in $padroes.Keys) {
            if ($linha -match $p -and $linha -notmatch '^\s*(//|\*)') {
                if (-not $achou) { Write-Host "`nPortar à mão:"; $achou = $true }
                Write-Host ("  {0}:{1}  [{2}]  {3}" -f $f.Name, $n, $padroes[$p], $linha.Trim())
            }
        }
    }
}
if (-not $achou) { Write-Host "`nNada óbvio para portar à mão. Compile e teste." }
