# Cloud.NETive

A .NET 10 + .NET Aspire 17 microservices **template**. It deliberately shows three weights of DDD side by side, so match the
style of the service you are in rather than making them uniform.

| Service | Style | Rules |
|---|---|---|
| `src/Services/Translation` | No DDD | Everything in one `Program.cs` |
| `src/Services/AI` | Pragmatic DDD | Minimal APIs in `Apis/` inject `AIDbContext` directly. No MediatR, no repositories |
| `src/Services/Finance` | Pure DDD | Controllers call `IMediator` only. Private setters, factory methods, value objects, repository interface in Domain |

- Request flow: Web -> Gateway (YARP) -> services, wired in `src/Orchestrator/CloudNative.AppHost/Program.cs`.
- Finance use cases live in `Application/Commands|Queries/<UseCase>/` as command or query + handler (+ FluentValidation
  validator, run by `ValidationBehavior`).
- Empty stubs: MAUI, Data, Testing, EventBus, IntegrationEventLogEF, all `CloudNative.Infra.*`, Inventory's Domain and
  Infrastructure. AI embeddings, translation and agent chat are mocks. The AppHost does not start Inventory or WebCrawler.
- When docs and code disagree, trust the code.

## Validation

```bash
dotnet build CloudNative.slnx
dotnet test tests/Architecture/CloudNative.ArchitectureTests/
dotnet run --project src/Orchestrator/CloudNative.AppHost --launch-profile http   # http://localhost:15002
```

- `dotnet build` does not run the architecture tests. Never add an allowlist entry to make one pass.
- Projects target `net10.0`. With only a newer runtime installed, set `DOTNET_ROLL_FORWARD=Major` before running the AppHost or
  a service.
- Building the AppHost needs Aspire CLI 17; without one on `PATH` the build downloads it.
- Tests use xUnit v2. Every production fix ships its regression test in the same change.
- Fix analyzer findings in code, never with `[SuppressMessage]`, `#pragma` or `NoWarn`.

## Conventions

- **Packages.** Central Package Management: no `Version=` on a `<PackageReference>`; versions live in `Directory.Packages.props`,
  and a package family stays on one version. No preview versions. Never reference `Microsoft.AspNetCore.OpenApi`, which conflicts
  with Swashbuckle 10; use `using Microsoft.OpenApi;`, not `Microsoft.OpenApi.Models`.
- **Structure.** Every project is named `CloudNative.*` and is in `CloudNative.slnx`.
  [ADR-001](../docs/ADRs/001-service-architecture-patterns.md) decides how many projects a service gets. Non-.NET code belongs
  only in `src/Agents/mcp-servers/`.
- **New service.** Reference `CloudNative.ServiceDefaults`, call `builder.AddServiceDefaults()` and `app.MapDefaultEndpoints()`,
  add it to `CloudNative.slnx`, then register it in the AppHost (`.csproj` reference and `Program.cs`). HTTP-only
  `launchSettings.json` profiles.
- **API.** Routes under `/api/v1/...`; endpoints return `ApiResponse<T>` (`CloudNative.Core.Models`). Controllers carry
  `[ProducesResponseType]` and a one-sentence `<summary>`.
- **C#.** `.editorconfig` and [the C# conventions](instructions/csharp-coding-conventions.instructions.md).
- Update `README.md` and the related docs in the same commit as the code.

## Hard constraints

- **Layering.** Domain depends on no outer layer or framework, and Application never on Infrastructure. Finance controllers reach
  the domain only through MediatR.
- **Secrets.** No connection string, API key or password in a committed file or as a default in code. `ConnectionStrings:FinanceDb`
  and `ConnectionStrings:AIDb` must be supplied.
- **Config.** `appsettings.json` is gitignored, so a config change there is local only. Say so when a change depends on it.
- **Service discovery.** Call another service by its AppHost resource name, never a hardcoded URL or port.
- **Errors.** `GlobalExceptionMiddleware` maps only argument, invalid-operation and unauthorized exceptions; anything else
  returns 500. Add the mapping when you introduce an exception a client should see as 4xx.
