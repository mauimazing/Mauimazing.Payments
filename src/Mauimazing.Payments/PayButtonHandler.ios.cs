using Microsoft.Maui.Handlers;
using Microsoft.Maui.Primitives;

namespace Mauimazing.Payments;

internal sealed partial class PayButtonHandler : ViewHandler<PayButton, ApplePayButtonView>
{
	public override Size GetDesiredSize(double widthConstraint, double heightConstraint)
	{
		var size = base.GetDesiredSize(widthConstraint, heightConstraint);

		IView button = VirtualView;

		return Dimension.IsExplicitSet(button.Width)
			? size
			: ApplePayButtonOptions.Create(VirtualView).GetSize(size, Math.Min(widthConstraint, button.MaximumWidth));
	}

	protected override ApplePayButtonView CreatePlatformView() => new(this);

	protected override void DisconnectHandler(ApplePayButtonView platformView)
	{
		platformView.Clear();

		base.DisconnectHandler(platformView);
	}

	private static partial void MapButton(PayButtonHandler handler, PayButton button)
	{
		if (handler.PlatformView.Update(ApplePayButtonOptions.Create(button)))
		{
			((IView)button).InvalidateMeasure();
		}
	}
}
