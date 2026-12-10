namespace Mauimazing.Payments.Tests;

public sealed class GooglePaySettingsTests
{
	[Fact]
	public void Constructor_ValidArguments_SetsMembersAndDefaults()
	{
		var settings = new GooglePaySettings(GooglePayEnvironment.Production, "example");

		Assert.Equal(GooglePayEnvironment.Production, settings.Environment);
		Assert.Equal("example", settings.Gateway);
		Assert.Null(settings.GatewayMerchantId);
		Assert.Empty(settings.GatewayParameters);
		Assert.Equal(GooglePayAuthMethods.PanOnly | GooglePayAuthMethods.Cryptogram3ds, settings.AuthMethods);
	}

	[Fact]
	public void Constructor_UndefinedEnvironment_Throws() =>
		Assert.Throws<ArgumentOutOfRangeException>("environment", () => new GooglePaySettings((GooglePayEnvironment)7, "example"));

	[Fact]
	public void Constructor_NullGateway_Throws() =>
		Assert.Throws<ArgumentNullException>("gateway", () => new GooglePaySettings(GooglePayEnvironment.Test, null!));

	[Theory]
	[InlineData("")]
	[InlineData("  ")]
	public void Constructor_EmptyGateway_Throws(string value) =>
		Assert.Throws<ArgumentException>("gateway", () => new GooglePaySettings(GooglePayEnvironment.Test, value));

	[Theory]
	[InlineData("")]
	[InlineData("  ")]
	public void GatewayMerchantId_Empty_Throws(string gatewayMerchantId) =>
		Assert.Throws<ArgumentException>(() => new GooglePaySettings(GooglePayEnvironment.Test, "example") { GatewayMerchantId = gatewayMerchantId });

	[Fact]
	public void GatewayParameters_Null_Throws() =>
		Assert.Throws<ArgumentNullException>(() => new GooglePaySettings(GooglePayEnvironment.Test, "example") { GatewayParameters = null! });

	[Theory]
	[InlineData("gateway")]
	[InlineData("gatewayMerchantId")]
	public void GatewayParameters_NameOfAnotherMember_Throws(string name)
	{
		var parameters = new Dictionary<string, string> { [name] = "value" };

		Assert.Throws<ArgumentException>(() => new GooglePaySettings(GooglePayEnvironment.Test, "example") { GatewayParameters = parameters });
	}

	[Fact]
	public void GatewayParameters_ChangedAfterwards_KeepsItsOwnCopy()
	{
		var parameters = new Dictionary<string, string> { ["stripe:version"] = "2018-10-31" };
		var settings = new GooglePaySettings(GooglePayEnvironment.Test, "stripe") { GatewayParameters = parameters };

		parameters["stripe:publishableKey"] = "pk_test_example";

		Assert.Equal("2018-10-31", Assert.Single(settings.GatewayParameters).Value);
	}

	[Fact]
	public void AuthMethods_None_Throws() =>
		Assert.Throws<ArgumentException>(() => new GooglePaySettings(GooglePayEnvironment.Test, "example") { AuthMethods = GooglePayAuthMethods.None });

	[Fact]
	public void AuthMethods_UndefinedFlag_Throws() =>
		Assert.Throws<ArgumentException>(() => new GooglePaySettings(GooglePayEnvironment.Test, "example") { AuthMethods = (GooglePayAuthMethods)4 });

	[Fact]
	public void AuthMethods_OneMethod_IsKept()
	{
		var settings = new GooglePaySettings(GooglePayEnvironment.Test, "example") { AuthMethods = GooglePayAuthMethods.Cryptogram3ds };

		Assert.Equal(GooglePayAuthMethods.Cryptogram3ds, settings.AuthMethods);
	}
}
