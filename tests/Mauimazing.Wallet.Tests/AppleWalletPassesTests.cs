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

	[Fact]
	public void AddPassAsync_NullStream_ThrowsBeforeReturningTask() =>
		Assert.Throws<ArgumentNullException>("pass", () => { _ = AppleWalletPasses.Default.AddPassAsync(null!, TestContext.Current.CancellationToken); });

	[Fact]
	public void AddPassAsync_ClosedStreamAndCanceledToken_ThrowsArgumentException()
	{
		var closed = new MemoryStream([1]);
		closed.Dispose();

		Assert.Throws<ArgumentException>("pass", () => { _ = AppleWalletPasses.Default.AddPassAsync(closed, new CancellationToken(canceled: true)); });
	}

	[Fact]
	public async Task AddPassAsync_CanceledToken_ReturnsCanceledTask()
	{
		using var pass = new MemoryStream([1]);

		var task = AppleWalletPasses.Default.AddPassAsync(pass, new CancellationToken(canceled: true));

		Assert.True(task.IsCanceled);
		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);
	}

	[Fact]
	public async Task AddPassAsync_OnPlatformNeutralTarget_ThrowsFeatureNotSupportedAndLeavesTheStreamUnread()
	{
		using var pass = new MemoryStream([1]);

		await Assert.ThrowsAsync<FeatureNotSupportedException>(() => AppleWalletPasses.Default.AddPassAsync(pass, TestContext.Current.CancellationToken));
		Assert.Equal(0, pass.Position);
	}

	[Fact]
	public void AddPassesAsync_NullList_ThrowsBeforeReturningTask() =>
		Assert.Throws<ArgumentNullException>("passes", () => { _ = AppleWalletPasses.Default.AddPassesAsync(null!, TestContext.Current.CancellationToken); });

	[Fact]
	public void AddPassesAsync_EmptyListAndCanceledToken_ThrowsArgumentException() =>
		Assert.Throws<ArgumentException>("passes", () => { _ = AppleWalletPasses.Default.AddPassesAsync([], new CancellationToken(canceled: true)); });

	[Fact]
	public async Task AddPassesAsync_CanceledToken_ReturnsCanceledTask()
	{
		using var pass = new MemoryStream([1]);

		var task = AppleWalletPasses.Default.AddPassesAsync([pass], new CancellationToken(canceled: true));

		Assert.True(task.IsCanceled);
		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);
	}

	[Fact]
	public async Task AddPassesAsync_OnPlatformNeutralTarget_ThrowsFeatureNotSupported()
	{
		using var pass = new MemoryStream([1]);

		await Assert.ThrowsAsync<FeatureNotSupportedException>(() => AppleWalletPasses.Default.AddPassesAsync([pass], TestContext.Current.CancellationToken));
	}

	[Fact]
	public void ContainsPassAsync_NullStream_ThrowsBeforeReturningTask() =>
		Assert.Throws<ArgumentNullException>("pass", () => { _ = AppleWalletPasses.Default.ContainsPassAsync(null!, TestContext.Current.CancellationToken); });

	[Fact]
	public void ContainsPassAsync_ClosedStreamAndCanceledToken_ThrowsArgumentException()
	{
		var closed = new MemoryStream([1]);
		closed.Dispose();

		Assert.Throws<ArgumentException>("pass", () => { _ = AppleWalletPasses.Default.ContainsPassAsync(closed, new CancellationToken(canceled: true)); });
	}

	[Fact]
	public async Task ContainsPassAsync_CanceledToken_ReturnsCanceledTask()
	{
		using var pass = new MemoryStream([1]);

		var task = AppleWalletPasses.Default.ContainsPassAsync(pass, new CancellationToken(canceled: true));

		Assert.True(task.IsCanceled);
		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);
	}

	[Fact]
	public async Task ContainsPassAsync_OnPlatformNeutralTarget_ThrowsFeatureNotSupported()
	{
		using var pass = new MemoryStream([1]);

		await Assert.ThrowsAsync<FeatureNotSupportedException>(() => AppleWalletPasses.Default.ContainsPassAsync(pass, TestContext.Current.CancellationToken));
	}

	private sealed class FakeAppleWalletPasses : IAppleWalletPasses
	{
		public bool IsSupported => true;

		public Task AddPassAsync(Stream pass, CancellationToken cancellationToken = default) => Task.CompletedTask;

		public Task AddPassesAsync(IEnumerable<Stream> passes, CancellationToken cancellationToken = default) => Task.CompletedTask;

		public Task<bool> ContainsPassAsync(Stream pass, CancellationToken cancellationToken = default) => Task.FromResult(false);
	}
}
