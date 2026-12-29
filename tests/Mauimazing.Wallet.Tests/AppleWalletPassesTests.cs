namespace Mauimazing.Wallet.Tests;

public sealed class AppleWalletPassesTests : IDisposable
{
	public void Dispose() => AppleWalletPasses.SetDefault(null);

	[Fact]
	public void Default_ReturnsSameInstance()
	{
		var first = AppleWalletPasses.Default;
		var second = AppleWalletPasses.Default;

		Assert.Same(first, second);
	}

	[Fact]
	public void Default_OnPlatformNeutralTarget_IsNotSupported() =>
		Assert.False(AppleWalletPasses.Default.IsSupported);

	[Fact]
	public void SetDefault_ReplacesDefaultImplementation()
	{
		var fake = new FakeAppleWalletPasses();

		AppleWalletPasses.SetDefault(fake);

		Assert.Same(fake, AppleWalletPasses.Default);
	}

	[Fact]
	public void UseMauimazingWallet_RegistersDefaultAsSingleton()
	{
		var fake = new FakeAppleWalletPasses();
		AppleWalletPasses.SetDefault(fake);

		var builder = MauiApp.CreateBuilder(useDefaults: false).UseMauimazingWallet();
		using var services = builder.Services.BuildServiceProvider();

		Assert.Same(fake, services.GetRequiredService<IAppleWalletPasses>());
	}

	private sealed class FakeAppleWalletPasses : IAppleWalletPasses
	{
		public bool IsSupported => true;
	}
}
