namespace IgniteUI.Blazor.Controls
{
    public partial class IgbChat
    {
        private protected override bool NeedsDynamicContent
        {
            get
            {
                return true;
            }
        }

        /// <summary>
        /// Returns the message currently being composed but not yet sent, including its text and attachments.
        /// </summary>
        public IgbChatDraftMessage? GetCurrentDraftMessage()
        {
            var iv = InvokeMethodSync("p:DraftMessage", new object?[] { }, new string[] { });
            return ReturnToObject<IgbChatDraftMessage>(iv, "ChatDraftMessage");
        }

        /// <summary>
        /// Returns the message currently being composed but not yet sent, including its text and attachments.
        /// </summary>
        public async Task<IgbChatDraftMessage?> GetCurrentDraftMessageAsync()
        {
            var iv = await InvokeMethod("p:DraftMessage", new object?[] { }, new string[] { });
            return ReturnToObject<IgbChatDraftMessage>(iv, "ChatDraftMessage");
        }
    }
}
