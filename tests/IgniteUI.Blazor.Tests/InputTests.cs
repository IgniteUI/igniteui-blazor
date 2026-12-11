using System.Linq.Expressions;
using Bunit;
using IgniteUI.Blazor.Controls;
using Microsoft.AspNetCore.Components.Forms;
using IgniteUI.Blazor.Tests.Interop;

namespace IgniteUI.Blazor.Tests;

public class InputTests : ComponentWithContractTestBase<IgbInput>
{
    protected override ComponentContract<IgbInput> InteropContract { get; } = new ComponentContract<IgbInput>()
        .Getter(c => c.GetCurrentValueAsync(), c => c.GetCurrentValue(), "Value", returns: "hello")
        // A null from the client reads as "" through the non-nullable getter.
        .Getter(c => c.GetCurrentValueAsync(), c => c.GetCurrentValue(), "Value",
            returns: InteropReturn.Object("", "null"), expect: "")
        .Method(c => c.StepUpAsync(2), c => c.StepUp(2), "stepUp", args: [2.0], types: ["Number"])
        .Method(c => c.StepDownAsync(2), c => c.StepDown(2), "stepDown", args: [2.0], types: ["Number"])
        .Method(c => c.SelectAsync(), c => c.Select(), "select")
        .Method(c => c.FocusComponentAsync(new IgbFocusOptions { PreventScroll = true }), c => c.FocusComponent(new IgbFocusOptions { PreventScroll = true }),
            "focus", args: [new JsonSubset("""{"preventScroll": true}""")], types: ["Json"])
        .Method(c => c.BlurComponentAsync(), c => c.BlurComponent(), "blur")
        .Method(c => c.ReportValidityAsync(), c => c.ReportValidity(), "reportValidity", returns: false)
        .Method(c => c.CheckValidityAsync(), c => c.CheckValidity(), "checkValidity", returns: true)
        .Method(c => c.SetCustomValidityAsync("custom message"), c => c.SetCustomValidity("custom message"),
            "setCustomValidity", args: ["custom message"], types: ["String"])
        .Event(c => c.Change,
            argsJson: """{"detail": "new value"}""",
            assert: args => Assert.Equal("new value", args.Detail))
        // The nullable Detail keeps a null from the client apart from an empty string.
        .Event(c => c.Change,
            argsJson: """{"detail": null}""",
            assert: args => Assert.Null(args.Detail))
        .Event(c => c.Change,
            argsJson: """{"detail": ""}""",
            assert: args => Assert.Equal("", args.Detail))
        .Bind(c => c.Value, c => c.ValueChanged, via: c => c.Change,
            argsJson: """{"detail": "new value"}""", expect: "new value")
        .Event(c => c.InputOcurred,
            argsJson: """{"detail": "typed text"}""",
            assert: args => Assert.Equal("typed text", args.Detail))
        .Event(c => c.Focus)
        .Event(c => c.Blur);

    [Fact]
    public Task Methods_FollowContract() => VerifyMethodContract();

    [Fact]
    public void Events_FollowContract() => VerifyEventContract();

    [Fact]
    public void Binds_FollowContract() => VerifyBindContract();

    [Fact]
    public void Input_RendersCorrectElement()
    {
        var cut = Render<IgbInput>();
        Assert.NotNull(cut.Find("igc-input"));
    }

    [Fact]
    public void Input_TypeMetadata_IsCorrect()
    {
        var input = new IgbInput();
        Assert.Equal("WebInput", input.RendererType);
    }

    [Fact]
    public void Input_Value_RendersAttribute()
    {
        var cut = Render<IgbInput>(parameters =>
            parameters.Add(p => p.Value, "hello"));

        var element = cut.Find("igc-input");
        Assert.Equal("hello", cut.Instance.Value);
        Assert.Equal("hello", element.GetAttribute("value"));
    }

    [Fact]
    public void Input_DisplayType_Email()
    {
        var cut = Render<IgbInput>(parameters =>
            parameters.Add(p => p.DisplayType, InputType.Email));

        var element = cut.Find("igc-input");
        Assert.Equal(InputType.Email, cut.Instance.DisplayType);
        Assert.Equal("email", element.GetAttribute("type"));
    }

    [Fact]
    public void Input_DisplayType_Password()
    {
        var cut = Render<IgbInput>(parameters =>
            parameters.Add(p => p.DisplayType, InputType.Password));

        var element = cut.Find("igc-input");
        Assert.Equal("password", element.GetAttribute("type"));
    }

    [Fact]
    public void Input_Placeholder_RendersAttribute()
    {
        var cut = Render<IgbInput>(parameters =>
            parameters.Add(p => p.Placeholder, "Enter text..."));

        var element = cut.Find("igc-input");
        Assert.Equal("Enter text...", cut.Instance.Placeholder);
        Assert.Equal("Enter text...", element.GetAttribute("placeholder"));
    }

    [Fact]
    public void Input_Disabled_RendersAttribute()
    {
        var cut = Render<IgbInput>(parameters =>
            parameters.Add(p => p.Disabled, true));

        var element = cut.Find("igc-input");
        Assert.True(cut.Instance.Disabled);
        Assert.NotNull(element.GetAttribute("disabled"));
    }

    [Fact]
    public void Input_Required_RendersAttribute()
    {
        var cut = Render<IgbInput>(parameters =>
            parameters.Add(p => p.Required, true));

        var element = cut.Find("igc-input");
        Assert.True(cut.Instance.Required);
        Assert.NotNull(element.GetAttribute("required"));
    }

    [Fact]
    public void Input_ReadOnly_RendersAttribute()
    {
        var cut = Render<IgbInput>(parameters =>
            parameters.Add(p => p.ReadOnly, true));

        var element = cut.Find("igc-input");
        Assert.True(cut.Instance.ReadOnly);
        Assert.NotNull(element.GetAttribute("readonly"));
    }

    [Fact]
    public void Input_MinLength_RendersAttribute()
    {
        var cut = Render<IgbInput>(parameters =>
            parameters.Add(p => p.MinLength, 3.0));

        var element = cut.Find("igc-input");
        Assert.Equal(3.0, cut.Instance.MinLength);
        Assert.Equal("3", element.GetAttribute("minlength"));
    }

    [Fact]
    public void Input_MaxLength_RendersAttribute()
    {
        var cut = Render<IgbInput>(parameters =>
            parameters.Add(p => p.MaxLength, 100.0));

        var element = cut.Find("igc-input");
        Assert.Equal(100.0, cut.Instance.MaxLength);
        Assert.Equal("100", element.GetAttribute("maxlength"));
    }

    [Fact]
    public void Input_Autofocus_RendersAttribute()
    {
        var cut = Render<IgbInput>(parameters =>
            parameters.Add(p => p.Autofocus, true));

        var element = cut.Find("igc-input");
        Assert.True(cut.Instance.Autofocus);
        Assert.NotNull(element.GetAttribute("autofocus"));
    }

    [Fact]
    public void Input_Pattern_RendersAttribute()
    {
        var cut = Render<IgbInput>(parameters =>
            parameters.Add(p => p.Pattern, "[A-Za-z]+"));

        var element = cut.Find("igc-input");
        Assert.Equal("[A-Za-z]+", cut.Instance.Pattern);
        Assert.Equal("[A-Za-z]+", element.GetAttribute("pattern"));
    }

    [Fact]
    public void Input_Label_RendersAttribute()
    {
        var cut = Render<IgbInput>(parameters =>
            parameters.Add(p => p.Label, "Username"));

        var element = cut.Find("igc-input");
        Assert.Equal("Username", cut.Instance.Label);
        Assert.Equal("Username", element.GetAttribute("label"));
    }

    [Fact]
    public void Input_Name_RendersAttribute()
    {
        var cut = Render<IgbInput>(parameters =>
            parameters.Add(p => p.Name, "field"));

        var element = cut.Find("igc-input");
        Assert.Equal("field", cut.Instance.Name);
        Assert.Equal("field", Assert.Single(element.Attributes, a => a.Name == "name").Value);
        Assert.Null(element.GetAttribute("form-name"));
    }

    [Fact]
    public void Input_Outlined_RendersAttribute()
    {
        var cut = Render<IgbInput>(parameters =>
            parameters.Add(p => p.Outlined, true));

        var element = cut.Find("igc-input");
        Assert.True(cut.Instance.Outlined);
        Assert.NotNull(element.GetAttribute("outlined"));
    }

    [Fact]
    public void Input_Invalid_RendersAttribute()
    {
        var cut = Render<IgbInput>(parameters =>
            parameters.Add(p => p.Invalid, true));

        var element = cut.Find("igc-input");
        Assert.True(cut.Instance.Invalid);
        Assert.NotNull(element.GetAttribute("invalid"));
    }

    [Fact]
    public void Input_Min_RendersAttribute()
    {
        var cut = Render<IgbInput>(parameters =>
            parameters.Add(p => p.Min, 0));

        var element = cut.Find("igc-input");
        Assert.Equal(0.0, cut.Instance.Min);
        Assert.Equal("0", element.GetAttribute("min"));
    }

    [Fact]
    public void Input_Max_RendersAttribute()
    {
        var cut = Render<IgbInput>(parameters =>
            parameters.Add(p => p.Max, 100));

        var element = cut.Find("igc-input");
        Assert.Equal(100.0, cut.Instance.Max);
        Assert.Equal("100", element.GetAttribute("max"));
    }

    [Fact]
    public void Input_Step_RendersAttribute()
    {
        var cut = Render<IgbInput>(parameters =>
            parameters.Add(p => p.Step, 5));

        var element = cut.Find("igc-input");
        Assert.Equal(5.0, cut.Instance.Step);
        Assert.Equal("5", element.GetAttribute("step"));
    }

    [Fact]
    public void Input_Constraints_Unset_RenderNoAttributes()
    {
        var cut = Render<IgbInput>();

        // Unset: no constraint. 0 is a real min or length limit, so the wrapper must not report it here.
        var element = cut.Find("igc-input");
        Assert.Null(cut.Instance.MinLength);
        Assert.Null(cut.Instance.MaxLength);
        Assert.Null(cut.Instance.Min);
        Assert.Null(cut.Instance.Max);
        Assert.Null(cut.Instance.Step);
        Assert.Null(element.GetAttribute("minlength"));
        Assert.Null(element.GetAttribute("maxlength"));
        Assert.Null(element.GetAttribute("min"));
        Assert.Null(element.GetAttribute("max"));
        Assert.Null(element.GetAttribute("step"));
    }

    [Fact]
    public void Input_Autocomplete_RendersAttribute()
    {
        var cut = Render<IgbInput>(parameters =>
            parameters.Add(p => p.Autocomplete, "email"));

        var element = cut.Find("igc-input");
        Assert.Equal("email", cut.Instance.Autocomplete);
        Assert.Equal("email", element.GetAttribute("autocomplete"));
    }

    [Fact]
    public void Input_InputMode_RendersAsAttribute()
    {
        var cut = Render<IgbInput>(parameters =>
            parameters.Add(p => p.InputMode, "numeric"));

        var element = cut.Find("igc-input");
        Assert.Equal("numeric", cut.Instance.InputMode);
        Assert.Equal("numeric", element.GetAttribute("inputmode"));
    }

    [Fact]
    public void Input_ValidateOnly_RendersAttribute()
    {
        var cut = Render<IgbInput>(parameters =>
            parameters.Add(p => p.ValidateOnly, true));

        var element = cut.Find("igc-input");
        Assert.True(cut.Instance.ValidateOnly);
        Assert.NotNull(element.GetAttribute("validate-only"));
    }

    // #605: inside an EditForm, a change the EditContext cannot take must not cut the Change event short.

    [Fact]
    public void Change_InsideEditForm_RunsWhenValueExpressionIsNotAMemberAccess()
    {
        var city = "Sofia";
        var changes = 0;
        var editContext = new EditContext(new object());

        // What @bind-Value:get="city.ToUpper()" @bind-Value:set=... expands to.
        var changedValue = RaiseChangeInEditForm(editContext, () => city.ToUpper(), v => city = v, () => changes++);

        Assert.Equal("new value", changedValue);
        Assert.Equal("new value", city);
        Assert.Equal(1, changes);
        Assert.False(editContext.IsModified());
    }

    [Fact]
    public void Change_InsideEditForm_RunsWhenOnFieldChangedThrows()
    {
        var model = new Person();
        var changes = 0;
        var notified = 0;
        var editContext = new EditContext(model);
        editContext.OnFieldChanged += (_, _) =>
        {
            notified++;
            throw new InvalidOperationException("validator failed");
        };

        RaiseChangeInEditForm(editContext, () => model.Name, v => model.Name = v, () => changes++);

        Assert.Equal(1, notified);
        Assert.True(editContext.IsModified(new FieldIdentifier(model, nameof(Person.Name))));
        Assert.Equal("new value", model.Name);
        Assert.Equal(1, changes);
    }

    [Fact]
    public void Change_InsideEditForm_RunsWhenValueExpressionOwnerThrows()
    {
        var state = new FormState();
        var changes = 0;
        var editContext = new EditContext(state);

        // FieldIdentifier.Create evaluates the owner, state.Current, whose getter throws while nothing is selected.
        RaiseChangeInEditForm(editContext, () => state.Current.Name, _ => { }, () => changes++);

        Assert.Equal(1, changes);
        Assert.False(editContext.IsModified());
    }

    private string? RaiseChangeInEditForm(EditContext editContext, Expression<Func<string?>> valueExpression,
        Action<string> setValue, Action onChange)
    {
        var harness = InteropFor<IgbInput>();
        harness.PrimeReady();
        string? changedValue = null;

        var cut = Render<IgbInput>(ps => ps
            .AddCascadingValue(editContext)
            .Add(p => p.Value, "Sofia")
            .Add(p => p.ValueChanged, (string v) => { changedValue = v; setValue(v); })
            .Add(p => p.ValueExpression, valueExpression)
            .Add(p => p.Change, (IgbComponentValueChangedEventArgs _) => onChange()));

        harness.RaiseEvent(harness.ContainerIdOf(cut), "Change", """{"detail": "new value"}""");
        return changedValue;
    }

    private sealed class Person
    {
        public string? Name { get; set; }
    }

    private sealed class FormState
    {
        public Person Current => throw new InvalidOperationException("nothing selected");
    }
}
