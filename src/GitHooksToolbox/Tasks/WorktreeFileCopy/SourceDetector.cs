using GitHooksToolbox.Util;

namespace GitHooksToolbox.Tasks.WorktreeFileCopy;

public static class SourceDetector
{
    public static async Task<string?> FindAsync(string destWorktree, CancellationToken ct)
    {
        // Tier 1: explicit env var.
        var env = Environment.GetEnvironmentVariable("GIT_WORKTREE_SOURCE");
        if (!string.IsNullOrEmpty(env) && Directory.Exists(env))
        {
            var resolved = Path.GetFullPath(env);
            if (!Paths.PathsEqual(resolved, destWorktree)
                && await GitCli.IsSameRepoAsync(resolved, destWorktree, ct))
                return resolved;
        }

        // Tier 2: newest .git/index mtime among siblings.
        var worktrees = await GitCli.ListWorktreesAsync(destWorktree, ct);
        string? best = null;
        DateTime bestMtime = DateTime.MinValue;
        foreach (var wt in worktrees)
        {
            if (Paths.PathsEqual(wt, destWorktree)) continue;
            var indexPath = await GitCli.WorktreeIndexPathAsync(wt, ct);
            if (indexPath is null) continue;
            try
            {
                var mtime = File.GetLastWriteTimeUtc(indexPath);
                if (mtime > bestMtime) { bestMtime = mtime; best = wt; }
            }
            catch (IOException) { /* skip */ }
        }
        if (best is not null) return best;

        // Tier 3: main worktree.
        var main = await GitCli.MainWorktreeAsync(destWorktree, ct);
        if (main is not null && Paths.PathsEqual(main, destWorktree)) return null;
        return main;
    }
}
