namespace Mauimazing.Payments;

/// <summary>
/// Provides static access to the <see cref="IPaymentSheet"/> implementation for the current platform.
/// </summary>
public static class PaymentSheet
{
	private static IPaymentSheet? _defaultImplementation;

	/// <summary>
	/// Gets the default <see cref="IPaymentSheet"/> implementation for the current platform.
	/// </summary>
	public static IPaymentSheet Default =>
		LazyInitializer.EnsureInitialized(ref _defaultImplementation, static () => new PaymentSheetImplementation());

	internal static void SetDefault(IPaymentSheet? implementation) =>
		Volatile.Write(ref _defaultImplementation, implementation);
}
