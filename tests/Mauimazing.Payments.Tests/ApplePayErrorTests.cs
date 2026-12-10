namespace Mauimazing.Payments.Tests;

public sealed class ApplePayErrorTests
{
	[Fact]
	public void CreateNotShownException_SheetThatAppleDidNotShow_IsInvalidConfigurationAndNamesTheMerchantIdentifier()
	{
		var exception = ApplePayError.CreateNotShownException("merchant.com.example.shop");

		Assert.Equal(PaymentSheetError.InvalidConfiguration, exception.Error);
		Assert.Contains("'merchant.com.example.shop'", exception.Message, StringComparison.Ordinal);
	}

	[Fact]
	public void CreateException_RequestThatPassKitRejects_IsInvalidConfiguration() =>
		Assert.Equal(
			PaymentSheetError.InvalidConfiguration,
			ApplePayError.CreateException("NSInvalidArgumentException", "Invalid in-app payment request.").Error);

	[Theory]
	[InlineData("NSInternalInconsistencyException")]
	[InlineData("NSGenericException")]
	[InlineData("NSRangeException")]
	[InlineData("nsinvalidargumentexception")]
	[InlineData("")]
	[InlineData(null)]
	public void CreateException_AnyOtherObjectiveCException_IsUnknown(string? name) =>
		Assert.Equal(PaymentSheetError.Unknown, ApplePayError.CreateException(name, "reason").Error);

	[Fact]
	public void CreateException_WithNameAndReason_AddsBothToTheMessage()
	{
		var exception = ApplePayError.CreateException("NSInvalidArgumentException", " Invalid in-app payment request. ");

		Assert.EndsWith("(NSInvalidArgumentException: Invalid in-app payment request.)", exception.Message, StringComparison.Ordinal);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("  ")]
	public void CreateException_WithoutReason_AddsOnlyTheNameToTheMessage(string? reason)
	{
		var exception = ApplePayError.CreateException("NSGenericException", reason);

		Assert.EndsWith("(NSGenericException)", exception.Message, StringComparison.Ordinal);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	public void CreateException_WithoutName_AddsOnlyTheReasonToTheMessage(string? name)
	{
		var exception = ApplePayError.CreateException(name, "The request is not valid.");

		Assert.EndsWith("(The request is not valid.)", exception.Message, StringComparison.Ordinal);
	}

	[Fact]
	public void CreateException_WithoutNameAndReason_HasNoDetail() =>
		Assert.DoesNotContain("(", ApplePayError.CreateException(null, null).Message, StringComparison.Ordinal);

	[Fact]
	public void CreateException_WithInnerException_KeepsIt()
	{
		var innerException = new InvalidOperationException();

		Assert.Same(innerException, ApplePayError.CreateException("NSInvalidArgumentException", "reason", innerException).InnerException);
		Assert.Same(innerException, ApplePayError.CreateException("NSGenericException", "reason", innerException).InnerException);
	}
}
