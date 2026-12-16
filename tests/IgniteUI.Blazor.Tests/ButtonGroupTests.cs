using Bunit;
using IgniteUI.Blazor.Controls;
using IgniteUI.Blazor.Tests.Interop;
using Microsoft.AspNetCore.Components;

namespace IgniteUI.Blazor.Tests;

public class ButtonGroupTests : ComponentWithContractTestBase<IgbButtonGroup<string>>
{
    protected override ComponentContract<IgbButtonGroup<string>> InteropContract { get; } = new ComponentContract<IgbButtonGroup<string>>()
        .Event(c => c.Select,
            argsJson: """{"detail": "toggle-1"}""",
            assert: args => Assert.Equal("toggle-1", args.Detail))
        .Event(c => c.Deselect,
            argsJson: """{"detail": "toggle-1"}""",
            assert: args => Assert.Equal("toggle-1", args.Detail))
        // The group binds the selected button's value (single selection is the default mode):
        .Bind<string?, IgbComponentValueChangedEventArgs>(c => c.Value, c => c.ValueChanged, via: c => c.Select,
            argsJson: """{"detail": "toggle-1"}""",
            expect: "toggle-1");

    [Fact]
    public void Events_FollowContract() => VerifyEventContract();

    [Fact]
    public void Binds_FollowContract() => VerifyBindContract();

    [Fact]
    public void ButtonGroup_RendersCorrectElement()
    {
        var cut = Render<IgbButtonGroup<string>>();
        cut.Find("igc-button-group").Should_Exist();
    }

    [Fact]
    public void ButtonGroup_Disabled_RendersAttribute()
    {
        var cut = Render<IgbButtonGroup<string>>(p =>
            p.Add(x => x.Disabled, true));

        Assert.True(cut.Instance.Disabled);
        Assert.NotNull(cut.Find("igc-button-group").GetAttribute("disabled"));
    }

    [Theory]
    [InlineData(ButtonGroupSelection.Single, "single")]
    [InlineData(ButtonGroupSelection.SingleRequired, "single-required")]
    [InlineData(ButtonGroupSelection.Multiple, "multiple")]
    public void ButtonGroup_Selection_RendersAttribute(ButtonGroupSelection selection, string expected)
    {
        var cut = Render<IgbButtonGroup<string>>(p =>
            p.Add(x => x.Selection, selection));

        Assert.Equal(selection, cut.Instance.Selection);
        Assert.Equal(expected, cut.Find("igc-button-group").GetAttribute("selection"));
    }

    [Fact]
    public void ButtonGroup_Alignment_Vertical()
    {
        var cut = Render<IgbButtonGroup<string>>(p =>
            p.Add(x => x.Alignment, ContentOrientation.Vertical));

        Assert.Equal(ContentOrientation.Vertical, cut.Instance.Alignment);
        Assert.Equal("vertical", cut.Find("igc-button-group").GetAttribute("alignment"));
    }

    [Fact]
    public void ButtonGroup_ChildContent_Renders()
    {
        var cut = Render<IgbButtonGroup<string>>(p =>
            p.AddChildContent("<igc-toggle-button>A</igc-toggle-button>"));

        Assert.Contains("A", cut.Find("igc-button-group").InnerHtml);
    }

    [Fact]
    public void ButtonGroup_TypeMetadata()
    {
        var bg = new IgbButtonGroup<string>();
        Assert.Equal("WebButtonGroup", bg.RendererType);
    }

    // Binding: Value is the selection, reduced from the Select / Deselect events.

    private static string Detail(string value) => $$"""{"detail": "{{value}}"}""";

    /// <summary>Renders a group with a ready client, which the single-mode deselect calls before it applies.</summary>
    private (IRenderedComponent<IgbButtonGroup<TValue>> Cut, InteropHarness Harness, string Id) RenderGroup<TValue>(
        Action<ComponentParameterCollectionBuilder<IgbButtonGroup<TValue>>> arrange)
    {
        var harness = InteropFor<IgbButtonGroup<TValue>>();
        harness.PrimeReady();
        var cut = Render(arrange);
        return (cut, harness, harness.ContainerIdOf(cut));
    }

    /// <summary>
    /// Holds the answer to the single-mode deselect's client call, as a real reply is held: it cannot overtake
    /// a Select the same click raises.
    /// </summary>
    private static void HoldTheAnswer(InteropHarness harness) =>
        harness.SetupPropertyRead("Selection", InteropReturn.Deferred);

    /// <summary>Answers the one client call the deselect made; what it leads to has happened when this returns.</summary>
    private static void Answer(InteropHarness harness, string id) =>
        harness.CompleteDeferred(Assert.Single(harness.PropertyReads(id, "Selection")), InteropReturn.String("single"));

    [Fact]
    public void Value_RendersAsSelectedItems()
    {
        var cut = Render<IgbButtonGroup<string>>(p => p.Add(x => x.Value, "a"));

        Assert.Equal("""["a"]""", cut.Find("igc-button-group").GetAttribute("selected-items"));
        Assert.Null(cut.Find("igc-button-group").GetAttribute("value"));
    }

    [Fact]
    public void ArrayValue_RendersAsSelectedItems()
    {
        var cut = Render<IgbButtonGroup<string[]>>(p => p
            .Add(x => x.Selection, ButtonGroupSelection.Multiple)
            .Add(x => x.Value, ["a", "b"]));

        Assert.Equal("""["a", "b"]""", cut.Find("igc-button-group").GetAttribute("selected-items"));
    }

    [Fact]
    public void Binding_MultipleMode_AddsAndRemoves()
    {
        var notified = new List<string[]?>();
        var (cut, harness, id) = RenderGroup<string[]>(p => p
            .Add(x => x.Selection, ButtonGroupSelection.Multiple)
            .Bind(x => x.Value, [], notified.Add));

        harness.RaiseEvent(id, "Select", Detail("a"));
        harness.RaiseEvent(id, "Select", Detail("b"));
        harness.RaiseEvent(id, "Deselect", Detail("a"));

        Assert.Equal(3, notified.Count);
        // Each notification is a new array, never one mutated afterwards:
        Assert.Equal(new[] { "a" }, notified[0]);
        Assert.Equal(new[] { "a", "b" }, notified[1]);
        Assert.Equal(new[] { "b" }, notified[2]);
        Assert.Equal(3, notified.Distinct(ReferenceEqualityComparer.Instance).Count());
        Assert.Equal(new[] { "b" }, cut.Instance.Value);
        Assert.Empty(harness.PropertyReads(id, "Selection"));
    }

    [Fact]
    public void Binding_MultipleMode_IgnoresWhatChangesNothing()
    {
        var notified = new List<string[]?>();
        var (_, harness, id) = RenderGroup<string[]>(p => p
            .Add(x => x.Selection, ButtonGroupSelection.Multiple)
            .Bind(x => x.Value, ["a"], notified.Add));

        harness.RaiseEvent(id, "Select", Detail("a"));
        harness.RaiseEvent(id, "Deselect", Detail("z"));
        // A button without a value:
        harness.RaiseEvent(id, "Select", "{}");
        harness.RaiseEvent(id, "Deselect", "{}");

        Assert.Empty(notified);
    }

    [Fact]
    public void Binding_DoesNotMutateTheParentsArray()
    {
        string[] initial = ["a"];
        var (cut, harness, id) = RenderGroup<string[]>(p => p
            .Add(x => x.Selection, ButtonGroupSelection.Multiple)
            .Bind(x => x.Value, initial, _ => { }));

        harness.RaiseEvent(id, "Select", Detail("b"));

        Assert.Equal(new[] { "a" }, initial);
        Assert.Equal(new[] { "a", "b" }, cut.Instance.Value);
    }

    [Fact]
    public void Value_MustFitTheSelectionMode()
    {
        var single = Assert.Throws<InvalidOperationException>(() => Render<IgbButtonGroup<string>>(p => p
            .Add(x => x.Selection, ButtonGroupSelection.Multiple)
            .Bind(x => x.Value, null, _ => { })));
        Assert.Contains("must be an array", single.Message);

        var array = Assert.Throws<InvalidOperationException>(() => Render<IgbButtonGroup<string[]>>(p => p
            .Add(x => x.Value, ["a"])));
        Assert.Contains("must be a single value", array.Message);

        // A group that does not use Value takes any TValue:
        Render<IgbButtonGroup<string>>(p => p.Add(x => x.Selection, ButtonGroupSelection.Multiple));
    }

    [Fact]
    public void BoundValue_MustBeNullableInSingleMode()
    {
        // Toggling off in Single would write back the type's default, which selects a button:
        var nonNullable = Assert.Throws<InvalidOperationException>(() => Render<IgbButtonGroup<DayOfWeek>>(p => p
            .Bind(x => x.Value, DayOfWeek.Monday, _ => { })));
        Assert.Contains("must be nullable", nonNullable.Message);

        Render<IgbButtonGroup<DayOfWeek>>(p => p
            .Add(x => x.Selection, ButtonGroupSelection.SingleRequired)
            .Bind(x => x.Value, DayOfWeek.Monday, _ => { }));
        Render<IgbButtonGroup<DayOfWeek?>>(p => p.Bind(x => x.Value, DayOfWeek.Monday, _ => { }));
        // One-way, with nothing to write back:
        var oneWay = Render<IgbButtonGroup<DayOfWeek>>(p => p.Add(x => x.Value, DayOfWeek.Monday));
        Assert.Equal("""["Monday"]""", oneWay.Find("igc-button-group").GetAttribute("selected-items"));
    }

    [Fact]
    public void UnsupportedType_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => new IgbButtonGroup<Guid>());
        Assert.Throws<InvalidOperationException>(() => new IgbButtonGroup<DateTime[]>());
        Assert.Throws<InvalidOperationException>(() => new IgbButtonGroup<List<string>>());
        // Primitive, but not converted back from a button's value:
        Assert.Throws<InvalidOperationException>(() => new IgbButtonGroup<nint>());
        Assert.Throws<InvalidOperationException>(() => new IgbButtonGroup<nuint?>());
    }

    [Fact]
    public void SelectedItems_Obsolete_StillRenders()
    {
#pragma warning disable CS0618 // SelectedItems is obsolete
        var cut = Render<IgbButtonGroup<string>>(p => p
            .Add(x => x.Selection, ButtonGroupSelection.Multiple)
            .Add(x => x.SelectedItems, ["a", "b"]));
#pragma warning restore CS0618

        Assert.Equal("""["a", "b"]""", cut.Find("igc-button-group").GetAttribute("selected-items"));
    }

    [Fact]
    public void Binding_SingleMode_ToggleOff_NotifiesEmptyOnceTheClientAnswers()
    {
        var values = new List<string?>();
        var (cut, harness, id) = RenderGroup<string>(p => p.Bind(x => x.Value, "a", values.Add));
        HoldTheAnswer(harness);

        harness.RaiseEvent(id, "Deselect", Detail("a"));

        // Not before the client answers: the Select of a switch could still be on its way.
        Assert.Empty(values);

        Answer(harness, id);

        Assert.Equal(new string?[] { null }, values);
        Assert.Null(cut.Instance.Value);
    }

    [Fact]
    public void Binding_SingleMode_Switch_NotifiesOnceWithNoEmptyStep()
    {
        var values = new List<string?>();
        var (cut, harness, id) = RenderGroup<string>(p => p.Bind(x => x.Value, "a", values.Add));
        HoldTheAnswer(harness);

        harness.RaiseEvent(id, "Deselect", Detail("a"));
        harness.RaiseEvent(id, "Select", Detail("b"));
        // The same answer applies the deselect in the toggle-off test.
        Answer(harness, id);

        Assert.Equal(new string?[] { "b" }, values);
        Assert.Equal("b", cut.Instance.Value);
    }

    [Fact]
    public void Binding_SingleMode_ToggleOffAndBackOn_KeepsTheSelection()
    {
        var values = new List<string?>();
        var (cut, harness, id) = RenderGroup<string>(p => p.Bind(x => x.Value, "a", values.Add));
        HoldTheAnswer(harness);

        harness.RaiseEvent(id, "Deselect", Detail("a"));
        harness.RaiseEvent(id, "Select", Detail("a"));
        Answer(harness, id);

        // Back where it started, so there is nothing to report, and never an empty selection on the way:
        Assert.Empty(values);
        Assert.Equal("a", cut.Instance.Value);
    }

    [Fact]
    public void Binding_SingleRequiredMode_IgnoresDeselect()
    {
        var values = new List<string?>();
        var (cut, harness, id) = RenderGroup<string>(p => p
            .Add(x => x.Selection, ButtonGroupSelection.SingleRequired)
            .Bind(x => x.Value, "a", values.Add));

        harness.RaiseEvent(id, "Deselect", Detail("a"));
        Assert.Empty(values);
        Assert.Equal("a", cut.Instance.Value);

        harness.RaiseEvent(id, "Select", Detail("b"));

        Assert.Equal(new string?[] { "b" }, values);
        Assert.Empty(harness.PropertyReads(id, "Selection"));
    }

    [Fact]
    public void Unbound_EventsLeaveTheSelectionAlone()
    {
        IgbComponentValueChangedEventArgs? selected = null;
        IgbComponentValueChangedEventArgs? deselected = null;
        var (cut, harness, id) = RenderGroup<string>(p => p
            .Add(x => x.Select, (IgbComponentValueChangedEventArgs e) => selected = e)
            .Add(x => x.Deselect, (IgbComponentValueChangedEventArgs e) => deselected = e));

        harness.RaiseEvent(id, "Select", Detail("b"));
        harness.RaiseEvent(id, "Deselect", Detail("b"));
        cut.Render();

        Assert.Equal("b", selected?.Detail);
        Assert.Equal("b", deselected?.Detail);
        Assert.Null(cut.Instance.Value);
        Assert.Null(cut.Find("igc-button-group").GetAttribute("selected-items"));
        Assert.Empty(harness.PropertyReads(id, "Selection"));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Binding_WithUserSelectHandler_BothReceiveTheEvent(bool handlerFirst)
    {
        IgbComponentValueChangedEventArgs? received = null;
        var values = new List<string?>();
        void Handler(ComponentParameterCollectionBuilder<IgbButtonGroup<string>> p) =>
            p.Add(x => x.Select, (IgbComponentValueChangedEventArgs e) => received = e);
        void Binding(ComponentParameterCollectionBuilder<IgbButtonGroup<string>> p) =>
            p.Bind(x => x.Value, null, values.Add);

        var (cut, harness, id) = RenderGroup<string>(p =>
        {
            if (handlerFirst)
            {
                Handler(p);
                Binding(p);
            }
            else
            {
                Binding(p);
                Handler(p);
            }
        });

        harness.RaiseEvent(id, "Select", Detail("b"));

        Assert.Equal("b", received?.Detail);
        Assert.Equal(new string?[] { "b" }, values);
        // The member reports the user's handler, not the binding's internal one.
        Assert.True(cut.Instance.Select.HasDelegate);
    }

    // Values other than strings cross as strings: enums by member name, numbers in the invariant culture.

    [Fact]
    public void Enum_BindValue_AdoptsTheMemberNamed()
    {
        var values = new List<DayOfWeek>();
        var (cut, harness, id) = RenderGroup<DayOfWeek>(p => p
            .Add(x => x.Selection, ButtonGroupSelection.SingleRequired)
            .Bind(x => x.Value, DayOfWeek.Monday, values.Add));

        harness.RaiseEvent(id, "Select", """{"detail": "Friday"}""");

        Assert.Equal(new[] { DayOfWeek.Friday }, values);
        Assert.Equal(DayOfWeek.Friday, cut.Instance.Value);
    }

    [Fact]
    public void NullableEnum_BindValue_SelectsAndClears()
    {
        var values = new List<DayOfWeek?>();
        var (cut, harness, id) = RenderGroup<DayOfWeek?>(p => p
            .Bind(x => x.Value, null, values.Add));
        harness.SetupPropertyRead("Selection", InteropReturn.Deferred);

        harness.RaiseEvent(id, "Select", """{"detail": "Friday"}""");
        harness.RaiseEvent(id, "Deselect", """{"detail": "Friday"}""");
        harness.CompleteDeferred(Assert.Single(harness.PropertyReads(id, "Selection")), InteropReturn.String("single"));

        Assert.Equal(new DayOfWeek?[] { DayOfWeek.Friday, null }, values);
        Assert.Null(cut.Instance.Value);
    }

    [Fact]
    public void EnumArray_RendersAsMemberNames()
    {
        var cut = Render<IgbButtonGroup<DayOfWeek[]>>(p => p
            .Add(x => x.Selection, ButtonGroupSelection.Multiple)
            .Add(x => x.Value, [DayOfWeek.Monday, DayOfWeek.Friday]));

        Assert.Equal("""["Monday", "Friday"]""", cut.Find("igc-button-group").GetAttribute("selected-items"));
    }

    [Theory]
    [InlineData("""{"detail": "2"}""")]
    [InlineData("""{"detail": 2}""")]
    public void IntArray_Bind_AdoptsTheNumber(string argsJson)
    {
        var notified = new List<int[]?>();
        var (_, harness, id) = RenderGroup<int[]>(p => p
            .Add(x => x.Selection, ButtonGroupSelection.Multiple)
            .Bind(x => x.Value, [1], notified.Add));

        harness.RaiseEvent(id, "Select", argsJson);

        Assert.Equal(new[] { 1, 2 }, Assert.Single(notified));
    }

    [Fact]
    public void IntArray_RendersAsStrings()
    {
        var cut = Render<IgbButtonGroup<int[]>>(p => p
            .Add(x => x.Selection, ButtonGroupSelection.Multiple)
            .Add(x => x.Value, [1, 2]));

        // Strings, as the buttons' value attributes they are matched against are:
        Assert.Equal("""["1", "2"]""", cut.Find("igc-button-group").GetAttribute("selected-items"));
    }

    [Fact]
    public void Select_ValueThatDoesNotConvert_IsTakenBack()
    {
        var values = new List<int>();
        var (cut, harness, id) = RenderGroup<int>(p => p
            .Add(x => x.Selection, ButtonGroupSelection.SingleRequired)
            .Bind(x => x.Value, 1, values.Add));
        var rendered = new List<string?>();
        cut.OnAfterRender += (_, _) => rendered.Add(cut.Find("igc-button-group").GetAttribute("selected-items"));

        // The conversion throws; the event dispatch logs it.
        harness.RaiseEvent(id, "Select", Detail("Small"));

        // Rendered as the client shows it, then as it was, so the client takes the selection back:
        Assert.Equal(["""["Small"]""", """["1"]"""], rendered);
        Assert.Empty(values);
        Assert.Equal(1, cut.Instance.Value);
    }

    [Fact]
    public void Int_ButtonWithoutAValue_IsNotReportedAsZero()
    {
        var values = new List<int>();
        var (cut, harness, id) = RenderGroup<int>(p => p
            .Add(x => x.Selection, ButtonGroupSelection.SingleRequired)
            .Bind(x => x.Value, 1, values.Add));

        harness.RaiseEvent(id, "Select", "{}");

        Assert.Empty(values);
        Assert.Equal(1, cut.Instance.Value);
    }
}
