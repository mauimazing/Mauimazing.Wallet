namespace Mauimazing.Wallet;

internal static class PassInput
{
	public static void ThrowIfUnusableJwt(string? jwt, string parameterName) =>
		ArgumentException.ThrowIfNullOrWhiteSpace(jwt, parameterName);
}
