namespace Mauimazing.Payments;

/// <summary>
/// A merchant, the business that a payment goes to: its name, its country, the payment networks it accepts and its
/// settings for each provider.
/// </summary>
/// <remarks>
/// A merchant is immutable. Create one object for your app and use it for every call.
/// </remarks>
public sealed class PaymentMerchant
{
	/// <summary>
	/// Initializes a new instance of the <see cref="PaymentMerchant"/> class.
	/// </summary>
	/// <param name="name">The name of the merchant as the payment sheet shows it.</param>
	/// <param name="countryCode">
	/// The two-letter ISO 3166-1 code of the country in which the merchant's payment processor charges the payments,
	/// such as <c>DE</c>.
	/// </param>
	/// <param name="networks">The payment networks that the merchant accepts.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="name"/>, <paramref name="countryCode"/> or <paramref name="networks"/> is <see langword="null"/>.
	/// </exception>
	/// <exception cref="ArgumentException">
	/// <paramref name="name"/> is empty or consists only of white-space characters, <paramref name="countryCode"/>
	/// doesn't consist of two letters, or <paramref name="networks"/> is empty or has a value that
	/// <see cref="PaymentNetwork"/> doesn't define.
	/// </exception>
	public PaymentMerchant(string name, string countryCode, IEnumerable<PaymentNetwork> networks)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(name);

		Name = name;
		CountryCode = PaymentValidation.RequireLetterCode(countryCode, 2, nameof(countryCode));
		Networks = PaymentValidation.RequireNetworks(networks, nameof(networks));
	}

	/// <summary>
	/// Gets the name of the merchant as the payment sheet shows it.
	/// </summary>
	public string Name { get; }

	/// <summary>
	/// Gets the two-letter ISO 3166-1 code of the merchant's country, in uppercase.
	/// </summary>
	public string CountryCode { get; }

	/// <summary>
	/// Gets the payment networks that the merchant accepts.
	/// </summary>
	/// <remarks>
	/// A network that a provider doesn't know is left out of the request to that provider.
	/// </remarks>
	public IReadOnlySet<PaymentNetwork> Networks { get; }

	/// <summary>
	/// Gets the settings of the merchant for Apple Pay, or <see langword="null"/> when the merchant has none. The
	/// default is <see langword="null"/>.
	/// </summary>
	public ApplePaySettings? ApplePay { get; init; }

	/// <summary>
	/// Gets the settings of the merchant for Google Pay, or <see langword="null"/> when the merchant has none. The
	/// default is <see langword="null"/>.
	/// </summary>
	public GooglePaySettings? GooglePay { get; init; }
}
