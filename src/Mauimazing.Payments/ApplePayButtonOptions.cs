namespace Mauimazing.Payments;

internal sealed record ApplePayButtonOptions(int ButtonType, int ButtonStyle, int? CornerRadius)
{
	public const int TypePlain = 0;

	public const int TypeBuy = 1;

	public const int TypeDonate = 4;

	public const int TypeCheckout = 5;

	public const int TypeBook = 6;

	public const int TypeSubscribe = 7;

	public const int TypeOrder = 11;

	public const int StyleWhite = 0;

	public const int StyleBlack = 2;

	public const int StyleAutomatic = 3;

	private const double LogoAspectRatio = 100.0 / 30;

	private const double WordingAspectRatio = 5.5;

	public static ApplePayButtonOptions Create(PayButton button) =>
		new(
			GetButtonType(button.Label),
			GetButtonStyle(button.Appearance),
			button.CornerRadius < 0 ? null : button.CornerRadius);

	public Size GetSize(Size measured, double maximumWidth)
	{
		var aspectRatio = ButtonType == TypePlain ? LogoAspectRatio : WordingAspectRatio;

		return new Size(Math.Max(measured.Width, Math.Min(measured.Height * aspectRatio, maximumWidth)), measured.Height);
	}

	private static int GetButtonType(PayButtonLabel label) =>
		label switch
		{
			PayButtonLabel.Buy => TypeBuy,
			PayButtonLabel.Donate => TypeDonate,
			PayButtonLabel.Checkout => TypeCheckout,
			PayButtonLabel.Book => TypeBook,
			PayButtonLabel.Subscribe => TypeSubscribe,
			PayButtonLabel.Order => TypeOrder,
			_ => TypePlain,
		};

	private static int GetButtonStyle(PayButtonAppearance appearance) =>
		appearance switch
		{
			PayButtonAppearance.Dark => StyleBlack,
			PayButtonAppearance.Light => StyleWhite,
			_ => StyleAutomatic,
		};
}
