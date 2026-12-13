---
url: /api/Terp.Diagnostics.CounterExtensions.md
---
# CounterExtensions

**Namespace:** [`Terp.Diagnostics`](./Terp.Diagnostics.Namespace)\
**Full name:** `Terp.Diagnostics.CounterExtensions`

Semantic increment/decrement helpers for `Counter` and `UpDownCounter`.

## Methods

### `Up`

```csharp
Up(Counter<T> counter)
```

Increments the counter by one.

#### Parameters

* `counter`: The counter to increment.

#### Type parameters

* `T`: The numeric type of the counter.

#### Exceptions

* `ArgumentNullException`: `counter` is `null`.

### `Up`

```csharp
Up(Counter<T> counter, KeyValuePair<String, Object> tag)
```

Increments the counter by one with a tag.

#### Parameters

* `counter`: The counter to increment.
* `tag`: A tag added to the measurement.

#### Type parameters

* `T`: The numeric type of the counter.

#### Exceptions

* `ArgumentNullException`: `counter` is `null`.

### `Up`

```csharp
Up(Counter<T> counter, KeyValuePair<String, Object> tag1, KeyValuePair<String, Object> tag2)
```

Increments the counter by one with two tags.

#### Parameters

* `counter`: The counter to increment.
* `tag1`: The first tag.
* `tag2`: The second tag.

#### Type parameters

* `T`: The numeric type of the counter.

#### Exceptions

* `ArgumentNullException`: `counter` is `null`.

### `Up`

```csharp
Up(Counter<T> counter, ReadOnlySpan<KeyValuePair<String, Object>> tags)
```

Increments the counter by one with any number of tags.

#### Parameters

* `counter`: The counter to increment.
* `tags`: Tags added to the measurement.

#### Type parameters

* `T`: The numeric type of the counter.

#### Exceptions

* `ArgumentNullException`: `counter` is `null`.

### `Up`

```csharp
Up(UpDownCounter<T> counter)
```

Increments the up-down counter by one.

#### Parameters

* `counter`: The counter to increment.

#### Type parameters

* `T`: The numeric type of the counter.

#### Exceptions

* `ArgumentNullException`: `counter` is `null`.

### `Up`

```csharp
Up(UpDownCounter<T> counter, KeyValuePair<String, Object> tag)
```

Increments the up-down counter by one with a tag.

#### Parameters

* `counter`: The counter to increment.
* `tag`: A tag added to the measurement.

#### Type parameters

* `T`: The numeric type of the counter.

#### Exceptions

* `ArgumentNullException`: `counter` is `null`.

### `Up`

```csharp
Up(UpDownCounter<T> counter, KeyValuePair<String, Object> tag1, KeyValuePair<String, Object> tag2)
```

Increments the up-down counter by one with two tags.

#### Parameters

* `counter`: The counter to increment.
* `tag1`: The first tag.
* `tag2`: The second tag.

#### Type parameters

* `T`: The numeric type of the counter.

#### Exceptions

* `ArgumentNullException`: `counter` is `null`.

### `Up`

```csharp
Up(UpDownCounter<T> counter, ReadOnlySpan<KeyValuePair<String, Object>> tags)
```

Increments the up-down counter by one with any number of tags.

#### Parameters

* `counter`: The counter to increment.
* `tags`: Tags added to the measurement.

#### Type parameters

* `T`: The numeric type of the counter.

#### Exceptions

* `ArgumentNullException`: `counter` is `null`.

### `Down`

```csharp
Down(UpDownCounter<T> counter)
```

Decrements the up-down counter by one.

#### Parameters

* `counter`: The counter to decrement.

#### Type parameters

* `T`: The numeric type of the counter.

#### Exceptions

* `ArgumentNullException`: `counter` is `null`.

### `Down`

```csharp
Down(UpDownCounter<T> counter, KeyValuePair<String, Object> tag)
```

Decrements the up-down counter by one with a tag.

#### Parameters

* `counter`: The counter to decrement.
* `tag`: A tag added to the measurement.

#### Type parameters

* `T`: The numeric type of the counter.

#### Exceptions

* `ArgumentNullException`: `counter` is `null`.

### `Down`

```csharp
Down(UpDownCounter<T> counter, KeyValuePair<String, Object> tag1, KeyValuePair<String, Object> tag2)
```

Decrements the up-down counter by one with two tags.

#### Parameters

* `counter`: The counter to decrement.
* `tag1`: The first tag.
* `tag2`: The second tag.

#### Type parameters

* `T`: The numeric type of the counter.

#### Exceptions

* `ArgumentNullException`: `counter` is `null`.

### `Down`

```csharp
Down(UpDownCounter<T> counter, ReadOnlySpan<KeyValuePair<String, Object>> tags)
```

Decrements the up-down counter by one with any number of tags.

#### Parameters

* `counter`: The counter to decrement.
* `tags`: Tags added to the measurement.

#### Type parameters

* `T`: The numeric type of the counter.

#### Exceptions

* `ArgumentNullException`: `counter` is `null`.
