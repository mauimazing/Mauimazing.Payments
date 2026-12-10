namespace Mauimazing.Payments.Sample;

public sealed class MainViewModel
{
	public MainViewModel(IPaymentSheet paymentSheet)
	{
		ArgumentNullException.ThrowIfNull(paymentSheet);

		var device = DeviceInfo.Current;

		IsSupported = paymentSheet.IsSupported;
		StatusGlyph = IsSupported ? "✓" : "✕";
		StatusTitle = IsSupported ? "The payment sheet is supported" : "The payment sheet isn't supported";
		StatusDetail = IsSupported
			? "This device can show a payment sheet."
			: "The plugin doesn't show a payment sheet on this platform.";

		InjectedResult = FormatBool(IsSupported);
		StaticResult = FormatBool(PaymentSheet.Default.IsSupported);
		SameInstanceResult = FormatBool(ReferenceEquals(paymentSheet, PaymentSheet.Default));

		Platform = $"{device.Platform} {device.VersionString}";
		Model = $"{device.Manufacturer} {device.Model}";
		Idiom = device.Idiom.ToString();
		DeviceKind = device.DeviceType == DeviceType.Virtual ? "Emulator or simulator" : "Physical device";
	}

	public bool IsSupported { get; }

	public string StatusGlyph { get; }

	public string StatusTitle { get; }

	public string StatusDetail { get; }

	public string InjectedResult { get; }

	public string StaticResult { get; }

	public string SameInstanceResult { get; }

	public string Platform { get; }

	public string Model { get; }

	public string Idiom { get; }

	public string DeviceKind { get; }

	private static string FormatBool(bool value) => value ? "true" : "false";
}
