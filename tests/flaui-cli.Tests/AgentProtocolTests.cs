using FlauiCli.Agent;
using FlauiCli.Core;

namespace FlauiCli.Tests;

public class AgentProtocolTests
{
    [Fact]
    public void Daemon_call_mirrors_the_agent_request_field_for_field()
    {
        Assert.Equal(Shape(typeof(AgentRequest)), Shape(typeof(AgentCall)));
    }

    [Fact]
    public void Daemon_reply_mirrors_the_agent_response_field_for_field()
    {
        Assert.Equal(Shape(typeof(AgentResponse)), Shape(typeof(AgentReply)));
    }

    [Fact]
    public void Both_sides_name_json_properties_the_same_way()
    {
        Assert.Equal(AgentProtocol.Json.PropertyNamingPolicy, Protocol.Json.PropertyNamingPolicy);
        Assert.Equal(
            AgentProtocol.Json.PropertyNameCaseInsensitive,
            Protocol.Json.PropertyNameCaseInsensitive
        );
    }

    private static string[] Shape(Type type) =>
        [
            .. type.GetProperties()
                .Select(p => $"{p.Name}: {p.PropertyType}")
                .Order(StringComparer.Ordinal),
        ];
}
