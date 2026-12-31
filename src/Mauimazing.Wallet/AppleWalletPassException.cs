namespace Mauimazing.Wallet;

/// <summary>
/// The exception that is thrown when Apple Wallet can't take a pass.
/// </summary>
/// <remarks>
/// <see cref="Error"/> tells you why. A user who closes the sheet without adding the pass doesn't cause this exception
/// but an <see cref="OperationCanceledException"/>.
/// </remarks>
public sealed class AppleWalletPassException : Exception
{
	/// <summary>
	/// Initializes a new instance of the <see cref="AppleWalletPassException"/> class.
	/// </summary>
	public AppleWalletPassException()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="AppleWalletPassException"/> class with an error message.
	/// </summary>
	/// <param name="message">The message that describes the error.</param>
	public AppleWalletPassException(string? message)
		: base(message)
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="AppleWalletPassException"/> class with an error message and the
	/// exception that caused it.
	/// </summary>
	/// <param name="message">The message that describes the error.</param>
	/// <param name="innerException">The exception that caused this exception, or <see langword="null"/>.</param>
	public AppleWalletPassException(string? message, Exception? innerException)
		: base(message, innerException)
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="AppleWalletPassException"/> class with the reason of the failure and
	/// an error message.
	/// </summary>
	/// <param name="error">The reason Apple Wallet couldn't take the pass.</param>
	/// <param name="message">The message that describes the error.</param>
	public AppleWalletPassException(AppleWalletPassError error, string? message)
		: base(message)
	{
		Error = error;
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="AppleWalletPassException"/> class with the reason of the failure, an
	/// error message and the exception that caused it.
	/// </summary>
	/// <param name="error">The reason Apple Wallet couldn't take the pass.</param>
	/// <param name="message">The message that describes the error.</param>
	/// <param name="innerException">The exception that caused this exception, or <see langword="null"/>.</param>
	public AppleWalletPassException(AppleWalletPassError error, string? message, Exception? innerException)
		: base(message, innerException)
	{
		Error = error;
	}

	/// <summary>
	/// Gets the reason Apple Wallet couldn't take the pass.
	/// </summary>
	public AppleWalletPassError Error { get; }
}
