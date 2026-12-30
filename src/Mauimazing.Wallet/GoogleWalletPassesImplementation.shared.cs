namespace Mauimazing.Wallet;

internal sealed partial class GoogleWalletPassesImplementation : IGoogleWalletPasses
{
	private readonly PassSheetSlot _slot = new();

	public Task<bool> CanAddPassesAsync(CancellationToken cancellationToken = default) =>
		GetRejection(cancellationToken) ?? CanAddPassesOnPlatformAsync(cancellationToken);

	public Task AddPassAsync(string jwt, CancellationToken cancellationToken = default)
	{
		PassInput.ThrowIfUnusableJwt(jwt, nameof(jwt));

		return GetRejection(cancellationToken) ?? AddPassOnPlatformAsync(jwt, cancellationToken);
	}

	private static partial Task<bool> CanAddPassesOnPlatformAsync(CancellationToken cancellationToken);

	private static partial void ShowSheetOnMainThread(string jwt, PassSheetFlow flow);

	private Task<bool>? GetRejection(CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return Task.FromCanceled<bool>(cancellationToken);
		}

		return IsSupported
			? null
			: Task.FromException<bool>(new FeatureNotSupportedException(
				$"This device can't add passes to Google Wallet. Check {nameof(IGoogleWalletPasses)}.{nameof(IsSupported)} first."));
	}

	private async Task AddPassOnPlatformAsync(string jwt, CancellationToken cancellationToken)
	{
		PassSheetFlow flow;

		try
		{
			flow = await MainThread.InvokeOnMainThreadAsync(() => OpenSheetOnMainThread(jwt, cancellationToken)).ConfigureAwait(false);
		}
		catch (Exception exception) when (exception is not (GoogleWalletPassException or FeatureNotSupportedException or InvalidOperationException or OperationCanceledException))
		{
			throw GoogleWalletResult.CreateShowFailure(exception);
		}

		await flow.Completion.ConfigureAwait(false);
	}

	private PassSheetFlow OpenSheetOnMainThread(string jwt, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		var flow = _slot.Open(cancellationToken);

		try
		{
			ShowSheetOnMainThread(jwt, flow);
		}
		catch
		{
			flow.Close();

			throw;
		}

		return flow;
	}
}
