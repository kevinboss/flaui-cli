using FlauiCli.Core;

namespace FlauiCli.Tests;

public class RolesTests
{
    private static readonly string[] AllRoles =
    [
        "button",
        "calendar",
        "checkbox",
        "combobox",
        "textbox",
        "link",
        "image",
        "listitem",
        "list",
        "menu",
        "menubar",
        "menuitem",
        "progressbar",
        "radio",
        "scrollbar",
        "slider",
        "spinner",
        "statusbar",
        "tablist",
        "tab",
        "text",
        "toolbar",
        "tooltip",
        "tree",
        "treeitem",
        "group",
        "thumb",
        "grid",
        "row",
        "document",
        "header",
        "headeritem",
        "table",
        "titlebar",
        "separator",
        "pane",
        "window",
        "custom",
        "element",
    ];

    [Fact]
    public void Decorative_role_is_never_forced_into_the_snapshot()
    {
        var decorative = AllRoles.Where(Roles.IsDecorative).ToArray();

        Assert.Equal(["scrollbar", "tooltip", "thumb", "titlebar", "separator"], decorative);
        Assert.DoesNotContain(decorative, Roles.IsAlwaysShown);
    }

    [Fact]
    public void Role_that_shows_its_value_is_listed_even_without_a_name()
    {
        var withValue = AllRoles.Where(Roles.CarriesValue).ToArray();

        Assert.Equal(["combobox", "textbox", "slider", "spinner", "document"], withValue);
        Assert.All(withValue, role => Assert.True(Roles.IsAlwaysShown(role), role));
    }

    [Theory]
    [InlineData("pane")]
    [InlineData("custom")]
    [InlineData("text")]
    [InlineData("image")]
    [InlineData("element")]
    public void Unnamed_layout_role_is_left_out_but_still_descended_into(string role)
    {
        Assert.False(Roles.IsAlwaysShown(role));
        Assert.False(Roles.IsDecorative(role));
    }
}
