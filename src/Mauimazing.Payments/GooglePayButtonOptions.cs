namespace Mauimazing.Payments;

internal sealed record GooglePayButtonOptions(string AllowedPaymentMethods, int ButtonType, int ButtonTheme, int CornerRadius)
{
	public const int TypeBuy = 1;

	public const int TypeBook = 2;

	public const int TypeCheckout = 3;

	public const int TypeDonate = 4;

	public const int TypeOrder = 5;

	public const int TypeSubscribe = 7;

	public const int TypePlain = 8;

	public const int ThemeDark = 1;

	public const int ThemeLight = 2;

	public const int DefaultCornerRadius = 100;

	public static GooglePayButtonOptions? Create(PayButton button, bool isDarkTheme)
	{
		if (button.Merchant is not { } merchant || !PaymentValidation.CanUse(merchant, PaymentProvider.GooglePay))
		{
			return null;
		}

		return new GooglePayButtonOptions(
			GooglePayRequest.CreateButtonJson(merchant),
			GetButtonType(button.Label),
			GetButtonTheme(button.Appearance, isDarkTheme),
			button.CornerRadius < 0 ? DefaultCornerRadius : button.CornerRadius);
	}

	private static int GetButtonType(PayButtonLabel label) =>
		label switch
		{
			PayButtonLabel.Buy => TypeBuy,
			PayButtonLabel.Book => TypeBook,
			PayButtonLabel.Checkout => TypeCheckout,
			PayButtonLabel.Donate => TypeDonate,
			PayButtonLabel.Order => TypeOrder,
			PayButtonLabel.Subscribe => TypeSubscribe,
			_ => TypePlain,
		};

	private static int GetButtonTheme(PayButtonAppearance appearance, bool isDarkTheme) =>
		appearance switch
		{
			PayButtonAppearance.Dark => ThemeDark,
			PayButtonAppearance.Light => ThemeLight,
			_ => isDarkTheme ? ThemeLight : ThemeDark,
		};
}
