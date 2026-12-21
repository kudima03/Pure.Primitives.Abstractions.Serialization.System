using System.Text.Json;
using System.Text.Json.Serialization;
using Pure.Primitives.Abstractions.DateTime;

namespace Pure.Primitives.Abstractions.Serialization.System;

public sealed class DateTimeConverter : JsonConverter<IDateTime>
{
    public override bool CanConvert(Type typeToConvert)
    {
        return typeof(IDateTime).IsAssignableFrom(typeToConvert);
    }

    public override IDateTime Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return new RequestedValue<IDateTime>(
            typeToConvert,
            new IsoDateTime(reader.GetString()!).Value
        ).Value;
    }

    public override void Write(
        Utf8JsonWriter writer,
        IDateTime value,
        JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(new IsoDateTime(value).Text);
    }
}
