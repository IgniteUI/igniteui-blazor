using IgniteUI.Blazor.Lite.IntegrationTests.Infrastructure;
using Microsoft.Playwright;

namespace IgniteUI.Blazor.Lite.IntegrationTests
{
    /// <summary>
    /// The Radio Group's <c>Value</c> binding against the real web component, on both render modes:
    /// Server (<c>/radio-group-binding</c>) and WebAssembly (<c>/radio-group-binding-wasm</c>).
    /// </summary>
    [Parallelizable(ParallelScope.Self)]
    [TestFixture("radio-group-binding")]
    [TestFixture("radio-group-binding-wasm")]
    public class RadioGroupBindingTest(string page) : BlazorPageTest<Program>
    {
        /// <summary>A selection the parent does not adopt is taken back in the web component.</summary>
        [Test]
        public async Task RejectedSelection_IsRevertedInTheGroup()
        {
            await Page.GotoAsync($"http://localhost:5249/{page}");
            await ExpectCheckedAsync("a");

            // An adopted selection first, so the binding is known to be live.
            await ClickAsync("c");
            await Expect(Page.Locator("#rejecting output")).ToHaveTextAsync("c");

            await ClickAsync("b");

            await ExpectCheckedAsync("c");
            await Expect(Page.Locator("#rejecting output")).ToHaveTextAsync("c");
        }

        private Task ClickAsync(string value) => Page.Locator($"#rejecting igc-radio[value='{value}']").ClickAsync();

        /// <summary>Waits for the radio with <paramref name="value"/> to be the only one checked.</summary>
        private Task ExpectCheckedAsync(string value)
            => Page.WaitForFunctionAsync(
                "expected => [...document.querySelectorAll('#rejecting igc-radio')].filter(r => r.checked).map(r => r.value).join() === expected",
                value);
    }
}
