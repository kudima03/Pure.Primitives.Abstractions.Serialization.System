using System.Text.Json;
using System.Text.Json.Serialization;
using Pure.Primitives.Abstractions.DateTime;
using Pure.Primitives.Abstractions.Time;

namespace Pure.Primitives.Abstractions.Serialization.System;

public sealed class TimeConverter : JsonConverter<ITime>
{
    public override bool CanConvert(Type typeToConvert)
    {
        return typeof(ITime).IsAssignableFrom(typeToConvert)
            && !typeof(IDateTime).IsAssignableFrom(typeToConvert);
    }

    public override ITime Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return new RequestedValue<ITime>(
            typeToConvert,
            new IsoUtcTime(reader.GetString()!).Value
        ).Value;
    }

    public override void Write(
        Utf8JsonWriter writer,
        ITime value,
        JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(new IsoUtcTime(value).Text);
    }
}
