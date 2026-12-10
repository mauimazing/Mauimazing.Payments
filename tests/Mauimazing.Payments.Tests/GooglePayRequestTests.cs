using System.Text.Json.Nodes;

namespace Mauimazing.Payments.Tests;

public sealed class GooglePayRequestTests
{
	private static readonly PaymentMerchant _merchant = new("Example Shop", "DE", [PaymentNetwork.Mastercard, PaymentNetwork.Girocard, PaymentNetwork.Visa])
	{
		GooglePay = new GooglePaySettings(GooglePayEnvironment.Test, "example") { GatewayMerchantId = "exampleGatewayMerchantId" },
	};

	[Fact]
	public void CreateReadinessJson_Merchant_AsksForAnExistingCardInTheNetworksThatGoogleKnows() =>
		JsonAssert.Equal(
			"""
			{
			  "apiVersion": 2,
			  "apiVersionMinor": 0,
			  "allowedPaymentMethods": [
			    {
			      "type": "CARD",
			      "parameters": {
			        "allowedAuthMethods": ["PAN_ONLY", "CRYPTOGRAM_3DS"],
			        "allowedCardNetworks": ["VISA", "MASTERCARD"]
			      }
			    }
			  ],
			  "existingPaymentMethodRequired": true
			}
			""",
			GooglePayRequest.CreateReadinessJson(_merchant));

	[Fact]
	public void CreateButtonJson_Merchant_IsAListWithTheCardMethodInTheNetworksThatGoogleKnows() =>
		JsonAssert.Equal(
			"""
			[
			  {
			    "type": "CARD",
			    "parameters": {
			      "allowedAuthMethods": ["PAN_ONLY", "CRYPTOGRAM_3DS"],
			      "allowedCardNetworks": ["VISA", "MASTERCARD"]
			    }
			  }
			]
			""",
			GooglePayRequest.CreateButtonJson(_merchant));

	[Fact]
	public void CreatePaymentJson_RequestWithoutItems_HasMerchantCardTokenizationAndFinalTotal() =>
		JsonAssert.Equal(
			"""
			{
			  "apiVersion": 2,
			  "apiVersionMinor": 0,
			  "merchantInfo": { "merchantName": "Example Shop" },
			  "allowedPaymentMethods": [
			    {
			      "type": "CARD",
			      "parameters": {
			        "allowedAuthMethods": ["PAN_ONLY", "CRYPTOGRAM_3DS"],
			        "allowedCardNetworks": ["VISA", "MASTERCARD"]
			      },
			      "tokenizationSpecification": {
			        "type": "PAYMENT_GATEWAY",
			        "parameters": { "gateway": "example", "gatewayMerchantId": "exampleGatewayMerchantId" }
			      }
			    }
			  ],
			  "transactionInfo": {
			    "countryCode": "DE",
			    "currencyCode": "EUR",
			    "totalPriceStatus": "FINAL",
			    "totalPrice": "24.99"
			  }
			}
			""",
			GooglePayRequest.CreatePaymentJson(new PaymentRequest(_merchant, "EUR", 24.99m)));

	[Fact]
	public void CreatePaymentJson_RequestWithItems_ListsThemAndLabelsTheTotalWithTheMerchantName()
	{
		var request = new PaymentRequest(_merchant, "EUR", 19.99m)
		{
			Items = [new PaymentItem("T-shirt", 19.99m), new PaymentItem("Shipping", 5m), new PaymentItem("Discount", -5m)],
		};

		var transaction = JsonNode.Parse(GooglePayRequest.CreatePaymentJson(request))!["transactionInfo"]!;

		JsonAssert.Equal(
			"""
			{
			  "countryCode": "DE",
			  "currencyCode": "EUR",
			  "totalPriceStatus": "FINAL",
			  "totalPrice": "19.99",
			  "totalPriceLabel": "Example Shop",
			  "displayItems": [
			    { "label": "T-shirt", "type": "LINE_ITEM", "price": "19.99" },
			    { "label": "Shipping", "type": "LINE_ITEM", "price": "5.00" },
			    { "label": "Discount", "type": "LINE_ITEM", "price": "-5.00" }
			  ]
			}
			""",
			transaction.ToJsonString());
	}

	[Fact]
	public void CreatePaymentJson_GatewayParameters_FollowTheGatewayInTheTokenization()
	{
		var merchant = new PaymentMerchant("Example Shop", "US", [PaymentNetwork.Visa])
		{
			GooglePay = new GooglePaySettings(GooglePayEnvironment.Production, "stripe")
			{
				GatewayParameters = new Dictionary<string, string>
				{
					["stripe:version"] = "2018-10-31",
					["stripe:publishableKey"] = "pk_test_example",
				},
			},
		};

		var tokenization = JsonNode.Parse(GooglePayRequest.CreatePaymentJson(new PaymentRequest(merchant, "USD", 1m)))!["allowedPaymentMethods"]![0]!["tokenizationSpecification"]!;

		JsonAssert.Equal(
			"""
			{
			  "type": "PAYMENT_GATEWAY",
			  "parameters": { "gateway": "stripe", "stripe:version": "2018-10-31", "stripe:publishableKey": "pk_test_example" }
			}
			""",
			tokenization.ToJsonString());
	}

	[Theory]
	[InlineData(GooglePayAuthMethods.PanOnly, "[\"PAN_ONLY\"]")]
	[InlineData(GooglePayAuthMethods.Cryptogram3ds, "[\"CRYPTOGRAM_3DS\"]")]
	public void CreateReadinessJson_OneAuthMethod_AllowsOnlyThatOne(GooglePayAuthMethods authMethods, string expected)
	{
		var merchant = new PaymentMerchant("Example Shop", "DE", [PaymentNetwork.Visa])
		{
			GooglePay = new GooglePaySettings(GooglePayEnvironment.Test, "example") { AuthMethods = authMethods },
		};

		var parameters = JsonNode.Parse(GooglePayRequest.CreateReadinessJson(merchant))!["allowedPaymentMethods"]![0]!["parameters"]!;

		JsonAssert.Equal(expected, parameters["allowedAuthMethods"]!.ToJsonString());
	}

	[Fact]
	public void CreatePaymentJson_NameWithQuotesAndNonAsciiLetters_SurvivesTheRoundTrip()
	{
		var merchant = new PaymentMerchant("Café \"Zum Löwen\" <& Söhne>", "DE", [PaymentNetwork.Visa]) { GooglePay = _merchant.GooglePay };

		var json = JsonNode.Parse(GooglePayRequest.CreatePaymentJson(new PaymentRequest(merchant, "EUR", 1m)))!;

		Assert.Equal("Café \"Zum Löwen\" <& Söhne>", json["merchantInfo"]!["merchantName"]!.GetValue<string>());
	}

	[Fact]
	public void CreatePaymentJson_MerchantWithoutGooglePaySettings_Throws()
	{
		var merchant = new PaymentMerchant("Example Shop", "DE", [PaymentNetwork.Visa]);

		Assert.Throws<ArgumentException>(() => GooglePayRequest.CreatePaymentJson(new PaymentRequest(merchant, "EUR", 1m)));
	}
}
