using System.Runtime.InteropServices;

namespace GitHooksToolbox.Util;

public static partial class Paths
{
    public static bool PathsEqual(string a, string b)
    {
        var na = Normalize(a).TrimEnd(Path.DirectorySeparatorChar);
        var nb = Normalize(b).TrimEnd(Path.DirectorySeparatorChar);
        return string.Equals(na, nb, Comparison);
    }

    public static bool IsInside(string candidate, string root)
    {
        var c = Normalize(candidate).TrimEnd(Path.DirectorySeparatorChar);
        var r = Normalize(root).TrimEnd(Path.DirectorySeparatorChar);
        if (string.Equals(c, r, Comparison)) return true;
        var prefix = r + Path.DirectorySeparatorChar;
        return c.StartsWith(prefix, Comparison);
    }

    /// <summary>Canonicalises a path: resolves all symlinks in every component.</summary>
    public static string Normalize(string p)
    {
        var full = Path.GetFullPath(p);
        // On Unix-like systems, follow symlinks at every component via realpath.
        // On Windows, GetFullPath is sufficient (no /var-style symlinked roots).
        if (OperatingSystem.IsMacOS() || OperatingSystem.IsLinux())
        {
            var resolved = RealpathOrNull(full);
            if (resolved is not null) return resolved;
            // Path doesn't exist (or unreadable). Walk up until we find an
            // existing ancestor we can resolve, then reattach the unresolved tail.
            var ancestors = new List<string>();
            var cur = full;
            while (true)
            {
                var parent = Path.GetDirectoryName(cur);
                if (string.IsNullOrEmpty(parent) || parent == cur) break;
                var leaf = Path.GetFileName(cur);
                ancestors.Insert(0, leaf);
                var parentResolved = RealpathOrNull(parent);
                if (parentResolved is not null)
                    return Path.Combine(parentResolved, Path.Combine([.. ancestors]));
                cur = parent;
            }
        }
        return full;
    }

    private static string? RealpathOrNull(string path)
    {
        try
        {
            var ptr = Realpath(path, IntPtr.Zero);
            if (ptr == IntPtr.Zero) return null;
            try
            {
                return Marshal.PtrToStringUTF8(ptr);
            }
            finally
            {
                LibcFree(ptr);
            }
        }
        catch (DllNotFoundException)
        {
            return null;
        }
        catch (EntryPointNotFoundException)
        {
            return null;
        }
    }

    [LibraryImport("libc", EntryPoint = "realpath", StringMarshalling = StringMarshalling.Utf8)]
    private static partial IntPtr Realpath(string path, IntPtr resolvedBuffer);

    [LibraryImport("libc", EntryPoint = "free")]
    private static partial void LibcFree(IntPtr ptr);

    private static StringComparison Comparison =>
        OperatingSystem.IsWindows() || OperatingSystem.IsMacOS()
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;
}
