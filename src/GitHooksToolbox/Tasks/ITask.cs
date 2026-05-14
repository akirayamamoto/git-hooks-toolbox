namespace GitHooksToolbox.Tasks;

public interface ITask
{
    Task RunAsync(HookContext ctx, CancellationToken ct);
}
