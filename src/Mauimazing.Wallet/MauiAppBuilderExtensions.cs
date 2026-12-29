using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Mauimazing.Wallet;

/// <summary>
/// Extension methods for registering Mauimazing.Wallet with a <see cref="MauiAppBuilder"/>.
/// </summary>
public static class MauiAppBuilderExtensions
{
	/// <summary>
	/// Registers <see cref="IAppleWalletPasses"/> and <see cref="IGoogleWalletPasses"/> as singletons that resolve to
	/// <see cref="AppleWalletPasses.Default"/> and <see cref="GoogleWalletPasses.Default"/>.
	/// </summary>
	/// <param name="builder">The <see cref="MauiAppBuilder"/> to configure.</param>
	/// <returns>The same <paramref name="builder"/> instance, so calls can be chained.</returns>
	/// <exception cref="ArgumentNullException"><paramref name="builder"/> is <see langword="null"/>.</exception>
	public static MauiAppBuilder UseMauimazingWallet(this MauiAppBuilder builder)
	{
		ArgumentNullException.ThrowIfNull(builder);

		builder.Services.TryAddSingleton(static _ => AppleWalletPasses.Default);
		builder.Services.TryAddSingleton(static _ => GoogleWalletPasses.Default);

		return builder;
	}
}
