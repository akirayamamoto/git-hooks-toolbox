using GitHooksToolbox.Tasks.WorktreeFileCopy;
using GitHooksToolbox.Tests.TestUtil;
using Xunit;

namespace GitHooksToolbox.Tests.Tasks.WorktreeFileCopy;

public class PatternMatcherTests
{
    [Fact]
    public async Task GetMatches_ReturnsUntrackedFilesMatchingPatterns()
    {
        using var repo = new TestRepo();
        repo.CommitFile("a.txt", "a");
        File.WriteAllText(Path.Combine(repo.Path, "secret.env"), "TOKEN=abc");
        File.WriteAllText(Path.Combine(repo.Path, "other.txt"), "stuff");
        var pat = Path.Combine(repo.Path, ".pat");
        File.WriteAllText(pat, "*.env\n");

        var matches = await PatternMatcher.GetMatchesAsync(repo.Path, pat, default);
        Assert.Contains("secret.env", matches);
        Assert.DoesNotContain("other.txt", matches);
    }

    [Fact]
    public async Task GetMatches_EmptyPatternFile_ReturnsEmpty()
    {
        using var repo = new TestRepo();
        repo.CommitFile("a.txt", "a");
        File.WriteAllText(Path.Combine(repo.Path, "secret.env"), "TOKEN=abc");
        var pat = Path.Combine(repo.Path, ".pat");
        File.WriteAllText(pat, "");
        var matches = await PatternMatcher.GetMatchesAsync(repo.Path, pat, default);
        Assert.Empty(matches);
    }

    [Fact]
    public async Task GetMatches_ExcludesTrackedFiles()
    {
        using var repo = new TestRepo();
        repo.CommitFile("tracked.env", "committed");
        File.WriteAllText(Path.Combine(repo.Path, "untracked.env"), "TOKEN=abc");
        var pat = Path.Combine(repo.Path, ".pat");
        File.WriteAllText(pat, "*.env\n");
        var matches = await PatternMatcher.GetMatchesAsync(repo.Path, pat, default);
        Assert.DoesNotContain("tracked.env", matches);
        Assert.Contains("untracked.env", matches);
    }
}
