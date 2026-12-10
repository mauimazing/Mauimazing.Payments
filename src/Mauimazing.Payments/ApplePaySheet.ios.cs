using Foundation;
using ObjCRuntime;
using PassKit;

namespace Mauimazing.Payments;

internal sealed class ApplePaySheet : NSObject, IPKPaymentAuthorizationControllerDelegate
{
	private static ApplePaySheet? _open;

	private readonly PKPaymentAuthorizationController _controller;

	private readonly PaymentFlow _flow;

	private readonly string _merchantIdentifier;

	private bool _isPresented;

	private bool _isAuthorizing;

	private bool _isDismissed;

	private ApplePaySheet(PaymentRequest request, string[] networks, PaymentFlow flow)
	{
		_flow = flow;
		_merchantIdentifier = RequireSettings(request.Merchant).MerchantIdentifier;

		using var paymentRequest = CreateRequest(request, _merchantIdentifier, networks);

		_controller = new PKPaymentAuthorizationController(paymentRequest)
		{
			Delegate = this,
		};
	}

	public static void Show(PaymentRequest request, string[] networks, PaymentFlow flow)
	{
		if (_open is not null)
		{
			throw new InvalidOperationException("The payment sheet of the last payment is still closing.");
		}

		try
		{
			var sheet = new ApplePaySheet(request, networks, flow);

			_open = sheet;
			sheet.Present();
		}
		catch (ObjCException exception)
		{
			_open = null;

			throw ApplePayError.CreateException(exception.Name, exception.Reason, exception);
		}
		catch
		{
			_open = null;

			throw;
		}
	}

	[Export("paymentAuthorizationController:didAuthorizePayment:handler:")]
	public void DidAuthorizePayment(PKPaymentAuthorizationController controller, PKPayment payment, Action<PKPaymentAuthorizationResult> completion)
	{
		_isPresented = true;
		_isAuthorizing = true;

		PaymentToken token;

		try
		{
			token = ReadToken(payment);
		}
		catch (Exception exception)
		{
			_flow.Fail(new PaymentSheetException(
				PaymentSheetError.Unknown,
				$"The result of Apple Pay couldn't be read. ({exception.GetType().Name}: {exception.Message})",
				exception));

			Report(completion, false);

			return;
		}

		_ = ConfirmAsync(token, completion);
	}

	public void DidFinish(PKPaymentAuthorizationController controller) => Dismiss();

	private static ApplePaySettings RequireSettings(PaymentMerchant merchant) =>
		merchant.ApplePay ?? throw new ArgumentException("The merchant has no settings for Apple Pay.", nameof(merchant));

	private static PKPaymentRequest CreateRequest(PaymentRequest request, string merchantIdentifier, string[] networks)
	{
		using var locale = NSLocale.FromLocaleIdentifier("en_US_POSIX");

		return new PKPaymentRequest
		{
			MerchantIdentifier = merchantIdentifier,
			CountryCode = request.Merchant.CountryCode,
			CurrencyCode = request.CurrencyCode,
			MerchantCapabilities = PKMerchantCapability.ThreeDS,
			SupportedNetworks = [.. networks.Select(static network => new NSString(network))],
			PaymentSummaryItems =
			[
				.. ApplePaySummary.Create(request).Select(line => PKPaymentSummaryItem.Create(line.Label, new NSDecimalNumber(line.Amount, locale))),
			],
		};
	}

	private static PaymentToken ReadToken(PKPayment payment)
	{
		var token = payment.Token;
		var method = token.PaymentMethod;

		return ApplePayResult.CreateToken(token.PaymentData?.ToArray(), token.TransactionIdentifier, method?.Network, method?.DisplayName);
	}

	private void Present()
	{
		_controller.Present(isPresented => MainThread.BeginInvokeOnMainThread(() => OnPresented(isPresented)));

		_flow.Completion.ContinueWith(
			static (_, state) => MainThread.BeginInvokeOnMainThread(((ApplePaySheet)state!).DismissIfFlowCompleted),
			this,
			CancellationToken.None,
			TaskContinuationOptions.ExecuteSynchronously,
			TaskScheduler.Default);
	}

	private void OnPresented(bool isPresented)
	{
		if (!isPresented)
		{
			_isDismissed = true;

			MarkClosed();

			_flow.Fail(ApplePayError.CreateNotShownException(_merchantIdentifier));

			return;
		}

		_isPresented = true;

		DismissIfFlowCompleted();
	}

	private void DismissIfFlowCompleted()
	{
		if (_isPresented && !_isAuthorizing && _flow.Completion.IsCompleted)
		{
			Dismiss();
		}
	}

	private async Task ConfirmAsync(PaymentToken token, Action<PKPaymentAuthorizationResult> completion)
	{
		var succeeded = await _flow.ConfirmAsync(token).ConfigureAwait(false);

		MainThread.BeginInvokeOnMainThread(() => Report(completion, succeeded));
	}

	private void Report(Action<PKPaymentAuthorizationResult> completion, bool succeeded)
	{
		_isAuthorizing = false;

		using var result = new PKPaymentAuthorizationResult(
			succeeded ? PKPaymentAuthorizationStatus.Success : PKPaymentAuthorizationStatus.Failure,
			null);

		completion(result);

		DismissIfFlowCompleted();
	}

	private void Dismiss()
	{
		if (_isDismissed)
		{
			return;
		}

		_isDismissed = true;

		_controller.Dismiss(() => MainThread.BeginInvokeOnMainThread(OnDismissed));
	}

	private void OnDismissed()
	{
		MarkClosed();

		_flow.Close();
	}

	private void MarkClosed()
	{
		if (ReferenceEquals(_open, this))
		{
			_open = null;
		}
	}
}
