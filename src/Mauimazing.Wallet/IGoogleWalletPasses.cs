namespace Mauimazing.Wallet;

/// <summary>
/// Represents the passes in Google Wallet, Google's system app for tickets, boarding passes and loyalty cards.
/// </summary>
/// <remarks>
/// Use <see cref="GoogleWalletPasses.Default"/> for static access, or register the service with
/// <see cref="MauiAppBuilderExtensions.UseMauimazingWallet(MauiAppBuilder)"/> and inject
/// <see cref="IGoogleWalletPasses"/>.
/// </remarks>
public interface IGoogleWalletPasses
{
	/// <summary>
	/// Gets a value indicating whether the device can add passes to Google Wallet.
	/// </summary>
	/// <remarks>
	/// Always <see langword="false"/>, on every platform.
	/// </remarks>
	bool IsSupported { get; }
}
