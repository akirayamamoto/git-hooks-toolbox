using GitHooksToolbox.Util;
using Xunit;

namespace GitHooksToolbox.Tests.Util;

public class PathsTests
{
    [Fact]
    public void PathsEqual_IdenticalPaths_ReturnsTrue()
    {
        var tmp = Path.GetTempPath();
        Assert.True(Paths.PathsEqual(tmp, tmp));
    }

    [Fact]
    public void PathsEqual_DifferentPaths_ReturnsFalse()
    {
        Assert.False(Paths.PathsEqual(Path.GetTempPath(), Path.Combine(Path.GetTempPath(), "subdir")));
    }

    [Fact]
    public void PathsEqual_WithTrailingSlash_StillEqual()
    {
        var tmp = Path.GetTempPath().TrimEnd(Path.DirectorySeparatorChar);
        Assert.True(Paths.PathsEqual(tmp, tmp + Path.DirectorySeparatorChar));
    }

    [Fact]
    public void IsInside_ChildPath_ReturnsTrue()
    {
        var tmp = Path.GetTempPath();
        var child = Path.Combine(tmp, "child");
        Assert.True(Paths.IsInside(child, tmp));
    }

    [Fact]
    public void IsInside_ParentPath_ReturnsFalse()
    {
        var tmp = Path.GetTempPath().TrimEnd(Path.DirectorySeparatorChar);
        var parent = Path.GetDirectoryName(tmp)!;
        Assert.False(Paths.IsInside(parent, tmp));
    }

    [Fact]
    public void IsInside_DotDotEscape_ReturnsFalse()
    {
        var tmp = Path.GetTempPath();
        var escape = Path.Combine(tmp, "..", "neighbor", "file.txt");
        Assert.False(Paths.IsInside(escape, tmp));
    }

    [Fact]
    public void IsInside_SamePath_ReturnsTrue()
    {
        var tmp = Path.GetTempPath();
        Assert.True(Paths.IsInside(tmp, tmp));
    }
}
