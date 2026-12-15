using System.Drawing;
using FlauiCli.Core;
using Rect = Windows.Foundation.Rect;

namespace FlauiCli.Tests;

public class SnapshotTextTests
{
    [Fact]
    public void Quotes_and_backslashes_are_escaped_so_a_name_stays_one_quoted_token()
    {
        Assert.Equal(
            @"Open \""C:\\Temp\\a.txt\""",
            SnapshotBuilder.Escape(@"Open ""C:\Temp\a.txt""")
        );
    }

    [Fact]
    public void Line_breaks_in_a_name_do_not_break_the_one_line_per_element_outline()
    {
        Assert.Equal("first  second third", SnapshotBuilder.Escape("first\r\nsecond\nthird"));
    }

    [Fact]
    public void Name_at_the_length_limit_is_kept_whole()
    {
        var name = new string('a', 100);

        Assert.Equal(name, SnapshotBuilder.Truncate(name));
    }

    [Fact]
    public void Longer_name_is_cut_at_the_limit_and_marked_with_an_ellipsis()
    {
        var name = new string('a', 100) + "bc";

        Assert.Equal(new string('a', 100) + "…", SnapshotBuilder.Truncate(name));
    }

    [Fact]
    public void Ocr_position_is_the_center_of_the_words_in_screen_coordinates()
    {
        Rect[] words = [new(10, 20, 30, 10), new(50, 22, 20, 14)];

        Assert.Equal("140,228", TextRecognizer.Center(words, new Point(100, 200), 1));
    }

    [Fact]
    public void Ocr_position_undoes_the_upscaling_of_the_capture()
    {
        Rect[] words = [new(10, 20, 30, 10), new(50, 22, 20, 14)];

        Assert.Equal("120,214", TextRecognizer.Center(words, new Point(100, 200), 2));
    }

    [Fact]
    public void Ocr_position_on_a_monitor_left_of_the_primary_stays_negative()
    {
        Rect[] words = [new(0, 0, 40, 20)];

        Assert.Equal("-1900,310", TextRecognizer.Center(words, new Point(-1920, 300), 1));
    }
}
