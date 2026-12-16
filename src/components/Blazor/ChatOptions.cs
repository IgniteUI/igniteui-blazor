namespace IgniteUI.Blazor.Controls
{
    /// <summary>
    /// Configuration options for customizing the behavior and appearance of <see cref="IgbChat"/>.
    /// </summary>
    public partial class IgbChatOptions : BaseJsonSerializable
    {
        /// <inheritdoc />
        internal override string RendererType { get { return "WebChatOptions"; } }

        private string? _currentUserId = "user";

        /// <summary>
        /// The ID of the current user. Used to differentiate between incoming and outgoing messages.
        /// Default is <c>user</c>.
        /// </summary>
        public string? CurrentUserId
        {
            get { return this._currentUserId; }
            set
            {
                if (this._currentUserId != value || !IsPropDirty("CurrentUserId"))
                {
                    MarkPropDirty("CurrentUserId");
                }
                this._currentUserId = value;

            }
        }
        private bool _disableAutoScroll = false;

        /// <summary>
        /// If <see langword="true"/>, prevents the chat from automatically scrolling to the latest message.
        /// </summary>
        public bool DisableAutoScroll
        {
            get { return this._disableAutoScroll; }
            set
            {
                if (this._disableAutoScroll != value || !IsPropDirty("DisableAutoScroll"))
                {
                    MarkPropDirty("DisableAutoScroll");
                }
                this._disableAutoScroll = value;

            }
        }
        private bool _disableInputAttachments = false;

        /// <summary>
        /// If <see langword="true"/>, disables the ability to upload and send attachments.
        /// Defaults to <see langword="false"/>.
        /// </summary>
        public bool DisableInputAttachments
        {
            get { return this._disableInputAttachments; }
            set
            {
                if (this._disableInputAttachments != value || !IsPropDirty("DisableInputAttachments"))
                {
                    MarkPropDirty("DisableInputAttachments");
                }
                this._disableInputAttachments = value;

            }
        }
        private string? _acceptedFiles;

        /// <summary>
        /// The file types the user can attach, as a comma-separated list of MIME types, wildcards and extensions,
        /// like the <c>accept</c> attribute of a file input (for example <c>image/*,.pdf</c>). Other files are left
        /// out when picked or dropped. The chat checks the type and name the browser reports, so a .NET handler must
        /// still validate the contents it reads.
        /// </summary>
        public string? AcceptedFiles
        {
            get { return this._acceptedFiles; }
            set
            {
                if (this._acceptedFiles != value || !IsPropDirty("AcceptedFiles"))
                {
                    MarkPropDirty("AcceptedFiles");
                }
                this._acceptedFiles = value;

            }
        }
        private bool _isTyping = false;

        /// <summary>
        /// Indicates whether the other user is currently typing a message.
        /// </summary>
        public bool IsTyping
        {
            get { return this._isTyping; }
            set
            {
                if (this._isTyping != value || !IsPropDirty("IsTyping"))
                {
                    MarkPropDirty("IsTyping");
                }
                this._isTyping = value;

            }
        }
        private string? _headerText;

        /// <summary>
        /// Optional header text to display at the top of the chat component.
        /// </summary>
        public string? HeaderText
        {
            get { return this._headerText; }
            set
            {
                if (this._headerText != value || !IsPropDirty("HeaderText"))
                {
                    MarkPropDirty("HeaderText");
                }
                this._headerText = value;

            }
        }
        private string? _inputPlaceholder;

        /// <summary>
        /// Optional placeholder text for the chat input area.
        /// Provides a hint to the user about what they can type (e.g. "Type a message...").
        /// </summary>
        public string? InputPlaceholder
        {
            get { return this._inputPlaceholder; }
            set
            {
                if (this._inputPlaceholder != value || !IsPropDirty("InputPlaceholder"))
                {
                    MarkPropDirty("InputPlaceholder");
                }
                this._inputPlaceholder = value;

            }
        }
        private string[] _suggestions = Array.Empty<string>();

        /// <summary>
        /// Suggested text snippets or quick replies that can be shown as user-selectable options.
        /// </summary>
        public string[] Suggestions
        {
            get { return this._suggestions; }
            set
            {
                if (this._suggestions != value || !IsPropDirty("Suggestions"))
                {
                    MarkPropDirty("Suggestions");
                }
                this._suggestions = value;

            }
        }
        private ChatSuggestionsPosition _suggestionsPosition = ChatSuggestionsPosition.BelowMessages;

        /// <summary>
        /// Controls the position of the chat suggestions within the component layout.
        /// <list type="bullet">
        ///   <item><description><see cref="ChatSuggestionsPosition.BelowInput"/>: Renders suggestions
        ///   below the chat input area.</description></item>
        ///   <item><description><see cref="ChatSuggestionsPosition.BelowMessages"/>: Renders suggestions
        ///   below the chat messages area.</description></item>
        /// </list>
        /// Defaults to <see cref="ChatSuggestionsPosition.BelowMessages"/>.
        /// </summary>
        public ChatSuggestionsPosition SuggestionsPosition
        {
            get { return this._suggestionsPosition; }
            set
            {
                if (this._suggestionsPosition != value || !IsPropDirty("SuggestionsPosition"))
                {
                    MarkPropDirty("SuggestionsPosition");
                }
                this._suggestionsPosition = value;

            }
        }
        private double _stopTypingDelay = 3000;

        /// <summary>
        /// Time in milliseconds to wait before dispatching a stop typing event.
        /// Default is <c>3000</c>.
        /// </summary>
        public double StopTypingDelay
        {
            get { return this._stopTypingDelay; }
            set
            {
                if (this._stopTypingDelay != value || !IsPropDirty("StopTypingDelay"))
                {
                    MarkPropDirty("StopTypingDelay");
                }
                this._stopTypingDelay = value;

            }
        }
        private bool _adoptRootStyles = false;

        /// <summary>
        /// When <see langword="true"/>, lets content rendered by custom renderers inside the component's
        /// Shadow DOM inherit the styles of the document root.
        /// </summary>
        /// <remarks>
        /// Use this only as a last resort. It breaks Shadow DOM encapsulation and lets global styles leak
        /// into the component, which can produce unpredictable visuals. Prefer the exposed CSS parts and
        /// custom properties, a linked style sheet, or inline styles within the custom renderer template.
        /// </remarks>
        public bool AdoptRootStyles
        {
            get { return this._adoptRootStyles; }
            set
            {
                if (this._adoptRootStyles != value || !IsPropDirty("AdoptRootStyles"))
                {
                    MarkPropDirty("AdoptRootStyles");
                }
                this._adoptRootStyles = value;

            }
        }
        private IgbChatRenderers? _renderers;

        /// <summary>
        /// An object containing a collection of custom renderers for different parts of the chat UI.
        /// </summary>
        public IgbChatRenderers? Renderers
        {
            get { return this._renderers; }
            set
            {
                MarkPropDirty("Renderers");
                if (this._renderers != null)
                {
                    this.DetachChild(this._renderers);
                }
                if (value != null)
                {
                    this.AttachChild(value);
                }
                this._renderers = value;
            }

        }

        internal override void SerializeCore(RendererSerializer ser)
        {
            base.SerializeCore(ser);

            if (IsPropDirty("CurrentUserId"))
            { ser.AddStringProp("currentUserId", this._currentUserId); }
            if (IsPropDirty("DisableAutoScroll"))
            { ser.AddBooleanProp("disableAutoScroll", this._disableAutoScroll); }
            if (IsPropDirty("DisableInputAttachments"))
            { ser.AddBooleanProp("disableInputAttachments", this._disableInputAttachments); }
            if (IsPropDirty("AcceptedFiles"))
            { ser.AddStringProp("acceptedFiles", this._acceptedFiles); }
            if (IsPropDirty("IsTyping"))
            { ser.AddBooleanProp("isTyping", this._isTyping); }
            if (IsPropDirty("HeaderText"))
            { ser.AddStringProp("headerText", this._headerText); }
            if (IsPropDirty("InputPlaceholder"))
            { ser.AddStringProp("inputPlaceholder", this._inputPlaceholder); }
            if (IsPropDirty("Suggestions"))
            { ser.AddArrayProp("suggestions", this._suggestions); }
            if (IsPropDirty("SuggestionsPosition"))
            { ser.AddEnumProp("suggestionsPosition", this._suggestionsPosition); }
            if (IsPropDirty("StopTypingDelay"))
            { ser.AddNumberProp("stopTypingDelay", this._stopTypingDelay); }
            if (IsPropDirty("AdoptRootStyles"))
            { ser.AddBooleanProp("adoptRootStyles", this._adoptRootStyles); }
            if (IsPropDirty("Renderers"))
            { ser.AddSerializableProp("renderers", this._renderers); }

        }

    }
}
