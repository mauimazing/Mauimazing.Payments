namespace Mauimazing.Payments;

/// <summary>
/// A payment network, the card scheme that a payment runs on.
/// </summary>
/// <remarks>
/// Apple Pay and Google Pay both know the first six networks. Every other network is one that only Apple Pay knows.
/// A network that a provider doesn't know is left out of the request to that provider, so one
/// <see cref="PaymentMerchant"/> works for both. Apple Pay added some networks after iOS 15, and such a network is
/// left out on a device with an older version of iOS.
/// </remarks>
public enum PaymentNetwork
{
	/// <summary>
	/// Visa.
	/// </summary>
	Visa = 0,

	/// <summary>
	/// Mastercard.
	/// </summary>
	Mastercard = 1,

	/// <summary>
	/// American Express.
	/// </summary>
	AmericanExpress = 2,

	/// <summary>
	/// Discover.
	/// </summary>
	Discover = 3,

	/// <summary>
	/// JCB.
	/// </summary>
	Jcb = 4,

	/// <summary>
	/// Interac, the debit network of Canada.
	/// </summary>
	Interac = 5,

	/// <summary>
	/// Bancontact, a network of Belgium. Google Pay doesn't know it, and Apple Pay knows it from iOS 16.
	/// </summary>
	Bancontact = 6,

	/// <summary>
	/// BankAxept, a network of Norway. Google Pay doesn't know it, and Apple Pay knows it from iOS 17.5.
	/// </summary>
	BankAxept = 7,

	/// <summary>
	/// Cartes Bancaires, a network of France. Google Pay doesn't know it.
	/// </summary>
	CartesBancaires = 8,

	/// <summary>
	/// China UnionPay. Google Pay doesn't know it.
	/// </summary>
	ChinaUnionPay = 9,

	/// <summary>
	/// Dankort, a network of Denmark. Google Pay doesn't know it, and Apple Pay knows it from iOS 15.1.
	/// </summary>
	Dankort = 10,

	/// <summary>
	/// eftpos, a network of Australia. Google Pay doesn't know it.
	/// </summary>
	Eftpos = 11,

	/// <summary>
	/// Visa Electron. Google Pay doesn't know it.
	/// </summary>
	Electron = 12,

	/// <summary>
	/// Elo, a network of Brazil. Google Pay doesn't know it.
	/// </summary>
	Elo = 13,

	/// <summary>
	/// girocard, a network of Germany. Google Pay doesn't know it.
	/// </summary>
	Girocard = 14,

	/// <summary>
	/// Himyan, a network of Qatar. Google Pay doesn't know it, and Apple Pay knows it from iOS 18.4.
	/// </summary>
	Himyan = 15,

	/// <summary>
	/// iD, a network of Japan. Google Pay doesn't know it.
	/// </summary>
	IdCredit = 16,

	/// <summary>
	/// Jaywan, a network of the United Arab Emirates. Google Pay doesn't know it, and Apple Pay knows it from iOS 18.4.
	/// </summary>
	Jaywan = 17,

	/// <summary>
	/// mada, a network of Saudi Arabia. Google Pay doesn't know it.
	/// </summary>
	Mada = 18,

	/// <summary>
	/// Maestro. Google Pay doesn't know it.
	/// </summary>
	Maestro = 19,

	/// <summary>
	/// Meeza, a network of Egypt. Google Pay doesn't know it, and Apple Pay knows it from iOS 17.4.
	/// </summary>
	Meeza = 20,

	/// <summary>
	/// Mir, a network of Russia. Google Pay doesn't know it.
	/// </summary>
	Mir = 21,

	/// <summary>
	/// MyDebit, a network of Malaysia. Google Pay doesn't know it, and Apple Pay knows it from iOS 26.
	/// </summary>
	MyDebit = 22,

	/// <summary>
	/// nanaco, a network of Japan. Google Pay doesn't know it.
	/// </summary>
	Nanaco = 23,

	/// <summary>
	/// NAPAS, a network of Vietnam. Google Pay doesn't know it, and Apple Pay knows it from iOS 17.5.
	/// </summary>
	Napas = 24,

	/// <summary>
	/// PagoBancomat, a network of Italy. Google Pay doesn't know it, and Apple Pay knows it from iOS 17.
	/// </summary>
	PagoBancomat = 25,

	/// <summary>
	/// PostFinance, a network of Switzerland. Google Pay doesn't know it, and Apple Pay knows it from iOS 16.4.
	/// </summary>
	PostFinance = 26,

	/// <summary>
	/// QUICPay, a network of Japan. Google Pay doesn't know it.
	/// </summary>
	QuicPay = 27,

	/// <summary>
	/// Suica, a network of Japan. Google Pay doesn't know it.
	/// </summary>
	Suica = 28,

	/// <summary>
	/// T-money, a network of South Korea. Google Pay doesn't know it, and Apple Pay knows it from iOS 17.
	/// </summary>
	TMoney = 29,

	/// <summary>
	/// V Pay, a network of Visa in Europe. Google Pay doesn't know it.
	/// </summary>
	VPay = 30,

	/// <summary>
	/// WAON, a network of Japan. Google Pay doesn't know it.
	/// </summary>
	Waon = 31,
}
