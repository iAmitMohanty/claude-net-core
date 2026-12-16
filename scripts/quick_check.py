#!/usr/bin/env python3
"""Small, read-only PostToolUse hook for Claude Code.

The hook validates its event payload and reports whether a changed C# file was
seen. It deliberately does not build, format, modify files, or access the network.
Replace the final reporting behavior with a fast project-specific check only
after validating the event schema and runtime on every supported OS.
"""

import json
import os
import sys
from pathlib import Path


def main() -> int:
    try:
        event = json.load(sys.stdin)
    except (json.JSONDecodeError, OSError):
        print("quick-check: unable to parse hook event; skipping safely")
        return 0

    tool_name = event.get("tool_name")
    tool_input = event.get("tool_input")
    if not isinstance(tool_input, dict):
        print("quick-check: missing or invalid tool_input; skipping safely")
        return 0

    file_path = tool_input.get("file_path")
    if not isinstance(file_path, str) or not file_path.strip():
        print(f"quick-check: no file_path for tool {tool_name!r}; skipping")
        return 0

    path = Path(file_path)
    if not path.is_absolute():
        path = Path.cwd() / path

    try:
        resolved = path.resolve(strict=False)
        repo = Path.cwd().resolve()
        resolved.relative_to(repo)
    except (OSError, ValueError):
        print("quick-check: changed path is outside the working directory; skipping")
        return 0

    if resolved.suffix.lower() == ".cs":
        print(f"quick-check: C# file changed: {os.path.relpath(resolved, repo)}")
        print("quick-check: run the relevant dotnet build/test checks before completion")
    else:
        print("quick-check: no C# validation needed for this file")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
