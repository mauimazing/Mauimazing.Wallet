namespace Mauimazing.Wallet.Tests;

public sealed class PassInputTests
{
	[Fact]
	public void ThrowIfUnusableJwt_Null_ThrowsArgumentNullExceptionWithTheParameterName() =>
		Assert.Throws<ArgumentNullException>("jwt", () => PassInput.ThrowIfUnusableJwt(null, "jwt"));

	[Theory]
	[InlineData("")]
	[InlineData("   ")]
	[InlineData("\r\n\t")]
	public void ThrowIfUnusableJwt_EmptyOrWhiteSpace_ThrowsArgumentExceptionWithTheParameterName(string value) =>
		Assert.Throws<ArgumentException>("jwt", () => PassInput.ThrowIfUnusableJwt(value, "jwt"));

	[Theory]
	[InlineData("header.payload.signature")]
	[InlineData("not a JWT")]
	public void ThrowIfUnusableJwt_AnyOtherText_IsLeftToGoogle(string value) =>
		Assert.Null(Record.Exception(() => PassInput.ThrowIfUnusableJwt(value, "jwt")));

	[Fact]
	public void ThrowIfUnusableStream_Null_ThrowsArgumentNullExceptionWithTheParameterName() =>
		Assert.Throws<ArgumentNullException>("pass", () => PassInput.ThrowIfUnusableStream(null, "pass"));

	[Fact]
	public void ThrowIfUnusableStream_ClosedStream_ThrowsArgumentExceptionWithTheParameterName()
	{
		var stream = new MemoryStream([1]);
		stream.Dispose();

		Assert.Throws<ArgumentException>("pass", () => PassInput.ThrowIfUnusableStream(stream, "pass"));
	}

	[Fact]
	public void ThrowIfUnusableStream_EmptyStream_IsLeftToApple()
	{
		using var stream = new MemoryStream();

		Assert.Null(Record.Exception(() => PassInput.ThrowIfUnusableStream(stream, "pass")));
	}

	[Fact]
	public void GetUsableStreams_Null_ThrowsArgumentNullExceptionWithTheParameterName() =>
		Assert.Throws<ArgumentNullException>("passes", () => PassInput.GetUsableStreams(null, "passes"));

	[Fact]
	public void GetUsableStreams_EmptyList_ThrowsArgumentExceptionWithTheParameterName() =>
		Assert.Throws<ArgumentException>("passes", () => PassInput.GetUsableStreams([], "passes"));

	[Fact]
	public void GetUsableStreams_MissingEntry_ThrowsArgumentExceptionWithTheParameterName()
	{
		using var stream = new MemoryStream([1]);

		Assert.Throws<ArgumentException>("passes", () => PassInput.GetUsableStreams([stream, null!], "passes"));
	}

	[Fact]
	public void GetUsableStreams_ClosedStream_ThrowsArgumentExceptionWithTheParameterName()
	{
		using var open = new MemoryStream([1]);
		var closed = new MemoryStream([2]);
		closed.Dispose();

		Assert.Throws<ArgumentException>("passes", () => PassInput.GetUsableStreams([open, closed], "passes"));
	}

	[Fact]
	public void GetUsableStreams_LazySequence_IsEnumeratedOnce()
	{
		var enumerations = 0;

		IEnumerable<Stream> OpenStreams()
		{
			enumerations++;

			yield return new MemoryStream([1]);
			yield return new MemoryStream([2]);
		}

		var streams = PassInput.GetUsableStreams(OpenStreams(), "passes");

		Assert.Equal(2, streams.Length);
		Assert.Equal(1, enumerations);
	}

	[Fact]
	public async Task ReadToEndAsync_StreamThatReturnsAFewBytesAtATime_ReturnsAllOfThem()
	{
		using var stream = new TricklingStream([1, 2, 3, 4, 5]);

		var data = await PassInput.ReadToEndAsync(stream, TestContext.Current.CancellationToken);

		Assert.Equal<byte>([1, 2, 3, 4, 5], data);
	}

	[Fact]
	public async Task ReadToEndAsync_AnyStream_LeavesItOpen()
	{
		using var stream = new MemoryStream([1, 2, 3]);

		await PassInput.ReadToEndAsync(stream, TestContext.Current.CancellationToken);

		Assert.True(stream.CanRead);
	}

	[Fact]
	public async Task ReadToEndAsync_StreamThatWasReadPartly_ReturnsTheRest()
	{
		using var stream = new MemoryStream([1, 2, 3]);
		stream.Position = 1;

		var data = await PassInput.ReadToEndAsync(stream, TestContext.Current.CancellationToken);

		Assert.Equal<byte>([2, 3], data);
	}

	[Fact]
	public async Task ReadToEndAsync_CanceledToken_IsCanceled()
	{
		using var stream = new MemoryStream([1]);

		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => PassInput.ReadToEndAsync(stream, new CancellationToken(canceled: true)));
	}

	[Fact]
	public async Task ReadToEndAsync_SeveralStreams_KeepsTheirOrder()
	{
		using var first = new MemoryStream([1]);
		using var second = new MemoryStream([2, 3]);

		var data = await PassInput.ReadToEndAsync([first, second], TestContext.Current.CancellationToken);

		Assert.Equal(2, data.Count);
		Assert.Equal<byte>([1], data[0]);
		Assert.Equal<byte>([2, 3], data[1]);
	}

	private sealed class TricklingStream(byte[] data) : MemoryStream(data)
	{
		public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) =>
			base.ReadAsync(buffer[..Math.Min(buffer.Length, 2)], cancellationToken);
	}
}
