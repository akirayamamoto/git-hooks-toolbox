using GitHooksToolbox.Tasks.WorktreeFileCopy;
using Xunit;

namespace GitHooksToolbox.Tests.Tasks.WorktreeFileCopy;

public class PatternFileResolverTests : IDisposable
{
    private readonly string _tmp = Path.Combine(Path.GetTempPath(), "pfr-" + Guid.NewGuid().ToString("N")[..8]);
    private readonly string _fakeHome;

    public PatternFileResolverTests()
    {
        Directory.CreateDirectory(_tmp);
        _fakeHome = Path.Combine(_tmp, "home");
        Directory.CreateDirectory(_fakeHome);
    }

    [Fact]
    public void Resolve_PrefersRepoLevel()
    {
        var repo = Path.Combine(_tmp, "repo");
        Directory.CreateDirectory(repo);
        File.WriteAllText(Path.Combine(repo, ".worktreeinclude"), "*.env\n");
        File.WriteAllText(Path.Combine(_fakeHome, ".worktreeinclude"), "*.user\n");
        var result = PatternFileResolver.Resolve(repo, _fakeHome);
        Assert.Equal(Path.Combine(repo, ".worktreeinclude"), result);
    }

    [Fact]
    public void Resolve_FallsBackToHome()
    {
        var repo = Path.Combine(_tmp, "repo");
        Directory.CreateDirectory(repo);
        File.WriteAllText(Path.Combine(_fakeHome, ".worktreeinclude"), "*.user\n");
        var result = PatternFileResolver.Resolve(repo, _fakeHome);
        Assert.Equal(Path.Combine(_fakeHome, ".worktreeinclude"), result);
    }

    [Fact]
    public void Resolve_ReturnsNullWhenNoneExist()
    {
        var repo = Path.Combine(_tmp, "repo");
        Directory.CreateDirectory(repo);
        var result = PatternFileResolver.Resolve(repo, _fakeHome);
        Assert.Null(result);
    }

    public void Dispose()
    {
        try { Directory.Delete(_tmp, recursive: true); } catch { }
    }
}
