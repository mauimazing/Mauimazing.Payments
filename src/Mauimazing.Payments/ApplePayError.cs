namespace Mauimazing.Payments;

internal static class ApplePayError
{
	public const string InvalidArgument = "NSInvalidArgumentException";

	public static PaymentSheetException CreateNotShownException(string merchantIdentifier) =>
		new(
			PaymentSheetError.InvalidConfiguration,
			$"Apple Pay didn't show its payment sheet and gave no reason. Check that the app has the Apple Pay entitlement with the merchant identifier '{merchantIdentifier}', and that the country code and the currency code of the payment exist.");

	public static PaymentSheetException CreateException(string? name, string? reason, Exception? innerException = null)
	{
		var (error, text) = name == InvalidArgument
			? (PaymentSheetError.InvalidConfiguration, "Apple Pay rejected the payment request. Check the merchant identifier, the country code, the currency code and the amounts.")
			: (PaymentSheetError.Unknown, "Apple Pay failed.");

		var detail = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();

		var suffix = (string.IsNullOrEmpty(name), detail) switch
		{
			(true, null) => string.Empty,
			(true, _) => $" ({detail})",
			(false, null) => $" ({name})",
			_ => $" ({name}: {detail})",
		};

		return new PaymentSheetException(error, text + suffix, innerException);
	}
}
