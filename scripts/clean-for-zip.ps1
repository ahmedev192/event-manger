# Remove Visual Studio + build artifacts (safe to run before zipping the repo).
# Run from anywhere:
#   powershell -ExecutionPolicy Bypass -File "C:\path\to\Eveny-Manager\scripts\clean-for-zip.ps1"

$ErrorActionPreference = 'SilentlyContinue'
$root = Split-Path -Parent $PSScriptRoot

$removed = New-Object System.Collections.Generic.List[string]

function Remove-Tree($path) {
    if (Test-Path -LiteralPath $path) {
        Remove-Item -LiteralPath $path -Recurse -Force -ErrorAction SilentlyContinue
        [void]$script:removed.Add($path)
    }
}

Get-ChildItem -LiteralPath $root -Recurse -Force -Directory | ForEach-Object {
    if ($_.Name -eq 'bin' -or $_.Name -eq 'obj' -or $_.Name -eq '.vs' -or $_.Name -eq 'TestResults') {
        Remove-Tree $_.FullName
    }
}

Get-ChildItem -LiteralPath $root -Recurse -Force -File | ForEach-Object {
    $n = $_.Name
    if ($n -match '\.(csproj|pubxml)\.user$' -or $n -eq 'serviceDependencies.local.json.user') {
        Remove-Item -LiteralPath $_.FullName -Force -ErrorAction SilentlyContinue
        [void]$removed.Add($_.FullName)
    }
}

foreach ($pat in @('*.suo', '*.userosscache', '*.sln.docstates', '*.DotSettings.user')) {
    Get-ChildItem -LiteralPath $root -Recurse -Force -Filter $pat -File | ForEach-Object {
        Remove-Item -LiteralPath $_.FullName -Force -ErrorAction SilentlyContinue
        [void]$removed.Add($_.FullName)
    }
}

Write-Host "Clean-for-zip: removed $($removed.Count) paths under $root"
if ($removed.Count -gt 0 -and $removed.Count -le 40) {
    $removed | ForEach-Object { Write-Host "  $_" }
} elseif ($removed.Count -gt 40) {
    $removed | Select-Object -First 25 | ForEach-Object { Write-Host "  $_" }
    Write-Host "  ... and $($removed.Count - 25) more"
}
