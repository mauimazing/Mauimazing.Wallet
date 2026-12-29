namespace Mauimazing.Wallet.Sample;

public sealed class ProviderStatus(string walletName, bool isSupported)
{
	public bool IsSupported { get; } = isSupported;

	public string Glyph { get; } = isSupported ? "✓" : "✕";

	public string Title { get; } = isSupported ? $"{walletName} is supported" : $"{walletName} isn't supported";

	public string Detail { get; } = isSupported
		? $"This device can add passes to {walletName}."
		: $"The plugin doesn't add passes to {walletName} on this platform.";
}
