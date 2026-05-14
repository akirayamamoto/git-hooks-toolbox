namespace GitHooksToolbox.Tasks.WorktreeFileCopy;

public static class PatternValidator
{
    public static IReadOnlyList<string> Filter(IEnumerable<string> rawLines)
    {
        var result = new List<string>();
        foreach (var raw in rawLines)
        {
            var line = raw.Trim();
            if (line.Length == 0) continue;
            if (line.StartsWith('#')) continue;
            if (line.StartsWith('/'))
            {
                Console.Error.WriteLine($"[PatternValidator] rejecting pattern with leading '/': {line}");
                continue;
            }
            if (line.Contains(".."))
            {
                Console.Error.WriteLine($"[PatternValidator] rejecting pattern with '..': {line}");
                continue;
            }
            result.Add(line);
        }
        return result;
    }
}
