using System.Buffers.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.Serialization.System;

public sealed class ULongConverter : JsonConverter<Number.INumber<ulong>>
{
    public override Number.INumber<ulong> Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return new ULong(
            new QuotedNumber<ulong>(options.NumberHandling).Read(
                ref reader,
                Utf8Parser.TryParse
            ) ?? reader.GetUInt64()
        );
    }

    public override void Write(
        Utf8JsonWriter writer,
        Number.INumber<ulong> value,
        JsonSerializerOptions options
    )
    {
        ulong number = value.NumberValue;

        if (!new QuotedNumber<ulong>(options.NumberHandling).TryWrite(writer, number))
        {
            writer.WriteNumberValue(number);
        }
    }
}
