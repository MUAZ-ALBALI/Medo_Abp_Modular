<#
.SYNOPSIS
    Scans *Manager.cs and *Repository.cs and *Worker.cs and *Job.cs files for synchronous EF Core / DB
    calls and for async DB calls that appear to be missing a
    CancellationToken argument.
    Handles multi-line calls, e.g.:

        await _context.Items.CountAsync(
            cancellationToken);

.PARAMETER Path
    Root folder to scan. Defaults to the current directory.

.PARAMETER ReportPath
    Optional path to write a CSV report. If omitted, no file is written.

.PARAMETER FailOnFindings
    If set, the script exits with code 1 when any issue is found
    (useful to fail a pipeline step / block dotnet build on findings).

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File /check-db-async.ps1
    powershell -ExecutionPolicy Bypass -File /check-db-async.ps1 -ReportPath ../db-async.csv -FailOnFindings
#>

param(
    [string]$Path = (Get-Location).Path,
    [string]$ReportPath,
    [switch]$FailOnFindings
)

$ErrorActionPreference = 'Stop'

# Folders to skip entirely (huge speed win, avoids false positives in build output)
$excludedDirs = @('bin', 'obj', '.git', '.vs', 'node_modules', 'packages')

# Method names, without trailing '(' - matched with a word boundary + '(' below
$syncNames = @(
    'SaveChanges', 'Complete', 'ToList', 'FirstOrDefault', 'SingleOrDefault',
    'Count', 'Find', 'Get', 'ExecuteSqlRaw', 'FromSqlRaw',
    'LongCount', 'Count', 'ExecuteUpdate', 'DeleteDirect', 'GetPagedList'
)

$asyncNames = @(
    'SaveChangesAsync', 'CompleteAsync', 'ToListAsync', 'FirstOrDefaultAsync', 'SingleOrDefaultAsync',
    'CountAsync', 'FindAsync', 'GetAsync', 'ExecuteSqlRawAsync', 'FromSqlRawAsync',
    'LongCountAsync', 'CountAsync', 'ExecuteUpdateAsync', 'DeleteDirectAsync', 'GetPagedListAsync'
)

# Names that count as "a cancellation token was passed"
$ctNames = 'CancellationToken|(?<!\w)ct(?!\w)|cancellationToken|token'

Write-Host "Scanning '$Path' for DB calls in [ *Manager.cs , *Repository.cs , *Worker.cs , *Job.cs ] files (excluding: $($excludedDirs -join ', '))..." -ForegroundColor White

$files = Get-ChildItem -Path $Path -Recurse -Include *Manager.cs, *Repository.cs, *Worker.cs, *Job.cs -File |
    Where-Object {
        $full = $_.FullName
        -not ($excludedDirs | Where-Object { $full -match "\\$_\\" })
    }

$results = New-Object System.Collections.Generic.List[object]

# Given full file text and the index right after a method name's '(',
# walk forward counting parens/brackets/strings to find the matching ')'.
# Returns the argument text between the parens (may span multiple lines).
function Get-CallArguments {
    param(
        [string]$Text,
        [int]$OpenParenIndex
    )

    $depth = 0
    $i = $OpenParenIndex
    $len = $Text.Length
    $start = $OpenParenIndex + 1
    $inString = $false
    $inChar = $false

    while ($i -lt $len) {
        $c = $Text[$i]

        if ($inString) {
            if ($c -eq '\') { $i++ }
            elseif ($c -eq '"') { $inString = $false }
        }
        elseif ($inChar) {
            if ($c -eq '\') { $i++ }
            elseif ($c -eq "'") { $inChar = $false }
        }
        else {
            switch ($c) {
                '"' { $inString = $true }
                "'" { $inChar = $true }
                '(' { $depth++ }
                ')' {
                    $depth--
                    if ($depth -eq 0) {
                        return $Text.Substring($start, $i - $start)
                    }
                }
            }
        }
        $i++
    }

    # Unbalanced (shouldn't normally happen in valid C#) - return rest of file
    return $Text.Substring($start)
}

foreach ($file in $files) {
    $text = Get-Content -LiteralPath $file.FullName -Raw
    if ([string]::IsNullOrEmpty($text)) { continue }

    # Precompute line-start offsets so we can turn a char index into a line number
    $lineStarts = @(0)
    for ($idx = 0; $idx -lt $text.Length; $idx++) {
        if ($text[$idx] -eq "`n") { $lineStarts += ($idx + 1) }
    }

    function Get-LineNumber([int]$charIndex) {
        $lo = 0; $hi = $lineStarts.Length - 1
        while ($lo -lt $hi) {
            $mid = [int](($lo + $hi + 1) / 2)
            if ($lineStarts[$mid] -le $charIndex) { $lo = $mid } else { $hi = $mid - 1 }
        }
        return $lo + 1
    }

    function Get-LineText([int]$lineNumber) {
        $start = $lineStarts[$lineNumber - 1]
        $end = if ($lineNumber -lt $lineStarts.Length) { $lineStarts[$lineNumber] - 1 } else { $text.Length }
        return $text.Substring($start, [Math]::Max(0, $end - $start)).Trim()
    }

    foreach ($name in $syncNames) {
        $pattern = "\b$name\("
        foreach ($m in [regex]::Matches($text, $pattern)) {
            $lineNum = Get-LineNumber($m.Index)
            $lineText = Get-LineText($lineNum)
            $trimmed = $lineText.TrimStart()
            if ($trimmed.StartsWith('//') -or $trimmed.StartsWith('*')) { continue }

            $results.Add([pscustomobject]@{
                Type = 'SYNC'
                File = $file.FullName
                Line = $lineNum
                Code = $lineText
            })
        }
    }

    foreach ($name in $asyncNames) {
        $pattern = "\b$name\("
        foreach ($m in [regex]::Matches($text, $pattern)) {
            $lineNum = Get-LineNumber($m.Index)
            $lineText = Get-LineText($lineNum)
            $trimmed = $lineText.TrimStart()
            if ($trimmed.StartsWith('//') -or $trimmed.StartsWith('*')) { continue }

            $openParenIndex = $m.Index + $m.Length - 1
            $argsText = Get-CallArguments -Text $text -OpenParenIndex $openParenIndex

            if ($argsText -notmatch $ctNames) {
                # Show the call's opening line, but flag the actual line of the match
                $results.Add([pscustomobject]@{
                    Type = 'ASYNC-NO-CT'
                    File = $file.FullName
                    Line = $lineNum
                    Code = $lineText
                })
            }
        }
    }
}

foreach ($r in $results) {
    $color = if ($r.Type -eq 'SYNC') { 'Yellow' } else { 'Cyan' }
    $tag = if ($r.Type -eq 'SYNC') { '[SYNC]' } else { '[ASYNC - no CT passed?]' }
    Write-Host "$tag $($r.File):$($r.Line): $($r.Code)" -ForegroundColor $color
}

$syncCount = ($results | Where-Object { $_.Type -eq 'SYNC' }).Count
$asyncCount = ($results | Where-Object { $_.Type -eq 'ASYNC-NO-CT' }).Count

Write-Host ""
Write-Host "----------------------------------------" -ForegroundColor White
Write-Host "Scan complete: $($files.Count) file(s) scanned." -ForegroundColor White
Write-Host "  Sync DB calls found:            $syncCount" -ForegroundColor Yellow
Write-Host "  Async calls missing token(?):   $asyncCount" -ForegroundColor Cyan
Write-Host "Manual review recommended for false positives/negatives (comments, LINQ-to-objects, etc.)." -ForegroundColor White
Write-Host "----------------------------------------" -ForegroundColor White

if ($ReportPath) {
    $reportDir = Split-Path -Parent $ReportPath
    if ($reportDir -and -not (Test-Path $reportDir)) {
        New-Item -ItemType Directory -Path $reportDir -Force | Out-Null
    }
    $results | Export-Csv -Path $ReportPath -NoTypeInformation -Encoding UTF8
    Write-Host "Report written to: $ReportPath" -ForegroundColor White
}

if ($FailOnFindings -and $results.Count -gt 0) {
    exit 1
}

exit 0