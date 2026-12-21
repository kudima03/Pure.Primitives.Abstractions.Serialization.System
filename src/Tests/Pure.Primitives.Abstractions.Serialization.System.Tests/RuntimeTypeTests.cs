using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Abstractions.Char;
using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Abstractions.DateTime;
using Pure.Primitives.Abstractions.DayOfWeek;
using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Abstractions.Time;
using Pure.Primitives.Bool;
using Pure.Primitives.Date;
using Pure.Primitives.DateTime;
using Pure.Primitives.DayOfWeek;
using Pure.Primitives.Guid;
using Pure.Primitives.Number;
using Pure.Primitives.String;
using Pure.Primitives.Time;

namespace Pure.Primitives.Abstractions.Serialization.System.Tests;

using Char = Primitives.Char.Char;
using Date = Primitives.Date.Date;
using DateTime = Primitives.DateTime.DateTime;
using Decimal = Primitives.Number.Decimal;
using Double = Primitives.Number.Double;
using Guid = Primitives.Guid.Guid;
using String = Primitives.String.String;
using Time = Primitives.Time.Time;

internal sealed record RuntimeTypeDto(Int Count, object Flag, IReadOnlyList<Monday> Days);

public sealed record RuntimeTypeTests
{
    private const string GuidText = "0f8fad5b-d9cb-469f-a165-70867728950e";

    public static TheoryData<object, string> Values =>
        new TheoryData<object, string>
        {
            { new True(), "true" },
            { new False(), "false" },
            { new Char('a'), "\"a\"" },
            { new String("hi"), "\"hi\"" },
            { new EmptyString(), "\"\"" },
            { new Int(-5), "-5" },
            { new MaxInt(), "2147483647" },
            { new Zero<int>(), "0" },
            { new Long(-6), "-6" },
            { new Short(-7), "-7" },
            { new UInt(8), "8" },
            { new ULong(9), "9" },
            { new UShort(10), "10" },
            { new Float(1.5f), "1.5" },
            { new Double(0.1), "0.1" },
            { new Decimal(1.10m), "1.10" },
            { new Guid(global::System.Guid.Parse(GuidText)), $"\"{GuidText}\"" },
            { new EmptyGuid(), "\"00000000-0000-0000-0000-000000000000\"" },
            { new Date(new DateOnly(2026, 7, 2)), "\"2026-07-02\"" },
            { Clock(), "\"21:05:07.001002003Z\"" },
            {
                new DateTime(new Date(new DateOnly(2026, 7, 2)), Clock()),
                "\"2026-07-02T21:05:07.001002003Z\""
            },
            { new Monday(), "\"Monday\"" },
            { new Tuesday(), "\"Tuesday\"" },
            { new Wednesday(), "\"Wednesday\"" },
            { new Thursday(), "\"Thursday\"" },
            { new Friday(), "\"Friday\"" },
            { new Saturday(), "\"Saturday\"" },
            { new Sunday(), "\"Sunday\"" },
        };

    public static TheoryData<string, Type> CreatedTypes =>
        new TheoryData<string, Type>
        {
            { "true", typeof(True) },
            { "false", typeof(False) },
            { "\"a\"", typeof(Char) },
            { "\"hi\"", typeof(String) },
            { "-5", typeof(Int) },
            { "-6", typeof(Long) },
            { "-7", typeof(Short) },
            { "8", typeof(UInt) },
            { "9", typeof(ULong) },
            { "10", typeof(UShort) },
            { "1.5", typeof(Float) },
            { "0.1", typeof(Double) },
            { "1.10", typeof(Decimal) },
            { $"\"{GuidText}\"", typeof(Guid) },
            { "\"2026-07-02\"", typeof(Date) },
            { "\"21:05:07Z\"", typeof(Time) },
            { "\"2026-07-02T21:05:07Z\"", typeof(DateTime) },
            { "\"Monday\"", typeof(Monday) },
            { "\"Sunday\"", typeof(Sunday) },
        };

    public static TheoryData<string, Type> OtherImplementations =>
        new TheoryData<string, Type>
        {
            { "true", typeof(False) },
            { "false", typeof(True) },
            { "\"a\"", typeof(UnconvertedChar) },
            { "\"\"", typeof(EmptyString) },
            { "-5", typeof(MaxInt) },
            { "0", typeof(Zero<int>) },
            { "-6", typeof(MinLong) },
            { "-7", typeof(MinShort) },
            { "8", typeof(MaxUint) },
            { "9", typeof(MaxUlong) },
            { "10", typeof(MaxUshort) },
            { "1.5", typeof(MaxFloat) },
            { "0.1", typeof(MaxDouble) },
            { "1.10", typeof(MaxDecimal) },
            { $"\"{GuidText}\"", typeof(Ulid) },
            { "\"2026-07-02\"", typeof(CurrentDate) },
            { "\"21:05:07Z\"", typeof(CurrentTime) },
            { "\"2026-07-02T21:05:07Z\"", typeof(CurrentDateTime) },
            { "\"Monday\"", typeof(Sunday) },
        };

    public static TheoryData<Type> Interfaces =>
        [
            typeof(IBool),
            typeof(IChar),
            typeof(IString),
            typeof(INumber<int>),
            typeof(INumber<long>),
            typeof(INumber<short>),
            typeof(INumber<uint>),
            typeof(INumber<ulong>),
            typeof(INumber<ushort>),
            typeof(INumber<float>),
            typeof(INumber<double>),
            typeof(INumber<decimal>),
            typeof(IGuid),
            typeof(IDate),
            typeof(ITime),
            typeof(IDateTime),
            typeof(IDayOfWeek),
        ];

    [Theory]
    [MemberData(nameof(Values), DisableDiscoveryEnumeration = true)]
    public void WriteRuntimeType(object value, string json)
    {
        Assert.Equal(json, new Json().Text(value, value.GetType()));
    }

    [Theory]
    [MemberData(nameof(Values), DisableDiscoveryEnumeration = true)]
    public void WriteAsObject(object value, string json)
    {
        Assert.Equal(json, new Json().Text(value));
    }

    [Fact]
    public void WriteCurrentValuesLikeTheirInterface()
    {
        CurrentDateSnapshot date = new CurrentDateSnapshot();
        CurrentTimeSnapshot time = new CurrentTimeSnapshot();
        CurrentDateTimeSnapshot dateTime = new CurrentDateTimeSnapshot();

        Assert.Equal(
            [
                new Json().Text<IDate>(date),
                new Json().Text<ITime>(time),
                new Json().Text<IDateTime>(dateTime),
            ],
            [new Json().Text(date), new Json().Text(time), new Json().Text(dateTime)]
        );
    }

    [Fact]
    public void WriteConcreteTypesInsideOtherValues()
    {
        Assert.Equal(
            /*lang=json,strict*/
            "{\"Count\":1,\"Flag\":true,\"Days\":[\"Monday\"]}",
            new Json().Text(new RuntimeTypeDto(new Int(1), new True(), [new Monday()]))
        );
    }

    [Theory]
    [MemberData(nameof(CreatedTypes))]
    public void ReadAsCreatedType(string json, Type type)
    {
        Assert.IsType(type, new Json().Value(json, type));
    }

    [Theory]
    [MemberData(nameof(OtherImplementations))]
    public void ThrowNotSupportedExceptionOnOtherImplementation(string json, Type type)
    {
        _ = Assert.Throws<NotSupportedException>(() => new Json().Value(json, type));
    }

    [Fact]
    public void NameBothTypesWhenReadingOtherImplementation()
    {
        Assert.StartsWith(
            "Cannot read Pure.Primitives.Number.MaxInt: "
                + "the converter creates Pure.Primitives.Number.Int.",
            Assert
                .Throws<NotSupportedException>(() => new Json().Value<MaxInt>("5"))
                .Message
        );
    }

    [Theory]
    [MemberData(nameof(Interfaces))]
    public void ChooseOneConverterForEveryInterface(Type type)
    {
        _ = Assert.Single(new PrimitiveConverters(), x => x.CanConvert(type));
    }

    [Fact]
    public void ChooseOneConverterForEveryPrimitive()
    {
        IEnumerable<Type> primitives = typeof(True)
            .Assembly.GetExportedTypes()
            .Where(x => !x.IsAbstract && !x.IsGenericTypeDefinition)
            .Append(typeof(Zero<int>))
            .Append(typeof(Zero<decimal>));

        Assert.All(primitives, x =>
            Assert.Single(new PrimitiveConverters(), y => y.CanConvert(x))
        );
    }

    [Theory]
    [InlineData(typeof(object))]
    [InlineData(typeof(bool))]
    [InlineData(typeof(int))]
    [InlineData(typeof(string))]
    [InlineData(typeof(global::System.DateTime))]
    [InlineData(typeof(IEnumerable<IChar>))]
    public void ChooseNoConverterForOtherTypes(Type type)
    {
        Assert.DoesNotContain(new PrimitiveConverters(), x => x.CanConvert(type));
    }

    private static Time Clock()
    {
        return new Time(
            new UShort(21),
            new UShort(5),
            new UShort(7),
            new UShort(1),
            new UShort(2),
            new UShort(3)
        );
    }

    private sealed record UnconvertedChar : IChar
    {
        public char CharValue => 'a';
    }
}
