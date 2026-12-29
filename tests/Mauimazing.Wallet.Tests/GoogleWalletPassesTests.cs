namespace Mauimazing.Wallet.Tests;

public sealed class GoogleWalletPassesTests : IDisposable
{
	public void Dispose() => GoogleWalletPasses.SetDefault(null);

	[Fact]
	public void Default_ReturnsSameInstance()
	{
		var first = GoogleWalletPasses.Default;
		var second = GoogleWalletPasses.Default;

		Assert.Same(first, second);
	}

	[Fact]
	public void Default_OnPlatformNeutralTarget_IsNotSupported() =>
		Assert.False(GoogleWalletPasses.Default.IsSupported);

	[Fact]
	public void SetDefault_ReplacesDefaultImplementation()
	{
		var fake = new FakeGoogleWalletPasses();

		GoogleWalletPasses.SetDefault(fake);

		Assert.Same(fake, GoogleWalletPasses.Default);
	}

	[Fact]
	public void UseMauimazingWallet_RegistersDefaultAsSingleton()
	{
		var fake = new FakeGoogleWalletPasses();
		GoogleWalletPasses.SetDefault(fake);

		var builder = MauiApp.CreateBuilder(useDefaults: false).UseMauimazingWallet();
		using var services = builder.Services.BuildServiceProvider();

		Assert.Same(fake, services.GetRequiredService<IGoogleWalletPasses>());
	}

	private sealed class FakeGoogleWalletPasses : IGoogleWalletPasses
	{
		public bool IsSupported => true;
	}
}
