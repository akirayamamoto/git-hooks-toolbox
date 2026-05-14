# Appended to $PROFILE by setup.ps1 -InstallWrapper. Baked git path is set at install time.
function git {
    if ($args.Count -ge 2 -and $args[0] -eq 'worktree' -and $args[1] -eq 'add') {
        $env:GIT_WORKTREE_SOURCE = $PWD.Path
    }
    & '@REAL_GIT@' @args
}
