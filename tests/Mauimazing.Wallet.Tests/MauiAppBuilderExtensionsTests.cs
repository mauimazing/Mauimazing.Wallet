namespace Mauimazing.Wallet.Tests;

public sealed class MauiAppBuilderExtensionsTests
{
	[Fact]
	public void UseMauimazingWallet_NullBuilder_Throws() =>
		Assert.Throws<ArgumentNullException>(() => MauiAppBuilderExtensions.UseMauimazingWallet(null!));

	[Fact]
	public void UseMauimazingWallet_ReturnsSameBuilder()
	{
		var builder = MauiApp.CreateBuilder(useDefaults: false);

		Assert.Same(builder, builder.UseMauimazingWallet());
	}

	[Fact]
	public void UseMauimazingWallet_RegistersAHandlerForTheAddToWalletButton()
	{
		var builder = MauiApp.CreateBuilder(useDefaults: false).UseMauimazingWallet();
		using var services = builder.Services.BuildServiceProvider();

		var handlers = services.GetService<IMauiHandlersFactory>();

		Assert.NotNull(handlers?.GetHandler(typeof(AddToWalletButton)));
	}
}
