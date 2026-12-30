namespace Mauimazing.Wallet;

internal sealed class PassSheetFlow
{
	private readonly TaskCompletionSource _completion = new(TaskCreationOptions.RunContinuationsAsynchronously);

	private readonly CancellationToken _cancellationToken;

	private CancellationTokenRegistration _cancellation;

	public PassSheetFlow(CancellationToken cancellationToken) => _cancellationToken = cancellationToken;

	public Task Completion => _completion.Task;

	public void CloseSheetWhenCanceled(Action closeSheet) => _cancellation = _cancellationToken.Register(closeSheet);

	public void Complete()
	{
		_completion.TrySetResult();
		_cancellation.Unregister();
	}

	public void Close()
	{
		_completion.TrySetCanceled(_cancellationToken.IsCancellationRequested ? _cancellationToken : CancellationToken.None);
		_cancellation.Unregister();
	}

	public void Fail(Exception exception)
	{
		_completion.TrySetException(exception);
		_cancellation.Unregister();
	}
}
