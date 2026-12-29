# Roadmap and Release Plan

This is the working checklist for v1. Update checkboxes and the status table as work completes. Scope is defined in [PROJECT.md](../PROJECT.md); required behavior is in [UX.md](UX.md) and [DATA_MODEL.md](DATA_MODEL.md).

## Current status

| Item | Status |
|---|---|
| Documentation | **Complete** — 29 Dec 2026 |
| Current milestone | **M0 — Setup** (not started) |
| Working end-to-end slice | Due **Sunday 10 Jan 2027** |
| v1 release | Target **Friday 15 Jan 2027** |
| Contingency | Weekend 16–17 Jan 2027 |
| Effort budget | 2–3 h/day; ~34–51 h available; ~33–49 h estimated |

## Timeline

| Milestone | Dates | Estimate | Primary outcome |
|---|---|---:|---|
| Documentation | 29 Dec 2026 | Done | Docs, README, license, `.gitignore` |
| M0 Setup | 30 Dec 2026 | 2–3 h | Scaffolded solution, packages, git baseline |
| M1 Project foundation | 31 Dec 2026 – 2 Jan 2027 | 5–7 h | Entities, database, project service and CRUD UI, initial tests |
| M2 Dashboard | 3–4 Jan 2027 | 4–6 h | Status counts, project cards, effective status, ordering, navigation |
| M3 Phases and project tasks | 5–8 Jan 2027 | 8–12 h | Phase/task CRUD, unphased tasks, cascades, progress |
| M4 Quick-add and independent tasks | 9–10 Jan 2027 | 4–6 h | Quick-add, Independent tasks panel; **working end-to-end slice** |
| M5 Hardening | 11–13 Jan 2027 | 6–9 h | Edge cases, tests, accessibility and UI polish |
| M6 Docs and release | 14–15 Jan 2027 | 4–6 h | Screenshots, README final, fresh-clone check, `v1.0.0` |

## Documentation (complete — 29 Dec 2026)

- [x] Write README, PROJECT, AGENTS, architecture, data model, UX spec, roadmap, and decision log
- [x] Add MIT license and `.gitignore` covering build output, local database, and IDE state
- [x] Lock v1 scope, rules, acceptance criteria, milestones, and estimates

## M0 — Setup (30 Dec 2026 · 2–3 h)

- [ ] Confirm .NET 10 SDK in WSL (10.0.116 was observed on 29 Dec 2026) and that `dotnet` works from the repo root
- [ ] Create solution `DevProjectTracker.sln`, Blazor Web App `src/DevProjectTracker` with Interactive Server rendering, and xUnit project `tests/DevProjectTracker.Tests`; add both to the solution
- [ ] Add EF Core SQLite packages (`Microsoft.EntityFrameworkCore.Sqlite`, `Microsoft.EntityFrameworkCore.Design`), pin `dotnet-ef` 10.x in a committed local tool manifest (`.config/dotnet-tools.json`), and verify the baseline `dotnet build`, `dotnet test`, and `dotnet run`
- [ ] Initialize git, create/attach the public GitHub repository, confirm `.gitignore` excludes `bin/`, `obj/`, `App_Data/`, and database files, and commit docs plus scaffold
- [ ] Update README status, AGENTS commands/layout, and tick this milestone

**Exit criteria:** A fresh clone builds, tests, and runs the template app in WSL; no build output or local database is tracked.

## M1 — Project foundation (31 Dec 2026 – 2 Jan 2027 · 5–7 h)

- [ ] Implement `Project`, `Phase`, `TaskItem`, `ProjectStatus`, `TaskPriority`, and `AppDbContext` with the relationships, indexes, and explicit delete cascades from [DATA_MODEL.md](DATA_MODEL.md)
- [ ] Generate and commit the initial EF Core migration; ensure `App_Data/` is created and migrations are applied at startup
- [ ] Implement `ProjectService` with create, read/list, update, and delete; enforce project name, status, and date validation; return cascade counts for delete confirmation
- [ ] Build project forms (create/edit) and basic project delete flow; prove data persists in SQLite across restart
- [ ] Add SQLite-backed service tests for project validation, save/read, date rules, and delete confirmation counts
- [ ] Update docs and tick this milestone

**Exit criteria:** Projects can be created, edited, and deleted with validation; data survives an app restart; project service tests pass.

## M2 — Dashboard and effective status (3–4 Jan 2027 · 4–6 h)

- [ ] Implement `ProjectStatusCalculator` as a pure function of manual status, proposed end date, and explicit `today`; add truth-table and boundary tests (end date today vs. next day, Paused and Done precedence, no end date)
- [ ] Register `TimeProvider` and add a single helper for today's local date; ensure no scattered `DateTime.Today` calls
- [ ] Implement `ProjectProgress` calculation helper with unit tests for zero tasks and percentage bounds
- [ ] Build the dashboard with the five status count tiles, project cards (all required content), specified card ordering, no-projects empty state, and card navigation
- [ ] Build/complete the project page header with status badge, Behind explanation note, dates, progress display, edit/delete actions, and not-found state
- [ ] Update docs and tick this milestone

**Exit criteria:** Dashboard reflects stored projects and computed statuses correctly in the browser; calculator tests pass.

## M3 — Phases and project tasks (5–8 Jan 2027 · 8–12 h)

- [ ] Implement `PhaseService` with create, edit, delete, and creation-ordered listing; enforce phase rules and return task counts for delete confirmation; add tests
- [ ] Implement `TaskService` with full task create/edit/delete/toggle, optional project/phase placement rules, project-change phase reset, completed toggling, and ordering data; add tests for invariants and cascades
- [ ] Extend progress queries/tests to include phased and unphased project tasks and exclude independent tasks
- [ ] Build project page Phases section and Unphased tasks section with phase/task forms, context preselection, per-list **Show completed** toggles, task rows, and empty states
- [ ] Wire full delete confirmations with accurate counts for tasks, phases, and projects
- [ ] Refresh dashboard progress and project page data correctly after task mutations
- [ ] Update docs and tick this milestone

**Exit criteria:** Phases and project tasks work end-to-end from the project page; delete cascades and validation are covered by tests.

## M4 — Quick-add, independent tasks, working slice (9–10 Jan 2027 · 4–6 h)

- [ ] Build the dashboard quick-add form with title-only submit, optional project, dependent phase select, Enter submission, reset, focus return, validation, and error handling
- [ ] Build the Independent tasks panel with rows, immediate done toggle, **Show completed**, empty states, edit, and delete
- [ ] Ensure the shared task form works from the independent panel and project pages, including moving tasks between independent, unphased, and phased placement
- [ ] Add service/UI integration checks for quick-add placement and independent-task progress exclusion
- [ ] Run the working-slice browser walkthrough and record any gaps
- [ ] Update docs and tick this milestone

**Working slice gate (Sunday 10 Jan 2027):** the app runs locally and a user can create projects, see them on the dashboard, manage phases and project tasks, quick-add a task, manage independent tasks, and reload with data persisted. All tests pass. Remaining work is limited to hardening and release tasks in M5–M6.

## M5 — Hardening (11–13 Jan 2027 · 6–9 h)

- [ ] Walk through every requirement in [UX.md](UX.md), every rule in [DATA_MODEL.md](DATA_MODEL.md), and every acceptance criterion (AC-01 to AC-11) in [PROJECT.md](../PROJECT.md); fix gaps
- [ ] Verify edge cases: Behind boundary and Paused/Done precedence; moving end date past/today/future; clearing dates; project change clearing phase; invalid phase/project combinations rejected by service; deleting phase/project with mixed task placements; independent tasks surviving project deletion; completed toggles; whitespace names/titles; blank quick-add; missing project route
- [ ] UI pass: loading/disabled states, error messages preserving input, empty states, keyboard focus, labels, text-based status/priority, quick-add focus behavior, desktop layout sanity
- [ ] Expand tests until all required rule coverage and cascade confirmations are proven; remove timing flakiness
- [ ] Confirm no out-of-scope features or dependencies slipped in; bring all docs in sync
- [ ] Update docs and tick this milestone

**Exit criteria:** All acceptance criteria pass except those explicitly tied to release/documentation deliverables in M6; the browser walkthrough is clean.

## M6 — Documentation and release (14–15 Jan 2027 · 4–6 h)

- [ ] Finalize README: current status, feature list, actual prerequisites/setup/run/test commands, screenshots of dashboard and project page, tech stack, project structure, docs links, license
- [ ] Fresh-clone verification: clone into a new temporary directory, follow README only, build, test, run, and create sample data; fix any missing step
- [ ] Confirm `.gitignore` keeps `bin/`, `obj/`, `App_Data/`, and database files out; review `git status` and committed files
- [ ] Run `dotnet test` from a clean state and perform a final browser smoke test
- [ ] Tag `v1.0.0`, push commits and tag, confirm repository is public, license is present, and documentation links work
- [ ] Update this roadmap with actual completion dates and mark v1 complete

**Exit criteria:** Every acceptance criterion and release checklist item is satisfied.

## Release checklist

- [ ] AC-01 through AC-11 verified and checked
- [ ] `dotnet build` succeeds with no errors; `dotnet test` passes
- [ ] Manual browser walkthrough complete against a freshly created database
- [ ] README accurate, with screenshots, run/test commands, and docs index
- [ ] Fresh clone verified using only the README
- [ ] MIT `LICENSE` present; repo is public; `v1.0.0` tag pushed
- [ ] No secrets, database files, `App_Data/`, `bin/`, or `obj/` tracked
- [ ] Roadmap/status updated; decision log current

## Schedule notes and contingency

- The plan is sized for 2–3 hours per day. If a day slips, the first response is to reduce polish or optional work, not scope.
- Optional stretch items (CI, seed data) are not started until every v1 acceptance criterion passes.
- If the 15 January target is missed, the weekend of 16–17 January is the planned recovery window. Any larger scope or date change needs explicit user approval.

## Post-v1 backlog

Not part of v1. Items require explicit approval and a new plan before implementation.

- Search, status filters, sort menus, grouping options
- Drag-and-drop reordering for phases/tasks and manual task ordering
- Charts, analytics, activity history, undo, archive/soft delete
- Recurring tasks, subtasks, tags, attachments, comments
- Reminders, notifications, task-overdue highlighting, calendar view
- Import/export, backup/restore
- Authentication, multi-user support, cloud sync, hosted deployment
- Git/GitHub integration
- Mobile/PWA support, themes/dark mode, localization
- GitHub Actions CI, demo seed data, component tests (bUnit)
