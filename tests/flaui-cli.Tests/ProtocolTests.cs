using System.Text.Json;
using FlauiCli.Core;

namespace FlauiCli.Tests;

public class ProtocolTests
{
    [Fact]
    public void Request_is_written_in_camel_case_without_unset_optional_fields()
    {
        var json = JsonSerializer.Serialize(
            new DaemonRequest
            {
                Cmd = "wait",
                Ref = "w1e2",
                TimeoutMs = 250,
            },
            Protocol.Json
        );

        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        Assert.Equal("wait", root.GetProperty("cmd").GetString());
        Assert.Equal("w1e2", root.GetProperty("ref").GetString());
        Assert.Equal(250, root.GetProperty("timeoutMs").GetInt32());
        Assert.False(root.TryGetProperty("text", out _));
        Assert.False(root.TryGetProperty("pid", out _));
        Assert.False(root.TryGetProperty("batch", out _));
    }

    [Fact]
    public void Batch_input_as_documented_parses_into_requests()
    {
        const string json = """
            [
              {"cmd":"fill","ref":"w1e2","text":"hi","submit":true},
              {"cmd":"click-at","x":120,"y":-8,"double":true},
              {"cmd":"wait","ref":"p3","timeoutMs":1500},
              {"cmd":"snapshot"}
            ]
            """;

        var items = JsonSerializer.Deserialize<List<DaemonRequest>>(json, Protocol.Json);

        Assert.NotNull(items);
        Assert.Equal(["fill", "click-at", "wait", "snapshot"], items.Select(i => i.Cmd));
        Assert.Equal("hi", items[0].Text);
        Assert.True(items[0].Submit);
        Assert.Equal(120, items[1].X);
        Assert.Equal(-8, items[1].Y);
        Assert.True(items[1].Double);
        Assert.False(items[1].Right);
        Assert.Equal(1500, items[2].TimeoutMs);
        Assert.Null(items[3].Ref);
        Assert.Null(items[3].Depth);
    }

    [Fact]
    public void Batch_request_keeps_its_nested_commands_across_the_wire()
    {
        var request = new DaemonRequest
        {
            Cmd = "batch",
            Batch =
            [
                new DaemonRequest
                {
                    Cmd = "launch",
                    Exe = @"C:\Program Files\App\app.exe",
                    Args = "--flag \"quoted value\"",
                    Inproc = true,
                },
                new DaemonRequest
                {
                    Cmd = "press",
                    Key = "Enter",
                    Ref = "p3",
                },
            ],
        };

        var line = JsonSerializer.Serialize(request, Protocol.Json);
        var received = JsonSerializer.Deserialize<DaemonRequest>(line, Protocol.Json);

        Assert.NotNull(received);
        Assert.Equal("batch", received.Cmd);
        Assert.NotNull(received.Batch);
        Assert.Equal(2, received.Batch.Count);
        Assert.Equal(@"C:\Program Files\App\app.exe", received.Batch[0].Exe);
        Assert.Equal("--flag \"quoted value\"", received.Batch[0].Args);
        Assert.True(received.Batch[0].Inproc);
        Assert.False(received.Batch[0].Minimized);
        Assert.Equal("Enter", received.Batch[1].Key);
        Assert.Equal("p3", received.Batch[1].Ref);
    }

    [Fact]
    public void Response_carries_every_field_of_the_command_result()
    {
        var result = new CommandResult
        {
            Ok = false,
            Error = "error",
            Note = "note",
            WindowRef = "w1",
            WindowTitle = "title",
            FocusedRef = "w1e7",
            FocusedName = "focused",
            Snapshot = "snapshot",
            Value = "value",
        };

        var response = DaemonResponse.From(result);

        foreach (var property in typeof(CommandResult).GetProperties())
        {
            var mirrored = typeof(DaemonResponse).GetProperty(property.Name);
            Assert.True(mirrored is not null, $"DaemonResponse has no {property.Name}");
            Assert.Equal(property.GetValue(result), mirrored.GetValue(response));
        }
    }

    [Fact]
    public void Failure_is_written_as_ok_false_with_only_the_error()
    {
        var json = JsonSerializer.Serialize(
            DaemonResponse.From(CommandResult.Fail("Unknown ref 'w1e9'.")),
            Protocol.Json
        );

        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        Assert.Equal(["ok", "error"], root.EnumerateObject().Select(p => p.Name));
        Assert.False(root.GetProperty("ok").GetBoolean());
        Assert.Equal("Unknown ref 'w1e9'.", root.GetProperty("error").GetString());
    }

    [Fact]
    public void Multi_line_snapshot_travels_as_a_single_line_and_comes_back_unchanged()
    {
        const string snapshot =
            "- window \"Größe – Editor\" [ref=w1]\n  - textbox \"Path\" [ref=w1e1] value=\"C:\\\\tmp\"\n";
        var response = new DaemonResponse
        {
            WindowRef = "w1",
            WindowTitle = "Größe – Editor",
            Snapshot = snapshot,
        };

        var line = JsonSerializer.Serialize(response, Protocol.Json);
        var received = JsonSerializer.Deserialize<DaemonResponse>(line, Protocol.Json);

        Assert.DoesNotContain('\n', line);
        Assert.DoesNotContain('\r', line);
        Assert.NotNull(received);
        Assert.True(received.Ok);
        Assert.Equal(snapshot, received.Snapshot);
        Assert.Equal("Größe – Editor", received.WindowTitle);
    }
}
