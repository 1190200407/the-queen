<#
.SYNOPSIS
    把 Things 子工程的本地化源文件合并进女王本体的 cards.json。

.DESCRIPTION
    琐事卡牌文案的唯一数据源是 Things/loc/<lang>.json（自由格式、可随意编辑）。
    本脚本只处理键名以 THE_QUEEN_CARD_THINGS_ 开头的条目，把它们幂等写入
    TheQueen/localization/<lang>/cards.json：
        - 键已存在 -> 整行替换为源文件里的值
        - 键不存在 -> 追加到文件末尾（保持原有缩进与行尾）
    其余键、键序、缩进全部原样保留。

.PARAMETER Remove
    反向操作：把 cards.json 里所有 THE_QUEEN_CARD_THINGS_ 开头的键删掉。

.EXAMPLE
    pwsh tools/sync-things-loc.ps1
    pwsh tools/sync-things-loc.ps1 -Remove
#>
[CmdletBinding()]
param(
    [switch]$Remove
)

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$srcDir   = Join-Path $repoRoot 'Things/loc'
$locRoot  = Join-Path $repoRoot 'TheQueen/localization'
$prefix   = 'THE_QUEEN_CARD_THINGS_'
$indent   = '    '

function Escape-JsonString([string]$value) {
    return ($value -replace '\\', '\\\\') -replace '"', '\"'
}

function Read-TextPreserving([string]$path) {
    $bytes = [System.IO.File]::ReadAllBytes($path)
    $hasBom = $bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF
    $offset = if ($hasBom) { 3 } else { 0 }
    $text = [System.Text.Encoding]::UTF8.GetString($bytes, $offset, $bytes.Length - $offset)
    return [pscustomobject]@{ Text = $text; Bom = $hasBom }
}

function Write-TextPreserving([string]$path, [string]$text, [bool]$bom) {
    $encoding = New-Object System.Text.UTF8Encoding($false)
    $body = if ($bom) { [char]0xFEFF + $text } else { $text }
    [System.IO.File]::WriteAllText($path, $body, $encoding)
}

if (-not (Test-Path $srcDir)) {
    throw "找不到本地化源目录：$srcDir"
}

$sources = Get-ChildItem $srcDir -Filter '*.json' -File | Sort-Object Name
if ($sources.Count -eq 0) {
    throw "本地化源目录里没有 json：$srcDir"
}

$totalAdded = 0
$totalUpdated = 0
$totalRemoved = 0

foreach ($src in $sources) {
    $lang = [System.IO.Path]::GetFileNameWithoutExtension($src.Name)
    $target = Join-Path $locRoot "$lang/cards.json"

    if (-not (Test-Path $target)) {
        Write-Warning "跳过 $lang：找不到 $target"
        continue
    }

    $pairs = [ordered]@{}
    foreach ($prop in (Get-Content $src.FullName -Raw -Encoding UTF8 | ConvertFrom-Json).PSObject.Properties) {
        if (-not $prop.Name.StartsWith($prefix, [System.StringComparison]::Ordinal)) {
            Write-Warning "$lang：忽略非 $prefix 前缀的键 '$($prop.Name)'"
            continue
        }
        $pairs[$prop.Name] = [string]$prop.Value
    }

    $doc = Read-TextPreserving $target
    $text = $doc.Text

    $added = 0
    $updated = 0
    $removed = 0
    $appendLines = New-Object System.Collections.Generic.List[string]

    foreach ($key in $pairs.Keys) {
        $value = Escape-JsonString $pairs[$key]
        $line = "$indent`"$key`": `"$value`""
        $pattern = '(?m)^[ \t]*"' + [regex]::Escape($key) + '"[ \t]*:[ \t]*"(?:[^"\\]|\\.)*"[ \t]*,?[ \t]*\r?$'

        if ($Remove) {
            if ([regex]::IsMatch($text, $pattern)) {
                $text = [regex]::Replace($text, $pattern + '\r?\n', '')
                $removed++
            }
            continue
        }

        if ([regex]::IsMatch($text, $pattern)) {
            $text = [regex]::Replace($text, $pattern, { param($m) $line }, 1)
            $updated++
        }
        else {
            $appendLines.Add($line)
            $added++
        }
    }

    if ($appendLines.Count -gt 0) {
        $lastBrace = $text.LastIndexOf('}')
        if ($lastBrace -lt 0) {
            throw "$target 不是合法的 JSON 对象（找不到结尾的 }）"
        }

        $body = $text.Substring(0, $lastBrace)
        $tail = $text.Substring($lastBrace)

        $trimmed = $body.TrimEnd()
        if ($trimmed.Length -gt 0 -and -not $trimmed.EndsWith(',') -and -not $trimmed.EndsWith('{')) {
            $body = $trimmed + ','
        }

        $newline = if ($body.Contains("`r`n")) { "`r`n" } else { "`n" }
        $text = $body + $newline + ($appendLines -join (',' + $newline)) + $newline + $tail
    }

    if ($Remove) {
        if ($removed -gt 0) {
            $text = $text -replace ',(\s*)\}', '$1}'
            Write-TextPreserving $target $text $doc.Bom
            Write-Host "[$lang] 移除 $removed 个琐事键"
            $totalRemoved += $removed
        }
        continue
    }

    if ($added -eq 0 -and $updated -eq 0) {
        Write-Host "[$lang] 无变化"
        continue
    }

    Write-TextPreserving $target $text $doc.Bom
    Write-Host "[$lang] 新增 $added，覆盖 $updated -> $target"
    $totalAdded += $added
    $totalUpdated += $updated
}

if ($Remove) {
    Write-Host "完成：共移除 $totalRemoved 个琐事键"
}
else {
    Write-Host "完成：新增 $totalAdded，覆盖 $totalUpdated"
}
