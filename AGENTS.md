# Repository Guidelines

## Scope
You are an AI assistant working within the `dotnet-integration-testing.sln` solution (ASP.NET Core 8, PostgreSQL). Follow the rules below when generating code, tests, documentation, commit messages, or configuration files. Keep changes aligned with this repository’s structure and tooling.

## Project Structure & Modules
- `src/WebService/`: ASP.NET Core 8 API (controllers, EF Core, configuration).
- `src/WebService/Database/`: DbContext, entity config, EF Core migrations.
- `src/WebService/Controllers/`: API endpoints (e.g., `ProductController`).
- `tests/WebService.Specs/`: Placeholder for tests (add a test project here).
- `docs/`: Architecture diagrams and notes.
- Root: `dotnet-integration-testing.sln`, `docker-compose.yml`, `README.md`.

## Build, Test, and Development
- `docker-compose up -d`: Start local PostgreSQL on `127.0.0.1:5479`.
- `dotnet build`: Restore and build the solution.
- `dotnet run --project src/WebService/`: Run the API at `http://localhost:8120` (Swagger at `/swagger`).
- `dotnet test`: Run tests when a test project is added under `tests/`.
Notes: EF Core migrations run automatically on startup. Connection string key: `MainConnection` (see `appsettings.Development.json`).

## Coding Style & Naming
- Indentation: 4 spaces; file-scoped namespaces; one public type per file.
- C# naming: PascalCase for types/methods, camelCase for locals/parameters, `I`-prefix for interfaces.
- Web API: Controllers end with `Controller` and use route attributes (e.g., `[Route("/api/products")]`).
- Data: EF Core is configured for snake_case database names; keep this convention.
 - Async: do not block async code (avoid `.Result`/`.GetAwaiter().GetResult()`); prefer async all the way and dispose resources correctly (sync/async).
 - Cancellation: pass `CancellationToken` to async methods where applicable.
 - Dependency Injection: constructor injection only; avoid service locator patterns.
 - Validation & Exceptions: validate inputs early (fail-fast) and throw only for exceptional cases.
 - Casting: prefer pattern matching for safe casting; avoid unsafe casts.
 - Logging: use structured logs; keep a global exception handler (middleware) for consistent error responses.

## Architecture
- Keep controllers thin; move business logic into services/application layer.
- Use migrations (`Migrate`/`MigrateAsync`) for DB initialization; `EnsureCreated` is acceptable only in tests.
- Static methods limited to pure functions or extensions; avoid global mutable state.

## Testing Guidelines
- Framework: Prefer xUnit with FluentAssertions (or NUnit if already used).
- Location: Place tests in `tests/WebService.Specs/` (or sibling test projects), include them in the `.sln`.
- Naming: Files end with `*Tests.cs`; methods use `Method_Scenario_ExpectedResult`.
- Run: `dotnet test` from repo root. Aim for meaningful coverage of controllers, validation, and DB interactions.
- Style: follow Arrange–Act–Assert with blank lines between phases; at least one meaningful assertion per test.
- Isolation: avoid shared mutable state between tests; dispose all resources properly.
- Exceptions: validate by exception type and relevant context, not exact message text.
- Integration: Testcontainers are allowed if needed; ensure all waits have timeouts; do not rely on internet connectivity.

## Commit & Pull Request Guidelines
- Commits: Short imperative subject, optional body; can be in English or Russian. Reference issues (e.g., `#123`) when relevant.
- PRs: Clear description, linked issue, test plan/steps to verify, and screenshots of Swagger or sample requests when UI/behavior changes.
- Keep changes focused; update docs/migrations as needed.

## Security & Configuration
- Secrets: Do not commit real credentials. For CI/local overrides, use environment variables to set `ConnectionStrings:MainConnection`.
- Local DB: Use `docker-compose` service `warehouse-sample-db`. The API applies migrations on startup; ensure DB is reachable before running.

## Commit
- Subject ≤72 chars, imperative mood; no trailing dot.
- Keep body: what/why/impact; wrap at ~72 chars.
- One logical change per commit; no WIP/“fix” messages.

## Process
- When feasible, reproduce bugs with a failing test before applying a fix.
- Keep the README concise about repository purpose (avoid duplicating Swagger).
- Prefer incremental, focused changes with clear rationale.
- Build must run analyzers; never bypass them locally or in CI.
- After any code change, propose a ready commit message (subject+body).
