namespace Mauimazing.Wallet;

internal sealed partial class GoogleWalletPassesImplementation
{
	public bool IsSupported => false;

	private static partial Task<bool> CanAddPassesOnPlatformAsync(CancellationToken cancellationToken) =>
		Task.FromException<bool>(new FeatureNotSupportedException("This platform has no Google Wallet."));

	private static partial void ShowSheetOnMainThread(string jwt, PassSheetFlow flow) =>
		throw new FeatureNotSupportedException("This platform has no Google Wallet.");
}
