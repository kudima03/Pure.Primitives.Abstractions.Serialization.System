# Changelog

All notable changes to Pure.Primitives.Abstractions.Serialization.System are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [0.1.0-preview.2.0.0] — 2026-12-21

### Changed
- **Breaking:** a primitive written as its concrete type (`True`, `Int`, `Date`, ...) or as `object` is now written like its interface. Before, `System.Text.Json` skipped the converters for these types and wrote the record's properties instead: `true` became `{"BoolValue":true}`, `5` became `{"NumberValue":5}`, `"2026-07-02"` became `{"Day":2,"Month":7,"Year":2026}` and `"hi"` became `["h","i"]`. This happened for a top-level value, a list or property of a concrete type or of `object`, and ASP.NET responses. A type that implements `IDateTime` (`DateTime`, `CurrentDateTime`, ...) is written by `DateTimeConverter`, never as a date or a time. A value declared as the interface is written byte for byte as before.
- **Breaking:** reading as an implementation the converter does not create (for example `MaxInt`, `CurrentDate`, or `True` for `false`) throws `NotSupportedException`. It failed before too, with another exception.

### Added
- Reading as the type a converter creates works: `Int`, `Long`, `Short`, `UInt`, `ULong`, `UShort`, `Float`, `Double`, `Decimal`, `Char`, `String`, `Guid`, `Date`, `Time`, `DateTime`, `True` or `False`, and `Monday` to `Sunday`.

---

## [0.1.0-preview.1.0.0] — 2026-12-21

### Added
- All numeric converters now follow `JsonSerializerOptions.NumberHandling` (`AllowReadingFromString`, `WriteAsString` and `AllowNamedFloatingPointLiterals`) like the built-in converters. The strict default is unchanged. `JsonSerializerDefaults.Web` allows reading from strings, so with these options `"42"` is now accepted for `INumber<int>`.

### Changed
- **Breaking:** `IDateTime` is now a UTC instant, written as `yyyy-MM-ddTHH:mm:ss[.fraction]Z`. On read, an offset is converted to UTC instead of the server's time zone, and a value without an offset is taken as UTC. A value without a time part is rejected.
- **Breaking:** `IDate` is now written and read as `yyyy-MM-dd` only. A value with a time part is rejected.
- **Breaking:** `ITime` is now written as `HH:mm:ss[.fraction]Z`, a UTC time of day, so it matches `format: time` (RFC 3339 `full-time`) in the OpenAPI document of `Pure.Primitives.Abstractions.OpenAPI.Schema`. Text without `Z` is still read, as UTC. On read, `Z` and `z` mean UTC and an offset is converted to UTC around midnight (`01:30+03:00` becomes `22:30:00Z`).
- **Breaking:** on read, hours, minutes and seconds of an `ITime` need two digits each, seconds may be omitted, and `24:00` and AM/PM are rejected.
- **Breaking:** more than 9 fraction digits in a time are rejected instead of being rounded or cut off.
- Updated the `Pure.Primitives` dependency from 3.8.0 to 4.1.0.

### Fixed
- Dates and times no longer depend on the culture or the time zone of the process, and can always be read back.
- `ITime` and `IDateTime` no longer lose seconds and fractions. Nanoseconds survive a round trip.
- A malformed `IGuid` or `ITime` value now gives a `JsonException` instead of a `FormatException`.
- The README now describes `IDayOfWeek` as a JSON string with the English day name, as the converter has always written it.

---

## [0.1.0-preview.0.3.0] — 2026-11-11

### Added
- Added .NET 11 (`net11.0`) as a target framework.

### Changed
- Updated the `Pure.Primitives` dependency from 3.7.0 to 3.8.0.

### Maintenance
- CI now builds and tests on the .NET 11 SDK.
- Dependency and build updates.

---

## [0.1.0-preview.0.2.0] — 2026-10-22

### Changed
- Updated the `Pure.Primitives` dependency from 3.6.5 to 3.7.0.
- The NuGet package now includes the project README.
- Release builds now stamp the assembly version from the release tag.
  Package validation reports this as a compatibility suppression
  (CP0003); there are no public API changes.

### Maintenance
- Switched to NuGet trusted publishing and migrated the solution to the
  `.slnx` format.
- Dependency and build updates.

---

## [0.1.0-preview.0.1.3] — 2026-06-25

- Maintenance release: dependency and build updates.

---

## [0.1.0-preview.0.1.2] — 2026-05-20

- Maintenance release: dependency and build updates.

---

## [0.1.0-preview.0.1.1] — 2026-05-07

- Maintenance release: dependency and build updates.

---

## [0.1.0-preview.0.1.0] — 2026-02-20

### Added
- Initial release: `System.Text.Json` converters for the Pure.Primitives
  abstraction types — `BoolConverter`, `CharConverter`, `DateConverter`,
  `DateTimeConverter`, `DayOfWeekConverter`, `DecimalConverter`,
  `DoubleConverter`, `FloatConverter`, `GuidConverter`, `IntConverter`,
  `LongConverter`, `ShortConverter`, `StringConverter`, `TimeConverter`,
  `UIntConverter`, `ULongConverter`, `UShortConverter`.
- **`PrimitiveConverters`** — an `IEnumerable<JsonConverter>` bundling all
  converters for easy registration with `JsonSerializerOptions`.
