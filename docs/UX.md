# UX Specification

This document defines the required screens, content, ordering, and interactions for Hub v1, plus the approved post-v1 light/dark theme and visual-refresh behavior in [Section 9](#9-theme-and-appearance-post-v1) and the Hub branding in [PROJECT.md Section 11.2](../PROJECT.md#112-hub-branding-approved-and-implemented-2-january-2027). Rules about status, progress, validation, and deletion are defined in [DATA_MODEL.md](DATA_MODEL.md) and are not repeated here except where they affect the UI.

## 1. Principles

- **Dashboard first:** opening the app answers “what projects do I have and what state are they in?”
- **Low-friction capture:** any task can be captured from the dashboard with only a title.
- **Text, not just color:** status and priority are always readable as words or labels.
- **Few choices on screen:** no search, filters, charts, sort controls, drag-and-drop, or bulk actions.
- **Explicit destructive actions:** every delete requires confirmation and states what else will be removed.
- **Simple implementation:** inline panels, expandable forms, or straightforward dedicated form views are all acceptable; JavaScript-dependent modal libraries are not needed.

## 2. Routes

| Route | Screen |
|---|---|
| `/` | Dashboard |
| `/projects/{ProjectId:int}` | Project page |

There is no separate Tasks page. Task management happens on the dashboard (quick-add and Independent tasks panel) and on project pages. Project create/edit forms and task forms may be inline panels, expandable sections, or simple views opened from these screens.

## 3. Dashboard (`/`)

Sections appear in this top-to-bottom order:

1. Page header with title and **New project** action.
2. Status summary.
3. Quick-add task form.
4. Independent tasks panel.
5. Project cards (or the no-projects empty state).

### 3.1 Header and New project

- The header contains the app/page title and a clearly visible **New project** button.
- **New project** opens the project form in create mode (see [Project forms](#42-project-forms)).

### 3.2 Status summary

- Five count tiles, always present, in this fixed order: **Behind**, **Ongoing**, **Not started**, **Paused**, **Done**.
- Each count is the number of projects whose **effective status** is that value. Zero is shown as `0`.
- Counts use the same data as the project cards. A project counts in exactly one tile.
- Tiles are informational only; they are not filters and are not clickable.

### 3.3 Quick-add task form

A compact form for capturing one task without opening the full task form.

**Controls**

| Control | Behavior |
|---|---|
| Title input | Required. Labeled input; placeholder may be “Add a task…”. Receives focus when the page is ready and again after each successful add. Pressing Enter submits the form. |
| Project select | Optional. Default option **No project**. Lists existing projects by name. |
| Phase select | Default option **No phase**. Disabled until a project other than **No project** is selected. When enabled, lists only phases belonging to the selected project. If that project has no phases, only **No phase** is available. |
| Add button | Submits the form. Disabled while a save is in progress. |

**Interaction rules**

- Changing the project resets the phase selection to **No phase**. Clearing the project back to **No project** clears and disables the phase select.
- Submitting with a blank/whitespace-only title shows a validation message, saves nothing, and keeps all current inputs. Focus stays on or returns to the title input.
- On success, the task is created with:
  - `IsDone = false`
  - `Notes = null`
  - `DueDate = null`
  - `Priority = None`
  - the selected project, or no project if **No project** is selected
  - the selected phase, only when a project and one of its phases are selected
- Placement follows directly from the selection:
  - no project → independent task (appears in the Independent tasks panel after reload);
  - project, no phase → unphased project task (updates that project's progress and appears on its project page);
  - project and phase → phase task (updates that project's progress and appears in that phase on its project page).
- After success, the form resets completely: title empty, project back to **No project**, phase back to **No phase** and disabled, focus returns to the title input. The dashboard's project data, counts, and Independent tasks panel refresh.
- If the save fails, show an error message near the form and preserve everything the user entered.

### 3.4 Independent tasks panel

Shows tasks that have neither a project nor a phase.

**Header and toggle**

- The panel has a heading such as “Independent tasks” and a **Show completed** toggle/checkbox, off by default whenever the page loads.
- Completed independent tasks are hidden unless **Show completed** is on.

**Task rows**

Each row contains:

- Done checkbox (toggles completion immediately).
- Task title.
- Priority label when priority is not `None` (Low, Medium, High).
- Due date when set, shown as a date without a time.
- **Edit** action.
- **Delete** action.

**Behavior**

- Ordering follows [DATA_MODEL.md](DATA_MODEL.md#5-ordering-rules): open tasks first by due date (no due date last), then creation order; completed tasks follow the same rule and appear after open tasks when shown.
- Checking the box saves immediately. The task moves to the completed group; if **Show completed** is off, it leaves the visible list.
- Unchecking a completed task (when visible) moves it back to open.
- **Edit** opens the full task form (see [Task form](#52-task-form)). Saving with a project selected moves the task out of this panel. Saving with no project leaves it here.
- **Delete** opens a confirmation. On confirm, the task is removed and the panel refreshes.
- If the toggle/save fails, show an error and do not leave a stale visual state.

**Empty states**

- No independent tasks exist: show a clear message such as “No independent tasks yet.”
- Independent tasks exist but all are completed and **Show completed** is off: show a message such as “No open independent tasks. Turn on Show completed to see completed tasks.”

### 3.5 Project cards

Each project is represented by one clickable card/link that navigates to `/projects/{ProjectId}`. The card has no edit/delete buttons.

**Required card content**

- Project **name**.
- **Description**, if present.
- **Effective status** badge with text: Behind, Ongoing, Not started, Paused, or Done.
- **Start date**, or “No start date” when unset.
- **Proposed end date**, or “No end date” when unset.
- **Progress**:
  - when the project has tasks: a progress bar plus text “X of Y tasks done” (completed count / total project tasks, including phased and unphased tasks);
  - when it has zero tasks: “No tasks yet” (with an empty bar or equivalent non-misleading indicator).

**Ordering**

Cards are ordered exactly as specified in [DATA_MODEL.md](DATA_MODEL.md#5-ordering-rules):

1. Effective status: Behind → Ongoing → Not started → Paused → Done.
2. Earliest proposed end date first; no end date after dated projects.
3. Name, case-insensitive.
4. Id.

**Empty state**

When there are no projects, show a clear message such as “No projects yet. Create your first project to get started.” The **New project** action remains visible in the header.

## 4. Project page (`/projects/{ProjectId}`)

Sections appear in this order:

1. Back link and project header.
2. Phases section.
3. Unphased tasks section.

### 4.1 Header

- A **Back to dashboard** link.
- Project **name** and **description** (if present).
- **Effective status** badge.
- When the displayed status is Behind, a short explanatory note, e.g.: “Shown as Behind because the proposed end date (15 Jan 2027) has passed.”
- **Start date** (or “No start date”) and **proposed end date** (or “No end date”).
- Overall **progress** using the same rule and presentation as project cards: progress bar plus “X of Y tasks done”, or “No tasks yet” when there are zero project tasks.
- **Edit project** and **Delete project** actions.

Deleting the project opens the confirmation described in [Section 6](#6-delete-confirmations). On confirmed delete, navigate to the dashboard. Cancelling leaves everything unchanged.

### 4.2 Project forms

Used for both creating and editing a project, either inline or on a simple form view.

**Fields**

| Field | Create default | Notes |
|---|---|---|
| Name | empty | Required. |
| Description | empty | Optional, multiline-capable. |
| Status | Not started | Select with exactly: Not started, Ongoing, Paused, Done. Behind is never an option. |
| Start date | today's local date | Optional; can be changed or cleared. |
| Proposed end date | empty | Optional. Must be on or after start date when both are set. |

- **Save** validates and persists. **Cancel** discards changes and returns to the screen the form was opened from.
- If the project is currently displayed as Behind, the edit form still shows its underlying manual status plus a brief note that Behind is derived from the end date.
- Validation failures show messages next to the fields (or in the form) and preserve all entered values. Saving is disabled while in progress.

### 4.3 Phases section

- Has an **Add phase** action.
- Phases are displayed in creation order (oldest first) and never reordered in v1.
- Each phase is shown as its own section containing:
  - Phase name.
  - **Edit** and **Delete** actions.
  - An **Add task** action that opens the task form with the current project and this phase preselected.
  - The phase's task list (see [Section 5](#5-task-lists-and-forms)).
- Empty project (no phases): show “No phases yet.” plus the Add phase action.
- Empty phase (no tasks): show “No tasks in this phase.” plus the Add task action.

**Phase form**

- Single required **Name** field.
- **Save** and **Cancel** actions. Saving renames the phase in place and keeps its creation-order position. Cancelling makes no change.
- Blank names show validation and preserve the entered value.

**Deleting a phase**

Opens a confirmation that includes the phase name and the current number of tasks inside that phase. Confirming removes the phase and those tasks only, then refreshes the project page. Unphased tasks, other phases, and independent tasks are unaffected.

### 4.4 Unphased tasks section

- Always present on the project page, even when empty.
- Lists project tasks that have this project and **no phase**.
- Has an **Add task** action that opens the task form with this project preselected and no phase preselected.
- Uses the same task rows, ordering, and completed toggle behavior as phase task lists.
- Empty message: “No unphased tasks.”
- Tasks in this section count toward the project's overall progress.

### 4.5 Missing project

If the route's project ID does not exist, show a friendly not-found message and a link back to the dashboard. Do not show a crash page.

## 5. Task lists and forms

### 5.1 Task lists

The same task-row behavior is used for phase tasks, unphased project tasks, and independent tasks.

**Ordering and completed visibility**

- Follow [DATA_MODEL.md](DATA_MODEL.md#5-ordering-rules).
- Each list (each phase list, the unphased list, and the Independent tasks panel) has its own **Show completed** toggle, off by default when the page loads.
- Completed tasks are hidden unless the toggle is on. When shown, they come after open tasks, visually marked as completed (e.g., checked box and muted/struck-through title).

**Task row contents and actions**

- Done checkbox. Checking/unchecking saves immediately; the list and project progress refresh.
- Title.
- Priority label when not `None`.
- Due date when set.
- **Edit** and **Delete** actions.

**Empty list messages**

- A phase with no tasks: “No tasks in this phase.”
- A project with no unphased tasks: “No unphased tasks.”
- When completed tasks exist but are hidden, the toggle remains visible so they can be revealed. Showing a short hint or count next to **Show completed** is optional.

### 5.2 Task form

A full form used to create or edit any task from the dashboard independent panel or a project page. Quick-add remains the separate title-only shortcut on the dashboard.

**Fields**

| Field | New-task default | Rules / behavior |
|---|---|---|
| Title | empty | Required. |
| Notes | empty | Optional, multiline-capable. |
| Project | No project, unless preselected from a project page | Optional select listing all projects. |
| Phase | No phase, plus preselected phase when launched from a phase | Disabled until a project is selected. Lists only phases of the selected project; default **No phase**. Selecting/changing the project resets phase to **No phase**. |
| Due date | empty | Optional date picker/date input. |
| Priority | None | Options: None, Low, Medium, High. |
| Done | unchecked for new tasks | Checkbox; may also be changed from the task row. |

**Preselection when opened from a project page**

- **Add task** in a phase section preselects that project and phase.
- **Add task** in the Unphased tasks section preselects that project and **No phase**.
- **Edit** from any task row loads that task's current values. Changing its project/phase here can move it between independent, unphased, and phase placement.

**Actions and validation**

- **Save** validates and saves; **Cancel** discards changes.
- A phase can never be saved with **No project** or with a phase from another project. The dependent phase select prevents this in normal use and the service rejects it if bypassed.
- Blank title, invalid dates or values, and service failures show clear messages and preserve all entered values.
- Saving is disabled while the request is in progress. After success, reload the affected lists, progress, status counts, and card ordering.
- On successful move out of the Independent tasks panel, the task disappears from that panel. On saving a project task, the project page reflects any move immediately.

## 6. Delete confirmations

Every delete uses an explicit confirmation step (inline confirmation, simple modal-free panel, or a basic dialog). It must not delete on first click without confirmation.

Each confirmation has a **Cancel** action and a confirm action labeled **Delete**. Cancelling makes no change. While deleting, the confirm button is disabled.

Required message content:

| Item | Confirmation must include |
|---|---|
| Task | The task title, e.g. `Delete task “Write tests”?` |
| Phase | The phase name and count of tasks inside it, e.g. `Delete phase “Build” and its 3 tasks?` (use singular/plural correctly; 0 tasks is fine) |
| Project | Project name, number of phases, and number of tasks owned by the project, e.g. `Delete project “Tracker”? This will also delete 2 phases and 9 tasks.` Independent tasks are not counted and are not deleted. |

If the delete fails, show an error and keep the current data visible.

## 7. Loading, feedback, and errors

- While initial page data is loading, show a lightweight loading indicator/text instead of flashing an empty state.
- While any create/update/delete/toggle is in progress, prevent duplicate submissions for that action (disabled button or row control).
- Validation and service errors are shown in or near the form/section that triggered them. User-entered values and selections are preserved.
- Successful mutations refresh the data that drives counts, ordering, progress, empty states, and toggles. No manual browser refresh should be required.
- Dates are displayed date-only, without times or time zones.

## 8. Accessibility and layout

- Use semantic headings and real `<button>` / link elements.
- Every input has a visible or programmatically associated label. Validation messages are associated with their fields where practical.
- All actions are keyboard reachable. Quick-add focus behavior in [Section 3.3](#33-quick-add-task-form) is required. The theme toggle has a visible focus indicator and an accessible name that states its action; its icons are hidden from assistive technology.
- Status badges always include the status word; priority labels always include the priority word. Do not rely on color alone.
- Text, controls, badges, alerts, validation messages, and focus indicators remain readable in both light and dark themes. Interactive elements show a visible focus indicator when focused by keyboard.
- Use a simple, readable layout that works at typical desktop widths (the app is used from a desktop browser). A single-column layout at narrower widths is acceptable; a dedicated mobile design is not required.
- Use Bootstrap components/classes and minimal custom CSS. Avoid low-contrast text and overly tiny controls. Under `prefers-reduced-motion`, hover lifts and key control transitions are disabled.

## 9. Theme and appearance (post-v1)

Light and dark mode apply across both the dashboard and project pages, including navigation, forms, cards, badges, alerts, dialogs, and error states. This is browser-local appearance state; it does not change Hub data, rules, or stored records.

**Visual design (post-v1)**

- **Direction:** clean and refined — a soft neutral canvas with a subtle top glow, crisp elevated cards, a restrained indigo/blue accent, subtle semantic status tones, and comfortable spacing. Screen structure, section order, labels, and interactions are unchanged.
- **Design tokens:** `wwwroot/app.css` defines light and dark `--tracker-*` tokens (canvas, surfaces, borders, text, accent, focus, semantic status tones, danger, shadows) and maps them into Bootstrap variables such as `--bs-body-bg`, `--bs-secondary-color`, `--bs-link-color`, `--bs-primary`, and form validation colors. Bootstrap theme-aware markup and the `--tracker-*` names remain in place.
- **Typography:** system-first font stack (`"Ubuntu Sans", "Segoe UI", Roboto, "Helvetica Neue", Arial, "Noto Sans", sans-serif`), with no external fonts or font requests. Page titles use a larger responsive scale; section/phase/form headings use compact weights and tighter letter spacing.
- **Header and navigation:** a sticky, translucent theme-aware header contains the Hub brand mark (decorative indigo tile with an inline SVG), the Dashboard navigation pill with an active highlight, and the compact theme toggle.
- **Dashboard:** page header with **New project**; left-aligned status count tiles with semantic left accent bars and soft tints; quick-add in an accented surface; Independent tasks panel; project cards with hover elevation, status badges with text plus a decorative dot, date row, and rounded progress bar.
- **Project page:** back link, project header, three-column summary card for dates and progress (single column on narrow widths), phase cards, an unphased-tasks card, inline form panels, and styled empty states. NotFound, missing-project, and loading states use the same card/typography treatment with existing text.
- **Badges and priority:** soft semantic pills with borders for statuses and task priorities; text always labels the state, and dots/bars are decorative.
- **Motion:** subtle hover lift and transitions for cards/buttons/progress, disabled under `prefers-reduced-motion`.
- **Theme-aware components:** status badges, progress bars, forms, validation, alerts, delete confirmations, the reconnect modal, and Blazor error UI use tokens/Bootstrap variables so both themes stay readable. Decorative inline SVG icons are `aria-hidden`.

**Theme toggle**

- One theme toggle appears in the main navigation on every page.
- It is a real `<button>` reachable by keyboard and pointer. Its accessible name states the action: **Dark mode** when the app is light (a moon icon may accompany it) and **Light mode** when the app is dark (a sun icon may accompany it). Icons are decorative (`aria-hidden`).
- Activating the toggle switches immediately between light and dark, updates the button label/icon, and saves the choice as an explicit preference.

**Default and persistence**

- On first use, when no explicit preference is saved in the browser, the app follows the system/browser `prefers-color-scheme` preference (light if unavailable). If the OS preference changes while the app is open and no explicit choice has been saved, the app follows the change live.
- After the user chooses a theme with the toggle, that explicit `light` or `dark` choice is stored in browser `localStorage` under `dev-project-tracker-theme`. It overrides the OS preference and survives reloads, client-side navigation, and app restarts.
- Clearing site data (or using a fresh browser profile) removes the explicit choice and returns to following the OS preference.
- If `localStorage` is unavailable, the toggle still changes the theme for the current page, but the choice cannot persist.
- The selected theme is applied before stylesheets load and before first paint, so a dark-mode user does not see a flash of the light theme on initial load.
- No server-side preference, account sync, settings page, or themes beyond light and dark are added.

**Implementation constraints**

- Use Bootstrap 5.3 color modes (`data-bs-theme` on `<html>`) and its theme-aware CSS variables. Custom colours are defined as light/dark `--tracker-*` tokens and mapped into Bootstrap variables rather than hard-coded for light.
- Use theme-aware component classes and Bootstrap variables/tokens instead of `bg-white`, `bg-light`, `text-dark`, or other light-only backgrounds or text colours.
- Both themes must remain readable and free of browser console/page errors or horizontal overflow at supported desktop widths, including narrow single-column layouts.

## 10. Explicitly excluded interactions

Outside the single light/dark toggle described in [Section 9](#9-theme-and-appearance-post-v1), the following must not appear: search boxes, status filters, sort menus, drag handles, bulk selection, charts, analytics widgets, calendar views, reminder controls, task overdue highlighting, import/export buttons, settings pages, account menus, or additional theme controls.
