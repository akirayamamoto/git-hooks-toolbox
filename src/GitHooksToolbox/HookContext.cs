namespace GitHooksToolbox;

public sealed record HookContext(string EventName, IReadOnlyList<string> Args);
