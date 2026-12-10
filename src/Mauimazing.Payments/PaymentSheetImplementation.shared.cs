namespace Mauimazing.Payments;

internal sealed partial class PaymentSheetImplementation : IPaymentSheet
{
	private readonly PaymentFlowSlot _slot = new();

	private static partial PaymentProvider? Provider { get; }

	private static partial Version? IosVersion { get; }

	public Task<bool> CanMakePaymentsAsync(PaymentMerchant merchant, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(merchant);

		if (GetRejection(cancellationToken) is { } rejection)
		{
			return rejection;
		}

		if (Provider is not { } provider || !PaymentValidation.CanUse(merchant, provider, IosVersion))
		{
			return Task.FromResult(false);
		}

		return CanMakePaymentsOnPlatformAsync(merchant, cancellationToken);
	}

	public Task<bool> RequestPaymentAsync(
		PaymentRequest request,
		Func<PaymentToken, CancellationToken, Task<bool>> processPayment,
		CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(request);
		ArgumentNullException.ThrowIfNull(processPayment);

		if (Provider is { } provider)
		{
			PaymentValidation.ThrowIfUnusable(request, provider, nameof(request), IosVersion);
		}

		return GetRejection(cancellationToken) ?? RequestPaymentOnPlatformAsync(request, processPayment, cancellationToken);
	}

	private static async Task<bool> CanMakePaymentsOnPlatformAsync(PaymentMerchant merchant, CancellationToken cancellationToken)
	{
		try
		{
			return await MainThread.InvokeOnMainThreadAsync(() => CanMakePaymentsOnMainThreadAsync(merchant, cancellationToken)).ConfigureAwait(false);
		}
		catch (Exception exception) when (exception is not (PaymentSheetException or FeatureNotSupportedException or OperationCanceledException))
		{
			throw new PaymentSheetException(
				PaymentSheetError.Unknown,
				$"The check for a card failed unexpectedly. ({exception.GetType().Name}: {exception.Message})",
				exception);
		}
	}

	private static partial Task<bool> CanMakePaymentsOnMainThreadAsync(PaymentMerchant merchant, CancellationToken cancellationToken);

	private static partial void ShowSheetOnMainThread(PaymentRequest request, PaymentFlow flow);

	private Task<bool>? GetRejection(CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return Task.FromCanceled<bool>(cancellationToken);
		}

		return IsSupported
			? null
			: Task.FromException<bool>(new FeatureNotSupportedException(
				$"This device can't show a payment sheet. Check {nameof(IPaymentSheet)}.{nameof(IsSupported)} first."));
	}

	private async Task<bool> RequestPaymentOnPlatformAsync(
		PaymentRequest request,
		Func<PaymentToken, CancellationToken, Task<bool>> processPayment,
		CancellationToken cancellationToken)
	{
		PaymentFlow flow;

		try
		{
			flow = await MainThread.InvokeOnMainThreadAsync(() => OpenSheetOnMainThread(request, processPayment, cancellationToken)).ConfigureAwait(false);
		}
		catch (Exception exception) when (exception is not (PaymentSheetException or FeatureNotSupportedException or InvalidOperationException or OperationCanceledException))
		{
			throw new PaymentSheetException(
				PaymentSheetError.Unknown,
				$"The payment sheet couldn't be shown. ({exception.GetType().Name}: {exception.Message})",
				exception);
		}

		return await flow.Completion.ConfigureAwait(false);
	}

	private PaymentFlow OpenSheetOnMainThread(
		PaymentRequest request,
		Func<PaymentToken, CancellationToken, Task<bool>> processPayment,
		CancellationToken cancellationToken)
	{
		var flow = _slot.Open(processPayment, cancellationToken);

		if (flow.Completion.IsCompleted)
		{
			return flow;
		}

		try
		{
			ShowSheetOnMainThread(request, flow);
		}
		catch
		{
			flow.Close();

			throw;
		}

		return flow;
	}
}
