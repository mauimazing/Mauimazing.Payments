namespace Mauimazing.Payments;

/// <summary>
/// The environment of Google Pay that a payment runs in.
/// </summary>
public enum GooglePayEnvironment
{
	/// <summary>
	/// Google's test environment. It needs no registration with Google, and no payment token from it can be charged.
	/// </summary>
	Test = 0,

	/// <summary>
	/// Google's production environment, whose payment tokens your payment processor charges. Google has to approve
	/// the app for it in the Google Pay &amp; Wallet Console.
	/// </summary>
	Production = 1,
}
