namespace Mauimazing.Payments.Tests;

public sealed class PaymentItemTests
{
	[Fact]
	public void Constructor_LabelAndAmount_SetsThem()
	{
		var item = new PaymentItem("T-shirt", 19.99m);

		Assert.Equal("T-shirt", item.Label);
		Assert.Equal(19.99m, item.Amount);
	}

	[Fact]
	public void Constructor_NegativeAmount_IsAccepted() =>
		Assert.Equal(-5m, new PaymentItem("Discount", -5m).Amount);

	[Fact]
	public void Constructor_NullLabel_Throws() =>
		Assert.Throws<ArgumentNullException>("label", () => new PaymentItem(null!, 1m));

	[Theory]
	[InlineData("")]
	[InlineData("  ")]
	public void Constructor_EmptyLabel_Throws(string value) =>
		Assert.Throws<ArgumentException>("label", () => new PaymentItem(value, 1m));
}
