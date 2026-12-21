using System.Text.Json;
using System.Text.Json.Serialization;
using Pure.Primitives.Abstractions.Time;

namespace Pure.Primitives.Abstractions.Serialization.System;

public sealed class TimeConverter : JsonConverter<ITime>
{
    public override ITime Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return new IsoUtcTime(reader.GetString()!).Value;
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
