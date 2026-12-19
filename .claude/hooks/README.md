# Claude Code hooks - UserManagementSystem

Configured in `.claude/settings.json`. All scripts are PowerShell and run through
`powershell.exe -NoProfile -ExecutionPolicy Bypass -File ...`, so they work on Windows
without changing the machine's execution policy and without Git Bash.

| Event | Script | What it does | Exit 2 means |
| --- | --- | --- | --- |
| SessionStart | session-start.ps1 | Adds branch, SDK and a warning on master to Claude's context | (not used) |
| PreToolUse: Bash | block-dangerous-commands.ps1 | Blocks push to master, force push, --no-verify, reset --hard, PR merge/approve, ruleset changes, database drop, DROP/TRUNCATE, recursive delete, user-secrets access | Command blocked |
| PreToolUse: Read, Edit, Write | protect-files.ps1 | Blocks secret files, edits to governance files, hardcoded credentials | Tool call blocked |
| PostToolUse: Edit, Write | format-and-build.ps1 | Formats the changed .cs file and builds the solution | Build errors shown to Claude |
| SubagentStop | log-subagent.ps1 | Appends the subagent name to .claude/logs/subagents.log | (not used) |
| Stop | verify-before-stop.ps1 | Runs dotnet test if code changed; Claude cannot finish with failing tests (max 3 tries) | Claude keeps working |

Test all PreToolUse and SubagentStop scenarios:

```
powershell -NoProfile -ExecutionPolicy Bypass -File .claude\hooks\tests\Test-Hooks.ps1
```

Changes to these files are governance changes: separate PR, Code Owner approval.
