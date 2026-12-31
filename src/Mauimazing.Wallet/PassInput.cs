namespace Mauimazing.Wallet;

internal static class PassInput
{
	public static void ThrowIfUnusableJwt(string? jwt, string parameterName) =>
		ArgumentException.ThrowIfNullOrWhiteSpace(jwt, parameterName);

	public static void ThrowIfUnusableStream(Stream? stream, string parameterName)
	{
		ArgumentNullException.ThrowIfNull(stream, parameterName);

		if (!stream.CanRead)
		{
			throw new ArgumentException("The stream can't be read. It is closed or was opened for writing.", parameterName);
		}
	}

	public static Stream[] GetUsableStreams(IEnumerable<Stream>? streams, string parameterName)
	{
		ArgumentNullException.ThrowIfNull(streams, parameterName);

		Stream[] list = [.. streams];

		if (list.Length == 0)
		{
			throw new ArgumentException("The list has no pass.", parameterName);
		}

		if (list.Contains(null))
		{
			throw new ArgumentException("The list has an entry without a stream.", parameterName);
		}

		foreach (var stream in list)
		{
			ThrowIfUnusableStream(stream, parameterName);
		}

		return list;
	}

	public static async Task<byte[]> ReadToEndAsync(Stream stream, CancellationToken cancellationToken)
	{
		using var data = new MemoryStream();

		await stream.CopyToAsync(data, cancellationToken).ConfigureAwait(false);

		return data.ToArray();
	}

	public static async Task<IReadOnlyList<byte[]>> ReadToEndAsync(Stream[] streams, CancellationToken cancellationToken)
	{
		var data = new List<byte[]>(streams.Length);

		foreach (var stream in streams)
		{
			data.Add(await ReadToEndAsync(stream, cancellationToken).ConfigureAwait(false));
		}

		return data;
	}
}
