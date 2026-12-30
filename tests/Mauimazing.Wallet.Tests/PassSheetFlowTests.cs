namespace Mauimazing.Wallet.Tests;

public sealed class PassSheetFlowTests
{
	[Fact]
	public void Completion_WhileTheSheetIsOpen_IsPending()
	{
		var flow = new PassSheetFlow(CancellationToken.None);

		Assert.False(flow.Completion.IsCompleted);
	}

	[Fact]
	public async Task Complete_PassesSaved_CompletesTheCall()
	{
		var flow = new PassSheetFlow(CancellationToken.None);

		flow.Complete();

		await flow.Completion;
	}

	[Fact]
	public async Task Close_SheetClosedWithoutAResult_CancelsTheCall()
	{
		var flow = new PassSheetFlow(CancellationToken.None);

		flow.Close();

		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => flow.Completion);
		Assert.True(flow.Completion.IsCanceled);
	}

	[Fact]
	public async Task Close_AfterTheCallCompleted_KeepsTheResult()
	{
		var flow = new PassSheetFlow(CancellationToken.None);
		flow.Complete();

		flow.Close();

		await flow.Completion;
	}

	[Fact]
	public async Task Fail_Exception_EndsTheCallWithTheSameException()
	{
		var flow = new PassSheetFlow(CancellationToken.None);
		var exception = new GoogleWalletPassException(GoogleWalletPassError.SaveFailed, "message");

		flow.Fail(exception);

		Assert.Same(exception, await Assert.ThrowsAsync<GoogleWalletPassException>(() => flow.Completion));
	}

	[Fact]
	public async Task Completion_TokenCanceledWhileTheSheetIsOpen_IsCanceledWithThatTokenOnceTheSheetHasClosed()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		var closeRequests = 0;
		var flow = new PassSheetFlow(cancellationTokenSource.Token);
		flow.CloseSheetWhenCanceled(() => closeRequests++);

		await cancellationTokenSource.CancelAsync();

		Assert.Equal(1, closeRequests);
		Assert.False(flow.Completion.IsCompleted);

		flow.Close();

		var exception = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => flow.Completion);
		Assert.Equal(cancellationTokenSource.Token, exception.CancellationToken);
	}

	[Fact]
	public async Task Completion_PassesSavedWhileACanceledSheetIsClosing_KeepsTheResult()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		var flow = new PassSheetFlow(cancellationTokenSource.Token);
		flow.CloseSheetWhenCanceled(() => { });
		await cancellationTokenSource.CancelAsync();

		flow.Complete();
		flow.Close();

		await flow.Completion;
	}

	[Fact]
	public async Task CloseSheetWhenCanceled_TokenCanceledAfterTheCallEnded_LeavesTheSheetAlone()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		var closeRequests = 0;
		var flow = new PassSheetFlow(cancellationTokenSource.Token);
		flow.CloseSheetWhenCanceled(() => closeRequests++);
		flow.Complete();

		await cancellationTokenSource.CancelAsync();

		Assert.Equal(0, closeRequests);
	}

	[Fact]
	public void CloseSheetWhenCanceled_TokenAlreadyCanceled_ClosesTheSheetAtOnce()
	{
		var flow = new PassSheetFlow(new CancellationToken(canceled: true));

		flow.CloseSheetWhenCanceled(flow.Close);

		Assert.True(flow.Completion.IsCanceled);
	}
}
