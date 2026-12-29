namespace Mauimazing.Wallet;

/// <summary>
/// Provides static access to the <see cref="IAppleWalletPasses"/> implementation for the current platform.
/// </summary>
public static class AppleWalletPasses
{
	private static IAppleWalletPasses? _defaultImplementation;

	/// <summary>
	/// Gets the default <see cref="IAppleWalletPasses"/> implementation for the current platform.
	/// </summary>
	public static IAppleWalletPasses Default =>
		LazyInitializer.EnsureInitialized(ref _defaultImplementation, static () => new AppleWalletPassesImplementation());

	internal static void SetDefault(IAppleWalletPasses? implementation) =>
		Volatile.Write(ref _defaultImplementation, implementation);
}
