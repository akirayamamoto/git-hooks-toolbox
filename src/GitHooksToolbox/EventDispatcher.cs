using GitHooksToolbox.Tasks;
using GitHooksToolbox.Tasks.WorktreeFileCopy;

namespace GitHooksToolbox;

public static class EventDispatcher
{
    private static readonly Dictionary<string, IReadOnlyList<ITask>> Registry = new()
    {
        ["post-checkout"] = [new WorktreeFileCopyTask()],
    };

    public static async Task<int> RunAsync(string[] args, CancellationToken ct)
    {
        if (args.Length == 0)
        {
            await Console.Error.WriteLineAsync("usage: GitHooksToolbox <event-name> [git-hook-args...]");
            return 2;
        }

        var eventName = args[0];
        if (!Registry.TryGetValue(eventName, out var tasks) || tasks.Count == 0)
            return 0;

        var ctx = new HookContext(eventName, args[1..]);

        foreach (var task in tasks)
        {
            try
            {
                await task.RunAsync(ctx, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                await Console.Error.WriteLineAsync($"[{eventName}] {task.GetType().Name} failed: {ex.Message}");
            }
        }
        return 0;
    }
}
