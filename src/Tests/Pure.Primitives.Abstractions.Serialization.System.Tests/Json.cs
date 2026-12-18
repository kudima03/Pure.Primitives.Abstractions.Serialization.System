using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pure.Primitives.Abstractions.Serialization.System.Tests;

internal sealed record Json
{
    private readonly JsonSerializerOptions _options;

    public Json()
        : this(JsonNumberHandling.Strict) { }

    public Json(JsonNumberHandling handling)
    {
        _options = new JsonSerializerOptions { NumberHandling = handling };

        foreach (JsonConverter converter in new PrimitiveConverters())
        {
            _options.Converters.Add(converter);
        }
    }

    public string Text<T>(T value)
    {
        return JsonSerializer.Serialize(value, _options);
    }

    public string Text<T>(T value, string culture)
    {
        return InCulture(culture, () => Text(value));
    }

    public T Value<T>(string json)
    {
        return JsonSerializer.Deserialize<T>(json, _options)!;
    }

    public T Value<T>(string json, string culture)
    {
        return InCulture(culture, () => Value<T>(json));
    }

    private static T InCulture<T>(string culture, Func<T> action)
    {
        CultureInfo previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo(culture);

        try
        {
            return action();
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }
}
