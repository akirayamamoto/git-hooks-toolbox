using Xunit;

namespace GitHooksToolbox.Tests;

public class EventDispatcherTests
{
    [Fact]
    public async Task Run_NoArgs_PrintsUsageAndReturns2()
    {
        var code = await EventDispatcher.RunAsync(Array.Empty<string>(), default);
        Assert.Equal(2, code);
    }

    [Fact]
    public async Task Run_UnknownEvent_Returns0()
    {
        var code = await EventDispatcher.RunAsync(new[] { "post-merge" }, default);
        Assert.Equal(0, code);
    }
}
