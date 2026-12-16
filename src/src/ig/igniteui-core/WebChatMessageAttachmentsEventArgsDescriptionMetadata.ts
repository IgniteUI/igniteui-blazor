import { Base, String_$type, Type, markType } from "./type";
import { TypeDescriptionContext } from "./TypeDescriptionContext";
import { Dictionary$2 } from "./Dictionary$2";
import { WebChatMessageAttachmentDescriptionMetadata } from "./WebChatMessageAttachmentDescriptionMetadata";
import { WebChatMessageAttachmentsEventArgsDescription } from "./WebChatMessageAttachmentsEventArgsDescription";

/**
 * @hidden 
 */
export class WebChatMessageAttachmentsEventArgsDescriptionMetadata extends Base {
	static $t: Type = markType(WebChatMessageAttachmentsEventArgsDescriptionMetadata, 'WebChatMessageAttachmentsEventArgsDescriptionMetadata');
	private static _metadata: Dictionary$2<string, string> = null;
	private static ensureMetadata(context: TypeDescriptionContext): void {
		if (WebChatMessageAttachmentsEventArgsDescriptionMetadata._metadata == null) {
			WebChatMessageAttachmentsEventArgsDescriptionMetadata._metadata = new Dictionary$2<string, string>(String_$type, String_$type, 0);
			WebChatMessageAttachmentsEventArgsDescriptionMetadata.fillMetadata(WebChatMessageAttachmentsEventArgsDescriptionMetadata._metadata);
		}
		if (context.hasMetadata(WebChatMessageAttachmentsEventArgsDescriptionMetadata._metadata)) {
			return;
		}
		context.markSeen(WebChatMessageAttachmentsEventArgsDescriptionMetadata._metadata);
		WebChatMessageAttachmentDescriptionMetadata.register(context);
	}
	static fillMetadata(metadata: Dictionary$2<string, string>): void {
		metadata.item("__qualifiedNameTS", "String:ChatMessageAttachmentsEventArgs");
		metadata.item("__skipModuleRegisterWebComponents", "Boolean");
		metadata.item("__importTypesWebComponents", "String:igniteui-webcomponents");
		metadata.item("__marshalByValue", "Boolean");
		metadata.item("Detail", "Array:WebChatMessageAttachmentDescription:ChatMessageAttachment");
	}
	static register(context: TypeDescriptionContext): void {
		WebChatMessageAttachmentsEventArgsDescriptionMetadata.ensureMetadata(context);
		context.registerDescriptionConstructor("WebChatMessageAttachmentsEventArgs", () => new WebChatMessageAttachmentsEventArgsDescription());
		context.register("WebChatMessageAttachmentsEventArgs", WebChatMessageAttachmentsEventArgsDescriptionMetadata._metadata);
	}
}


