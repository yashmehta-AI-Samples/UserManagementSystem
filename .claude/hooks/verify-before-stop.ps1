# Hook: Stop
# Purpose: Claude may not finish a task with failing tests after changing code.
# Runs dotnet test only when code changed since the last passing run.
# Exit 2 = Claude must keep working; stderr tells it why.
# Safety: after 3 blocked attempts in a row Claude is allowed to stop and must report the failure.

$data = [Console]::In.ReadToEnd() | ConvertFrom-Json

$projectDir = $env:CLAUDE_PROJECT_DIR
if (-not $projectDir) { $projectDir = (Get-Location).Path }
Set-Location $projectDir

$pending = '.claude/state/tests-pending.txt'
$attempts = '.claude/state/stop-attempts.txt'
if (-not (Test-Path $pending)) { exit 0 }

$solution = Get-ChildItem -Path . -File | Where-Object { $_.Extension -in '.slnx', '.sln' } | Select-Object -First 1
if (-not $solution) { exit 0 }

$output = dotnet test $solution.Name -nologo -verbosity:quiet 2>&1
if ($LASTEXITCODE -eq 0) {
    Remove-Item $pending, $attempts -ErrorAction SilentlyContinue
    exit 0
}

$count = 0
if (Test-Path $attempts) { $count = [int](Get-Content $attempts) }
$count++
Set-Content -Path $attempts -Value $count

if ($count -ge 3) {
    # Let Claude stop, but tell the developer clearly (JSON on stdout is shown as a system message).
    Remove-Item $attempts -ErrorAction SilentlyContinue
    Write-Output '{"systemMessage": "Stop hook: tests are still failing after 3 attempts. Do not raise a PR until they pass."}'
    exit 0
}

[Console]::Error.WriteLine("Tests are failing (Stop hook, attempt $count of 3). Fix them before finishing, or report the failure honestly:")
$output | Select-String -Pattern 'Failed|error|Total tests|Passed!|Failed!' | Select-Object -First 25 |
    ForEach-Object { [Console]::Error.WriteLine($_.Line) }
exit 2
