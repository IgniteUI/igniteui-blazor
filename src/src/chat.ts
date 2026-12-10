import { resolveFileRef } from './file-registry';

/**
 * Keeps igc-chat in step with Blazor, which owns the messages: the chat neither stores a sent message itself nor loses
 * the files of attachments that come back from .NET.
 */

interface ChatAttachment {
  file?: Blob;
  fileHandle?: string;
}

interface ChatElement extends HTMLElement {
  draftMessage: { text: string; attachments?: ChatAttachment[] };
  ___igcMessageCreatedPreventDefaultHandler?: (e: Event) => void;
}

/**
 * Called whenever options reach a chat; the wrapper sends them on its first render, before any file can come back.
 *
 * A sent message is added to `Messages` by the app's `MessageCreated` handler, so the chat must not store it as well:
 * canceling the event keeps it from doing so, but also from clearing the input. The input is cleared here instead, once
 * every listener has seen the event, unless an app listener (a `MessageCreatedScript`) canceled it to reject the
 * message, which keeps the input as the web component does. And `messages` and `draftMessage` restore the files of
 * attachments as they are set.
 */
export function attachChatHooks(chat: ChatElement): void {
  if (chat.___igcMessageCreatedPreventDefaultHandler || !chat.addEventListener) {
    return;
  }
  chat.___igcMessageCreatedPreventDefaultHandler = (e: Event) => {
    // Runs before the app's listeners (capture listeners on the target come first), so a later preventDefault is
    // theirs: it goes through this wrapper and is recorded.
    const cancel = e.preventDefault.bind(e);
    let rejected = false;
    e.preventDefault = () => {
      rejected = true;
      cancel();
    };
    cancel();
    queueMicrotask(() => {
      if (!rejected) {
        chat.draftMessage = { text: '', attachments: [] };
      }
    });
  };
  chat.addEventListener('igcMessageCreated', chat.___igcMessageCreatedPreventDefaultHandler, { capture: true });
  restoreFilesOnSet(chat, 'messages');
  restoreFilesOnSet(chat, 'draftMessage');
}

// Shadows the element's accessor with one that restores the attachment files before delegating to it.
function restoreFilesOnSet(chat: ChatElement, property: 'messages' | 'draftMessage'): void {
  let owner: object | null = chat;
  let accessor: PropertyDescriptor | undefined;
  while (owner && !(accessor = Object.getOwnPropertyDescriptor(owner, property))) {
    owner = Object.getPrototypeOf(owner);
  }
  if (!accessor?.set || !accessor.get) {
    return;
  }
  const { get, set } = accessor;
  Object.defineProperty(chat, property, {
    configurable: true,
    enumerable: accessor.enumerable,
    get() {
      return get.call(this);
    },
    set(value: unknown) {
      restoreAttachmentFiles(value);
      set.call(this, value);
    },
  });
}

/**
 * Restores the files of attachments that come back from .NET (in `messages` or `draftMessage`), which name their file
 * by `fileHandle` (file-registry.ts) because a `File` cannot cross to .NET. With its file the chat shows the attachment as
 * it did before sending, e.g. an image as an image, and does not revoke its object URL while a message still shows it.
 * `value` is a message, a draft message, or an array of messages; their attachments are updated in place.
 */
export function restoreAttachmentFiles(value: unknown): void {
  const messages = Array.isArray(value) ? value : [value];
  for (const message of messages) {
    const attachments: unknown = (message as { attachments?: unknown } | null)?.attachments;
    if (!Array.isArray(attachments)) {
      continue;
    }
    for (const attachment of attachments as (ChatAttachment | null)[]) {
      if (attachment && !attachment.file && typeof attachment.fileHandle === 'string') {
        const file = resolveFileRef(attachment.fileHandle);
        if (file) {
          attachment.file = file;
        }
      }
    }
  }
}
