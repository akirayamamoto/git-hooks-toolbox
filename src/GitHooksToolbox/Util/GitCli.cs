using System.Diagnostics;

namespace GitHooksToolbox.Util;

public static class GitCli
{
    public static async Task<string?> RepoRootAsync(string? cwd, CancellationToken ct)
        => await CaptureAsync(cwd, ["rev-parse", "--show-toplevel"], ct);

    public static async Task<bool> IsCloneAsync(string cwd, CancellationToken ct)
    {
        var gitDir = await CaptureAsync(cwd, ["rev-parse", "--path-format=absolute", "--git-dir"], ct);
        var common = await CaptureAsync(cwd, ["rev-parse", "--path-format=absolute", "--git-common-dir"], ct);
        return gitDir is not null && common is not null && Paths.PathsEqual(gitDir, common);
    }

    public static async Task<bool> IsSameRepoAsync(string a, string b, CancellationToken ct)
    {
        var commonA = await CaptureAsync(a, ["rev-parse", "--path-format=absolute", "--git-common-dir"], ct);
        var commonB = await CaptureAsync(b, ["rev-parse", "--path-format=absolute", "--git-common-dir"], ct);
        return commonA is not null && commonB is not null && Paths.PathsEqual(commonA, commonB);
    }

    public static async Task<IReadOnlyList<string>> ListWorktreesAsync(string cwd, CancellationToken ct)
    {
        var output = await CaptureAsync(cwd, ["worktree", "list", "--porcelain"], ct);
        if (string.IsNullOrEmpty(output)) return [];
        var result = new List<string>();
        foreach (var line in output.Split('\n'))
        {
            if (line.StartsWith("worktree ", StringComparison.Ordinal))
                result.Add(line["worktree ".Length..]);
        }
        return result;
    }

    public static async Task<string?> MainWorktreeAsync(string cwd, CancellationToken ct)
    {
        var worktrees = await ListWorktreesAsync(cwd, ct);
        return worktrees.Count > 0 ? worktrees[0] : null;
    }

    public static async Task<string?> WorktreeIndexPathAsync(string cwd, CancellationToken ct)
    {
        var gitDir = await CaptureAsync(cwd, ["rev-parse", "--absolute-git-dir"], ct);
        if (gitDir is null) return null;
        var indexPath = Path.Combine(gitDir, "index");
        return File.Exists(indexPath) ? indexPath : null;
    }

    public static async Task<string?> CaptureAsync(string? cwd, IReadOnlyList<string> args, CancellationToken ct)
    {
        var psi = new ProcessStartInfo("git")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        if (cwd is not null) psi.WorkingDirectory = cwd;
        foreach (var a in args) psi.ArgumentList.Add(a);

        using var p = Process.Start(psi);
        if (p is null) return null;

        var stdoutTask = p.StandardOutput.ReadToEndAsync(ct);
        var stderrTask = p.StandardError.ReadToEndAsync(ct);
        await p.WaitForExitAsync(ct);
        var stdout = await stdoutTask;
        _ = await stderrTask;

        if (p.ExitCode != 0) return null;
        return stdout.TrimEnd('\n');
    }
}
