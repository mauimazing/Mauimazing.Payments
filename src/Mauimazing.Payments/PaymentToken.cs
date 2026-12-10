namespace Mauimazing.Payments;

/// <summary>
/// A payment token, the encrypted card data that a payment sheet returns and that the app passes on to its payment
/// processor.
/// </summary>
/// <remarks>
/// The app can't read the card data and doesn't charge the card. Send <see cref="Data"/> to your server, which hands
/// it to the payment processor of the merchant.
/// </remarks>
public sealed class PaymentToken
{
	/// <summary>
	/// Initializes a new instance of the <see cref="PaymentToken"/> class.
	/// </summary>
	/// <param name="provider">The provider whose payment sheet returned the token.</param>
	/// <param name="data">The token as the provider returned it.</param>
	/// <param name="transactionId">The provider's identifier of the transaction, or <see langword="null"/>.</param>
	/// <param name="network">The payment network of the card as the provider names it, or <see langword="null"/>.</param>
	/// <param name="description">The provider's short description of the card, or <see langword="null"/>.</param>
	/// <exception cref="ArgumentOutOfRangeException">
	/// <paramref name="provider"/> is not a value of <see cref="PaymentProvider"/>.
	/// </exception>
	/// <exception cref="ArgumentNullException"><paramref name="data"/> is <see langword="null"/>.</exception>
	public PaymentToken(
		PaymentProvider provider,
		string data,
		string? transactionId = null,
		string? network = null,
		string? description = null)
	{
		if (!Enum.IsDefined(provider))
		{
			throw new ArgumentOutOfRangeException(nameof(provider), provider, "The provider is not a value of PaymentProvider.");
		}

		ArgumentNullException.ThrowIfNull(data);

		Provider = provider;
		Data = data;
		TransactionId = transactionId;
		Network = network;
		Description = description;
	}

	/// <summary>
	/// Gets the provider whose payment sheet returned the token. Your server uses it to choose the request that the
	/// payment processor expects for this provider.
	/// </summary>
	public PaymentProvider Provider { get; }

	/// <summary>
	/// Gets the token as the provider returned it, in the form that payment processors expect.
	/// </summary>
	/// <remarks>
	/// For Google Pay, this is the token string that Google encrypted for the payment processor in
	/// <see cref="GooglePaySettings.Gateway"/>. For Apple Pay, it is the JSON text of Apple's <c>paymentData</c>,
	/// which is empty when Apple sent none.
	/// </remarks>
	public string Data { get; }

	/// <summary>
	/// Gets Apple's identifier of the transaction, or <see langword="null"/> for a token of Google Pay.
	/// </summary>
	public string? TransactionId { get; }

	/// <summary>
	/// Gets the payment network of the card as the provider names it, such as <c>VISA</c> from Google Pay and
	/// <c>Visa</c> from Apple Pay, or <see langword="null"/> when the provider sent none.
	/// </summary>
	public string? Network { get; }

	/// <summary>
	/// Gets the provider's short description of the card, which names the payment network and the last digits of the
	/// card number, or <see langword="null"/> when the provider sent none.
	/// </summary>
	public string? Description { get; }
}
