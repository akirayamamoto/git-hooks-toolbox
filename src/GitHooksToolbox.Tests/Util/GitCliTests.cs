using GitHooksToolbox.Util;
using GitHooksToolbox.Tests.TestUtil;
using Xunit;

namespace GitHooksToolbox.Tests.Util;

public class GitCliTests
{
    [Fact]
    public async Task RepoRootAsync_ReturnsToplevel()
    {
        using var repo = new TestRepo();
        repo.CommitFile("a.txt", "a");
        var result = await GitCli.RepoRootAsync(repo.Path, default);
        Assert.NotNull(result);
        Assert.True(Paths.PathsEqual(result!, repo.Path));
    }

    [Fact]
    public async Task IsCloneAsync_MainWorktree_ReturnsTrue()
    {
        using var repo = new TestRepo();
        repo.CommitFile("a.txt", "a");
        Assert.True(await GitCli.IsCloneAsync(repo.Path, default));
    }

    [Fact]
    public async Task IsCloneAsync_LinkedWorktree_ReturnsFalse()
    {
        using var repo = new TestRepo();
        repo.CommitFile("a.txt", "a");
        var wt = repo.AddWorktree("alpha");
        Assert.False(await GitCli.IsCloneAsync(wt, default));
    }

    [Fact]
    public async Task IsSameRepoAsync_TwoWorktreesSameRepo_ReturnsTrue()
    {
        using var repo = new TestRepo();
        repo.CommitFile("a.txt", "a");
        var wt = repo.AddWorktree("alpha");
        Assert.True(await GitCli.IsSameRepoAsync(repo.Path, wt, default));
    }

    [Fact]
    public async Task IsSameRepoAsync_UnrelatedRepos_ReturnsFalse()
    {
        using var repo1 = new TestRepo();
        using var repo2 = new TestRepo();
        repo1.CommitFile("a.txt", "a");
        repo2.CommitFile("b.txt", "b");
        Assert.False(await GitCli.IsSameRepoAsync(repo1.Path, repo2.Path, default));
    }

    [Fact]
    public async Task ListWorktreesAsync_ReturnsAllWorktrees()
    {
        using var repo = new TestRepo();
        repo.CommitFile("a.txt", "a");
        var alpha = repo.AddWorktree("alpha");
        var beta = repo.AddWorktree("beta");
        var worktrees = await GitCli.ListWorktreesAsync(repo.Path, default);
        Assert.Equal(3, worktrees.Count);
        Assert.Contains(worktrees, w => Paths.PathsEqual(w, repo.Path));
        Assert.Contains(worktrees, w => Paths.PathsEqual(w, alpha));
        Assert.Contains(worktrees, w => Paths.PathsEqual(w, beta));
    }

    [Fact]
    public async Task WorktreeIndexPathAsync_ReturnsPath()
    {
        using var repo = new TestRepo();
        repo.CommitFile("a.txt", "a");
        var path = await GitCli.WorktreeIndexPathAsync(repo.Path, default);
        Assert.NotNull(path);
        Assert.True(File.Exists(path));
        Assert.EndsWith("index", path);
    }
}
