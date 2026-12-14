<!--
  GIT-09 - Mandatory PR template for UserManagementSystem.
  Fill in EVERY section. Do not delete headings: the "pr-template-check"
  workflow fails the PR if a section is missing, if "Requirement ID" is empty,
  or if not exactly ONE PR Type is ticked.
  Write "NA" where a section does not apply. Never invent test results.
-->

## 1. Feature / Bug Definition

Requirement ID: <!-- e.g. CR-201, BUG-101, SUG-001 -->

Feature or bug description:

Acceptance criteria:
- 
- 

## 2. PR Type

<!-- Tick exactly ONE by changing [ ] to [x] -->
- [ ] CR - New Feature / Change Request
- [ ] Bug - Defect Fix
- [ ] Suggestion - Low-Priority Improvement

## 3. List of Files Changed

| File Name / Path | Change Type (Added / Modified / Deleted) | Purpose of Change |
| --- | --- | --- |
|  |  |  |

## 4. Purpose of Changes

<!-- Why the changes are required and how they address the requirement. -->

## 5. Implementation Details

<!-- Technical approach and important design decisions. Mention the layer(s) changed. -->

## 6. Claude Skills Used

| Skill Name | Purpose | Outcome |
| --- | --- | --- |
|  |  |  |

## 7. Claude Subagents Used

| Subagent Name | Assigned Responsibility | Outcome |
| --- | --- | --- |
|  |  |  |

## 8. Hooks, Plugins and MCP Integrations Used

<!-- Configurations or integrations used during implementation and validation,
     e.g. PreToolUse block-dangerous hook, PostToolUse format-and-build hook, GitHub MCP, Playwright MCP. -->

## 9. Database Changes

- [ ] No database changes
- [ ] New migration
- [ ] Existing schema changes
- [ ] Data migration

Migration details and rollback considerations:

## 10. Testing Details

| Test Scenario | Test Type (Unit / Integration / Manual) | Actual Result |
| --- | --- | --- |
|  |  |  |

Build status:

Test execution status:

Known limitations:

## 11. Impact Analysis

Affected modules:

Backward compatibility:

Security impact:

Performance impact:

## 12. Screenshots / Evidence

<!-- Attach UI screenshots, test results or execution logs. -->

## 13. Reviewer Checklist

- [ ] Acceptance criteria are satisfied.
- [ ] Common development instructions are followed.
- [ ] Architecture standards are followed.
- [ ] No unrelated changes are included.
- [ ] No secrets are committed.
- [ ] Security and performance are reviewed.
- [ ] Build and relevant tests pass.
- [ ] Database changes are reviewed.
- [ ] AI-generated code is manually verified.
- [ ] Documentation is updated.

## 14. Rollback Plan

<!-- How the changes can be safely reverted if an issue is found after merging. -->

---

## Automated Code Quality Validation

| Validation | Status (Pass / Fail / NA) | Remarks |
| --- | --- | --- |
| Single Responsibility Principle |  |  |
| Function length validation (max 30 lines) |  |  |
| Function purpose documentation |  |  |
| Function creation date |  |  |
| PascalCase naming |  |  |
| camelCase naming |  |  |
| Function parameter indentation |  |  |
| Maximum parameter count (max 5) |  |  |
| Duplicate code validation |  |  |
| Code complexity validation |  |  |
| Security validation |  |  |
| Build validation (Pass / Fail) |  |  |
| Unit test execution (Pass / Fail / Not Run) |  |  |
| Integration test execution (Pass / Fail / Not Run) |  |  |

## Claude Skills Executed

| Skill Name | Execution Purpose | Actual Outcome |
| --- | --- | --- |
|  |  |  |

## Automated PR Review Summary

- Critical findings:
- High findings:
- Medium findings:
- Low findings:
- Resolved findings:
- Outstanding findings:

## Coding Standard Exceptions

<!-- Approved exceptions, business justification, affected files and approval reference. Write "None" if not applicable. -->

## Developer Confirmation

- [ ] All applicable methods follow the single responsibility principle.
- [ ] All required functions contain meaningful documentation.
- [ ] All required functions contain valid creation dates.
- [ ] All naming conventions are followed.
- [ ] All function parameters are properly formatted.
- [ ] Automated review comments have been addressed.
- [ ] No analyzer or quality check has been bypassed.
- [ ] All reported execution results are accurate.
