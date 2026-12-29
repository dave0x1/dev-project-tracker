# Data Model and Domain Rules

This document is the source of truth for entities, relationships, derived rules, validation, deletion behavior, and ordering in v1. Screen behavior is in [UX.md](UX.md); technical design is in [ARCHITECTURE.md](ARCHITECTURE.md).

## 1. Entity relationship overview

```mermaid
erDiagram
    PROJECT ||--o{ PHASE : "contains (cascade)"
    PROJECT |o--o{ TASK_ITEM : "optionally owns (cascade)"
    PHASE |o--o{ TASK_ITEM : "optionally groups (cascade)"
```

- A **Project** has zero or more **Phases** and zero or more **Tasks** assigned directly to it.
- A **Phase** belongs to exactly one Project and has zero or more Tasks assigned to it.
- A **Task** may belong to zero or one Project and zero or one Phase.
- Tasks without a project or phase are **independent tasks**.
- Tasks with a project and no phase are **unphased project tasks**.

## 2. Entities

C# names are the planned implementation names. All string values are trimmed before saving. Empty optional strings become `null`. There are no uniqueness constraints on names or titles. No artificial maximum lengths are imposed in v1 beyond practical storage limits.

### Project

| Field | C# type | Nullable | Default | Notes |
|---|---|---|---|---|
| `Id` | `int` | no | generated | Primary key |
| `Name` | `string` | no | — | Required, non-blank after trimming |
| `Description` | `string?` | yes | `null` | Optional free text |
| `Status` | `ProjectStatus` | no | `NotStarted` | Manual status only; stored as integer |
| `StartDate` | `DateOnly?` | yes | `null` in the model; create form pre-fills today's local date | Date-only |
| `ProposedEndDate` | `DateOnly?` | yes | `null` | Optional; must be on or after `StartDate` when both are set |
| `CreatedAt` | `DateTimeOffset` | no | UTC now | Audit timestamp |
| `UpdatedAt` | `DateTimeOffset` | no | UTC now | Updated on each change |

Navigation properties: `Phases` (collection), `Tasks` (collection of tasks that reference this project, phased or unphased).

### Phase

| Field | C# type | Nullable | Default | Notes |
|---|---|---|---|---|
| `Id` | `int` | no | generated | Primary key |
| `ProjectId` | `int` | no | — | Required FK to `Project.Id`, delete cascade |
| `Name` | `string` | no | — | Required, non-blank after trimming |
| `CreatedAt` | `DateTimeOffset` | no | UTC now | Used for creation order |
| `UpdatedAt` | `DateTimeOffset` | no | UTC now | Updated on rename |

Navigation properties: `Project`, `Tasks`.

Phases have **no** status, dates, position column, or sequential semantics. They are groups of tasks shown in creation order. Renaming a phase does not change its order.

### TaskItem

Named `TaskItem` to avoid confusion with `System.Threading.Tasks.Task`.

| Field | C# type | Nullable | Default | Notes |
|---|---|---|---|---|
| `Id` | `int` | no | generated | Primary key |
| `ProjectId` | `int?` | yes | `null` | Optional FK to `Project.Id`, delete cascade |
| `PhaseId` | `int?` | yes | `null` | Optional FK to `Phase.Id`, delete cascade |
| `Title` | `string` | no | — | Required, non-blank after trimming |
| `Notes` | `string?` | yes | `null` | Optional free text |
| `IsDone` | `bool` | no | `false` | Toggled from task rows or edited in the task form |
| `DueDate` | `DateOnly?` | yes | `null` | Optional; date-only; no reminders in v1 |
| `Priority` | `TaskPriority` | no | `None` | Stored as integer |
| `CreatedAt` | `DateTimeOffset` | no | UTC now | Audit timestamp; list tie-breaker |
| `UpdatedAt` | `DateTimeOffset` | no | UTC now | Updated on each change |

Navigation properties: `Project`, `Phase`.

`ProjectId` and `PhaseId` are independent FKs at the database level. The requirement that a phase belongs to the selected project is enforced by the service layer (see [Validation rules](#6-validation-rules)); a task's project can be derived from its phase only when a phase is present.

## 3. Enumerations

### `ProjectStatus` — stored manual status

| Name | Stored value | Display label |
|---|---:|---|
| `NotStarted` | 0 | Not started |
| `Ongoing` | 1 | Ongoing |
| `Paused` | 2 | Paused |
| `Done` | 3 | Done |

These are the only values accepted from forms or persisted. Enums are stored as integers; **never reorder existing values** — append new values only if ever required.

### `EffectiveProjectStatus` — computed display status

Not stored. Values and display order for summary tiles and card sorting:

1. `Behind` — “Behind”
2. `Ongoing` — “Ongoing”
3. `NotStarted` — “Not started”
4. `Paused` — “Paused”
5. `Done` — “Done”

### `TaskPriority` — stored task priority

| Name | Stored value | Display label |
|---|---:|---|
| `None` | 0 | (not displayed) |
| `Low` | 1 | Low |
| `Medium` | 2 | Medium |
| `High` | 3 | High |

Priority is displayed as a label when not `None`. It is not used for sorting in v1.

## 4. Derived rules

### Effective project status

Computed from the stored manual status, `ProposedEndDate`, and today's local date. It is never saved and never accepted from a form.

| Manual status | Proposed end date | Condition | Effective status |
|---|---|---|---|
| Done | any | any | **Done** |
| Paused | any | any | **Paused** |
| Not started | none | — | **Not started** |
| Ongoing | none | — | **Ongoing** |
| Not started or Ongoing | set | today ≤ proposed end date | the manual status |
| Not started or Ongoing | set | today > proposed end date | **Behind** |

Clarifications:

- The boundary is strict: if the proposed end date is today, the project is **not** Behind; it becomes Behind the following day.
- Paused and Done always take precedence. A paused or completed project never displays Behind, even if its end date has passed.
- With no proposed end date, a project can never be Behind.
- The manual status stays unchanged while a project displays Behind. Extending the end date to today or later, pausing the project, or completing it removes Behind immediately on the next load; reverting can bring it back.
- Effective status is recalculated from the local date whenever the dashboard or project page loads/refreshes, and whenever displayed data is reloaded. No background job or live midnight timer is required in v1.
- Summary counts use effective status, e.g. a Not started project past its end date counts only under Behind.

Reference implementation shape: a pure function taking `(ProjectStatus status, DateOnly? proposedEndDate, DateOnly today)` and returning `EffectiveProjectStatus`.

### Progress

- **Project completed count:** number of tasks with `ProjectId == project.Id` and `IsDone == true`.
- **Project total count:** number of tasks with `ProjectId == project.Id`, including tasks with and without a phase.
- Task completion affects only its owning project; moving a task to another project or to independent changes both projects' live progress.
- Independent tasks (`ProjectId == null`) are **never** included in any project's progress.
- When total is zero, display “No tasks yet” (not 0%). Otherwise display completed/total and a proportional progress bar; handle the zero-total case before dividing.
- Progress is derived from tasks on read; there is no stored progress column.

## 5. Ordering rules

All orderings are deterministic. No manual reordering exists in v1.

### Dashboard project cards

1. Effective status rank: **Behind → Ongoing → Not started → Paused → Done**.
2. Then `ProposedEndDate` ascending (soonest first); projects without a proposed end date come after projects with one.
3. Then `Name` ascending, case-insensitive.
4. Then `Id` ascending as a final tie-breaker.

### Phases on the project page

- `CreatedAt` ascending, then `Id` ascending. This is **creation order**; editing a phase does not reorder it.

### Tasks in every list

Applies to tasks inside a phase, unphased project tasks, and independent tasks.

- **Open tasks first:** `DueDate` ascending with tasks that have no due date after tasks that do (nulls last); then `CreatedAt` ascending, then `Id` ascending.
- **Completed tasks:** hidden by default behind a “Show completed” toggle. When shown, completed tasks appear after open tasks, ordered by the same due-date-then-creation rule.
- Toggling a task done updates membership of the open/completed groups immediately.

## 6. Validation rules

Validation is enforced by service operations; form validation mirrors it for user experience. All violations produce a clear, user-facing message and save nothing.

| Area | Rule |
|---|---|
| Project name | Required; trimmed; must not be blank. |
| Project description | Optional; trimmed; whitespace becomes `null`. |
| Project manual status | Must be one of the four stored values. `Behind` and undefined values are rejected. Default is `Not started`. |
| Project start date | Optional. The create form pre-fills today's local date, but the user may clear or change it. |
| Project proposed end date | Optional. When both start and proposed end dates are set, proposed end date must be on or after start date. |
| Phase name | Required; trimmed; must not be blank. |
| Phase project | The `ProjectId` must refer to an existing project. |
| Phase uniqueness | Duplicate phase names in the same project are allowed. |
| Task title | Required; trimmed; must not be blank. |
| Task notes | Optional; trimmed; whitespace becomes `null`. |
| Task priority | Must be a defined `TaskPriority` value. Default `None`. |
| Task done state | Boolean; default `false`. |
| Task due date | Optional; date-only. |
| Task project | Optional; if set, must refer to an existing project. |
| Task phase | Optional. If set, a project is required, both records must exist, and the phase's `ProjectId` must equal the task's `ProjectId`. |
| Independent task | Must have neither `ProjectId` nor `PhaseId`. |
| Task placement consistency | A task may never reference a phase that belongs to another project, even if invalid input bypasses the UI. |
| Project change | When a task's project is changed or cleared and no valid phase for the new project is supplied, its phase is cleared. |

Examples of valid combinations:

| ProjectId | PhaseId | Meaning |
|---|---|---|
| `null` | `null` | Independent task |
| set | `null` | Unphased task owned by that project |
| set | set, matching project | Task in that phase |
| `null` | set | Invalid |
| set to A | set to phase of B | Invalid |

Services also reject attempts to update or delete a project, phase, or task that does not exist, with a clear outcome for the caller.

## 7. Deletion and cascades

| Action | Confirmation must show | Rows removed | Rows untouched |
|---|---|---|---|
| Delete task | Task title | That task only | Everything else |
| Delete phase | Phase name and number of tasks inside that phase | Phase and all tasks with `PhaseId == phase.Id` | Project, unphased project tasks, other phases and their tasks, independent tasks |
| Delete project | Project name, number of phases, and number of tasks owned by the project | Project, all its phases, and all tasks with `ProjectId == project.Id` (phased and unphased) | Independent tasks; all other projects and their phases/tasks |

Counting rules:

- Phase task count = count of tasks with `PhaseId == phase.Id`.
- Project phase count = count of phases with `ProjectId == project.Id`.
- Project task count = count of tasks with `ProjectId == project.Id` (already includes tasks inside the project's phases; do not add phase task counts again).
- Counts are read from the database at confirmation time so they reflect actual rows. The delete operation then removes those rows.
- A user must explicitly confirm before any delete. Cancelling changes nothing.

Relational configuration (planned):

- `Phase.Project` — required relationship, `DeleteBehavior.Cascade`.
- `TaskItem.Project` — optional relationship, explicit `DeleteBehavior.Cascade` so deleting a project removes its tasks while independent tasks have no project to trigger.
- `TaskItem.Phase` — optional relationship, explicit `DeleteBehavior.Cascade`.
- SQLite foreign keys are enforced. Service tests must verify the effective results, including when a task has both `ProjectId` and `PhaseId` set for the same project.

There are no soft deletes, archives, or undo in v1.

## 8. SQLite and persistence notes

- One local database file: `App_Data/devtracker.db` under the web project's content root. SQLite sidecar files (`-wal`, `-shm`, `-journal`) use the same base name and are ignored by git along with the database.
- EF Core migrations are committed and applied at startup. The database file is created automatically on first run after migrations.
- Business dates use `DateOnly` and are compared as date-only values. Timestamps are UTC for internal ordering/audit; only dates are shown in the UI.
- Effective status and progress are computed in code; the database stores only source values.
- No concurrency tokens, row versions, or multi-user isolation exist. The app is intentionally single-user/local.
- Tests use the SQLite provider with a shared open in-memory connection so foreign keys, cascades, and query behavior match the real database.
- The `InitialCreate` migration creates `Projects`, `Phases`, and `Tasks` with integer enum columns, date-only text columns, cascading foreign keys, and indexes on `Phases(ProjectId, CreatedAt)`, `Tasks(ProjectId)`, and `Tasks(PhaseId)`.
