using Bunit;
using IgniteUI.Blazor.Controls;
using Microsoft.JSInterop;

namespace IgniteUI.Blazor.Tests;

/// <summary>
/// <see cref="IgbBrowserFile"/>: the descriptor an event carries for a client-side file (file-registry.ts), and
/// streaming its contents through the interop module's <c>getFile</c>.
/// </summary>
public class BrowserFileTests : BlazorComponentTestBase
{
    // The envelope Loader.stringify emits for a File in an event detail (toFileEnvelope).
    private const string HelloEnvelope =
        """{"retType":"object","type":"BrowserFile","value":{"containerId":"c1","fileId":7,"name":"hello.txt","size":5,"contentType":"text/plain","lastModified":1700000000000}}""";

    private static readonly byte[] Hello = "hello"u8.ToArray();

    [Fact]
    public void EventFile_DecodesToBrowserFile()
    {
        var cut = Render<IgbButton>();

        var file = Assert.IsType<IgbBrowserFile>(cut.Instance.ConvertReturnValue(HelloEnvelope));

        Assert.Equal("hello.txt", file.Name);
        Assert.Equal(5, file.Size);
        Assert.Equal("text/plain", file.ContentType);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1700000000000), file.LastModified);
        Assert.Equal("c1", file.ContainerId);
        Assert.Equal(7, file.FileId);
    }

    [Fact]
    public void EventFileList_DecodesToBrowserFileArray()
    {
        // A FileList detail is serialized as an array of file envelopes.
        var cut = Render<IgbButton>();
        var second = HelloEnvelope.Replace("\"fileId\":7", "\"fileId\":8").Replace("hello.txt", "second.txt");

        var files = cut.Instance.ReturnToObjectArray<IgbBrowserFile>($$"""{"retType":"Array","type":"","value":[{{HelloEnvelope}},{{second}}]}""");

        Assert.Equal(["hello.txt", "second.txt"], files.Select(f => f.Name));
        Assert.Equal([7L, 8L], files.Select(f => f.FileId));
    }

    [Fact]
    public void EventBlob_WithoutNameOrLastModified_DecodesWithDefaults()
    {
        var cut = Render<IgbButton>();

        var file = Assert.IsType<IgbBrowserFile>(cut.Instance.ConvertReturnValue(
            """{"retType":"object","type":"BrowserFile","value":{"containerId":"c1","fileId":3,"name":"","size":2,"contentType":"image/png"}}"""));

        Assert.Equal("", file.Name);
        Assert.Equal(default, file.LastModified);
    }

    [Theory]
    [InlineData("""{"fileId":7,"size":5}""")]
    [InlineData("""{"containerId":"c1","size":5}""")]
    [InlineData("""{"containerId":"c1","fileId":7}""")]
    [InlineData("""{"containerId":"c1","fileId":7,"size":-1}""")]
    public void EventFile_WithoutWhatItIsReadBy_DecodesToNull(string value)
    {
        var cut = Render<IgbButton>();

        Assert.Null(cut.Instance.ConvertReturnValue($$"""{"retType":"object","type":"BrowserFile","value":{{value}}}"""));
    }

    [Fact]
    public async Task OpenReadStream_StreamsTheClientFile()
    {
        var reference = new FakeStreamReference(Hello);
        var module = JSInterop.SetupModule(InteropModule.LitePath);
        module.Setup<IJSStreamReference>("getFile", "c1", 7L).SetResult(reference);
        var file = CreateFile(size: Hello.Length);

        string text;
        await using (var stream = file.OpenReadStream(maxAllowedSize: 1024))
        using (var reader = new StreamReader(stream))
        {
            text = await reader.ReadToEndAsync();
        }

        Assert.Equal("hello", text);
        Assert.Equal(1024, reference.MaxAllowedSize);
        Assert.True(reference.Disposed);
    }

    [Fact]
    public async Task OpenReadStream_StopsAtTheDeclaredSize()
    {
        var module = JSInterop.SetupModule(InteropModule.LitePath);
        module.Setup<IJSStreamReference>("getFile", "c1", 7L).SetResult(new FakeStreamReference("hello world"u8.ToArray()));
        var file = CreateFile(size: Hello.Length);

        await using var stream = file.OpenReadStream();
        using var reader = new StreamReader(stream);
        var text = await reader.ReadToEndAsync();

        Assert.Equal("hello", text);
    }

    [Fact]
    public async Task ReadAsync_Canceled_StopsWaitingForTheClient()
    {
        // getFile is never answered, as when the client stalls.
        var interop = new InteropModule(new StalledJSRuntime(), InteropModule.LitePath);
        var file = new IgbBrowserFile(interop, "c1", 7, "hello.txt", Hello.Length, "text/plain", DateTimeOffset.UnixEpoch);
        await using var stream = file.OpenReadStream();
        using var cancellation = new CancellationTokenSource();

        var read = stream.ReadAsync(new byte[16], cancellation.Token).AsTask();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => read);
    }

    [Fact]
    public void OpenReadStream_FileLargerThanAllowed_ThrowsWithoutReading()
    {
        var file = CreateFile(size: 2048);

        var ex = Assert.Throws<IOException>(() => file.OpenReadStream(maxAllowedSize: 1024));

        Assert.Contains("exceeds the maximum of 1024 bytes", ex.Message);
        Assert.DoesNotContain(JSInterop.Invocations, i => i.Identifier == "getFile");
    }

    [Fact]
    public async Task OpenReadStream_EmptyFile_ReadsNothingFromTheClient()
    {
        // The interop cannot stream an empty Blob (a stream reference must have a length), so nothing is requested.
        var file = CreateFile(size: 0);

        await using var stream = file.OpenReadStream();

        Assert.Equal(0, await stream.ReadAsync(new byte[16]));
        Assert.DoesNotContain(JSInterop.Invocations, i => i.Identifier == "getFile");
    }

    [Fact]
    public async Task OpenReadStream_NotRead_MakesNoClientCall()
    {
        var file = CreateFile(size: Hello.Length);

        await file.OpenReadStream().DisposeAsync();

        Assert.DoesNotContain(JSInterop.Invocations, i => i.Identifier == "getFile");
    }

    [Fact]
    public void OpenReadStream_SynchronousRead_IsNotSupported()
    {
        using var stream = CreateFile(size: Hello.Length).OpenReadStream();

        Assert.Throws<NotSupportedException>(() => stream.Read(new byte[16], 0, 16));
    }

    private IgbBrowserFile CreateFile(long size)
    {
        var interop = new InteropModule(JSInterop.JSRuntime, InteropModule.LitePath);
        return new IgbBrowserFile(interop, "c1", 7, "hello.txt", size, "text/plain", DateTimeOffset.UnixEpoch);
    }

    // Imports the module, whose calls never complete.
    private sealed class StalledJSRuntime : IJSRuntime
    {
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
            => ValueTask.FromResult((TValue)(object)new StalledModule());

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
            => InvokeAsync<TValue>(identifier, args);
    }

    private sealed class StalledModule : IJSObjectReference
    {
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
            => new(new TaskCompletionSource<TValue>().Task);

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
            => InvokeAsync<TValue>(identifier, args);

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    private sealed class FakeStreamReference(byte[] data) : IJSStreamReference
    {
        public long Length => data.Length;

        public long? MaxAllowedSize { get; private set; }

        public bool Disposed { get; private set; }

        public ValueTask<Stream> OpenReadStreamAsync(long maxAllowedSize = 512000, CancellationToken cancellationToken = default)
        {
            MaxAllowedSize = maxAllowedSize;
            return ValueTask.FromResult<Stream>(new MemoryStream(data));
        }

        public ValueTask DisposeAsync()
        {
            Disposed = true;
            return ValueTask.CompletedTask;
        }
    }
}
