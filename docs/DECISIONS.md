# Decision Log

This is a lightweight architecture/decision record for choices that shape the product. Do not rewrite history: append new entries and mark older ones as superseded if they change.

## D-001 — C# end to end with Blazor Web App (Interactive Server)

- **Date:** 2026-12-29
- **Status:** Accepted
- **Context:** The frontend was undecided. The project is also a learning vehicle for C# and for building a frontend in C#, and the app runs locally for one user.
- **Decision:** Build the UI with Blazor Web App using Interactive Server rendering and Bootstrap. Use one web project with no separate API project and no JavaScript framework.
- **Consequences:** The whole app is C#, with server-side C# event handling and direct access to SQLite. No JavaScript build toolchain or API contract is needed. The app requires the .NET server to be running; WebAssembly/offline clients and a separate public API are not available in v1.

## D-002 — .NET 10 LTS, EF Core, SQLite, local single user

- **Date:** 2026-12-29
- **Status:** Accepted
- **Context:** The app is a personal daily-use tool that should run locally in WSL with minimal operational work and teach standard .NET data access.
- **Decision:** Use .NET 10 LTS, EF Core with the SQLite provider and migrations, and a single local database file at `App_Data/devtracker.db`. It is a single-user app bound to localhost with no authentication, telemetry, or external services.
- **Consequences:** Setup is just `dotnet run`; data stays on the machine and is ignored by git. There is no multi-user concurrency, cloud sync, hosted demo, or auth layer. EF Core InMemory is not used for tests because it does not enforce relational cascades.

## D-003 — Projects own non-sequential phases; tasks have optional project and phase

- **Date:** 2026-12-29
- **Status:** Accepted
- **Context:** Phases are useful groupings but not necessarily sequential stages. The user also needs to track minor tasks that are not part of any project.
- **Decision:** A project has zero or more phases in creation order with no current-phase concept. A task may have no project and no phase (independent), a project without a phase (unphased project task), or a project with a phase belonging to it. The service layer enforces the phase/project invariant. Deleting a phase cascades to its tasks; deleting a project cascades to its phases and all its tasks; independent tasks are unaffected.
- **Consequences:** There is no “current phase” or phase completion model. Tasks can be moved between placements through the full task form. Database foreign keys alone cannot ensure phase and project match, so service validation and tests are required.

## D-004 — Four manual statuses; Behind is derived with Paused/Done precedence

- **Date:** 2026-12-29
- **Status:** Accepted
- **Context:** “Behind” should update automatically when a proposed end date passes, while Not started, Ongoing, Paused, and Done are intentional user choices.
- **Decision:** Store only Not started, Ongoing, Paused, and Done. Compute the displayed status as: Done stays Done; Paused stays Paused; otherwise if a proposed end date exists and today's local date is later than it, show Behind; otherwise show the manual status. Never store or offer Behind as a selection. Recalculate when pages/actions load; do not add a background job or live midnight timer.
- **Consequences:** A paused project never turns Behind, and a Done project never does either. With no proposed end date, Behind is impossible. The dashboard status counts include Behind as a fifth bucket. Extending a date or resuming a paused project recalculates on the next load. Tests pass an explicit “today” and cover the boundary where end date equals today.

## D-005 — Dashboard quick-add and an Independent tasks panel; no separate Tasks page

- **Date:** 2026-12-29
- **Status:** Accepted
- **Context:** The only extra feature requested beyond CRUD and the dashboard was quick-add task. Standalone tasks must work without a project.
- **Decision:** Put a title-first quick-add form on the dashboard. Project is optional; phase is enabled only after a project is selected and lists only that project's phases. Successful submits save defaults, reset all fields, and return focus to the title. Project-less tasks appear in an Independent tasks panel on the dashboard with edit/delete and a **Show completed** toggle. There is no dedicated Tasks page in v1.
- **Consequences:** The dashboard is the single capture and review surface for ad-hoc tasks. Project tasks are managed on project pages. Completed tasks are hidden by default in each task list, with a per-list toggle.

## D-006 — Progress is derived from project-owned tasks only; deterministic ordering

- **Date:** 2026-12-29
- **Status:** Accepted
- **Context:** Progress and list order must stay consistent without stored counters or manual ordering.
- **Decision:** Project progress = completed tasks ÷ all tasks with that project, including phased and unphased tasks; independent tasks are excluded; zero tasks displays “No tasks yet.” Dashboard cards sort by effective status (Behind, Ongoing, Not started, Paused, Done), then proposed end date ascending with no date last, then name, then Id. Phases use creation order. Tasks show open first ordered by due date (no date last) then creation order, with completed tasks hidden behind a toggle. No manual reordering, search, filters, or sort controls exist.
- **Consequences:** Moving or completing a task immediately affects live progress on the next load. Progress is never stored. There is no drag-and-drop or custom ordering feature in v1.

## D-007 — Simple layered architecture, SQLite-backed tests, docs as source of truth

- **Date:** 2026-12-29
- **Status:** Accepted
- **Context:** The developer is a C# beginner and the project should teach fundamentals without architectural overhead, while remaining reliable enough for daily use.
- **Decision:** Use Blazor components → services → EF Core, with pure domain helpers for status and progress. Components never use `AppDbContext` directly. Services use short-lived contexts from `IDbContextFactory`. Tests use xUnit plus SQLite (shared open in-memory connection) for relational behavior, and pure unit tests for calculators with explicit dates. Documentation (PROJECT, UX, DATA_MODEL, ARCHITECTURE, ROADMAP, this log) is the source of truth and ships with code changes.
- **Consequences:** No repository layer, CQRS, mediator, mapping library, client state library, or Docker. Correctness relies on service tests, a manual browser walkthrough, and keeping docs current. UI component test infrastructure is deferred.

## D-008 — Public repository, docs-first, MIT license, fixed v1 timeline

- **Date:** 2026-12-29
- **Status:** Accepted
- **Context:** A goal is to share something built and learn in public. Availability is roughly 2–3 hours per day in WSL.
- **Decision:** Start with complete documentation, then build a working end-to-end slice by 10 January 2027 and v1 by 15 January 2027, with 16–17 January as contingency. Publish under the MIT license in a public GitHub repository with README, screenshots, tests, and a `v1.0.0` tag. Keep v1 scope frozen.
- **Consequences:** Optional improvements wait for the post-v1 backlog. Any scope change requires explicit approval and updates to PROJECT.md. The README must accurately distinguish planned commands from implemented ones until scaffolding lands.

## D-009 — Dark mode via Bootstrap color modes and a small pre-paint theme script

- **Date:** 2026-12-29
- **Status:** Accepted (post-v1 feature)
- **Context:** After the `v1.0.0` release, the user approved dark mode as the first post-v1 feature. The app already uses Bootstrap 5.3.3, whose `data-bs-theme="light|dark"` color modes and `color-scheme` support theme-aware variables. The feature needs to cover both screens, persist the user's choice, follow the OS preference by default, avoid a light flash on load, stay keyboard accessible, and add no JavaScript framework, package, or server-side preference.
- **Decision:** Use Bootstrap color modes with `data-bs-theme` on `<html>`. A small blocking classic script at `wwwroot/theme.js` (loaded in `<head>` before stylesheets via the asset pipeline) reads the explicit `light|dark` preference from `localStorage` key `dev-project-tracker-theme`, falls back to `matchMedia('(prefers-color-scheme: dark)')`, applies the attribute before first paint, handles the navbar toggle through a delegated click listener, stores explicit choices, and follows live OS changes only while no explicit choice is stored. `Components/Layout/ThemeToggle.razor` is static markup; CSS swaps its moon/sun icon and **Dark mode**/**Light mode** label based on the theme, so its accessible name always states the action and no Blazor interop is required. Custom CSS uses theme-aware `--tracker-*` variables plus Bootstrap variables; components use `bg-body`, `bg-body-secondary`, and `text-body` instead of `bg-white`/`bg-light`/`text-dark`. Reconnect and error UI styling uses Bootstrap variables/button classes. No database, service, or tracker rule changes.
- **Consequences:** Theme switching works before the SignalR circuit is ready and across Blazor navigation, and there is no flash on initial load. The preference is per browser profile, not synced or stored in SQLite; clearing site data returns to the OS preference, and without `localStorage` the theme still switches for the page but does not persist. Additional themes or a settings page would require expanding this script and design. Theme behavior is client-side and verified by a browser walkthrough rather than xUnit. The `v1.0.0` tag remains unchanged because this is a post-v1 change on `main`.

## D-010 — Rebrand visible product to Hub (branding and docs only)

- **Date:** 2027-01-02
- **Status:** Accepted (post-v1 change)
- **Context:** After v1.0.0 and dark mode, the user requested renaming the project from Dev Project Tracker to Hub everywhere. The app is already public and in local use, so renaming the repository, solution/project/namespace identifiers, database path, or browser `localStorage` key would disrupt existing clones, links, local data, and saved theme choices without improving product behavior.
- **Decision:** Use **Hub** as the visible product name in the navbar brand, dashboard heading, page titles, README, project documentation, and README screenshots. Keep the GitHub repository name and URLs, `DevProjectTracker.sln`, `src/DevProjectTracker`, `tests/DevProjectTracker.Tests`, namespaces, SQLite path `App_Data/devtracker.db`, `localStorage` key `dev-project-tracker-theme`, and `--tracker-*` CSS variables unchanged for compatibility. Do not change schema, services, business rules, dependencies, or the tagged `v1.0.0` release.
- **Consequences:** Existing clones, links, local databases, and saved theme preferences keep working. Code and repository paths still carry the legacy `DevProjectTracker` / `dev-project-tracker` naming, so use Hub in user-facing copy and reserve legacy names for identifiers, paths, and URLs. The rename is an untagged post-v1 change on `main`; `v1.0.0` remains the released baseline.

## D-011 — Visual refresh (Direction A: Clean & refined)

- **Date:** 2027-01-02
- **Status:** Accepted (post-v1 change)
- **Context:** After `v1.0.0`, dark mode, and Hub branding, the user approved a visual refresh to modernize Hub's appearance. The approved scope is visual only: screens, section order, labels and button text, IDs, focus and quick-add behavior, dark-mode mechanics, compatibility identifiers, accessibility, and single-column structure stay intact. No new dependencies, external fonts, JavaScript framework, schema, service, or business-rule changes were permitted. The app already used Bootstrap 5.3.3, `data-bs-theme` color modes, and minimal custom CSS.
- **Decision:** Implement **A — Clean & refined** using light/dark `--tracker-*` design tokens in `wwwroot/app.css` mapped into Bootstrap variables, a system-first font stack, a sticky translucent theme-aware header with a decorative brand mark, an active nav pill, compact theme toggle, left-aligned status tiles with accent bars and tints, accented quick-add panel, soft status badges and priority pills, elevated project cards, a project summary facts card, inline form panels, styled empty/loading/not-found states and delete confirmations, token-aligned reconnect modal and Blazor error UI, and `prefers-reduced-motion` fallbacks. Keep `theme.js`, `data-bs-theme`, `dev-project-tracker-theme`, and all compatibility names unchanged. Refresh README screenshots and docs; do not create a tag or release.
- **Consequences:** Both themes share one token-based visual system with unchanged behavior and no new dependencies. Custom component classes replace some stock Bootstrap surface classes, so future styling changes should extend the tokens and re-check contrast, keyboard focus, and overflow in both themes; this supersedes the `bg-body`/`bg-body-secondary` component-class detail in D-009 while preserving D-009's theme mechanics and persistence behavior. The `v1.0.0` baseline remains unchanged.
