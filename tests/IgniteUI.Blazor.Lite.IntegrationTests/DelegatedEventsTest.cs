using IgniteUI.Blazor.Lite.IntegrationTests.Infrastructure;

namespace IgniteUI.Blazor.Lite.IntegrationTests
{
    /// <summary>
    /// Container events fired by child elements (<c>/delegated-events</c>).
    /// </summary>
    [Parallelizable(ParallelScope.Self)]
    public class DelegatedEventsTest : BlazorPageTest<Program>
    {
        [SetUp]
        public async Task OpenPage()
        {
            await Page.GotoAsync("http://localhost:5249/delegated-events");
            await Page.WaitForFunctionAsync("() => window.appLoaded === true");
        }

        [Test]
        public async Task RadioChange_ReachesTheRadioGroup()
        {
            await Page.Locator("igc-radio[value='b']").ClickAsync();

            await Expect(Page.Locator("#radio-value")).ToHaveTextAsync("b");
            Assert.That(await WaitForLog("group Change b"), Is.EqualTo(new[] { "group Change b" }));
        }

        [Test]
        public async Task PanelEvents_ReachOnlyTheirOwnAccordion()
        {
            await ClickPanelHeader("#outer-panel");
            await WaitForLog("outer accordion Opened");
            await ClickPanelHeader("#inner-panel");

            Assert.That(await WaitForLog("inner accordion Opened"), Is.EqualTo(new[]
            {
                "outer accordion Opening",
                "outer accordion Opened",
                "inner accordion Opening",
                "inner accordion Opened",
            }));
        }

        [Test]
        public async Task TileEvents_ReachTheTileManager()
        {
            await Page.WaitForFunctionAsync(
                "() => document.querySelector('#tile')?.shadowRoot?.querySelector('slot[name=\"maximize-action\"] igc-icon-button')");
            await Page.EvaluateAsync(
                "() => document.querySelector('#tile').shadowRoot.querySelector('slot[name=\"maximize-action\"] igc-icon-button').click()");

            Assert.That(await WaitForLog("tile manager TileMaximize"), Is.EqualTo(new[] { "tile manager TileMaximize" }));
        }

        private async Task ClickPanelHeader(string panel)
        {
            await Page.WaitForFunctionAsync(
                $"() => document.querySelector('{panel}')?.shadowRoot?.querySelector('[part=\"header\"]')");
            await Page.EvaluateAsync(
                $"() => document.querySelector('{panel}').shadowRoot.querySelector('[part=\"header\"]').click()");
        }

        private async Task<string[]> WaitForLog(string entry)
        {
            await Page.WaitForFunctionAsync(
                $"() => [...document.querySelectorAll('#log li')].some(li => li.textContent === '{entry}')");
            return await Page.EvaluateAsync<string[]>(
                "() => [...document.querySelectorAll('#log li')].map(li => li.textContent)");
        }
    }
}
