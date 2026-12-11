import assert from 'node:assert/strict';
import { test } from 'node:test';

// Imported as TypeScript (Node strips the types): the registry has no imports, so it runs without the bundle.
import {
  BROWSER_FILE_TYPE,
  fileOwner,
  getFile,
  registerFile,
  releaseFiles,
  resolveFileRef,
  toFileEnvelope,
  withFileOwner,
} from '../../src/src/file-registry.ts';

let containerCount = 0;
const newContainer = () => `container-${++containerCount}`;

test('a registered file is returned by its container and id', () => {
  const container = newContainer();
  const file = new File(['abc'], 'a.txt', { type: 'text/plain' });

  const id = registerFile(container, file);

  assert.equal(getFile(container, id), file);
  assert.throws(() => getFile(newContainer(), id), /no file with id/);
});

test('a file registered again keeps its id; another file gets a new one', () => {
  const container = newContainer();
  const file = new File(['abc'], 'a.txt');

  const id = registerFile(container, file);

  assert.equal(registerFile(container, file), id);
  assert.notEqual(registerFile(container, new File(['abc'], 'a.txt')), id);
});

test('releasing files makes them unreadable and leaves the others', () => {
  const container = newContainer();
  const kept = registerFile(container, new File(['1'], 'kept.txt'));
  const released = registerFile(container, new File(['2'], 'released.txt'));

  releaseFiles(container, [released]);

  assert.throws(() => getFile(container, released), /no file with id/);
  assert.equal(getFile(container, kept).name, 'kept.txt');

  releaseFiles(container);

  assert.throws(() => getFile(container, kept), /no file with id/);
});

test('a released file registered again gets a new id', () => {
  const container = newContainer();
  const file = new File(['abc'], 'a.txt');
  const id = registerFile(container, file);

  releaseFiles(container, [id]);

  assert.notEqual(registerFile(container, file), id);
});

test('the envelope describes a file in the marshal-by-value shape and registers it', () => {
  const container = newContainer();
  const file = new File(['hello'], 'hello.txt', { type: 'text/plain', lastModified: 1700000000000 });

  const envelope = toFileEnvelope(container, file);

  assert.equal(envelope.retType, 'object');
  assert.equal(envelope.type, BROWSER_FILE_TYPE);
  const { containerId, fileId, name, size, contentType, lastModified } = envelope.value;
  assert.deepEqual(
    { containerId, name, size, contentType, lastModified },
    { containerId: container, name: 'hello.txt', size: 5, contentType: 'text/plain', lastModified: 1700000000000 },
  );
  assert.equal(getFile(container, fileId), file);
});

test('the envelope of a plain Blob has no name or last-modified time', () => {
  const envelope = toFileEnvelope(newContainer(), new Blob(['xy'], { type: 'image/png' }));

  assert.equal(envelope.value.name, '');
  assert.equal(envelope.value.size, 2);
  assert.equal('lastModified' in envelope.value, false);
});

test('a file reference from .NET resolves to the registered file, and to nothing once released', () => {
  const container = newContainer();
  const file = new File(['abc'], 'a.txt');
  const id = registerFile(container, file);

  assert.equal(resolveFileRef(`${container}/${id}`), file);
  assert.equal(resolveFileRef(`${newContainer()}/${id}`), undefined);
  assert.equal(resolveFileRef(`${container}/x`), undefined);
  assert.equal(resolveFileRef(`${id}`), undefined);

  releaseFiles(container);

  assert.equal(resolveFileRef(`${container}/${id}`), undefined);
});

test('the file owner is set only while serializing, and restored after a failure', () => {
  assert.equal(fileOwner(), null);

  assert.equal(
    withFileOwner('outer', () => withFileOwner('inner', () => fileOwner())),
    'inner',
  );
  assert.throws(() =>
    withFileOwner('failing', () => {
      throw new Error('boom');
    }),
  );

  assert.equal(fileOwner(), null);
});
