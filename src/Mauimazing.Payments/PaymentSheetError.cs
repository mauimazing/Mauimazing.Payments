namespace Mauimazing.Payments;

/// <summary>
/// The reason a payment sheet failed.
/// </summary>
public enum PaymentSheetError
{
	/// <summary>
	/// The provider gave no specific reason, or the plugin doesn't recognize the reason. The message of the exception
	/// has what the provider reported.
	/// </summary>
	Unknown = 0,

	/// <summary>
	/// The setup of the app or of the merchant is wrong, for example an app that Google hasn't approved for the
	/// production environment, or a merchant identifier that the Apple Pay entitlement of the app doesn't list.
	/// Trying again doesn't help until the setup is fixed.
	/// </summary>
	InvalidConfiguration = 1,

	/// <summary>
	/// The provider's service can't be reached or doesn't answer, for example without a network connection. Trying
	/// again later can work.
	/// </summary>
	Unavailable = 2,
}
