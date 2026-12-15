using System.Text.Json;
using IgniteUI.Blazor.Controls;
using IgniteUI.Blazor.Tests.Interop;

namespace IgniteUI.Blazor.Tests;

/// <summary>
/// The JSON data-source channel's item notifications as they cross the wire. Bound data rides
/// this channel on Blazor Server, which the default harness forces.
/// </summary>
public class JsonDataChannelTests : BlazorComponentTestBase
{
    private RendererMessageInteropHarness Wire => (RendererMessageInteropHarness)Interop;

    [Fact]
    public void SetItem_SendsEachSideOnItsOwnNullState()
    {
        Interop.PrimeReady();
        var cut = Render<IgbCombo<ComboItem, ComboItem>>();
        var component = cut.Instance;
        var manager = component.DataSourceManager!;
        var source = JsonDataSource.Create(new List<ComboItem> { new() { Id = 1, Text = "First" } }, manager)!;
        var replacement = JsonDataSourceItem.Create(new ComboItem { Id = 2, Text = "Replacement" }, null, manager);
        Interop.ClearObserved();

        // Each side is null-checked on its own: the new item used to be sent only when the old one was there.
        Interop.OnDispatcher(() => ((RefSink)component).OnRefNotifySetItem(source, "data", 0, null, replacement));
        Interop.OnDispatcher(() => ((RefSink)component).OnRefNotifySetItem(source, "data", 0, replacement, null));

        var sets = Wire.MessagesOfType(Interop.ContainerIdOf(cut), "refNotifySetItem", 2);
        Assert.Equal(2, sets.Count);

        Assert.Equal(JsonValueKind.Null, sets[0].GetProperty("oldItem").ValueKind);
        Assert.Equal(replacement.ToJson(), sets[0].GetProperty("newItem").GetRawText());

        Assert.Equal(replacement.ToJson(), sets[1].GetProperty("oldItem").GetRawText());
        Assert.Equal(JsonValueKind.Null, sets[1].GetProperty("newItem").ValueKind);
    }
}
