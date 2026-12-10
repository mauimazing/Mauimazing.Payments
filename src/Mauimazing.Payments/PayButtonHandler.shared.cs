namespace Mauimazing.Payments;

internal sealed partial class PayButtonHandler
{
	private static readonly PropertyMapper<PayButton, PayButtonHandler> _mapper = new(ViewMapper)
	{
		[nameof(PayButton.Merchant)] = MapButton,
		[nameof(PayButton.Label)] = MapButton,
		[nameof(PayButton.Appearance)] = MapButton,
		[nameof(PayButton.CornerRadius)] = MapButton,
	};

	public PayButtonHandler()
		: base(_mapper)
	{
	}

	private static partial void MapButton(PayButtonHandler handler, PayButton button);
}
