---
url: /api/Terp.Diagnostics.TerpHttpMetricsHandler.md
---
# TerpHttpMetricsHandler

**Namespace:** [`Terp.Diagnostics`](./Terp.Diagnostics.Namespace)\
**Full name:** `Terp.Diagnostics.TerpHttpMetricsHandler`

Adds the tags `api=<apiName>` and `status_class` (`2xx`, `3xx`, …, or `error`) to the built-in HttpClient metrics (meter `System.Net.Http`, e.g. `http.client.request.duration`) of every request that passes through it. It records no instruments of its own.

## Remarks

The tags are present on success, on non-success status codes and on connection failures. A request cancelled before it was sent is not recorded by the BCL at all. The handler has no dependency on `IHttpClientBuilder`; the application registers it as an HttpClient message handler and subscribes to the BCL meter:

```csharp
services.AddHttpClient("tmdb").AddHttpMessageHandler(() => new TerpHttpMetricsHandler("tmdb"));
builder.Services.AddOpenTelemetry().WithMetrics(m => m.AddMeter("System.Net.Http"));
```

## Constructors

### `TerpHttpMetricsHandler`

```csharp
TerpHttpMetricsHandler(String apiName)
```

Initializes a new instance of the [`TerpHttpMetricsHandler`](./Terp.Diagnostics.TerpHttpMetricsHandler) class.

#### Parameters

* `apiName`: The value of the `api` tag, e.g. `tmdb`. Keep it low-cardinality.

#### Exceptions

* `ArgumentException`: `apiName` is null, empty or whitespace.

## Fields

### `ApiTagName`

The name of the API tag (`"api"`).

### `StatusClassTagName`

The name of the status class tag (`"status_class"`).

## Methods

### `Send`

```csharp
Send(HttpRequestMessage, CancellationToken)
```

### `SendAsync`

```csharp
SendAsync(HttpRequestMessage, CancellationToken)
```
