# Dev Project Tracker

**A local, single-user dashboard for organizing development projects and the ad-hoc tasks around them — built end to end in C#.**

> **Project status:** Scope and documentation are complete. Implementation begins at Milestone 0; the app is not runnable yet. See the [Roadmap](docs/ROADMAP.md).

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

Screenshots will be added once the dashboard and project pages are working.

## Tech stack

| Concern | Choice |
|---|---|
| Language / runtime | C# on .NET 10 LTS |
| UI | Blazor Web App with Interactive Server rendering, Bootstrap styling |
| Data | EF Core + SQLite with migrations |
| Tests | xUnit |
| Hosting | Local only — runs with `dotnet run`, viewed in a browser at localhost |

## Getting started

> The solution has not been scaffolded yet. These are the target commands and become valid at the end of Milestone 0.

### Prerequisites

- .NET 10 SDK
- A modern browser
- Linux or WSL for development

### Run locally

```bash
dotnet restore
dotnet run --project src/DevProjectTracker
```

Open the localhost URL printed by `dotnet run`.

The SQLite database is created automatically at `App_Data/devtracker.db` inside the web project and is ignored by git. Deleting that file resets the local data.

### Run the tests

```bash
dotnet test
```

## Documentation

| Document | What it covers |
|---|---|
| [PROJECT.md](PROJECT.md) | Product scope, requirements, acceptance criteria, and constraints |
| [AGENTS.md](AGENTS.md) | Rules and workflow for coding agents and contributors |
| [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) | Technical design, layers, and planned code layout |
| [docs/DATA_MODEL.md](docs/DATA_MODEL.md) | Entities, relationships, validation, deletion, and derived rules |
| [docs/UX.md](docs/UX.md) | Screen-by-screen behavior and interaction details |
| [docs/ROADMAP.md](docs/ROADMAP.md) | Milestones, estimates, release checklist, and post-v1 ideas |
| [docs/DECISIONS.md](docs/DECISIONS.md) | Why the key product and technical choices were made |

## Planned repository layout

Code folders are created during Milestones 0 and 1.

```text
.
├── DevProjectTracker.sln
├── README.md
├── PROJECT.md
├── AGENTS.md
├── LICENSE
├── docs/
├── src/
│   └── DevProjectTracker/
└── tests/
    └── DevProjectTracker.Tests/
```

## Scope at a glance

**In v1:** projects, phases, and tasks; dashboard with status counts and project cards; automatic Behind status; quick-add; independent tasks; SQLite persistence; tests; public repository with README and screenshots.

**Not in v1:** accounts or multi-user support, cloud sync or hosting, Git integration, search/filtering, drag-and-drop reordering, charts, reminders, task-overdue highlighting, import/export, and mobile support. See [PROJECT.md](PROJECT.md#out-of-scope-for-v1) for the full list.

## License

[MIT](LICENSE)
