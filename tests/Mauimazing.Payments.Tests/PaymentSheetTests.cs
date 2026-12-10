namespace Mauimazing.Payments.Tests;

public sealed class PaymentSheetTests : IDisposable
{
	public void Dispose() => PaymentSheet.SetDefault(null);

	[Fact]
	public void Default_ReturnsSameInstance()
	{
		var first = PaymentSheet.Default;
		var second = PaymentSheet.Default;

		Assert.Same(first, second);
	}

	[Fact]
	public void Default_OnPlatformNeutralTarget_IsNotSupported() =>
		Assert.False(PaymentSheet.Default.IsSupported);

	[Fact]
	public void SetDefault_ReplacesDefaultImplementation()
	{
		var fake = new FakePaymentSheet();

		PaymentSheet.SetDefault(fake);

		Assert.Same(fake, PaymentSheet.Default);
	}

	[Fact]
	public void UseMauimazingPayments_RegistersDefaultAsSingleton()
	{
		var fake = new FakePaymentSheet();
		PaymentSheet.SetDefault(fake);

		var builder = MauiApp.CreateBuilder(useDefaults: false).UseMauimazingPayments();
		using var services = builder.Services.BuildServiceProvider();

		Assert.Same(fake, services.GetRequiredService<IPaymentSheet>());
	}

	private sealed class FakePaymentSheet : IPaymentSheet
	{
		public bool IsSupported => true;
	}
}
