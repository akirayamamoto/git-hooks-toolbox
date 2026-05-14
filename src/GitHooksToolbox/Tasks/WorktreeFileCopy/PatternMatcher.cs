using GitHooksToolbox.Util;

namespace GitHooksToolbox.Tasks.WorktreeFileCopy;

public static class PatternMatcher
{
    public static async Task<IReadOnlyList<string>> GetMatchesAsync(string sourceWorktree, string patternFile, CancellationToken ct)
    {
        var stdout = await GitCli.CaptureAsync(
            sourceWorktree,
            ["ls-files", "--others", "--ignored", $"--exclude-from={patternFile}"],
            ct);
        if (string.IsNullOrEmpty(stdout)) return [];
        return stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries);
    }
}
