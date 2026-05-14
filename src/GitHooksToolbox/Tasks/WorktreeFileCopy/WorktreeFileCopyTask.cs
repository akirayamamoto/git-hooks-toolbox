using GitHooksToolbox.Util;

namespace GitHooksToolbox.Tasks.WorktreeFileCopy;

public sealed class WorktreeFileCopyTask : ITask
{
    private static readonly string ZeroRef = new('0', 40);

    public async Task RunAsync(HookContext ctx, CancellationToken ct)
    {
        // Gate 1: only worktree creation (prev_ref is all zeros)
        if (ctx.Args.Count < 1 || ctx.Args[0] != ZeroRef) return;

        var cwd = Directory.GetCurrentDirectory();

        // Gate 2: skip clone (git_dir == git_common_dir means main worktree → clone case)
        if (await GitCli.IsCloneAsync(cwd, ct)) return;

        var destRoot = await GitCli.RepoRootAsync(cwd, ct);
        if (destRoot is null) return;

        // Source detection
        var source = await SourceDetector.FindAsync(destRoot, ct);
        if (source is null) return;
        if (Paths.PathsEqual(source, destRoot)) return;

        // Cross-repo gate (defense in depth)
        if (!await GitCli.IsSameRepoAsync(source, destRoot, ct)) return;

        // Pattern file resolution (destination's .worktreeinclude, else home)
        var patternFile = PatternFileResolver.Resolve(destRoot);
        if (patternFile is null) return;

        // Pattern hardening — validate lines, write filtered version to a temp file
        var lines = await File.ReadAllLinesAsync(patternFile, ct);
        var filtered = PatternValidator.Filter(lines);
        if (filtered.Count == 0) return;

        var tempPattern = Path.GetTempFileName();
        try
        {
            await File.WriteAllLinesAsync(tempPattern, filtered, ct);
            var matches = await PatternMatcher.GetMatchesAsync(source, tempPattern, ct);
            if (matches.Count == 0) return;
            await Console.Out.WriteLineAsync($"Info: Source worktree detection: {source}");
            await FileCopier.CopyAsync(matches, source, destRoot, ct);
        }
        finally
        {
            try { File.Delete(tempPattern); } catch { /* best-effort */ }
        }
    }
}
