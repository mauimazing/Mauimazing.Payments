using System.Collections.ObjectModel;

namespace Mauimazing.Payments;

/// <summary>
/// The settings of a <see cref="PaymentMerchant"/> for Google Pay: the environment, and the payment processor that
/// Google encrypts the payment token for.
/// </summary>
/// <remarks>
/// Your payment processor documents the values for <see cref="Gateway"/>, <see cref="GatewayMerchantId"/> and
/// <see cref="GatewayParameters"/>. Google calls the payment processor a gateway, which is where the names of these
/// members come from.
/// </remarks>
public sealed class GooglePaySettings
{
	internal const string GatewayParameter = "gateway";

	internal const string GatewayMerchantIdParameter = "gatewayMerchantId";

	private const GooglePayAuthMethods AllAuthMethods = GooglePayAuthMethods.PanOnly | GooglePayAuthMethods.Cryptogram3ds;

	/// <summary>
	/// Initializes a new instance of the <see cref="GooglePaySettings"/> class.
	/// </summary>
	/// <param name="environment">The environment of Google Pay that the payments run in.</param>
	/// <param name="gateway">The name that Google knows the payment processor by, such as <c>example</c>.</param>
	/// <exception cref="ArgumentOutOfRangeException">
	/// <paramref name="environment"/> is not a value of <see cref="GooglePayEnvironment"/>.
	/// </exception>
	/// <exception cref="ArgumentNullException"><paramref name="gateway"/> is <see langword="null"/>.</exception>
	/// <exception cref="ArgumentException">
	/// <paramref name="gateway"/> is empty or consists only of white-space characters.
	/// </exception>
	public GooglePaySettings(GooglePayEnvironment environment, string gateway)
	{
		if (!Enum.IsDefined(environment))
		{
			throw new ArgumentOutOfRangeException(nameof(environment), environment, "The environment is not a value of GooglePayEnvironment.");
		}

		ArgumentException.ThrowIfNullOrWhiteSpace(gateway);

		Environment = environment;
		Gateway = gateway;
	}

	/// <summary>
	/// Gets the environment of Google Pay that the payments run in.
	/// </summary>
	/// <remarks>
	/// <see cref="GooglePayEnvironment.Test"/> works without any registration, and the payment processor
	/// <c>example</c> returns a fixed payment token in it.
	/// </remarks>
	public GooglePayEnvironment Environment { get; }

	/// <summary>
	/// Gets the name that Google knows the payment processor by.
	/// </summary>
	public string Gateway { get; }

	/// <summary>
	/// Gets the identifier of the merchant at the payment processor, or <see langword="null"/> when the payment
	/// processor identifies the merchant through <see cref="GatewayParameters"/>. The default is
	/// <see langword="null"/>.
	/// </summary>
	/// <exception cref="ArgumentException">The value is empty or consists only of white-space characters.</exception>
	public string? GatewayMerchantId
	{
		get;
		init
		{
			if (value is not null)
			{
				ArgumentException.ThrowIfNullOrWhiteSpace(value);
			}

			field = value;
		}
	}

	/// <summary>
	/// Gets the parameters that the payment processor asks for in addition to <see cref="Gateway"/> and
	/// <see cref="GatewayMerchantId"/>. The default is an empty dictionary.
	/// </summary>
	/// <exception cref="ArgumentNullException">The value is <see langword="null"/>.</exception>
	/// <exception cref="ArgumentException">
	/// The value has a parameter with an empty name, without a value, or with the name <c>gateway</c> or
	/// <c>gatewayMerchantId</c>, which <see cref="Gateway"/> and <see cref="GatewayMerchantId"/> hold.
	/// </exception>
	public IReadOnlyDictionary<string, string> GatewayParameters
	{
		get;
		init
		{
			ArgumentNullException.ThrowIfNull(value);

			var copy = new Dictionary<string, string>(StringComparer.Ordinal);

			foreach (var (name, parameter) in value)
			{
				if (string.IsNullOrWhiteSpace(name) || parameter is null)
				{
					throw new ArgumentException("A parameter of the payment processor needs a name and a value.", nameof(value));
				}

				if (name is GatewayParameter or GatewayMerchantIdParameter)
				{
					throw new ArgumentException(
						$"The parameter '{name}' has a member of its own. Set {nameof(Gateway)} or {nameof(GatewayMerchantId)} instead.",
						nameof(value));
				}

				copy[name] = parameter;
			}

			field = copy.AsReadOnly();
		}
	} = ReadOnlyDictionary<string, string>.Empty;

	/// <summary>
	/// Gets the card sources that the user can pay from. The default is both
	/// <see cref="GooglePayAuthMethods.PanOnly"/> and <see cref="GooglePayAuthMethods.Cryptogram3ds"/>.
	/// </summary>
	/// <remarks>
	/// Set <see cref="GooglePayAuthMethods.Cryptogram3ds"/> alone to offer only the cards on the device, which need
	/// no second authentication step at the payment processor.
	/// </remarks>
	/// <exception cref="ArgumentException">
	/// The value is <see cref="GooglePayAuthMethods.None"/> or has a flag that <see cref="GooglePayAuthMethods"/>
	/// doesn't define.
	/// </exception>
	public GooglePayAuthMethods AuthMethods
	{
		get;
		init
		{
			if (value == GooglePayAuthMethods.None || (value & ~AllAuthMethods) != 0)
			{
				throw new ArgumentException("The card sources need at least one value of GooglePayAuthMethods, and only values that it defines.", nameof(value));
			}

			field = value;
		}
	} = AllAuthMethods;
}
