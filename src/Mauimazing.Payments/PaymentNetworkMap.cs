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

	public static IReadOnlyList<string> GetGooglePayNames(IReadOnlySet<PaymentNetwork> networks)
	{
		var names = new List<string>();

		foreach (var network in networks.Order())
		{
			if (GetGooglePayName(network) is { } name)
			{
				names.Add(name);
			}
		}

		return names;
	}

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
}
