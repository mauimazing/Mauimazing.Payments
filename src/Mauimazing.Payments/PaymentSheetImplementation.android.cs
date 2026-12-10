using System.Diagnostics.CodeAnalysis;
using Android.Gms.Common;
using Android.Gms.Common.Apis;
using Android.Gms.Wallet;
using Android.Util;

namespace Mauimazing.Payments;

internal sealed partial class PaymentSheetImplementation
{
	private const string LogTag = "Mauimazing.Payments";

	[DynamicDependency(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor, typeof(PaymentSheetActivity))]
	public PaymentSheetImplementation()
	{
	}

	public bool IsSupported
	{
		get
		{
			try
			{
				return Android.App.Application.Context is { } context
					&& GoogleApiAvailabilityLight.Instance.IsGooglePlayServicesAvailable(context) == ConnectionResult.Success;
			}
			catch (Java.Lang.Throwable)
			{
				return false;
			}
		}
	}

	private static partial PaymentProvider? Provider => PaymentProvider.GooglePay;

	private static partial Version? IosVersion => null;

	private static partial async Task<bool> CanMakePaymentsOnMainThreadAsync(PaymentMerchant merchant, CancellationToken cancellationToken)
	{
		var environment = GooglePayRequest.RequireSettings(merchant).Environment;

		try
		{
			using var request = IsReadyToPayRequest.FromJson(GooglePayRequest.CreateReadinessJson(merchant));
			using var client = GooglePayClient.Create(Android.App.Application.Context, environment);

			var isReady = await client.IsReadyToPayAsync(request).WaitAsync(cancellationToken).ConfigureAwait(false);

			return isReady?.BooleanValue() ?? false;
		}
		catch (Java.Lang.Throwable exception)
		{
			var status = exception is ApiException apiException ? $"status {apiException.StatusCode}: " : string.Empty;

			Log.Warn(LogTag, $"Google Pay couldn't say whether the user has a card, which counts as no card. ({status}{exception.Message})");

			return false;
		}
	}

	private static partial void ShowSheetOnMainThread(PaymentRequest request, PaymentFlow flow)
	{
		var activity = Platform.CurrentActivity
			?? throw new InvalidOperationException("The app has no activity to show the payment sheet in.");

		var environment = GooglePayRequest.RequireSettings(request.Merchant).Environment;

		PaymentSheetActivity.Show(activity, GooglePayRequest.CreatePaymentJson(request), environment, flow);
	}
}
