namespace Mauimazing.Payments;

/// <summary>
/// The provider of a payment sheet.
/// </summary>
public enum PaymentProvider
{
	/// <summary>
	/// Apple Pay, the payment sheet of Apple.
	/// </summary>
	ApplePay = 0,

	/// <summary>
	/// Google Pay, the payment sheet of Google.
	/// </summary>
	GooglePay = 1,
}
