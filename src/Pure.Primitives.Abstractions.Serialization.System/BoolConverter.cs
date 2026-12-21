using System.Text.Json;
using System.Text.Json.Serialization;
using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Bool;

namespace Pure.Primitives.Abstractions.Serialization.System;

public sealed class BoolConverter : JsonConverter<IBool>
{
    public override bool CanConvert(Type typeToConvert)
    {
        return typeof(IBool).IsAssignableFrom(typeToConvert);
    }

    public override IBool Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return new RequestedValue<IBool>(
            typeToConvert,
            reader.GetBoolean() ? new True() : new False()
        ).Value;
    }

    public override void Write(
        Utf8JsonWriter writer,
        IBool value,
        JsonSerializerOptions options
    )
    {
        writer.WriteBooleanValue(value.BoolValue);
    }
}
