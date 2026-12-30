namespace Mauimazing.Wallet;

/// <summary>
/// The reason Google Wallet couldn't save a pass.
/// </summary>
public enum GoogleWalletPassError
{
	/// <summary>
	/// Google gave no specific reason, the plugin doesn't recognize the reason, or the sheet couldn't be shown. A JWT
	/// that Google rejects, for example because of a wrong signature, arrives with this value. The message of the
	/// exception has the result code that Google reported.
	/// </summary>
	Unknown = 0,

	/// <summary>
	/// Google Wallet isn't available to this user or on this device, for example because of the country or an old
	/// version of Google Play services. <see cref="IGoogleWalletPasses.CanAddPassesAsync(CancellationToken)"/> tells
	/// you so before the call.
	/// </summary>
	Unavailable = 1,

	/// <summary>
	/// Google reported an error while it saved the passes. The message of the exception has Google's text for
	/// developers when Google sent one.
	/// </summary>
	SaveFailed = 2,
}
