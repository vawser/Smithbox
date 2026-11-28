<#
.SYNOPSIS
    Release gate: fails when the repository or a built release folder contains something that must not ship.

.DESCRIPTION
    Repository checks (always):
      - tracked game-format files (FromSoftware archives, textures, scripts, models)
      - tracked Oodle binaries (proprietary, copied from the game folder at runtime)
      - hard-coded personal paths (C:\Users\<name>\..., SteamLibrary) in tracked source

    Release folder checks (with -ReleaseDir):
      - game-format files and Oodle binaries in the output
      - runtime folders left over from running the app in place (Logs, Crash Logs)

    Exceptions go in .github/release-checks-allow.txt: one wildcard pattern per line, matched against the
    repository-relative path with forward slashes (for example "src/Smithbox.Program/Developer/*").
    Blank lines and lines starting with # are ignored.

.EXAMPLE
    pwsh .github/scripts/release-checks.ps1
    pwsh .github/scripts/release-checks.ps1 -ReleaseDir Smithbox.Release/Output
#>
param(
    [string]$ReleaseDir
)

$ErrorActionPreference = 'Stop'

$repoRoot = (git rev-parse --show-toplevel).Trim()
Set-Location $repoRoot

# Game formats that are FromSoftware data when found in this repository. DCX also matches *.tpf.dcx, *.bnd.dcx, ...
$gameFormatPatterns = @(
    '*.dcx', '*.tpf', '*.bnd', '*.bdt', '*.bhd', '*.bhd5',
    '*.flver', '*.hks', '*.macbin', '*.psd', '*.fmg', '*.emevd', '*.msb'
)
$oodlePatterns = @('oo2core_*', 'liboo2core*')

# Windows user-profile paths and Steam library paths in source code. "SteamLibrary" only as a path segment,
# so identifiers such as GetSteamLibraryFolders don't match.
$personalPathRegex = '[A-Za-z]:\\{1,2}Users\\{1,2}[^\\"]+\\{1,2}|SteamLibrary\\'
$sourceExtensions = @('.cs', '.rs', '.csproj', '.props', '.targets', '.md', '.json', '.ps1', '.bat')
# Large data files (file dictionaries, upgrader diffs, aliases) are generated, not hand-written; skipping them
# keeps the scan fast
$maxScanBytes = 1MB

$allowFile = Join-Path $repoRoot '.github/release-checks-allow.txt'
$allowPatterns = @()
if (Test-Path $allowFile) {
    $allowPatterns = Get-Content $allowFile | ForEach-Object { $_.Trim() } | Where-Object { $_ -and -not $_.StartsWith('#') }
}

function Test-Allowed([string]$path) {
    foreach ($pattern in $allowPatterns) {
        if ($path -like $pattern) { return $true }
    }
    return $false
}

function Test-MatchesAny([string]$name, [string[]]$patterns) {
    foreach ($pattern in $patterns) {
        if ($name -like $pattern) { return $true }
    }
    return $false
}

$failures = [System.Collections.Generic.List[string]]::new()

# --- Repository -------------------------------------------------------------------------------------------

# -z: NUL-separated, so paths with spaces or non-ASCII names arrive unquoted
$tracked = (git -c core.quotepath=off ls-files -z) -split "`0" | Where-Object { $_ }

foreach ($path in $tracked) {
    if (Test-Allowed $path) { continue }
    # Deleted in the working tree but not committed yet: already dealt with (in CI the tree is a clean checkout)
    if (-not (Test-Path -LiteralPath $path)) { continue }

    $name = Split-Path $path -Leaf

    if (Test-MatchesAny $name $gameFormatPatterns) {
        $failures.Add("Game-format file is tracked: $path")
    }
    elseif (Test-MatchesAny $name $oodlePatterns) {
        $failures.Add("Oodle binary is tracked: $path")
    }
}

foreach ($path in $tracked) {
    if (Test-Allowed $path) { continue }
    # This script names the patterns it looks for
    if ($path -eq '.github/scripts/release-checks.ps1') { continue }
    if ($sourceExtensions -notcontains [System.IO.Path]::GetExtension($path).ToLowerInvariant()) { continue }
    if (-not (Test-Path -LiteralPath $path)) { continue }
    if ((Get-Item -LiteralPath $path).Length -gt $maxScanBytes) { continue }

    $lineNumber = 0
    foreach ($line in [System.IO.File]::ReadLines((Join-Path $repoRoot $path))) {
        $lineNumber++
        if ($line -match $personalPathRegex) {
            $failures.Add("Personal path in source: ${path}:$lineNumber")
        }
    }
}

# --- Release folder ---------------------------------------------------------------------------------------

if ($ReleaseDir) {
    if (-not (Test-Path $ReleaseDir)) {
        $failures.Add("Release folder not found: $ReleaseDir")
    }
    else {
        $releaseRoot = (Resolve-Path $ReleaseDir).Path

        foreach ($folder in @('Logs', 'Crash Logs')) {
            if (Test-Path (Join-Path $releaseRoot $folder)) {
                $failures.Add("Runtime folder in release output (the app was run from it): $folder")
            }
        }

        foreach ($file in Get-ChildItem $releaseRoot -Recurse -File) {
            if (Test-MatchesAny $file.Name $oodlePatterns) {
                $failures.Add("Oodle binary in release output: $($file.FullName.Substring($releaseRoot.Length + 1))")
            }
            elseif (Test-MatchesAny $file.Name $gameFormatPatterns) {
                $relative = $file.FullName.Substring($releaseRoot.Length + 1) -replace '\\', '/'
                if (-not (Test-Allowed "release/$relative")) {
                    $failures.Add("Game-format file in release output: $relative")
                }
            }
        }
    }
}

# --- Report -----------------------------------------------------------------------------------------------

if ($failures.Count -gt 0) {
    foreach ($failure in $failures) {
        # GitHub Actions shows ::error lines as annotations on the run
        if ($env:GITHUB_ACTIONS) { Write-Output "::error::$failure" } else { Write-Output "ERROR: $failure" }
    }
    Write-Output ""
    Write-Output "$($failures.Count) release check(s) failed. Fix them, or list intended exceptions in .github/release-checks-allow.txt."
    exit 1
}

Write-Output "Release checks passed."
