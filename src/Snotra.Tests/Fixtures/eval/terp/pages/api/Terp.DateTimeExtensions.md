---
url: /api/Terp.DateTimeExtensions.md
---
# DateTimeExtensions

**Namespace:** [`Terp`](./Terp.Namespace)\
**Full name:** `Terp.DateTimeExtensions`

Predicate helpers on `DateTime`.

## Remarks

Methods that need the current time take an optional `TimeProvider` (default `System`). `DateTimeKind` is honoured as follows: `Utc` values are UTC, `Local` values are local time of the system, and `Unspecified` values are interpreted as local time of the provider's `LocalTimeZone`. Calendar predicates ([`DateTimeExtensions.IsWeekend`](./Terp.DateTimeExtensions), [`DateTimeExtensions.IsWorkday`](./Terp.DateTimeExtensions)) and [`DateTimeExtensions.IsBetween`](./Terp.DateTimeExtensions) look at the value as given and ignore the kind.

## Methods

### `IsToday`

```csharp
IsToday(DateTime dateTime, TimeProvider timeProvider)
```

Whether the value falls on the current local calendar day of the provider's time zone. UTC values are converted to local time first; other kinds are compared as wall-clock time.

#### Parameters

* `dateTime`: The value to test.
* `timeProvider`: The time source, or `null` for `System`.

#### Returns

`true` when the value is today; otherwise `false`.

### `IsBetween`

```csharp
IsBetween(DateTime dateTime, DateTime lowerBound, DateTime upperBound)
```

Whether the value lies within the inclusive range; the bounds may be given in either order. The values are compared as-is, `Kind` is ignored.

#### Parameters

* `dateTime`: The value to test.
* `lowerBound`: One bound of the range.
* `upperBound`: The other bound of the range.

#### Returns

`true` when the value lies within the range; otherwise `false`.

### `IsWorkday`

```csharp
IsWorkday(DateTime dateTime)
```

Whether the value falls on Monday to Friday. Public holidays are not considered.

#### Parameters

* `dateTime`: The value to test.

#### Returns

`true` when the value falls on a weekday; otherwise `false`.

### `IsWeekend`

```csharp
IsWeekend(DateTime dateTime)
```

Whether the value falls on Saturday or Sunday, evaluated on the value as given.

#### Parameters

* `dateTime`: The value to test.

#### Returns

`true` when the value falls on Saturday or Sunday; otherwise `false`.

### `IsInFuture`

```csharp
IsInFuture(DateTime dateTime, TimeProvider timeProvider)
```

Whether the instant is strictly after the current time.

#### Parameters

* `dateTime`: The value to test; see the type remarks for `DateTimeKind` handling.
* `timeProvider`: The time source, or `null` for `System`.

#### Returns

`true` when the instant is after the current time; otherwise `false`.

### `IsPast`

```csharp
IsPast(DateTime dateTime, TimeProvider timeProvider)
```

Whether the instant is strictly before the current time.

#### Parameters

* `dateTime`: The value to test; see the type remarks for `DateTimeKind` handling.
* `timeProvider`: The time source, or `null` for `System`.

#### Returns

`true` when the instant is before the current time; otherwise `false`.
