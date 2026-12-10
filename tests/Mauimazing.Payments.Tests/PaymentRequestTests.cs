namespace Mauimazing.Payments.Tests;

public sealed class PaymentRequestTests
{
	private static readonly PaymentMerchant _merchant = new("Example Shop", "DE", [PaymentNetwork.Visa]);

	[Fact]
	public void Constructor_ValidArguments_SetsMembersAndHasNoItems()
	{
		var request = new PaymentRequest(_merchant, "EUR", 24.99m);

		Assert.Same(_merchant, request.Merchant);
		Assert.Equal("EUR", request.CurrencyCode);
		Assert.Equal(24.99m, request.Total);
		Assert.Empty(request.Items);
	}

	[Fact]
	public void Constructor_NullMerchant_Throws() =>
		Assert.Throws<ArgumentNullException>("merchant", () => new PaymentRequest(null!, "EUR", 1m));

	[Fact]
	public void Constructor_NullCurrencyCode_Throws() =>
		Assert.Throws<ArgumentNullException>("currencyCode", () => new PaymentRequest(_merchant, null!, 1m));

	[Theory]
	[InlineData("")]
	[InlineData("EU")]
	[InlineData("EURO")]
	[InlineData("EU1")]
	[InlineData("€€€")]
	public void Constructor_CurrencyCodeNotThreeLetters_Throws(string value) =>
		Assert.Throws<ArgumentException>("currencyCode", () => new PaymentRequest(_merchant, value, 1m));

	[Fact]
	public void Constructor_LowercaseCurrencyCode_StoresUppercase() =>
		Assert.Equal("EUR", new PaymentRequest(_merchant, "eur", 1m).CurrencyCode);

	[Fact]
	public void Constructor_NegativeTotal_Throws() =>
		Assert.Throws<ArgumentOutOfRangeException>("total", () => new PaymentRequest(_merchant, "EUR", -0.01m));

	[Fact]
	public void Constructor_TotalOfZero_IsAccepted() =>
		Assert.Equal(0m, new PaymentRequest(_merchant, "EUR", 0m).Total);

	[Fact]
	public void Items_Set_KeepsTheirOrder()
	{
		var shirt = new PaymentItem("T-shirt", 19.99m);
		var shipping = new PaymentItem("Shipping", 5m);

		var request = new PaymentRequest(_merchant, "EUR", 24.99m) { Items = [shirt, shipping] };

		Assert.Equal([shirt, shipping], request.Items);
	}

	[Fact]
	public void Items_Null_Throws() =>
		Assert.Throws<ArgumentNullException>(() => new PaymentRequest(_merchant, "EUR", 1m) { Items = null! });

	[Fact]
	public void Items_WithNullItem_Throws() =>
		Assert.Throws<ArgumentException>(() => new PaymentRequest(_merchant, "EUR", 1m) { Items = [new PaymentItem("T-shirt", 1m), null!] });

	[Fact]
	public void Items_ChangedAfterwards_KeepsItsOwnCopy()
	{
		var items = new List<PaymentItem> { new("T-shirt", 1m) };
		var request = new PaymentRequest(_merchant, "EUR", 1m) { Items = items };

		items.Add(new PaymentItem("Shipping", 5m));

		Assert.Single(request.Items);
	}
}
