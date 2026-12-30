namespace Mauimazing.Wallet.Tests;

public sealed class PassSheetSlotTests
{
	[Fact]
	public void Open_WhileAnotherSheetIsOpen_ThrowsAndKeepsTheFirstSheetOpen()
	{
		var slot = new PassSheetSlot();
		var first = slot.Open(CancellationToken.None);

		Assert.Throws<InvalidOperationException>(() => slot.Open(CancellationToken.None));
		Assert.False(first.Completion.IsCompleted);
	}

	[Fact]
	public async Task Open_WhileACanceledSheetIsStillClosing_Throws()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		var slot = new PassSheetSlot();
		slot.Open(cancellationTokenSource.Token).CloseSheetWhenCanceled(() => { });
		await cancellationTokenSource.CancelAsync();

		Assert.Throws<InvalidOperationException>(() => slot.Open(CancellationToken.None));
	}

	[Fact]
	public void Open_AfterTheFirstSheetClosed_OpensANewFlow()
	{
		var slot = new PassSheetSlot();
		slot.Open(CancellationToken.None).Close();

		var second = slot.Open(CancellationToken.None);

		Assert.False(second.Completion.IsCompleted);
	}
}
