# Builds PurposeOfTheRim.dll for RimWorld 1.7 (net10 runtime) with the Roslyn compiler of the
# installed .NET SDK, against the game's own assemblies and the Harmony mod (3.x).
# Read-only on the game folder. The DLL is only written to -Out; it is never run here.
param(
    [string]$Game = 'C:\Program Files (x86)\Steam\steamapps\common\RimWorld',
    [string]$Harmony = 'C:\Program Files (x86)\Steam\steamapps\workshop\content\294100\2009463077\1.7\Assemblies\0Harmony.dll',
    [string]$Out = (Join-Path (Split-Path -Parent $PSScriptRoot) '1.7\Assemblies\PurposeOfTheRim.dll')
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$sdk = (Get-ChildItem 'C:\Program Files\dotnet\sdk' -Directory | Sort-Object Name | Select-Object -Last 1).FullName
$csc = Join-Path $sdk 'Roslyn\bincore\csc.dll'
$outDir = Split-Path -Parent $Out
New-Item -ItemType Directory -Force $outDir | Out-Null

$refs = @()
foreach ($f in Get-ChildItem $Game -Filter '*.dll' -File) {
    if ($f.Name -notmatch '^(System\..*|System|netstandard|mscorlib|Microsoft\.CSharp|Microsoft\.Win32\..*|Assembly-CSharp|UnityStubs|Waylith)\.dll$') { continue }
    try { [void][System.Reflection.AssemblyName]::GetAssemblyName($f.FullName); $refs += $f.FullName } catch { }
}
$refs += $Harmony
$rsp = Join-Path $outDir 'refs.rsp'
($refs | ForEach-Object { '-r:"' + $_ + '"' }) | Set-Content -Path $rsp -Encoding ascii
"references: $($refs.Count) (game build $((Get-Content (Join-Path $Game 'Version.txt') -TotalCount 1)))"

$log = Join-Path $outDir 'build.log'
& dotnet $csc -nologo -nostdlib -target:library -optimize+ -debug:embedded -langversion:latest -nullable:disable "@$rsp" "-out:$Out" "-recurse:$(Join-Path $root 'Source')\*.cs" *> $log
$exit = $LASTEXITCODE
Remove-Item $rsp
Get-Content $log
if ($exit -eq 0) { Remove-Item $log }
"exit=$exit"
exit $exit
