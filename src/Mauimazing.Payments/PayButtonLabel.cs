namespace Mauimazing.Payments;

/// <summary>
/// The wording on a <see cref="PayButton"/>, which stands next to the logo of the provider.
/// </summary>
/// <remarks>
/// The provider draws the wording in the language of the device. On iOS, Apple draws the logo alone where the wording
/// doesn't fit the width of the button.
/// </remarks>
public enum PayButtonLabel
{
	/// <summary>
	/// The logo of the provider without a wording.
	/// </summary>
	Plain = 0,

	/// <summary>
	/// "Buy with" and the logo of the provider.
	/// </summary>
	Buy = 1,

	/// <summary>
	/// "Checkout with" and the logo of the provider.
	/// </summary>
	Checkout = 2,

	/// <summary>
	/// "Book with" and the logo of the provider.
	/// </summary>
	Book = 3,

	/// <summary>
	/// "Donate with" and the logo of the provider.
	/// </summary>
	Donate = 4,

	/// <summary>
	/// "Order with" and the logo of the provider.
	/// </summary>
	Order = 5,

	/// <summary>
	/// "Subscribe with" and the logo of the provider.
	/// </summary>
	Subscribe = 6,
}
