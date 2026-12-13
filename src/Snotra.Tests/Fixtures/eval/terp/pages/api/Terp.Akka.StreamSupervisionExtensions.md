---
url: /api/Terp.Akka.StreamSupervisionExtensions.md
---
# StreamSupervisionExtensions

**Namespace:** [`Terp.Akka`](./Terp.Akka.Namespace)\
**Full name:** `Terp.Akka.StreamSupervisionExtensions`

Extensions for applying a resuming supervision strategy to `Source` and `Flow` stages.

## Methods

### `ResumeOnError`

```csharp
ResumeOnError(Source<T, T> source)
```

Resumes the stream after a stage throws: the failing element is dropped and the stage state is preserved.

#### Parameters

* `source`: The source to supervise.

#### Type parameters

* `TOut`: The element type of the source.
* `TMat`: The materialized value type of the source.

#### Returns

The source with a resuming supervision strategy.

#### Exceptions

* `ArgumentNullException`: `source` is `null`.

### `ResumeOnError`

```csharp
ResumeOnError(Source<T, T> source, ILoggingAdapter log)
```

Resumes the stream after a stage throws and logs the failure: transient exceptions as warnings, all others as errors. The failing element is dropped and the stage state is preserved.

#### Parameters

* `source`: The source to supervise.
* `log`: The logger that receives the failures.

#### Type parameters

* `TOut`: The element type of the source.
* `TMat`: The materialized value type of the source.

#### Returns

The source with a resuming, logging supervision strategy.

#### Exceptions

* `ArgumentNullException`: `source` or `log` is `null`.

### `ResumeOnError`

```csharp
ResumeOnError(Flow<T, T, T> flow)
```

Resumes the stream after a stage throws: the failing element is dropped and the stage state is preserved.

#### Parameters

* `flow`: The flow to supervise.

#### Type parameters

* `TIn`: The input element type of the flow.
* `TOut`: The output element type of the flow.
* `TMat`: The materialized value type of the flow.

#### Returns

The flow with a resuming supervision strategy.

#### Exceptions

* `ArgumentNullException`: `flow` is `null`.

### `ResumeOnError`

```csharp
ResumeOnError(Flow<T, T, T> flow, ILoggingAdapter log)
```

Resumes the stream after a stage throws and logs the failure: transient exceptions as warnings, all others as errors. The failing element is dropped and the stage state is preserved.

#### Parameters

* `flow`: The flow to supervise.
* `log`: The logger that receives the failures.

#### Type parameters

* `TIn`: The input element type of the flow.
* `TOut`: The output element type of the flow.
* `TMat`: The materialized value type of the flow.

#### Returns

The flow with a resuming, logging supervision strategy.

#### Exceptions

* `ArgumentNullException`: `flow` or `log` is `null`.
