using GitHooksToolbox.Tasks.WorktreeFileCopy;
using GitHooksToolbox.Tests.TestUtil;
using GitHooksToolbox.Util;
using Xunit;

namespace GitHooksToolbox.Tests.Tasks.WorktreeFileCopy;

public class SourceDetectorTests
{
    [Fact]
    public async Task Find_EnvVarSet_ReturnsEnvValue()
    {
        using var repo = new TestRepo();
        repo.CommitFile("a.txt", "a");
        var wt = repo.AddWorktree("alpha");
        Environment.SetEnvironmentVariable("GIT_WORKTREE_SOURCE", repo.Path);
        try
        {
            var result = await SourceDetector.FindAsync(wt, default);
            Assert.NotNull(result);
            Assert.True(Paths.PathsEqual(result!, repo.Path));
        }
        finally
        {
            Environment.SetEnvironmentVariable("GIT_WORKTREE_SOURCE", null);
        }
    }

    [Fact]
    public async Task Find_NoEnv_PicksNewestIndexMtimeWorktree()
    {
        using var repo = new TestRepo();
        repo.CommitFile("a.txt", "a");
        var alpha = repo.AddWorktree("alpha");
        await Task.Delay(1100);
        var beta = repo.AddWorktree("beta");
        TestRepo.GitIn(alpha, "status", "--porcelain");
        await Task.Delay(1100);
        var result = await SourceDetector.FindAsync(beta, default);
        Assert.NotNull(result);
        Assert.True(Paths.PathsEqual(result!, alpha));
    }

    [Fact]
    public async Task Find_NoEnv_NoSiblings_ReturnsNullForMainAsDest()
    {
        using var repo = new TestRepo();
        repo.CommitFile("a.txt", "a");
        // Calling against the main worktree itself with no siblings → null
        var result = await SourceDetector.FindAsync(repo.Path, default);
        Assert.Null(result);
    }

    [Fact]
    public async Task Find_NoEnv_FromLinkedWorktreeWithNoOtherSiblings_ReturnsMain()
    {
        using var repo = new TestRepo();
        repo.CommitFile("a.txt", "a");
        var wt = repo.AddWorktree("alpha");
        var result = await SourceDetector.FindAsync(wt, default);
        Assert.NotNull(result);
        Assert.True(Paths.PathsEqual(result!, repo.Path));
    }

    [Fact]
    public async Task Find_EnvVarInDifferentRepo_FallsThrough()
    {
        using var repo1 = new TestRepo();
        using var repo2 = new TestRepo();
        repo1.CommitFile("a.txt", "a");
        repo2.CommitFile("b.txt", "b");
        var wt = repo1.AddWorktree("alpha");
        Environment.SetEnvironmentVariable("GIT_WORKTREE_SOURCE", repo2.Path);
        try
        {
            var result = await SourceDetector.FindAsync(wt, default);
            // Should fall through to main worktree of repo1 (the only sibling)
            Assert.NotNull(result);
            Assert.True(Paths.PathsEqual(result!, repo1.Path));
        }
        finally
        {
            Environment.SetEnvironmentVariable("GIT_WORKTREE_SOURCE", null);
        }
    }
}
