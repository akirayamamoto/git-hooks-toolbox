namespace GitHooksToolbox.Tasks.WorktreeFileCopy;

public static class PatternFileResolver
{
    public static string? Resolve(string repoRoot)
        => Resolve(repoRoot, Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));

    public static string? Resolve(string repoRoot, string userHome)
    {
        var repoLevel = Path.Combine(repoRoot, ".worktreeinclude");
        if (File.Exists(repoLevel)) return repoLevel;
        var homeLevel = Path.Combine(userHome, ".worktreeinclude");
        if (File.Exists(homeLevel)) return homeLevel;
        return null;
    }
}
