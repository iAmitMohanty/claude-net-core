# Governed task workflow

## Before implementation
1. Run `git status --short`.
2. Inspect the relevant code, project files, and tests.
3. Ask Claude Code for a plan containing: cause/requirement, files, behavior,
   tests, dependencies, risks, and rollback/recovery approach.
4. Review the plan and approve only the intended scope.

## During implementation
- Make small changes.
- Keep edits within authorized paths.
- Ask before package installation, network access, destructive actions,
  database changes, deployment, or infrastructure changes.
- Delegate only bounded, independent investigations. Keep shared design and
  final integration decisions in the main session.

## After implementation
1. Inspect `git status --short` and `git diff`.
2. Run `dotnet test ClaudeNetCore.slnx` for a board change. Run a narrower test filter when the change is smaller.
3. Review generated files and hook output.
4. Confirm no secrets or unrelated files were included.
5. Commit only after review and only when requested.

## Checkpoint
Copy this block into the task notes when the work is ready to pause or hand off. A reviewed Git commit is the recovery point. Leave the recovery line as "not committed" until that commit exists.

```text
## Checkpoint
- Objective:
- Files changed:
- Commands and results:
- Open risks:
- Next safe step:
- Recovery: not committed
```

## Context handoff
Before compacting or switching sessions, record:
- Objective and acceptance criteria
- Decisions and reasons
- Files changed
- Commands and test results
- Open questions and blockers
- Next safe step

Use `CLAUDE.md` for stable project guidance, `docs/CONTEXT.md` for how context
and memory work in this repo, documentation or issue notes for task-specific
decisions, and Git commits for durable recovery. Do not rely on chat history
or compaction as the only record.
