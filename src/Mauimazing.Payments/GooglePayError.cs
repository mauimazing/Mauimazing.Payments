namespace Mauimazing.Payments;

internal static class GooglePayError
{
	public const int ServiceMissing = 1;

	public const int ServiceVersionUpdateRequired = 2;

	public const int ServiceDisabled = 3;

	public const int NetworkError = 7;

	public const int InternalError = 8;

	public const int ServiceInvalid = 9;

	public const int DeveloperError = 10;

	public const int Timeout = 15;

	public const int Canceled = 16;

	public const int ApiNotConnected = 17;

	public const int ServiceUnavailable = 402;

	public const int InvalidParameters = 404;

	public const int MerchantAccountError = 405;

	public const int UnsupportedApiVersion = 412;

	public const int IllegalCaller = 414;

	public const int AppLabelUnavailable = 415;

	public const int UserCanceled = 416;

	public static Exception CreateException(int statusCode, string? statusMessage, Exception? innerException = null)
	{
		return statusCode switch
		{
			Canceled or UserCanceled => new OperationCanceledException(Describe("The user closed the payment sheet of Google Pay."), innerException),

			DeveloperError or InvalidParameters or MerchantAccountError or UnsupportedApiVersion or IllegalCaller or AppLabelUnavailable => Create(
				PaymentSheetError.InvalidConfiguration,
				$"Google Pay rejected the request. Check the Google Pay settings of the merchant, and for {nameof(GooglePayEnvironment)}.{nameof(GooglePayEnvironment.Production)} that Google has approved the app in the Google Pay & Wallet Console."),

			ServiceMissing or ServiceVersionUpdateRequired or ServiceDisabled or ServiceInvalid or NetworkError or InternalError or Timeout or ApiNotConnected or ServiceUnavailable => Create(
				PaymentSheetError.Unavailable,
				"Google Pay isn't available at the moment. Google Play services or the network connection may be missing. Try again later."),

			_ => Create(PaymentSheetError.Unknown, "Google Pay failed."),
		};

		PaymentSheetException Create(PaymentSheetError error, string text) => new(error, Describe(text), innerException);

		string Describe(string text) =>
			string.IsNullOrWhiteSpace(statusMessage) ? $"{text} (status {statusCode})" : $"{text} (status {statusCode}: {statusMessage.Trim()})";
	}
}
