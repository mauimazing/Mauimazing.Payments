namespace Mauimazing.Payments;

/// <summary>
/// Represents the payment sheet of Apple Pay and Google Pay, the system UI in which the user confirms a payment.
/// </summary>
/// <remarks>
/// Use <see cref="PaymentSheet.Default"/> for static access, or register the service with
/// <see cref="MauiAppBuilderExtensions.UseMauimazingPayments(MauiAppBuilder)"/> and inject
/// <see cref="IPaymentSheet"/>.
/// </remarks>
public interface IPaymentSheet
{
	/// <summary>
	/// Gets a value indicating whether the device can show a payment sheet.
	/// </summary>
	/// <remarks>
	/// Always <see langword="false"/>, on every platform.
	/// </remarks>
	bool IsSupported { get; }
}
