namespace Mauimazing.Wallet;

internal sealed class PassSheetSlot
{
	private readonly Lock _gate = new();

	private PassSheetFlow? _flow;

	public PassSheetFlow Open(CancellationToken cancellationToken)
	{
		lock (_gate)
		{
			if (_flow is { Completion.IsCompleted: false })
			{
				throw new InvalidOperationException("Another call that adds a pass hasn't ended, or its sheet is still open.");
			}

			return _flow = new PassSheetFlow(cancellationToken);
		}
	}
}
