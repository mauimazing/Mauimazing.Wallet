namespace Mauimazing.Wallet.Tests;

public sealed class AppleWalletPassExceptionTests
{
	[Fact]
	public void Constructor_WithoutError_HasUnknownError()
	{
		Assert.Equal(AppleWalletPassError.Unknown, new AppleWalletPassException().Error);
		Assert.Equal(AppleWalletPassError.Unknown, new AppleWalletPassException("message").Error);
		Assert.Equal(AppleWalletPassError.Unknown, new AppleWalletPassException("message", new InvalidOperationException()).Error);
	}

	[Fact]
	public void Constructor_WithMessageAndInnerException_SetsThem()
	{
		var innerException = new InvalidOperationException();

		var exception = new AppleWalletPassException("message", innerException);

		Assert.Equal("message", exception.Message);
		Assert.Same(innerException, exception.InnerException);
	}

	[Fact]
	public void Constructor_WithError_SetsErrorAndMessage()
	{
		var exception = new AppleWalletPassException(AppleWalletPassError.InvalidSignature, "message");

		Assert.Equal(AppleWalletPassError.InvalidSignature, exception.Error);
		Assert.Equal("message", exception.Message);
		Assert.Null(exception.InnerException);
	}

	[Fact]
	public void Constructor_WithErrorAndInnerException_SetsAll()
	{
		var innerException = new InvalidOperationException();

		var exception = new AppleWalletPassException(AppleWalletPassError.InvalidData, "message", innerException);

		Assert.Equal(AppleWalletPassError.InvalidData, exception.Error);
		Assert.Equal("message", exception.Message);
		Assert.Same(innerException, exception.InnerException);
	}
}
