# Project Instructions

## Project overview
- This repository is a small .NET task board plus the governed Claude Code workflow around it.
- Solution: `ClaudeNetCore.slnx`. Target framework: `net11.0`.
- `src/TaskBoard.Core` holds the board, JSON file storage, and command session.
- `src/TaskBoard.Cli` is the console app. It reads and writes `tasks.json` in the working directory, or the path given by `--file`.
- `tests/TaskBoard.Tests` is the xUnit project.
- Commands: `add <title>`, `list`, and `done <id>`.
- Follow the existing nullable and implicit-usings settings. Do not add a package unless the task requires it.

## Working rules
- Inspect `git status` and relevant code before making changes.
- Prefer small, focused changes; avoid unrelated refactoring and new dependencies.
- Preserve existing public API contracts unless the task explicitly requires a change.
- Do not hardcode credentials, tokens, connection strings, or other secrets.
- Do not read `.env`, secret files, or local credential stores unless explicitly authorized.

## Build and test
- Build: `dotnet build ClaudeNetCore.slnx`
- Test: `dotnet test ClaudeNetCore.slnx`
- Format check: `dotnet format --verify-no-changes`
- Run the app: `dotnet run --project src/TaskBoard.Cli -- list`
- Run the narrowest relevant tests first, then broader checks when practical.
- Never claim a check passed unless it was actually executed.
- If a prerequisite is unavailable (for example, a database), report that clearly rather than silently skipping it.

## Safety boundaries
- Do not deploy, publish, modify production systems, or run destructive database operations without explicit approval.
- Ask before installing packages, accessing external services, or changing infrastructure.
- Treat MCP servers and external tools as separate trust boundaries. Use scoped, least-privilege credentials.
- Do not print secrets or include them in logs, prompts, reports, or commits.

## Change workflow
1. Inspect the repository and current Git state.
2. Explain the cause/requirement, proposed files, tests, and risks.
3. Wait for approval before making non-trivial changes.
4. Implement the smallest suitable change.
5. Review `git diff` and `git status`.
6. Run relevant build, test, and formatting checks.
7. Summarize changed files, checks and results, and remaining risks.
8. Do not create commits unless explicitly requested.

## Completion report
Include:
- Summary of changes
- Files changed
- Commands/tests executed and their actual results
- Checks not run and why
- Remaining risks or follow-up work
