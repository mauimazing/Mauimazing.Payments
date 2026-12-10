namespace Mauimazing.Payments;

/// <summary>
/// A request for a payment: the merchant it goes to, the total, the currency and the line items that the payment
/// sheet lists.
/// </summary>
public sealed class PaymentRequest
{
	/// <summary>
	/// Initializes a new instance of the <see cref="PaymentRequest"/> class.
	/// </summary>
	/// <param name="merchant">The merchant that the payment goes to.</param>
	/// <param name="currencyCode">The three-letter ISO 4217 code of the currency, such as <c>EUR</c>.</param>
	/// <param name="total">The final amount that the user pays.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="merchant"/> or <paramref name="currencyCode"/> is <see langword="null"/>.
	/// </exception>
	/// <exception cref="ArgumentException"><paramref name="currencyCode"/> doesn't consist of three letters.</exception>
	/// <exception cref="ArgumentOutOfRangeException"><paramref name="total"/> is negative.</exception>
	public PaymentRequest(PaymentMerchant merchant, string currencyCode, decimal total)
	{
		ArgumentNullException.ThrowIfNull(merchant);

		var code = PaymentValidation.RequireLetterCode(currencyCode, 3, nameof(currencyCode));

		ArgumentOutOfRangeException.ThrowIfNegative(total);

		Merchant = merchant;
		CurrencyCode = code;
		Total = total;
	}

	/// <summary>
	/// Gets the merchant that the payment goes to.
	/// </summary>
	public PaymentMerchant Merchant { get; }

	/// <summary>
	/// Gets the three-letter ISO 4217 code of the currency, in uppercase.
	/// </summary>
	public string CurrencyCode { get; }

	/// <summary>
	/// Gets the final amount that the user pays. The payment sheet shows it, and the payment token is for it.
	/// </summary>
	/// <remarks>
	/// The plugin doesn't add up <see cref="Items"/>, so the total is whatever you set here.
	/// </remarks>
	public decimal Total { get; }

	/// <summary>
	/// Gets the line items that the payment sheet lists above the total, in their order. The default is an empty
	/// list.
	/// </summary>
	/// <exception cref="ArgumentNullException">The value is <see langword="null"/>.</exception>
	/// <exception cref="ArgumentException">The value has an item that is <see langword="null"/>.</exception>
	public IReadOnlyList<PaymentItem> Items
	{
		get;
		init
		{
			ArgumentNullException.ThrowIfNull(value);

			var copy = value.ToArray();

			if (Array.IndexOf(copy, null) >= 0)
			{
				throw new ArgumentException("A line item can't be null.", nameof(value));
			}

			field = Array.AsReadOnly(copy);
		}
	} = [];
}
