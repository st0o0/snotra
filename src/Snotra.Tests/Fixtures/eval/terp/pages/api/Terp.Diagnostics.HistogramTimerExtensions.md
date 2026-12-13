---
url: /api/Terp.Diagnostics.HistogramTimerExtensions.md
---
# HistogramTimerExtensions

**Namespace:** [`Terp.Diagnostics`](./Terp.Diagnostics.Namespace)\
**Full name:** `Terp.Diagnostics.HistogramTimerExtensions`

Extensions to time code blocks into a `Histogram` of seconds.

## Methods

### `TimeAsync`

```csharp
TimeAsync(Histogram<Double> histogram, Func<CancellationToken, Task<T>> action, TagList tags, TimeProvider cancellationToken, CancellationToken timeProvider)
```

Executes `action` and records the elapsed seconds. On exception, the measurement carries `outcome=failure`; otherwise `outcome=success`.

#### Parameters

* `histogram`: The histogram receiving the elapsed seconds.
* `action`: The async work to time.
* `tags`: Tags added to the measurement.
* `cancellationToken`: Passed to `action`.
* `timeProvider`: The time source; `System` when `null`.

#### Type parameters

* `T`: The return type of the action.

#### Returns

The result of `action`.

#### Exceptions

* `ArgumentNullException`: `histogram` or `action` is `null`.

### `TimeAsync`

```csharp
TimeAsync(Histogram<Double> histogram, Func<CancellationToken, Task> action, TagList tags, TimeProvider cancellationToken, CancellationToken timeProvider)
```

Executes `action` and records the elapsed seconds. On exception, the measurement carries `outcome=failure`; otherwise `outcome=success`.

#### Parameters

* `histogram`: The histogram receiving the elapsed seconds.
* `action`: The async work to time.
* `tags`: Tags added to the measurement.
* `cancellationToken`: Passed to `action`.
* `timeProvider`: The time source; `System` when `null`.

#### Exceptions

* `ArgumentNullException`: `histogram` or `action` is `null`.

### `StartTimer`

```csharp
StartTimer(Histogram<Double> histogram, TimeProvider timeProvider)
```

Starts a timer without extra tags.

#### Parameters

* `histogram`: The histogram receiving the elapsed seconds.
* `timeProvider`: The time source; `System` when `null`.

#### Returns

A scope that records on [`TimerScope.Dispose`](./Terp.Diagnostics.TimerScope).

#### Exceptions

* `ArgumentNullException`: `histogram` is `null`.

### `StartTimer`

```csharp
StartTimer(Histogram<Double> histogram, KeyValuePair<String, Object> tag, TimeProvider timeProvider)
```

Starts a timer with one tag.

#### Parameters

* `histogram`: The histogram receiving the elapsed seconds.
* `tag`: A tag added to the measurement.
* `timeProvider`: The time source; `System` when `null`.

#### Returns

A scope that records on [`TimerScope.Dispose`](./Terp.Diagnostics.TimerScope).

#### Exceptions

* `ArgumentNullException`: `histogram` is `null`.

### `StartTimer`

```csharp
StartTimer(Histogram<Double> histogram, KeyValuePair<String, Object> tag1, KeyValuePair<String, Object> tag2, TimeProvider timeProvider)
```

Starts a timer with two tags.

#### Parameters

* `histogram`: The histogram receiving the elapsed seconds.
* `tag1`: The first tag.
* `tag2`: The second tag.
* `timeProvider`: The time source; `System` when `null`.

#### Returns

A scope that records on [`TimerScope.Dispose`](./Terp.Diagnostics.TimerScope).

#### Exceptions

* `ArgumentNullException`: `histogram` is `null`.

### `StartTimer`

```csharp
StartTimer(Histogram<Double> histogram, ReadOnlySpan<KeyValuePair<String, Object>> tags, TimeProvider timeProvider)
```

Starts a timer with any number of tags (copied; up to eight stay allocation-free).

#### Parameters

* `histogram`: The histogram receiving the elapsed seconds.
* `tags`: Tags added to the measurement.
* `timeProvider`: The time source; `System` when `null`.

#### Returns

A scope that records on [`TimerScope.Dispose`](./Terp.Diagnostics.TimerScope).

#### Exceptions

* `ArgumentNullException`: `histogram` is `null`.
