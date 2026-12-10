using Android.Content;
using Android.Gms.Wallet;

namespace Mauimazing.Payments;

internal static class GooglePayClient
{
	public static PaymentsClient Create(Context context, GooglePayEnvironment environment)
	{
		using var builder = new WalletClass.WalletOptions.Builder();

		builder.SetEnvironment(environment == GooglePayEnvironment.Production
			? WalletConstants.EnvironmentProduction
			: WalletConstants.EnvironmentTest);

		using var options = builder.Build();

		return WalletClass.GetPaymentsClient(context, options);
	}
}
