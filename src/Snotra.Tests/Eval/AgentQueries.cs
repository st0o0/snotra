namespace Snotra.Tests.Eval;

/// <summary>
/// The search queries a model wrote for each task: every distinct query of the first run of the task in the snotra arm of the
/// value benchmark with Haiku (set llms on 2026-12-14, set docfx on 2026-12-15), verbatim and in the order they were sent.
/// They are short keyword queries, unlike the task prompt the scripted agent searches with, and so show what a search
/// result carries for the way an agent really asks. A query is never edited because of its result.
/// </summary>
internal static class AgentQueries
{
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> ByTask { get; } = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
    {
        ["T01"] = ["BackoffOnRestartSupervisor Props restart after growing delay minimum maximum random factor defaults"],
        ["T02"] =
        [
            "Akka.NET cluster singleton restart after failure BackOff supervisor persistent journal unavailable",
            "Akka.NET ClusterSingletonManager Props BackoffOnRestartSupervisor PoisonPill stop itself without restart",
        ],
        ["T03"] = ["health check startup wait until database ping retry interval timeout"],
        ["T04"] = ["options validation ValidateOnStart IValidateOptions"],
        ["T05"] =
        [
            "Akka.NET actor passivation receive timeout stop self",
            "Akka.NET bounded concurrency max actors limit per node",
            "SetReceiveTimeout ReceiveTimeout Passivate self stop actor idle",
            "Terp limit maximum number of actors per node child-per-entity parent",
        ],
        ["T06"] =
        [
            "Akka.NET ActorSelection ForwardTo child actor reply directly to original sender Tell with Sender",
            "Akka.Hosting IRequiredActor ActorRegistry lookup actor by marker type",
        ],
        ["T07"] =
        [
            "Akka.Hosting AddAkka actor system name valid characters multiple actor systems",
            "register actor system in host with AddAkka and actor registration",
        ],
        ["T08"] = ["retry backoff jitter exponential delay"],
        ["T09"] =
        [
            "akka messages command query event response naming file organization",
            "Result type response interface Success Failure messages",
        ],
        ["T10"] =
        [
            "metrics Meter Counter Histogram OpenTelemetry AddMeter",
            "logging metrics observability conventions",
        ],
        ["T11"] =
        [
            "PipeTo pipe task result to actor failure",
            "Akka.Streams log elements Log stage ILoggingAdapter",
        ],
        ["T12"] =
        [
            "Akka.NET cluster sharding order actor passivation idle timeout restart backoff",
            "Akka.NET cluster sharding message extractor entity region registration",
        ],
        ["D01"] =
        [
            "CoordinatedShutdown run-by-clr-shutdown-hook terminate-actor-system exit-clr",
            "coordinated shutdown HOCON akka.coordinated-shutdown configuration",
        ],
        ["D02"] =
        [
            "Akka.Streams stage drop head queue overflow buffer; default asynchronous stage buffer size HOCON",
            "akka.stream materializer initial-input-buffer-size max-input-buffer-size",
        ],
        ["D03"] = ["split brain resolver keep majority static quorum stable-after down-all-when-unstable Kubernetes"],
        ["D04"] = ["persistent actor recovery max concurrent recoveries stash capacity persist failure"],
        ["D05"] =
        [
            "Akka.NET TestKit TestKit.Default.Timeout ScaleFactor dilated duration",
            "AwaitAssert default timeout interval",
            "EventFilter ExpectOne intercept timeout config key",
            "akka.test.single-expect-default default-timeout filter-leeway timefactor",
        ],
        ["D06"] = ["DotNetty transport write batching flush Akka.Remote batching-enabled batch-size flush-interval"],
    };
}
