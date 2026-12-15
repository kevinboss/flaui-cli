using FlauiCli.Core;

namespace FlauiCli.Tests;

public class SafeTests
{
    [Fact]
    public void Failed_read_yields_the_fallback_instead_of_throwing()
    {
        Assert.Equal(7, Safe.Get<int>(() => throw new InvalidOperationException(), 7));
        Assert.Null(Safe.Get<string>(() => throw new InvalidOperationException()));
        Assert.Equal("", Safe.Str(() => throw new InvalidOperationException()));
        Assert.True(Safe.Bool(() => throw new InvalidOperationException(), true));
        Assert.False(Safe.Bool(() => throw new InvalidOperationException()));
    }

    [Fact]
    public void Successful_read_wins_over_the_fallback()
    {
        Assert.Equal(3, Safe.Get(() => 3, 7));
        Assert.Equal("name", Safe.Str(() => "name"));
        Assert.Equal("", Safe.Str(() => null));
        Assert.False(Safe.Bool(() => false, true));
    }
}
