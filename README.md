# Hub

**A local, single-user dashboard for organizing development projects and the ad-hoc tasks around them — built end to end in C#.**

> **Project status:** **v1.0.0 — released 29 December 2026.** All v1 milestones are complete. The app covers project, phase, and task management, effective-status counts and ordered project cards on the dashboard, quick-add task capture, the Independent tasks panel, and accurate delete confirmations and cascades. Post-v1 updates on `main` add **light/dark mode**, rename the visible product to **Hub** (internal identifiers unchanged), and apply a **visual refresh** to both screens; none is part of the tagged `v1.0.0` release. See the [Roadmap](docs/ROADMAP.md) for release history and the post-v1 backlog.

**Repository:** <https://github.com/dave0x1/dev-project-tracker>  
**Release:** [v1.0.0](https://github.com/dave0x1/dev-project-tracker/releases/tag/v1.0.0)

## Why this exists

Development projects are easy to start and hard to keep visible. This tool answers three questions in one place:

- What projects am I working on, and which ones need attention?
- Where is each project up to?
- What small tasks need doing, even when they are not part of a project?

It is also a learning project: a hands-on way to learn C#/.NET and Blazor, and to publish something real on GitHub.

## Features

- **Projects** — create, edit, and delete projects with a description, manual status (Not started, Ongoing, Paused, Done), start date, and optional proposed end date.
- **Automatic Behind status** — a Not started or Ongoing project becomes **Behind** when its proposed end date has passed. Paused and Done projects never turn Behind, and a project with no end date never turns Behind. Behind is derived, never stored or selectable.
- **Dashboard** — five effective-status count tiles (Behind, Ongoing, Not started, Paused, Done), a quick-add form, the Independent tasks panel, and clickable project cards ordered by status, proposed end date, then name. Each card shows description, status badge, dates, and progress.
- **Phases** — group a project's work into non-sequential phases shown in creation order.
- **Tasks** — create, edit, complete, and delete tasks with optional notes, due date, and priority. Tasks can belong to a phase, belong directly to a project (unphased), or stand alone as independent tasks.
- **Quick-add** — capture a task from the dashboard with just a title and Enter; optionally choose a project and one of its phases. Success resets the form and returns focus to the title.
- **Independent tasks panel** — manage project-less tasks on the dashboard, including immediate done toggling, a **Show completed** toggle, editing, and confirmed deletes.
- **Progress** — every project shows completed ÷ all project-owned tasks (phased and unphased); independent tasks are excluded. Zero tasks shows “No tasks yet.”
- **Safe deletes** — task, phase, and project deletes require confirmation and show the affected task/phase counts. Deleting a phase removes its tasks only; deleting a project removes its phases and owned tasks while independent tasks and other projects remain untouched.
- **Local persistence** — everything is saved in a SQLite database on your machine; no accounts, telemetry, or external services.
- **Light and dark mode (post-v1)** — switch themes from the navbar toggle. First use follows your system/browser preference; an explicit choice is saved in `localStorage` and restored without a light flash on load. The theme applies across both pages, forms, cards, badges, validation, and error/reconnect UI without changing project, phase, or task data.
- **Refined interface (post-v1)** — a clean, theme-aware visual refresh with a soft neutral canvas, crisp cards, restrained indigo accents, subtle status tones, system-font typography, and a sticky header. All existing screens, labels, focus behavior, and single-column structure are preserved.

The frozen v1 scope and acceptance criteria are in [PROJECT.md](PROJECT.md), with screen behavior and appearance (including dark mode) in [docs/UX.md](docs/UX.md) and rules in [docs/DATA_MODEL.md](docs/DATA_MODEL.md).

## Screenshots

### Dashboard — light mode

Status counts, quick-add, independent tasks, and ordered project cards with progress:

![Hub light-mode dashboard with status tiles, quick-add form, independent tasks, and project cards](docs/screenshots/dashboard.png)

### Dashboard — dark mode

The same dashboard with the navbar theme toggle set to dark mode:

![Hub dark-mode dashboard with dark cards, forms, badges, and progress bars](docs/screenshots/dashboard-dark.png)

### Project page — light mode

Project header with dates and progress, followed by phases and unphased tasks:

![Hub project page showing an Ongoing project with phases, unphased tasks, and the theme toggle in the navbar](docs/screenshots/project-page.png)

## Tech stack

| Concern | Choice |
|---|---|
| Language / runtime | C# on .NET 10 LTS |
| UI | Blazor Web App with Interactive Server rendering, Bootstrap 5.3 color modes (light/dark), token-based custom CSS |
| Data | EF Core 10 + SQLite with committed migrations |
| Tests | xUnit — pure domain tests, SQLite-backed service tests, and form-model tests |
| Hosting | Local only — runs with `dotnet run`, viewed in a desktop browser at localhost |
| Tools | `dotnet-ef` 10.0.16 pinned as a local tool in `.config/dotnet-tools.json` |

The architecture is deliberately small: Blazor components call services, services enforce validation and business rules, and EF Core persists to SQLite through short-lived contexts. There is no separate API project, JavaScript framework, or npm build. A small static `theme.js` script handles the browser-local light/dark preference before first paint; no JS interop package is used.

## Getting started

### Prerequisites

- .NET 10 SDK (verified with 10.0.116)
- Git
- A modern desktop browser
- Linux or WSL for development

### Clone and run locally

```bash
git clone https://github.com/dave0x1/dev-project-tracker.git
cd dev-project-tracker
dotnet restore
dotnet run --project src/DevProjectTracker
```

Open <http://localhost:5025>, the URL configured in `src/DevProjectTracker/Properties/launchSettings.json`.

The SQLite database is created automatically at `src/DevProjectTracker/App_Data/devtracker.db` on first run, with EF Core migrations applied at startup. It is ignored by git. To reset local data, stop the app and delete `src/DevProjectTracker/App_Data/devtracker.db*`.

### Build and test

From the repository root:

```bash
dotnet build DevProjectTracker.sln
dotnet test DevProjectTracker.sln
```

The test suite has 144 passing tests covering:

- **Domain rules:** effective status truth table and boundary (including end date today vs. tomorrow, Paused/Done precedence, and no end date), progress bounds and zero-task handling, dashboard card ordering and status counts.
- **Services (SQLite-backed):** project, phase, and task CRUD and validation; date rules; whitespace trimming and normalization; task placement invariants and project-change phase resets; quick-add defaults; independent tasks and task-list ordering; done toggling; progress updates through task mutations; summary/progress inclusion and exclusion; delete confirmation counts; cascade behavior; stale-record updates; case-insensitive project ordering; and the local-date helper.
- **Form models:** defaults, edit copies, date-range validation, whitespace-only required fields, and task placement validation.

Dark mode and the visual refresh are browser-side presentation behavior, so they are verified by browser walkthroughs (described in [docs/ROADMAP.md](docs/ROADMAP.md#post-v1-features)) rather than xUnit tests.

### Development tools

EF Core migrations use the `dotnet-ef` 10.0.16 tool pinned in `.config/dotnet-tools.json`. After cloning, restore it with:

```bash
dotnet tool restore
```

No global tool install is needed. Add a migration after a model change with:

```bash
dotnet ef migrations add <MigrationName> --project src/DevProjectTracker --output-dir Data/Migrations
```

## Project structure

The visible product name is **Hub**. The repository, solution, project, folder, and namespace identifiers keep their legacy `DevProjectTracker` / `dev-project-tracker` names for compatibility (see [D-010](docs/DECISIONS.md#d-010--rebrand-visible-product-to-hub-branding-and-docs-only)).

```text
.
├── .config/
│   └── dotnet-tools.json              # dotnet-ef 10.0.16 local tool
├── docs/
│   ├── screenshots/                   # README screenshots
│   ├── ARCHITECTURE.md                # technical design and responsibilities
│   ├── DATA_MODEL.md                  # entities, rules, validation, cascades, ordering
│   ├── DECISIONS.md                   # architecture/decision log
│   ├── ROADMAP.md                     # milestones, release checklist, post-v1 backlog
│   └── UX.md                          # screen-by-screen behavior
├── src/
│   └── DevProjectTracker/
│       ├── Components/
│       │   ├── Layout/                # MainLayout, NavMenu, ThemeToggle, ReconnectModal
│       │   ├── Pages/                 # Dashboard (/), ProjectPage (/projects/{id}), Error, NotFound
│       │   ├── Phases/                # PhaseForm + PhaseFormModel
│       │   ├── Projects/              # ProjectCard, ProjectForm(+Model), badge/progress displays
│       │   ├── Shared/                # DeleteConfirmation, DateDisplay
│       │   └── Tasks/                 # QuickAddForm, IndependentTasksPanel, TaskForm(+Model), TaskRow
│       ├── Data/                      # AppDbContext + committed migrations
│       ├── Domain/                    # entities, enums, status/progress/dashboard rules
│       ├── Services/                  # ProjectService, PhaseService, TaskService + models
│       ├── wwwroot/                   # Bootstrap assets, app.css, theme.js, favicon
│       ├── App_Data/                  # runtime SQLite database (gitignored)
│       ├── Program.cs                 # DI, database path, startup migrations
│       └── DevProjectTracker.csproj
├── tests/
│   └── DevProjectTracker.Tests/
│       ├── Components/                # form-model tests
│       ├── Domain/                    # pure rule tests
│       └── Services/                  # SQLite-backed service tests + test support
├── DevProjectTracker.sln
├── README.md
├── PROJECT.md
├── AGENTS.md
├── LICENSE
└── .gitignore
```

See [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) for the full layout and layer responsibilities.

## Documentation

| Document | What it covers |
|---|---|
| [PROJECT.md](PROJECT.md) | Product scope, requirements, acceptance criteria, and constraints |
| [AGENTS.md](AGENTS.md) | Rules and workflow for coding agents and contributors |
| [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) | Technical design, layers, and solution layout |
| [docs/DATA_MODEL.md](docs/DATA_MODEL.md) | Entities, relationships, validation, deletion, and derived rules |
| [docs/UX.md](docs/UX.md) | Screen-by-screen behavior and interaction details |
| [docs/ROADMAP.md](docs/ROADMAP.md) | Milestones, actual completion dates, release checklist, and post-v1 ideas |
| [docs/DECISIONS.md](docs/DECISIONS.md) | Why the key product and technical choices were made |

## Scope at a glance

**In v1:** projects, phases, and tasks; dashboard with status counts and project cards; automatic Behind status; quick-add; independent tasks; SQLite persistence; automated tests; public repository with README and screenshots.

**Post-v1 on `main`:** light/dark mode with a navbar toggle, OS-preference default, local persistence, and no flash on load; the visible **Hub** product branding (internal identifiers and storage paths unchanged); and a token-based visual refresh across both screens. None of these is in the tagged `v1.0.0` release yet.

**Not in v1:** accounts or multi-user support, cloud sync or hosting, Git integration, search/filtering, sort controls, drag-and-drop reordering, charts, reminders, task-overdue highlighting, import/export, mobile support, and themes beyond light/dark. See [PROJECT.md](PROJECT.md#out-of-scope-for-v1) and the post-v1 backlog in [docs/ROADMAP.md](docs/ROADMAP.md#post-v1-backlog).

## License

[MIT](LICENSE)
