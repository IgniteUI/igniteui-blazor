/**
 * Browser files that events carried to .NET, kept on the client until .NET reads them.
 *
 * File contents never go through the JSON event bridge. While an event is serialized for its component (its container,
 * keyed by `data-ig-id`), each `File` or `Blob` in the event detail is registered here and reaches .NET as a descriptor:
 * container, file id, name, size, type and last-modified time (`IgbBrowserFile` on the .NET side). When .NET reads the
 * file it calls `getFile`, and the JS interop turns the returned `Blob` into a stream reference, so the contents are
 * streamed on demand. A container's files are released when its component is cleaned up.
 *
 * No imports, so the registry can be tested in Node directly.
 */

interface ContainerFiles {
  readonly byId: Map<number, Blob>;
  // A file carried by several events (e.g. a chat attachment added, then sent) keeps one id.
  readonly ids: Map<Blob, number>;
}

const containers = new Map<string, ContainerFiles>();
let lastFileId = 0;
let owner: string | null = null;

/** The type name .NET marshals a file descriptor as (`IgbBrowserFile`). */
export const BROWSER_FILE_TYPE = 'BrowserFile';

/** Runs `serialize` with the files it meets registered to `containerId`; outside it, files are not registered. */
export function withFileOwner<T>(containerId: string | null, serialize: () => T): T {
  const previous = owner;
  owner = containerId;
  try {
    return serialize();
  } finally {
    owner = previous;
  }
}

/** The container the event being serialized belongs to, or `null` when no event is being serialized. */
export function fileOwner(): string | null {
  return owner;
}

/** Registers `blob` with `containerId` and returns its id; a file registered before keeps its id. */
export function registerFile(containerId: string, blob: Blob): number {
  let files = containers.get(containerId);
  if (!files) {
    files = { byId: new Map(), ids: new Map() };
    containers.set(containerId, files);
  }
  let id = files.ids.get(blob);
  if (id === undefined) {
    id = ++lastFileId;
    files.ids.set(blob, id);
    files.byId.set(id, blob);
  }
  return id;
}

/** The registered file, which .NET receives as a stream reference (`IJSStreamReference`). */
export function getFile(containerId: string, fileId: number): Blob {
  const blob = containers.get(containerId)?.byId.get(fileId);
  if (!blob) {
    throw new Error(`There is no file with id ${fileId}: it was released, or its component was disposed.`);
  }
  return blob;
}

/**
 * The file a .NET file reference names (`"<containerId>/<fileId>"`, as `IgbBrowserFile` writes it when .NET hands a file
 * back to the client), or `undefined` when it names none: malformed, released, or its component disposed.
 */
export function resolveFileRef(ref: string): Blob | undefined {
  const separator = ref.lastIndexOf('/');
  const fileId = Number(ref.substring(separator + 1));
  if (separator < 1 || !Number.isInteger(fileId)) {
    return undefined;
  }
  return containers.get(ref.substring(0, separator))?.byId.get(fileId);
}

/** Releases the given files of `containerId`, or all of them when `fileIds` is omitted. */
export function releaseFiles(containerId: string, fileIds?: readonly number[]): void {
  const files = containers.get(containerId);
  if (!files) {
    return;
  }
  if (!fileIds) {
    containers.delete(containerId);
    return;
  }
  for (const id of fileIds) {
    const blob = files.byId.get(id);
    if (blob) {
      files.byId.delete(id);
      files.ids.delete(blob);
    }
  }
  if (files.byId.size === 0) {
    containers.delete(containerId);
  }
}

/**
 * Registers `blob` and returns the marshal-by-value envelope `Loader.stringify` emits for it, in the shape .NET's
 * `ConvertReturnValue` decodes. `lastModified` is left out for a plain `Blob`, which has none (a `null` would be
 * re-wrapped by the serializer).
 */
export function toFileEnvelope(containerId: string, blob: Blob) {
  const value: Record<string, unknown> = {
    __bounce: true,
    ___cloned: true,
    containerId,
    fileId: registerFile(containerId, blob),
    name: blob instanceof File ? blob.name : '',
    size: blob.size,
    contentType: blob.type,
  };
  if (blob instanceof File) {
    value.lastModified = blob.lastModified;
  }
  return { __bounce: true, retType: 'object', type: BROWSER_FILE_TYPE, value };
}
