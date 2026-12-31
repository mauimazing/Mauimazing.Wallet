namespace Mauimazing.Wallet;

internal sealed partial class AppleWalletPassesImplementation
{
	public bool IsSupported => false;

	private static partial void ShowSheetOnMainThread(IReadOnlyList<byte[]> files, PassSheetFlow flow) =>
		throw new FeatureNotSupportedException("The plugin doesn't add passes to Apple Wallet on this platform.");

	private static partial bool ContainsPassOnMainThread(byte[] file) =>
		throw new FeatureNotSupportedException("The plugin doesn't add passes to Apple Wallet on this platform.");
}
