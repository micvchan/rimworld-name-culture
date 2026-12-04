# 编译 [MICVCHAN] 中文人名，并安装到 E:\RimWorld\1.7\Mods\MICVCHAN_ChineseNames
param(
  [string]$GameRoot = 'E:\RimWorld\1.7',
  [string]$ProjectRoot = 'E:\RimWorldDev\ModsDev\MicvChanChineseNames',
  [string]$HarmonyDll = 'E:\Steam\steamapps\workshop\content\294100\2009463077\1.7\Assemblies\0Harmony.dll',
  [string]$DotnetRoot = 'C:\Users\MicV\.dotnet-sdk10',
  [string]$OutFile = ''
)

$ErrorActionPreference = 'Stop'

$modDir = Join-Path $GameRoot 'Mods\MICVCHAN_ChineseNames'
$asmDir = Join-Path $modDir 'Assemblies'
$aboutDir = Join-Path $modDir 'About'
New-Item -ItemType Directory -Force -Path $asmDir, $aboutDir | Out-Null
Copy-Item (Join-Path $ProjectRoot 'About\About.xml') (Join-Path $aboutDir 'About.xml') -Force

$out = Join-Path $asmDir 'MicvChanChineseNames.dll'
if ($OutFile -ne '') { $out = $OutFile; New-Item -ItemType Directory -Force -Path (Split-Path $out) | Out-Null }
if (Test-Path $out) { Remove-Item $out -Force }

$sdk = (Get-ChildItem (Join-Path $DotnetRoot 'sdk') -Directory | Sort-Object Name -Descending | Select-Object -First 1).FullName
$csc = Join-Path $sdk 'Roslyn\bincore\csc.dll'
if (-not (Test-Path $csc)) { throw "找不到 csc: $csc" }

$refs = @(
  (Join-Path $GameRoot 'System.Private.CoreLib.dll'),
  (Join-Path $GameRoot 'System.Runtime.dll'),
  (Join-Path $GameRoot 'System.Collections.dll'),
  (Join-Path $GameRoot 'System.Linq.dll'),
  (Join-Path $GameRoot 'System.Runtime.Extensions.dll'),
  (Join-Path $GameRoot 'System.Reflection.dll'),
  (Join-Path $GameRoot 'System.Reflection.Primitives.dll'),
  (Join-Path $GameRoot 'System.Text.RegularExpressions.dll'),
  (Join-Path $GameRoot 'netstandard.dll'),
  (Join-Path $GameRoot 'Assembly-CSharp.dll'),
  (Join-Path $GameRoot 'UnityStubs.dll'),
  $HarmonyDll
)
foreach ($r in $refs) { if (-not (Test-Path $r)) { throw "缺少引用: $r" } }

$sources = Get-ChildItem (Join-Path $ProjectRoot 'Source') -Filter '*.cs' -File |
  Select-Object -ExpandProperty FullName
if (-not $sources) { throw "Source 下没有 .cs 文件" }

$cscArgs = @(
  $csc,
  '-nologo','-noconfig','-nostdlib+','-target:library','-langversion:latest','-optimize+',
  '-deterministic','-unsafe-','-codepage:65001',
  ("-out:" + $out)
)
foreach ($r in $refs) { $cscArgs += ('-r:' + $r) }
$cscArgs += $sources

$env:DOTNET_ROOT = $DotnetRoot
& (Join-Path $DotnetRoot 'dotnet.exe') @cscArgs
if ($LASTEXITCODE -ne 0) { throw "编译失败 (exit $LASTEXITCODE)" }
if (-not (Test-Path $out)) { throw "没有生成 DLL" }
"编译成功: $out  ($([math]::Round((Get-Item $out).Length/1KB,1)) KB)"
