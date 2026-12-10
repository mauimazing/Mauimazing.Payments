using PassKit;

namespace Mauimazing.Payments;

internal sealed partial class PaymentSheetImplementation
{
	public bool IsSupported => PKPaymentAuthorizationController.CanMakePayments;

	private static partial PaymentProvider? Provider => PaymentProvider.ApplePay;

	private static partial Version? IosVersion => Environment.OSVersion.Version;

	private static partial Task<bool> CanMakePaymentsOnMainThreadAsync(PaymentMerchant merchant, CancellationToken cancellationToken) =>
		Task.FromResult(PKPaymentAuthorizationController.CanMakePaymentsUsingNetworks(GetNetworks(merchant)));

	private static partial void ShowSheetOnMainThread(PaymentRequest request, PaymentFlow flow) =>
		ApplePaySheet.Show(request, GetNetworks(request.Merchant), flow);

	private static string[] GetNetworks(PaymentMerchant merchant) =>
		[.. PaymentNetworkMap.GetApplePayIdentifiers(merchant.Networks, IosVersion)];
}
