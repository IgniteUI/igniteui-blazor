namespace IgniteUI.Blazor.Controls
{
    /// <summary>
    /// Represents an attachment associated with a chat message.
    /// </summary>
    public partial class IgbChatMessageAttachment : BaseJsonSerializable
    {
        /// <inheritdoc />
        internal override string RendererType { get { return "WebChatMessageAttachment"; } }

        /// <summary>The display name of the attachment, for example its file name.</summary>
        public string Name
        {
            get { return RendererName; }
            set { RendererName = value; }
        }

        private string _id = string.Empty;

        /// <summary>
        /// A unique identifier for the attachment.
        /// </summary>
        public string Id
        {
            get { return this._id; }
            set
            {
                if (this._id != value || !IsPropDirty("Id"))
                {
                    MarkPropDirty("Id");
                }
                this._id = value;

            }
        }
        private string? _url;

        /// <summary>
        /// The URL from which the attachment can be downloaded or viewed.
        /// Typically used for attachments stored on a server or CDN.
        /// </summary>
        public string? Url
        {
            get { return this._url; }
            set
            {
                if (this._url != value || !IsPropDirty("Url"))
                {
                    MarkPropDirty("Url");
                }
                this._url = value;

            }
        }
        private string? _attachmentType;

        /// <summary>
        /// The MIME type or a custom type identifier for the attachment (e.g. "image/png", "pdf", "audio").
        /// </summary>
        [WCWidgetMemberName("Type")]
        public string? AttachmentType
        {
            get { return this._attachmentType; }
            set
            {
                if (this._attachmentType != value || !IsPropDirty("AttachmentType"))
                {
                    MarkPropDirty("AttachmentType");
                }
                this._attachmentType = value;

            }
        }
        private string? _thumbnail;

        /// <summary>
        /// Optional URL to a thumbnail preview of the attachment (e.g. for images or videos).
        /// </summary>
        public string? Thumbnail
        {
            get { return this._thumbnail; }
            set
            {
                if (this._thumbnail != value || !IsPropDirty("Thumbnail"))
                {
                    MarkPropDirty("Thumbnail");
                }
                this._thumbnail = value;

            }
        }
        private IgbBrowserFile? _file;

        /// <summary>
        /// The file of an attachment the user added by picking or dropping a file; <see langword="null"/> for other attachments.
        /// </summary>
        /// <remarks>
        /// <para>
        /// The file stays in the browser until it is read with <see cref="IgbBrowserFile.OpenReadStream"/>, and the chat keeps it
        /// until the chat is disposed. The <see cref="Url"/> of such an attachment is an object URL (<c>blob:</c>) that only this
        /// browser tab can open: to keep the file, store it and set <see cref="Url"/> to where it is stored.
        /// </para>
        /// <para>
        /// Keep the file on the attachment when the message is added to <see cref="IgbChat.Messages"/>: the chat then shows the
        /// attachment as it did in the input, for example an image as an image.
        /// </para>
        /// </remarks>
        public IgbBrowserFile? File
        {
            get { return this._file; }
            set
            {
                if (this._file != value || !IsPropDirty("File"))
                {
                    MarkPropDirty("File");
                }
                this._file = value;

            }
        }

        internal override void SerializeCore(RendererSerializer ser)
        {
            base.SerializeCore(ser);

            if (IsPropDirty("Id"))
            { ser.AddStringProp("id", this._id); }
            if (IsPropDirty("Url"))
            { ser.AddStringProp("url", this._url); }
            if (IsPropDirty("AttachmentType"))
            { ser.AddStringProp("attachmentType", this._attachmentType); }
            if (IsPropDirty("Thumbnail"))
            { ser.AddStringProp("thumbnail", this._thumbnail); }
            // The client restores the file it holds under this reference (chat.ts). Not "fileRef": the renderer maps a
            // name ending in Ref to the name without it, which would set the web component's own "file".
            if (IsPropDirty("File"))
            { ser.AddStringProp("fileHandle", this._file?.Ref); }

        }

        /// <inheritdoc />
        internal override void ToEventJson(IgbComponentBase control, Dictionary<string, object?> args)
        {
            base.ToEventJson(control, args);

            if (IsPropDirty("Id"))
            { args["id"] = this._id; }
            if (IsPropDirty("Name"))
            { args["name"] = this._name; }
            if (IsPropDirty("Url"))
            { args["url"] = this._url; }
            if (IsPropDirty("AttachmentType"))
            { args["attachmentType"] = this._attachmentType; }
            if (IsPropDirty("Thumbnail"))
            { args["thumbnail"] = this._thumbnail; }

        }

        /// <inheritdoc />
        internal override void FromEventJson(IgbComponentBase control, Dictionary<string, object?>? args)
        {
            base.FromEventJson(control, args);
            this.SuppressParentNotify = true;

            if (args != null && args.TryGetValue("id", out var idObj))
            { this.Id = ReturnToString(idObj) ?? ""; }
            if (args != null && args.TryGetValue("name", out var nameObj))
            { this.RendererName = ReturnToString(nameObj) ?? ""; }
            if (args != null && args.TryGetValue("url", out var urlObj))
            { this.Url = ReturnToString(urlObj); }
            if (args != null && args.TryGetValue("attachmentType", out var attachmentTypeObj))
            { this.AttachmentType = ReturnToString(attachmentTypeObj); }
            if (args != null && args.TryGetValue("thumbnail", out var thumbnailObj))
            { this.Thumbnail = ReturnToString(thumbnailObj); }
            if (args != null && args.TryGetValue("file", out var fileObj))
            { this.File = ConvertReturnValue(fileObj) as IgbBrowserFile; }

            this.SuppressParentNotify = false;
        }

    }
}
