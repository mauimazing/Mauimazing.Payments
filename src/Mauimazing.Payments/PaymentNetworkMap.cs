namespace Mauimazing.Payments;

internal static class PaymentNetworkMap
{
	public static string? GetGooglePayName(PaymentNetwork network) =>
		network switch
		{
			PaymentNetwork.Visa => "VISA",
			PaymentNetwork.Mastercard => "MASTERCARD",
			PaymentNetwork.AmericanExpress => "AMEX",
			PaymentNetwork.Discover => "DISCOVER",
			PaymentNetwork.Jcb => "JCB",
			PaymentNetwork.Interac => "INTERAC",
			_ => null,
		};

	public static IReadOnlyList<string> GetGooglePayNames(IReadOnlySet<PaymentNetwork> networks) =>
		Collect(networks, GetGooglePayName);

	public static string? GetApplePayIdentifier(PaymentNetwork network) =>
		network switch
		{
			PaymentNetwork.Visa => "Visa",
			PaymentNetwork.Mastercard => "MasterCard",
			PaymentNetwork.AmericanExpress => "AmEx",
			PaymentNetwork.Discover => "Discover",
			PaymentNetwork.Jcb => "JCB",
			PaymentNetwork.Interac => "Interac",
			PaymentNetwork.Bancontact => "Bancontact",
			PaymentNetwork.BankAxept => "BankAxept",
			PaymentNetwork.CartesBancaires => "CartesBancaires",
			PaymentNetwork.ChinaUnionPay => "ChinaUnionPay",
			PaymentNetwork.Dankort => "Dankort",
			PaymentNetwork.Eftpos => "Eftpos",
			PaymentNetwork.Electron => "Electron",
			PaymentNetwork.Elo => "Elo",
			PaymentNetwork.Girocard => "girocard",
			PaymentNetwork.Himyan => "Himyan",
			PaymentNetwork.IdCredit => "iD",
			PaymentNetwork.Jaywan => "Jaywan",
			PaymentNetwork.Mada => "mada",
			PaymentNetwork.Maestro => "Maestro",
			PaymentNetwork.Meeza => "Meeza",
			PaymentNetwork.Mir => "Mir",
			PaymentNetwork.MyDebit => "MyDebit",
			PaymentNetwork.Nanaco => "nanaco",
			PaymentNetwork.Napas => "NAPAS",
			PaymentNetwork.PagoBancomat => "PagoBancomat",
			PaymentNetwork.PostFinance => "PostFinanceAG",
			PaymentNetwork.QuicPay => "QUICPay",
			PaymentNetwork.Suica => "Suica",
			PaymentNetwork.TMoney => "TMONEY",
			PaymentNetwork.VPay => "VPay",
			PaymentNetwork.Waon => "WAON",
			_ => null,
		};

	public static IReadOnlyList<string> GetApplePayIdentifiers(IReadOnlySet<PaymentNetwork> networks, Version? iosVersion = null) =>
		Collect(networks, network => iosVersion is null || iosVersion >= GetFirstIosVersion(network) ? GetApplePayIdentifier(network) : null);

	private static List<string> Collect(IReadOnlySet<PaymentNetwork> networks, Func<PaymentNetwork, string?> getName)
	{
		var names = new List<string>();

		foreach (var network in networks.Order())
		{
			if (getName(network) is { } name)
			{
				names.Add(name);
			}
		}

		return names;
	}

	private static Version GetFirstIosVersion(PaymentNetwork network) =>
		network switch
		{
			PaymentNetwork.Dankort => new Version(15, 1),
			PaymentNetwork.Bancontact => new Version(16, 0),
			PaymentNetwork.PostFinance => new Version(16, 4),
			PaymentNetwork.PagoBancomat or PaymentNetwork.TMoney => new Version(17, 0),
			PaymentNetwork.Meeza => new Version(17, 4),
			PaymentNetwork.BankAxept or PaymentNetwork.Napas => new Version(17, 5),
			PaymentNetwork.Himyan or PaymentNetwork.Jaywan => new Version(18, 4),
			PaymentNetwork.MyDebit => new Version(26, 0),
			_ => new Version(15, 0),
		};
}
