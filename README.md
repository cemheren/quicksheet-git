# quicksheet-git

A [QuickSheet](https://github.com/cemheren/QuickSheet) extension that displays Git repository status directly in your spreadsheet cells.

## What it does

Monitor your Git repos at a glance — branch status, uncommitted changes, recent commits, and remote sync state — all rendered as ambient data on your desktop wallpaper.

## Usage

| Cell value | Output |
|---|---|
| `git: status` | `⎇ main │ ●2 staged │ ✎3 modified │ ↑1` |
| `git: branch` | `main` |
| `git: log` | Last 5 commits (one-line format) |
| `git: log 10` | Last 10 commits |
| `git: diff` | List of modified/staged files |
| `git: stash` | Stash count |
| `git: remote` | Remote URL |
| `git: help` | Command reference |

## Install

```bash
# Clone and build
git clone https://github.com/cemheren/quicksheet-git
cd quicksheet-git
dotnet build

# Add to QuickSheet extensions directory
# See QuickSheet docs for extension installation
```

## Requirements

- .NET 9.0 SDK
- Git installed and on PATH
- A Git repository in the working directory

## Protocol

Uses the QuickSheet JSON-lines stdin/stdout protocol:

```json
→ {"input": "status"}
← {"output": "⎇ main │ ✎2 modified │ ✓ clean"}
```

## Why

Your desktop wallpaper becomes a live Git dashboard. See at a glance:
- Which branch you're on
- Whether you have uncommitted work
- If you need to push/pull
- Recent commit history

No context switching. No opening a terminal. Just glance at your desktop.

## License

MIT

## Links

- [QuickSheet](https://github.com/cemheren/QuickSheet) — the desktop wallpaper spreadsheet
- [Extension Protocol](https://github.com/cemheren/QuickSheet/blob/main/docs/extensions.md)
