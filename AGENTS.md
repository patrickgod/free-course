# AGENTS.md

Guidance for AI agents and developers working in this repository.

## Project

Blazor Web App on .NET 10 (`free-course.csproj`, root namespace `free_course`).

## Architecture: Vertical Slice + CQRS

Organize code by **feature (vertical slice)**, not by technical layer. Each feature lives in its own folder under `Features/` and contains everything it needs: command/query, handler, validator, endpoint/component wiring, and feature-specific models.

```
Features/
  Courses/
    GetCourses/
      GetCoursesQuery.cs
      GetCoursesHandler.cs
      GetCoursesResponse.cs
    CreateCourse/
      CreateCourseCommand.cs
      CreateCourseHandler.cs
      CreateCourseValidator.cs
```

### CQRS with a custom mediator

- Use **CQRS**: commands mutate state, queries read state. A handler never does both.
- Use a **custom mediator implementation** — do **not** add MediatR or any third-party mediator package. The mediator lives in shared infrastructure (e.g. `Common/Mediator/`) and consists of small interfaces like `ICommand<TResponse>`, `IQuery<TResponse>`, `ICommandHandler<,>`, `IQueryHandler<,>`, and an `IMediator`/`ISender` that resolves handlers via DI.
- One handler per command/query. Handlers contain the use-case logic directly.

### What NOT to do

- **No repositories.** Handlers use the EF Core `DbContext` directly.
- **No services unless genuinely necessary.** Logic belongs in handlers. Only extract a service when real, cross-cutting behavior is shared by multiple slices (e.g. an email sender, current-user accessor). When a service is justified, register it via **dependency injection** behind an interface.
- No generic "managers", "helpers", or anemic abstraction layers.
- Don't share DTOs between slices "to be DRY" — each slice owns its request/response types, even if they look similar.

## Files

- **One type per file, individual files for everything.** Every class, record, interface, and enum gets its own file named after the type. No nesting multiple public types in one file.

## Database

- **SQL Server Express** with **EF Core, code-first migrations**.
- Connection string in `appsettings.json` / `appsettings.Development.json`.
- Entities live in a shared `Domain/` (or `Data/Entities/`) folder, one file each; configuration via `IEntityTypeConfiguration<T>` classes, one file each.
- Create a migration for every model change: `dotnet ef migrations add <Name>`.
- Never edit applied migrations; add a new one instead.

## General practices

- Always follow current .NET/C# best practices: nullable reference types are enabled — keep code warning-free; use `async`/`await` end-to-end with `CancellationToken` parameters; prefer `record` types for commands, queries, and responses.
- Use constructor/primary-constructor dependency injection; register everything in `Program.cs` (or feature-level extension methods like `AddCoursesFeature()` once registration grows).
- Validate input at the slice boundary (validator per command/query where needed).
- Keep Blazor components in `Components/` thin: they dispatch commands/queries through the mediator and render the result — no business logic in components.
