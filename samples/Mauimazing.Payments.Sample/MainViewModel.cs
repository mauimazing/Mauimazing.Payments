using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace Mauimazing.Payments.Sample;

public sealed class MainViewModel : INotifyPropertyChanged
{
	private static readonly PaymentMerchant _merchant = new("Mauimazing Sample Shop", "DE", [PaymentNetwork.Visa, PaymentNetwork.Mastercard, PaymentNetwork.AmericanExpress])
	{
		ApplePay = new ApplePaySettings("merchant.com.mauimazing.payments.sample"),
		GooglePay = new GooglePaySettings(GooglePayEnvironment.Test, "example") { GatewayMerchantId = "exampleGatewayMerchantId" },
	};

	private static readonly PaymentRequest _request = new(_merchant, "EUR", 24.99m)
	{
		Items = [new PaymentItem("T-shirt", 19.99m), new PaymentItem("Shipping", 5.00m)],
	};

	private readonly IPaymentSheet _paymentSheet;

	private PayButtonLabel _label = PayButtonLabel.Buy;

	private PayButtonAppearance _appearance = PayButtonAppearance.Automatic;

	private int _cornerRadius = -1;

	private bool _chargeSucceeds = true;

	private bool _isPaying;

	private bool _hasCheckedForCard;

	private int _attempts;

	private string _canMakePaymentsResult = "…";

	private string _paymentStatus;

	private string _result = string.Empty;

	private PaymentToken? _token;

	public MainViewModel(IPaymentSheet paymentSheet)
	{
		ArgumentNullException.ThrowIfNull(paymentSheet);

		_paymentSheet = paymentSheet;

		var device = DeviceInfo.Current;
		var isApplePay = device.Platform == DevicePlatform.iOS;

		IsSupported = paymentSheet.IsSupported;
		HasPayButton = IsSupported && device.Platform == DevicePlatform.Android;
		HasPlainButton = IsSupported && isApplePay;
		StatusGlyph = IsSupported ? "✓" : "✕";
		StatusTitle = IsSupported ? "The payment sheet is supported" : "The payment sheet isn't supported";
		StatusDetail = GetStatusDetail(IsSupported, device.Platform);

		InjectedResult = FormatBool(IsSupported);
		StaticResult = FormatBool(PaymentSheet.Default.IsSupported);
		SameInstanceResult = FormatBool(ReferenceEquals(paymentSheet, PaymentSheet.Default));

		Platform = $"{device.Platform} {device.VersionString}";
		Model = $"{device.Manufacturer} {device.Model}";
		Idiom = device.Idiom.ToString();
		DeviceKind = device.DeviceType == DeviceType.Virtual ? "Emulator or simulator" : "Physical device";

		MerchantName = _merchant.Name;
		ProviderSettingName = isApplePay ? "Merchant identifier" : "Payment processor";
		ProviderSettingValue = isApplePay
			? _merchant.ApplePay?.MerchantIdentifier ?? "None"
			: $"{_merchant.GooglePay?.Gateway} in Google's test environment";
		RequestCaption = isApplePay
			? "The button shows the payment sheet of Apple Pay. The iOS Simulator charges no card. A tap calls paymentSheet.RequestPaymentAsync(request, processPayment)."
			: "The pay button shows the payment sheet in Google's test environment, where no card is charged. A tap calls paymentSheet.RequestPaymentAsync(request, processPayment).";
		Items = string.Join(", ", _request.Items.Select(item => $"{item.Label} {FormatAmount(item.Amount)}"));
		Total = $"{FormatAmount(_request.Total)} {_request.CurrencyCode}";

		_paymentStatus = (IsSupported, isApplePay) switch
		{
			(false, _) => "This device can't show a payment sheet.",
			(true, true) => "Tap the button to show the payment sheet of Apple Pay.",
			(true, false) => "Tap the pay button to show the payment sheet of Google Pay.",
		};

		PayCommand = new Command(async () => await PayAsync(), () => IsSupported && !IsPaying);
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public Command PayCommand { get; }

	public bool IsSupported { get; }

	public bool HasPayButton { get; }

	public bool HasPlainButton { get; }

	public string StatusGlyph { get; }

	public string StatusTitle { get; }

	public string StatusDetail { get; }

	public string MerchantName { get; }

	public string ProviderSettingName { get; }

	public string ProviderSettingValue { get; }

	public string RequestCaption { get; }

	public string Items { get; }

	public string Total { get; }

	public PaymentMerchant Merchant { get; } = _merchant;

	public IReadOnlyList<PayButtonLabel> Labels { get; } = Enum.GetValues<PayButtonLabel>();

	public IReadOnlyList<PayButtonAppearance> Appearances { get; } = Enum.GetValues<PayButtonAppearance>();

	public IReadOnlyList<int> CornerRadii { get; } = [-1, 0, 4, 8, 16, 24];

	public PayButtonLabel Label
	{
		get => _label;
		set => SetProperty(ref _label, value);
	}

	public PayButtonAppearance Appearance
	{
		get => _appearance;
		set => SetProperty(ref _appearance, value);
	}

	public int CornerRadius
	{
		get => _cornerRadius;
		set => SetProperty(ref _cornerRadius, value);
	}

	public bool ChargeSucceeds
	{
		get => _chargeSucceeds;
		set => SetProperty(ref _chargeSucceeds, value);
	}

	public bool IsPaying
	{
		get => _isPaying;
		private set
		{
			if (SetProperty(ref _isPaying, value))
			{
				PayCommand.ChangeCanExecute();
			}
		}
	}

	public string PaymentStatus
	{
		get => _paymentStatus;
		private set => SetProperty(ref _paymentStatus, value);
	}

	public bool HasToken => _token is not null;

	public string TokenProvider => _token?.Provider.ToString() ?? string.Empty;

	public string TokenData => _token switch
	{
		null => string.Empty,
		{ Data.Length: 0 } => "Empty",
		_ => _token.Data,
	};

	public string TokenNetwork => _token is null ? string.Empty : _token.Network ?? "None";

	public string TokenDescription => _token is null ? string.Empty : _token.Description ?? "None";

	public string TokenTransactionId => _token is null ? string.Empty : _token.TransactionId ?? "None";

	public string Result
	{
		get => _result;
		private set => SetProperty(ref _result, value);
	}

	public string CanMakePaymentsResult
	{
		get => _canMakePaymentsResult;
		private set => SetProperty(ref _canMakePaymentsResult, value);
	}

	public string InjectedResult { get; }

	public string StaticResult { get; }

	public string SameInstanceResult { get; }

	public string Platform { get; }

	public string Model { get; }

	public string Idiom { get; }

	public string DeviceKind { get; }

	public async Task CheckForCardAsync()
	{
		if (_hasCheckedForCard)
		{
			return;
		}

		_hasCheckedForCard = true;

		if (!IsSupported)
		{
			CanMakePaymentsResult = "not supported";

			return;
		}

		try
		{
			CanMakePaymentsResult = FormatBool(await _paymentSheet.CanMakePaymentsAsync(_merchant));
		}
		catch (Exception exception)
		{
			CanMakePaymentsResult = exception.GetType().Name;
		}
	}

	private async Task PayAsync()
	{
		IsPaying = true;
		_attempts = 0;
		SetToken(null);
		Result = string.Empty;
		PaymentStatus = "Waiting for the payment sheet…";

		try
		{
			var succeeded = await _paymentSheet.RequestPaymentAsync(_request, ChargeAsync);

			Result = FormatBool(succeeded);
			PaymentStatus = succeeded
				? "The payment succeeded. A server would have charged the card with the payment token."
				: "The payment failed, because the callback reported that the charge was declined.";
		}
		catch (OperationCanceledException)
		{
			Result = nameof(OperationCanceledException);
			PaymentStatus = "The payment sheet was closed before the payment was confirmed.";
		}
		catch (PaymentSheetException exception)
		{
			Result = nameof(PaymentSheetException);
			PaymentStatus = $"The payment sheet failed with {nameof(PaymentSheetError)}.{exception.Error}: {exception.Message}";
		}
		catch (Exception exception)
		{
			Result = exception.GetType().Name;
			PaymentStatus = $"The payment failed: {exception.Message}";
		}
		finally
		{
			IsPaying = false;
		}
	}

	private async Task<bool> ChargeAsync(PaymentToken token, CancellationToken cancellationToken)
	{
		SetToken(token);
		PaymentStatus = ++_attempts == 1
			? "The callback has the payment token. A server would charge the card now…"
			: $"The callback has the payment token of attempt {_attempts}. A server would charge the card now…";

		await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);

		return ChargeSucceeds;
	}

	private void SetToken(PaymentToken? token)
	{
		_token = token;

		OnPropertyChanged(nameof(HasToken));
		OnPropertyChanged(nameof(TokenProvider));
		OnPropertyChanged(nameof(TokenData));
		OnPropertyChanged(nameof(TokenNetwork));
		OnPropertyChanged(nameof(TokenDescription));
		OnPropertyChanged(nameof(TokenTransactionId));
	}

	private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
	{
		if (EqualityComparer<T>.Default.Equals(field, value))
		{
			return false;
		}

		field = value;
		OnPropertyChanged(propertyName);

		return true;
	}

	private void OnPropertyChanged(string? propertyName) =>
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

	private static string FormatBool(bool value) => value ? "true" : "false";

	private static string FormatAmount(decimal amount) => amount.ToString("0.00", CultureInfo.InvariantCulture);

	private static string GetStatusDetail(bool isSupported, DevicePlatform platform)
	{
		if (platform == DevicePlatform.Android)
		{
			return isSupported
				? "Google Play services can show the payment sheet of Google Pay on this device."
				: "Google Play services are missing, turned off or out of date, so Google Pay can't show its payment sheet.";
		}

		if (platform == DevicePlatform.iOS)
		{
			return isSupported
				? "This device supports Apple Pay, and its restrictions allow payments."
				: "This device doesn't support Apple Pay, or its restrictions don't allow payments.";
		}

		return "The plugin shows no payment sheet on this platform.";
	}
}
