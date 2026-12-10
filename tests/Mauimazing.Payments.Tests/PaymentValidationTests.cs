namespace Mauimazing.Payments.Tests;

public sealed class PaymentValidationTests
{
	private static readonly GooglePaySettings _googlePay = new(GooglePayEnvironment.Test, "example");

	private static readonly ApplePaySettings _applePay = new("merchant.com.example.shop");

	[Fact]
	public void CanUse_MerchantWithSettingsAndAKnownNetwork_IsTrue()
	{
		var merchant = new PaymentMerchant("Example Shop", "DE", [PaymentNetwork.Visa, PaymentNetwork.Girocard]) { GooglePay = _googlePay, ApplePay = _applePay };

		Assert.True(PaymentValidation.CanUse(merchant, PaymentProvider.GooglePay));
		Assert.True(PaymentValidation.CanUse(merchant, PaymentProvider.ApplePay));
	}

	[Fact]
	public void CanUse_MerchantWithoutSettingsForTheProvider_IsFalse()
	{
		var merchant = new PaymentMerchant("Example Shop", "DE", [PaymentNetwork.Visa]) { ApplePay = _applePay };

		Assert.False(PaymentValidation.CanUse(merchant, PaymentProvider.GooglePay));
	}

	[Fact]
	public void CanUse_MerchantWhoseNetworksTheProviderDoesNotKnow_IsFalse()
	{
		var merchant = new PaymentMerchant("Example Shop", "DE", [PaymentNetwork.Girocard, PaymentNetwork.Maestro]) { GooglePay = _googlePay, ApplePay = _applePay };

		Assert.False(PaymentValidation.CanUse(merchant, PaymentProvider.GooglePay));
		Assert.True(PaymentValidation.CanUse(merchant, PaymentProvider.ApplePay));
	}

	[Fact]
	public void CanUse_MerchantWhoseNetworksApplePayAddedAfterTheIosVersionOfTheDevice_IsFalse()
	{
		var merchant = new PaymentMerchant("Example Shop", "KR", [PaymentNetwork.TMoney]) { ApplePay = _applePay };

		Assert.False(PaymentValidation.CanUse(merchant, PaymentProvider.ApplePay, new Version(16, 7)));
	}

	[Fact]
	public void CanUse_MerchantWithANetworkThatTheIosVersionOfTheDeviceKnows_IsTrue()
	{
		var merchant = new PaymentMerchant("Example Shop", "KR", [PaymentNetwork.TMoney]) { ApplePay = _applePay };

		Assert.True(PaymentValidation.CanUse(merchant, PaymentProvider.ApplePay, new Version(17, 0)));
	}

	[Fact]
	public void ThrowIfUnusable_UsableRequest_DoesNotThrow()
	{
		var merchant = new PaymentMerchant("Example Shop", "DE", [PaymentNetwork.Visa]) { GooglePay = _googlePay };
		var request = new PaymentRequest(merchant, "EUR", 24.99m) { Items = [new PaymentItem("T-shirt", 19.99m), new PaymentItem("Discount", -5m)] };

		PaymentValidation.ThrowIfUnusable(request, PaymentProvider.GooglePay, "request");
	}

	[Fact]
	public void ThrowIfUnusable_MerchantWithoutSettingsForTheProvider_ThrowsAndNamesTheMember()
	{
		var merchant = new PaymentMerchant("Example Shop", "DE", [PaymentNetwork.Visa]) { ApplePay = _applePay };
		var request = new PaymentRequest(merchant, "EUR", 1m);

		var exception = Assert.Throws<ArgumentException>("request", () => PaymentValidation.ThrowIfUnusable(request, PaymentProvider.GooglePay, "request"));

		Assert.Contains("PaymentMerchant.GooglePay", exception.Message, StringComparison.Ordinal);
	}

	[Fact]
	public void ThrowIfUnusable_MerchantWithoutApplePaySettings_ThrowsAndNamesTheMember()
	{
		var merchant = new PaymentMerchant("Example Shop", "DE", [PaymentNetwork.Visa]) { GooglePay = _googlePay };
		var request = new PaymentRequest(merchant, "EUR", 1m);

		var exception = Assert.Throws<ArgumentException>("request", () => PaymentValidation.ThrowIfUnusable(request, PaymentProvider.ApplePay, "request"));

		Assert.Contains("PaymentMerchant.ApplePay", exception.Message, StringComparison.Ordinal);
	}

	[Fact]
	public void ThrowIfUnusable_MerchantWhoseNetworksTheProviderDoesNotKnow_Throws()
	{
		var merchant = new PaymentMerchant("Example Shop", "DE", [PaymentNetwork.Girocard]) { GooglePay = _googlePay };
		var request = new PaymentRequest(merchant, "EUR", 1m);

		Assert.Throws<ArgumentException>("request", () => PaymentValidation.ThrowIfUnusable(request, PaymentProvider.GooglePay, "request"));
	}

	[Fact]
	public void ThrowIfUnusable_MerchantWhoseNetworksApplePayAddedAfterTheIosVersionOfTheDevice_ThrowsAndNamesTheVersion()
	{
		var merchant = new PaymentMerchant("Example Shop", "KR", [PaymentNetwork.TMoney]) { ApplePay = _applePay };
		var request = new PaymentRequest(merchant, "KRW", 1000m);

		var exception = Assert.Throws<ArgumentException>("request", () => PaymentValidation.ThrowIfUnusable(request, PaymentProvider.ApplePay, "request", new Version(16, 7, 2)));

		Assert.Contains("iOS 16.7", exception.Message, StringComparison.Ordinal);
	}

	[Fact]
	public void ThrowIfUnusable_TotalWithMoreThanTwoDecimalsForGooglePay_Throws()
	{
		var merchant = new PaymentMerchant("Example Shop", "DE", [PaymentNetwork.Visa]) { GooglePay = _googlePay };
		var request = new PaymentRequest(merchant, "KWD", 1.234m);

		Assert.Throws<ArgumentException>("request", () => PaymentValidation.ThrowIfUnusable(request, PaymentProvider.GooglePay, "request"));
	}

	[Fact]
	public void ThrowIfUnusable_ItemWithMoreThanTwoDecimalsForGooglePay_ThrowsAndNamesTheItem()
	{
		var merchant = new PaymentMerchant("Example Shop", "DE", [PaymentNetwork.Visa]) { GooglePay = _googlePay };
		var request = new PaymentRequest(merchant, "KWD", 1m) { Items = [new PaymentItem("Tea", 0.125m)] };

		var exception = Assert.Throws<ArgumentException>("request", () => PaymentValidation.ThrowIfUnusable(request, PaymentProvider.GooglePay, "request"));

		Assert.Contains("Tea", exception.Message, StringComparison.Ordinal);
	}

	[Fact]
	public void ThrowIfUnusable_AmountsWithThreeDecimalsForApplePay_DoesNotThrow()
	{
		var merchant = new PaymentMerchant("Example Shop", "KW", [PaymentNetwork.Visa]) { ApplePay = _applePay };
		var request = new PaymentRequest(merchant, "KWD", 1.234m) { Items = [new PaymentItem("Tea", 0.125m)] };

		PaymentValidation.ThrowIfUnusable(request, PaymentProvider.ApplePay, "request");
	}
}
