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

	[Fact]
	public void GetApplePayIdentifiers_NetworksInAnyOrder_FollowsTheOrderOfTheEnum()
	{
		var networks = new HashSet<PaymentNetwork> { PaymentNetwork.Girocard, PaymentNetwork.AmericanExpress, PaymentNetwork.Visa };

		Assert.Equal(["Visa", "AmEx", "girocard"], PaymentNetworkMap.GetApplePayIdentifiers(networks, new Version(15, 0)));
	}

	[Theory]
	[InlineData(PaymentNetwork.Dankort, "15.0.2", "15.1")]
	[InlineData(PaymentNetwork.Bancontact, "15.8.3", "16.0")]
	[InlineData(PaymentNetwork.PostFinance, "16.3.1", "16.4")]
	[InlineData(PaymentNetwork.PagoBancomat, "16.7.10", "17.0")]
	[InlineData(PaymentNetwork.TMoney, "16.7.10", "17.0")]
	[InlineData(PaymentNetwork.Meeza, "17.3.1", "17.4")]
	[InlineData(PaymentNetwork.BankAxept, "17.4.1", "17.5")]
	[InlineData(PaymentNetwork.Napas, "17.4.1", "17.5")]
	[InlineData(PaymentNetwork.Himyan, "18.3.2", "18.4")]
	[InlineData(PaymentNetwork.Jaywan, "18.3.2", "18.4")]
	[InlineData(PaymentNetwork.MyDebit, "18.7", "26.0")]
	public void GetApplePayIdentifiers_NetworkThatAppleAddedLater_IsThereFromTheIosVersionThatAddedItAndLeftOutBefore(PaymentNetwork network, string versionBefore, string versionThatAddedIt)
	{
		var networks = new HashSet<PaymentNetwork> { PaymentNetwork.Visa, network };

		Assert.Equal(["Visa"], PaymentNetworkMap.GetApplePayIdentifiers(networks, Version.Parse(versionBefore)));
		Assert.Equal(["Visa", PaymentNetworkMap.GetApplePayIdentifier(network)], PaymentNetworkMap.GetApplePayIdentifiers(networks, Version.Parse(versionThatAddedIt)));
	}

	[Fact]
	public void GetApplePayIdentifiers_PatchVersionOfTheIosVersionThatAddedANetwork_HasTheNetwork() =>
		Assert.Equal(["Meeza"], PaymentNetworkMap.GetApplePayIdentifiers(new HashSet<PaymentNetwork> { PaymentNetwork.Meeza }, new Version(17, 4, 1)));

	[Fact]
	public void GetApplePayIdentifiers_EveryNetworkOnTheOldestSupportedIosVersion_HasTheNetworksThatAppleKnewThen() =>
		Assert.Equal(21, PaymentNetworkMap.GetApplePayIdentifiers(Enum.GetValues<PaymentNetwork>().ToHashSet(), new Version(15, 0)).Count);

	[Fact]
	public void GetApplePayIdentifiers_EveryNetworkOnIos26_HasEveryNetwork() =>
		Assert.Equal(32, PaymentNetworkMap.GetApplePayIdentifiers(Enum.GetValues<PaymentNetwork>().ToHashSet(), new Version(26, 0)).Count);

	[Fact]
	public void GetApplePayIdentifiers_WithoutAnIosVersion_HasEveryNetwork() =>
		Assert.Equal(["Visa", "MyDebit"], PaymentNetworkMap.GetApplePayIdentifiers(new HashSet<PaymentNetwork> { PaymentNetwork.MyDebit, PaymentNetwork.Visa }));

	[Fact]
	public void GetApplePayIdentifiers_OnlyNetworksThatTheIosVersionDoesNotKnow_IsEmpty() =>
		Assert.Empty(PaymentNetworkMap.GetApplePayIdentifiers(new HashSet<PaymentNetwork> { PaymentNetwork.TMoney, PaymentNetwork.MyDebit }, new Version(16, 0)));
}
