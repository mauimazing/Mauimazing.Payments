namespace Mauimazing.Payments.Tests;

public sealed class GooglePayResultTests
{
	[Fact]
	public void ReadToken_PaymentDataOfGoogle_ReturnsTheTokenWithNetworkAndDescription()
	{
		var token = GooglePayResult.ReadToken(
			"""
			{
			  "apiVersion": 2,
			  "apiVersionMinor": 0,
			  "paymentMethodData": {
			    "type": "CARD",
			    "description": "Visa •••• 1234",
			    "info": { "cardNetwork": "VISA", "cardDetails": "1234" },
			    "tokenizationData": { "type": "PAYMENT_GATEWAY", "token": "examplePaymentMethodToken" }
			  }
			}
			""");

		Assert.Equal(PaymentProvider.GooglePay, token.Provider);
		Assert.Equal("examplePaymentMethodToken", token.Data);
		Assert.Equal("VISA", token.Network);
		Assert.Equal("Visa •••• 1234", token.Description);
		Assert.Null(token.TransactionId);
	}

	[Fact]
	public void ReadToken_TokenThatIsJsonText_ReturnsItAsGoogleSentIt()
	{
		var token = GooglePayResult.ReadToken(
			"""
			{ "paymentMethodData": { "tokenizationData": { "type": "PAYMENT_GATEWAY", "token": "{\"signature\":\"MEUCIQ\",\"protocolVersion\":\"ECv2\"}" } } }
			""");

		Assert.Equal("{\"signature\":\"MEUCIQ\",\"protocolVersion\":\"ECv2\"}", token.Data);
	}

	[Fact]
	public void ReadToken_PaymentDataWithoutCardDetails_LeavesNetworkAndDescriptionNull()
	{
		var token = GooglePayResult.ReadToken(
			"""
			{ "paymentMethodData": { "description": "", "info": { "cardNetwork": null }, "tokenizationData": { "token": "token" } } }
			""");

		Assert.Equal("token", token.Data);
		Assert.Null(token.Network);
		Assert.Null(token.Description);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("not json")]
	[InlineData("[]")]
	[InlineData("{}")]
	[InlineData("{ \"paymentMethodData\": { \"tokenizationData\": { } } }")]
	[InlineData("{ \"paymentMethodData\": { \"tokenizationData\": { \"token\": \"\" } } }")]
	[InlineData("{ \"paymentMethodData\": { \"tokenizationData\": { \"token\": 5 } } }")]
	[InlineData("{ \"paymentMethodData\": \"CARD\" }")]
	public void ReadToken_PaymentDataWithoutAToken_ThrowsUnknownError(string? json)
	{
		var exception = Assert.Throws<PaymentSheetException>(() => GooglePayResult.ReadToken(json));

		Assert.Equal(PaymentSheetError.Unknown, exception.Error);
	}
}
