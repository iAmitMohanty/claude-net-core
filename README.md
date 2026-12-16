# Task board

A local task list you run from the command line. It stores tasks in a JSON file, assigns each one a numeric id, and can mark a task complete. The solution targets .NET 11 (`net11.0`) and needs the .NET 11 SDK.

The same repository also carries a Claude Code workflow: project instructions, a small permission allow-list, a review skill, a post-edit hook, and notes on context and recovery.

## Run

From the repository root:

```bash
dotnet run --project src/TaskBoard.Cli -- add "Write the checklist"
dotnet run --project src/TaskBoard.Cli -- list
dotnet run --project src/TaskBoard.Cli -- done 1
```

`list` prints each task as `id. [ ] title` while it is open and `id. [x] title` after `done`. An empty board prints `No tasks.`

With no command, or with a command the app does not recognize, it prints usage and exits with code 1. `add` without a title, a blank title, an unknown id, and a file that is not valid JSON also exit with code 1. A successful command exits with code 0.

## Storage

Tasks are written to `tasks.json` in the current directory. That file is listed in `.gitignore`.

Use another file by placing `--file` before the command:

```bash
dotnet run --project src/TaskBoard.Cli -- --file C:\temp\board.json add "Ship the app"
```

The file is created on the first `add`. A missing file is treated as an empty board.

## Projects

| Project | Role |
| --- | --- |
| `ClaudeNetCore.slnx` | Solution |
| `src/TaskBoard.Core` | Board rules, JSON storage, and the `add`, `list`, and `done` commands |
| `src/TaskBoard.Cli` | Console entry point |
| `tests/TaskBoard.Tests` | xUnit tests for the board and the command session |

## Build and test

```bash
dotnet build ClaudeNetCore.slnx
dotnet test ClaudeNetCore.slnx
dotnet format ClaudeNetCore.slnx --verify-no-changes
```

## Claude Code workflow

| Path | Purpose |
| --- | --- |
| `CLAUDE.md` | Project instructions, commands, and safety boundaries |
| `.claude/settings.json` | Allowed `git` and `dotnet` commands, denied secret reads, and the post-edit hook |
| `.claude/skills/review-change/SKILL.md` | Read-only review of the current change |
| `scripts/quick_check.py` | After an edit, reports when a C# file changed. It does not build or undo the edit |
| `docs/WORKFLOW.md` | Plan, checkpoint, and handoff |
| `docs/CONTEXT.md` | What to keep in project files, what stays in chat, and how Git is the recovery point |
| `docs/MCP-INTEGRATION.md` | Checklist before enabling an MCP server. None is enabled |

The hook command is `py -3 scripts/quick_check.py`. Change it if `python` or `python3` is the launcher on another machine. The allow-list is a starting set; confirm it against your Claude Code version. Do not commit tokens or `.env` files.
