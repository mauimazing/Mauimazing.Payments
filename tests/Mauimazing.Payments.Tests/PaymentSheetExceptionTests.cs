namespace Mauimazing.Payments.Tests;

public sealed class PaymentSheetExceptionTests
{
	[Fact]
	public void Constructor_WithoutError_HasUnknownError()
	{
		Assert.Equal(PaymentSheetError.Unknown, new PaymentSheetException().Error);
		Assert.Equal(PaymentSheetError.Unknown, new PaymentSheetException("message").Error);
		Assert.Equal(PaymentSheetError.Unknown, new PaymentSheetException("message", new InvalidOperationException()).Error);
	}

	[Fact]
	public void Constructor_WithMessageAndInnerException_SetsThem()
	{
		var innerException = new InvalidOperationException();

		var exception = new PaymentSheetException("message", innerException);

		Assert.Equal("message", exception.Message);
		Assert.Same(innerException, exception.InnerException);
	}

	[Fact]
	public void Constructor_WithError_SetsErrorAndMessage()
	{
		var exception = new PaymentSheetException(PaymentSheetError.InvalidConfiguration, "message");

		Assert.Equal(PaymentSheetError.InvalidConfiguration, exception.Error);
		Assert.Equal("message", exception.Message);
		Assert.Null(exception.InnerException);
	}

	[Fact]
	public void Constructor_WithErrorAndInnerException_SetsAll()
	{
		var innerException = new InvalidOperationException();

		var exception = new PaymentSheetException(PaymentSheetError.Unavailable, "message", innerException);

		Assert.Equal(PaymentSheetError.Unavailable, exception.Error);
		Assert.Equal("message", exception.Message);
		Assert.Same(innerException, exception.InnerException);
	}
}
