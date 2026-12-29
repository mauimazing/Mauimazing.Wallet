namespace Mauimazing.Wallet;

/// <summary>
/// Provides static access to the <see cref="IGoogleWalletPasses"/> implementation for the current platform.
/// </summary>
public static class GoogleWalletPasses
{
	private static IGoogleWalletPasses? _defaultImplementation;

	/// <summary>
	/// Gets the default <see cref="IGoogleWalletPasses"/> implementation for the current platform.
	/// </summary>
	public static IGoogleWalletPasses Default =>
		LazyInitializer.EnsureInitialized(ref _defaultImplementation, static () => new GoogleWalletPassesImplementation());

	internal static void SetDefault(IGoogleWalletPasses? implementation) =>
		Volatile.Write(ref _defaultImplementation, implementation);
}
