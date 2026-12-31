namespace Mauimazing.Wallet;

/// <summary>
/// Represents the passes in Apple Wallet, Apple's system app for tickets, boarding passes and loyalty cards.
/// </summary>
/// <remarks>
/// <para>
/// Use <see cref="AppleWalletPasses.Default"/> for static access, or register the service with
/// <see cref="MauiAppBuilderExtensions.UseMauimazingWallet(MauiAppBuilder)"/> and inject
/// <see cref="IAppleWalletPasses"/>.
/// </para>
/// <para>
/// A pass is a <c>.pkpass</c> file that your server created and signed. The app needs no entitlement for any member of
/// this interface.
/// </para>
/// </remarks>
public interface IAppleWalletPasses
{
	/// <summary>
	/// Gets a value indicating whether the device can add passes to Apple Wallet.
	/// </summary>
	/// <remarks>
	/// On iOS, <see langword="true"/> when the iPhone or iPad can add passes. Always <see langword="false"/> on Android,
	/// Mac Catalyst and Windows.
	/// </remarks>
	bool IsSupported { get; }

	/// <summary>
	/// Shows Apple's sheet for a pass, and completes when Apple Wallet holds it.
	/// </summary>
	/// <param name="pass">
	/// The <c>.pkpass</c> file. The plugin reads the stream from its current position to its end and leaves it open.
	/// </param>
	/// <param name="cancellationToken">A token to cancel the call. Canceling it closes the sheet.</param>
	/// <returns>A task that completes when the pass is in Apple Wallet.</returns>
	/// <remarks>
	/// <para>
	/// Apple's sheet doesn't report what the user did. After it has closed, the plugin asks Apple Wallet whether it holds
	/// the pass. A pass that was there before the call therefore completes the call, whatever the user taps. Use
	/// <see cref="ContainsPassAsync(Stream, CancellationToken)"/> to find out before you show the sheet.
	/// </para>
	/// <para>
	/// You can call this method from any thread. Only one call can add passes at a time. After you cancel
	/// <paramref name="cancellationToken"/>, the call ends once the sheet has closed.
	/// </para>
	/// <para>
	/// An exception that <paramref name="pass"/> throws while the plugin reads it comes out unchanged.
	/// </para>
	/// </remarks>
	/// <exception cref="ArgumentNullException"><paramref name="pass"/> is <see langword="null"/>.</exception>
	/// <exception cref="ArgumentException"><paramref name="pass"/> can't be read, for example because it is closed.</exception>
	/// <exception cref="FeatureNotSupportedException">
	/// The device can't add passes to Apple Wallet. <see cref="IsSupported"/> is <see langword="false"/>.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// Another call that adds passes hasn't ended, or the app has no page that can show the sheet.
	/// </exception>
	/// <exception cref="AppleWalletPassException">
	/// The data isn't a signed pass, or the sheet couldn't be shown. <see cref="AppleWalletPassException.Error"/> tells
	/// you why.
	/// </exception>
	/// <exception cref="OperationCanceledException">
	/// The user closed the sheet without adding the pass, or <paramref name="cancellationToken"/> was canceled.
	/// </exception>
	Task AddPassAsync(Stream pass, CancellationToken cancellationToken = default);

	/// <summary>
	/// Shows Apple's sheet for several passes at once, and completes when Apple Wallet holds all of them.
	/// </summary>
	/// <param name="passes">
	/// The <c>.pkpass</c> files, one stream for each pass. The plugin reads each stream from its current position to its
	/// end and leaves it open.
	/// </param>
	/// <param name="cancellationToken">A token to cancel the call. Canceling it closes the sheet.</param>
	/// <returns>A task that completes when all the passes are in Apple Wallet.</returns>
	/// <remarks>
	/// <para>
	/// After the sheet has closed, the plugin asks Apple Wallet which of the passes it holds. When one is missing, the
	/// call ends with an <see cref="OperationCanceledException"/>, even if Apple Wallet holds the others.
	/// <see cref="ContainsPassAsync(Stream, CancellationToken)"/> tells you which ones are there.
	/// </para>
	/// <para>
	/// When one of the files isn't a signed pass, the call fails and shows no sheet.
	/// </para>
	/// <para>
	/// You can call this method from any thread. Only one call can add passes at a time. After you cancel
	/// <paramref name="cancellationToken"/>, the call ends once the sheet has closed.
	/// </para>
	/// <para>
	/// An exception that one of the streams throws while the plugin reads it comes out unchanged.
	/// </para>
	/// </remarks>
	/// <exception cref="ArgumentNullException"><paramref name="passes"/> is <see langword="null"/>.</exception>
	/// <exception cref="ArgumentException">
	/// <paramref name="passes"/> is empty, has a <see langword="null"/> entry or has a stream that can't be read.
	/// </exception>
	/// <exception cref="FeatureNotSupportedException">
	/// The device can't add passes to Apple Wallet. <see cref="IsSupported"/> is <see langword="false"/>.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// Another call that adds passes hasn't ended, or the app has no page that can show the sheet.
	/// </exception>
	/// <exception cref="AppleWalletPassException">
	/// One of the files isn't a signed pass, or the sheet couldn't be shown.
	/// <see cref="AppleWalletPassException.Error"/> tells you why.
	/// </exception>
	/// <exception cref="OperationCanceledException">
	/// The user closed the sheet and Apple Wallet doesn't hold all the passes, or <paramref name="cancellationToken"/> was
	/// canceled.
	/// </exception>
	Task AddPassesAsync(IEnumerable<Stream> passes, CancellationToken cancellationToken = default);

	/// <summary>
	/// Asks Apple Wallet whether it holds a pass.
	/// </summary>
	/// <param name="pass">
	/// The <c>.pkpass</c> file. The plugin reads the stream from its current position to its end and leaves it open.
	/// </param>
	/// <param name="cancellationToken">A token to cancel the call.</param>
	/// <returns><see langword="true"/> when the pass is in Apple Wallet; otherwise, <see langword="false"/>.</returns>
	/// <remarks>
	/// <para>
	/// The user can remove a pass at any time, so ask again each time the page appears. The call shows nothing to the
	/// user, and you can call it from any thread.
	/// </para>
	/// <para>
	/// An exception that <paramref name="pass"/> throws while the plugin reads it comes out unchanged.
	/// </para>
	/// </remarks>
	/// <exception cref="ArgumentNullException"><paramref name="pass"/> is <see langword="null"/>.</exception>
	/// <exception cref="ArgumentException"><paramref name="pass"/> can't be read, for example because it is closed.</exception>
	/// <exception cref="FeatureNotSupportedException">
	/// The device can't add passes to Apple Wallet. <see cref="IsSupported"/> is <see langword="false"/>.
	/// </exception>
	/// <exception cref="AppleWalletPassException">
	/// The data isn't a signed pass. <see cref="AppleWalletPassException.Error"/> tells you why.
	/// </exception>
	/// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
	Task<bool> ContainsPassAsync(Stream pass, CancellationToken cancellationToken = default);
}
