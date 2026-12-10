using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Mauimazing.Payments;

/// <summary>
/// Extension methods for registering Mauimazing.Payments with a <see cref="MauiAppBuilder"/>.
/// </summary>
public static class MauiAppBuilderExtensions
{
	/// <summary>
	/// Registers <see cref="IPaymentSheet"/> as a singleton that resolves to <see cref="PaymentSheet.Default"/>, and
	/// the handler that draws a <see cref="PayButton"/>.
	/// </summary>
	/// <param name="builder">The <see cref="MauiAppBuilder"/> to configure.</param>
	/// <returns>The same <paramref name="builder"/> instance, so calls can be chained.</returns>
	/// <remarks>
	/// A page with a <see cref="PayButton"/> needs this call, because .NET MAUI can't create the view without its
	/// handler.
	/// </remarks>
	/// <exception cref="ArgumentNullException"><paramref name="builder"/> is <see langword="null"/>.</exception>
	public static MauiAppBuilder UseMauimazingPayments(this MauiAppBuilder builder)
	{
		ArgumentNullException.ThrowIfNull(builder);

		builder.Services.TryAddSingleton(static _ => PaymentSheet.Default);
		builder.ConfigureMauiHandlers(static handlers => handlers.AddHandler<PayButton, PayButtonHandler>());

		return builder;
	}
}
