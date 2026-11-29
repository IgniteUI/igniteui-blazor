using Bunit;
using IgniteUI.Blazor.Controls;
using IgniteUI.Blazor.Tests.Interop;

namespace IgniteUI.Blazor.Tests;

public class ToggleButtonTests : ComponentWithContractTestBase<IgbToggleButton<string>>
{
    protected override ComponentContract<IgbToggleButton<string>> InteropContract { get; } = new ComponentContract<IgbToggleButton<string>>()
        .Method(c => c.FocusComponentAsync(new IgbFocusOptions { PreventScroll = true }), c => c.FocusComponent(new IgbFocusOptions { PreventScroll = true }),
            "focus", args: [new JsonSubset("""{"preventScroll": true}""")], types: ["Json"])
        .Method(c => c.BlurComponentAsync(), c => c.BlurComponent(), "blur")
        .Method(c => c.ClickAsync(), c => c.Click(), "click");

    [Fact]
    public Task Methods_FollowContract() => VerifyMethodContract();

    [Fact]
    public void ToggleButton_RendersCorrectElement()
    {
        var cut = Render<IgbToggleButton<string>>();
        cut.Find("igc-toggle-button").Should_Exist();
    }

    [Fact]
    public void ToggleButton_Value_RendersAttribute()
    {
        var cut = Render<IgbToggleButton<string>>(p =>
            p.Add(x => x.Value, "bold"));

        Assert.Equal("bold", cut.Instance.Value);
        Assert.Equal("bold", cut.Find("igc-toggle-button").GetAttribute("value"));
    }

    [Fact]
    public void ToggleButton_TypedValue_RendersAsString()
    {
        // An enum crosses by member name, a number in the invariant culture: what the group's selection reports back.
        var enumButton = Render<IgbToggleButton<DayOfWeek>>(p => p.Add(x => x.Value, DayOfWeek.Friday));
        var intButton = Render<IgbToggleButton<int>>(p => p.Add(x => x.Value, 2));

        Assert.Equal("Friday", enumButton.Find("igc-toggle-button").GetAttribute("value"));
        Assert.Equal("2", intButton.Find("igc-toggle-button").GetAttribute("value"));
    }

    [Fact]
    public void ToggleButton_Selected_RendersAttribute()
    {
        var cut = Render<IgbToggleButton<string>>(p =>
            p.Add(x => x.Selected, true));

        Assert.True(cut.Instance.Selected);
        Assert.NotNull(cut.Find("igc-toggle-button").GetAttribute("selected"));
    }

    [Fact]
    public void ToggleButton_Selected_False_NoAttribute()
    {
        var cut = Render<IgbToggleButton<string>>(p =>
            p.Add(x => x.Selected, false));

        Assert.Null(cut.Find("igc-toggle-button").GetAttribute("selected"));
    }

    [Fact]
    public void ToggleButton_Disabled_RendersAttribute()
    {
        var cut = Render<IgbToggleButton<string>>(p =>
            p.Add(x => x.Disabled, true));

        Assert.True(cut.Instance.Disabled);
        Assert.NotNull(cut.Find("igc-toggle-button").GetAttribute("disabled"));
    }

    [Fact]
    public void ToggleButton_ChildContent_Renders()
    {
        var cut = Render<IgbToggleButton<string>>(p =>
            p.AddChildContent("<span>B</span>"));

        Assert.Contains("B", cut.Find("igc-toggle-button").InnerHtml);
    }

    [Fact]
    public void ToggleButton_TypeMetadata()
    {
        var btn = new IgbToggleButton<string>();
        Assert.Equal("WebToggleButton", btn.RendererType);
    }
}
