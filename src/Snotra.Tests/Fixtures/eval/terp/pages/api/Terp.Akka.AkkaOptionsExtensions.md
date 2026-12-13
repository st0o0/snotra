---
url: /api/Terp.Akka.AkkaOptionsExtensions.md
---
# AkkaOptionsExtensions

**Namespace:** [`Terp.Akka`](./Terp.Akka.Namespace)\
**Full name:** `Terp.Akka.AkkaOptionsExtensions`

Pattern-matching helpers for `Option`, which has no `Match` of its own.

## Methods

### `Match`

```csharp
Match(Option<T> option, Func<T, T> some, Func<T> none)
```

Evaluates `some` with the value if the option has one, otherwise `none`.

#### Parameters

* `option`: The option to match.
* `some`: Projection used when the option has a value.
* `none`: Factory used when the option is empty.

#### Type parameters

* `TIn`: The option's value type.
* `TOut`: The result type.

#### Returns

The result of whichever branch was taken.

#### Exceptions

* `ArgumentNullException`: `some` or `none` is `null`.

### `Match`

```csharp
Match(Option<T> option, Action<T> some, Action none)
```

Invokes `some` with the value if the option has one, otherwise `none`.

#### Parameters

* `option`: The option to match.
* `some`: Action invoked when the option has a value.
* `none`: Action invoked when the option is empty.

#### Type parameters

* `T`: The option's value type.

#### Exceptions

* `ArgumentNullException`: `some` or `none` is `null`.
