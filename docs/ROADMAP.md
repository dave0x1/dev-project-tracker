# Roadmap and Release Plan

This is the working checklist for v1 and approved post-v1 work. Update checkboxes and the status table as work completes. Scope is defined in [PROJECT.md](../PROJECT.md); required behavior is in [UX.md](UX.md) and [DATA_MODEL.md](DATA_MODEL.md). The v1.0.0 release is frozen; later changes land on `main` as separate post-v1 work.

## Current status

| Item | Status |
|---|---|
| Documentation | **Complete** — 29 Dec 2026 |
| M0 Setup | **Complete** — 29 Dec 2026 (planned for 30 Dec) |
| M1 Project foundation | **Complete** — 29 Dec 2026 (planned 31 Dec 2026 – 2 Jan 2027) |
| M2 Dashboard and effective status | **Complete** — 29 Dec 2026 (planned 3–4 Jan 2027) |
| M3 Phases and project tasks | **Complete** — 29 Dec 2026 (planned 5–8 Jan 2027) |
| M4 Quick-add and independent tasks | **Complete** — 29 Dec 2026 (planned 9–10 Jan 2027; working end-to-end slice reached) |
| M5 Hardening | **Complete** — 29 Dec 2026 (planned 11–13 Jan 2027) |
| M6 Documentation and release | **Complete** — 29 Dec 2026 (planned 14–15 Jan 2027) |
| v1 release | Released **29 Dec 2026** as `v1.0.0` (target Friday 15 Jan 2027) |
| Post-v1 dark mode | **Complete** — 29 Dec 2026 on `main`; no new tag/release |
| Post-v1 Hub branding | **Complete** — 2 Jan 2027 on `main`; no new tag/release |
| Post-v1 visual refresh | **Complete** — 2 Jan 2027 on `main`; no new tag/release |
| Current milestone | **v1.0.0 released; post-v1 dark mode, Hub branding, and visual refresh complete** — 2 Jan 2027 |
| Working end-to-end slice | Reached **29 Dec 2026** (due Sunday 10 Jan 2027) |
| Contingency | Weekend 16–17 Jan 2027 |
| Effort budget | 2–3 h/day; ~34–51 h available; ~33–49 h estimated |

## Timeline

| Milestone | Dates | Estimate | Status | Primary outcome |
|---|---|---:|---|---|
| Documentation | 29 Dec 2026 | Done | **Complete** | Docs, README, license, `.gitignore` |
| M0 Setup | 29 Dec 2026 | 2–3 h | **Complete** | Scaffolded solution, packages, git baseline, public repo |
| M1 Project foundation | 29 Dec 2026 (planned 31 Dec 2026 – 2 Jan 2027) | 5–7 h | **Complete** | Entities, database, project service and CRUD UI, initial tests |
| M2 Dashboard | 29 Dec 2026 (planned 3–4 Jan 2027) | 4–6 h | **Complete** | Status counts, project cards, effective status, ordering, navigation |
| M3 Phases and project tasks | 29 Dec 2026 (planned 5–8 Jan 2027) | 8–12 h | **Complete** | Phase/task CRUD, unphased tasks, cascades, progress |
| M4 Quick-add and independent tasks | 29 Dec 2026 (planned 9–10 Jan 2027) | 4–6 h | **Complete** | Quick-add, Independent tasks panel; **working end-to-end slice** |
| M5 Hardening | 29 Dec 2026 (planned 11–13 Jan 2027) | 6–9 h | **Complete** | Edge cases, tests, accessibility and UI polish |
| M6 Docs and release | 29 Dec 2026 (planned 14–15 Jan 2027) | 4–6 h | **Complete** | Screenshots, README final, fresh-clone check, `v1.0.0` |

## Documentation (complete — 29 Dec 2026)

- [x] Write README, PROJECT, AGENTS, architecture, data model, UX spec, roadmap, and decision log
- [x] Add MIT license and `.gitignore` covering build output, local database, and IDE state
- [x] Lock v1 scope, rules, acceptance criteria, milestones, and estimates

## M0 — Setup (completed 29 Dec 2026 · planned 30 Dec · 2–3 h)

- [x] Confirm .NET 10 SDK in WSL (10.0.116) and that `dotnet` works from the repo root
- [x] Create solution `DevProjectTracker.sln`, Blazor Web App `src/DevProjectTracker` with Interactive Server rendering (global interactivity, HTTP launch profile), and xUnit project `tests/DevProjectTracker.Tests`; add both to the solution and reference the web project from tests
- [x] Add EF Core SQLite and Design `10.0.16`, pin `dotnet-ef` `10.0.16` in `.config/dotnet-tools.json`, remove the template's unneeded `coverlet.collector` package, and verify `dotnet build`, `dotnet test` (1 placeholder smoke test), and a localhost HTTP 200 run
- [x] Initialize git on `main`, commit docs and scaffold, create the public GitHub repository at <https://github.com/dave0x1/dev-project-tracker>, push `main`, and confirm `.gitignore` excludes `bin/`, `obj/`, `App_Data/`, and database files
- [x] Update README status, AGENTS commands/layout, and tick this milestone

**Result:** Baseline build, test, and localhost run verified on 29 Dec 2026; initial commits pushed to the public repository. At M0 completion the app served the stock Blazor template; M1 later replaced the template pages with project CRUD pages.

## M1 — Project foundation (completed 29 Dec 2026 · planned 31 Dec 2026 – 2 Jan 2027 · 5–7 h)

- [x] Implement `Project`, `Phase`, `TaskItem`, `ProjectStatus` (with `EffectiveProjectStatus`), `TaskPriority`, and `AppDbContext` with required/optional relationships, integer enum mapping, indexes (`Phase(ProjectId, CreatedAt)`, task foreign keys), and explicit delete cascades from [DATA_MODEL.md](DATA_MODEL.md)
- [x] Generate and commit the `InitialCreate` migration under `Data/Migrations/`; create `App_Data/` and apply pending migrations at startup through `IDbContextFactory<AppDbContext>`
- [x] Implement `ProjectService` with list, get, create, update, delete, and delete-summary counts; trim/normalize fields; reject blank names, undefined statuses, and proposed end dates before start dates; return clear not-found outcomes
- [x] Register `TimeProvider` with a single `GetLocalToday()` helper for the create form's default start date; build inline create/edit `ProjectForm`, basic `ProjectPage`, and shared `DeleteConfirmation`; replace template pages with a provisional dashboard project list
- [x] Add SQLite-backed tests for project validation, save/read, date rules, update not-found, delete counts, project cascade behavior (independent and other-project tasks untouched), and local-date helper behavior
- [x] Verify build and tests, browser walkthrough (create, validation, edit, delete cancel/confirm, missing project), and data persistence across an app restart; update docs and tick this milestone

**Result:** Project CRUD with validation is usable through the provisional dashboard list and each project page, and data persists in `App_Data/devtracker.db` across restarts. Effective status, dashboard cards/counts, phases/tasks, and quick-add remain for M2–M4.

## M2 — Dashboard and effective status (completed 29 Dec 2026 · planned 3–4 Jan 2027 · 4–6 h)

- [x] Implement `ProjectStatusCalculator` as a pure function of manual status, proposed end date, and explicit `today`; add truth-table and boundary tests (end date today vs. next day, Paused and Done precedence, no end date)
- [x] Use the `TimeProvider`-backed `GetLocalToday()` helper for effective status in the dashboard and project page; keep clock access centralized with no scattered `DateTime.Today` calls
- [x] Implement `ProjectProgress` calculation helper with unit tests for zero tasks and percentage bounds; add `ProjectSummary` read model and summary queries counting all project-owned tasks and excluding independent tasks
- [x] Add pure `ProjectDashboard` helpers for card ordering (status rank, end date with no date last, case-insensitive name, Id) and effective-status counts with tests; build the dashboard with the five status count tiles, project cards (all required content), no-projects empty state, and card navigation
- [x] Complete the project page header with effective status badge, Behind explanation note, dates, shared progress display, edit/delete actions, edit-form Behind note, and existing not-found state
- [x] Verify build, unit/service tests, and browser walkthrough (status truth table, counts, ordering, progress, edit removing/restoring Behind, persistence across restart); update docs and tick this milestone

**Result:** The dashboard shows the five effective-status counts and sorted project cards with dates, status badges, and progress; the project page header shows effective status, the Behind note when applicable, dates, and progress. The summary query and `ProjectProgress` work covers phased and unphased project tasks and excludes independent tasks. Quick-add, the Independent tasks panel, and phase/task management remain for M3–M4.

## M3 — Phases and project tasks (completed 29 Dec 2026 · planned 5–8 Jan 2027 · 8–12 h)

- [x] Implement `PhaseService` with create, edit, delete, and creation-ordered listing; enforce phase rules and return task counts for delete confirmation; add tests
- [x] Implement `TaskService` with full task create/edit/delete/toggle, optional project/phase placement rules, project-change phase reset, completed toggling, and ordering data; add tests for invariants and cascades
- [x] Extend progress tests to cover tasks created, moved, and toggled through `TaskService` (keeping phased/unphased inclusion and independent-task exclusion covered; the summary query and M2 tests already cover the read side)
- [x] Build project page Phases section and Unphased tasks section with phase/task forms, context preselection, per-list **Show completed** toggles, task rows, and empty states
- [x] Wire full delete confirmations with accurate counts for tasks, phases, and projects
- [x] Refresh dashboard progress and project page data correctly after task mutations
- [x] Update docs and tick this milestone

**Result:** `PhaseService` and `TaskService` are implemented with SQLite-backed tests (111 tests passing). The project page now has inline phase and task forms, per-list completed toggles, task rows with immediate done toggling, empty states, and delete confirmations for tasks, phases, and projects with database-derived counts. Moving tasks between phases, projects, unphased, and independent placement updates lists and project progress; the dashboard reflects updated progress and phase/task deletes cascade correctly. Quick-add and the Independent tasks panel remain for M4.

**Exit criteria:** Phases and project tasks work end-to-end from the project page; delete cascades and validation are covered by tests.

## M4 — Quick-add, independent tasks, working slice (completed 29 Dec 2026 · planned 9–10 Jan 2027 · 4–6 h)

- [x] Build the dashboard quick-add form with title-only submit, optional project, dependent phase select, Enter submission, reset, focus return, validation, and error handling
- [x] Build the Independent tasks panel with rows, immediate done toggle, **Show completed**, empty states, edit, and delete
- [x] Ensure the shared task form works from the independent panel and project pages, including moving tasks between independent, unphased, and phased placement
- [x] Add service/UI integration checks for quick-add placement and independent-task progress exclusion
- [x] Run the working-slice browser walkthrough and record any gaps
- [x] Update docs and tick this milestone

**Result:** The dashboard now has the quick-add form (title-focused on load and after each add, Enter submits, optional project with a dependent phase select, full reset after success, validation and service errors preserve inputs) and the Independent tasks panel (shared task rows with immediate done toggling, per-panel **Show completed** off on load, shared task form for editing, confirmed deletes, and empty states). `TaskService.ListIndependentAsync` returns independent tasks in the shared task-list order; service tests cover quick-add placement defaults, independent ordering, progress exclusion, and moving independent tasks into projects (115 tests passing). The two-phase browser walkthrough passed with no console or page errors and no gaps recorded: projects, phases, project tasks, quick-add, independent tasks, placement moves, deletions, and restart persistence all work end to end.

**Working slice gate (Sunday 10 Jan 2027):** the app runs locally and a user can create projects, see them on the dashboard, manage phases and project tasks, quick-add a task, manage independent tasks, and reload with data persisted. All tests pass. Remaining work is limited to hardening and release tasks in M5–M6. **Reached 29 December 2026.**

## M5 — Hardening (completed 29 Dec 2026 · planned 11–13 Jan 2027 · 6–9 h)

- [x] Walk through every requirement in [UX.md](UX.md), every rule in [DATA_MODEL.md](DATA_MODEL.md), and every acceptance criterion (AC-01 to AC-11) in [PROJECT.md](../PROJECT.md); fix gaps
- [x] Verify edge cases: Behind boundary and Paused/Done precedence; moving end date past/today/future; clearing dates; project change clearing phase; invalid phase/project combinations rejected by service; deleting phase/project with mixed task placements; independent tasks surviving project deletion; completed toggles; whitespace names/titles; blank quick-add; missing project route
- [x] UI pass: loading/disabled states, error messages preserving input, empty states, keyboard focus, labels, text-based status/priority, quick-add focus behavior, desktop layout sanity
- [x] Expand tests until all required rule coverage and cascade confirmations are proven; remove timing flakiness
- [x] Confirm no out-of-scope features or dependencies slipped in; bring all docs in sync
- [x] Update docs and tick this milestone

**Result:** The static audit against UX.md, DATA_MODEL.md, and AC-01–AC-11 found and fixed three service/UI gaps: updates now check record existence before input validation so stale edits consistently report not found, `ProjectService.ListAsync` orders projects case-insensitively by name then Id to match the quick-add and task-form lists, and a successful project-page task toggle clears any earlier stale-data warning. Tests grew to 144 passing with coverage for stale/invalid updates, delete-summary counts after moves and deletes, whitespace-only form fields, form-model placement/defaults, date/status transitions, empty-phase deletes, and case-insensitive project ordering. A fresh-database two-phase M5 browser walkthrough (status boundary/precedence/date moves, whitespace validation, stale flows, mixed-placement delete confirmations and cascades, missing route, completed toggles, keyboard focus/labels/layout, excluded controls, restart persistence) and the M4 walkthrough both passed with no browser errors. No out-of-scope features or dependencies were found.

**Exit criteria:** All acceptance criteria pass except those explicitly tied to release/documentation deliverables in M6; the browser walkthrough is clean. **Met 29 December 2026.**

## M6 — Documentation and release (completed 29 Dec 2026 · planned 14–15 Jan 2027 · 4–6 h)

- [x] Finalize README: current status, feature list, actual prerequisites/setup/run/test commands, screenshots of dashboard and project page, tech stack, project structure, docs links, license
- [x] Fresh-clone verification: clone into a new temporary directory, follow README only, build, test, run, and create sample data; fix any missing step
- [x] Confirm `.gitignore` keeps `bin/`, `obj/`, `App_Data/`, and database files out; review `git status` and committed files
- [x] Run `dotnet test` from a clean state and perform a final browser smoke test
- [x] Tag `v1.0.0`, push commits and tag, confirm repository is public, license is present, and documentation links work
- [x] Update this roadmap with actual completion dates and mark v1 complete

**Result:** README covers the released feature set, prerequisites, verified commands, dashboard and project-page screenshots, tech stack, structure, docs index, and MIT license. The screenshots in `docs/screenshots/` were captured from the running app with representative sample data. A fresh clone of the public repository into a temporary directory followed the README only: `dotnet restore`, `dotnet build`, `dotnet test` (144 passing), `dotnet tool restore`, and `dotnet run --project src/DevProjectTracker` all succeeded; sample projects, phases, tasks, quick-add, and an independent task were created through the browser, survived an app restart, and left `git status` clean with `bin/`, `obj/`, and `App_Data/` ignored. Clean-state build/test and the final fresh-database browser walkthrough passed with no browser errors. `v1.0.0` was tagged and pushed to the public repository with the MIT license, and all documentation links were checked.

**Exit criteria:** Every acceptance criterion and release checklist item is satisfied. **Met 29 December 2026.**

## Release checklist

- [x] AC-01 through AC-11 verified and checked
- [x] `dotnet build` succeeds with no errors; `dotnet test` passes
- [x] Manual browser walkthrough complete against a freshly created database
- [x] README accurate, with screenshots, run/test commands, and docs index
- [x] Fresh clone verified using only the README
- [x] MIT `LICENSE` present; repo is public; `v1.0.0` tag pushed
- [x] No secrets, database files, `App_Data/`, `bin/`, or `obj/` tracked
- [x] Roadmap/status updated; decision log current

**Release:** `v1.0.0` — 29 December 2026. Public repository: <https://github.com/dave0x1/dev-project-tracker>.

## Post-v1 features

Approved post-v1 work lands on `main` after the frozen `v1.0.0` tag unless a new release is requested. Each approved feature gets explicit scope in [PROJECT.md](../PROJECT.md), UX/architecture notes where relevant, and a decision entry.

### Dark mode (approved and completed 29 Dec 2026)

- [x] Add Bootstrap 5.3 color modes with `data-bs-theme="light|dark"` and a single navbar toggle using accessible action labels (**Dark mode** / **Light mode**) and decorative icons
- [x] Add an early `<head>` theme script (`wwwroot/theme.js`) that applies the stored or OS-preferred theme before stylesheets/first paint, saves explicit choices in `localStorage`, and follows live OS changes only when no explicit choice is stored
- [x] Make all existing surfaces theme-aware: navbar/header, cards, form wrappers, badges, validation, focus rings, links, native controls, reconnect modal, and Blazor error UI; remove light-only colors
- [x] Verify build and existing tests; run a fresh-database two-phase browser walkthrough covering OS default/live changes, keyboard and click toggling, focus and accessible name, no light-only surfaces in dark mode, readable forms/validation/badges, dashboard and project page, no overflow, persistence across reload and app restart, and no browser errors
- [x] Update README (feature, dark-mode screenshot, structure), PROJECT, UX, ARCHITECTURE, AGENTS, this roadmap, and decision D-009

**Result:** Light/dark mode is implemented across the dashboard and project pages with no schema, service, or v1 behavior changes and no new dependencies. The theme toggle lives in the navbar; first use follows the OS preference, and explicit choices persist in browser `localStorage` across reloads and app restarts. Bootstrap color modes plus theme-aware custom CSS and component classes cover forms, cards, badges, validation, focus, reconnect, and error UI. `dotnet build` succeeded with 0 warnings, all 144 existing tests passed, and the two-phase fresh-database Playwright theme walkthrough passed with no browser errors, including the Blazor error UI, reconnect modal, blocked-storage fallback, no overflow, and persistence across an app restart. The M4 and M5 regression walkthroughs also passed against the updated UI with no browser errors. README and docs/screenshots were refreshed for the new toggle and dark-mode dashboard. No new tag or GitHub release was created; `v1.0.0` remains the released baseline.

### Hub branding (approved and completed 2 Jan 2027)

- [x] Rename visible product branding from Dev Project Tracker to Hub in the navbar, dashboard heading, page titles, README, project documentation, and screenshots
- [x] Keep the repository name/URL, solution/project/namespace identifiers, SQLite path, theme `localStorage` key, and `--tracker-*` CSS variables unchanged for compatibility; record the scope in decision D-010
- [x] Verify build, all 144 tests, and a browser smoke check for the Hub brand, page titles, both themes, and no browser errors; refresh all README screenshots

**Result:** The visible product is now **Hub** across the navbar brand, dashboard heading, page titles, README, and docs. Internal compatibility names (`DevProjectTracker` solution/projects/namespaces, `dev-project-tracker` repository/theme key, `devtracker.db`, `--tracker-*` CSS variables) are unchanged, and no behavior, schema, dependencies, or release artifacts changed. `dotnet build` succeeded with 0 warnings, all 144 tests passed, and the fresh-database browser smoke check passed with no browser errors. README light/dark dashboard and project-page screenshots were regenerated with the Hub branding. No new tag or GitHub release was created; `v1.0.0` remains the released baseline.

### Visual refresh (approved and completed 2 Jan 2027)

- [x] Approve and implement the **A — Clean & refined** direction with token-based light/dark styling in `wwwroot/app.css`: system-first typography, sticky translucent header and nav pill, status tiles, soft status badges and priority pills, quick-add emphasis, elevated project cards and progress bars, project summary card, inline form panels, validation/alerts, empty/loading/not-found states, delete confirmations, and token-aligned reconnect modal and Blazor error UI
- [x] Preserve every screen, section order, labels/button text, IDs, focus/quick-add behavior, dark-mode mechanics (`theme.js`, `data-bs-theme`, `dev-project-tracker-theme`), `--tracker-*` names, compatibility identifiers, accessibility, and single-column structure; add no dependencies, external fonts, schema, service, behavior, or JavaScript-framework changes
- [x] Verify build (0 warnings), all 144 tests, and seeded plus fresh-database browser walkthroughs covering themes (OS default, live changes, persistence, blocked storage), contrast, keyboard focus, reduced motion, responsive widths without overflow, empty/loading/not-found states, existing CRUD/quick-add/delete flows, and no browser errors
- [x] Refresh README screenshots and update README, PROJECT, UX, ARCHITECTURE, AGENTS, this roadmap, and decision D-011

**Result:** Hub uses the approved clean, refined visual system built on light/dark `--tracker-*` design tokens mapped into Bootstrap variables, with a system-first font stack and no external fonts or new dependencies. All screens, labels, focus/quick-add behavior, theme mechanics, accessibility, and compatibility names are unchanged; services, schema, and business rules were not modified. `dotnet build` succeeded with 0 warnings and all 144 tests passed. A seeded-data Playwright walkthrough verified theme defaults/live OS changes/persistence/blocked storage, keyboard focus and toggle, quick-add validation/add/reset/focus, independent task edit/delete cancel/confirm, project page section and phase ordering, task toggle and **Show completed** progress updates, add/edit/delete forms and confirmations, sticky header, contrast in both themes, 4 pages × 2 themes × 5 viewport widths with no horizontal overflow, narrow form checks, and reduced-motion behavior. A fresh-database walkthrough verified all empty states, quick-add independence, project/phase/task creation, progress toggles, cascade deletes, and return to empty state in both themes. No browser console/page errors occurred. README screenshots were regenerated and documentation updated. No new tag or release was created; `v1.0.0` remains unchanged.

## Schedule notes and contingency

- The plan is sized for 2–3 hours per day. If a day slips, the first response is to reduce polish or optional work, not scope.
- Optional stretch items (CI, seed data) are not started until every v1 acceptance criterion passes.
- If the 15 January target is missed, the weekend of 16–17 January is the planned recovery window. Any larger scope or date change needs explicit user approval.

## Post-v1 backlog

Not part of v1. Items require explicit approval and a new plan before implementation. Dark mode was approved and completed (see [Post-v1 features](#post-v1-features)); remaining ideas:

- Search, status filters, sort menus, grouping options
- Drag-and-drop reordering for phases/tasks and manual task ordering
- Charts, analytics, activity history, undo, archive/soft delete
- Recurring tasks, subtasks, tags, attachments, comments
- Reminders, notifications, task-overdue highlighting, calendar view
- Import/export, backup/restore
- Authentication, multi-user support, cloud sync, hosted deployment
- Git/GitHub integration
- Mobile/PWA support, localization, additional themes beyond light/dark
- GitHub Actions CI, demo seed data, component tests (bUnit)
