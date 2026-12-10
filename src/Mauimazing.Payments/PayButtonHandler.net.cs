using Microsoft.Maui.Handlers;

namespace Mauimazing.Payments;

internal sealed partial class PayButtonHandler : ViewHandler<PayButton, object>
{
	protected override object CreatePlatformView() => new();

	private static partial void MapButton(PayButtonHandler handler, PayButton button)
	{
	}
}
