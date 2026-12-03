# Builds 1.7/Assemblies/PurposeOfTheRim.dll without the .NET 10 SDK:
# the Roslyn compiler of the installed SDK compiles against the game's own .NET 10 library.
# With the .NET 10 SDK installed, `dotnet build Source/PurposeOfTheRim.csproj -c Release` does the same.
param(
    [string]$RimWorldDir = 'C:\Program Files (x86)\Steam\steamapps\common\RimWorld',
    [string]$HarmonyDll = ''
)
$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $PSScriptRoot
if (-not $HarmonyDll) {
    $HarmonyDll = Join-Path $RimWorldDir '..\..\workshop\content\294100\2009463077\1.7\Assemblies\0Harmony.dll'
}
$gameRefs = @('Assembly-CSharp.dll', 'UnityStubs.dll', 'Waylith.dll') | ForEach-Object { Join-Path $RimWorldDir $_ }
foreach ($required in $gameRefs + $HarmonyDll) {
    if (-not (Test-Path $required)) { throw "Missing reference: $required" }
}

$dotnetRoot = Split-Path -Parent (Get-Command dotnet).Source
$csc = Get-ChildItem (Join-Path $dotnetRoot 'sdk') -Directory |
    Sort-Object { [version]($_.Name -replace '-.*$', '') } -Descending |
    ForEach-Object { Join-Path $_.FullName 'Roslyn\bincore\csc.dll' } |
    Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $csc) { throw 'No Roslyn compiler found in the installed .NET SDKs.' }

function Test-Managed([string]$path) {
    try { [void][System.Reflection.AssemblyName]::GetAssemblyName($path); return $true } catch { return $false }
}

# The game's .NET library (managed files only), then the game, then Harmony.
$refs = @(Get-ChildItem $RimWorldDir -File -Filter *.dll |
    Where-Object { $_.Name -match '^(System.*|netstandard|mscorlib|Microsoft\.CSharp|Microsoft\.Win32\..*)\.dll$' } |
    Where-Object { Test-Managed $_.FullName } |
    ForEach-Object { $_.FullName })
$refs += $gameRefs
$refs += (Resolve-Path $HarmonyDll).Path

$sources = @(Get-ChildItem (Join-Path $root 'Source') -Recurse -File -Filter *.cs |
    Where-Object { $_.FullName -notmatch '\\(obj|bin)\\' } |
    ForEach-Object { $_.FullName })

$work = Join-Path $PSScriptRoot 'obj\1.7'
New-Item -ItemType Directory -Force $work | Out-Null
$rsp = Join-Path $work 'build.rsp'
$lines = @($refs | ForEach-Object { '-r:"' + $_ + '"' }) + @($sources | ForEach-Object { '"' + $_ + '"' })
[System.IO.File]::WriteAllLines($rsp, $lines)

$outDir = Join-Path $root '1.7\Assemblies'
New-Item -ItemType Directory -Force $outDir | Out-Null
$out = Join-Path $outDir 'PurposeOfTheRim.dll'

& dotnet $csc -nologo -nostdlib -target:library -optimize+ -deterministic -debug:embedded `
    -langversion:12 -nullable:disable "@$rsp" "-out:$out"
if ($LASTEXITCODE -ne 0) { throw "csc failed with exit code $LASTEXITCODE" }
Write-Host "Built $out ($($refs.Count) references, $($sources.Count) sources, compiler $csc)"
