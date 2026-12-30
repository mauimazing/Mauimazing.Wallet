namespace Mauimazing.Wallet.Tests;

public sealed class GoogleWalletPassesTests : IDisposable
{
	private const string Jwt = "header.payload.signature";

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

	[Fact]
	public async Task CanAddPassesAsync_CanceledToken_ReturnsCanceledTask()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		await cancellationTokenSource.CancelAsync();

		var task = GoogleWalletPasses.Default.CanAddPassesAsync(cancellationTokenSource.Token);

		Assert.True(task.IsCanceled);
		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);
	}

	[Fact]
	public async Task CanAddPassesAsync_OnPlatformNeutralTarget_ThrowsFeatureNotSupported() =>
		await Assert.ThrowsAsync<FeatureNotSupportedException>(() =>
			GoogleWalletPasses.Default.CanAddPassesAsync(TestContext.Current.CancellationToken));

	[Fact]
	public void AddPassAsync_NullJwt_ThrowsBeforeReturningTask() =>
		Assert.Throws<ArgumentNullException>("jwt", () => { _ = GoogleWalletPasses.Default.AddPassAsync(null!, TestContext.Current.CancellationToken); });

	[Theory]
	[InlineData("")]
	[InlineData(" \n")]
	public void AddPassAsync_EmptyJwt_ThrowsBeforeReturningTask(string emptyJwt) =>
		Assert.Throws<ArgumentException>("jwt", () => { _ = GoogleWalletPasses.Default.AddPassAsync(emptyJwt, TestContext.Current.CancellationToken); });

	[Fact]
	public void AddPassAsync_EmptyJwtAndCanceledToken_ThrowsArgumentException()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		cancellationTokenSource.Cancel();

		Assert.Throws<ArgumentException>("jwt", () => { _ = GoogleWalletPasses.Default.AddPassAsync(string.Empty, cancellationTokenSource.Token); });
	}

	[Fact]
	public async Task AddPassAsync_CanceledToken_ReturnsCanceledTask()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		await cancellationTokenSource.CancelAsync();

		var task = GoogleWalletPasses.Default.AddPassAsync(Jwt, cancellationTokenSource.Token);

		Assert.True(task.IsCanceled);
		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);
	}

	[Fact]
	public async Task AddPassAsync_OnPlatformNeutralTarget_ThrowsFeatureNotSupported() =>
		await Assert.ThrowsAsync<FeatureNotSupportedException>(() =>
			GoogleWalletPasses.Default.AddPassAsync(Jwt, TestContext.Current.CancellationToken));

	private sealed class FakeGoogleWalletPasses : IGoogleWalletPasses
	{
		public bool IsSupported => true;

		public Task<bool> CanAddPassesAsync(CancellationToken cancellationToken = default) => Task.FromResult(true);

		public Task AddPassAsync(string jwt, CancellationToken cancellationToken = default) => Task.CompletedTask;
	}
}
