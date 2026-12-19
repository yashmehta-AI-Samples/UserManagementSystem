# Hook: SessionStart
# Purpose: give Claude the current branch and environment at the start of every session.
# Plain text written to stdout is added to Claude's context. Always exits 0.

$ErrorActionPreference = 'SilentlyContinue'
$null = [Console]::In.ReadToEnd()

$projectDir = $env:CLAUDE_PROJECT_DIR
if (-not $projectDir) { $projectDir = (Get-Location).Path }
Set-Location $projectDir

$branch = (git rev-parse --abbrev-ref HEAD 2>$null)
$sdk = (dotnet --version 2>$null)
$changes = @(git status --porcelain 2>$null).Count

Write-Output "Session context from the SessionStart hook:"
Write-Output "- Current branch: $branch"
Write-Output "- .NET SDK: $sdk"
Write-Output "- Uncommitted changes: $changes file(s)"

if ($branch -in @('master', 'main')) {
    Write-Output "- WARNING: you are on '$branch'. Do not change code on this branch."
    Write-Output "  Ask the developer to create a feature/CR-, bugfix/BUG- or suggestion/SUG- branch first."
}

Write-Output "- Before any task read CLAUDE.md, instruction.md and docs/architecture.md."
exit 0
