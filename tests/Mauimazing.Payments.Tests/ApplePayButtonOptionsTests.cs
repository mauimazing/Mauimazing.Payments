namespace Mauimazing.Payments.Tests;

public sealed class ApplePayButtonOptionsTests
{
	[Theory]
	[InlineData(PayButtonLabel.Plain, 0)]
	[InlineData(PayButtonLabel.Buy, 1)]
	[InlineData(PayButtonLabel.Donate, 4)]
	[InlineData(PayButtonLabel.Checkout, 5)]
	[InlineData(PayButtonLabel.Book, 6)]
	[InlineData(PayButtonLabel.Subscribe, 7)]
	[InlineData(PayButtonLabel.Order, 11)]
	public void Create_Label_GivesTheButtonTypeOfApple(PayButtonLabel label, int expected)
	{
		var options = ApplePayButtonOptions.Create(new PayButton { Label = label });

		Assert.Equal(expected, options.ButtonType);
	}

	[Theory]
	[InlineData(PayButtonAppearance.Light, 0)]
	[InlineData(PayButtonAppearance.Dark, 2)]
	[InlineData(PayButtonAppearance.Automatic, 3)]
	public void Create_Appearance_GivesTheButtonStyleOfApple(PayButtonAppearance appearance, int expected)
	{
		var options = ApplePayButtonOptions.Create(new PayButton { Appearance = appearance });

		Assert.Equal(expected, options.ButtonStyle);
	}

	[Theory]
	[InlineData(-1, null)]
	[InlineData(-20, null)]
	[InlineData(0, 0)]
	[InlineData(12, 12)]
	public void Create_CornerRadius_KeepsItOrLeavesItToApple(int cornerRadius, int? expected)
	{
		var options = ApplePayButtonOptions.Create(new PayButton { CornerRadius = cornerRadius });

		Assert.Equal(expected, options.CornerRadius);
	}

	[Theory]
	[InlineData(PayButtonLabel.Buy, 140, 30, 165)]
	[InlineData(PayButtonLabel.Checkout, 140, 48, 264)]
	[InlineData(PayButtonLabel.Subscribe, 140, 60, 330)]
	[InlineData(PayButtonLabel.Plain, 100, 30, 100)]
	[InlineData(PayButtonLabel.Plain, 100, 48, 160)]
	public void GetSize_Height_GivesTheWordingRoomInProportion(PayButtonLabel label, double width, double height, double expected)
	{
		var options = ApplePayButtonOptions.Create(new PayButton { Label = label });

		Assert.Equal(new Size(expected, height), options.GetSize(new Size(width, height), double.PositiveInfinity));
	}

	[Theory]
	[InlineData(140, 48, 200, 200)]
	[InlineData(140, 48, 120, 140)]
	[InlineData(300, 48, 400, 300)]
	[InlineData(140, 20, 400, 140)]
	public void GetSize_MaximumWidth_LimitsTheGrowthAndNeverShrinksTheButton(double width, double height, double maximumWidth, double expected)
	{
		var options = ApplePayButtonOptions.Create(new PayButton { Label = PayButtonLabel.Buy });

		Assert.Equal(new Size(expected, height), options.GetSize(new Size(width, height), maximumWidth));
	}

	[Fact]
	public void Create_ButtonWithoutMerchant_GivesTheSameOptionsAsWithOne()
	{
		var merchant = new PaymentMerchant("Example Shop", "DE", [PaymentNetwork.Visa])
		{
			ApplePay = new ApplePaySettings("merchant.com.example.shop"),
		};

		var options = ApplePayButtonOptions.Create(new PayButton { Label = PayButtonLabel.Buy });

		Assert.Equal(ApplePayButtonOptions.Create(new PayButton { Label = PayButtonLabel.Buy, Merchant = merchant }), options);
	}
}
