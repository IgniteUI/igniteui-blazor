using IgniteUI.Blazor.Lite.IntegrationTests.Infrastructure;

namespace IgniteUI.Blazor.Lite.IntegrationTests
{
    /// <summary>
    /// Resize events of a splitter nested in another one (<c>/nested-splitter-events</c>).
    /// </summary>
    [Parallelizable(ParallelScope.Self)]
    public class NestedSplitterEventsTest : BlazorPageTest<Program>
    {
        [Test]
        public async Task ResizeEvents_ReachOnlyTheResizedSplitter()
        {
            await Page.GotoAsync("http://localhost:5249/nested-splitter-events");
            await Page.WaitForFunctionAsync("() => window.appLoaded === true");
            await Page.WaitForFunctionAsync(
                $"() => [{OuterSplitter}, {InnerSplitter}].every(s => document.querySelector(s)?.shadowRoot?.querySelector('[part=\"splitter-bar\"]'))");

            await ResizeWithKeyboard(InnerSplitter, "ArrowDown");
            // The outer splitter's own resize comes last, so any outer events from the inner gesture precede it.
            await ResizeWithKeyboard(OuterSplitter, "ArrowRight");

            await Page.WaitForFunctionAsync(
                "() => [...document.querySelectorAll('#log li')].some(li => li.textContent === 'outer ResizeEnd')");
            var log = await Page.EvaluateAsync<string[]>(
                "() => [...document.querySelectorAll('#log li')].map(li => li.textContent)");

            Assert.That(log, Is.EqualTo(new[]
            {
                "inner ResizeStart",
                "inner ResizeEnd",
                "outer ResizeStart",
                "outer ResizeEnd",
            }));
        }

        private const string OuterSplitter = "'#container > igc-splitter'";
        private const string InnerSplitter = "'#container igc-splitter igc-splitter'";

        private async Task ResizeWithKeyboard(string splitter, string key)
        {
            await Page.EvaluateAsync(
                $"() => document.querySelector({splitter}).shadowRoot.querySelector('[part=\"splitter-bar\"]').focus()");
            await Page.Keyboard.PressAsync(key);
        }
    }
}
