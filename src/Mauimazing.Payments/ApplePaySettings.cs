namespace Mauimazing.Payments;

/// <summary>
/// The settings of a <see cref="PaymentMerchant"/> for Apple Pay.
/// </summary>
/// <remarks>
/// The app lists the same merchant identifier in its Apple Pay entitlement,
/// <c>com.apple.developer.in-app-payments</c>. Without that entry, Apple Pay doesn't show its payment sheet.
/// </remarks>
public sealed class ApplePaySettings
{
	/// <summary>
	/// Initializes a new instance of the <see cref="ApplePaySettings"/> class.
	/// </summary>
	/// <param name="merchantIdentifier">
	/// The merchant identifier that Apple issued to the merchant, such as <c>merchant.com.example.shop</c>.
	/// </param>
	/// <exception cref="ArgumentNullException"><paramref name="merchantIdentifier"/> is <see langword="null"/>.</exception>
	/// <exception cref="ArgumentException">
	/// <paramref name="merchantIdentifier"/> is empty or consists only of white-space characters.
	/// </exception>
	public ApplePaySettings(string merchantIdentifier)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(merchantIdentifier);

		MerchantIdentifier = merchantIdentifier;
	}

	/// <summary>
	/// Gets the merchant identifier that Apple issued to the merchant.
	/// </summary>
	public string MerchantIdentifier { get; }
}
