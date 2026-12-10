using System.Text;

namespace Mauimazing.Payments;

internal static class ApplePayResult
{
	public static PaymentToken CreateToken(byte[]? paymentData, string? transactionIdentifier, string? network, string? displayName) =>
		new(
			PaymentProvider.ApplePay,
			paymentData is null ? string.Empty : Encoding.UTF8.GetString(paymentData),
			GetValue(transactionIdentifier),
			GetValue(network),
			GetValue(displayName));

	private static string? GetValue(string? text) => string.IsNullOrWhiteSpace(text) ? null : text;
}
