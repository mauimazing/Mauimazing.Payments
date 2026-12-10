using System.Text;

namespace Mauimazing.Payments.Tests;

public sealed class ApplePayResultTests
{
	private const string PaymentDataJson = """{"version":"EC_v1","data":"3q2+7w==","signature":"MIAGCSqGSIb3DQEHAqCA","header":{"ephemeralPublicKey":"MFkwEwYH","publicKeyHash":"tqYV+tmG9aMh","transactionId":"3fa8cf"}}""";

	[Fact]
	public void CreateToken_PaymentOfApplePay_NamesApplePayAndCarriesThePaymentDataAsJsonText()
	{
		var token = ApplePayResult.CreateToken(Encoding.UTF8.GetBytes(PaymentDataJson), "3FA8CF", "Visa", "Visa 1234");

		Assert.Equal(PaymentProvider.ApplePay, token.Provider);
		Assert.Equal(PaymentDataJson, token.Data);
		Assert.Equal("3FA8CF", token.TransactionId);
		Assert.Equal("Visa", token.Network);
		Assert.Equal("Visa 1234", token.Description);
	}

	[Fact]
	public void CreateToken_PaymentDataWithCharactersOutsideAscii_ReadsItAsUtf8() =>
		Assert.Equal("{\"name\":\"Café Zoë\"}", ApplePayResult.CreateToken(Encoding.UTF8.GetBytes("{\"name\":\"Café Zoë\"}"), null, null, null).Data);

	[Fact]
	public void CreateToken_EmptyPaymentData_HasEmptyData() =>
		Assert.Equal(string.Empty, ApplePayResult.CreateToken([], "Simulated Identifier", "Visa", "Simulated Instrument").Data);

	[Fact]
	public void CreateToken_NoPaymentData_HasEmptyData() =>
		Assert.Equal(string.Empty, ApplePayResult.CreateToken(null, "3FA8CF", "Visa", "Visa 1234").Data);

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("  ")]
	public void CreateToken_ValueThatAppleLeftOut_IsNull(string? value)
	{
		var token = ApplePayResult.CreateToken(Encoding.UTF8.GetBytes(PaymentDataJson), value, value, value);

		Assert.Null(token.TransactionId);
		Assert.Null(token.Network);
		Assert.Null(token.Description);
	}
}
