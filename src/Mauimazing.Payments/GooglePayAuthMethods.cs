namespace Mauimazing.Payments;

/// <summary>
/// The card sources of Google Pay, which differ in how the card is authenticated.
/// </summary>
[Flags]
public enum GooglePayAuthMethods
{
	/// <summary>
	/// No card source. A <see cref="GooglePaySettings"/> object doesn't accept this value.
	/// </summary>
	None = 0,

	/// <summary>
	/// Cards that are stored in the user's Google Account. Google calls this method <c>PAN_ONLY</c>. A payment
	/// processor can ask for a second authentication step after a payment with such a card.
	/// </summary>
	PanOnly = 1,

	/// <summary>
	/// Cards that are stored on the device. Google calls this method <c>CRYPTOGRAM_3DS</c>. The device has
	/// authenticated the user, so a payment with such a card needs no second step.
	/// </summary>
	Cryptogram3ds = 2,
}
