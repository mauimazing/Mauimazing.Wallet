namespace Mauimazing.Wallet;

/// <summary>
/// Represents the passes in Apple Wallet, Apple's system app for tickets, boarding passes and loyalty cards.
/// </summary>
/// <remarks>
/// Use <see cref="AppleWalletPasses.Default"/> for static access, or register the service with
/// <see cref="MauiAppBuilderExtensions.UseMauimazingWallet(MauiAppBuilder)"/> and inject
/// <see cref="IAppleWalletPasses"/>.
/// </remarks>
public interface IAppleWalletPasses
{
	/// <summary>
	/// Gets a value indicating whether the device can add passes to Apple Wallet.
	/// </summary>
	/// <remarks>
	/// Always <see langword="false"/>, on every platform.
	/// </remarks>
	bool IsSupported { get; }
}
