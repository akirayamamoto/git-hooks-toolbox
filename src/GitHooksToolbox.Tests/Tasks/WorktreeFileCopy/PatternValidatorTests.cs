using GitHooksToolbox.Tasks.WorktreeFileCopy;
using Xunit;

namespace GitHooksToolbox.Tests.Tasks.WorktreeFileCopy;

public class PatternValidatorTests
{
    [Fact]
    public void Filter_KeepsValidPatterns()
    {
        var input = new[] { ".env", "*.local.json", "node_modules/", "!build/" };
        var result = PatternValidator.Filter(input);
        Assert.Equal(input, result);
    }

    [Fact]
    public void Filter_RejectsLeadingSlash()
    {
        var input = new[] { ".env", "/absolute" };
        var result = PatternValidator.Filter(input);
        Assert.Equal(new[] { ".env" }, result);
    }

    [Fact]
    public void Filter_RejectsDotDot()
    {
        var input = new[] { ".env", "../escape" };
        var result = PatternValidator.Filter(input);
        Assert.Equal(new[] { ".env" }, result);
    }

    [Fact]
    public void Filter_SkipsCommentsAndBlanks()
    {
        var input = new[] { "", "# comment", ".env", "   ", "*.local" };
        var result = PatternValidator.Filter(input);
        Assert.Equal(new[] { ".env", "*.local" }, result);
    }
}
