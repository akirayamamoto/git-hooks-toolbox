using GitHooksToolbox.Util;

namespace GitHooksToolbox.Tasks.WorktreeFileCopy;

public sealed record CopyResult(int Copied, int Skipped);

public static class FileCopier
{
    private const long MaxFileBytes = 10 * 1024 * 1024;

    public static Task<CopyResult> CopyAsync(
        IReadOnlyList<string> relativeMatches,
        string sourceRoot,
        string destRoot,
        CancellationToken ct)
    {
        var copied = 0;
        var skipped = 0;

        foreach (var rel in relativeMatches)
        {
            ct.ThrowIfCancellationRequested();

            var src = Path.GetFullPath(Path.Combine(sourceRoot, rel));
            var dst = Path.GetFullPath(Path.Combine(destRoot, rel));

            if (!File.Exists(src)) continue;

            var srcInfo = new FileInfo(src);
            if (srcInfo.LinkTarget is not null) continue;

            if (File.Exists(dst)) { skipped++; continue; }

            if (!Paths.IsInside(dst, destRoot)) { skipped++; continue; }

            if (srcInfo.Length > MaxFileBytes) continue;

            var parent = Path.GetDirectoryName(dst);
            if (parent is not null) Directory.CreateDirectory(parent);

            File.Copy(src, dst, overwrite: false);
            copied++;
        }

        Console.Out.WriteLine($"[Pattern] Complete: {copied} copied, {skipped} skipped");
        return Task.FromResult(new CopyResult(copied, skipped));
    }
}
