namespace Snotra.Tests.Eval;

/// <summary>
/// Queries a coding agent would ask, with the pages or sections that answer them. Extend-only: a query that ranks badly
/// is a finding, not a reason to change it.
/// </summary>
internal static class GoldenSet
{
    public static IReadOnlyList<GoldenQuery> Queries { get; } =
    [
        // Keyword: one or two exact terms.
        Keyword("PipeTo", Anvil("/akka/actor-design.md", "Async work: PipeTo, not ContinueWith")),
        Keyword("Unknown = 0", Anvil("/csharp/enum-conventions.md", "Every enum starts with `Unknown = 0`")),
        Keyword("IValidateOptions", Anvil("/config/options-pattern.md", "Validation: IValidateOptions")),
        Keyword("TimeProvider", Anvil("/csharp/async-patterns.md", "TimeProvider, not DateTime")),
        Keyword(
            "BackoffSupervisor",
            Terp("/akka/backoff.md"),
            Anvil("/akka/supervision.md", "Backoff for persistent actors"),
            Anvil("/terp/usage.md", "4. Backoff comes from Terp")),
        Keyword("PortFinder", Terp("/utilities/helpers.md", "PortFinder")),
        Keyword("Stryker", Anvil("/testing/mutation-testing.md")),
        Keyword("AsyncLock", Terp("/utilities/helpers.md", "AsyncLock")),
        Keyword(
            "passivation",
            Anvil("/akka/cluster.md", "Passivation"),
            Terp("/akka/entity-region.md", "Idle passivation"),
            Terp("/akka/entity-region.md", "Entity-initiated passivation")),
        Keyword("Directory.Build.props", Anvil("/getting-started/project-scaffolding.md", "Directory.Build.props")),

        // Natural language: a full question with function words.
        Natural("how do I validate options at startup", Anvil("/config/options-pattern.md", "Validation: IValidateOptions"), Terp("/terp/options.md", "Validate with a validator class")),
        Natural("how should I name actors", Anvil("/akka/actor-design.md", "Naming")),
        Natural("what is the rule for enums that are stored in the database", Anvil("/csharp/enum-conventions.md", "Persistence enums: explicit values on every member")),
        Natural("how do I test an actor without a real actor system", Anvil("/akka/state-management.md", "Testing benefit"), Anvil("/testing/actor-testing.md", "State-only unit tests")),
        Natural("how do I wait for async state in tests", Anvil("/testing/philosophy.md", "No `Thread.Sleep` / `Task.Delay`"), Anvil("/testing/actor-testing.md", "Timeouts")),
        Natural("when should I use cluster sharding", Anvil("/akka/cluster.md", "Choosing a shape"), Anvil("/akka/cluster.md", "Shard Regions")),
        Natural("how do I time an async operation", Terp("/diagnostics.md", "Time an async operation with TimeAsync")),
        Natural("how do I write a startup gate", Terp("/terp/gates.md", "Define a gate")),
        Natural("how do I find a free port for a test server", Terp("/utilities/helpers.md", "PortFinder")),
        Natural("how do I create a new project from a template", Anvil("/getting-started/project-scaffolding.md", "Template repositories")),

        // Paraphrase: the documentation uses other words than the query.
        Paraphrase("stop blocking threads while waiting on tasks", Anvil("/csharp/async-patterns.md", "No blocking on async")),
        Paraphrase("retry with increasing delays between attempts", Terp("/utilities/resilience.md")),
        Paraphrase("make a record immutable and not inheritable", Anvil("/csharp/type-design.md", "Seal everything")),
        Paraphrase("keep the clock out of code so tests are deterministic", Anvil("/csharp/async-patterns.md", "TimeProvider, not DateTime")),
        Paraphrase("restart a child actor after it crashes with a delay", Terp("/akka/backoff.md"), Anvil("/akka/supervision.md", "Backoff for persistent actors")),
        Paraphrase("convert one enum into another safely", Anvil("/csharp/enum-conventions.md", "Enum-to-enum mapping: exhaustive `switch`")),
        Paraphrase("assertions that always pass and prove nothing", Anvil("/testing/assertions.md", "No vacuous assertions")),
        Paraphrase("run the app in containers during development", Anvil("/getting-started/dev-environment.md", "Docker Compose")),
        Paraphrase("which logger to use inside an actor versus a service", Anvil("/observability/logging.md", "Which logger")),
        Paraphrase("fail the build on any compiler complaint", Anvil("/csharp/coding-standards.md", "Warnings as errors"), Anvil("/ci/build.md", "Zero warnings")),

        // Cross source: the answer is in the conventions (anvil), the library docs (terp) or both.
        CrossSource("how to register an actor with backoff supervision", Terp("/akka/backoff.md"), Terp("/akka/actor-registration.md")),
        CrossSource("how to configure options with validation using setups", Anvil("/config/options-pattern.md"), Terp("/terp/options.md")),
        CrossSource("one actor system per host", Anvil("/terp/usage.md", "2. One actor system per host"), Terp("/akka/actor-system.md", "One actor system per host")),
        CrossSource("entity region versus cluster sharding", Anvil("/akka/cluster.md", "Local Entity Regions"), Terp("/akka/entity-region.md")),
        CrossSource("how do I resolve actors with dependency injection", Anvil("/akka/actor-design.md", "Dependency injection and actor resolution"), Terp("/akka/resolve.md")),
        CrossSource("how to write a setup class and list it in the host", Anvil("/terp/usage.md", "1. One setup per concern, listed explicitly"), Terp("/terp/setups.md")),
        CrossSource("how do I look up a registered actor", Anvil("/terp/usage.md", "3. Resolve actors by marker, never pass `IActorRef` through constructors"), Terp("/akka/registry.md", "Registry lookups")),
        CrossSource("what to use instead of a hand-written backoff helper", Anvil("/terp/usage.md", "Before adding a helper"), Terp("/utilities/resilience.md")),

        // Hold-out: written after the ranking change without running them first, to check the gain is not fitted to the queries above.
        HoldOut(Keyword("ValidationFailures", Terp("/terp/options.md"), Terp("/api/Terp.Options.ValidationFailures.md"))),
        HoldOut(Keyword("ArchUnitNET", Anvil("/testing/architecture-tests.md"))),
        HoldOut(Keyword("EntityRegionOptions", Terp("/akka/entity-region.md"), Terp("/api/Terp.Akka.Entities.EntityRegionOptions.md"))),
        HoldOut(Natural("how do I add metrics to a service", Anvil("/observability/metrics.md"), Terp("/diagnostics.md"))),
        HoldOut(Natural("where do I put the GitHub Actions workflow", Anvil("/ci/github-actions.md"))),
        HoldOut(Natural("how do I persist actor state with snapshots", Anvil("/akka/persistence.md"), Anvil("/akka/state-management.md"))),
        HoldOut(Paraphrase("check that surviving mutants are killed by tests", Anvil("/testing/mutation-testing.md"))),
        HoldOut(Paraphrase("enforce layering rules between projects automatically", Anvil("/testing/architecture-tests.md"))),
        HoldOut(Paraphrase("shape of request and response types for an endpoint", Anvil("/api/models-and-mapping.md"), Anvil("/api/minimal-api.md"))),
        HoldOut(CrossSource("measure how long an http call takes", Terp("/diagnostics.md"), Anvil("/observability/metrics.md"))),
        HoldOut(CrossSource("stop an idle entity actor", Terp("/akka/entity-region.md"), Anvil("/akka/cluster.md"))),
        HoldOut(CrossSource("check a dependency is ready before the host starts", Terp("/terp/gates.md"), Anvil("/terp/usage.md"))),
    ];

    private static GoldenQuery HoldOut(GoldenQuery query) => query with { HoldOut = true };

    private static GoldenTarget Anvil(string path, string? heading = null) => new("anvil", path, heading);

    private static GoldenTarget Terp(string path, string? heading = null) => new("terp", path, heading);

    private static GoldenQuery Keyword(string query, params GoldenTarget[] targets) => new(query, QueryCategory.Keyword, targets);

    private static GoldenQuery Natural(string query, params GoldenTarget[] targets) => new(query, QueryCategory.NaturalLanguage, targets);

    private static GoldenQuery Paraphrase(string query, params GoldenTarget[] targets) => new(query, QueryCategory.Paraphrase, targets);

    private static GoldenQuery CrossSource(string query, params GoldenTarget[] targets) => new(query, QueryCategory.CrossSource, targets);
}
