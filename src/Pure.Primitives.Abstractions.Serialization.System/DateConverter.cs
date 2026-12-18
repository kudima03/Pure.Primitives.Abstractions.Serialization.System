using System.Text.Json;
using System.Text.Json.Serialization;
using Pure.Primitives.Abstractions.Date;

namespace Pure.Primitives.Abstractions.Serialization.System;

public sealed class DateConverter : JsonConverter<IDate>
{
    public override IDate Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return new Primitives.Date.Date(new IsoDate(reader.GetString()!).Value);
    }

    public override void Write(
        Utf8JsonWriter writer,
        IDate value,
        JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(new IsoDate(value).Text);
    }
}
