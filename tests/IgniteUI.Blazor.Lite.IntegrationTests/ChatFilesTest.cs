using IgniteUI.Blazor.Lite.IntegrationTests.Infrastructure;
using Microsoft.Playwright;

namespace IgniteUI.Blazor.Lite.IntegrationTests
{
    /// <summary>
    /// Files attached in a chat, read in .NET from the events that carry them, on both render modes:
    /// Server (<c>/chat-files</c>, streamed over the circuit) and WebAssembly (<c>/chat-files-wasm</c>).
    /// </summary>
    [Parallelizable(ParallelScope.Self)]
    [TestFixture("chat-files")]
    [TestFixture("chat-files-wasm")]
    public class ChatFilesTest(string page) : BlazorPageTest<Program>
    {
        // A 1x1 PNG.
        private static readonly byte[] Pixel = Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==");

        private ILocator Chat => Page.Locator("#files-chat");

        private ILocator Log => Page.Locator("#log li");

        private ILocator InputAttachments => Chat.Locator("[part='attachment-wrapper']");

        private ILocator SendButton => Chat.Locator("[part~='send-button']");

        [Test]
        public async Task SentMessage_ClearsTheInput()
        {
            await OpenAsync();
            var input = Chat.Locator("textarea");

            await input.FillAsync("hello");
            await input.PressAsync("Enter");

            await Expect(Log).ToContainTextAsync(["sent: hello"]);
            await Expect(input).ToHaveValueAsync("");
        }

        /// <summary>
        /// As in the web component, a message that a listener cancels is not sent, and the input keeps it.
        /// </summary>
        [Test]
        public async Task MessageRejectedByScript_StaysInTheInput()
        {
            await OpenAsync();
            await Page.EvaluateAsync("""
                async () => {
                    const { registerScript } = await import('./_content/IgniteUI.Blazor/api.js');
                    registerScript('RejectChatMessages', (...args) => {
                        const event = args.find((a) => a instanceof CustomEvent);
                        window.chatMessagesSeen = (window.chatMessagesSeen ?? 0) + 1;
                        if (event.detail.text.startsWith('reject')) {
                            event.preventDefault();
                        }
                    });
                }
                """);
            var input = Page.Locator("#rejecting-chat textarea");

            await input.FillAsync("reject this");
            await input.PressAsync("Enter");
            await Page.WaitForFunctionAsync("() => window.chatMessagesSeen === 1");

            await Expect(input).ToHaveValueAsync("reject this");

            await input.FillAsync("keep this");
            await input.PressAsync("Enter");
            await Page.WaitForFunctionAsync("() => window.chatMessagesSeen === 2");

            await Expect(input).ToHaveValueAsync("");
        }

        [Test]
        public async Task AttachedFile_IsReadInDotNet()
        {
            await OpenAsync();

            await AttachAsync(new FilePayload { Name = "hello.txt", MimeType = "text/plain", Buffer = "hello"u8.ToArray() });
            await Expect(Log).ToContainTextAsync(["added: hello.txt (5 bytes, text/plain)"]);
            await SendButton.ClickAsync();

            await Expect(Log).ToContainTextAsync(["added: hello.txt (5 bytes, text/plain)", "sent:", "read: hello.txt = hello"]);
            await Expect(InputAttachments).ToHaveCountAsync(0);
        }

        /// <summary>
        /// The message comes back from .NET with the attachment's file (fileRef), which the chat needs to show an
        /// image as an image: the picked file reports no type of its own.
        /// </summary>
        [Test]
        public async Task SentImage_ShowsAsImage()
        {
            await OpenAsync();

            await AttachAsync(new FilePayload { Name = "pixel.png", MimeType = "image/png", Buffer = Pixel });
            await SendButton.ClickAsync();

            await Expect(Log).ToContainTextAsync(["added: pixel.png", "sent:", $"read: pixel.png = {Pixel.Length} bytes"]);
            var image = Chat.Locator("[part='image-attachment-icon']");
            await Expect(image).ToHaveCountAsync(1);
            await Expect(image).ToHaveJSPropertyAsync("naturalWidth", 1);
        }

        /// <summary>
        /// A chat's first messages reach it before its options, which hook up the file restoring; their files are
        /// restored too, so a new chat shows a forwarded image as an image.
        /// </summary>
        [Test]
        public async Task ForwardedImage_ShowsAsImageInANewChat()
        {
            await OpenAsync();
            await AttachAsync(new FilePayload { Name = "pixel.png", MimeType = "image/png", Buffer = Pixel });
            await SendButton.ClickAsync();
            await Expect(Log).ToContainTextAsync([$"read: pixel.png = {Pixel.Length} bytes"]);

            await Page.Locator("#forward").ClickAsync();

            var image = Page.Locator("#forward-chat [part='image-attachment-icon']");
            await Expect(image).ToHaveCountAsync(1);
            await Expect(image).ToHaveJSPropertyAsync("naturalWidth", 1);
        }

        /// <summary>
        /// A file the app changes on an attachment already in <c>Messages</c> reaches the chat: the client's
        /// attachment follows its <c>File</c>, replaced or cleared.
        /// </summary>
        [Test]
        public async Task AttachmentFileChangedInDotNet_FollowsInTheChat()
        {
            await OpenAsync();
            await AttachAsync(new FilePayload { Name = "hello.txt", MimeType = "text/plain", Buffer = "hello"u8.ToArray() });
            await SendButton.ClickAsync();
            await Expect(Log).ToContainTextAsync(["read: hello.txt = hello"]);
            await AttachAsync(new FilePayload { Name = "pixel.png", MimeType = "image/png", Buffer = Pixel });
            await SendButton.ClickAsync();
            await Expect(Log).ToContainTextAsync(["read: hello.txt = hello", $"read: pixel.png = {Pixel.Length} bytes"]);
            const string FirstFile = "() => document.querySelector('#files-chat').messages[1].attachments[0].file?.name ?? 'none'";

            await Page.Locator("#move-file").ClickAsync();
            await Page.WaitForFunctionAsync($"() => ({FirstFile})() === 'pixel.png'");

            await Page.Locator("#forget-files").ClickAsync();
            await Page.WaitForFunctionAsync($"() => ({FirstFile})() === 'none'");
        }

        [Test]
        public async Task RemovedAttachment_RaisesRemoved()
        {
            await OpenAsync();

            await AttachAsync(new FilePayload { Name = "hello.txt", MimeType = "text/plain", Buffer = "hello"u8.ToArray() });
            await InputAttachments.Locator("[part='remove'] igc-icon").ClickAsync();

            await Expect(Log).ToContainTextAsync(["added: hello.txt", "removed: hello.txt"]);
            await Expect(InputAttachments).ToHaveCountAsync(0);
        }

        // The welcome message shows once the chat has its first render, with its event handlers.
        private async Task OpenAsync()
        {
            await Page.GotoAsync($"http://localhost:5249/{page}");
            await Expect(Chat.Locator("igc-chat-message")).ToHaveCountAsync(1);
        }

        // Picks the file through the chat's own file input, as the attach button does.
        private Task AttachAsync(FilePayload file) => Chat.Locator("input[type='file']").SetInputFilesAsync(file);
    }
}
