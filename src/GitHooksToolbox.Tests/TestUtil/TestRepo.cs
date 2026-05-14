using System.Diagnostics;

namespace GitHooksToolbox.Tests.TestUtil;

public sealed class TestRepo : IDisposable
{
    public string Path { get; }

    public TestRepo()
    {
        Path = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            "githt-" + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(Path);
        Git("init", "-q", "-b", "main");
        Git("config", "user.email", "t@t");
        Git("config", "user.name", "t");
        // Isolate from the user's global gitignore (which may ignore .worktreeinclude etc.).
        Git("config", "core.excludesfile", "/dev/null");
    }

    public void CommitFile(string relativePath, string content, string message = "commit")
    {
        var full = System.IO.Path.Combine(Path, relativePath);
        var dir = System.IO.Path.GetDirectoryName(full);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        File.WriteAllText(full, content);
        Git("add", relativePath);
        Git("commit", "-qm", message);
    }

    public string AddWorktree(string name, string? branch = null)
    {
        var parent = System.IO.Path.GetDirectoryName(Path)!;
        var wtPath = System.IO.Path.Combine(parent, System.IO.Path.GetFileName(Path) + "-" + name);
        branch ??= "branch-" + name;
        Git("worktree", "add", wtPath, "-b", branch);
        return wtPath;
    }

    public string Git(params string[] args) => GitIn(Path, args);

    public static string GitIn(string cwd, params string[] args)
    {
        var psi = new ProcessStartInfo("git")
        {
            WorkingDirectory = cwd,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        foreach (var a in args) psi.ArgumentList.Add(a);
        using var p = Process.Start(psi) ?? throw new InvalidOperationException("failed to start git");
        var stdout = p.StandardOutput.ReadToEnd();
        var stderr = p.StandardError.ReadToEnd();
        p.WaitForExit();
        if (p.ExitCode != 0)
            throw new InvalidOperationException($"git {string.Join(' ', args)} failed (exit {p.ExitCode}): {stderr}");
        return stdout.TrimEnd('\n');
    }

    public void Dispose()
    {
        try
        {
            var parent = System.IO.Path.GetDirectoryName(Path)!;
            var prefix = System.IO.Path.GetFileName(Path) + "-";
            foreach (var dir in Directory.EnumerateDirectories(parent))
            {
                if (System.IO.Path.GetFileName(dir).StartsWith(prefix, StringComparison.Ordinal))
                {
                    try { ForceDelete(dir); } catch { /* best-effort */ }
                }
            }
            ForceDelete(Path);
        }
        catch { /* best-effort */ }
    }

    private static void ForceDelete(string dir)
    {
        if (!Directory.Exists(dir)) return;
        foreach (var file in Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories))
        {
            try { File.SetAttributes(file, FileAttributes.Normal); } catch { }
        }
        Directory.Delete(dir, recursive: true);
    }
}
