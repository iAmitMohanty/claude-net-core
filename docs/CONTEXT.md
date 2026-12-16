# Context, memory, and recovery

## What lasts
- `CLAUDE.md` is the durable project memory: architecture, commands, safety rules, and the change workflow. Update it when those facts change.
- `docs/WORKFLOW.md` is the plan, checkpoint, and handoff procedure.
- `docs/MCP-INTEGRATION.md` is the rule for any MCP server. No server is enabled in this repository.
- A reviewed Git commit is the recovery point for code. Chat history is not.

## What does not last
- The Claude Code conversation, including a compacted summary, is disposable working memory.
- Do not store decisions only in chat. Before compacting or switching sessions, copy the handoff list from `docs/WORKFLOW.md` into the task notes and fill in the checkpoint block.
- Hook output is a reminder about the file that just changed. It is not a build result and it is not a security boundary.

## Secrets
- Do not put tokens, passwords, connection strings, or API keys in `CLAUDE.md`, chat notes, checkpoints, hooks, or MCP config.
- Keep credentials in environment variables or a secret manager. `.gitignore` already excludes `.env`, `.env.*` (except `.env.example`), and `secrets/`.
- `.claude/settings.json` denies reads of those paths. A hook still runs with your user permissions, so do not teach a hook to print secret files.

## Recovery
1. Initialize Git in this folder before relying on it for recovery. This starter does not create a repository for you.
2. Inspect `git status --short` and `git diff` before any commit.
3. Commit only when asked. Record the commit id in the checkpoint's recovery line.
4. To return to the last reviewed point, check out that commit. Do not rewrite published history to recover a file.
5. If a PostToolUse hook fails, the edit is already on disk. Use Git, not the hook, to restore the previous contents.
