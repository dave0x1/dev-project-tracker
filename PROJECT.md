# PROJECT.md — Hub

> **Status:** v1 scope frozen and released. Documentation and Milestones 0–6 are complete; **v1.0.0 was released on 29 December 2026** (tag `v1.0.0`, public repository, MIT license). All v1 acceptance criteria and release checklist items are satisfied. Post-v1 updates on `main` (untagged, not part of `v1.0.0`) are **dark mode** (Section 11.1), implemented 29 December 2026, the visible **Hub** branding (Section 11.2), implemented 2 January 2027, and the **visual refresh** (Section 11.3), implemented 2 January 2027; see [docs/ROADMAP.md](docs/ROADMAP.md).
>
> This document is the source of truth for **what** v1 includes and records approved post-v1 features separately. Detailed behavior lives in [docs/UX.md](docs/UX.md) and [docs/DATA_MODEL.md](docs/DATA_MODEL.md). Technical design lives in [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

## 1. Product overview

Hub is a local, single-user web app for organizing development projects and the small tasks around them. It is built and used by one person, runs locally in WSL, and stores everything in SQLite.

**Product statement:** A dashboard-first project tracker where projects contain non-sequential phases and tasks, ad-hoc tasks can stand alone, and project status is always visible — including when a proposed end date has passed.

### Problem

Development work is spread across project ideas, phases, small tasks, and side tasks that do not belong to any project. Without one place to see it all, projects drift out of sight and small tasks get forgotten.

### Target user

- The repository owner, working locally on a single machine.
- No accounts, sharing inside the app, or multi-user support in v1.
- Future viewers of the public repository are an audience for the code and documentation, not users of a hosted app.

### Goals

1. Make project and task status visible every day from one dashboard.
2. Make project, phase, and task management fast and low-friction.
3. Make ad-hoc capture possible with quick-add and independent tasks.
4. Learn C#/.NET and Blazor by building a complete, working application.
5. Publish a clean, documented public repository with a tagged v1 release.

### Non-goals for v1

- Becoming a team collaboration tool, SaaS product, or hosted service.
- Integrating with Git providers or source control.
- Covering every project-management methodology or view.

## 2. Core user jobs

| Job | How v1 supports it |
|---|---|
| See what needs attention | Dashboard status counts, ordered project cards, automatic Behind status |
| Check a project's state | Project page with phases, unphased tasks, and progress |
| Plan work in stages | Create non-sequential phases inside a project |
| Track tasks | Full task form with notes, due date, priority, done state, optional phase/project |
| Capture a task quickly | Quick-add on the dashboard with only a title required |
| Track side tasks | Independent tasks panel on the dashboard, including project-less quick-add |
| Clean up | Confirmed deletes with cascade counts for phases and projects |

## 3. Scope for v1

All details below are expanded in [docs/UX.md](docs/UX.md) and [docs/DATA_MODEL.md](docs/DATA_MODEL.md).

### In scope

1. **Projects** — create, edit, and delete; fields: name, description, manual status, start date, proposed end date.
2. **Manual project statuses** — Not started, Ongoing, Paused, Done. Default: Not started.
3. **Automatic Behind status** — derived on load when today is later than the proposed end date, except when the manual status is Done or Paused.
4. **Phases** — create, edit, and delete non-sequential phases inside a project; displayed in creation order.
5. **Tasks** — create, edit, delete, toggle done; fields: title, notes, due date, priority, optional project, optional phase.
6. **Task placement** — independent (no project), unphased project task, or phase task. A phase requires a project and must belong to it.
7. **Dashboard** — status counts, project cards with progress and dates, navigation to project pages.
8. **Quick-add** — title-only task capture from the dashboard with optional project and conditional optional phase.
9. **Independent tasks panel** — manage project-less tasks, with completed tasks behind a toggle; no separate Tasks page.
10. **Deletion rules** — task deletes itself; phase deletes its tasks; project deletes its phases and all its tasks; confirmations show counts; independent tasks are unaffected.
11. **Persistence** — SQLite via EF Core; data survives restarts; fresh setup runs from README instructions.
12. **Quality and sharing** — automated tests for key rules, README with screenshots, MIT license, public GitHub repository, `v1.0.0` tag.

### Out of scope for v1

Authentication, multiple users, cloud sync, hosted deployment, Git/GitHub integration, search, filters, sort controls, drag-and-drop reordering, charts, analytics, reminders, notifications, task-overdue highlighting, recurring tasks, subtasks, tags, comments, attachments, time tracking, activity history, undo, bulk actions, import/export, backups UI, mobile/offline support, localization, and third-party UI libraries. Dark mode was originally excluded from v1 and was approved after the `v1.0.0` release as the first post-v1 feature (Section 11); additional themes remain out of scope.

GitHub Actions CI and demo seed data are optional stretch items only after all acceptance criteria pass.

## 4. Key rules at a glance

- **Effective status:** Done → Done; Paused → Paused; otherwise if a proposed end date exists and `today > proposed end date` → Behind; otherwise the manual status. Never stored; recomputed on page load. No background job or live midnight timer is required.
- **Date validation:** when both are set, proposed end date ≥ start date.
- **Project progress:** completed tasks ÷ all tasks owned by the project (phased and unphased). Independent tasks are excluded. Zero tasks shows “No tasks yet.”
- **Ordering:** dashboard cards by effective status (Behind, Ongoing, Not started, Paused, Done), then earliest proposed end date, no end date last, then name. Phases by creation order. Tasks: open first, due date ascending with no due date last, then creation order; completed hidden behind a toggle.
- **Quick-add:** only title required; project optional; phase only after project selection; success resets all fields and returns focus to the title.
- **Manual choices:** Behind is never stored or selectable in project forms.

Exact rules, field rules, and confirmation contents are defined in [docs/DATA_MODEL.md](docs/DATA_MODEL.md) and [docs/UX.md](docs/UX.md).

## 5. Non-functional requirements

| ID | Requirement |
|---|---|
| NFR-1 | Runs locally in WSL with `dotnet run`; accessed from a modern desktop browser at localhost. No external services, telemetry, or network calls at runtime. |
| NFR-2 | Data persists in a local SQLite database across restarts; database and build output are excluded from git. |
| NFR-3 | Setup from a fresh clone follows the README without undocumented steps. |
| NFR-4 | Architecture stays small and teachable: Blazor components → services → EF Core. No unnecessary layers or libraries. |
| NFR-5 | Required rules have automated tests; key UI flows pass a manual browser walkthrough. |
| NFR-6 | Basic accessibility: labeled inputs, real buttons/links, keyboard-operable forms, status conveyed by text as well as styling. |
| NFR-7 | UI is clear and usable at typical desktop widths. Mobile-first design is not required. |

## 6. Constraints and assumptions

- **Owner/developer:** one developer, beginner-level experience with C# and ASP.NET Core, learning Blazor along the way.
- **Environment:** WSL on Windows, .NET 10 SDK; browser runs on the Windows side against the localhost URL.
- **Time:** about 2–3 hours per day, roughly 34–51 hours available between 30 December 2026 and 15 January 2027.
- **Timeline:** working end-to-end slice by Sunday 10 January 2027; v1 complete by Friday 15 January 2027. Weekend of 16–17 January is contingency.
- **Scope is fixed.** The schedule has little spare capacity, so new ideas go to the post-v1 backlog unless the user explicitly changes scope.
- **Data safety:** local-only single user; deleting the SQLite file resets data. Import/export/backups are not in v1.
- **No authentication:** the app must stay bound to localhost and must not be exposed publicly as-is.

## 7. Acceptance criteria

v1 is done when every criterion below passes and the release checklist in [docs/ROADMAP.md](docs/ROADMAP.md) is complete.

| ID | Criterion |
|---|---|
| AC-01 | **Project CRUD:** create, edit, and delete projects with name, description, manual status, start date, and proposed end date. Defaults and date validation match the spec. Delete confirms and shows phase and task counts; cascades remove project phases and all project tasks; independent tasks remain. |
| AC-02 | **Phase CRUD:** phases can be created, edited, and deleted on the project page, are ordered by creation, have required names, and show their task count in the delete confirmation. Deleting a phase removes its tasks only. |
| AC-03 | **Task CRUD and placement:** tasks support all fields, editing, done toggling, and delete confirmation. Independent, unphased project, and phased tasks all work. A phase requires a matching project; changing/clearing project clears invalid phase. |
| AC-04 | **Quick-add:** from the dashboard, a title alone can be submitted with Enter; project is optional; phase is disabled until a project is chosen and lists only that project's phases. Submitting creates the correct kind of task, resets fields, and keeps focus in the title field. Validation preserves input. |
| AC-05 | **Independent tasks:** project-less tasks appear in the Independent tasks panel, can be edited/deleted/toggled, are hidden when completed unless “Show completed” is on, and move out of the panel when assigned to a project. |
| AC-06 | **Effective status:** the five display statuses follow the exact rule. Done and Paused take precedence; no end date never becomes Behind; end date equal to today is not Behind; the next day is Behind; Behind is never selectable and returns automatically when the date moves into the future. |
| AC-07 | **Progress:** project progress counts all and only tasks owned by that project, including phased and unphased tasks, and excludes independent tasks. Zero tasks displays “No tasks yet.” |
| AC-08 | **Dashboard:** shows five status counts, project cards in specified order with specified content, an independent tasks panel, quick-add, empty states, and navigation to each project page. No unrequested search/filter/chart/sort controls exist. |
| AC-09 | **Persistence and setup:** data survives app restart. Deleting the local database and restarting recreates it via migrations. A fresh clone can build, run, and test using README instructions. |
| AC-10 | **Automated tests:** `dotnet test` passes and covers status truth table and boundary, progress inclusion/exclusion, phase/project invariants, date and required-field validation, cascade behavior, and confirmation counts. |
| AC-11 | **Release and sharing:** public GitHub repository contains source, tests, README with screenshots and run instructions, MIT license, and a `v1.0.0` tag. No database, secrets, or build output are committed. |

## 8. Milestones

Full checklist and estimates are in [docs/ROADMAP.md](docs/ROADMAP.md).

| Milestone | Dates | Outcome |
|---|---|---|
| Documentation | 29 Dec 2026 | Scope, UX, data model, architecture, roadmap, decisions, README, license, agent guide |
| M0 Setup | 29 Dec 2026 (complete; planned for 30 Dec) | Solution scaffolded, packages, local `dotnet-ef` tool, git and public GitHub repository, baseline build/test/run |
| M1 Project foundation | 29 Dec 2026 (complete; planned 31 Dec 2026 – 2 Jan 2027) | Entities, database, project service and CRUD UI, initial tests |
| M2 Dashboard | 29 Dec 2026 (complete; planned 3–4 Jan 2027) | Status summary, cards, effective status helper, ordering, navigation |
| M3 Phases and project tasks | 29 Dec 2026 (complete; planned 5–8 Jan 2027) | Phase CRUD, task CRUD, unphased section, cascade confirmations, progress |
| M4 Quick-add and independent tasks | 29 Dec 2026 (complete; planned 9–10 Jan 2027) | Quick-add and independent tasks panel; working end-to-end slice |
| M5 Hardening | 29 Dec 2026 (complete; planned 11–13 Jan 2027) | Edge cases, tests, UI polish, full browser walkthrough |
| M6 Docs and release | 29 Dec 2026 (complete; planned 14–15 Jan 2027) | Screenshots, README final, fresh-clone check, tag and release |

## 9. Risks and mitigations

| Risk | Impact | Mitigation |
|---|---|---|
| Scope creep eats the schedule | v1 slips past mid-January | Frozen scope and acceptance criteria; new ideas go to the post-v1 backlog; no stretch work before acceptance passes |
| Learning Blazor and EF Core at the same time | Slow progress or tangled code | Simple architecture; thin vertical slices; checkpoints at M2 and M4; official docs over extra libraries |
| Invalid task/project/phase combinations | Corrupt or confusing data | Service-level invariants plus tests; UI filters phase choices; no direct DbContext use in components |
| Time lost to holidays or underestimation | Miss 15 January target | Daily 2–3 hour estimates include buffer in M5/M6; weekend 16–17 January contingency; reduce polish before scope |
| Concurrency or stale UI in Blazor Server | Missing updates or errors | Short-lived DbContexts via factory per operation; reload affected data after mutations; single-user assumption |
| Public repo exposes local data or noise | Privacy/reputation issue | `.gitignore` covers `App_Data/` and DB files; verify `git status` before commits; no secrets stored in repo |

## 10. Change control

- v1 scope changes require explicit user approval and updates to this document.
- UX, data model, or architecture changes must update their respective docs and add an entry to [docs/DECISIONS.md](docs/DECISIONS.md) when they represent a meaningful choice.
- Post-v1 ideas are recorded in [docs/ROADMAP.md](docs/ROADMAP.md#post-v1-backlog) and are not implemented during v1. Approved post-v1 features are recorded in Section 11 once implemented.

## 11. Post-v1 features

Post-v1 work is outside the frozen `v1.0.0` release and requires explicit user approval. Any feature implemented here stays separate from the v1 acceptance criteria and is noted as post-v1 in the README, roadmap, and decision log.

### 11.1 Dark mode (approved and implemented 29 December 2026)

**Goal:** Let the local user switch the whole app between light and dark appearance without changing any project, phase, or task data or v1 behavior.

**Required behavior:**

- Support light and dark themes using Bootstrap 5.3 color modes. The selected theme applies to both the dashboard and project pages, including navigation, forms, cards, badges, alerts, validation, dialogs, and error states.
- Provide one toggle in the main navigation. It is a real keyboard-accessible button with a visible focus indicator and an accessible name that states the action (“Dark mode” when light, “Light mode” when dark); icons are decorative.
- On first use, when no explicit choice is saved, follow the browser/OS `prefers-color-scheme` preference (light by default) and follow live OS changes.
- Activating the toggle saves an explicit `light` or `dark` choice in browser `localStorage` under `dev-project-tracker-theme`. That choice overrides the OS preference and survives reloads, navigation, and app restarts. Clearing site data returns to following the OS.
- Apply the theme before stylesheets and first paint so a dark-mode user does not see a light flash on load.
- Keep text, controls, focus indicators, status/priority labels, and validation messages readable in both themes. Status and priority remain conveyed by text, not color alone.
- Do not add extra themes, a settings page, a server-side preference, or cross-browser sync. Theme preference is browser-local UI state only.

**Acceptance:** Build and all existing tests pass. A fresh-database browser walkthrough verifies the OS default and live OS changes, keyboard and click toggling, visible focus and accessible name, persistence across reload and app restart, no light-only surfaces in dark mode, readable validation/badges/forms, no horizontal overflow, and no browser console/page errors. Theme behavior is client-side and verified by browser walkthrough rather than xUnit.

### 11.2 Hub branding (approved and implemented 2 January 2027)

**Goal:** Rename the visible product from Dev Project Tracker to Hub without changing v1 behavior, data, or compatibility identifiers.

**Scope:**

- Update the visible product name to **Hub** in the navbar brand, dashboard heading, page titles, README, project documentation, and screenshots.
- Keep the legacy GitHub repository name/URL, solution and project names (`DevProjectTracker`), namespaces, SQLite database path (`App_Data/devtracker.db`), `localStorage` key (`dev-project-tracker-theme`), and `--tracker-*` CSS variables unchanged for compatibility.
- Do not change schema, services, data rules, dependencies, or the tagged `v1.0.0` release.

**Acceptance:** Build succeeds and all 144 existing tests pass. A browser smoke check verifies the Hub navbar brand, dashboard heading and page titles, and both themes without errors. README screenshots are refreshed to show the Hub branding. Decision: [docs/DECISIONS.md](docs/DECISIONS.md) D-010.

### 11.3 Visual refresh (approved and implemented 2 January 2027)

**Goal:** Modernize the visual presentation with the approved **A — Clean & refined** direction while preserving every screen, control, behavior, and compatibility identifier.

**Scope:**

- Refresh the shared design tokens, typography, header, cards, status tiles, badges, priority pills, progress bars, forms, empty/loading/error states, delete confirmations, and reconnect/error UI using Bootstrap 5.3 color modes and minimal custom CSS.
- Use a soft neutral canvas, crisp elevated cards, a restrained indigo accent, subtle semantic status tones, and a system-first font stack with no external font requests.
- Keep all existing screens, section order, labels/button text, focus and quick-add behavior, accessibility, single-column structure, dark-mode mechanics (`theme.js`, `data-bs-theme`, `dev-project-tracker-theme`), and compatibility identifiers (`DevProjectTracker*`, repository URL, `App_Data/devtracker.db`, `--tracker-*`) unchanged.
- Make no schema, service, business-rule, Blazor hosting, or JavaScript-framework changes; do not add dependencies or alter the `v1.0.0` tag/release. Post-v1 changes stay on `main`.

**Acceptance:** Build succeeds with 0 warnings and all 144 existing tests pass. A browser walkthrough verifies light/dark themes (including OS preference, live changes, persistence, and blocked storage), seeded and fresh-database flows, empty/loading/not-found states, desktop and narrow responsive layouts without horizontal overflow, readable contrast in both themes, visible keyboard focus, reduced-motion behavior, and no console/page errors. README screenshots and docs are refreshed. Decision: [docs/DECISIONS.md](docs/DECISIONS.md) D-011.
