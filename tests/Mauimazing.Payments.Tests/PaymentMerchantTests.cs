namespace Mauimazing.Payments.Tests;

public sealed class PaymentMerchantTests
{
	private static readonly PaymentNetwork[] _networks = [PaymentNetwork.Visa, PaymentNetwork.Mastercard];

	[Fact]
	public void Constructor_ValidArguments_SetsMembers()
	{
		var merchant = new PaymentMerchant("Example Shop", "DE", _networks);

		Assert.Equal("Example Shop", merchant.Name);
		Assert.Equal("DE", merchant.CountryCode);
		Assert.True(merchant.Networks.SetEquals(_networks));
		Assert.Null(merchant.ApplePay);
		Assert.Null(merchant.GooglePay);
	}

	[Fact]
	public void Constructor_NullName_Throws() =>
		Assert.Throws<ArgumentNullException>("name", () => new PaymentMerchant(null!, "DE", _networks));

	[Theory]
	[InlineData("")]
	[InlineData("  ")]
	public void Constructor_EmptyName_Throws(string value) =>
		Assert.Throws<ArgumentException>("name", () => new PaymentMerchant(value, "DE", _networks));

	[Fact]
	public void Constructor_NullCountryCode_Throws() =>
		Assert.Throws<ArgumentNullException>("countryCode", () => new PaymentMerchant("Example Shop", null!, _networks));

	[Theory]
	[InlineData("")]
	[InlineData("D")]
	[InlineData("DEU")]
	[InlineData("D1")]
	[InlineData("D ")]
	[InlineData("ÄÖ")]
	public void Constructor_CountryCodeNotTwoLetters_Throws(string value) =>
		Assert.Throws<ArgumentException>("countryCode", () => new PaymentMerchant("Example Shop", value, _networks));

	[Fact]
	public void Constructor_LowercaseCountryCode_StoresUppercase() =>
		Assert.Equal("DE", new PaymentMerchant("Example Shop", "de", _networks).CountryCode);

	[Fact]
	public void Constructor_NullNetworks_Throws() =>
		Assert.Throws<ArgumentNullException>("networks", () => new PaymentMerchant("Example Shop", "DE", null!));

	[Fact]
	public void Constructor_NoNetworks_Throws() =>
		Assert.Throws<ArgumentException>("networks", () => new PaymentMerchant("Example Shop", "DE", []));

	[Fact]
	public void Constructor_UndefinedNetwork_Throws() =>
		Assert.Throws<ArgumentException>("networks", () => new PaymentMerchant("Example Shop", "DE", [PaymentNetwork.Visa, (PaymentNetwork)9999]));

	[Fact]
	public void Constructor_RepeatedNetwork_KeepsOne()
	{
		var merchant = new PaymentMerchant("Example Shop", "DE", [PaymentNetwork.Visa, PaymentNetwork.Visa]);

		Assert.Single(merchant.Networks);
	}

	[Fact]
	public void Constructor_NetworksChangedAfterwards_KeepsItsOwnCopy()
	{
		var networks = new List<PaymentNetwork> { PaymentNetwork.Visa };
		var merchant = new PaymentMerchant("Example Shop", "DE", networks);

		networks.Add(PaymentNetwork.Girocard);

		Assert.True(merchant.Networks.SetEquals([PaymentNetwork.Visa]));
	}

	[Fact]
	public void ApplePay_Set_IsKept()
	{
		var applePay = new ApplePaySettings("merchant.com.example.shop");

		Assert.Same(applePay, new PaymentMerchant("Example Shop", "DE", _networks) { ApplePay = applePay }.ApplePay);
	}

	[Fact]
	public void GooglePay_Set_IsKept()
	{
		var googlePay = new GooglePaySettings(GooglePayEnvironment.Test, "example");

		Assert.Same(googlePay, new PaymentMerchant("Example Shop", "DE", _networks) { GooglePay = googlePay }.GooglePay);
	}
}
