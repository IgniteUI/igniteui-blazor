namespace IgniteUI.Blazor.Controls
{
    internal class MarshalByValueFactory
    {
        internal static bool MustMarshalByValue(string? typeName)
        {
            switch (typeName)
            {
                //@@MustMarshalByValue
                case "CalendarFormatOptions":
                    return true;
                case "WebFocusOptions":
                    return true;
                case "NumberFormatOptions":
                    return true;
                case "QrCodeExportOptions":
                case "WebQrCodeExportOptions":
                    return true;
                case "RegisterIconOptions":
                case "WebRegisterIconOptions":
                    return true;
                case "ScrollIntoViewOptions":
                case "WebScrollIntoViewOptions":
                    return true;
                case "ActiveStepChangedEventArgs":
                case "WebActiveStepChangedEventArgs":
                    return true;
                case "ActiveStepChangedEventArgsDetail":
                case "WebActiveStepChangedEventArgsDetail":
                    return true;
                case "ActiveStepChangingEventArgs":
                case "WebActiveStepChangingEventArgs":
                    return true;
                case "ActiveStepChangingEventArgsDetail":
                case "WebActiveStepChangingEventArgsDetail":
                    return true;
                case "ChatDraftMessage":
                case "WebChatDraftMessage":
                    return true;
                case "ChatMessage":
                case "WebChatMessage":
                    return true;
                case "ChatMessageAttachment":
                case "WebChatMessageAttachment":
                    return true;
                case "ChatMessageAttachmentEventArgs":
                case "WebChatMessageAttachmentEventArgs":
                    return true;
                case "ChatMessageAttachmentsEventArgs":
                case "WebChatMessageAttachmentsEventArgs":
                    return true;
                case "ChatMessageEventArgs":
                case "WebChatMessageEventArgs":
                    return true;
                case "ChatMessageReaction":
                case "WebChatMessageReaction":
                    return true;
                case "ChatMessageReactionEventArgs":
                case "WebChatMessageReactionEventArgs":
                    return true;
                case "CheckboxChangeEventArgs":
                case "WebCheckboxChangeEventArgs":
                    return true;
                case "CheckboxChangeEventArgsDetail":
                case "WebCheckboxChangeEventArgsDetail":
                    return true;
                case "ComboChangeEventArgs":
                case "WebComboChangeEventArgs":
                    return true;
                case "ComboChangeEventArgsDetail":
                case "WebComboChangeEventArgsDetail":
                    return true;
                case "ComboClosingEventArgs":
                case "WebComboClosingEventArgs":
                    return true;
                case "ComboClosingEventArgsDetail":
                case "WebComboClosingEventArgsDetail":
                    return true;
                case "ComboSearchInputEventArgs":
                case "WebComboSearchInputEventArgs":
                    return true;
                case "ComboSearchInputEventArgsDetail":
                case "WebComboSearchInputEventArgsDetail":
                    return true;
                case "ComponentBoolValueChangedEventArgs":
                case "WebComponentBoolValueChangedEventArgs":
                    return true;
                case "ComponentDateValueChangedEventArgs":
                case "WebComponentDateValueChangedEventArgs":
                    return true;
                case "ComponentValueChangedEventArgs":
                case "WebComponentValueChangedEventArgs":
                    return true;
                case "DateRangeValueDetail":
                case "WebDateRangeValueDetail":
                    return true;
                case "DateRangeValueEventArgs":
                case "WebDateRangeValueEventArgs":
                    return true;
                case "DateRangeValue":
                case "WebDateRangeValue":
                    return true;
                case "DropdownItemComponentEventArgs":
                case "WebDropdownItemComponentEventArgs":
                    return true;
                case "ExpansionPanelComponentEventArgs":
                case "WebExpansionPanelComponentEventArgs":
                    return true;
                case "HighlightNavigation":
                case "WebHighlightNavigation":
                    return true;
                case "IconMeta":
                case "WebIconMeta":
                    return true;
                case "NumberEventArgs":
                case "WebNumberEventArgs":
                    return true;
                case "RadioChangeEventArgs":
                case "WebRadioChangeEventArgs":
                    return true;
                case "RadioChangeEventArgsDetail":
                case "WebRadioChangeEventArgsDetail":
                    return true;
                case "RangeSliderValue":
                case "WebRangeSliderValue":
                    return true;
                case "SelectItemComponentEventArgs":
                case "WebSelectItemComponentEventArgs":
                    return true;
                case "SplitterLayoutChangedEventArgs":
                case "WebSplitterLayoutChangedEventArgs":
                    return true;
                case "SplitterLayoutChangedEventArgsDetail":
                case "WebSplitterLayoutChangedEventArgsDetail":
                    return true;
                case "SplitterResizeEventArgs":
                case "WebSplitterResizeEventArgs":
                    return true;
                case "SplitterResizeEventArgsDetail":
                case "WebSplitterResizeEventArgsDetail":
                    return true;
                case "TabComponentEventArgs":
                case "WebTabComponentEventArgs":
                    return true;
                case "TileChangeStateEventArgs":
                case "WebTileChangeStateEventArgs":
                    return true;
                case "TileChangeStateEventArgsDetail":
                case "WebTileChangeStateEventArgsDetail":
                    return true;
                case "TileComponentEventArgs":
                case "WebTileComponentEventArgs":
                    return true;
                case "TreeItemComponentEventArgs":
                case "WebTreeItemComponentEventArgs":
                    return true;
                case "TreeSelectionEventArgs":
                case "WebTreeSelectionEventArgs":
                    return true;
                case "TreeSelectionEventArgsDetail":
                case "WebTreeSelectionEventArgsDetail":
                    return true;
                case "VirtualScrollDataRequestEventArgs":
                case "WebVirtualScrollDataRequestEventArgs":
                    return true;
                case "VirtualScrollDataRequestEventArgsDetail":
                case "WebVirtualScrollDataRequestEventArgsDetail":
                    return true;
                case "VirtualScrollStateChangeEventArgs":
                case "WebVirtualScrollStateChangeEventArgs":
                    return true;
                case "VirtualScrollStateChangeEventArgsDetail":
                case "WebVirtualScrollStateChangeEventArgsDetail":
                    return true;

                    //@@MustMarshalByValueEnd
            }
            return false;
        }

        internal static object? CreateInstance<TValue>(string typeName)
        {
            return CreateInstance<TValue, object>(typeName);
        }

        internal static object? CreateInstance<TValue, TItem>(string typeName)
        {
            switch (typeName)
            {
                //@@MarshalByValue
                case "CalendarFormatOptions":
                    return new IgbCalendarFormatOptions();
                case "WebFocusOptions":
                    return new IgbFocusOptions();
                case "NumberFormatOptions":
                    return new IgbNumberFormatOptions();
                case "QrCodeExportOptions":
                case "WebQrCodeExportOptions":
                    return new IgbQrCodeExportOptions();
                case "RegisterIconOptions":
                case "WebRegisterIconOptions":
                    return new IgbRegisterIconOptions();
                case "ScrollIntoViewOptions":
                case "WebScrollIntoViewOptions":
                    return new IgbScrollIntoViewOptions();
                case "ActiveStepChangedEventArgs":
                case "WebActiveStepChangedEventArgs":
                    return new IgbActiveStepChangedEventArgs();
                case "ActiveStepChangedEventArgsDetail":
                case "WebActiveStepChangedEventArgsDetail":
                    return new IgbActiveStepChangedEventArgsDetail();
                case "ActiveStepChangingEventArgs":
                case "WebActiveStepChangingEventArgs":
                    return new IgbActiveStepChangingEventArgs();
                case "ActiveStepChangingEventArgsDetail":
                case "WebActiveStepChangingEventArgsDetail":
                    return new IgbActiveStepChangingEventArgsDetail();
                case "ChatDraftMessage":
                case "WebChatDraftMessage":
                    return new IgbChatDraftMessage();
                case "ChatMessage":
                case "WebChatMessage":
                    return new IgbChatMessage();
                case "ChatMessageAttachment":
                case "WebChatMessageAttachment":
                    return new IgbChatMessageAttachment();
                case "ChatMessageAttachmentEventArgs":
                case "WebChatMessageAttachmentEventArgs":
                    return new IgbChatMessageAttachmentEventArgs();
                case "ChatMessageAttachmentsEventArgs":
                case "WebChatMessageAttachmentsEventArgs":
                    return new IgbChatMessageAttachmentsEventArgs();
                case "ChatMessageEventArgs":
                case "WebChatMessageEventArgs":
                    return new IgbChatMessageEventArgs();
                case "ChatMessageReaction":
                case "WebChatMessageReaction":
                    return new IgbChatMessageReaction();
                case "ChatMessageReactionEventArgs":
                case "WebChatMessageReactionEventArgs":
                    return new IgbChatMessageReactionEventArgs();
                case "CheckboxChangeEventArgs":
                case "WebCheckboxChangeEventArgs":
                    return new IgbCheckboxChangeEventArgs();
                case "CheckboxChangeEventArgsDetail":
                case "WebCheckboxChangeEventArgsDetail":
                    return new IgbCheckboxChangeEventArgsDetail();
                case "ComboChangeEventArgs":
                case "WebComboChangeEventArgs":
                    return new IgbComboChangeEventArgs<TValue, TItem>();
                case "ComboChangeEventArgsDetail":
                case "WebComboChangeEventArgsDetail":
                    return new IgbComboChangeEventArgsDetail<TValue, TItem>();
                case "ComboClosingEventArgs":
                case "WebComboClosingEventArgs":
                    return new IgbComboClosingEventArgs();
                case "ComboClosingEventArgsDetail":
                case "WebComboClosingEventArgsDetail":
                    return new IgbComboClosingEventArgsDetail();
                case "ComboSearchInputEventArgs":
                case "WebComboSearchInputEventArgs":
                    return new IgbComboSearchInputEventArgs();
                case "ComboSearchInputEventArgsDetail":
                case "WebComboSearchInputEventArgsDetail":
                    return new IgbComboSearchInputEventArgsDetail();
                case "ComponentBoolValueChangedEventArgs":
                case "WebComponentBoolValueChangedEventArgs":
                    return new IgbComponentBoolValueChangedEventArgs();
                case "ComponentDateValueChangedEventArgs":
                case "WebComponentDateValueChangedEventArgs":
                    return new IgbComponentDateValueChangedEventArgs<TValue>();
                case "ComponentValueChangedEventArgs":
                case "WebComponentValueChangedEventArgs":
                    return new IgbComponentValueChangedEventArgs();
                case "DateRangeValueDetail":
                case "WebDateRangeValueDetail":
                    return new IgbDateRangeValueDetail<TValue>();
                case "DateRangeValueEventArgs":
                case "WebDateRangeValueEventArgs":
                    return new IgbDateRangeValueEventArgs<TValue>();
                case "DateRangeValue":
                case "WebDateRangeValue":
                    return new IgbDateRangeValue<TValue>();
                case "DropdownItemComponentEventArgs":
                case "WebDropdownItemComponentEventArgs":
                    return new IgbDropdownItemComponentEventArgs();
                case "ExpansionPanelComponentEventArgs":
                case "WebExpansionPanelComponentEventArgs":
                    return new IgbExpansionPanelComponentEventArgs();
                case "HighlightNavigation":
                case "WebHighlightNavigation":
                    return new IgbHighlightNavigation();
                case "IconMeta":
                case "WebIconMeta":
                    return new IgbIconMeta();
                case "NumberEventArgs":
                case "WebNumberEventArgs":
                    return new IgbNumberEventArgs();
                case "RadioChangeEventArgs":
                case "WebRadioChangeEventArgs":
                    return new IgbRadioChangeEventArgs<TValue>();
                case "RadioChangeEventArgsDetail":
                case "WebRadioChangeEventArgsDetail":
                    return new IgbRadioChangeEventArgsDetail<TValue>();
                case "RangeSliderValue":
                case "WebRangeSliderValue":
#pragma warning disable CS0618 // Read as the base; IgbRangeSliderValueEventArgs<TValue> converts it.
                    return new IgbRangeSliderValue();
#pragma warning restore CS0618
                case "SelectItemComponentEventArgs":
                case "WebSelectItemComponentEventArgs":
                    return new IgbSelectItemComponentEventArgs<TValue>();
                case "SplitterLayoutChangedEventArgs":
                case "WebSplitterLayoutChangedEventArgs":
                    return new IgbSplitterLayoutChangedEventArgs();
                case "SplitterLayoutChangedEventArgsDetail":
                case "WebSplitterLayoutChangedEventArgsDetail":
                    return new IgbSplitterLayoutChangedEventArgsDetail();
                case "SplitterResizeEventArgs":
                case "WebSplitterResizeEventArgs":
                    return new IgbSplitterResizeEventArgs();
                case "SplitterResizeEventArgsDetail":
                case "WebSplitterResizeEventArgsDetail":
                    return new IgbSplitterResizeEventArgsDetail();
                case "TabComponentEventArgs":
                case "WebTabComponentEventArgs":
                    return new IgbTabComponentEventArgs();
                case "TileChangeStateEventArgs":
                case "WebTileChangeStateEventArgs":
                    return new IgbTileChangeStateEventArgs();
                case "TileChangeStateEventArgsDetail":
                case "WebTileChangeStateEventArgsDetail":
                    return new IgbTileChangeStateEventArgsDetail();
                case "TileComponentEventArgs":
                case "WebTileComponentEventArgs":
                    return new IgbTileComponentEventArgs();
                case "TreeItemComponentEventArgs":
                case "WebTreeItemComponentEventArgs":
                    return new IgbTreeItemComponentEventArgs();
                case "TreeSelectionEventArgs":
                case "WebTreeSelectionEventArgs":
                    return new IgbTreeSelectionEventArgs();
                case "TreeSelectionEventArgsDetail":
                case "WebTreeSelectionEventArgsDetail":
                    return new IgbTreeSelectionEventArgsDetail();
                case "VirtualScrollDataRequestEventArgs":
                case "WebVirtualScrollDataRequestEventArgs":
                    return new IgbVirtualScrollDataRequestEventArgs();
                case "VirtualScrollDataRequestEventArgsDetail":
                case "WebVirtualScrollDataRequestEventArgsDetail":
                    return new IgbVirtualScrollDataRequestEventArgsDetail();
                case "VirtualScrollStateChangeEventArgs":
                case "WebVirtualScrollStateChangeEventArgs":
                    return new IgbVirtualScrollStateChangeEventArgs();
                case "VirtualScrollStateChangeEventArgsDetail":
                case "WebVirtualScrollStateChangeEventArgsDetail":
                    return new IgbVirtualScrollStateChangeEventArgsDetail();

                    //@@MarshalByValueEnd
            }
            return null;
        }

    }
}
