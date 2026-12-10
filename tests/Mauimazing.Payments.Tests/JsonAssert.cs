using System.Text.Json;
using System.Text.Json.Nodes;

namespace Mauimazing.Payments.Tests;

internal static class JsonAssert
{
	private static readonly JsonSerializerOptions _indented = new() { WriteIndented = true };

	public static void Equal(string expected, string actual)
	{
		var expectedNode = JsonNode.Parse(expected);
		var actualNode = JsonNode.Parse(actual);

		if (!JsonNode.DeepEquals(expectedNode, actualNode))
		{
			Assert.Equal(expectedNode?.ToJsonString(_indented), actualNode?.ToJsonString(_indented));
		}
	}
}
