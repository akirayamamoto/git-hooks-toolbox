using GitHooksToolbox.Tasks.WorktreeFileCopy;
using Xunit;

namespace GitHooksToolbox.Tests.Tasks.WorktreeFileCopy;

public class FileCopierTests : IDisposable
{
    private readonly string _tmp = Path.Combine(Path.GetTempPath(), "fc-" + Guid.NewGuid().ToString("N")[..8]);
    private readonly string _src;
    private readonly string _dst;

    public FileCopierTests()
    {
        Directory.CreateDirectory(_tmp);
        _src = Path.Combine(_tmp, "src");
        _dst = Path.Combine(_tmp, "dst");
        Directory.CreateDirectory(_src);
        Directory.CreateDirectory(_dst);
    }

    [Fact]
    public async Task Copy_CopiesNewFile()
    {
        File.WriteAllText(Path.Combine(_src, "a.env"), "TOKEN=1");
        var result = await FileCopier.CopyAsync(new[] { "a.env" }, _src, _dst, default);
        Assert.Equal(1, result.Copied);
        Assert.Equal(0, result.Skipped);
        Assert.Equal("TOKEN=1", File.ReadAllText(Path.Combine(_dst, "a.env")));
    }

    [Fact]
    public async Task Copy_SkipsExistingDestination()
    {
        File.WriteAllText(Path.Combine(_src, "a.env"), "src");
        File.WriteAllText(Path.Combine(_dst, "a.env"), "dst");
        var result = await FileCopier.CopyAsync(new[] { "a.env" }, _src, _dst, default);
        Assert.Equal(0, result.Copied);
        Assert.Equal(1, result.Skipped);
        Assert.Equal("dst", File.ReadAllText(Path.Combine(_dst, "a.env")));
    }

    [Fact]
    public async Task Copy_SkipsLargeFile()
    {
        var big = new byte[11 * 1024 * 1024];
        File.WriteAllBytes(Path.Combine(_src, "big.bin"), big);
        var result = await FileCopier.CopyAsync(new[] { "big.bin" }, _src, _dst, default);
        Assert.Equal(0, result.Copied);
        Assert.False(File.Exists(Path.Combine(_dst, "big.bin")));
    }

    [Fact]
    public async Task Copy_SkipsSymlinkSource()
    {
        var target = Path.Combine(_tmp, "target.txt");
        File.WriteAllText(target, "secret");
        File.CreateSymbolicLink(Path.Combine(_src, "link.env"), target);
        var result = await FileCopier.CopyAsync(new[] { "link.env" }, _src, _dst, default);
        Assert.Equal(0, result.Copied);
        Assert.False(File.Exists(Path.Combine(_dst, "link.env")));
    }

    [Fact]
    public async Task Copy_CreatesIntermediateDirectories()
    {
        var srcSub = Path.Combine(_src, "sub", "dir");
        Directory.CreateDirectory(srcSub);
        File.WriteAllText(Path.Combine(srcSub, "x.env"), "1");
        var result = await FileCopier.CopyAsync(new[] { "sub/dir/x.env" }, _src, _dst, default);
        Assert.Equal(1, result.Copied);
        Assert.True(File.Exists(Path.Combine(_dst, "sub", "dir", "x.env")));
    }

    public void Dispose()
    {
        try { Directory.Delete(_tmp, recursive: true); } catch { }
    }
}
