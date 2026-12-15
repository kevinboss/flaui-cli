using System.IO.Pipes;
using System.Text.Json;
using FlauiCli.Agent;
using FlauiCli.Core;

namespace FlauiCli.Tests;

public class AgentClientTests
{
    private static int _lastProcessId = 900_000_000;

    [Fact]
    public async Task Call_reaches_the_agent_as_the_request_it_expects_and_the_reply_comes_back()
    {
        var processId = UnusedProcessId();
        var agent = ServeOnce(
            processId,
            new AgentResponse { Value = "done", Snapshot = "- button \"OK\" [ref=p1]\n" }
        );

        var reply = new AgentClient(processId).Send(
            new AgentCall
            {
                Cmd = "fill",
                Ref = "p3",
                Text = "say \"hi\"\nthen leave",
                VirtualKey = 0x0D,
                Depth = 4,
            }
        );

        var request = await agent;
        Assert.NotNull(request);
        Assert.Equal("fill", request.Cmd);
        Assert.Equal("p3", request.Ref);
        Assert.Equal("say \"hi\"\nthen leave", request.Text);
        Assert.Equal(0x0D, request.VirtualKey);
        Assert.Equal(4, request.Depth);
        Assert.True(reply.Ok);
        Assert.Null(reply.Error);
        Assert.Equal("done", reply.Value);
        Assert.Equal("- button \"OK\" [ref=p1]\n", reply.Snapshot);
    }

    [Fact]
    public async Task Agent_failure_comes_back_with_its_error()
    {
        var processId = UnusedProcessId();
        var agent = ServeOnce(processId, AgentResponse.Fail("Unknown ref 'p9'."));

        var reply = new AgentClient(processId).Send(new AgentCall { Cmd = "click", Ref = "p9" });

        var request = await agent;
        Assert.NotNull(request);
        Assert.Null(request.Text);
        Assert.Null(request.Depth);
        Assert.False(reply.Ok);
        Assert.Equal("Unknown ref 'p9'.", reply.Error);
    }

    [Fact]
    public async Task Agent_that_hangs_up_without_replying_is_an_io_error()
    {
        var processId = UnusedProcessId();
        var agent = ServeOnce(processId, reply: null);

        Assert.Throws<IOException>(() =>
            new AgentClient(processId).Send(new AgentCall { Cmd = "tree" })
        );
        await agent;
    }

    [Fact]
    public async Task Waiting_for_the_agent_polls_until_it_reports_ready()
    {
        var processId = UnusedProcessId();
        var agent = Task.Run(async () =>
        {
            var first = await ServeOnce(processId, new AgentResponse { Value = "starting" });
            var second = await ServeOnce(processId, new AgentResponse { Value = "ready" });
            return new[] { first?.Cmd, second?.Cmd };
        });

        new AgentClient(processId).WaitReady(() => false, TimeSpan.FromSeconds(30));

        Assert.Equal(["ping", "ping"], await agent);
    }

    [Fact]
    public void Waiting_for_the_agent_stops_when_the_app_has_exited()
    {
        var client = new AgentClient(UnusedProcessId());

        var ex = Assert.Throws<InvalidOperationException>(() =>
            client.WaitReady(() => true, TimeSpan.FromSeconds(30))
        );
        Assert.Contains("exited", ex.Message);
    }

    [Fact]
    public void Waiting_for_an_agent_that_never_comes_up_times_out()
    {
        var client = new AgentClient(UnusedProcessId());

        var ex = Assert.Throws<TimeoutException>(() =>
            client.WaitReady(() => false, TimeSpan.FromMilliseconds(100))
        );
        Assert.Contains("did not come up", ex.Message);
    }

    private static int UnusedProcessId() => Interlocked.Increment(ref _lastProcessId);

    private static Task<AgentRequest?> ServeOnce(int processId, AgentResponse? reply)
    {
        var pipe = new NamedPipeServerStream(
            AgentProtocol.PipeName(processId),
            PipeDirection.InOut,
            1
        );
        return Task.Run(() =>
        {
            using (pipe)
            {
                pipe.WaitForConnection();
                var reader = new StreamReader(pipe);
                var line = reader.ReadLine();
                if (reply is not null)
                {
                    var writer = new StreamWriter(pipe) { AutoFlush = true };
                    writer.WriteLine(JsonSerializer.Serialize(reply, AgentProtocol.Json));
                    reader.ReadLine();
                }
                return line is null
                    ? null
                    : JsonSerializer.Deserialize<AgentRequest>(line, AgentProtocol.Json);
            }
        });
    }
}
