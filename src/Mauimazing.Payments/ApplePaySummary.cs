using System.Globalization;

namespace Mauimazing.Payments;

internal static class ApplePaySummary
{
	public static IReadOnlyList<(string Label, string Amount)> Create(PaymentRequest request)
	{
		var lines = new List<(string Label, string Amount)>(request.Items.Count + 1);

		foreach (var item in request.Items)
		{
			lines.Add((item.Label, Format(item.Amount)));
		}

		lines.Add((request.Merchant.Name, Format(request.Total)));

		return lines;
	}

	private static string Format(decimal amount) => amount.ToString(CultureInfo.InvariantCulture);
}
