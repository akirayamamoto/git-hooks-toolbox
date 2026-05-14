#!/bin/sh
# Interposed via PATH ahead of the real git. Sets GIT_WORKTREE_SOURCE on
# `git worktree add` so the toolbox hook copies local files from the
# user's actual CWD. Real git path is baked at install time.
if [ "$1" = "worktree" ] && [ "$2" = "add" ]; then
    export GIT_WORKTREE_SOURCE="$PWD"
fi
exec "@REAL_GIT@" "$@"
