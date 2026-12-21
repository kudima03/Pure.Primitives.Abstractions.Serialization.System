using System.Text.Json;
using System.Text.Json.Serialization;
using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Abstractions.DateTime;

namespace Pure.Primitives.Abstractions.Serialization.System;

public sealed class DateConverter : JsonConverter<IDate>
{
    public override bool CanConvert(Type typeToConvert)
    {
        return typeof(IDate).IsAssignableFrom(typeToConvert)
            && !typeof(IDateTime).IsAssignableFrom(typeToConvert);
    }

    public override IDate Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return new RequestedValue<IDate>(
            typeToConvert,
            new Primitives.Date.Date(new IsoDate(reader.GetString()!).Value)
        ).Value;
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
