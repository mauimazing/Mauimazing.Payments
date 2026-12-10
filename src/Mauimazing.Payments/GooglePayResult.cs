using System.Text.Json;

namespace Mauimazing.Payments;

internal static class GooglePayResult
{
	public static PaymentToken ReadToken(string? paymentDataJson)
	{
		if (string.IsNullOrWhiteSpace(paymentDataJson))
		{
			throw Create("Google Pay returned no result.");
		}

		try
		{
			using var document = JsonDocument.Parse(paymentDataJson);

			if (GetObject(document.RootElement, "paymentMethodData") is not { } method
				|| GetObject(method, "tokenizationData") is not { } tokenization
				|| GetString(tokenization, "token") is not { } token)
			{
				throw Create("Google Pay returned a result without a payment token.");
			}

			var network = GetObject(method, "info") is { } info ? GetString(info, "cardNetwork") : null;

			return new PaymentToken(PaymentProvider.GooglePay, token, network: network, description: GetString(method, "description"));
		}
		catch (JsonException exception)
		{
			throw Create("Google Pay returned a result that isn't valid JSON.", exception);
		}
	}

	private static JsonElement? GetObject(JsonElement element, string name) =>
		element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Object
			? value
			: null;

	private static string? GetString(JsonElement element, string name) =>
		element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String && value.GetString() is { } text && !string.IsNullOrWhiteSpace(text)
			? text
			: null;

	private static PaymentSheetException Create(string message, Exception? innerException = null) =>
		new(PaymentSheetError.Unknown, message, innerException);
}
