using System.Windows.Input;

namespace Mauimazing.Payments;

/// <summary>
/// A view that shows the pay button, the button that the provider draws for opening its payment sheet.
/// </summary>
/// <remarks>
/// <para>
/// The view shows the pay button of Google Pay on Android and of Apple Pay on iOS. The provider draws it in the
/// language of the device. On Mac Catalyst and Windows the view is empty, so a page with the button loads on every
/// platform.
/// </para>
/// <para>
/// Apple asks for a button that is at least 30 units high, and at least 100 units wide for
/// <see cref="PayButtonLabel.Plain"/> and 140 units wide for every other wording. The view asks its layout for that
/// size on iOS, and for more width when it is higher, because the wording grows with the height. Set
/// <see cref="VisualElement.MinimumHeightRequest"/> to make the button as high as the other buttons of the page.
/// </para>
/// <para>
/// The view doesn't open the payment sheet and doesn't hide itself. Handle <see cref="Clicked"/> or set
/// <see cref="Command"/>, and call
/// <see cref="IPaymentSheet.RequestPaymentAsync(PaymentRequest, Func{PaymentToken, CancellationToken, Task{bool}}, CancellationToken)"/>
/// there. Bind <see cref="VisualElement.IsVisible"/> to <see cref="IPaymentSheet.IsSupported"/>, so the button shows
/// only where the payment sheet works.
/// </para>
/// <para>
/// .NET MAUI creates the view through a handler, which
/// <see cref="MauiAppBuilderExtensions.UseMauimazingPayments(MauiAppBuilder)"/> registers.
/// </para>
/// </remarks>
public class PayButton : View
{
	/// <summary>Bindable property for <see cref="Merchant"/>.</summary>
	public static readonly BindableProperty MerchantProperty =
		BindableProperty.Create(nameof(Merchant), typeof(PaymentMerchant), typeof(PayButton));

	/// <summary>Bindable property for <see cref="Label"/>.</summary>
	public static readonly BindableProperty LabelProperty =
		BindableProperty.Create(
			nameof(Label),
			typeof(PayButtonLabel),
			typeof(PayButton),
			PayButtonLabel.Plain,
			validateValue: static (_, value) => Enum.IsDefined((PayButtonLabel)value));

	/// <summary>Bindable property for <see cref="Appearance"/>.</summary>
	public static readonly BindableProperty AppearanceProperty =
		BindableProperty.Create(
			nameof(Appearance),
			typeof(PayButtonAppearance),
			typeof(PayButton),
			PayButtonAppearance.Automatic,
			validateValue: static (_, value) => Enum.IsDefined((PayButtonAppearance)value));

	/// <summary>Bindable property for <see cref="CornerRadius"/>.</summary>
	public static readonly BindableProperty CornerRadiusProperty =
		BindableProperty.Create(nameof(CornerRadius), typeof(int), typeof(PayButton), -1);

	/// <summary>Bindable property for <see cref="Command"/>.</summary>
	public static readonly BindableProperty CommandProperty =
		BindableProperty.Create(
			nameof(Command),
			typeof(ICommand),
			typeof(PayButton),
			propertyChanged: static (bindable, _, newValue) => ((PayButton)bindable).OnCommandChanged((ICommand?)newValue));

	private CommandSubscription? _commandSubscription;

	/// <summary>
	/// Occurs when the user taps the button.
	/// </summary>
	/// <remarks>
	/// A disabled button raises no event. The event comes after <see cref="Command"/> has run.
	/// </remarks>
	public event EventHandler? Clicked;

	/// <summary>
	/// Gets or sets the merchant whose payment networks the button is set up with. The default is
	/// <see langword="null"/>.
	/// </summary>
	/// <remarks>
	/// Google draws its pay button for the payment networks and the card sources of the merchant. On Android the view
	/// stays empty while the merchant is <see langword="null"/>, has no <see cref="PaymentMerchant.GooglePay"/>
	/// settings, or has no payment network that Google Pay knows. Apple's pay button doesn't depend on the merchant.
	/// </remarks>
	public PaymentMerchant? Merchant
	{
		get => (PaymentMerchant?)GetValue(MerchantProperty);
		set => SetValue(MerchantProperty, value);
	}

	/// <summary>
	/// Gets or sets the wording on the button. The default is <see cref="PayButtonLabel.Plain"/>.
	/// </summary>
	/// <remarks>
	/// The view ignores a value that <see cref="PayButtonLabel"/> doesn't define and keeps the wording it has.
	/// </remarks>
	public PayButtonLabel Label
	{
		get => (PayButtonLabel)GetValue(LabelProperty);
		set => SetValue(LabelProperty, value);
	}

	/// <summary>
	/// Gets or sets whether the button is dark or light. The default is <see cref="PayButtonAppearance.Automatic"/>.
	/// </summary>
	/// <remarks>
	/// With <see cref="PayButtonAppearance.Automatic"/> the button follows
	/// <see cref="Application.RequestedTheme"/> and changes when the theme of the app changes. The view ignores a
	/// value that <see cref="PayButtonAppearance"/> doesn't define and keeps the appearance it has.
	/// </remarks>
	public PayButtonAppearance Appearance
	{
		get => (PayButtonAppearance)GetValue(AppearanceProperty);
		set => SetValue(AppearanceProperty, value);
	}

	/// <summary>
	/// Gets or sets the radius of the corners of the button, in device-independent units. The default is <c>-1</c>.
	/// </summary>
	/// <remarks>
	/// A negative value keeps the radius that the provider gives its button. For Google Pay that is 100, which rounds
	/// the short sides of the button completely. For Apple Pay it is 4.
	/// </remarks>
	public int CornerRadius
	{
		get => (int)GetValue(CornerRadiusProperty);
		set => SetValue(CornerRadiusProperty, value);
	}

	/// <summary>
	/// Gets or sets the command that runs when the user taps the button. The default is <see langword="null"/>.
	/// </summary>
	/// <remarks>
	/// The command runs without a parameter. While its <see cref="ICommand.CanExecute(object)"/> method returns
	/// <see langword="false"/>, the button is disabled and ignores taps.
	/// </remarks>
	public ICommand? Command
	{
		get => (ICommand?)GetValue(CommandProperty);
		set => SetValue(CommandProperty, value);
	}

	/// <inheritdoc/>
	protected override bool IsEnabledCore => base.IsEnabledCore && (Command?.CanExecute(null) ?? true);

	internal void SendClicked()
	{
		if (!IsEnabled)
		{
			return;
		}

		Command?.Execute(null);
		Clicked?.Invoke(this, EventArgs.Empty);
	}

	private void OnCommandChanged(ICommand? command)
	{
		_commandSubscription?.Unsubscribe();
		_commandSubscription = command is null ? null : new CommandSubscription(this, command);

		RefreshIsEnabledProperty();
	}

	private sealed class CommandSubscription
	{
		private readonly WeakReference<PayButton> _button;

		private readonly ICommand _command;

		public CommandSubscription(PayButton button, ICommand command)
		{
			_button = new WeakReference<PayButton>(button);
			_command = command;

			command.CanExecuteChanged += OnCanExecuteChanged;
		}

		public void Unsubscribe() => _command.CanExecuteChanged -= OnCanExecuteChanged;

		private void OnCanExecuteChanged(object? sender, EventArgs e)
		{
			if (_button.TryGetTarget(out var button))
			{
				button.RefreshIsEnabledProperty();
			}
			else
			{
				Unsubscribe();
			}
		}
	}
}
