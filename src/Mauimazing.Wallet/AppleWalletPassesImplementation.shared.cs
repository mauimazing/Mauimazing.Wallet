namespace Mauimazing.Wallet;

internal sealed partial class AppleWalletPassesImplementation : IAppleWalletPasses
{
	private readonly PassSheetSlot _slot = new();

	public Task AddPassAsync(Stream pass, CancellationToken cancellationToken = default)
	{
		PassInput.ThrowIfUnusableStream(pass, nameof(pass));

		return GetRejection(cancellationToken) ?? AddPassesOnPlatformAsync([pass], cancellationToken);
	}

	public Task AddPassesAsync(IEnumerable<Stream> passes, CancellationToken cancellationToken = default)
	{
		var streams = PassInput.GetUsableStreams(passes, nameof(passes));

		return GetRejection(cancellationToken) ?? AddPassesOnPlatformAsync(streams, cancellationToken);
	}

	public Task<bool> ContainsPassAsync(Stream pass, CancellationToken cancellationToken = default)
	{
		PassInput.ThrowIfUnusableStream(pass, nameof(pass));

		return GetRejection(cancellationToken) ?? ContainsPassOnPlatformAsync(pass, cancellationToken);
	}

	private static partial void ShowSheetOnMainThread(IReadOnlyList<byte[]> files, PassSheetFlow flow);

	private static partial bool ContainsPassOnMainThread(byte[] file);

	private static async Task<bool> ContainsPassOnPlatformAsync(Stream pass, CancellationToken cancellationToken)
	{
		var file = await PassInput.ReadToEndAsync(pass, cancellationToken).ConfigureAwait(false);

		return await InvokeOnMainThreadAsync(() => ContainsPassOnMainThread(file), cancellationToken).ConfigureAwait(false);
	}

	private static async Task<T> InvokeOnMainThreadAsync<T>(Func<T> call, CancellationToken cancellationToken)
	{
		try
		{
			return await MainThread.InvokeOnMainThreadAsync(() =>
			{
				cancellationToken.ThrowIfCancellationRequested();

				return call();
			}).ConfigureAwait(false);
		}
		catch (Exception exception) when (exception is not (AppleWalletPassException or FeatureNotSupportedException or OperationCanceledException))
		{
			throw AppleWalletResult.CreateFailure(exception);
		}
	}

	private Task<bool>? GetRejection(CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return Task.FromCanceled<bool>(cancellationToken);
		}

		return IsSupported
			? null
			: Task.FromException<bool>(new FeatureNotSupportedException(
				$"This device can't add passes to Apple Wallet. Check {nameof(IAppleWalletPasses)}.{nameof(IsSupported)} first."));
	}

	private async Task AddPassesOnPlatformAsync(Stream[] passes, CancellationToken cancellationToken)
	{
		var flow = _slot.Open(cancellationToken);

		try
		{
			var files = await PassInput.ReadToEndAsync(passes, cancellationToken).ConfigureAwait(false);

			await InvokeOnMainThreadAsync(
				() =>
				{
					ShowSheetOnMainThread(files, flow);

					return true;
				},
				cancellationToken).ConfigureAwait(false);
		}
		catch
		{
			flow.Close();

			throw;
		}

		await flow.Completion.ConfigureAwait(false);
	}
}
