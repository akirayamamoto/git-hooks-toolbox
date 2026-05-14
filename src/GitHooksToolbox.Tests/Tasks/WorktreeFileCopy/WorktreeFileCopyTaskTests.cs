using GitHooksToolbox.Tasks.WorktreeFileCopy;
using GitHooksToolbox.Tests.TestUtil;
using Xunit;

namespace GitHooksToolbox.Tests.Tasks.WorktreeFileCopy;

public class WorktreeFileCopyTaskTests
{
    [Fact]
    public async Task Run_CopiesFromEnvSourceToDestination()
    {
        using var repo = new TestRepo();
        repo.CommitFile(".worktreeinclude", "*.env\n");
        repo.CommitFile("a.txt", "a");
        File.WriteAllText(Path.Combine(repo.Path, "secret.env"), "TOKEN=abc");

        var wt = repo.AddWorktree("feature");

        var cwd0 = Directory.GetCurrentDirectory();
        Environment.SetEnvironmentVariable("GIT_WORKTREE_SOURCE", repo.Path);
        Directory.SetCurrentDirectory(wt);
        try
        {
            var ctx = new HookContext("post-checkout", new[] { new string('0', 40), "abc123", "1" });
            await new WorktreeFileCopyTask().RunAsync(ctx, default);
            Assert.True(File.Exists(Path.Combine(wt, "secret.env")));
            Assert.Equal("TOKEN=abc", File.ReadAllText(Path.Combine(wt, "secret.env")));
        }
        finally
        {
            Directory.SetCurrentDirectory(cwd0);
            Environment.SetEnvironmentVariable("GIT_WORKTREE_SOURCE", null);
        }
    }

    [Fact]
    public async Task Run_NonZeroPrevRef_NoOp()
    {
        using var repo = new TestRepo();
        repo.CommitFile(".worktreeinclude", "*.env\n");
        repo.CommitFile("a.txt", "a");
        File.WriteAllText(Path.Combine(repo.Path, "secret.env"), "TOKEN=abc");
        var wt = repo.AddWorktree("feature");

        var cwd0 = Directory.GetCurrentDirectory();
        Environment.SetEnvironmentVariable("GIT_WORKTREE_SOURCE", repo.Path);
        Directory.SetCurrentDirectory(wt);
        try
        {
            var ctx = new HookContext("post-checkout", new[] { "abc123", "def456", "1" });
            await new WorktreeFileCopyTask().RunAsync(ctx, default);
            Assert.False(File.Exists(Path.Combine(wt, "secret.env")));
        }
        finally
        {
            Directory.SetCurrentDirectory(cwd0);
            Environment.SetEnvironmentVariable("GIT_WORKTREE_SOURCE", null);
        }
    }
}
