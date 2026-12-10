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
}
