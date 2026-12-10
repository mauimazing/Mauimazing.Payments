using System.Collections.Frozen;
using System.Globalization;

namespace Mauimazing.Payments;

internal static class PaymentValidation
{
	public static string RequireLetterCode(string code, int length, string parameterName)
	{
		ArgumentNullException.ThrowIfNull(code, parameterName);

		if (code.Length != length || !code.All(char.IsAsciiLetter))
		{
			throw new ArgumentException($"The code '{code}' doesn't consist of {length} letters.", parameterName);
		}

		return code.ToUpperInvariant();
	}

	public static IReadOnlySet<PaymentNetwork> RequireNetworks(IEnumerable<PaymentNetwork> networks, string parameterName)
	{
		ArgumentNullException.ThrowIfNull(networks, parameterName);

		var set = networks.ToFrozenSet();

		if (set.Count == 0)
		{
			throw new ArgumentException("A merchant accepts at least one payment network.", parameterName);
		}

		foreach (var network in set)
		{
			if (!Enum.IsDefined(network))
			{
				throw new ArgumentException($"The value {(int)network} is not a value of {nameof(PaymentNetwork)}.", parameterName);
			}
		}

		return set;
	}

	public static bool CanUse(PaymentMerchant merchant, PaymentProvider provider, Version? iosVersion = null) =>
		FindProblem(merchant, provider, iosVersion) is null;

	public static void ThrowIfUnusable(PaymentRequest request, PaymentProvider provider, string parameterName, Version? iosVersion = null)
	{
		if (FindProblem(request.Merchant, provider, iosVersion) is { } problem)
		{
			throw new ArgumentException(problem, parameterName);
		}

		if (provider != PaymentProvider.GooglePay)
		{
			return;
		}

		if (!GooglePayAmount.HasAtMostTwoDecimals(request.Total))
		{
			throw new ArgumentException(
				$"Google Pay takes amounts with at most two decimals, and the total is {request.Total.ToString(CultureInfo.InvariantCulture)}.",
				parameterName);
		}

		foreach (var item in request.Items)
		{
			if (!GooglePayAmount.HasAtMostTwoDecimals(item.Amount))
			{
				throw new ArgumentException(
					$"Google Pay takes amounts with at most two decimals, and the line item '{item.Label}' has {item.Amount.ToString(CultureInfo.InvariantCulture)}.",
					parameterName);
			}
		}
	}

	private static string? FindProblem(PaymentMerchant merchant, PaymentProvider provider, Version? iosVersion)
	{
		var (name, member, hasSettings, knowsNetwork) = provider switch
		{
			PaymentProvider.GooglePay => (
				"Google Pay",
				nameof(PaymentMerchant.GooglePay),
				merchant.GooglePay is not null,
				PaymentNetworkMap.GetGooglePayNames(merchant.Networks).Count > 0),
			_ => (
				"Apple Pay",
				nameof(PaymentMerchant.ApplePay),
				merchant.ApplePay is not null,
				PaymentNetworkMap.GetApplePayIdentifiers(merchant.Networks, iosVersion).Count > 0),
		};

		if (!hasSettings)
		{
			return $"The merchant has no settings for {name}. Set {nameof(PaymentMerchant)}.{member}.";
		}

		if (knowsNetwork)
		{
			return null;
		}

		var version = provider == PaymentProvider.ApplePay && iosVersion is not null ? $" on iOS {iosVersion.ToString(2)}" : string.Empty;

		return $"{name}{version} knows none of the payment networks of the merchant.";
	}
}
