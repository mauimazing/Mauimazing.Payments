namespace Mauimazing.Payments;

/// <summary>
/// The exception that is thrown when a provider can't show its payment sheet or can't complete a payment in it.
/// </summary>
/// <remarks>
/// <see cref="Error"/> tells you why the payment sheet failed. A user who closes the sheet without confirming doesn't
/// cause this exception but an <see cref="OperationCanceledException"/>.
/// </remarks>
public sealed class PaymentSheetException : Exception
{
	/// <summary>
	/// Initializes a new instance of the <see cref="PaymentSheetException"/> class.
	/// </summary>
	public PaymentSheetException()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="PaymentSheetException"/> class with an error message.
	/// </summary>
	/// <param name="message">The message that describes the error.</param>
	public PaymentSheetException(string? message)
		: base(message)
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="PaymentSheetException"/> class with an error message and the
	/// exception that caused it.
	/// </summary>
	/// <param name="message">The message that describes the error.</param>
	/// <param name="innerException">The exception that caused this exception, or <see langword="null"/>.</param>
	public PaymentSheetException(string? message, Exception? innerException)
		: base(message, innerException)
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="PaymentSheetException"/> class with the reason of the failure and
	/// an error message.
	/// </summary>
	/// <param name="error">The reason the payment sheet failed.</param>
	/// <param name="message">The message that describes the error.</param>
	public PaymentSheetException(PaymentSheetError error, string? message)
		: base(message)
	{
		Error = error;
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="PaymentSheetException"/> class with the reason of the failure, an
	/// error message and the exception that caused it.
	/// </summary>
	/// <param name="error">The reason the payment sheet failed.</param>
	/// <param name="message">The message that describes the error.</param>
	/// <param name="innerException">The exception that caused this exception, or <see langword="null"/>.</param>
	public PaymentSheetException(PaymentSheetError error, string? message, Exception? innerException)
		: base(message, innerException)
	{
		Error = error;
	}

	/// <summary>
	/// Gets the reason the payment sheet failed.
	/// </summary>
	public PaymentSheetError Error { get; }
}
