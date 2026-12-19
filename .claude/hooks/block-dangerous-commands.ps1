# Hook: PreToolUse (matcher: Bash)
# Purpose: block shell commands that bypass GitHub governance or can destroy data.
# Exit 2 = block the command; the message on stderr is shown to Claude.

$data = [Console]::In.ReadToEnd() | ConvertFrom-Json
$command = [string]$data.tool_input.command
if ([string]::IsNullOrWhiteSpace($command)) { exit 0 }

$rules = @(
    @{ Pattern = 'git\s+push\b.*[\s:](master|main)(\s|$)'; Reason = 'Direct push to master is not allowed. Push a feature branch and raise a PR.' },
    @{ Pattern = 'git\s+push\b.*(\s--force\b|\s--force-with-lease\b|\s-f(\s|$))'; Reason = 'Force push is not allowed.' },
    @{ Pattern = 'git\s+(commit|push)\b.*--no-verify'; Reason = 'Skipping Git hooks with --no-verify is not allowed.' },
    @{ Pattern = 'git\s+reset\s+--hard'; Reason = 'git reset --hard can destroy work. Ask the developer to run it.' },
    @{ Pattern = 'git\s+branch\s+-D\s+(master|main)\b'; Reason = 'Deleting master is not allowed.' },
    @{ Pattern = 'gh\s+pr\s+merge\b'; Reason = 'Claude must not merge pull requests. A human reviewer merges after approval.' },
    @{ Pattern = 'gh\s+pr\s+review\b.*--approve'; Reason = 'Claude must not approve pull requests.' },
    @{ Pattern = 'gh\s+api\b.*(rulesets|/protection)'; Reason = 'Changing branch protection or rulesets is not allowed.' },
    @{ Pattern = 'dotnet\s+ef\s+database\s+drop'; Reason = 'Dropping the database is not allowed.' },
    @{ Pattern = '\b(DROP\s+(TABLE|DATABASE|SCHEMA)|TRUNCATE\s+TABLE)\b'; Reason = 'Destructive SQL (DROP / TRUNCATE) is not allowed.' },
    @{ Pattern = '\brm\s+-[a-z]*(rf|fr)'; Reason = 'Recursive force delete (rm -rf) is not allowed.' },
    @{ Pattern = 'Remove-Item\b.*-Recurse'; Reason = 'Recursive delete is not allowed. Ask the developer to delete folders.' },
    @{ Pattern = 'dotnet\s+user-secrets\s+(list|remove|clear)'; Reason = 'Reading or changing user secrets is not allowed.' }
)

foreach ($rule in $rules) {
    if ($command -match $rule.Pattern) {
        [Console]::Error.WriteLine("BLOCKED by PreToolUse hook: $($rule.Reason)")
        [Console]::Error.WriteLine("Command: $command")
        exit 2
    }
}

# A plain "git push" while master is checked out also pushes to master.
if ($command -match '^\s*git\s+push(\s+origin)?(\s+HEAD)?\s*$') {
    $projectDir = $env:CLAUDE_PROJECT_DIR
    if (-not $projectDir) { $projectDir = (Get-Location).Path }
    $branch = (git -C $projectDir rev-parse --abbrev-ref HEAD 2>$null)
    if ($branch -in @('master', 'main')) {
        [Console]::Error.WriteLine("BLOCKED by PreToolUse hook: the current branch is $branch. Direct push to master is not allowed.")
        exit 2
    }
}

exit 0
