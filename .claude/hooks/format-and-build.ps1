# Hook: PostToolUse (matcher: Edit|Write|MultiEdit)
# Purpose: after Claude changes C# or Razor code, format the file and build the solution.
# Exit 2 = the edit already happened, but the build errors on stderr are shown to Claude to fix.

$data = [Console]::In.ReadToEnd() | ConvertFrom-Json
$path = [string]$data.tool_input.file_path
if ($path -notmatch '\.(cs|cshtml|csproj)$') { exit 0 }

$projectDir = $env:CLAUDE_PROJECT_DIR
if (-not $projectDir) { $projectDir = (Get-Location).Path }
Set-Location $projectDir

# Remember that code changed, so the Stop hook runs the tests before Claude finishes.
New-Item -ItemType Directory -Force -Path '.claude/state' | Out-Null
Set-Content -Path '.claude/state/tests-pending.txt' -Value (Get-Date -Format o)

$solution = Get-ChildItem -Path . -File | Where-Object { $_.Extension -in '.slnx', '.sln' } | Select-Object -First 1
if (-not $solution) { exit 0 }

if ($path -match '\.cs$') {
    $root = ($projectDir -replace '\\', '/').TrimEnd('/') + '/'
    $relative = ($path -replace '\\', '/')
    if ($relative.ToLowerInvariant().StartsWith($root.ToLowerInvariant())) { $relative = $relative.Substring($root.Length) }
    dotnet format whitespace $solution.Name --include $relative --verbosity quiet 2>&1 | Out-Null
}

$output = dotnet build $solution.Name -nologo -verbosity:quiet -consoleLoggerParameters:ErrorsOnly 2>&1
if ($LASTEXITCODE -ne 0) {
    [Console]::Error.WriteLine('Build failed after this edit (PostToolUse hook). Fix these errors:')
    $output | Select-Object -First 30 | ForEach-Object { [Console]::Error.WriteLine($_) }
    exit 2
}

exit 0
