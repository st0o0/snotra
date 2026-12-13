---
url: /api/Terp.Diagnostics.Namespace.md
---
# Terp.Diagnostics Namespace

| Type | Summary |
| --- | --- |
| [`CounterExtensions`](./Terp.Diagnostics.CounterExtensions) | Semantic increment/decrement helpers for `Counter` and `UpDownCounter`. |
| [`HistogramTimerExtensions`](./Terp.Diagnostics.HistogramTimerExtensions) | Extensions to time code blocks into a `Histogram` of seconds. |
| [`TerpHttpMetricsHandler`](./Terp.Diagnostics.TerpHttpMetricsHandler) | Adds the tags `api=<apiName>` and `status_class` (`2xx`, `3xx`, …, or `error`) to the built-in HttpClient metrics (meter `System.Net.Http`, e.g. `http.client.request.duration`) of every request that passes through it. It records no instruments of its own. |
| [`TimerScope`](./Terp.Diagnostics.TimerScope) | Measures the time between [`HistogramTimerExtensions.StartTimer`](./Terp.Diagnostics.HistogramTimerExtensions) and [`TimerScope.Dispose`](./Terp.Diagnostics.TimerScope) and records it in seconds on a `Histogram`. Allocation-free. |
