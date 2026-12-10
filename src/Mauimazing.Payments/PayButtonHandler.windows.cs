using Microsoft.Maui.Handlers;
using Microsoft.UI.Xaml;

namespace Mauimazing.Payments;

internal sealed partial class PayButtonHandler : ViewHandler<PayButton, FrameworkElement>
{
	protected override FrameworkElement CreatePlatformView() => new Microsoft.UI.Xaml.Controls.Border();

	private static partial void MapButton(PayButtonHandler handler, PayButton button)
	{
	}
}
