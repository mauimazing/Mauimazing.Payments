namespace Mauimazing.Payments.Tests;

public sealed class GooglePayButtonOptionsTests
{
	private static readonly PaymentMerchant _merchant = new("Example Shop", "DE", [PaymentNetwork.Visa])
	{
		GooglePay = new GooglePaySettings(GooglePayEnvironment.Test, "example"),
	};

	[Fact]
	public void Create_ButtonWithMerchant_HasTheCardMethodOfTheMerchant()
	{
		var options = GooglePayButtonOptions.Create(new PayButton { Merchant = _merchant }, isDarkTheme: false);

		Assert.NotNull(options);
		JsonAssert.Equal(
			"""
			[
			  {
			    "type": "CARD",
			    "parameters": {
			      "allowedAuthMethods": ["PAN_ONLY", "CRYPTOGRAM_3DS"],
			      "allowedCardNetworks": ["VISA"]
			    }
			  }
			]
			""",
			options.AllowedPaymentMethods);
	}

	[Theory]
	[InlineData(PayButtonLabel.Plain, 8)]
	[InlineData(PayButtonLabel.Buy, 1)]
	[InlineData(PayButtonLabel.Book, 2)]
	[InlineData(PayButtonLabel.Checkout, 3)]
	[InlineData(PayButtonLabel.Donate, 4)]
	[InlineData(PayButtonLabel.Order, 5)]
	[InlineData(PayButtonLabel.Subscribe, 7)]
	public void Create_Label_GivesTheButtonTypeOfGoogle(PayButtonLabel label, int expected)
	{
		var options = GooglePayButtonOptions.Create(new PayButton { Merchant = _merchant, Label = label }, isDarkTheme: false);

		Assert.Equal(expected, options?.ButtonType);
	}

	[Theory]
	[InlineData(PayButtonAppearance.Dark, false, 1)]
	[InlineData(PayButtonAppearance.Dark, true, 1)]
	[InlineData(PayButtonAppearance.Light, false, 2)]
	[InlineData(PayButtonAppearance.Light, true, 2)]
	[InlineData(PayButtonAppearance.Automatic, false, 1)]
	[InlineData(PayButtonAppearance.Automatic, true, 2)]
	public void Create_Appearance_GivesTheButtonThemeThatContrastsWithTheApp(PayButtonAppearance appearance, bool isDarkTheme, int expected)
	{
		var options = GooglePayButtonOptions.Create(new PayButton { Merchant = _merchant, Appearance = appearance }, isDarkTheme);

		Assert.Equal(expected, options?.ButtonTheme);
	}

	[Theory]
	[InlineData(-1, 100)]
	[InlineData(-20, 100)]
	[InlineData(0, 0)]
	[InlineData(12, 12)]
	public void Create_CornerRadius_KeepsItOrTakesTheDefaultOfGoogle(int cornerRadius, int expected)
	{
		var options = GooglePayButtonOptions.Create(new PayButton { Merchant = _merchant, CornerRadius = cornerRadius }, isDarkTheme: false);

		Assert.Equal(expected, options?.CornerRadius);
	}

	[Fact]
	public void Create_ButtonWithoutMerchant_ReturnsNull() =>
		Assert.Null(GooglePayButtonOptions.Create(new PayButton(), isDarkTheme: false));

	[Fact]
	public void Create_MerchantWithoutGooglePaySettings_ReturnsNull()
	{
		var merchant = new PaymentMerchant("Example Shop", "DE", [PaymentNetwork.Visa]);

		Assert.Null(GooglePayButtonOptions.Create(new PayButton { Merchant = merchant }, isDarkTheme: false));
	}

	[Fact]
	public void Create_MerchantWithNetworksThatGoogleDoesNotKnow_ReturnsNull()
	{
		var merchant = new PaymentMerchant("Example Shop", "DE", [PaymentNetwork.Girocard]) { GooglePay = _merchant.GooglePay };

		Assert.Null(GooglePayButtonOptions.Create(new PayButton { Merchant = merchant }, isDarkTheme: false));
	}
}
