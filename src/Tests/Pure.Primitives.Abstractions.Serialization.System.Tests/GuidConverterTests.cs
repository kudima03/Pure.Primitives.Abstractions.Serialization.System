using System.Text.Json;
using Pure.Primitives.Abstractions.Guid;

namespace Pure.Primitives.Abstractions.Serialization.System.Tests;

using Guid = Primitives.Guid.Guid;

public sealed record GuidConverterTests
{
    private const string Text = "0f8fad5b-d9cb-469f-a165-70867728950e";

    [Fact]
    public void Write()
    {
        Assert.Equal(
            $"\"{Text}\"",
            new Json().Text<IGuid>(new Guid(global::System.Guid.Parse(Text)))
        );
    }

    [Theory]
    [InlineData("\"0f8fad5b-d9cb-469f-a165-70867728950e\"")]
    [InlineData("\"0F8FAD5B-D9CB-469F-A165-70867728950E\"")]
    [InlineData("\"0f8fad5bd9cb469fa16570867728950e\"")]
    public void Read(string json)
    {
        Assert.Equal(
            global::System.Guid.Parse(Text),
            new Json().Value<IGuid>(json).GuidValue
        );
    }

    [Theory]
    [InlineData("\"\"")]
    [InlineData("\"0f8fad5b-d9cb-469f-a165\"")]
    [InlineData("1")]
    public void ThrowJsonExceptionOnInvalidValue(string json)
    {
        _ = Assert.Throws<JsonException>(() => new Json().Value<IGuid>(json));
    }
}
