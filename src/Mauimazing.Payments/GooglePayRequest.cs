using System.Buffers;
using System.Text;
using System.Text.Json;

namespace Mauimazing.Payments;

internal static class GooglePayRequest
{
	public static GooglePaySettings RequireSettings(PaymentMerchant merchant) =>
		merchant.GooglePay ?? throw new ArgumentException("The merchant has no settings for Google Pay.", nameof(merchant));

	public static string CreateReadinessJson(PaymentMerchant merchant)
	{
		var settings = RequireSettings(merchant);

		return WriteRequest(writer =>
		{
			writer.WriteStartArray("allowedPaymentMethods");
			writer.WriteStartObject();
			WriteCard(writer, merchant, settings);
			writer.WriteEndObject();
			writer.WriteEndArray();

			writer.WriteBoolean("existingPaymentMethodRequired", true);
		});
	}

	public static string CreatePaymentJson(PaymentRequest request)
	{
		var merchant = request.Merchant;
		var settings = RequireSettings(merchant);

		return WriteRequest(writer =>
		{
			writer.WriteStartObject("merchantInfo");
			writer.WriteString("merchantName", merchant.Name);
			writer.WriteEndObject();

			writer.WriteStartArray("allowedPaymentMethods");
			writer.WriteStartObject();
			WriteCard(writer, merchant, settings);
			WriteTokenization(writer, settings);
			writer.WriteEndObject();
			writer.WriteEndArray();

			WriteTransaction(writer, request);
		});
	}

	public static string CreateButtonJson(PaymentMerchant merchant)
	{
		var settings = RequireSettings(merchant);

		return Write(writer =>
		{
			writer.WriteStartArray();
			writer.WriteStartObject();
			WriteCard(writer, merchant, settings);
			writer.WriteEndObject();
			writer.WriteEndArray();
		});
	}

	private static string WriteRequest(Action<Utf8JsonWriter> writeMembers) =>
		Write(writer =>
		{
			writer.WriteStartObject();
			writer.WriteNumber("apiVersion", 2);
			writer.WriteNumber("apiVersionMinor", 0);

			writeMembers(writer);

			writer.WriteEndObject();
		});

	private static string Write(Action<Utf8JsonWriter> write)
	{
		var buffer = new ArrayBufferWriter<byte>();

		using (var writer = new Utf8JsonWriter(buffer))
		{
			write(writer);
		}

		return Encoding.UTF8.GetString(buffer.WrittenSpan);
	}

	private static void WriteCard(Utf8JsonWriter writer, PaymentMerchant merchant, GooglePaySettings settings)
	{
		writer.WriteString("type", "CARD");
		writer.WriteStartObject("parameters");

		writer.WriteStartArray("allowedAuthMethods");

		if (settings.AuthMethods.HasFlag(GooglePayAuthMethods.PanOnly))
		{
			writer.WriteStringValue("PAN_ONLY");
		}

		if (settings.AuthMethods.HasFlag(GooglePayAuthMethods.Cryptogram3ds))
		{
			writer.WriteStringValue("CRYPTOGRAM_3DS");
		}

		writer.WriteEndArray();

		writer.WriteStartArray("allowedCardNetworks");

		foreach (var name in PaymentNetworkMap.GetGooglePayNames(merchant.Networks))
		{
			writer.WriteStringValue(name);
		}

		writer.WriteEndArray();
		writer.WriteEndObject();
	}

	private static void WriteTokenization(Utf8JsonWriter writer, GooglePaySettings settings)
	{
		writer.WriteStartObject("tokenizationSpecification");
		writer.WriteString("type", "PAYMENT_GATEWAY");
		writer.WriteStartObject("parameters");
		writer.WriteString(GooglePaySettings.GatewayParameter, settings.Gateway);

		if (settings.GatewayMerchantId is { } gatewayMerchantId)
		{
			writer.WriteString(GooglePaySettings.GatewayMerchantIdParameter, gatewayMerchantId);
		}

		foreach (var (name, value) in settings.GatewayParameters)
		{
			writer.WriteString(name, value);
		}

		writer.WriteEndObject();
		writer.WriteEndObject();
	}

	private static void WriteTransaction(Utf8JsonWriter writer, PaymentRequest request)
	{
		writer.WriteStartObject("transactionInfo");
		writer.WriteString("countryCode", request.Merchant.CountryCode);
		writer.WriteString("currencyCode", request.CurrencyCode);
		writer.WriteString("totalPriceStatus", "FINAL");
		writer.WriteString("totalPrice", GooglePayAmount.Format(request.Total));

		if (request.Items.Count > 0)
		{
			writer.WriteString("totalPriceLabel", request.Merchant.Name);
			writer.WriteStartArray("displayItems");

			foreach (var item in request.Items)
			{
				writer.WriteStartObject();
				writer.WriteString("label", item.Label);
				writer.WriteString("type", "LINE_ITEM");
				writer.WriteString("price", GooglePayAmount.Format(item.Amount));
				writer.WriteEndObject();
			}

			writer.WriteEndArray();
		}

		writer.WriteEndObject();
	}
}
