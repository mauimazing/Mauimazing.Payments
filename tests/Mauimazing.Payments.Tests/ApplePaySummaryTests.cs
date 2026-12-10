using System.Globalization;

namespace Mauimazing.Payments.Tests;

public sealed class ApplePaySummaryTests
{
	private static readonly PaymentMerchant _merchant = new("Example Shop", "DE", [PaymentNetwork.Visa])
	{
		ApplePay = new ApplePaySettings("merchant.com.example.shop"),
	};

	[Fact]
	public void Create_RequestWithLineItems_ListsThemInOrderAndThenTheTotalWithTheNameOfTheMerchant()
	{
		var request = new PaymentRequest(_merchant, "EUR", 24.99m)
		{
			Items = [new PaymentItem("T-shirt", 19.99m), new PaymentItem("Shipping", 5.00m)],
		};

		Assert.Equal(
			[("T-shirt", "19.99"), ("Shipping", "5.00"), ("Example Shop", "24.99")],
			ApplePaySummary.Create(request));
	}

	[Fact]
	public void Create_RequestWithoutLineItems_HasOnlyTheTotal() =>
		Assert.Equal([("Example Shop", "24.99")], ApplePaySummary.Create(new PaymentRequest(_merchant, "EUR", 24.99m)));

	[Fact]
	public void Create_TotalThatDiffersFromTheSumOfTheLineItems_KeepsTheTotalOfTheRequest()
	{
		var request = new PaymentRequest(_merchant, "EUR", 10m) { Items = [new PaymentItem("T-shirt", 19.99m)] };

		Assert.Equal(("Example Shop", "10"), ApplePaySummary.Create(request)[^1]);
	}

	[Theory]
	[InlineData("-5", "-5")]
	[InlineData("0", "0")]
	[InlineData("1.234", "1.234")]
	[InlineData("1234567.5", "1234567.5")]
	[InlineData("0.0000001", "0.0000001")]
	public void Create_Amount_IsWrittenWithoutGroupingOrExponent(string amount, string expected)
	{
		var request = new PaymentRequest(_merchant, "KWD", 1m)
		{
			Items = [new PaymentItem("Item", decimal.Parse(amount, CultureInfo.InvariantCulture))],
		};

		Assert.Equal(("Item", expected), ApplePaySummary.Create(request)[0]);
	}

	[Fact]
	public void Create_UnderACultureWithADecimalComma_StillUsesAPoint()
	{
		var culture = CultureInfo.CurrentCulture;
		CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");

		try
		{
			Assert.Equal(("Example Shop", "1234.5"), ApplePaySummary.Create(new PaymentRequest(_merchant, "EUR", 1234.5m))[0]);
		}
		finally
		{
			CultureInfo.CurrentCulture = culture;
		}
	}
}
