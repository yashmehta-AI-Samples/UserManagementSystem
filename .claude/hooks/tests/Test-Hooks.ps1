# Runs every PreToolUse / SubagentStop hook scenario with sample input and prints PASS / FAIL.
# Run from the repository root:
#   powershell -NoProfile -ExecutionPolicy Bypass -File .claude\hooks\tests\Test-Hooks.ps1

$env:CLAUDE_PROJECT_DIR = (git rev-parse --show-toplevel).Trim()
$hooks = Join-Path $env:CLAUDE_PROJECT_DIR '.claude/hooks'
$p = $env:CLAUDE_PROJECT_DIR -replace '\\', '/'

function Invoke-Hook([string]$script, [string]$json) {
    $json | powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $hooks $script) 2>&1 | Out-Null
    return $LASTEXITCODE
}

$cases = @(
    @('Block push to master', 'block-dangerous-commands.ps1', '{"tool_name":"Bash","tool_input":{"command":"git push origin master"}}', 2),
    @('Allow push of feature branch', 'block-dangerous-commands.ps1', '{"tool_name":"Bash","tool_input":{"command":"git push -u origin feature/CR-201-user-management"}}', 0),
    @('Block force push', 'block-dangerous-commands.ps1', '{"tool_name":"Bash","tool_input":{"command":"git push --force origin feature/CR-201"}}', 2),
    @('Block database drop', 'block-dangerous-commands.ps1', '{"tool_name":"Bash","tool_input":{"command":"dotnet ef database drop --force"}}', 2),
    @('Block DROP TABLE', 'block-dangerous-commands.ps1', '{"tool_name":"Bash","tool_input":{"command":"sqlcmd -Q \"DROP TABLE AspNetUsers\""}}', 2),
    @('Block PR merge by Claude', 'block-dangerous-commands.ps1', '{"tool_name":"Bash","tool_input":{"command":"gh pr merge 12 --squash"}}', 2),
    @('Allow dotnet test', 'block-dangerous-commands.ps1', '{"tool_name":"Bash","tool_input":{"command":"dotnet test"}}', 0),
    @('Block reading .env', 'protect-files.ps1', "{`"tool_name`":`"Read`",`"tool_input`":{`"file_path`":`"$p/.env`"}}", 2),
    @('Block reading production settings', 'protect-files.ps1', "{`"tool_name`":`"Read`",`"tool_input`":{`"file_path`":`"$p/src/UserManagement.Web/appsettings.Production.json`"}}", 2),
    @('Block editing .editorconfig', 'protect-files.ps1', "{`"tool_name`":`"Edit`",`"tool_input`":{`"file_path`":`"$p/.editorconfig`",`"old_string`":`"error`",`"new_string`":`"none`"}}", 2),
    @('Block editing CI workflow', 'protect-files.ps1', "{`"tool_name`":`"Edit`",`"tool_input`":{`"file_path`":`"$p/.github/workflows/ci.yml`",`"old_string`":`"a`",`"new_string`":`"b`"}}", 2),
    @('Block hardcoded password', 'protect-files.ps1', "{`"tool_name`":`"Write`",`"tool_input`":{`"file_path`":`"$p/src/UserManagement.Web/Db.cs`",`"content`":`"var cs = \`"Server=.;User Id=sa;Password=Secret123;\`";`"}}", 2),
    @('Allow normal code edit', 'protect-files.ps1', "{`"tool_name`":`"Edit`",`"tool_input`":{`"file_path`":`"$p/src/UserManagement.Web/Program.cs`",`"old_string`":`"a`",`"new_string`":`"Password = model.Password`"}}", 0),
    @('Log subagent', 'log-subagent.ps1', '{"agent_type":"architecture-reviewer","agent_id":"test","session_id":"test"}', 0)
)

$failed = 0
foreach ($case in $cases) {
    $actual = Invoke-Hook $case[1] $case[2]
    if ($actual -eq $case[3]) { Write-Host ("PASS  {0} (exit {1})" -f $case[0], $actual) -ForegroundColor Green }
    else { Write-Host ("FAIL  {0} (expected {1}, got {2})" -f $case[0], $case[3], $actual) -ForegroundColor Red; $failed++ }
}

Write-Host ''
Write-Host ("{0} of {1} scenarios passed." -f ($cases.Count - $failed), $cases.Count)
Write-Host 'Last lines of .claude/logs/subagents.log:'
Get-Content (Join-Path $env:CLAUDE_PROJECT_DIR '.claude/logs/subagents.log') -Tail 2
exit $failed
