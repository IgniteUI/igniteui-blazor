using IgniteUI.Blazor.Lite.IntegrationTests.Infrastructure;
using Microsoft.Playwright;

namespace IgniteUI.Blazor.Lite.IntegrationTests
{
    /// <summary>
    /// The Button Group's <c>Value</c> binding against the real web component, whose
    /// selection arrives as separate select and deselect events, on both render modes: Server
    /// (<c>/button-group-binding</c>) and WebAssembly (<c>/button-group-binding-wasm</c>). Each
    /// group on the page lists every selection its binding reported.
    /// </summary>
    [Parallelizable(ParallelScope.Self)]
    [TestFixture("button-group-binding")]
    [TestFixture("button-group-binding-wasm")]
    public class ButtonGroupBindingTest(string page) : BlazorPageTest<Program>
    {
        /// <summary>The web component deselects the old button first; the binding reports the new one only.</summary>
        [Test]
        public async Task Single_Switch_ReportsTheNewButtonOnly()
        {
            await OpenAsync();

            await ClickAsync("single", "Large");

            await Expect(Reported("single")).ToHaveTextAsync("Large");
            await ExpectSelectedAsync("single", "Large");
        }

        [Test]
        public async Task Single_ToggleOff_ReportsAnEmptySelection()
        {
            await OpenAsync();

            await ClickAsync("single", "Medium");

            await Expect(Reported("single")).ToHaveTextAsync("none");
            await ExpectSelectedAsync("single");
        }

        /// <summary>The arrow keys move the selection through the same two events as a click.</summary>
        [Test]
        public async Task Single_ArrowKey_ReportsTheNewButtonOnly()
        {
            await OpenAsync();

            await Button("single", "Medium").FocusAsync();
            await Page.Keyboard.PressAsync("ArrowRight");

            await Expect(Reported("single")).ToHaveTextAsync("Large");
            await ExpectSelectedAsync("single", "Large");
        }

        [Test]
        public async Task SingleRequired_ReportsEachSwitchOnce()
        {
            await OpenAsync();

            await ClickAsync("required", "right");
            await Expect(Reported("required")).ToHaveTextAsync("right");

            // The selected button cannot be toggled off, so clicking it again reports nothing.
            await ClickAsync("required", "right");
            await ClickAsync("required", "left");

            await Expect(Reported("required")).ToHaveTextAsync("right > left");
            await ExpectSelectedAsync("required", "left");
        }

        [Test]
        public async Task Multiple_ReportsEverySelectionChange()
        {
            await OpenAsync();

            await ClickAsync("multiple", "3");
            await Expect(Reported("multiple")).ToHaveTextAsync("2+3");
            await ClickAsync("multiple", "2");
            await Expect(Reported("multiple")).ToHaveTextAsync("2+3 > 3");
            await ClickAsync("multiple", "3");

            await Expect(Reported("multiple")).ToHaveTextAsync("2+3 > 3 > none");
            await ExpectSelectedAsync("multiple");
        }

        /// <summary>A selection the parent does not adopt is taken back in the web component.</summary>
        [Test]
        public async Task RejectedSelection_IsRevertedInTheGroup()
        {
            await OpenAsync();

            await ClickAsync("rejecting", "b");
            await ExpectSelectedAsync("rejecting", "a");

            await ClickAsync("rejecting", "c");
            await ExpectSelectedAsync("rejecting", "c");
            await Expect(Reported("rejecting")).ToHaveTextAsync("c");
        }

        private async Task OpenAsync()
        {
            await Page.GotoAsync($"http://localhost:5249/{page}");
            // The bound values are applied once the client renderer has upgraded the groups.
            await ExpectSelectedAsync("single", "Medium");
            await ExpectSelectedAsync("required", "center");
            await ExpectSelectedAsync("multiple", "2");
        }

        private ILocator Button(string group, string value)
            => Page.Locator($"#{group} igc-toggle-button[value='{value}']");

        private Task ClickAsync(string group, string value) => Button(group, value).ClickAsync();

        private ILocator Reported(string group) => Page.Locator($"#{group} output");

        /// <summary>Waits for the group's web component to have exactly <paramref name="values"/> selected.</summary>
        private Task ExpectSelectedAsync(string group, params string[] values)
            => Page.WaitForFunctionAsync(
                "([group, expected]) => document.querySelector(`#${group} igc-button-group`)?.selectedItems?.join() === expected",
                new[] { group, string.Join(",", values) });
    }
}
