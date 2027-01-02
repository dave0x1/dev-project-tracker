# AGENTS.md

Instructions for coding agents and contributors working in this repository. Read this file before changing anything.

## Read first

Use the documentation in this order:

1. [PROJECT.md](PROJECT.md) — product scope, requirements, and acceptance criteria. The v1 scope is frozen; approved post-v1 features are recorded in Section 11.
2. [docs/UX.md](docs/UX.md) — required screen behavior and interaction details.
3. [docs/DATA_MODEL.md](docs/DATA_MODEL.md) — entities, validation, deletion, status, and ordering rules.
4. [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) — technical design and solution layout.
5. [docs/ROADMAP.md](docs/ROADMAP.md) — current milestone and task checklist.

If two documents conflict, stop and surface the conflict instead of choosing silently. Update the affected docs together with any approved behavior change.

## Current state

- **Documentation and Milestones 0–6 are complete; v1.0.0 was released on 29 December 2026** (tag `v1.0.0`, public repository, MIT license). The v1 scope is frozen and feature-complete; future work requires explicit approval and belongs in the post-v1 backlog in [docs/ROADMAP.md](docs/ROADMAP.md). Approved post-v1 updates on `main` are **dark mode** (29 December 2026, see below and [PROJECT.md](PROJECT.md#111-dark-mode-approved-and-implemented-29-december-2026)), the visible **Hub** branding (2 January 2027, [PROJECT.md](PROJECT.md#112-hub-branding-approved-and-implemented-2-january-2027)), and the **visual refresh** (2 January 2027, [PROJECT.md](PROJECT.md#113-visual-refresh-approved-and-implemented-2-january-2027)); the `v1.0.0` tag/release remains unchanged until a new release is requested.
- The solution `DevProjectTracker.sln` contains `src/DevProjectTracker` (Blazor Web App, Interactive Server, global interactivity) and `tests/DevProjectTracker.Tests` (xUnit, project reference to the web app).
- M1 implemented the domain entities, `AppDbContext`, the committed `InitialCreate` migration, `ProjectService`, and project create/edit/delete pages. `Program.cs` creates `App_Data/` and applies pending migrations at startup; the SQLite file is at `src/DevProjectTracker/App_Data/devtracker.db`.
- M2 added pure domain helpers `ProjectStatusCalculator`, `ProjectProgress`, and `ProjectDashboard`, the `ProjectSummary` read model with `ProjectService.ListSummariesAsync`/`GetSummaryAsync`, dashboard effective-status tiles and ordered project cards, shared `ProjectStatusBadge`/`ProjectProgressDisplay` components, and the project page header with the Behind explanation note. The edit form also notes when a project currently displays as Behind.
- M3 added `PhaseService` and `TaskService` with input/delete-summary models, `TaskPriorityLabels`, and inline project-page components: `Components/Phases/PhaseForm`, `Components/Tasks/TaskForm`/`TaskRow`, and the Phases and Unphased tasks sections in `ProjectPage.razor`. The project page supports phase and task create/edit/delete, immediate done toggling, per-list **Show completed** toggles, move-between-placement editing, and accurate task/phase/project delete confirmations that refresh progress.
- M4 completed the dashboard: `Dashboard.razor` composes the five status count tiles, `Components/Tasks/QuickAddForm.razor` (title-focused on load and after add, Enter submit, optional project and dependent phase select, reset, validation/service errors preserving inputs), `Components/Tasks/IndependentTasksPanel.razor` (shared rows, immediate done toggle, per-panel **Show completed** off on load, shared task form editing, confirmed deletes, empty states), and ordered project cards or the no-projects empty state. `TaskService.ListIndependentAsync` returns independent tasks in the shared task-list order. The shared task form moves tasks between independent, unphased, and phased placement from either the dashboard panel or project page.
- M5 audited every requirement in [UX.md](docs/UX.md), [DATA_MODEL.md](docs/DATA_MODEL.md), and AC-01–AC-11 and fixed three gaps: project/phase/task updates now check record existence before input validation (stale edits consistently report not found), `ProjectService.ListAsync` sorts case-insensitively by name then Id to match quick-add and task-form lists, and a successful project-page task toggle clears earlier section warnings. All v1 screens, flows, edge cases, and accessibility/layout checks are implemented.
- M6 finalized [README.md](README.md) with release status, feature list, verified commands, dashboard and project screenshots in `docs/screenshots/`, tech stack, structure, docs links, and license; verified a fresh clone of the public repository following only the README (restore, build, 144 tests, tool restore, run, sample data, restart persistence, clean `git status`); tagged and pushed `v1.0.0`; and marked the roadmap release checklist complete.
- Post-v1 dark mode (29 December 2026, on `main`, untagged): `App.razor` sets `<html data-bs-theme="light">` and loads `wwwroot/theme.js` as a blocking `<head>` script before stylesheets. `theme.js` applies a stored `light|dark` choice from `localStorage` key `dev-project-tracker-theme` or the OS `prefers-color-scheme` fallback before first paint, follows live OS changes while no explicit choice is stored, and handles `[data-theme-toggle]` clicks by storing/applying the toggled theme. `Components/Layout/ThemeToggle.razor` is static markup inside `NavMenu`; CSS swaps its icon and **Dark mode**/**Light mode** label from `data-bs-theme`, giving an accessible action label and avoiding JS interop. Custom CSS uses theme-aware `--tracker-*` tokens (refined by the later visual refresh) mapped into Bootstrap variables, and the reconnect modal and Blazor error UI use those tokens/Bootstrap variables. Services, schema, data rules, and v1 behavior are unchanged; no new dependencies.
- Post-v1 Hub branding (2 January 2027, on `main`, untagged): the visible product name is **Hub** in the navbar brand, dashboard heading, `<PageTitle>` values, README, docs, and screenshots. Compatibility names are intentionally unchanged: GitHub repository `dev-project-tracker` and its URLs, solution/project/folder/namespace identifiers (`DevProjectTracker.sln`, `DevProjectTracker`, `DevProjectTracker.Tests`), SQLite path `App_Data/devtracker.db`, `localStorage` key `dev-project-tracker-theme`, and `--tracker-*` CSS variables. No behavior, schema, dependency, or release changes; see D-010.
- Post-v1 visual refresh (2 January 2027, on `main`, untagged): `wwwroot/app.css` defines light/dark `--tracker-*` design tokens mapped into Bootstrap variables for the approved **A — Clean & refined** look: system-first font stack, sticky translucent header with decorative brand mark and active nav pill, compact theme toggle, status tiles, soft badges/priority pills, quick-add emphasis, elevated project cards and progress bars, project summary facts card, inline form panels, styled empty/loading/not-found states and delete confirmations, token-aligned reconnect/error UI, and reduced-motion fallbacks. All screens, section order, labels, IDs, focus/quick-add behavior, theme mechanics, compatibility names, accessibility, and single-column structure are unchanged; no dependencies, external fonts, schema, service, business-rule, or JavaScript-framework changes. See D-011.
- `TimeProvider` and the single `GetLocalToday()` helper are used by the dashboard, project page, and project form for today's local date; task/phase services use `TimeProvider.GetUtcNow()` for timestamps. Keep clock access centralized with no scattered `DateTime.Today` calls. Effective status is recalculated when pages load or reload.
- EF Core SQLite and Design `10.0.16` are referenced; `dotnet-ef` `10.0.16` is pinned in `.config/dotnet-tools.json` and is usable from the repo root.
- Tests include pure domain tests (effective status truth table/boundary, progress zero-task and percentage bounds, dashboard ordering and counts) and SQLite-backed tests (shared open in-memory connection, migrations applied) for project/phase/task validation and CRUD, task placement invariants and project-change phase resets, quick-add placement defaults, task ordering (including independent tasks) and done toggling, progress updates through task mutations, summary/progress inclusion and exclusion, delete counts, cascade behavior, and the local-date helper. No EF InMemory provider is used.
- .NET SDK 10.0.116 is installed in WSL. M5 build, tests (144 passing, 0 warnings), and two-phase browser walkthrough were verified on 29 December 2026. The M5 walkthrough covers effective-status boundary/precedence/date moves and clears, whitespace validation and trimming, blank quick-add, stale toggle/edit/phase/project flows, mixed-placement phase/project delete confirmations updating after moves and deletes, cascade and independent-task survival, completed toggles/Show completed, missing project route, section order, labels, keyboard focus, desktop overflow, excluded controls, and restart persistence. The M4 walkthrough (quick-add dependency/Enter/reset/focus/service errors, independent panel editing/toggling/deletes/moves, shared task form, stale independent errors, restart persistence) also passed with no browser errors. M6 verified a fresh clone of the public repository using only the README (build, 144 tests, tool restore, run, sample data, restart persistence, clean `git status`) and ran final clean-state tests plus a fresh-database browser smoke. M2 and M3 walkthroughs were verified earlier the same day, and migration startup was verified for M0–M4. Post-v1 dark mode was verified on 29 December 2026 with the build (0 warnings), all 144 tests, and a fresh-database two-phase Playwright walkthrough: OS dark default, live OS changes without a stored choice, invalid/blocked-storage fallbacks, keyboard and click toggling, visible label/icon and accessible action name, explicit persistence across reload and app restart, no white/light surfaces in dark mode, light/dark dashboards and project page, validation and badge readability, form wrappers, theme-aware Blazor error UI and reconnect modal, no horizontal overflow, and no browser errors. The M4 and M5 regression walkthroughs also passed against the updated UI after allowing the single approved theme toggle in the excluded-controls check. Post-v1 Hub branding was verified on 2 January 2027 with the build (0 warnings), all 144 tests, and a fresh-database Chromium smoke check covering the navbar brand, dashboard heading, dashboard/project/not-found page titles, light/dark theme behavior, and refreshed README screenshots with no browser errors. Post-v1 visual refresh was verified on 2 January 2027 with the build (0 warnings), all 144 tests, and Playwright walkthroughs on seeded and fresh databases covering theme defaults/live OS changes/persistence/blocked storage, contrast in both themes, keyboard focus, reduced motion, responsive widths (1440/1024/768/390/320) on dashboard/project/missing-project/not-found pages with no horizontal overflow, all empty/loading/not-found states, existing CRUD/quick-add/delete flows, sticky header, and no browser errors; README screenshots were regenerated.

## Non-negotiables

- **.NET 10 LTS, C# end to end.** One Blazor web project and one xUnit test project. No separate API project, no JavaScript framework, no npm build.
- **Blazor Web App with Interactive Server rendering**, Bootstrap styling, and minimal token-based custom CSS.
- **EF Core + SQLite.** Migrations are committed; the database file is not. Use `IDbContextFactory<AppDbContext>` and short-lived contexts per operation.
- **Single local user.** No authentication, authorization, telemetry, cloud calls, or external services. Bind to localhost only.
- **SQLite lives at `App_Data/devtracker.db`** under the web project's content root. Never commit it or anything under `App_Data/`.
- **Scope is fixed.** Do not add features from the out-of-scope list or new dependencies without explicit user approval. Put new ideas in the post-v1 backlog in `docs/ROADMAP.md`. Approved post-v1 UI work comprises dark mode and the visual refresh; additional themes/settings beyond the single light/dark toggle remain out of scope. The separate Hub branding change is limited to visible branding and documentation.
- **Visible product name is Hub.** Use **Hub** for user-facing branding and documentation. Keep the legacy repository/URL, solution/project/namespace names, SQLite path, theme storage key, and CSS variable names unchanged for compatibility unless the user explicitly approves renaming them.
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

Current layout (v1 plus post-v1 dark mode, Hub branding, and visual refresh):

```text
.config/
  dotnet-tools.json              # dotnet-ef 10.0.16 local tool
docs/
  screenshots/                   # README light/dark dashboard + project page images
DevProjectTracker.sln
src/DevProjectTracker/
  DevProjectTracker.csproj       # EF Core Sqlite + Design 10.0.16
  Program.cs                     # DI, App_Data DB path, startup migrations
  appsettings.json, appsettings.Development.json
  Properties/launchSettings.json # HTTP profile: http://localhost:5025
  Components/
    App.razor, Routes.razor, _Imports.razor
    Layout/                      # MainLayout, NavMenu, ThemeToggle, ReconnectModal
    Pages/
      Dashboard.razor            # / (status tiles, ordered project cards, create form)
      ProjectPage.razor          # /projects/{ProjectId:int} (header, edit/delete, phases, unphased tasks)
      Error.razor, NotFound.razor
    Phases/
      PhaseForm.razor
      PhaseFormModel.cs
    Projects/
      ProjectCard.razor
      ProjectForm.razor
      ProjectFormModel.cs
      ProjectProgressDisplay.razor
      ProjectStatusBadge.razor
    Shared/
      DeleteConfirmation.razor
      DateDisplay.cs
    Tasks/
      QuickAddForm.razor
      IndependentTasksPanel.razor
      TaskForm.razor
      TaskFormModel.cs
      TaskRow.razor
  Domain/
    Project.cs, Phase.cs, TaskItem.cs
    ProjectStatus.cs             # ProjectStatus, EffectiveProjectStatus, TaskPriority
    ProjectStatusLabels.cs
    TaskPriorityLabels.cs
    ProjectStatusCalculator.cs   # pure effective status
    ProjectProgress.cs           # pure completed/total counts, fraction, percent
    ProjectDashboard.cs          # pure card ordering and status counts
  Data/
    AppDbContext.cs
    Migrations/                  # InitialCreate + snapshot (committed, generated)
  Services/
    ProjectService.cs
    PhaseService.cs
    TaskService.cs
    ServiceValidationException.cs
    ServiceNotFoundException.cs
    TimeProviderExtensions.cs    # GetLocalToday()
    Models/
      ProjectInput.cs
      ProjectDeleteSummary.cs
      ProjectSummary.cs
      PhaseInput.cs
      PhaseDeleteSummary.cs
      TaskInput.cs
      TaskDeleteSummary.cs
  wwwroot/                       # Bootstrap assets, app.css (design tokens/styles), theme.js, favicon
  App_Data/                      # runtime only, gitignored
tests/DevProjectTracker.Tests/
  DevProjectTracker.Tests.csproj
  Components/
    FormModelTests.cs            # form defaults, validation, and edit copies
  Domain/
    ProjectDashboardTests.cs
    ProjectProgressTests.cs
    ProjectStatusCalculatorTests.cs
  Services/
    ProjectServiceTests.cs
    PhaseServiceTests.cs
    TaskServiceTests.cs
    TimeProviderExtensionsTests.cs
    TestSupport.cs               # shared in-memory SQLite DB + fake clock
```

M5–M6 added no new product features or schema changes: M5 hardened edge cases, expanded tests and UI checks; M6 finalized README/screenshots, verified a fresh clone, and tagged `v1.0.0`. Post-v1 added only `ThemeToggle.razor`, `wwwroot/theme.js`, token-based theme styling and visual-refresh markup/classes, and related docs/screenshots. The full tree is in [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md#5-solution-layout). Keep this section updated when the structure changes.

## Commands

Verified in Milestones 0–6, including from a fresh clone following [README.md](README.md), from the repository root. Update README and this section if commands change.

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
- Everything must remain usable in both light and dark themes. Use light/dark `--tracker-*` design tokens in `wwwroot/app.css` mapped into Bootstrap variables, theme-aware component classes, and Bootstrap variables (`var(--bs-*)`); keep existing `--tracker-*` names. Do not add `bg-white`, `bg-light`, `text-dark`, hard-coded light backgrounds, or light-only `color-scheme` rules. Preserve text/control/badge/validation contrast and visible keyboard focus in both themes, respect `prefers-reduced-motion`, keep existing IDs and browser-check hooks intact, and preserve the no-flash order in `App.razor` (`theme.js` before stylesheets) and the single navbar toggle's accessible action label.
- No search, filters, charts, sorting controls, drag-and-drop, settings pages, extra themes, or other unrequested UI.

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

- [README.md](README.md): user-facing overview, status, run commands, screenshots (including dark mode).
- [PROJECT.md](PROJECT.md): scope and acceptance criteria — changes require explicit user approval.
- [docs/UX.md](docs/UX.md), [docs/DATA_MODEL.md](docs/DATA_MODEL.md), [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md): keep in sync with behavior and design.
- [docs/ROADMAP.md](docs/ROADMAP.md): check off tasks; update current status, actual completion dates, and post-v1 backlog.
- [docs/DECISIONS.md](docs/DECISIONS.md): append a new decision when an important choice is made; do not rewrite history. Mark older decisions superseded when applicable.
- This file: update commands, layout, and current state once code exists.
