namespace Mauimazing.Payments.Tests;

public sealed class MauiAppBuilderExtensionsTests
{
	[Fact]
	public void UseMauimazingPayments_NullBuilder_Throws() =>
		Assert.Throws<ArgumentNullException>(() => MauiAppBuilderExtensions.UseMauimazingPayments(null!));

	[Fact]
	public void UseMauimazingPayments_ReturnsSameBuilder()
	{
		var builder = MauiApp.CreateBuilder(useDefaults: false);

		Assert.Same(builder, builder.UseMauimazingPayments());
	}

	[Fact]
	public void UseMauimazingPayments_RegistersAHandlerForThePayButton()
	{
		var builder = MauiApp.CreateBuilder(useDefaults: false).UseMauimazingPayments();
		using var services = builder.Services.BuildServiceProvider();

		var handlers = services.GetService<IMauiHandlersFactory>();

		Assert.NotNull(handlers?.GetHandler(typeof(PayButton)));
	}
}
