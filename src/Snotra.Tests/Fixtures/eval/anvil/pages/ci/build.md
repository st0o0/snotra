---
url: /ci/build.md
---

# Build Pipeline

The build has one job: prove the solution compiles cleanly, is formatted, and passes its tests. All commands run from the repository root.

The template repositories ([dotnet.application](https://github.com/st0o0/dotnet.application), [dotnet.library](https://github.com/st0o0/dotnet.library)) ship with CI workflows that run these steps automatically. See [GitHub Actions](github-actions) for the workflow setup.

## Steps

```powershell
dotnet build src/YourApp.slnx
dotnet format src/YourApp.slnx --verify-no-changes
dotnet test --solution src/YourApp.slnx
```

1. `dotnet build` compiles every project.
2. `dotnet format --verify-no-changes` fails when any file deviates from `.editorconfig`.
3. `dotnet test --solution` runs every test project in the solution, as CI does.

Run `dotnet format` locally after editing `.cs` files so CI does not reject the change.

## Zero warnings

Set `TreatWarningsAsErrors` once in `Directory.Build.props`:

```xml
<Project>
  <PropertyGroup>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>
</Project>
```

::: danger Never add NoWarn
The build must stay at 0 warnings. Fix the cause. Do not add `<NoWarn>`, `#pragma warning disable`, or `.editorconfig` severity downgrades to make a warning go away.
:::

Warnings as errors also gives you compile-time guarantees for patterns like exhaustive `switch` expressions (a missing arm is CS8509).

## Tests: dotnet test with the MTP runner

xUnit v3 test projects are executables on Microsoft.Testing.Platform (MTP). The .NET 10 SDK has a `dotnet test` mode built for MTP; it is switched on by the `test` section in `src/global.json`:

```json
{
  "test": {
    "runner": "Microsoft.Testing.Platform"
  }
}
```

With that entry, `dotnet test --solution src/YourApp.slnx` is the solution-wide command and the one CI runs. A single project is selected with `--project`, or run directly as an executable:

```powershell
dotnet test --solution src/YourApp.slnx
dotnet run --project src/YourApp.Download.Tests/YourApp.Download.Tests.csproj
```

:::warning Without the runner entry, do not use dotnet test
Without the `test` section in `global.json`, `dotnet test` falls back to VSTest mode, which treats MTP projects as a legacy case and silently ignores VSTest-only options. Add the entry first, or run the test projects with `dotnet run`.
:::

Microsoft's documentation ([Testing with dotnet test](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-with-dotnet-test)) states that in MTP mode a solution is passed as `--solution` and a project as `--project` (not positionally), and that the extra `--` before test application arguments is optional, for example `dotnet test --report-trx`. The option itself needs the `Microsoft.Testing.Extensions.TrxReport` extension in the test project.

In test code, pass `TestContext.Current.CancellationToken` to every call that accepts a `CancellationToken` (analyzer xUnit1051). The code fix can apply this:

```powershell
dotnet format analyzers src/YourApp.slnx --diagnostics xUnit1051 --severity info
```

## Coverage and quality gate

| Signal | Role |
|--------|------|
| Code coverage | Collected and reported, **not a gate** |
| Mutation testing | **The quality gate** |

Coverage only shows which lines ran. Mutation testing shows whether the tests would notice a change in behavior. Do not set a minimum coverage threshold that fails the build, because it rewards assertion-free tests.

See [GitHub Actions](github-actions) for how mutation testing is scheduled.

## Slopwatch

The CI lint job also runs Slopwatch when a repository sets `slopwatch: true`. The command is `dotnet tool restore` followed by `dotnet slopwatch analyze -d . --fail-on warning` from the repo root. Without `--fail-on warning`, Slopwatch only fails on errors and lets warnings such as `#pragma warning disable` pass. See [Slopwatch](../ai/slopwatch).

## Checklist

* \[x] Build and format run from the repo root
* \[x] `TreatWarningsAsErrors` in `Directory.Build.props`
* \[x] No `NoWarn` anywhere
* \[x] `test.runner` set to `Microsoft.Testing.Platform` in `src/global.json`; tests run with `dotnet test --solution`
* \[x] Coverage collected, mutation score is the gate
