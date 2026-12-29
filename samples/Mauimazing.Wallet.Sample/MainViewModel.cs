namespace Mauimazing.Wallet.Sample;

public sealed class MainViewModel
{
	public MainViewModel(IAppleWalletPasses appleWalletPasses, IGoogleWalletPasses googleWalletPasses)
	{
		ArgumentNullException.ThrowIfNull(appleWalletPasses);
		ArgumentNullException.ThrowIfNull(googleWalletPasses);

		var device = DeviceInfo.Current;

		Providers =
		[
			new ProviderStatus("Apple Wallet", appleWalletPasses.IsSupported),
			new ProviderStatus("Google Wallet", googleWalletPasses.IsSupported),
		];

		AppleInjectedResult = FormatBool(appleWalletPasses.IsSupported);
		AppleStaticResult = FormatBool(AppleWalletPasses.Default.IsSupported);
		AppleSameInstanceResult = FormatBool(ReferenceEquals(appleWalletPasses, AppleWalletPasses.Default));

		GoogleInjectedResult = FormatBool(googleWalletPasses.IsSupported);
		GoogleStaticResult = FormatBool(GoogleWalletPasses.Default.IsSupported);
		GoogleSameInstanceResult = FormatBool(ReferenceEquals(googleWalletPasses, GoogleWalletPasses.Default));

		Platform = $"{device.Platform} {device.VersionString}";
		Model = $"{device.Manufacturer} {device.Model}";
		Idiom = device.Idiom.ToString();
		DeviceKind = device.DeviceType == DeviceType.Virtual ? "Emulator or simulator" : "Physical device";
	}

	public IReadOnlyList<ProviderStatus> Providers { get; }

	public string AppleInjectedResult { get; }

	public string AppleStaticResult { get; }

	public string AppleSameInstanceResult { get; }

	public string GoogleInjectedResult { get; }

	public string GoogleStaticResult { get; }

	public string GoogleSameInstanceResult { get; }

	public string Platform { get; }

	public string Model { get; }

	public string Idiom { get; }

	public string DeviceKind { get; }

	private static string FormatBool(bool value) => value ? "true" : "false";
}
