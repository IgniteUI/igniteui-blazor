using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;

namespace IgniteUI.Blazor.Controls
{
    /// <summary>
    /// A file the user supplied to an Ignite UI component, such as a picked or dropped file.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The file stays in the browser: an event carries only its metadata, and its contents are streamed to .NET when
    /// the stream from <see cref="OpenReadStream"/> is read, as with <see cref="InputFile"/>. Read it while the
    /// component still holds it; a component releases its files when it is disposed, and reading a released file
    /// fails. On Blazor Server, read the stream promptly: the transfer runs over the circuit and times out when the
    /// stream is left unread.
    /// </para>
    /// <para>
    /// The metadata (<see cref="Name"/>, <see cref="Size"/>, <see cref="ContentType"/> and <see cref="LastModified"/>)
    /// is provided by the browser and is untrusted.
    /// </para>
    /// </remarks>
    public sealed class IgbBrowserFile : IBrowserFile
    {
        /// <summary>The type name the client marshals a file as (file-registry.ts).</summary>
        internal const string MarshalTypeName = "BrowserFile";

        /// <summary>The client call that returns the file's <c>Blob</c>, which the JS interop turns into a stream reference.</summary>
        internal const string GetFileIdentifier = "getFile";

        internal IgbBrowserFile(InteropModule interop, string containerId, long fileId, string name, long size, string contentType, DateTimeOffset lastModified)
        {
            Interop = interop;
            ContainerId = containerId;
            FileId = fileId;
            Name = name;
            Size = size;
            ContentType = contentType;
            LastModified = lastModified;
        }

        internal InteropModule Interop { get; }

        /// <summary>The component container the client registered the file with.</summary>
        internal string ContainerId { get; }

        /// <summary>The file's id in its container.</summary>
        internal long FileId { get; }

        /// <summary>The reference the client resolves to the file when .NET hands it back (file-registry.ts).</summary>
        internal string Ref => string.Create(CultureInfo.InvariantCulture, $"{ContainerId}/{FileId}");

        /// <summary>Gets the name of the file as specified by the browser.</summary>
        public string Name { get; }

        /// <summary>Gets the last modified date as specified by the browser.</summary>
        public DateTimeOffset LastModified { get; }

        /// <summary>Gets the size of the file in bytes as specified by the browser.</summary>
        public long Size { get; }

        /// <summary>Gets the MIME type of the file as specified by the browser.</summary>
        public string ContentType { get; }

        /// <summary>
        /// Opens the stream for reading the uploaded file. The contents are transferred as the stream is read.
        /// </summary>
        /// <param name="maxAllowedSize">
        /// The maximum number of bytes that can be supplied by the stream. Defaults to 500 KB, as for
        /// <see cref="InputFile"/>. Choose a limit that suits the use case: on Blazor Server in particular, do not read
        /// the whole stream into memory unless the limit is suitably low, since that memory is on the server.
        /// </param>
        /// <param name="cancellationToken">A cancellation token to signal the cancellation of streaming file data.</param>
        /// <exception cref="IOException">Thrown if the file's size is greater than <paramref name="maxAllowedSize"/>.</exception>
        public Stream OpenReadStream(long maxAllowedSize = 512000, CancellationToken cancellationToken = default)
        {
            if (Size > maxAllowedSize)
            {
                throw new IOException($"Supplied file with size {Size} bytes exceeds the maximum of {maxAllowedSize} bytes.");
            }
            return new IgbBrowserFileStream(this, maxAllowedSize, cancellationToken);
        }

        /// <summary>
        /// The file the client describes in <paramref name="value"/>, or <see langword="null"/> when the description
        /// lacks the container or id it is read by.
        /// </summary>
        internal static IgbBrowserFile? FromJson(InteropModule interop, JsonElement value)
        {
            if (value.ValueKind != JsonValueKind.Object ||
                !value.TryGetProperty("containerId", out var containerId) || containerId.ValueKind != JsonValueKind.String ||
                !value.TryGetProperty("fileId", out var fileId) || !fileId.TryGetInt64(out var id) ||
                !value.TryGetProperty("size", out var sizeElement) || !sizeElement.TryGetInt64(out var size) || size < 0)
            {
                return null;
            }

            var lastModified = default(DateTimeOffset);
            if (value.TryGetProperty("lastModified", out var lastModifiedElement) && lastModifiedElement.TryGetDouble(out var milliseconds))
            {
                lastModified = DateTimeOffset.FromUnixTimeMilliseconds((long)milliseconds);
            }

            return new IgbBrowserFile(
                interop,
                containerId.GetString() ?? "",
                id,
                GetString(value, "name"),
                size,
                GetString(value, "contentType"),
                lastModified);
        }

        private static string GetString(JsonElement value, string name)
        {
            return value.TryGetProperty(name, out var element) && element.ValueKind == JsonValueKind.String
                ? element.GetString() ?? ""
                : "";
        }
    }

    /// <summary>
    /// The contents of an <see cref="IgbBrowserFile"/>, streamed from the client as they are read. The client's stream
    /// is opened on the first read, so an empty or unread file makes no call, and reading stops at the size the event
    /// declared.
    /// </summary>
    internal sealed class IgbBrowserFileStream : Stream
    {
        private readonly IgbBrowserFile _file;
        private readonly long _maxAllowedSize;
        private readonly CancellationTokenSource _openCts;
        private Task<Stream>? _open;
        private IJSStreamReference? _jsStreamReference;
        private long _position;
        private bool _disposed;

        internal IgbBrowserFileStream(IgbBrowserFile file, long maxAllowedSize, CancellationToken cancellationToken)
        {
            _file = file;
            _maxAllowedSize = maxAllowedSize;
            _openCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        }

        public override bool CanRead => !_disposed;

        public override bool CanSeek => false;

        public override bool CanWrite => false;

        public override long Length => _file.Size;

        public override long Position
        {
            get => _position;
            set => throw new NotSupportedException();
        }

        public override void Flush()
            => throw new NotSupportedException();

        public override int Read(byte[] buffer, int offset, int count)
            => throw new NotSupportedException("Synchronous reads are not supported.");

        public override long Seek(long offset, SeekOrigin origin)
            => throw new NotSupportedException();

        public override void SetLength(long value)
            => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count)
            => throw new NotSupportedException();

        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
            => ReadAsync(new Memory<byte>(buffer, offset, count), cancellationToken).AsTask();

        public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            var remaining = Length - _position;
            if (remaining <= 0 || buffer.IsEmpty)
            {
                return 0;
            }

            // The open is shared by every read and canceled by Dispose; this read stops waiting for it when canceled.
            var stream = await (_open ??= OpenAsync()).WaitAsync(cancellationToken).ConfigureAwait(false);
            var read = await stream.ReadAsync(buffer[..(int)Math.Min(remaining, buffer.Length)], cancellationToken).ConfigureAwait(false);
            _position += read;
            return read;
        }

        private async Task<Stream> OpenAsync()
        {
            var cancellationToken = _openCts.Token;
            var reference = await _file.Interop.InvokeAsync<IJSStreamReference>(
                IgbBrowserFile.GetFileIdentifier, cancellationToken, _file.ContainerId, _file.FileId).ConfigureAwait(false);
            if (_disposed)
            {
                // Disposed while the reference was on its way: Dispose had nothing to release yet.
                _ = ReleaseAsync(reference);
                throw new ObjectDisposedException(GetType().FullName);
            }
            _jsStreamReference = reference;
            return await reference.OpenReadStreamAsync(_maxAllowedSize, cancellationToken).ConfigureAwait(false);
        }

        protected override void Dispose(bool disposing)
        {
            if (_disposed)
            {
                return;
            }
            _disposed = true;

            if (disposing)
            {
                _openCts.Cancel();
                _openCts.Dispose();
                if (_open is { IsCompletedSuccessfully: true })
                {
                    _open.Result.Dispose();
                }

                // Lets the client release the Blob it streams from. Best effort: when the client is already gone
                // the notification cannot get through, and disposing the stream must not fail for that.
                if (_jsStreamReference != null)
                {
                    _ = ReleaseAsync(_jsStreamReference);
                }
            }

            base.Dispose(disposing);
        }

        private static async Task ReleaseAsync(IJSStreamReference reference)
        {
            try
            {
                await reference.DisposeAsync().ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is JSDisconnectedException or JSException
                                          or OperationCanceledException or ObjectDisposedException)
            {
                Debug.WriteLine($"[IgniteUI.Blazor] IgbBrowserFileStream: the client stream reference was not released; ignored. {ex.Message}");
            }
        }
    }
}
