namespace Mauimazing.Payments.Tests;

public sealed class ApplePaySettingsTests
{
	[Fact]
	public void Constructor_MerchantIdentifier_SetsIt() =>
		Assert.Equal("merchant.com.example.shop", new ApplePaySettings("merchant.com.example.shop").MerchantIdentifier);

	[Fact]
	public void Constructor_NullMerchantIdentifier_Throws() =>
		Assert.Throws<ArgumentNullException>("merchantIdentifier", () => new ApplePaySettings(null!));

	[Theory]
	[InlineData("")]
	[InlineData("  ")]
	public void Constructor_EmptyMerchantIdentifier_Throws(string value) =>
		Assert.Throws<ArgumentException>("merchantIdentifier", () => new ApplePaySettings(value));
}
