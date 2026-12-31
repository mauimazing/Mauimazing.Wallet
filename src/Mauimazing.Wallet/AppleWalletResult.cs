namespace Mauimazing.Wallet;

internal static class AppleWalletResult
{
	private const string PassKitErrorDomain = "PKPassKitErrorDomain";

	private const long InvalidData = 1;

	private const long UnsupportedVersion = 2;

	private const long InvalidSignature = 3;

	public static void Deliver(PassSheetFlow flow, IEnumerable<bool> isInLibrary)
	{
		if (isInLibrary.All(static isHeld => isHeld))
		{
			flow.Complete();
		}
		else
		{
			flow.Close();
		}
	}

	public static AppleWalletPassException CreateException(string? domain, long code, string? description, string? cause)
	{
		var (error, text) = (domain, code) switch
		{
			(PassKitErrorDomain, InvalidData) => (
				AppleWalletPassError.InvalidData,
				"The data isn't a pass that Apple Wallet accepts. Check that it is a complete .pkpass file with a valid signature."),

			(PassKitErrorDomain, UnsupportedVersion) => (
				AppleWalletPassError.UnsupportedVersion,
				"The pass has a format version that this version of iOS doesn't know."),

			(PassKitErrorDomain, InvalidSignature) => (
				AppleWalletPassError.InvalidSignature,
				"Apple Wallet rejected the signature of the pass. Check the certificates and the manifest that your server signs."),

			_ => (
				AppleWalletPassError.Unknown,
				"Apple Wallet couldn't read the pass."),
		};

		return new AppleWalletPassException(
			error,
			domain is null ? $"{text} (PassKit named no error)" : $"{text} ({domain} {code}: {cause ?? description})");
	}

	public static AppleWalletPassException CreateFailure(Exception cause) =>
		new(AppleWalletPassError.Unknown, $"The call to Apple Wallet failed. ({cause.GetType().Name}: {cause.Message})", cause);
}
