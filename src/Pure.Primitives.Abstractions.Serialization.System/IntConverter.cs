using System.Buffers.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.Serialization.System;

public sealed class IntConverter : JsonConverter<Number.INumber<int>>
{
    public override Number.INumber<int> Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return new Int(
            new QuotedNumber<int>(options.NumberHandling).Read(
                ref reader,
                Utf8Parser.TryParse
            ) ?? reader.GetInt32()
        );
    }

    public override void Write(
        Utf8JsonWriter writer,
        Number.INumber<int> value,
        JsonSerializerOptions options
    )
    {
        int number = value.NumberValue;

        if (!new QuotedNumber<int>(options.NumberHandling).TryWrite(writer, number))
        {
            writer.WriteNumberValue(number);
        }
    }
}
