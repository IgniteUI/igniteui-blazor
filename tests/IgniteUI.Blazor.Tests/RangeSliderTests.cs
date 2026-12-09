using Bunit;
using IgniteUI.Blazor.Controls;
using IgniteUI.Blazor.Tests.Interop;

namespace IgniteUI.Blazor.Tests;

public class RangeSliderTests : ComponentWithContractTestBase<IgbRangeSlider<double?>>
{
    // TODO: ValueFormatOptions/ValueFormat (config objects on a direct-render component —
    // they never cross as interop messages; BUG 35189 ).
    protected override ComponentContract<IgbRangeSlider<double?>> InteropContract { get; } = new ComponentContract<IgbRangeSlider<double?>>()
        .Event(c => c.Input,
            argsJson: """{"detail": {"retType": "object", "type": "", "value": {"lower": 20, "upper": 80}}}""",
            assert: args =>
            {
                Assert.Equal(20, args.Detail.Lower);
                Assert.Equal(80, args.Detail.Upper);
            })
        .Event(c => c.Change,
            argsJson: """{"detail": {"retType": "object", "type": "", "value": {"lower": 25, "upper": 75}}}""",
            assert: args =>
            {
                Assert.Equal(25, args.Detail.Lower);
                Assert.Equal(75, args.Detail.Upper);
            });

    [Fact]
    public void Events_FollowContract() => VerifyEventContract();

    [Fact]
    public void RangeSlider_RendersCorrectElement()
    {
        var cut = Render<IgbRangeSlider<double?>>();
        cut.Find("igc-range-slider").Should_Exist();
    }

    [Fact]
    public void RangeSlider_Lower_RendersAttribute()
    {
        var cut = Render<IgbRangeSlider<double?>>(p =>
            p.Add(x => x.Lower, 20));

        Assert.Equal(20.0, cut.Instance.Lower);
        Assert.Equal("20", cut.Find("igc-range-slider").GetAttribute("lower"));
    }

    [Fact]
    public void RangeSlider_Upper_RendersAttribute()
    {
        var cut = Render<IgbRangeSlider<double?>>(p =>
            p.Add(x => x.Upper, 80));

        Assert.Equal(80.0, cut.Instance.Upper);
        Assert.Equal("80", cut.Find("igc-range-slider").GetAttribute("upper"));
    }

    [Fact]
    public void RangeSlider_Min_RendersAttribute()
    {
        var cut = Render<IgbRangeSlider<double?>>(p =>
            p.Add(x => x.Min, 10));

        Assert.Equal("10", cut.Find("igc-range-slider").GetAttribute("min"));
    }

    [Fact]
    public void RangeSlider_Max_RendersAttribute()
    {
        var cut = Render<IgbRangeSlider<double?>>(p =>
            p.Add(x => x.Max, 200));

        Assert.Equal("200", cut.Find("igc-range-slider").GetAttribute("max"));
    }

    [Fact]
    public void RangeSlider_Step_RendersAttribute()
    {
        var cut = Render<IgbRangeSlider<double?>>(p =>
            p.Add(x => x.Step, 5));

        Assert.Equal("5", cut.Find("igc-range-slider").GetAttribute("step"));
    }

    [Fact]
    public void RangeSlider_Disabled_RendersAttribute()
    {
        var cut = Render<IgbRangeSlider<double?>>(p =>
            p.Add(x => x.Disabled, true));

        Assert.NotNull(cut.Find("igc-range-slider").GetAttribute("disabled"));
    }

    [Fact]
    public void RangeSlider_DiscreteTrack_RendersAttribute()
    {
        var cut = Render<IgbRangeSlider<double?>>(p =>
            p.Add(x => x.DiscreteTrack, true));

        Assert.NotNull(cut.Find("igc-range-slider").GetAttribute("discrete-track"));
    }

    [Fact]
    public void RangeSlider_HideTooltip_RendersAttribute()
    {
        var cut = Render<IgbRangeSlider<double?>>(p =>
            p.Add(x => x.HideTooltip, true));

        Assert.NotNull(cut.Find("igc-range-slider").GetAttribute("hide-tooltip"));
    }

    [Fact]
    public void RangeSlider_PrimaryTicks_RendersAttribute()
    {
        var cut = Render<IgbRangeSlider<double?>>(p =>
            p.Add(x => x.PrimaryTicks, 5));

        Assert.Equal("5", cut.Find("igc-range-slider").GetAttribute("primary-ticks"));
    }

    [Fact]
    public void RangeSlider_InheritsFromSliderBase()
    {
        Assert.True(typeof(IgbRangeSlider<double?>).IsSubclassOf(typeof(IgbSliderBase)));
    }

    /// <summary>
    /// The wrapper must report the same initial values as <c>IgbRangeSlider</c>'s web component,
    /// so reading a property that was never assigned does not lie about the rendered state.
    /// </summary>
    [Fact]
    public void RangeSlider_DefaultValues_MatchWebComponent()
    {
        var slider = new IgbRangeSlider<double?>();

        Assert.Equal(100, slider.Max);
        Assert.Equal(1, slider.Step);
    }

    [Fact]
    public void RangeSlider_UnsetThumbs_AreNullAndNotRendered()
    {
        // The web component then picks the thumbs.
        var cut = Render<IgbRangeSlider<double?>>(p => p.Add(x => x.Max, 10));

        Assert.Null(cut.Instance.Lower);
        Assert.Null(cut.Instance.Upper);
        var slider = cut.Find("igc-range-slider");
        Assert.False(slider.HasAttribute("lower"));
        Assert.False(slider.HasAttribute("upper"));
    }

    [Fact]
    public void RangeSlider_Change_CopiesThumbsBack()
    {
        Interop.PrimeReady();
        IgbRangeSliderValueEventArgs<double?>? received = null;
        var cut = Render<IgbRangeSlider<double?>>(p => p
            .Add(x => x.Max, 100)
            .Add(x => x.Change, (IgbRangeSliderValueEventArgs<double?> args) => received = args));

        Interop.RaiseEvent(Interop.ContainerIdOf(cut), "Change",
            """{"detail": {"retType": "object", "type": "", "value": {"lower": 10, "upper": 40}}}""");

        Assert.NotNull(received);
        Assert.Equal(10, cut.Instance.Lower);
        Assert.Equal(40, cut.Instance.Upper);
    }

    [Fact]
    public void RangeSlider_Change_RaisesLowerChangedAndUpperChanged()
    {
        // @bind-Lower and @bind-Upper without a Change handler: binding alone listens to Change.
        Interop.PrimeReady();
        double? lower = null;
        double? upper = null;
        var cut = Render<IgbRangeSlider<double?>>(p => p
            .Add(x => x.Lower, 10)
            .Add(x => x.Upper, 80)
            .Add(x => x.LowerChanged, (double? v) => lower = v)
            .Add(x => x.UpperChanged, (double? v) => upper = v));

        Interop.RaiseEvent(Interop.ContainerIdOf(cut), "Change",
            """{"detail": {"retType": "object", "type": "", "value": {"lower": 10, "upper": 50}}}""");

        // Only the thumb that moved reports a change.
        Assert.Null(lower);
        Assert.Equal(50, upper);
        Assert.Equal(50, cut.Instance.Upper);
    }

    [Fact]
    public void RangeSlider_SetUpper_IsKept()
    {
        var cut = Render<IgbRangeSlider<double?>>(p => p
            .Add(x => x.Max, 10)
            .Add(x => x.Upper, 3));

        Assert.Equal(3, cut.Instance.Upper);
    }

    [Fact]
    public void RangeSlider_NonNullable_UnsetThumbsAreNotRendered()
    {
        var cut = Render<IgbRangeSlider<double>>(p => p.Add(x => x.Max, 10));

        var slider = cut.Find("igc-range-slider");
        Assert.False(slider.HasAttribute("lower"));
        Assert.False(slider.HasAttribute("upper"));
    }

    [Fact]
    public void RangeSlider_Int_BindsItsThumbs()
    {
        Interop.PrimeReady();
        var lower = 10;
        var upper = 80;
        var cut = Render<IgbRangeSlider<int>>(p => p
            .Add(x => x.Lower, lower)
            .Add(x => x.Upper, upper)
            .Add(x => x.LowerChanged, (int v) => lower = v)
            .Add(x => x.UpperChanged, (int v) => upper = v));

        Assert.Equal("10", cut.Find("igc-range-slider").GetAttribute("lower"));

        Interop.RaiseEvent(Interop.ContainerIdOf(cut), "Change",
            """{"detail": {"retType": "object", "type": "", "value": {"lower": 10, "upper": 50}}}""");

        Assert.Equal(10, lower);
        Assert.Equal(50, upper);
        Assert.Equal(50, cut.Instance.Upper);
    }

    [Fact]
    public void RangeSlider_Change_HandlerWithTheBaseArgs_StillBinds()
    {
        // A handler written for the non-generic args gets the values as doubles.
        Interop.PrimeReady();
#pragma warning disable CS0618 // The obsolete args are what this test binds.
        IgbRangeSliderValueEventArgs? received = null;
        void OnChange(IgbRangeSliderValueEventArgs args) => received = args;
#pragma warning restore CS0618
        var cut = Render<IgbRangeSlider<int>>(p => p
            .Add(x => x.Change, (Action<IgbRangeSliderValueEventArgs<int>>)OnChange));

        Interop.RaiseEvent(Interop.ContainerIdOf(cut), "Change",
            """{"detail": {"retType": "object", "type": "", "value": {"lower": 10, "upper": 40}}}""");

        Assert.Equal(10.0, received!.Detail.Lower);
        Assert.Equal(40.0, received.Detail.Upper);
        Assert.Equal(40, cut.Instance.Upper);
    }

    [Fact]
    public void RangeSlider_UnsetThumbMovedToZero_RaisesItsChanged()
    {
        // The unset upper thumb starts at Max, so 0 is a change although Upper reads 0.
        Interop.PrimeReady();
        int? upper = null;
        var cut = Render<IgbRangeSlider<int>>(p => p
            .Add(x => x.UpperChanged, (int v) => upper = v));

        Interop.RaiseEvent(Interop.ContainerIdOf(cut), "Change",
            """{"detail": {"retType": "object", "type": "", "value": {"lower": 0, "upper": 0}}}""");

        Assert.Equal(0, upper);
    }

    [Fact]
    public void RangeSlider_UnsupportedType_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => new IgbRangeSlider<string>());
    }
}
