# Dev Project Tracker

**A local, single-user dashboard for organizing development projects and the ad-hoc tasks around them — built end to end in C#.**

> **Project status:** Milestones 0–4 are complete, so the working end-to-end slice is in place. The dashboard has effective-status counts, quick-add task capture, the Independent tasks panel, and ordered project cards with dates and progress; each project page has phases, unphased tasks, shared task forms, per-list completed toggles, and accurate delete confirmations. Milestone 5 hardens edge cases and Milestone 6 adds final documentation, screenshots, and the `v1.0.0` release. See the [Roadmap](docs/ROADMAP.md).

**Repository:** <https://github.com/dave0x1/dev-project-tracker>

## Why this exists

Development projects are easy to start and hard to keep visible. This tool is meant to answer three questions in one place:

- What projects am I working on, and which ones need attention?
- Where is each project up to?
- What small tasks need doing, even when they are not part of a project?

It is also a learning project: a hands-on way to learn C#/.NET and Blazor, and to publish something real on GitHub.

## What v1 will do

- **Projects** — create, edit, and delete projects with a description, status, start date, and optional proposed end date.
- **Phases** — group a project's work into non-sequential phases.
- **Tasks** — create, edit, complete, and delete tasks with optional notes, due date, and priority. Tasks can belong to a phase, belong directly to a project, or stand alone.
- **Dashboard** — see projects and their status at a glance, with counts by status and progress for each project.
- **Automatic "Behind" status** — a project that is not Done or Paused becomes Behind when its proposed end date has passed.
- **Quick-add** — capture a task from the dashboard with just a title.
- **Independent tasks** — track small tasks that do not belong to any project.
- **Local storage** — everything is saved in a SQLite database on your machine.

The full scope and acceptance criteria are in [PROJECT.md](PROJECT.md).

## Screenshots

Screenshots will be added in Milestone 6 once the dashboard and project pages are complete.

## Tech stack

| Concern | Choice |
|---|---|
| Language / runtime | C# on .NET 10 LTS |
| UI | Blazor Web App with Interactive Server rendering, Bootstrap styling |
| Data | EF Core + SQLite with migrations |
| Tests | xUnit — pure rule tests plus SQLite-backed service tests |
| Hosting | Local only — runs with `dotnet run`, viewed in a browser at localhost |

## Getting started

The app runs locally with SQLite persistence. The working end-to-end slice is complete: project, phase, and task management, the status dashboard, quick-add, and the Independent tasks panel all work against the local database. Remaining milestones harden edge cases and finalize release documentation.

### Prerequisites

- .NET 10 SDK (verified with 10.0.116)
- Git
- A modern browser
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

```bash
dotnet build DevProjectTracker.sln
dotnet test DevProjectTracker.sln
```

The test suite covers pure domain rules (effective status truth table and boundary, progress bounds and zero-task handling, dashboard ordering and counts) plus SQLite-backed service tests for project, phase, and task CRUD, validation, task placement invariants and project-change resets, quick-add placement defaults, completion toggling and task-list ordering (including independent tasks), progress updates through task mutations, summary/progress queries, delete confirmation counts, cascade deletion, and the local-date helper.

### Development tools

EF Core migrations use the `dotnet-ef` 10.0.16 tool pinned in `.config/dotnet-tools.json`. After cloning, restore it with `dotnet tool restore`; no global install is needed.

## Documentation

| Document | What it covers |
|---|---|
| [PROJECT.md](PROJECT.md) | Product scope, requirements, acceptance criteria, and constraints |
| [AGENTS.md](AGENTS.md) | Rules and workflow for coding agents and contributors |
| [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) | Technical design, layers, and solution layout |
| [docs/DATA_MODEL.md](docs/DATA_MODEL.md) | Entities, relationships, validation, deletion, and derived rules |
| [docs/UX.md](docs/UX.md) | Screen-by-screen behavior and interaction details |
| [docs/ROADMAP.md](docs/ROADMAP.md) | Milestones, estimates, release checklist, and post-v1 ideas |
| [docs/DECISIONS.md](docs/DECISIONS.md) | Why the key product and technical choices were made |

## Repository layout

Milestones 0–4 created the solution, web and test projects, local tool manifest, domain entities and rule helpers, database context and migration, project/phase/task services and summary queries, project CRUD pages, the status dashboard with quick-add, the Independent tasks panel and project cards, and the project page's phase and unphased task sections with shared task forms and rows. See the current tree in [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md#5-solution-layout).

```text
.
├── .config/
│   └── dotnet-tools.json
├── docs/
├── src/
│   └── DevProjectTracker/
│       ├── Components/
│       ├── Data/
│       ├── Domain/
│       └── Services/
├── tests/
│   └── DevProjectTracker.Tests/
│       ├── Domain/
│       └── Services/
├── DevProjectTracker.sln
├── README.md
├── PROJECT.md
├── AGENTS.md
├── LICENSE
└── .gitignore
```

## Scope at a glance

**In v1:** projects, phases, and tasks; dashboard with status counts and project cards; automatic Behind status; quick-add; independent tasks; SQLite persistence; tests; public repository with README and screenshots.

**Not in v1:** accounts or multi-user support, cloud sync or hosting, Git integration, search/filtering, drag-and-drop reordering, charts, reminders, task-overdue highlighting, import/export, and mobile support. See [PROJECT.md](PROJECT.md#out-of-scope-for-v1) for the full list.

## License

[MIT](LICENSE)
