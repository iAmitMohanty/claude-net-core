---
name: review-change
description: Review the current Git changes for correctness, security, maintainability, and test coverage without modifying files.
disable-model-invocation: true
---

# Review Change

Review only the current change set. Do not edit files, stage changes, commit, or run destructive commands.

## Procedure
1. Inspect `git status --short` and the complete relevant diff.
2. Identify the purpose of the change and the files affected.
3. Review for correctness, error handling, security, compatibility, and maintainability.
4. Check whether tests cover the changed behavior.
5. Do not assume tests passed; report only checks actually run.
6. Do not expose secrets found in files or command output. If a likely secret is encountered, report the file and location without reproducing its value.

## Output
Return:
- Change summary
- Findings ordered by severity, with file and line references
- Missing or recommended tests
- Commands/checks run and their results
- Any uncertainty or limitation

If no findings are identified, say so and state the scope reviewed.
