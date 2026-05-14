# git-hooks-toolbox

Cross-platform git hooks for developer workflows. Currently ships one hook: `post-checkout` copies local files (`.env`, `appsettings.Local.json`, …) from your source worktree into a newly created worktree on `git worktree add`.

Supports **macOS and Windows**.

## Requirements

- Git 2.9.0 or newer (`core.hooksPath` support)
- .NET 10 SDK
- POSIX `sh` (Git for Windows ships this; macOS has it natively)

## Install

```bash
git clone https://github.com/OctopusDeploy/git-hooks-toolbox ~/.git-hooks-toolbox
cd ~/.git-hooks-toolbox
./setup.sh                    # macOS
# or
.\setup.ps1                   # Windows PowerShell

git config --global core.hooksPath ~/.git-hooks-toolbox
```

Update later with `git pull && ./setup.sh`.

## Configure which files are copied

Repo-level: commit a `.worktreeinclude` (gitignore syntax) at the root of any repo. Untracked files matching it get copied to the new worktree.

```
# .worktreeinclude
.env
.env.*
appsettings.Local.json
*.tfvars
```

User-wide fallback: `~/.worktreeinclude` (same syntax). Used when the repo doesn't ship its own. See [`example.worktreeinclude`](./example.worktreeinclude).

Patterns with `..` or leading `/` are rejected for safety.

## Source-worktree detection

When the hook fires on `git worktree add`, it has to find the worktree you were *in* when running the command (the source). Detection order:

1. **`GIT_WORKTREE_SOURCE`** environment variable, if it points to a worktree of the same repo.
2. **Heuristic**: the sibling worktree with the most recently touched `.git/index` (i.e., the worktree you most recently ran any git command in).
3. **Main worktree** as last resort.

Setting `GIT_WORKTREE_SOURCE` explicitly is the only deterministic path. AI agents (Claude Code, Codex) should do this by convention:

```
When creating git worktrees, prefix the command with GIT_WORKTREE_SOURCE="$PWD":

  GIT_WORKTREE_SOURCE="$PWD" git worktree add ../<branch> -b <branch> main
```

### Optional shell wrapper for deterministic auto-detection

```bash
./setup.sh --install-wrapper             # macOS + Git Bash
.\setup.ps1 -InstallWrapper              # Windows PowerShell
```

The wrapper interposes ahead of `git` on PATH and sets `GIT_WORKTREE_SOURCE=$PWD` before every `git worktree add`. Users who install it get deterministic auto-detection from the shell they installed it in. Users who skip it rely on the heuristic.

`cmd.exe` is not supported by the wrapper — those users fall back to the heuristic.

## Troubleshooting

**Hook doesn't fire** — verify `git config --global core.hooksPath` points at the toolbox directory; verify `post-checkout` exists in that directory and is executable.

**Wrong source detected on a CI runner or busy IDE workstation** — background `git status` from an IDE process or CI activity can confuse the heuristic. Set `GIT_WORKTREE_SOURCE` or install the wrapper.

**GitHub Desktop or other tools using a stripped-down git** — they may not invoke hooks at all. Use a regular Git for Windows install for hook support. This affects every hook-based tool, not just this one.

## Development

```bash
dotnet test src/GitHooksToolbox.Tests
```

`docs/superpowers/specs/` contains the design spec; `docs/superpowers/plans/` contains the implementation plan. Both are gitignored locally.
