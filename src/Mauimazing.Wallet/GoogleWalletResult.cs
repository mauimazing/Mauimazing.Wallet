namespace Mauimazing.Wallet;

internal static class GoogleWalletResult
{
	public const int Saved = -1;

	public const int Canceled = 0;

	public const int ApiUnavailable = 1;

	public const int SaveError = 2;

	public static void Deliver(PassSheetFlow flow, int resultCode, string? errorMessage)
	{
		switch (resultCode)
		{
			case Saved:
				flow.Complete();
				break;

			case Canceled:
				flow.Close();
				break;

			default:
				flow.Fail(CreateException(resultCode, errorMessage));
				break;
		}
	}

	public static GoogleWalletPassException CreateShowFailure(Exception cause) =>
		new(GoogleWalletPassError.Unknown, $"The sheet of Google Wallet couldn't be shown. ({cause.GetType().Name}: {cause.Message})", cause);

	private static GoogleWalletPassException CreateException(int resultCode, string? errorMessage)
	{
		var (error, text) = resultCode switch
		{
			ApiUnavailable => (
				GoogleWalletPassError.Unavailable,
				$"Google Wallet isn't available to this user or on this device. Check {nameof(IGoogleWalletPasses)}.{nameof(IGoogleWalletPasses.CanAddPassesAsync)} first."),

			SaveError => (
				GoogleWalletPassError.SaveFailed,
				"Google Wallet reported an error while it saved the passes. Check the JWT and the setup of the issuer account."),

			_ => (
				GoogleWalletPassError.Unknown,
				"Google Wallet couldn't save the passes and named no cause. A rejected JWT can end this way, so check the JWT, its signature and the setup of the issuer account."),
		};

		return new GoogleWalletPassException(
			error,
			string.IsNullOrWhiteSpace(errorMessage) ? $"{text} (result {resultCode})" : $"{text} (result {resultCode}: {errorMessage.Trim()})");
	}
}
