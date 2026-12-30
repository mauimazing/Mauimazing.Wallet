namespace Mauimazing.Wallet.Sample;

public sealed class ProviderStatus(string walletName, bool isSupported, string detail)
{
	public bool IsSupported { get; } = isSupported;

	public string Glyph { get; } = isSupported ? "✓" : "✕";

	public string Title { get; } = isSupported ? $"{walletName} is supported" : $"{walletName} isn't supported";

	public string Detail { get; } = detail;
}
