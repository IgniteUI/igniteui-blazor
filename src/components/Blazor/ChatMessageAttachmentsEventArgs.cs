namespace IgniteUI.Blazor.Controls
{
    /// <summary>
    /// Event arguments for the <see cref="IgbChat.AttachmentAdded"/> event, carrying the attachments
    /// that were added.
    /// </summary>
    public partial class IgbChatMessageAttachmentsEventArgs : BaseJsonSerializable
    {
        /// <inheritdoc />
        internal override string RendererType { get { return "WebChatMessageAttachmentsEventArgs"; } }

        private IgbChatMessageAttachment[] _detail = Array.Empty<IgbChatMessageAttachment>();

        /// <summary>
        /// The chat message attachments the event was raised for.
        /// </summary>
        public IgbChatMessageAttachment[] Detail
        {
            get { return this._detail; }
            set
            {
                if (this._detail != value || !IsPropDirty("Detail"))
                {
                    MarkPropDirty("Detail");
                }
                this._detail = value;

            }
        }

        internal override void SerializeCore(RendererSerializer ser)
        {
            base.SerializeCore(ser);

            if (IsPropDirty("Detail"))
            { ser.AddSerializableArrayProp("detail", this._detail); }

        }

        /// <inheritdoc />
        internal override void ToEventJson(IgbComponentBase control, Dictionary<string, object?> args)
        {
            base.ToEventJson(control, args);

            if (IsPropDirty("Detail"))
            { args["detail"] = ObjectArrayToParam(this._detail); }

        }

        /// <inheritdoc />
        internal override void FromEventJson(IgbComponentBase control, Dictionary<string, object?>? args)
        {
            base.FromEventJson(control, args);
            this.SuppressParentNotify = true;

            if (args != null && args.TryGetValue("detail", out var detailObj))
            { this.Detail = ReturnToObjectArray<IgbChatMessageAttachment>(detailObj, "ChatMessageAttachment") ?? Array.Empty<IgbChatMessageAttachment>(); }

            this.SuppressParentNotify = false;
        }

    }
}
