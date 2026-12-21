# Pure.Primitives.Abstractions.Serialization.System

`System.Text.Json` converters for **Pure.Primitives** abstract types — serialize and deserialize `IBool`, `IChar`, `IString`, `INumber<T>`, `IGuid`, `IDate`, `ITime`, `IDateTime`, and `IDayOfWeek`.

[![.NET build & test](https://github.com/kudima03/Pure.Primitives.Abstractions.Serialization.System/actions/workflows/build-and-test.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.Primitives.Abstractions.Serialization.System/actions/workflows/build-and-test.yml)
[![Build and Deploy](https://github.com/kudima03/Pure.Primitives.Abstractions.Serialization.System/actions/workflows/publish-nuget.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.Primitives.Abstractions.Serialization.System/actions/workflows/publish-nuget.yml)
[![NuGet](https://img.shields.io/nuget/v/Pure.Primitives.Abstractions.Serialization.System)](https://www.nuget.org/packages/Pure.Primitives.Abstractions.Serialization.System)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

## Overview

`Pure.Primitives.Abstractions.Serialization.System` provides a `JsonConverter<T>` for every interface defined in [`Pure.Primitives.Abstractions`](https://github.com/kudima03/Pure.Primitives.Abstractions). Because the domain model exposes only interfaces, `System.Text.Json` cannot resolve concrete implementations at deserialization time — these converters handle that mapping explicitly, reading and writing via the concrete types from [`Pure.Primitives`](https://github.com/kudima03/Pure.Primitives).

## Converters

| Converter | Interface | JSON representation |
|-----------|-----------|---------------------|
| `BoolConverter` | `IBool` | JSON boolean |
| `CharConverter` | `IChar` | Single-character JSON string |
| `StringConverter` | `IString` | JSON string |
| `IntConverter` | `INumber<int>` | JSON number |
| `LongConverter` | `INumber<long>` | JSON number |
| `ShortConverter` | `INumber<short>` | JSON number |
| `UIntConverter` | `INumber<uint>` | JSON number |
| `ULongConverter` | `INumber<ulong>` | JSON number |
| `UShortConverter` | `INumber<ushort>` | JSON number |
| `FloatConverter` | `INumber<float>` | JSON number |
| `DoubleConverter` | `INumber<double>` | JSON number |
| `DecimalConverter` | `INumber<decimal>` | JSON number |
| `GuidConverter` | `IGuid` | JSON string (UUID format) |
| `DateConverter` | `IDate` | JSON string, `yyyy-MM-dd` |
| `TimeConverter` | `ITime` | JSON string, `HH:mm:ss[.fraction]Z` |
| `DateTimeConverter` | `IDateTime` | JSON string, `yyyy-MM-ddTHH:mm:ss[.fraction]Z` |
| `DayOfWeekConverter` | `IDayOfWeek` | JSON string: `"Monday"`, `"Tuesday"`, `"Wednesday"`, `"Thursday"`, `"Friday"`, `"Saturday"` or `"Sunday"` |

A value that does not match its representation gives a `JsonException`.

### Concrete types

Each converter takes every type that implements its interface, so a value is written the same way whether it is declared as the interface, as its concrete type (`True`, `Int`, `Date`, `EmptyString`, ...) or as `object`. This matters for ASP.NET, which writes the runtime type of a response, and for lists and properties of a concrete type. `IDateTime` extends `IDate` and `ITime`, so a type that implements `IDateTime` (`DateTime`, `CurrentDateTime`, ...) is written by `DateTimeConverter` only.

On read, a converter creates its own implementation: `Int` for `INumber<int>`, `Date`, `Time`, `DateTime`, `String`, `Char`, `Guid`, `True` or `False`, and `Monday` to `Sunday`. A value can be read as the interface or as the type that is created; reading as another implementation, such as `MaxInt`, `CurrentDate` or `True` for `false`, throws `NotSupportedException`.

### Date and time

The text never depends on the culture or the time zone of the process.

- **`IDateTime` is a UTC instant.** It is always written with `Z`. On read, an offset is converted to UTC (`2026-07-22T10:00:00+03:00` becomes `2026-07-22T07:00:00Z`), and a value without an offset is taken as UTC. The time part is required. A conversion that leaves the range 0001-01-01 to 9999-12-31 is rejected.
- **`IDate`** is a date only. A value with a time part is rejected.
- **`ITime` is a UTC time of day.** It is always written with `Z`, like `format: time` (RFC 3339 `full-time`) in OpenAPI: `13:45:30Z`, `13:45:30.5Z`, `00:00:00.000000001Z`. On read, `Z` or `z` means UTC, an offset is converted to UTC around midnight (`01:30+03:00` becomes `22:30:00Z`, `23:00-02:00` becomes `01:00:00Z`), and a value without an offset is taken as UTC.
- **The fraction** has 1 to 9 digits, so nanoseconds survive a round trip. It is written only when it is not zero, without trailing zeros. More than 9 digits are rejected.
- Seconds may be omitted on read: `10:30` is `10:30:00`, and `10:30Z` is `10:30:00Z`.

### Number handling

All numeric converters follow `JsonSerializerOptions.NumberHandling` like the built-in ones:

| Flag | Effect |
|------|--------|
| `AllowReadingFromString` | Reads `"42"` as well as `42`. `JsonSerializerDefaults.Web` turns this flag on. |
| `WriteAsString` | Writes `"42"` |
| `AllowNamedFloatingPointLiterals` | Reads and writes `"NaN"`, `"Infinity"` and `"-Infinity"` for `INumber<float>` and `INumber<double>` |

Only the options count. `System.Text.Json` does not pass the `[JsonNumberHandling]` attribute to custom converters: on a property of type `INumber<T>` it throws `InvalidOperationException`, and on a class it has no effect on such properties.

## Dependencies

- [`Pure.Primitives.Abstractions`](https://github.com/kudima03/Pure.Primitives.Abstractions) — Pure primitive interfaces
- [`Pure.Primitives`](https://github.com/kudima03/Pure.Primitives) — concrete implementations used during deserialization
