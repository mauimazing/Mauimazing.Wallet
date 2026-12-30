namespace Mauimazing.Wallet.Tests;

public sealed class GoogleWalletResultTests
{
	private readonly PassSheetFlow _flow = new(CancellationToken.None);

	[Fact]
	public async Task Deliver_PassesSaved_CompletesTheCall()
	{
		GoogleWalletResult.Deliver(_flow, -1, null);

		await _flow.Completion;
	}

	[Fact]
	public void Deliver_SheetClosedByTheUser_CancelsTheCall()
	{
		GoogleWalletResult.Deliver(_flow, 0, null);

		Assert.True(_flow.Completion.IsCanceled);
	}

	[Theory]
	[InlineData(1, GoogleWalletPassError.Unavailable)]
	[InlineData(2, GoogleWalletPassError.SaveFailed)]
	[InlineData(3, GoogleWalletPassError.Unknown)]
	[InlineData(17, GoogleWalletPassError.Unknown)]
	[InlineData(-2, GoogleWalletPassError.Unknown)]
	public async Task Deliver_AnyOtherResult_EndsTheCallWithTheMatchingError(int resultCode, GoogleWalletPassError error)
	{
		GoogleWalletResult.Deliver(_flow, resultCode, null);

		var exception = await Assert.ThrowsAsync<GoogleWalletPassException>(() => _flow.Completion);
		Assert.Equal(error, exception.Error);
	}

	[Fact]
	public async Task Deliver_ErrorWithMessage_AddsCodeAndMessageToTheMessage()
	{
		GoogleWalletResult.Deliver(_flow, 2, " Invalid JWT signature ");

		var exception = await Assert.ThrowsAsync<GoogleWalletPassException>(() => _flow.Completion);
		Assert.EndsWith("(result 2: Invalid JWT signature)", exception.Message, StringComparison.Ordinal);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("  ")]
	public async Task Deliver_ErrorWithoutMessage_AddsOnlyTheCodeToTheMessage(string? errorMessage)
	{
		GoogleWalletResult.Deliver(_flow, 3, errorMessage);

		var exception = await Assert.ThrowsAsync<GoogleWalletPassException>(() => _flow.Completion);
		Assert.EndsWith("(result 3)", exception.Message, StringComparison.Ordinal);
	}

	[Fact]
	public void CreateShowFailure_Exception_IsUnknownAndNamesTheCause()
	{
		var cause = new TimeoutException("No answer");

		var exception = GoogleWalletResult.CreateShowFailure(cause);

		Assert.Equal(GoogleWalletPassError.Unknown, exception.Error);
		Assert.Same(cause, exception.InnerException);
		Assert.EndsWith("(TimeoutException: No answer)", exception.Message, StringComparison.Ordinal);
	}
}
