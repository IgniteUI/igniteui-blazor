using Bunit;
using IgniteUI.Blazor.Controls;
using IgniteUI.Blazor.Tests.Interop;
using Microsoft.JSInterop;

namespace IgniteUI.Blazor.Tests;

public class ChatTests : ComponentWithContractTestBase<IgbChat>
{
    protected override ComponentContract<IgbChat> InteropContract { get; } = new ComponentContract<IgbChat>()
        .Method(c => c.ScrollToMessageAsync("message-42"), c => c.ScrollToMessage("message-42"), "scrollToMessage",
            args: ["message-42"], types: ["String"])
        .Getter(c => c.GetCurrentDraftMessageAsync(), c => c.GetCurrentDraftMessage(), "DraftMessage",
            arrange: _ => { },
            returns: FromRender.Of((interop, cut) => InteropReturn.Object("", """{"text": "wip draft", "attachments": {"retType": "Array", "type": "", "value": [{"retType": "object", "type": "", "value": {"id": "a-1", "name": "photo.png"}}]}}""")),
            assert: (cut, result) =>
            {
                Assert.NotNull(result);
                Assert.Equal("wip draft", result.Text);
                Assert.Equal("photo.png", Assert.Single(result.Attachments).Name);
            })
        .Event(c => c.TypingChange,
            argsJson: """{"detail": true}""",
            assert: args => Assert.True(args.Detail))
        .Event(c => c.InputChange,
            argsJson: """{"detail": "draft text"}""",
            assert: args => Assert.Equal("draft text", args.Detail))
        .Event(c => c.InputFocus)
        .Event(c => c.InputBlur)
        .Event(c => c.MessageCreated,
            // Attachments are plain objects with no type name; they decode as ChatMessageAttachment.
            argsJson: """{"detail": {"retType": "object", "type": "", "value": {"id": "m-1", "text": "hello", "sender": "user-1", "attachments": {"retType": "Array", "type": "", "value": [{"retType": "object", "type": "", "value": {"id": "a-1", "name": "photo.png", "file": """ + PhotoEnvelope + """}}]}}}}""",
            assert: args =>
            {
                Assert.Equal("m-1", args.Detail.Id);
                Assert.Equal("hello", args.Detail.Text);
                Assert.Equal("user-1", args.Detail.Sender);
                var attachment = Assert.Single(args.Detail.Attachments);
                Assert.Equal("photo.png", attachment.Name);
                Assert.Equal("chat-1/7", attachment.File?.Ref);
            })
        .Event(c => c.AttachmentClick,
            argsJson: """{"detail": {"retType": "object", "type": "", "value": {"id": "a-1", "name": "photo.png", "url": "https://host/photo.png"}}}""",
            assert: args =>
            {
                Assert.Equal("a-1", args.Detail.Id);
                Assert.Equal("photo.png", args.Detail.Name);
                Assert.Equal("https://host/photo.png", args.Detail.Url);
            })
        // A picked or dropped file reaches .NET as a BrowserFile envelope (file-registry.ts), read through getFile.
        .Event(c => c.AttachmentAdded,
            argsJson: """{"detail": {"retType": "Array", "type": "", "value": [{"retType": "object", "type": "", "value": {"id": "a-1", "name": "photo.png", "url": "blob:https://host/1", "thumbnail": "blob:https://host/1", "file": """ + PhotoEnvelope + """}}]}}""",
            assert: args =>
            {
                var attachment = Assert.Single(args.Detail);
                Assert.Equal("a-1", attachment.Id);
                Assert.Equal("photo.png", attachment.Name);
                Assert.NotNull(attachment.File);
                Assert.Equal("photo.png", attachment.File.Name);
                Assert.Equal(3, attachment.File.Size);
                Assert.Equal("image/png", attachment.File.ContentType);
                Assert.Equal("chat-1/7", attachment.File.Ref);
            })
        .Event(c => c.AttachmentRemoved,
            argsJson: """{"detail": {"retType": "object", "type": "", "value": {"id": "a-1", "name": "photo.png", "file": """ + PhotoEnvelope + """}}}""",
            assert: args =>
            {
                Assert.Equal("a-1", args.Detail.Id);
                Assert.Equal("chat-1/7", args.Detail.File?.Ref);
            })
        .Event(c => c.MessageReact,
            argsJson: """{"detail": {"retType": "object", "type": "", "value": {"message": {"retType": "object", "type": "", "value": {"id": "m-1", "text": "hello"}}, "reaction": "like"}}}""",
            assert: args =>
            {
                // The reaction's message currently decoded by value
                // (it is NOT restored by reference to an instance in Messages on the current stack).
                Assert.Equal("like", args.Detail.Reaction);
                Assert.Equal("m-1", args.Detail.Message.Id);
                Assert.Equal("hello", args.Detail.Message.Text);
            })
        .Prop(c => c.Options,
            new IgbChatOptions
            {
                HeaderText = "Support",
                SuggestionsPosition = ChatSuggestionsPosition.BelowMessages,
                DisableAutoScroll = true,
                Suggestions = ["How do I install?", "Show me theming"],
                AcceptedFiles = "image/*,.pdf",
            },
            wire: new JsonSubset("""{"headerText": "Support", "suggestionsPosition": "below-messages", "disableAutoScroll": true, "suggestions": ["How do I install?", "Show me theming"], "acceptedFiles": "image/*,.pdf"}"""))
        .Prop(c => c.Messages,
            [
                new IgbChatMessage { Id = "m-1", Text = "hello", Sender = "user-1" },
                new IgbChatMessage { Id = "m-2", Text = "hi there", Sender = "agent" },
                // A sent attachment names its client file, which the client restores (chat.ts).
                new IgbChatMessage { Id = "m-3", Sender = "user-1", Attachments = [new IgbChatMessageAttachment { Id = "a-1", File = ClientFile("chat-1", 7) }] },
            ],
            wire: new JsonSubset("""[{"id": "m-1", "text": "hello", "sender": "user-1"}, {"id": "m-2", "text": "hi there", "sender": "agent"}, {"id": "m-3", "attachments": [{"id": "a-1", "fileHandle": "chat-1/7"}]}]"""))
        .Prop(c => c.DraftMessage,
            new IgbChatDraftMessage
            {
                Text = "draft text 2",
                Attachments = [new IgbChatMessageAttachment { Id = "a-2", Url = "https://host/file.pdf", AttachmentType = "application/pdf", Thumbnail = "thumb.png" }],
            },
            wire: new JsonSubset("""{"text": "draft text 2", "attachments": [{"id": "a-2", "url": "https://host/file.pdf", "attachmentType": "application/pdf", "thumbnail": "thumb.png"}]}"""));

    private const string PhotoEnvelope =
        """{"retType": "object", "type": "BrowserFile", "value": {"containerId": "chat-1", "fileId": 7, "name": "photo.png", "size": 3, "contentType": "image/png", "lastModified": 1700000000000}}""";

    private static IgbBrowserFile ClientFile(string containerId, long fileId)
        => new(new InteropModule(new BunitJSInterop().JSRuntime, InteropModule.LitePath), containerId, fileId, "photo.png", 3, "image/png", default);

    [Fact]
    public Task Methods_FollowContract() => VerifyMethodContract();

    [Fact]
    public void Props_FollowContract() => VerifyPropContract();

    [Fact]
    public void Events_FollowContract() => VerifyEventContract();

    [Fact]
    public void Chat_RendersCorrectElement()
    {
        var cut = Render<IgbChat>();
        Assert.True(cut.Find("igc-chat").HasAttribute("data-ig-root"));
    }

    [Fact]
    public void Chat_DefaultOptions_AreInitializedWithAttachmentsEnabled()
    {
        var chat = new IgbChat();

        Assert.NotNull(chat.Options);
        Assert.False(chat.Options.DisableInputAttachments);
    }

    /// <summary>
    /// Only assigned options are sent, so an unassigned one must report the web component's own default.
    /// </summary>
    [Fact]
    public void ChatOptions_DefaultValues_MatchWebComponent()
    {
        var options = new IgbChatOptions();

        Assert.Equal("user", options.CurrentUserId);
        Assert.Equal(ChatSuggestionsPosition.BelowMessages, options.SuggestionsPosition);
        Assert.Equal(3000, options.StopTypingDelay);
    }

    [Fact]
    public void Chat_Options_SetToNull_ReplacedWithDefault()
    {
        var chat = Render<IgbChat>(parameters => parameters.Add(x => x.Options, null));

        Assert.NotNull(chat.Instance.Options);
        Assert.False(chat.Instance.Options.DisableInputAttachments);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Chat_Options_Assigned_KeepDisableInputAttachments(bool disabled)
    {
        var options = new IgbChatOptions { DisableInputAttachments = disabled };
        var chat = Render<IgbChat>(parameters => parameters.Add(x => x.Options, options));

        Assert.Same(options, chat.Instance.Options);
        Assert.Equal(disabled, options.DisableInputAttachments);
    }
}
