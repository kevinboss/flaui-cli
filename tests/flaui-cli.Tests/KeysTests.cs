using System.Windows.Input;
using FlaUI.Core.WindowsAPI;
using FlauiCli.Core;

namespace FlauiCli.Tests;

public class KeysTests
{
    [Theory]
    [InlineData("Enter", VirtualKeyShort.RETURN)]
    [InlineData("RETURN", VirtualKeyShort.RETURN)]
    [InlineData("Tab", VirtualKeyShort.TAB)]
    [InlineData("Escape", VirtualKeyShort.ESCAPE)]
    [InlineData("esc", VirtualKeyShort.ESCAPE)]
    [InlineData("Space", VirtualKeyShort.SPACE)]
    [InlineData("Backspace", VirtualKeyShort.BACK)]
    [InlineData("del", VirtualKeyShort.DELETE)]
    [InlineData("ArrowDown", VirtualKeyShort.DOWN)]
    [InlineData("down", VirtualKeyShort.DOWN)]
    [InlineData("arrowleft", VirtualKeyShort.LEFT)]
    [InlineData("PageUp", VirtualKeyShort.PRIOR)]
    [InlineData("PageDown", VirtualKeyShort.NEXT)]
    [InlineData("F5", VirtualKeyShort.F5)]
    [InlineData("f12", VirtualKeyShort.F12)]
    [InlineData("  Home ", VirtualKeyShort.HOME)]
    public void Friendly_name_resolves_to_its_virtual_key(string name, VirtualKeyShort expected)
    {
        Assert.True(Keys.TryResolve(name, out var key));
        Assert.Equal(expected, key);
    }

    [Theory]
    [InlineData("")]
    [InlineData("a")]
    [InlineData("F13")]
    [InlineData("Ctrl+A")]
    [InlineData("Arrow Down")]
    [InlineData("5")]
    public void Unsupported_name_is_rejected(string name)
    {
        Assert.False(Keys.TryResolve(name, out _));
    }

    [Fact]
    public void Every_known_name_maps_to_a_key_the_wpf_agent_can_raise()
    {
        Assert.All(Keys.KnownNames.Split(", "), name =>
        {
            Assert.True(Keys.TryResolve(name, out var vk));
            Assert.NotEqual(Key.None, KeyInterop.KeyFromVirtualKey((int)vk));
        });
    }

    [Fact]
    public void Every_name_listed_in_the_unknown_key_error_resolves()
    {
        var names = Keys.KnownNames.Split(", ");

        Assert.Contains("enter", names);
        Assert.All(names, name => Assert.True(Keys.TryResolve(name, out _), name));
    }
}
