namespace Mauimazing.Wallet.Tests;

public sealed class GoogleWalletPassExceptionTests
{
	[Fact]
	public void Constructor_WithoutError_HasUnknownError()
	{
		Assert.Equal(GoogleWalletPassError.Unknown, new GoogleWalletPassException().Error);
		Assert.Equal(GoogleWalletPassError.Unknown, new GoogleWalletPassException("message").Error);
		Assert.Equal(GoogleWalletPassError.Unknown, new GoogleWalletPassException("message", new InvalidOperationException()).Error);
	}

	[Fact]
	public void Constructor_WithMessageAndInnerException_SetsThem()
	{
		var innerException = new InvalidOperationException();

		var exception = new GoogleWalletPassException("message", innerException);

		Assert.Equal("message", exception.Message);
		Assert.Same(innerException, exception.InnerException);
	}

	[Fact]
	public void Constructor_WithError_SetsErrorAndMessage()
	{
		var exception = new GoogleWalletPassException(GoogleWalletPassError.SaveFailed, "message");

		Assert.Equal(GoogleWalletPassError.SaveFailed, exception.Error);
		Assert.Equal("message", exception.Message);
		Assert.Null(exception.InnerException);
	}

	[Fact]
	public void Constructor_WithErrorAndInnerException_SetsAll()
	{
		var innerException = new InvalidOperationException();

		var exception = new GoogleWalletPassException(GoogleWalletPassError.Unavailable, "message", innerException);

		Assert.Equal(GoogleWalletPassError.Unavailable, exception.Error);
		Assert.Equal("message", exception.Message);
		Assert.Same(innerException, exception.InnerException);
	}
}
