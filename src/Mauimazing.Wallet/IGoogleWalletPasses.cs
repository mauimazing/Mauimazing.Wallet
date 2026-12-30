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
	/// <para>
	/// On Android, <see langword="true"/> when Google Play services, which show the sheet of Google Wallet, are
	/// installed, turned on and up to date. Always <see langword="false"/> on iOS, Mac Catalyst and Windows.
	/// </para>
	/// <para>
	/// The value says nothing about the country of the user. <see cref="CanAddPassesAsync(CancellationToken)"/> tells
	/// you whether Google offers Google Wallet to this user.
	/// </para>
	/// </remarks>
	bool IsSupported { get; }

	/// <summary>
	/// Asks Google whether this user can add passes to Google Wallet on this device.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the check.</param>
	/// <returns>
	/// <see langword="true"/> when the user can add passes. <see langword="false"/> when Google Wallet isn't available
	/// in the country of the user, when Android or Google Play services are too old for it, and when Google couldn't
	/// answer.
	/// </returns>
	/// <remarks>
	/// Use the answer to decide whether you offer to add a pass. It can change later, so ask again each time the page
	/// appears. You can call this method from any thread.
	/// </remarks>
	/// <exception cref="FeatureNotSupportedException">
	/// The device can't add passes to Google Wallet. <see cref="IsSupported"/> is <see langword="false"/>.
	/// </exception>
	/// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
	Task<bool> CanAddPassesAsync(CancellationToken cancellationToken = default);

	/// <summary>
	/// Shows Google's sheet for the passes of a signed JWT, and completes when Google Wallet has saved them.
	/// </summary>
	/// <param name="jwt">
	/// The JWT that your server signed with the key of a Google service account. It can hold several passes, which the
	/// sheet adds together.
	/// </param>
	/// <param name="cancellationToken">A token to cancel the call. Canceling it closes the sheet.</param>
	/// <returns>A task that completes when the passes are in Google Wallet.</returns>
	/// <remarks>
	/// <para>
	/// The plugin hands the JWT to Google as it is. It doesn't read the JWT and doesn't check its signature. When
	/// Google rejects the JWT, its sheet shows an error to the user, and the call ends with a
	/// <see cref="GoogleWalletPassException"/> once the user has closed the sheet.
	/// </para>
	/// <para>
	/// Without a network connection, Google's sheet closes by itself, and the call ends as if the user had closed it.
	/// </para>
	/// <para>
	/// You can call this method from any thread. Only one sheet can be open at a time. After you cancel
	/// <paramref name="cancellationToken"/>, the call ends once the sheet has closed.
	/// </para>
	/// </remarks>
	/// <exception cref="ArgumentNullException"><paramref name="jwt"/> is <see langword="null"/>.</exception>
	/// <exception cref="ArgumentException"><paramref name="jwt"/> is empty or consists of white space.</exception>
	/// <exception cref="FeatureNotSupportedException">
	/// The device can't add passes to Google Wallet. <see cref="IsSupported"/> is <see langword="false"/>.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// Another sheet of Google Wallet is still open or still closing, or the app has no activity to show the sheet in.
	/// </exception>
	/// <exception cref="GoogleWalletPassException">
	/// Google couldn't save the passes. <see cref="GoogleWalletPassException.Error"/> tells you why.
	/// </exception>
	/// <exception cref="OperationCanceledException">
	/// The user closed the sheet without adding the passes, or <paramref name="cancellationToken"/> was canceled.
	/// </exception>
	Task AddPassAsync(string jwt, CancellationToken cancellationToken = default);
}
