namespace Mauimazing.Wallet.Tests;

public sealed class AppleWalletResultTests
{
	private readonly PassSheetFlow _flow = new(CancellationToken.None);

	[Fact]
	public async Task Deliver_LibraryHoldsThePass_CompletesTheCall()
	{
		AppleWalletResult.Deliver(_flow, [true]);

		await _flow.Completion;
	}

	[Fact]
	public void Deliver_LibraryDoesNotHoldThePass_CancelsTheCall()
	{
		AppleWalletResult.Deliver(_flow, [false]);

		Assert.True(_flow.Completion.IsCanceled);
	}

	[Fact]
	public async Task Deliver_LibraryHoldsEveryPassOfTheList_CompletesTheCall()
	{
		AppleWalletResult.Deliver(_flow, [true, true, true]);

		await _flow.Completion;
	}

	[Fact]
	public void Deliver_LibraryHoldsOnlySomePassesOfTheList_CancelsTheCall()
	{
		AppleWalletResult.Deliver(_flow, [true, false, true]);

		Assert.True(_flow.Completion.IsCanceled);
	}

	[Fact]
	public async Task Deliver_TokenCanceledWithoutThePass_CancelsTheCallWithThatToken()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		var flow = new PassSheetFlow(cancellationTokenSource.Token);
		await cancellationTokenSource.CancelAsync();

		AppleWalletResult.Deliver(flow, [false]);

		var exception = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => flow.Completion);
		Assert.Equal(cancellationTokenSource.Token, exception.CancellationToken);
	}

	[Theory]
	[InlineData(1, AppleWalletPassError.InvalidData)]
	[InlineData(2, AppleWalletPassError.UnsupportedVersion)]
	[InlineData(3, AppleWalletPassError.InvalidSignature)]
	[InlineData(4, AppleWalletPassError.Unknown)]
	[InlineData(-1, AppleWalletPassError.Unknown)]
	[InlineData(99, AppleWalletPassError.Unknown)]
	public void CreateException_ErrorOfPassKit_HasTheMatchingError(long code, AppleWalletPassError error) =>
		Assert.Equal(error, AppleWalletResult.CreateException("PKPassKitErrorDomain", code, "text", null).Error);

	[Fact]
	public void CreateException_SameCodeOfAnotherDomain_IsUnknown() =>
		Assert.Equal(AppleWalletPassError.Unknown, AppleWalletResult.CreateException("NSCocoaErrorDomain", 3, "text", null).Error);

	[Fact]
	public void CreateException_ErrorOfPassKit_IsInTheMessage() =>
		Assert.EndsWith(
			"(PKPassKitErrorDomain 1: No data supplied)",
			AppleWalletResult.CreateException("PKPassKitErrorDomain", 1, "No data supplied", null).Message,
			StringComparison.Ordinal);

	[Fact]
	public void CreateException_PassKitNamesTheCause_HasTheCauseInPlaceOfTheGeneralText() =>
		Assert.EndsWith(
			"(PKPassKitErrorDomain 1: Signature is missing)",
			AppleWalletResult.CreateException("PKPassKitErrorDomain", 1, "The pass cannot be read because it isn’t valid.", "Signature is missing").Message,
			StringComparison.Ordinal);

	[Fact]
	public void CreateException_NoErrorFromPassKit_IsUnknown() =>
		Assert.Equal(AppleWalletPassError.Unknown, AppleWalletResult.CreateException(null, 0, null, null).Error);

	[Fact]
	public void CreateFailure_Exception_IsUnknownAndNamesTheCause()
	{
		var cause = new TimeoutException("No answer");

		var exception = AppleWalletResult.CreateFailure(cause);

		Assert.Equal(AppleWalletPassError.Unknown, exception.Error);
		Assert.Same(cause, exception.InnerException);
		Assert.EndsWith("(TimeoutException: No answer)", exception.Message, StringComparison.Ordinal);
	}
}
