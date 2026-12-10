namespace Mauimazing.Payments.Tests;

public sealed class GooglePayErrorTests
{
	[Theory]
	[InlineData(10)]
	[InlineData(404)]
	[InlineData(405)]
	[InlineData(412)]
	[InlineData(414)]
	[InlineData(415)]
	public void CreateException_SetupOrMerchantError_IsInvalidConfiguration(int statusCode) =>
		Assert.Equal(PaymentSheetError.InvalidConfiguration, Assert.IsType<PaymentSheetException>(GooglePayError.CreateException(statusCode, "message")).Error);

	[Theory]
	[InlineData(1)]
	[InlineData(2)]
	[InlineData(3)]
	[InlineData(7)]
	[InlineData(8)]
	[InlineData(9)]
	[InlineData(15)]
	[InlineData(17)]
	[InlineData(402)]
	public void CreateException_ServiceOrNetworkError_IsUnavailable(int statusCode) =>
		Assert.Equal(PaymentSheetError.Unavailable, Assert.IsType<PaymentSheetException>(GooglePayError.CreateException(statusCode, "message")).Error);

	[Theory]
	[InlineData(13)]
	[InlineData(409)]
	[InlineData(410)]
	[InlineData(411)]
	[InlineData(413)]
	[InlineData(-1)]
	[InlineData(9999)]
	public void CreateException_AnyOtherError_IsUnknown(int statusCode) =>
		Assert.Equal(PaymentSheetError.Unknown, Assert.IsType<PaymentSheetException>(GooglePayError.CreateException(statusCode, "message")).Error);

	[Theory]
	[InlineData(16)]
	[InlineData(416)]
	public void CreateException_SheetClosedByTheUser_IsOperationCanceledException(int statusCode) =>
		Assert.IsType<OperationCanceledException>(GooglePayError.CreateException(statusCode, null));

	[Fact]
	public void CreateException_WithStatusMessage_AddsCodeAndMessageToTheMessage()
	{
		var exception = GooglePayError.CreateException(10, " The merchant is not enabled for Google Pay ");

		Assert.EndsWith("(status 10: The merchant is not enabled for Google Pay)", exception.Message, StringComparison.Ordinal);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("  ")]
	public void CreateException_WithoutStatusMessage_AddsOnlyTheCodeToTheMessage(string? statusMessage)
	{
		var exception = GooglePayError.CreateException(7, statusMessage);

		Assert.EndsWith("(status 7)", exception.Message, StringComparison.Ordinal);
	}

	[Fact]
	public void CreateException_WithInnerException_KeepsIt()
	{
		var innerException = new InvalidOperationException();

		Assert.Same(innerException, GooglePayError.CreateException(8, "message", innerException).InnerException);
		Assert.Same(innerException, GooglePayError.CreateException(16, "message", innerException).InnerException);
	}
}
