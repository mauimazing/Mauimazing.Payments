using Microsoft.Maui.Handlers;
using UIKit;

namespace Mauimazing.Payments;

internal sealed partial class PayButtonHandler : ViewHandler<PayButton, UIView>
{
	protected override UIView CreatePlatformView() => new();

	private static partial void MapButton(PayButtonHandler handler, PayButton button)
	{
	}
}
