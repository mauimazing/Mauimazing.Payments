using System.Globalization;

namespace Mauimazing.Payments.Tests;

public sealed class GooglePayAmountTests
{
	[Theory]
	[InlineData("24.99", "24.99")]
	[InlineData("5", "5.00")]
	[InlineData("0", "0.00")]
	[InlineData("0.5", "0.50")]
	[InlineData("1.230", "1.23")]
	[InlineData("-5", "-5.00")]
	[InlineData("1234567.5", "1234567.50")]
	public void Format_AmountWithAtMostTwoDecimals_HasTwoDecimals(string amount, string expected) =>
		Assert.Equal(expected, GooglePayAmount.Format(decimal.Parse(amount, CultureInfo.InvariantCulture)));

	[Fact]
	public void Format_UnderACultureWithADecimalComma_StillUsesAPoint()
	{
		var culture = CultureInfo.CurrentCulture;
		CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");

		try
		{
			Assert.Equal("1234.50", GooglePayAmount.Format(1234.5m));
		}
		finally
		{
			CultureInfo.CurrentCulture = culture;
		}
	}

	[Fact]
	public void Format_NegativeZero_HasNoSign() =>
		Assert.Equal("0.00", GooglePayAmount.Format(decimal.Negate(0.00m)));

	[Theory]
	[InlineData("1.234")]
	[InlineData("0.001")]
	public void Format_AmountWithMoreThanTwoDecimals_Throws(string amount) =>
		Assert.Throws<ArgumentOutOfRangeException>(() => GooglePayAmount.Format(decimal.Parse(amount, CultureInfo.InvariantCulture)));

	[Theory]
	[InlineData("5", true)]
	[InlineData("24.99", true)]
	[InlineData("1.230", true)]
	[InlineData("1.234", false)]
	[InlineData("0.001", false)]
	[InlineData("-0.005", false)]
	public void HasAtMostTwoDecimals_Amount_TellsWhetherGoogleAcceptsIt(string amount, bool expected) =>
		Assert.Equal(expected, GooglePayAmount.HasAtMostTwoDecimals(decimal.Parse(amount, CultureInfo.InvariantCulture)));
}
