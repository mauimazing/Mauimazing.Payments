namespace Mauimazing.Payments.Tests;

public sealed class PaymentNetworkMapTests
{
	[Theory]
	[InlineData(PaymentNetwork.Visa, "VISA")]
	[InlineData(PaymentNetwork.Mastercard, "MASTERCARD")]
	[InlineData(PaymentNetwork.AmericanExpress, "AMEX")]
	[InlineData(PaymentNetwork.Discover, "DISCOVER")]
	[InlineData(PaymentNetwork.Jcb, "JCB")]
	[InlineData(PaymentNetwork.Interac, "INTERAC")]
	public void GetGooglePayName_NetworkThatGoogleKnows_ReturnsGooglesName(PaymentNetwork network, string expected) =>
		Assert.Equal(expected, PaymentNetworkMap.GetGooglePayName(network));

	[Theory]
	[InlineData(PaymentNetwork.Girocard)]
	[InlineData(PaymentNetwork.Maestro)]
	[InlineData(PaymentNetwork.CartesBancaires)]
	[InlineData(PaymentNetwork.Waon)]
	[InlineData((PaymentNetwork)9999)]
	public void GetGooglePayName_NetworkThatGoogleDoesNotKnow_ReturnsNull(PaymentNetwork network) =>
		Assert.Null(PaymentNetworkMap.GetGooglePayName(network));

	[Fact]
	public void GetGooglePayNames_NetworksInAnyOrder_LeavesOutUnknownOnesAndFollowsTheOrderOfTheEnum()
	{
		var networks = new HashSet<PaymentNetwork> { PaymentNetwork.Girocard, PaymentNetwork.AmericanExpress, PaymentNetwork.Visa };

		Assert.Equal(["VISA", "AMEX"], PaymentNetworkMap.GetGooglePayNames(networks));
	}

	[Fact]
	public void GetGooglePayNames_OnlyNetworksThatGoogleDoesNotKnow_IsEmpty() =>
		Assert.Empty(PaymentNetworkMap.GetGooglePayNames(new HashSet<PaymentNetwork> { PaymentNetwork.Girocard, PaymentNetwork.Mada }));

	[Theory]
	[InlineData(PaymentNetwork.Visa, "Visa")]
	[InlineData(PaymentNetwork.Mastercard, "MasterCard")]
	[InlineData(PaymentNetwork.AmericanExpress, "AmEx")]
	[InlineData(PaymentNetwork.Discover, "Discover")]
	[InlineData(PaymentNetwork.Jcb, "JCB")]
	[InlineData(PaymentNetwork.Interac, "Interac")]
	[InlineData(PaymentNetwork.Bancontact, "Bancontact")]
	[InlineData(PaymentNetwork.BankAxept, "BankAxept")]
	[InlineData(PaymentNetwork.CartesBancaires, "CartesBancaires")]
	[InlineData(PaymentNetwork.ChinaUnionPay, "ChinaUnionPay")]
	[InlineData(PaymentNetwork.Dankort, "Dankort")]
	[InlineData(PaymentNetwork.Eftpos, "Eftpos")]
	[InlineData(PaymentNetwork.Electron, "Electron")]
	[InlineData(PaymentNetwork.Elo, "Elo")]
	[InlineData(PaymentNetwork.Girocard, "girocard")]
	[InlineData(PaymentNetwork.Himyan, "Himyan")]
	[InlineData(PaymentNetwork.IdCredit, "iD")]
	[InlineData(PaymentNetwork.Jaywan, "Jaywan")]
	[InlineData(PaymentNetwork.Mada, "mada")]
	[InlineData(PaymentNetwork.Maestro, "Maestro")]
	[InlineData(PaymentNetwork.Meeza, "Meeza")]
	[InlineData(PaymentNetwork.Mir, "Mir")]
	[InlineData(PaymentNetwork.MyDebit, "MyDebit")]
	[InlineData(PaymentNetwork.Nanaco, "nanaco")]
	[InlineData(PaymentNetwork.Napas, "NAPAS")]
	[InlineData(PaymentNetwork.PagoBancomat, "PagoBancomat")]
	[InlineData(PaymentNetwork.PostFinance, "PostFinanceAG")]
	[InlineData(PaymentNetwork.QuicPay, "QUICPay")]
	[InlineData(PaymentNetwork.Suica, "Suica")]
	[InlineData(PaymentNetwork.TMoney, "TMONEY")]
	[InlineData(PaymentNetwork.VPay, "VPay")]
	[InlineData(PaymentNetwork.Waon, "WAON")]
	public void GetApplePayIdentifier_Network_ReturnsApplesIdentifier(PaymentNetwork network, string expected) =>
		Assert.Equal(expected, PaymentNetworkMap.GetApplePayIdentifier(network));

	[Fact]
	public void GetApplePayIdentifier_EveryNetwork_HasAnIdentifier() =>
		Assert.All(Enum.GetValues<PaymentNetwork>(), network => Assert.NotNull(PaymentNetworkMap.GetApplePayIdentifier(network)));

	[Fact]
	public void GetApplePayIdentifier_UndefinedNetwork_ReturnsNull() =>
		Assert.Null(PaymentNetworkMap.GetApplePayIdentifier((PaymentNetwork)9999));
}
