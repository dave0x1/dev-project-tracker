# Architecture

This document describes the technical design of Hub v1 and the approved post-v1 dark mode and visual-refresh updates. It favors the simplest structure that keeps business rules testable and is approachable for a developer learning Blazor and EF Core.

Related docs: [PROJECT.md](../PROJECT.md), [DATA_MODEL.md](DATA_MODEL.md), [UX.md](UX.md), [DECISIONS.md](DECISIONS.md).

## 1. Goals and constraints

- C# end to end: Blazor UI, services, and data access all in C#.
- One small web application running locally in WSL; accessed from a browser via localhost.
- SQLite persistence through EF Core; no external database or services.
- Rules such as effective status, progress, validation, and deletion cascades must be easy to test without a browser.
- No separate API, JavaScript framework, repository layer, mediator, or other incidental architecture.
- Single user: no concurrency tokens, multi-user isolation, or authentication.

## 2. System context

```mermaid
flowchart LR
    B["Browser on Windows"] -->|"http://localhost"| A["Hub<br/>Blazor Web App (Interactive Server)"]
    A --> S["Services + domain rules"]
    S --> E["EF Core"]
    E --> D[("SQLite<br/>App_Data/devtracker.db")]
```

- The app runs under WSL. The browser reaches it through WSL's localhost forwarding using the URL printed by `dotnet run`.
- The app is bound to localhost only. There is no hosted deployment.
- No external network calls, telemetry, or third-party services exist at runtime.

## 3. Runtime model

- **Framework:** .NET 10 LTS.
- **UI hosting:** Blazor Web App with **Interactive Server** rendering enabled globally. UI events execute in C# on the server over the SignalR circuit; there is no WebAssembly project and no separate API.
- **Styling:** Bootstrap 5.3.3 (as provided by the Blazor template) plus a small token-based stylesheet in `wwwroot/app.css` and component-scoped CSS. No npm toolchain, external fonts, or third-party component library. Bootstrap's `data-bs-theme="light|dark"` color modes drive the light/dark theme; light and dark `--tracker-*` design tokens define the palette, borders, shadows, and semantic accents, map into Bootstrap variables, and back the shared component classes. Typography uses a system-first font stack.
- **JS interop:** No Blazor JS interop and no JavaScript framework. Two small static browser scripts exist for browser-only concerns: the template's `Components/Layout/ReconnectModal.razor.js` and `wwwroot/theme.js` for pre-paint theme initialization, toggle clicks, and `localStorage` persistence. Nothing in `theme.js` calls into .NET or stores server state.
- **Data:** SQLite through `Microsoft.EntityFrameworkCore.Sqlite`.
- **Tests:** xUnit project using pure domain tests and SQLite-backed service tests.

Because this is an interactive server app, all data access is server-side; the SQLite file never leaves the machine.

## 4. Layers and responsibilities

```text
Blazor pages/components  →  Services  →  EF Core / AppDbContext  →  SQLite
                               ↓
                      Domain rules & entities
```

| Layer | Responsibility | Must not |
|---|---|---|
| **Components** (`Components/`) | Render screens, collect input, show validation/errors, call services, hold transient UI state (form fields, “Show completed”, delete confirmation) | Use `AppDbContext` directly, contain business rules, or query the database itself |
| **Services** (`Services/`) | Application operations (create/update/delete/query), authoritative validation, cascade counts, task placement rules, progress data | Render UI or depend on Blazor component types |
| **Domain** (`Domain/`) | Entities, enums, and pure rule helpers such as effective status and progress calculation | Depend on EF Core, Blazor, or the current system clock |
| **Data** (`Data/`) | `AppDbContext`, entity mapping/configuration, migrations, SQLite persistence | Contain product decisions beyond relational constraints |

Dependency direction is always inward: components depend on services; services depend on domain/data; domain has no outward dependencies.

## 5. Solution layout

Milestones 0–6 delivered the solution, data layer, project/phase/task services, pure status/progress/dashboard helpers, project CRUD UI, the dashboard with quick-add, the Independent tasks panel and project cards, the project page's phase and task sections, hardened validation/stale-record behavior with form-model and service tests, final README/screenshots, and the `v1.0.0` release. Post-v1 changes on `main` add the light/dark theme toggle and script, rename the visible product to Hub, and apply the token-based visual refresh to shared layout and component styling. Solution, project, folder, and namespace identifiers keep the legacy `DevProjectTracker` names, and storage keys/paths keep their `dev-project-tracker` / `devtracker` names for compatibility (D-010). The current layout is:

```text
.config/
  dotnet-tools.json                 # dotnet-ef 10.0.16 local tool
DevProjectTracker.sln
src/
  DevProjectTracker/
    DevProjectTracker.csproj        # EF Core Sqlite + Design 10.0.16
    Program.cs                      # DI, App_Data DB path, startup migrations
    appsettings.json, appsettings.Development.json
    Properties/launchSettings.json  # HTTP profile: http://localhost:5025
    Components/
      App.razor, Routes.razor, _Imports.razor
      Layout/
        MainLayout.razor, NavMenu.razor, ReconnectModal.razor
        ThemeToggle.razor           # navbar light/dark toggle (static markup; CSS swaps label/icon)
      Pages/
        Dashboard.razor             # route: / (status tiles, quick-add, independent panel, project cards, create form)
        ProjectPage.razor           # route: /projects/{ProjectId:int} (header, edit/delete, phases, unphased tasks)
        Error.razor, NotFound.razor
      Phases/
        PhaseForm.razor             # inline add/edit phase form
        PhaseFormModel.cs
      Projects/
        ProjectCard.razor
        ProjectForm.razor
        ProjectFormModel.cs
        ProjectProgressDisplay.razor  # shared progress bar + text
        ProjectStatusBadge.razor
      Shared/
        DeleteConfirmation.razor    # inline confirmation panel
        DateDisplay.cs
      Tasks/
        QuickAddForm.razor          # dashboard title-first quick-add with optional project/phase
        IndependentTasksPanel.razor # dashboard project-less task list, toggle, edit, delete
        TaskForm.razor              # shared full create/edit task form
        TaskFormModel.cs
        TaskRow.razor               # shared task row + immediate done checkbox
    Domain/
      Project.cs, Phase.cs, TaskItem.cs
      ProjectStatus.cs              # ProjectStatus, EffectiveProjectStatus, TaskPriority
      ProjectStatusLabels.cs
      TaskPriorityLabels.cs
      ProjectStatusCalculator.cs    # pure effective-status rule
      ProjectProgress.cs            # completed/total counts, fraction, percent
      ProjectDashboard.cs           # pure card ordering and status counts
    Data/
      AppDbContext.cs
      Migrations/                   # generated, committed (InitialCreate)
    Services/
      ProjectService.cs
      PhaseService.cs
      TaskService.cs
      ServiceValidationException.cs
      ServiceNotFoundException.cs
      TimeProviderExtensions.cs     # GetLocalToday()
      Models/
        ProjectInput.cs
        ProjectDeleteSummary.cs
        ProjectSummary.cs           # project + owned task counts/progress
        PhaseInput.cs
        PhaseDeleteSummary.cs
        TaskInput.cs
        TaskDeleteSummary.cs
    wwwroot/                        # Bootstrap assets, app.css, theme.js, favicon
    App_Data/                       # runtime only, gitignored
tests/
  DevProjectTracker.Tests/
    DevProjectTracker.Tests.csproj
    Components/
      FormModelTests.cs             # defaults, validation, placement, edit copies
    Domain/
      ProjectDashboardTests.cs
      ProjectProgressTests.cs
      ProjectStatusCalculatorTests.cs
    Services/
      ProjectServiceTests.cs
      PhaseServiceTests.cs
      TaskServiceTests.cs
      TimeProviderExtensionsTests.cs
      TestSupport.cs                # SQLite in-memory database + fake clock
```

M5 hardened edge cases, expanded tests and UI checks, and fixed stale-update precedence and list ordering; M6 finalized documentation and screenshots, verified a fresh clone, and tagged `v1.0.0`. Neither milestone changed scope, product features, schema, or dependencies. Post-v1, `ThemeToggle.razor` and `wwwroot/theme.js` were added for dark mode, and `app.css` plus component markup/styles were refreshed for the visual refresh; neither changed services, schema, data, behavior, or dependencies. Keep the layer boundaries when making fixes.

- One route/page per screen: dashboard and project page. Task create/edit and project create/edit can be inline forms, expandable panels, or simple dedicated views; no separate Tasks page exists.
- Shared components keep task rows, badges, forms, and confirmation consistent across screens; `QuickAddForm` and `IndependentTasksPanel` reuse `TaskRow`, `TaskForm`, and `DeleteConfirmation`.
- No global state container. Each page loads what it needs and reloads affected data after changes.

## 6. Data access and persistence

- **Provider:** SQLite via EF Core 10; mapping details and relationships are in [DATA_MODEL.md](DATA_MODEL.md).
- **Database location:** `App_Data/devtracker.db` relative to the web project's content root. Ensure the directory exists before opening the database. The whole `App_Data/` directory is gitignored.
- **Migrations:** Initial migration committed under `Data/Migrations/`. The app applies pending migrations automatically at startup, so a fresh clone runs with `dotnet run`. Local data reset = delete the database file(s) and restart.
- **Context lifetime:** Register `IDbContextFactory<AppDbContext>` and create a short-lived context per service operation (`await using`). Do not share a tracked DbContext across a Blazor Server circuit; this avoids concurrent-operation errors and stale tracked state.
- **Queries:** Use async EF Core methods. Use `AsNoTracking` for read-only queries. Compute card counts and task totals in queries or small read models rather than loading unrelated graphs; the data set is small, so clarity comes first. SQLite cannot `ORDER BY` `DateTimeOffset` columns, so `PhaseService.ListByProjectAsync` and `TaskService.ListByProjectAsync`/`ListIndependentAsync` fetch the filtered rows and apply creation-time tie-breakers (and task due-date/done ordering) in memory through one shared task-ordering helper. Do not translate those orderings into SQL.
- **Writes:** Services load/validate/modify/save within one short-lived context. Cascade deletes are declared in the model; confirmation counts are queried before deletion from the same database.
- **Derived values:** Effective status and progress are calculated at read/display time and never stored as columns. There are no triggers, views, or background jobs.
- **Timestamps:** `CreatedAt` / `UpdatedAt` are UTC timestamps set by the service; business dates use `DateOnly` (local, date-only).

## 7. Business rules placement

- **Effective status:** `ProjectStatusCalculator` is a pure function of `(manualStatus, proposedEndDate, today)` returning one of the five effective statuses. It follows the truth table in [DATA_MODEL.md](DATA_MODEL.md#4-derived-rules). It never reads the clock itself.
- **Today's date:** Provided from one injectable source, such as `TimeProvider` registered as `TimeProvider.System` in `Program.cs`. A tiny helper converts it to the local `DateOnly`. Components and services receive “today” from that source instead of calling `DateTime.Today` in many places.
- **Progress:** `ProjectProgress` computes completed and total task counts (and percent/fraction for display) from the project's tasks. The rule for inclusion/exclusion is documented in [DATA_MODEL.md](DATA_MODEL.md#4-derived-rules) and tested independently.
- **Validation:** Services reject invalid input with clear messages, including every rule in [DATA_MODEL.md](DATA_MODEL.md#6-validation-rules). Blazor forms validate the same fields early for usability, but service validation is the authority.
- **Deletion counts and cascades:** Services expose counts for the confirmation step, then execute the delete in one operation. Cascades are enforced by EF Core/SQLite configuration; tests verify both the counts and the resulting rows.
- **Task placement:** `PhaseService` enforces required names and that a phase's project exists. `TaskService` validates titles, priorities, optional project existence, and that any phase exists and belongs to the task's project. The task form clears the phase whenever the project changes and loads only that project's phases; the service independently rejects any mismatched or project-less phase so the invariant holds even if the UI is bypassed.
- **Ordering:** Dashboard card order and task list ordering are deterministic and specified in [DATA_MODEL.md](DATA_MODEL.md#5-ordering-rules). Apply them consistently when preparing data for components. Phases use `CreatedAt` then `Id`; tasks use done state, due date (no date last), `CreatedAt`, then `Id`. Services return ordered lists so components only group/filter for display.

## 8. UI flow and state

- **Routes:** `/` renders the dashboard; `/projects/{ProjectId:int}` renders a project page. Unknown project IDs show a not-found state with a link back to the dashboard.
- **Dashboard load:** Load projects with task counts, compute progress and effective status, compute five status counts, order cards, prepare the project list sorted by name for quick-add, and load independent tasks in task-list order. Present sections per [UX.md](UX.md): status summary, quick-add, Independent tasks panel, then cards or the no-projects empty state. The quick-add and independent-panel components call services and raise change events so `Dashboard` reloads cards, counts, progress, and the panel together; per-panel **Show completed** state lives in the panel and resets on page load.
- **Project page load:** Load the project summary (project + owned task counts/progress), its phases in creation order, and all its tasks in task-list order; group tasks into each phase's list and the unphased list; compute effective status and show the header and sections. Per-list **Show completed** state lives in `ProjectPage` and resets when the page loads. After any phase/task mutation, reload the same data through the services so header progress, lists, ordering, and empty states refresh together.
- **Mutations:** After create/update/delete/toggle, reload the data needed by the current page so counts, ordering, and visibility stay correct. Do not rely on manually patching several pieces of derived UI state.
- **Forms:** Use Blazor `EditForm` + data annotations for field-level UX (required fields, date order, etc.). Disable the submit button while saving to prevent duplicates. Show service errors inside the form and keep entered values.
- **Quick-add:** `QuickAddForm` focuses the title input on first render and after each successful add, submits on Enter via a normal form submit, loads only the selected project's phases through `PhaseService`, clears the phase on every project change, calls `TaskService.CreateAsync` with title defaults for the remaining fields, then resets all inputs and raises `OnCreated` so `Dashboard` reloads. Full behavior is in [UX.md](UX.md#33-quick-add-task-form).
- **Confirmation:** Deleting a task, phase, or project requires an explicit confirmation step that shows the exact cascade counts from the service. Cancel makes no change.
- **Theme:** `App.razor` renders `<html lang="en" data-bs-theme="light">` and loads fingerprinted `theme.js` with a blocking `<script>` in `<head>` before the stylesheets. `theme.js` reads `dev-project-tracker-theme` from `localStorage` (accepting only `light` or `dark`), falls back to `matchMedia('(prefers-color-scheme: dark)')`, and sets `data-bs-theme` immediately, so first paint uses the preferred theme. A delegated document click listener handles `[data-theme-toggle]` buttons, stores the new explicit theme, and applies it; a `matchMedia` change listener applies live OS changes only when no stored choice exists. `ThemeToggle` is static Blazor markup whose visible label/icon are switched by CSS based on `data-bs-theme`, so its accessible name automatically announces the action and no server round-trip or JS interop is needed. Custom CSS defines light/dark `--tracker-*` tokens, maps them into Bootstrap variables (`--bs-body-bg`, `--bs-secondary-color`, `--bs-link-color`, `--bs-primary`, form validation colors, etc.), and styles shared component classes (layout/header, cards, status tiles/badges, progress, forms, alerts, empty states) so both themes stay consistent without light-only classes. The preference is browser-local only; no database, service, or server state is involved.
- **Loading/failure:** Pages handle an initial loading state without crashing. Expected validation failures are displayed to the user. Unexpected errors are not swallowed.

## 9. Error handling conventions

- Missing project on the project page → not-found view, not an exception page.
- Invalid user input → validation message shown in the initiating form. Nothing is saved.
- Expected service validation failures use a dedicated exception type (for example `ServiceValidationException`) carrying user-safe messages; components catch it and show the message(s) without losing form state.
- No silent catch-all blocks. Unexpected exceptions should surface through the standard Blazor error UI and logs during development.
- Updating or deleting a record that no longer exists produces a clear not-found outcome. The UI reloads affected data and shows a brief message. The single-user model means this is an edge case, not a concurrency feature.

## 10. Dependencies

Keep dependencies limited to the platform and standard packages:

- Blazor Web App template packages (ASP.NET Core shared framework; Bootstrap assets included by the template).
- `Microsoft.EntityFrameworkCore.Sqlite` (version aligned with .NET 10).
- `Microsoft.EntityFrameworkCore.Design` for migrations tooling.
- `dotnet-ef` pinned as a local .NET tool in `.config/dotnet-tools.json` (committed) so `dotnet tool restore` makes migration commands reproducible; it is a development tool only, not needed at runtime.
- Test project: `Microsoft.NET.Test.Sdk`, `xunit`, `xunit.runner.visualstudio`, and `Microsoft.EntityFrameworkCore.Sqlite` for SQLite-backed tests.

No third-party UI kit, state library, mapping library, logging service, or HTTP client is needed for v1. Any new dependency requires user approval per [AGENTS.md](../AGENTS.md).

## 11. Testing strategy

| Test level | Scope | Approach |
|---|---|---|
| Domain unit tests | Effective status truth table and date boundary; progress inclusion/exclusion and zero-task case | Pure functions with explicit dates and small object sets; no database, no clock dependency |
| Service integration tests | Project/phase/task CRUD rules, date validation, required fields, task placement invariants, progress totals, cascade deletes and confirmation counts | xUnit + EF Core SQLite provider using an open in-memory SQLite connection shared for the test; migrations or `EnsureCreated` on that connection |
| Static checks | Build and nullable warnings | `dotnet build` with nullable enabled |
| Manual UI walkthrough | Dashboard, project page, quick-add, independent tasks panel, completed toggle, confirmations, empty/not-found states, keyboard focus, reduced motion; light/dark default, toggle, persistence, contrast, and responsive overflow checks | Run the app in a browser against seeded and fresh local databases; checklist is in [ROADMAP.md](ROADMAP.md) |

We do not use the EF Core InMemory provider because it does not enforce relational constraints or cascades. Blazor component test infrastructure is not part of v1; UI behavior is verified through the walkthrough and by keeping logic out of components.

## 12. Running, configuration, and operations

- `Program.cs` registers:
  - `IDbContextFactory<AppDbContext>` with the SQLite connection string for `App_Data/devtracker.db`;
  - application services (`ProjectService`, `PhaseService`, `TaskService`);
  - `TimeProvider.System`;
  - Blazor Web App services and interactive server rendering.
- Startup ensures the database directory exists and applies pending migrations.
- The app is intended to be started with `dotnet run --project src/DevProjectTracker` from the repository root during development. The printed localhost URL is opened in the Windows browser.
- No Docker, reverse proxy, hosted database, or production deployment configuration is required for v1.
- Do not expose the app beyond localhost while unauthenticated.

## 13. Deliberate non-architecture

To keep v1 teachable and finishable, the following are intentionally absent:

- separate Web API project or DTO/controller layers beyond small internal read models;
- generic repository/unit-of-work wrappers around EF Core;
- CQRS, MediatR, AutoMapper, or event buses;
- client-side state stores or offline sync;
- multi-user identity, audit trails, soft deletes, or concurrency control;
- background workers, scheduled jobs, or live midnight status updates.
