# MCP integration checklist

This repository does not start an MCP server. The governed integration is this checklist. Add a project `.mcp.json` only after the review below passes for one read-only, project-scoped server (for example, an issue tracker).

Before enabling it, review:
- Publisher, source code, package provenance, versioning, and maintenance.
- Exact tools exposed and whether they can read, write, or execute actions.
- Network destinations and what repository or user data is transmitted.
- Data retention, logging, privacy, and incident-response policies.
- Authentication scope and credential storage.

## Credential handling
- Use a dedicated, project-scoped, read-only token.
- Store the token in an environment variable or approved secret manager.
- Never commit the token to `.mcp.json`, `CLAUDE.md`, scripts, or source control.
- Do not print the token to verify it.

## Example configuration pattern

Adapt this to the MCP server's official documentation; this is intentionally
not a ready-to-run server definition:

```json
{
  "mcpServers": {
    "issue-tracker": {
      "command": "REPLACE_WITH_VERIFIED_COMMAND",
      "args": ["REPLACE_WITH_VERIFIED_ARGUMENTS"],
      "env": {
        "ISSUE_TRACKER_TOKEN": "${ISSUE_TRACKER_TOKEN}"
      }
    }
  }
}
```

Keep project configuration free of secret values. Review committed MCP
configuration as project policy before enabling it. Grant write access only
when a specific approved workflow requires it.
