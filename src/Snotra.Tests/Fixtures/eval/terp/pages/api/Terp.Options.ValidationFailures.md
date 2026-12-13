---
url: /api/Terp.Options.ValidationFailures.md
---
# ValidationFailures

**Namespace:** [`Terp.Options`](./Terp.Options.Namespace)\
**Full name:** `Terp.Options.ValidationFailures`

Collects validation failures for an options validator and maps them to a `ValidateOptionsResult`.

## Remarks

Create one instance per `Validate` call. The type is not thread-safe.

## Constructors

### `ValidationFailures`

```csharp
ValidationFailures(String section)
```

Initializes a new instance of the [`ValidationFailures`](./Terp.Options.ValidationFailures) class.

#### Parameters

* `section`: The configuration section name that prefixes every failure as `"{section}:{message}"`. Failures are not prefixed when it is `null` or empty.

## Properties

### `Section`

Gets the section name that prefixes every failure, or `null`.

### `Count`

Gets the number of recorded failures.

## Methods

### `Add`

```csharp
Add(String message)
```

Records a failure.

#### Parameters

* `message`: The failure message, usually starting with the property name.

#### Exceptions

* `ArgumentNullException`: `message` is `null`.
* `ArgumentException`: `message` is empty or whitespace.

### `Require`

```csharp
Require(Boolean condition, String message)
```

Records a failure when `condition` is `false`.

#### Parameters

* `condition`: The condition that must hold.
* `message`: The failure message, usually starting with the property name.

#### Exceptions

* `ArgumentNullException`: `message` is `null`.
* `ArgumentException`: `message` is empty or whitespace.

### `ToResult`

```csharp
ToResult()
```

Maps the recorded failures to a validation result.

#### Returns

`Success` when nothing was recorded; otherwise a failed result that carries all failures in insertion order.
