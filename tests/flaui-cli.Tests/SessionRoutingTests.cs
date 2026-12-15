using System.Runtime.InteropServices;
using FlaUI.Core.Exceptions;
using FlauiCli.Core;

namespace FlauiCli.Tests;

public class SessionRoutingTests
{
    [Theory]
    [InlineData("p1")]
    [InlineData("p42")]
    [InlineData("p1234567")]
    public void In_process_ref_is_routed_to_the_agent(string reference)
    {
        Assert.True(Session.IsAgentRef(reference));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("p")]
    [InlineData("w1")]
    [InlineData("w1e42")]
    [InlineData("P1")]
    [InlineData("p1e2")]
    [InlineData("p-1")]
    [InlineData("p 1")]
    [InlineData("p١")]
    public void Anything_else_stays_with_ui_automation(string? reference)
    {
        Assert.False(Session.IsAgentRef(reference));
    }

    [Fact]
    public void Com_failure_during_an_action_is_reported_as_a_stale_ref()
    {
        var elementNotAvailable = Marshal.GetExceptionForHR(unchecked((int)0x80040201))!;

        var result = Session.Stale("w1e7", elementNotAvailable);

        Assert.False(result.Ok);
        Assert.Equal("'w1e7' looks stale (COMException); run 'snapshot' and retry.", result.Error);
    }

    [Fact]
    public void Vanished_element_is_reported_as_a_stale_ref()
    {
        var result = Session.Stale("w1e7", new ElementNotAvailableException());

        Assert.False(result.Ok);
        Assert.Contains("looks stale (ElementNotAvailableException)", result.Error);
    }

    [Fact]
    public void Other_action_failure_keeps_its_own_message()
    {
        var result = Session.Stale("w1e7", new InvalidOperationException("Pattern not supported"));

        Assert.False(result.Ok);
        Assert.Equal("'w1e7': Pattern not supported", result.Error);
    }
}
