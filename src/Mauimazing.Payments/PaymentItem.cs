namespace Mauimazing.Payments;

/// <summary>
/// A line item, one labelled amount that the payment sheet lists above the total.
/// </summary>
public sealed class PaymentItem
{
	/// <summary>
	/// Initializes a new instance of the <see cref="PaymentItem"/> class.
	/// </summary>
	/// <param name="label">The text that the payment sheet shows for the line item.</param>
	/// <param name="amount">The amount of the line item, in the currency of the request.</param>
	/// <exception cref="ArgumentNullException"><paramref name="label"/> is <see langword="null"/>.</exception>
	/// <exception cref="ArgumentException">
	/// <paramref name="label"/> is empty or consists only of white-space characters.
	/// </exception>
	public PaymentItem(string label, decimal amount)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(label);

		Label = label;
		Amount = amount;
	}

	/// <summary>
	/// Gets the text that the payment sheet shows for the line item.
	/// </summary>
	public string Label { get; }

	/// <summary>
	/// Gets the amount of the line item, in the currency of the request. A discount has a negative amount.
	/// </summary>
	public decimal Amount { get; }
}
