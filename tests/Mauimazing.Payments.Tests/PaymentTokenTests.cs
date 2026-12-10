namespace Mauimazing.Payments.Tests;

public sealed class PaymentTokenTests
{
	[Fact]
	public void Constructor_ProviderAndData_LeavesTheRestNull()
	{
		var token = new PaymentToken(PaymentProvider.GooglePay, "examplePaymentMethodToken");

		Assert.Equal(PaymentProvider.GooglePay, token.Provider);
		Assert.Equal("examplePaymentMethodToken", token.Data);
		Assert.Null(token.TransactionId);
		Assert.Null(token.Network);
		Assert.Null(token.Description);
	}

	[Fact]
	public void Constructor_AllArguments_SetsThem()
	{
		var token = new PaymentToken(PaymentProvider.ApplePay, "{}", "transaction", "Visa", "Visa 1234");

		Assert.Equal(PaymentProvider.ApplePay, token.Provider);
		Assert.Equal("{}", token.Data);
		Assert.Equal("transaction", token.TransactionId);
		Assert.Equal("Visa", token.Network);
		Assert.Equal("Visa 1234", token.Description);
	}

	[Fact]
	public void Constructor_EmptyData_IsAccepted() =>
		Assert.Equal(string.Empty, new PaymentToken(PaymentProvider.ApplePay, string.Empty).Data);

	[Fact]
	public void Constructor_NullData_Throws() =>
		Assert.Throws<ArgumentNullException>("data", () => new PaymentToken(PaymentProvider.GooglePay, null!));

	[Fact]
	public void Constructor_UndefinedProvider_Throws() =>
		Assert.Throws<ArgumentOutOfRangeException>("provider", () => new PaymentToken((PaymentProvider)7, "data"));
}
