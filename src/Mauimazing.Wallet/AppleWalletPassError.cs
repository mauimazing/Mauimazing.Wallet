namespace Mauimazing.Wallet;

/// <summary>
/// The reason Apple Wallet couldn't take a pass.
/// </summary>
public enum AppleWalletPassError
{
	/// <summary>
	/// PassKit, Apple's framework for passes, gave no specific reason, the plugin doesn't recognize the reason, or the
	/// sheet couldn't be shown. The message of the exception has what PassKit reported.
	/// </summary>
	Unknown = 0,

	/// <summary>
	/// PassKit doesn't accept the data as a pass. The download is incomplete, <c>pass.json</c> lacks a required key, the
	/// signature is missing or was made with the wrong certificate, or a file changed after signing. The message of the
	/// exception has the cause when PassKit named one.
	/// </summary>
	InvalidData = 1,

	/// <summary>
	/// PassKit reported an invalid signature. iOS can also report a problem with the signature as
	/// <see cref="InvalidData"/>, so handle both values the same way.
	/// </summary>
	InvalidSignature = 2,

	/// <summary>
	/// The pass has a format version that this version of iOS doesn't know.
	/// </summary>
	UnsupportedVersion = 3,
}
