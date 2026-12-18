using System.Collections;
using System.Text.Json.Serialization;

namespace Pure.Primitives.Abstractions.Serialization.System.Tests;

public sealed record PrimitiveConvertersTests
{
    [Fact]
    public void ContainEveryConverterOnce()
    {
        IEnumerable<Type> expected = typeof(PrimitiveConverters)
            .Assembly.GetExportedTypes()
            .Where(x => x.IsAssignableTo(typeof(JsonConverter)));

        Assert.Equal(
            expected.OrderBy(x => x.Name),
            new PrimitiveConverters().Select(x => x.GetType()).OrderBy(x => x.Name)
        );
    }

    [Fact]
    public void EnumerateAsUntyped()
    {
        IEnumerable converters = new PrimitiveConverters();
        int count = 0;

        foreach (object _ in converters)
        {
            count++;
        }

        Assert.Equal(17, count);
    }
}
