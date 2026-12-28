using CoreGraphics;
using PassKit;
using UIKit;

namespace Mauimazing.Payments;

internal sealed class ApplePayButtonView : UIControl
{
	private readonly WeakReference<PayButtonHandler> _handler;

	private PKPaymentButton? _button;

	private ApplePayButtonOptions? _options;

	public ApplePayButtonView(PayButtonHandler handler) =>
		_handler = new WeakReference<PayButtonHandler>(handler);

	public override bool Enabled
	{
		get => base.Enabled;
		set
		{
			base.Enabled = value;

			if (_button is not null)
			{
				_button.Enabled = value;
			}
		}
	}

	public override CGSize SizeThatFits(CGSize size) => _button?.IntrinsicContentSize ?? CGSize.Empty;

	public override void LayoutSubviews()
	{
		base.LayoutSubviews();

		if (_button is not null)
		{
			_button.Frame = Bounds;
		}
	}

	public bool Update(ApplePayButtonOptions options)
	{
		if (options == _options)
		{
			return false;
		}

		Clear();

		var button = new PKPaymentButton((PKPaymentButtonType)options.ButtonType, (PKPaymentButtonStyle)options.ButtonStyle)
		{
			Enabled = Enabled,
			Frame = Bounds,
		};

		if (options.CornerRadius is { } cornerRadius)
		{
			button.CornerRadius = cornerRadius;
		}

		button.TouchUpInside += OnTouchUpInside;

		AddSubview(button);

		_button = button;
		_options = options;

		return true;
	}

	public void Clear()
	{
		if (_button is null)
		{
			return;
		}

		_button.TouchUpInside -= OnTouchUpInside;
		_button.RemoveFromSuperview();
		_button.Dispose();

		_button = null;
		_options = null;
	}

	private static void OnTouchUpInside(object? sender, EventArgs e)
	{
		if (sender is UIView { Superview: ApplePayButtonView view } && view._handler.TryGetTarget(out var handler))
		{
			handler.VirtualView.SendClicked();
		}
	}
}
