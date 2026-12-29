# AGENTS.md

Instructions for coding agents and contributors working in this repository. Read this file before changing anything.

## Read first

Use the documentation in this order:

1. [PROJECT.md](PROJECT.md) — product scope, requirements, and acceptance criteria. The v1 scope is frozen.
2. [docs/UX.md](docs/UX.md) — required screen behavior and interaction details.
3. [docs/DATA_MODEL.md](docs/DATA_MODEL.md) — entities, validation, deletion, status, and ordering rules.
4. [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) — technical design and solution layout.
5. [docs/ROADMAP.md](docs/ROADMAP.md) — current milestone and task checklist.

If two documents conflict, stop and surface the conflict instead of choosing silently. Update the affected docs together with any approved behavior change.

## Current state

- **Documentation and Milestones 0–2 are complete** (29 December 2026). The next step is **Milestone 3 — Phases and project tasks** in [docs/ROADMAP.md](docs/ROADMAP.md).
- The solution `DevProjectTracker.sln` contains `src/DevProjectTracker` (Blazor Web App, Interactive Server, global interactivity) and `tests/DevProjectTracker.Tests` (xUnit, project reference to the web app).
- M1 implemented the domain entities, `AppDbContext`, the committed `InitialCreate` migration, `ProjectService`, and project create/edit/delete pages. `Program.cs` creates `App_Data/` and applies pending migrations at startup; the SQLite file is at `src/DevProjectTracker/App_Data/devtracker.db`.
- M2 added pure domain helpers `ProjectStatusCalculator`, `ProjectProgress`, and `ProjectDashboard`, the `ProjectSummary` read model with `ProjectService.ListSummariesAsync`/`GetSummaryAsync`, dashboard effective-status tiles and ordered project cards, shared `ProjectStatusBadge`/`ProjectProgressDisplay` components, and the project page header with the Behind explanation note. The edit form also notes when a project currently displays as Behind.
- The current UI is intentionally partial: `Dashboard.razor` has the header/create form, five status count tiles, and ordered project cards or empty state; quick-add and the Independent tasks panel arrive in M4. `ProjectPage.razor` has the header (badge, Behind note, dates, progress), edit, delete, and not-found state; Phases and Unphased tasks sections arrive in M3. Do not treat the current screens as the complete [UX.md](docs/UX.md) screens.
- `TimeProvider` and the single `GetLocalToday()` helper are used by the dashboard, project page, and project form for today's local date; keep clock access centralized with no scattered `DateTime.Today` calls. Effective status is recalculated when pages load or reload.
- EF Core SQLite and Design `10.0.16` are referenced; `dotnet-ef` `10.0.16` is pinned in `.config/dotnet-tools.json` and is usable from the repo root.
- Tests include pure domain tests (effective status truth table/boundary, progress zero-task and percentage bounds, dashboard ordering and counts) and SQLite-backed tests (shared open in-memory connection, migrations applied) for project validation, save/read, date rules, summary/progress inclusion and exclusion, delete counts, cascade behavior, and the local-date helper. No EF InMemory provider is used.
- .NET SDK 10.0.116 is installed in WSL. M2 build, tests (67), browser walkthrough (statuses, counts, ordering, progress display, Behind transitions, delete confirmation counts, restart persistence), and migration startup were verified on 29 December 2026.

## Non-negotiables

- **.NET 10 LTS, C# end to end.** One Blazor web project and one xUnit test project. No separate API project, no JavaScript framework, no npm build.
- **Blazor Web App with Interactive Server rendering**, Bootstrap styling, and minimal custom CSS.
- **EF Core + SQLite.** Migrations are committed; the database file is not. Use `IDbContextFactory<AppDbContext>` and short-lived contexts per operation.
- **Single local user.** No authentication, authorization, telemetry, cloud calls, or external services. Bind to localhost only.
- **SQLite lives at `App_Data/devtracker.db`** under the web project's content root. Never commit it or anything under `App_Data/`.
- **Scope is fixed.** Do not add features from the out-of-scope list or new dependencies without explicit user approval. Put new ideas in the post-v1 backlog in `docs/ROADMAP.md`.
- **No secrets or generated build output in git.** `bin/`, `obj/`, local databases, and IDE state stay ignored.

## Architecture at a glance

```text
Blazor components/pages  →  services (validation + business rules)  →  EF Core  →  SQLite
```

- Components never use `AppDbContext` directly. They call services through dependency injection.
- Business rules live in services and small pure domain helpers, not in `.razor` files.
- No generic repository layer, CQRS, mediator, AutoMapper, or other extra architecture.
- **Behind is never stored or accepted as a manual status.** It is derived by the status calculator from the manual status, proposed end date, and today's local date.
- Use the domain names in [docs/DATA_MODEL.md](docs/DATA_MODEL.md): `Project`, `Phase`, `TaskItem`, `ProjectStatus`, `EffectiveProjectStatus`, `TaskPriority`.

## Solution layout

After Milestone 2:

```text
.config/
  dotnet-tools.json              # dotnet-ef 10.0.16 local tool
DevProjectTracker.sln
src/DevProjectTracker/
  DevProjectTracker.csproj       # EF Core Sqlite + Design 10.0.16
  Program.cs                     # DI, App_Data DB path, startup migrations
  appsettings.json, appsettings.Development.json
  Properties/launchSettings.json # HTTP profile: http://localhost:5025
  Components/
    App.razor, Routes.razor, _Imports.razor
    Layout/                      # MainLayout, NavMenu, ReconnectModal
    Pages/
      Dashboard.razor            # / (status tiles, ordered project cards, create form)
      ProjectPage.razor          # /projects/{ProjectId:int} (header, edit, delete)
      Error.razor, NotFound.razor
    Projects/
      ProjectCard.razor
      ProjectForm.razor
      ProjectFormModel.cs
      ProjectProgressDisplay.razor
      ProjectStatusBadge.razor
    Shared/
      DeleteConfirmation.razor
      DateDisplay.cs
  Domain/
    Project.cs, Phase.cs, TaskItem.cs
    ProjectStatus.cs             # ProjectStatus, EffectiveProjectStatus, TaskPriority
    ProjectStatusLabels.cs
    ProjectStatusCalculator.cs   # pure effective status
    ProjectProgress.cs           # pure completed/total counts, fraction, percent
    ProjectDashboard.cs          # pure card ordering and status counts
  Data/
    AppDbContext.cs
    Migrations/                  # InitialCreate + snapshot (committed, generated)
  Services/
    ProjectService.cs
    ServiceValidationException.cs
    ServiceNotFoundException.cs
    TimeProviderExtensions.cs    # GetLocalToday()
    Models/
      ProjectInput.cs
      ProjectDeleteSummary.cs
      ProjectSummary.cs
  wwwroot/                       # Bootstrap assets, app.css, favicon
  App_Data/                      # runtime only, gitignored
tests/DevProjectTracker.Tests/
  DevProjectTracker.Tests.csproj
  Domain/
    ProjectDashboardTests.cs
    ProjectProgressTests.cs
    ProjectStatusCalculatorTests.cs
  Services/
    ProjectServiceTests.cs
    TimeProviderExtensionsTests.cs
    TestSupport.cs               # shared in-memory SQLite DB + fake clock
```

M3–M4 add `Services/PhaseService.cs`, `Services/TaskService.cs`, their tests and the shared task form; `Components/Phases/` phase section/form; `Components/Tasks/` quick-add, independent tasks panel, task list/row/form; and expand the dashboard and project page with those sections. The full current tree and the remaining planned files are in [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md#5-solution-layout). Extend the M2 dashboard/project-page presentation rather than layering duplicate presentations beside it. Keep this section updated when the structure changes.

## Commands

Verified in Milestones 0–2 from the repository root. Update README and this section if commands change.

```bash
# Build everything
dotnet build DevProjectTracker.sln

# Run all tests
dotnet test DevProjectTracker.sln

# Run the app from the repository root
dotnet run --project src/DevProjectTracker

# Restore pinned local tools (dotnet-ef) from .config/dotnet-tools.json
dotnet tool restore

# Add a migration after changing the model
dotnet ef migrations add <MigrationName> --project src/DevProjectTracker
```

- `dotnet run --project src/DevProjectTracker` uses the HTTP launch profile at <http://localhost:5025> (Development environment, no HTTPS redirection).
- `dotnet-ef` 10.0.16 (matching EF Core) is pinned as a local tool in `.config/dotnet-tools.json`, so no global tool install is required.
- The migration command is live (for example `dotnet ef migrations add AddPhases --project src/DevProjectTracker --output-dir Data/Migrations`). Commit generated migrations; never hand-edit them.
- Migrations are applied automatically at app startup, and `src/DevProjectTracker/App_Data/` is created if missing. To reset local data, stop the app and delete `src/DevProjectTracker/App_Data/devtracker.db*` (never a tracked file).
- Update README and this section if commands or structure change.

## Coding conventions

### C# and async

- Nullable reference types and implicit usings enabled. Prefer file-scoped namespaces.
- Async service/database methods end in `Async`, await I/O, and avoid `.Result` / `.Wait()`.
- Keep methods small and names explicit. Favor readability for a beginner over cleverness.
- Use `DateOnly` for business dates and UTC timestamps for audit fields.

### Domain, validation, and data

- Services are authoritative for validation. Blazor form validation is for user feedback only.
- Trim names and titles; treat blank required values as invalid; normalize empty optional text to `null`.
- Enforce all rules in [docs/DATA_MODEL.md](docs/DATA_MODEL.md), especially:
  - proposed end date is never before start date;
  - a task phase requires a project and the phase must belong to that project;
  - independent tasks have neither project nor phase.
- Progress is computed from tasks, never stored.
- Deletion cascades are explicit: project → phases and project tasks; phase → its tasks. Independent tasks are unaffected.
- Count confirmation numbers from the database so they match what will actually be deleted.
- Date logic must accept an explicit `today` value so tests can cover boundaries without depending on the clock. The UI supplies today's local date from one place (for example `TimeProvider`).
- Enums persist as integers. Do not reorder existing enum values; append new values if that ever becomes necessary.
- Do not hand-edit generated migrations or edit the local database file directly.

### Blazor UI

- Follow [docs/UX.md](docs/UX.md) exactly for required content, ordering, empty states, and focus behavior.
- Pages load their own data through services, compose small components, and reload affected data after mutations.
- Use `EditForm` with data annotations for form UX. Show validation and service errors without discarding user input. Disable duplicate submits while saving.
- Keep simple inline or dedicated forms; avoid JavaScript-dependent modal libraries. A confirmation step may be an inline panel or a simple dialog.
- Preserve quick-add behavior: Enter submits, title-only is enough, project is optional, phase is enabled only after a project is chosen, and success clears all fields and returns focus to the title.
- Status must be readable as text, not only by color. Use labels for inputs and real buttons/links for actions.
- No search, filters, charts, sorting controls, drag-and-drop, or other unrequested UI.

### Tests

- Use xUnit. Test domain calculators with explicit dates.
- Use the SQLite provider with a shared open in-memory connection for service/EF tests; do not use the EF Core InMemory provider, because it does not enforce relational behavior or cascades.
- Required coverage:
  - effective status truth table and date boundary (end date today vs. tomorrow);
  - progress including phase and unphased project tasks and excluding independent tasks;
  - task/project/phase invariants and project-change resets;
  - project and phase date/name validation;
  - cascade deletion and confirmation counts.
- Every bug fix should add a regression test where practical.

## Workflow

1. Read the current milestone checklist in [docs/ROADMAP.md](docs/ROADMAP.md) and the relevant docs above.
2. Implement the smallest complete slice for the next unchecked task. Do not bundle unrelated improvements.
3. Add or update tests, then run `dotnet build` and `dotnet test`.
4. For UI work, run the app and walk through the affected flow in a browser, including empty/error states where relevant.
5. Update docs and tick roadmap checkboxes in the same change. Keep README status/screenshots current at milestones.
6. Report what changed, how it was verified, and any remaining risk or follow-up.

### Git

- Make small, focused commits when committing, using conventional prefixes such as `docs:`, `chore:`, `feat:`, `fix:`, `test:`, and `refactor:`.
- Never commit `bin/`, `obj/`, `App_Data/`, database files, secrets, or IDE state.

## When to stop and ask

Ask the user before:

- adding a feature not covered by [PROJECT.md](PROJECT.md);
- adding a third-party dependency or JavaScript library;
- changing the domain model, status rules, deletion behavior, or acceptance criteria;
- changing the public repo, license, or release commitments;
- anything involving credentials, external services, hosting, or money.

For minor implementation details not fixed by the docs, choose the simplest option consistent with the docs and record it in the final summary.

## Documentation upkeep

- [README.md](README.md): user-facing overview, status, run commands, screenshots.
- [PROJECT.md](PROJECT.md): scope and acceptance criteria — changes require explicit user approval.
- [docs/UX.md](docs/UX.md), [docs/DATA_MODEL.md](docs/DATA_MODEL.md), [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md): keep in sync with behavior and design.
- [docs/ROADMAP.md](docs/ROADMAP.md): check off tasks; update current status, actual completion dates, and post-v1 backlog.
- [docs/DECISIONS.md](docs/DECISIONS.md): append a new decision when an important choice is made; do not rewrite history. Mark older decisions superseded when applicable.
- This file: update commands, layout, and current state once code exists.
