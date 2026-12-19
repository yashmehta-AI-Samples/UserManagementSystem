# Hook: PreToolUse (matcher: Read|Edit|Write|MultiEdit|NotebookEdit)
# Purpose:
#   1. Block reading or editing secret files.
#   2. Block edits to governance and quality-gate files (AUTO-15).
#   3. Block writing hardcoded credentials into any file (CS-017).
# Exit 2 = block the tool call; stderr is shown to Claude.

$data = [Console]::In.ReadToEnd() | ConvertFrom-Json
$tool = [string]$data.tool_name
$path = [string]$data.tool_input.file_path
if (-not $path) { $path = [string]$data.tool_input.notebook_path }
if (-not $path) { exit 0 }

$projectDir = $env:CLAUDE_PROJECT_DIR
if (-not $projectDir) { $projectDir = (Get-Location).Path }
$root = (($projectDir -replace '\\', '/').TrimEnd('/') + '/').ToLowerInvariant()
$normalized = ($path -replace '\\', '/').ToLowerInvariant()
$relative = if ($normalized.StartsWith($root)) { $normalized.Substring($root.Length) } else { $normalized }

function Block([string]$reason) {
    [Console]::Error.WriteLine("BLOCKED by PreToolUse hook: $reason")
    [Console]::Error.WriteLine("File: $relative")
    exit 2
}

# 1. Secret files: no tool may read or change them.
$secretPatterns = @(
    '(^|/)\.env$',
    '(^|/)\.env\.(?!example$)[^/]+$',
    '(^|/)secrets\.json$',
    '(^|/)appsettings\.production\.json$',
    '(^|/)appsettings\.[^/]*\.local\.json$',
    '\.(pfx|p12|pem|key|snk)$',
    '/microsoft/usersecrets/'
)
foreach ($pattern in $secretPatterns) {
    if ($relative -match $pattern) { Block 'Access to secret files is not allowed. Secrets live in User Secrets only.' }
}

$isWrite = $tool -in @('Edit', 'Write', 'MultiEdit', 'NotebookEdit')
if (-not $isWrite) { exit 0 }

# 2. Governance files: changes need a human-made PR approved by the code owners.
$protectedPatterns = @(
    '^\.editorconfig$',
    '^directory\.build\.props$',
    '^directory\.packages\.props$',
    '^stylecop\.json$',
    '^global\.json$',
    '^tools/',
    '^\.github/',
    '^\.claude/settings\.json$',
    '^\.claude/hooks/',
    '^\.mcp\.json$',
    '^claude\.md$',
    '^instruction\.md$'
)
foreach ($pattern in $protectedPatterns) {
    if ($relative -match $pattern) {
        Block 'This is a governance or quality-gate file. A developer must change it in a separate PR approved by the code owners.'
    }
}

# 3. Hardcoded credentials in the new content.
$newText = @($data.tool_input.content, $data.tool_input.new_string)
if ($data.tool_input.edits) { $newText += @($data.tool_input.edits | ForEach-Object { $_.new_string }) }
$content = ($newText | Where-Object { $_ }) -join "`n"

$credentialPatterns = @(
    '(?i)\b(password|pwd)=[^;"''\s{]+',
    '(?i)\buser id=[^;"''\s]+;',
    '(?i)"[a-z]*password"\s*:\s*"[^"<]+"',
    '(?i)(api[_-]?key|client[_-]?secret|access[_-]?token)\s*[:=]\s*["''][a-z0-9_\-]{16,}["'']'
)
foreach ($pattern in $credentialPatterns) {
    if ($content -match $pattern) {
        Block 'Hardcoded credentials detected (CS-017, Critical). Read secrets from configuration / User Secrets instead.'
    }
}

exit 0
