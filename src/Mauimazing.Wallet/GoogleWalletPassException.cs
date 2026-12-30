namespace Mauimazing.Wallet;

/// <summary>
/// The exception that is thrown when Google Wallet can't save a pass.
/// </summary>
/// <remarks>
/// <see cref="Error"/> tells you why the pass wasn't saved. A user who closes the sheet without adding the pass doesn't
/// cause this exception but an <see cref="OperationCanceledException"/>.
/// </remarks>
public sealed class GoogleWalletPassException : Exception
{
	/// <summary>
	/// Initializes a new instance of the <see cref="GoogleWalletPassException"/> class.
	/// </summary>
	public GoogleWalletPassException()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="GoogleWalletPassException"/> class with an error message.
	/// </summary>
	/// <param name="message">The message that describes the error.</param>
	public GoogleWalletPassException(string? message)
		: base(message)
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="GoogleWalletPassException"/> class with an error message and the
	/// exception that caused it.
	/// </summary>
	/// <param name="message">The message that describes the error.</param>
	/// <param name="innerException">The exception that caused this exception, or <see langword="null"/>.</param>
	public GoogleWalletPassException(string? message, Exception? innerException)
		: base(message, innerException)
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="GoogleWalletPassException"/> class with the reason of the failure and
	/// an error message.
	/// </summary>
	/// <param name="error">The reason the pass wasn't saved.</param>
	/// <param name="message">The message that describes the error.</param>
	public GoogleWalletPassException(GoogleWalletPassError error, string? message)
		: base(message)
	{
		Error = error;
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="GoogleWalletPassException"/> class with the reason of the failure, an
	/// error message and the exception that caused it.
	/// </summary>
	/// <param name="error">The reason the pass wasn't saved.</param>
	/// <param name="message">The message that describes the error.</param>
	/// <param name="innerException">The exception that caused this exception, or <see langword="null"/>.</param>
	public GoogleWalletPassException(GoogleWalletPassError error, string? message, Exception? innerException)
		: base(message, innerException)
	{
		Error = error;
	}

	/// <summary>
	/// Gets the reason the pass wasn't saved.
	/// </summary>
	public GoogleWalletPassError Error { get; }
}
