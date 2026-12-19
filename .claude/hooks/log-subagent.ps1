# Hook: SubagentStop
# Purpose: record every subagent that finished, as evidence for the PR section
# "Claude Subagents Used". Log file: .claude/logs/subagents.log (not committed). Always exits 0.

$ErrorActionPreference = 'SilentlyContinue'
$data = [Console]::In.ReadToEnd() | ConvertFrom-Json

$projectDir = $env:CLAUDE_PROJECT_DIR
if (-not $projectDir) { $projectDir = (Get-Location).Path }
$logDir = Join-Path $projectDir '.claude/logs'
New-Item -ItemType Directory -Force -Path $logDir | Out-Null

$agent = [string]$data.agent_type
if (-not $agent) { $agent = 'unknown' }
$branch = (git -C $projectDir rev-parse --abbrev-ref HEAD 2>$null)

$line = '{0} | agent={1} | branch={2} | agent_id={3} | session={4}' -f `
    (Get-Date -Format 'yyyy-MM-dd HH:mm:ss'), $agent, $branch, $data.agent_id, $data.session_id
Add-Content -Path (Join-Path $logDir 'subagents.log') -Value $line

exit 0
