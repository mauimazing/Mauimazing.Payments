namespace Mauimazing.Payments;

/// <summary>
/// The appearance of a <see cref="PayButton"/>: a dark or a light button.
/// </summary>
/// <remarks>
/// The providers ask for a dark button on a light background and for a light button on a dark background.
/// </remarks>
public enum PayButtonAppearance
{
	/// <summary>
	/// The button follows the theme of the app: it is dark while the app shows its light theme, and light while the
	/// app shows its dark theme.
	/// </summary>
	Automatic = 0,

	/// <summary>
	/// A dark button, which belongs on a light background.
	/// </summary>
	Dark = 1,

	/// <summary>
	/// A light button, which belongs on a dark background.
	/// </summary>
	Light = 2,
}
