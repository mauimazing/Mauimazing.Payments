using System.Globalization;

namespace Mauimazing.Payments;

internal static class GooglePayAmount
{
	public static bool HasAtMostTwoDecimals(decimal amount) => decimal.Round(amount, 2) == amount;

	public static string Format(decimal amount)
	{
		if (!HasAtMostTwoDecimals(amount))
		{
			throw new ArgumentOutOfRangeException(nameof(amount), amount, "Google Pay takes amounts with at most two decimals.");
		}

		return amount == decimal.Zero ? "0.00" : amount.ToString("0.00", CultureInfo.InvariantCulture);
	}
}
