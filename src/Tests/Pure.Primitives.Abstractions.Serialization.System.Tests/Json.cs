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

    public string Text(object value, Type type)
    {
        return JsonSerializer.Serialize(value, type, _options);
    }

    public string Text<T>(T value, string culture)
    {
        return InCulture(culture, () => Text(value));
    }

    public T Value<T>(string json)
    {
        return JsonSerializer.Deserialize<T>(json, _options)!;
    }

    public object Value(string json, Type type)
    {
        return JsonSerializer.Deserialize(json, type, _options)!;
    }

    public T Value<T>(string json, string culture)
    {
        return InCulture(culture, () => Value<T>(json));
    }

    public string Text<T>(T value, string culture, string timeZone)
    {
        return InTimeZone(timeZone, () => Text(value, culture));
    }

    public T Value<T>(string json, string culture, string timeZone)
    {
        return InTimeZone(timeZone, () => Value<T>(json, culture));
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

    // TZ sets the local time zone of the process on Linux and macOS.
    private static T InTimeZone<T>(string timeZone, Func<T> action)
    {
        string? previous = Environment.GetEnvironmentVariable("TZ");
        Environment.SetEnvironmentVariable("TZ", timeZone);
        TimeZoneInfo.ClearCachedData();

        try
        {
            return action();
        }
        finally
        {
            Environment.SetEnvironmentVariable("TZ", previous);
            TimeZoneInfo.ClearCachedData();
        }
    }
}
