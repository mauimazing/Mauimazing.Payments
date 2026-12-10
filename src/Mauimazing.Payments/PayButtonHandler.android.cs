using Android.Gms.Wallet.Button;
using Android.Util;
using Android.Views;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;
using GooglePayButton = Android.Gms.Wallet.Button.PayButton;

namespace Mauimazing.Payments;

internal sealed partial class PayButtonHandler : ViewHandler<PayButton, GooglePayButton>
{
	private const string LogTag = "Mauimazing.Payments";

	private Application? _application;

	private GooglePayButtonOptions? _options;

	private PaymentMerchant? _unusableMerchant;

	public override void PlatformArrange(Rect frame)
	{
		if (frame.Width >= 0 && frame.Height >= 0)
		{
			var (left, top, right, bottom) = Context.ToPixels(frame);

			PlatformView.Measure(
				MeasureSpecMode.Exactly.MakeMeasureSpec(right - left),
				MeasureSpecMode.Exactly.MakeMeasureSpec(bottom - top));
		}

		base.PlatformArrange(frame);
	}

	protected override GooglePayButton CreatePlatformView() => new(Context);

	protected override void ConnectHandler(GooglePayButton platformView)
	{
		base.ConnectHandler(platformView);

		platformView.Click += OnClick;

		_application = Application.Current;

		if (_application is not null)
		{
			_application.RequestedThemeChanged += OnRequestedThemeChanged;
		}
	}

	protected override void DisconnectHandler(GooglePayButton platformView)
	{
		platformView.Click -= OnClick;

		if (_application is not null)
		{
			_application.RequestedThemeChanged -= OnRequestedThemeChanged;
			_application = null;
		}

		base.DisconnectHandler(platformView);
	}

	private static partial void MapButton(PayButtonHandler handler, PayButton button) => handler.UpdateButton(button);

	private void OnClick(object? sender, EventArgs e) => VirtualView.SendClicked();

	private void OnRequestedThemeChanged(object? sender, AppThemeChangedEventArgs e) => UpdateButton(VirtualView);

	private void UpdateButton(PayButton button)
	{
		var options = GooglePayButtonOptions.Create(button, _application?.RequestedTheme == AppTheme.Dark);

		WarnAboutUnusableMerchant(options is null ? button.Merchant : null);

		if (options == _options)
		{
			return;
		}

		_options = options;

		if (options is null)
		{
			PlatformView.RemoveAllViews();

			return;
		}

		try
		{
			using var builder = ButtonOptions.NewBuilder();

			builder.SetAllowedPaymentMethods(options.AllowedPaymentMethods);
			builder.SetButtonType(options.ButtonType);
			builder.SetButtonTheme(options.ButtonTheme);
			builder.SetCornerRadius((int)Context.ToPixels(options.CornerRadius));

			using var buttonOptions = builder.Build();

			PlatformView.Initialize(buttonOptions);
		}
		catch (Java.Lang.Throwable exception)
		{
			PlatformView.RemoveAllViews();

			Log.Warn(LogTag, $"Google Pay couldn't draw its pay button, so the view stays empty. ({exception.GetType().Name}: {exception.Message})");
		}
	}

	private void WarnAboutUnusableMerchant(PaymentMerchant? merchant)
	{
		if (merchant is not null && !ReferenceEquals(merchant, _unusableMerchant))
		{
			Log.Warn(LogTag, "The pay button stays empty, because its merchant has no settings for Google Pay or no payment network that Google Pay knows.");
		}

		_unusableMerchant = merchant;
	}
}
