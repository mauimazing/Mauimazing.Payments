namespace Mauimazing.Payments;

internal sealed partial class PaymentSheetImplementation
{
	public bool IsSupported => false;

	private static partial PaymentProvider? Provider => null;

	private static partial Version? IosVersion => null;

	private static partial Task<bool> CanMakePaymentsOnMainThreadAsync(PaymentMerchant merchant, CancellationToken cancellationToken) =>
		Task.FromException<bool>(new FeatureNotSupportedException("This platform has no payment sheet."));

	private static partial void ShowSheetOnMainThread(PaymentRequest request, PaymentFlow flow) =>
		throw new FeatureNotSupportedException("This platform has no payment sheet.");
}
