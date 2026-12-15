using FlauiCli.Agent;

namespace FlauiCli.Tests;

public class AgentServerTests
{
    [Fact]
    public void Malformed_request_line_is_answered_with_an_error()
    {
        var response = AgentServer.Handle("{\"cmd\":");

        Assert.False(response.Ok);
        Assert.StartsWith("invalid request: ", response.Error);
    }

    [Fact]
    public void Json_null_is_answered_as_an_empty_request()
    {
        var response = AgentServer.Handle("null");

        Assert.False(response.Ok);
        Assert.Equal("empty request", response.Error);
    }

    [Fact]
    public void Ping_before_the_wpf_application_exists_reports_starting()
    {
        var response = AgentServer.Handle("{\"cmd\":\"ping\"}");

        Assert.True(response.Ok);
        Assert.Equal("starting", response.Value);
    }

    [Fact]
    public void Command_in_a_process_without_a_wpf_application_fails_with_the_reason()
    {
        var response = AgentServer.Handle("{\"cmd\":\"tree\"}");

        Assert.False(response.Ok);
        Assert.StartsWith("No WPF Application in this process", response.Error);
    }

    [Fact]
    public void Unknown_command_is_rejected_by_name()
    {
        var response = WpfAutomation.Run(new AgentRequest { Cmd = "rightclick", Ref = "p1" });

        Assert.False(response.Ok);
        Assert.Equal("Unknown agent command 'rightclick'.", response.Error);
    }

    [Theory]
    [InlineData("click")]
    [InlineData("fill")]
    [InlineData("get")]
    [InlineData("ready")]
    [InlineData("key")]
    public void Ref_the_agent_never_issued_is_reported_as_unknown(string command)
    {
        var response = WpfAutomation.Run(new AgentRequest { Cmd = command, Ref = "p987654" });

        Assert.False(response.Ok);
        Assert.Equal(
            "Unknown ref 'p987654'. Run 'snapshot' to refresh element refs.",
            response.Error
        );
    }
}
