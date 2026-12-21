using System.Text.Json;
using System.Text.Json.Serialization;
using Pure.Primitives.Abstractions.Guid;

namespace Pure.Primitives.Abstractions.Serialization.System;

public sealed class GuidConverter : JsonConverter<IGuid>
{
    public override bool CanConvert(Type typeToConvert)
    {
        return typeof(IGuid).IsAssignableFrom(typeToConvert);
    }

    public override IGuid Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return new RequestedValue<IGuid>(
            typeToConvert,
            global::System.Guid.TryParse(reader.GetString(), out global::System.Guid guid)
                ? new Primitives.Guid.Guid(guid)
                : throw new JsonException()
        ).Value;
    }

    public override void Write(
        Utf8JsonWriter writer,
        IGuid value,
        JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(value.GuidValue.ToString());
    }
}
