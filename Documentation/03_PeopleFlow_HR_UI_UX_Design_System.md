# PeopleFlow HR — UI/UX, Visual Design & Interaction Specification

> **Document:** UI/UX Design System  
> **Version:** 1.0  
> **Status:** Visual direction and interaction rules for design/implementation  
> **Platforms:** Blazor Web (HR/Managers/Admins) + .NET MAUI (Employees only)  
> **Last consolidated:** 30 November 2026
> **Theme and motion source of truth:** `04_PeopleFlow_HR_Theme_Styles_and_Animations.md` (canonical Light/Dark palettes, component tokens, and detailed animation catalogue).

---

## 1. Design Direction

### 1.1 Product personality

PeopleFlow HR should feel:

- Professional and trustworthy.
- Modern and clean, without looking playful or overly decorative.
- Fast for repetitive HR work.
- Clear when data is incomplete, conflicting, or awaiting approval.
- Calm when displaying sensitive employee information.
- Consistent across Arabic and English.

The interface should prioritize information hierarchy and task completion over decoration. Animations should clarify state changes, not slow the user down.

### 1.2 Core UX principles

1. **Task-first:** the user should reach common HR actions quickly.
2. **Bulk-first where appropriate:** large imports and batch operations should not force one-record-at-a-time workflows.
3. **Review before commit:** make the impact of an import or bulk edit visible before saving official records.
4. **Explain conflicts:** show why a record is flagged, not only a red warning icon.
5. **Protect against mistakes:** confirm destructive or high-impact operations, but do not ask for confirmation on every small action.
6. **Traceability:** expose source, actor, date, and change history in context.
7. **Consistent states:** loading, empty, error, success, partial success, and permission-denied states must be designed for every workflow.
8. **Accessible by default:** keyboard navigation, focus states, readable contrast, labels, and reduced-motion support.

---

## 2. Visual Identity

### 2.1 Suggested color system

Use a restrained enterprise palette. The values below describe the initial direction only. The canonical complete Light/Dark palette, semantic tokens, CSS variables, and component states are defined in `04_PeopleFlow_HR_Theme_Styles_and_Animations.md`; use that document for implementation.

| Token | Suggested value | Usage |
|---|---|---|
| `Brand-900` | `#17324D` | Primary navigation / dark brand surfaces |
| `Brand-700` | `#24577A` | Main brand actions and links |
| `Accent-600` | `#0F8B83` | Positive/primary accent, selected states |
| `Canvas` | `#F5F7FA` | Main page background |
| `Surface` | `#FFFFFF` | Cards, panels, tables |
| `Text-Primary` | `#182230` | Main text |
| `Text-Secondary` | `#657386` | Secondary labels |
| `Border` | `#E3E8EF` | Dividers and outlines |
| `Success` | `#16845B` | Confirmed/success states |
| `Warning` | `#B7791F` | Needs review / caution |
| `Danger` | `#C2413B` | Rejection / destructive / error |
| `Info` | `#2563A6` | Informational state |

Avoid using color as the only signal. Pair status color with text and/or icon. Red should not be used for normal pending items. Do not use large bright badges everywhere.

### 2.2 Typography

Suggested type choices:

- Arabic: **Cairo** or **IBM Plex Sans Arabic**.
- English: **Inter** or a system sans-serif fallback.

Typography scale:

| Element | Desktop | Mobile |
|---|---:|---:|
| Page title | 26–30 px | 22–26 px |
| Section heading | 18–22 px | 17–20 px |
| Card title | 15–17 px | 15–16 px |
| Body | 14–16 px | 14–16 px |
| Table content | 13–14 px | 13–14 px |
| Helper/caption | 12–13 px | 12–13 px |

Use a consistent line height. Arabic text often needs slightly more vertical room than Latin text. Avoid dense paragraphs in dashboards; use short labels and explanatory help text.

### 2.3 Spacing, radius, and elevation

- Base spacing unit: 4 px.
- Common gaps: 8, 12, 16, 24, 32 px.
- Cards: 10–14 px corner radius.
- Inputs: 8–10 px radius.
- Buttons: 8–10 px radius.
- Use subtle borders before heavy shadows.
- Keep shadows reserved for overlays, menus, and raised dialogs.

### 2.4 Icons

Use one consistent icon library (Lucide-style outline icons or the platform's standard icon set). Use familiar icons consistently: user, users, building, calendar, clock, file, upload, download, shield, history, alert, check, search, filter, settings.

Do not mix emoji into the main administrative interface. Emoji may be used sparingly in empty states only if it matches the brand tone.

---

## 3. Layout System

### 3.1 Web shell

Desktop layout:

- Sidebar navigation.
- Top bar with company switcher (only for authorized users), global search, notifications, help, and user menu.
- Main content area with page title, breadcrumb, primary action, filters, and content.
- Optional right-side details drawer for contextual information.

For Arabic RTL, mirror the navigation and alignment: sidebar on the right, content flow right-to-left, and directional icons adjusted where appropriate. Do not simply right-align English layouts; ensure the whole layout direction is correctly applied.

### 3.2 Responsive behavior

| Width | Layout behavior |
|---|---|
| 1440 px and above | Full sidebar, wide tables, multi-column dashboard |
| 1024–1439 px | Compact sidebar, fewer dashboard columns |
| 768–1023 px | Collapsible navigation, table horizontal scroll or card fallback |
| Below 768 px | Mobile-friendly web layout; filters in bottom sheet/drawer |

The MAUI app has its own simplified navigation, not a compressed copy of the HR desktop sidebar.

### 3.3 Content width

- Use a maximum readable content width for forms and detail pages.
- Allow tables and analytical dashboards to use wider space.
- Avoid stretching a narrow form across an ultrawide screen.
- Use sticky table headers for long lists where helpful.

---

## 4. Navigation and Information Architecture

### 4.1 Web sidebar groups

```text
Dashboard

Core HR
  Employees
  Departments
  Branches
  Job Positions
  Organization Structure
  Contracts

Onboarding
  Onboarding Batches
  New Onboarding

Data Import
  Import Batches
  New Import
  Mapping Templates

Attendance
  Attendance Overview
  Import Attendance
  Review Exceptions
  Shifts & Schedules
  Reports

Leave Management
  Requests
  Leave Types
  Policies
  Balances

Performance
  Review Cycles
  Goals
  Reviews

Reports

Audit & Monitoring
  Activity History
  Import / Export History
  Security Events
  Manager Review Queue

Settings
```

Navigation items must be filtered by permissions, but API authorization remains mandatory.

### 4.2 Employee mobile navigation

Use a bottom navigation bar with four or five main tabs:

- Home
- My Attendance
- My Leaves
- My Profile
- More / Notifications

Do not include administrative menus in the employee app.

---

## 5. Dashboard Design

### 5.1 HR dashboard

Recommended sections:

1. Page heading: `Good morning` / localized greeting and active company context.
2. KPI cards: total employees, active employees, pending leave requests, attendance exceptions, unresolved import issues.
3. Operational tasks: batches awaiting review, missing attendance data, leave requests awaiting action.
4. Charts: employees by department, attendance trend, leave distribution.
5. Recent activity: last changes performed by HR.

KPI cards should link to the filtered list behind the metric. Do not show too many charts on the first screen.

### 5.2 Manager oversight dashboard

The manager's main value is the activity and exception view.

Top filters:
- Date range.
- HR user.
- Action type.
- Module.
- Employee.
- Review status.

Summary cards:
- New employee records.
- Employee updates.
- Attendance corrections.
- Import batches.
- Exports.
- Flagged events.

Main table:
- Time.
- Actor.
- Module/entity.
- Action.
- Affected employee/record.
- Risk indicator (when rule-based alert exists).
- Review status.

Provide a clear distinction between `unreviewed`, `reviewed`, `flagged`, `correction requested`, and `resolved`. A flagged event is an invitation to inspect, not proof of misconduct.

---

## 6. Core HR Screen Patterns

### 6.1 Employee list

Header:
- Title and employee count.
- Primary `Add Employee` action.
- `Bulk Import` action.
- Search field.
- Filters for department, branch, status, and employment type.

Table columns:
- Employee code.
- Name.
- Department.
- Job position.
- Branch.
- Hire date.
- Status.
- Row action menu.

Interactions:
- Row click opens employee profile.
- Checkbox enables a bulk action toolbar.
- Bulk archive must show a preview of selected employees and consequences.
- Export is shown only when the user has export permission.

### 6.2 Employee profile

Use tabs or a vertical section navigator:

- Overview.
- Personal Information.
- Employment.
- Documents.
- Attendance.
- Leave.
- Performance (when available).
- History / Audit.

Display sensitive fields masked by default. Reveal actions should require permission and may create a sensitive-data access event.

### 6.3 Employee edit form

Group fields into:

1. Personal details.
2. Contact details.
3. Employment details.
4. Organization and manager.
5. Schedule and leave policy.
6. Documents.

Show a compact change summary before save for high-impact edits. Do not force a second manager approval; the change is recorded and exposed to the oversight dashboard after commit.

---

## 7. Smart Data Import UX

This is a signature workflow and deserves the most careful design.

### 7.1 Multi-step import wizard

Use a clear stepper:

1. **Choose purpose** — Employee onboarding, employee update, attendance, or another supported import.
2. **Upload files** — drag/drop and file picker; show file count, size, and supported formats.
3. **Security scan** — visible scanning state; rejected files have a clear reason.
4. **Map columns** — preview source columns and suggested PeopleFlow fields.
5. **Process and match** — show progress and processing status.
6. **Review data** — row status filters and field-level source decisions.
7. **Preview commit** — counts and impact summary.
8. **Commit** — HR confirms the operation.
9. **Result** — accepted/rejected/skipped/unresolved counts and downloadable error report.

### 7.2 Upload area

- Large drop zone with concise supported file types.
- Show that files are private and scanned before processing.
- Do not display a false `Safe` result until the security scan completes.
- Provide remove/replace before processing.
- For ZIP files, show archive limits and number of files discovered after inspection.

### 7.3 Column mapping screen

Use a two-column mapping table:

| Source column | Suggested target | Preview | Mapping status |
|---|---|---|---|

Allow HR to choose another target field or mark the column as ignored. Display a sample of real rows, masked where necessary. Save mapping templates for future files.

### 7.4 Import review table

Filters:
- All.
- Valid.
- Possible duplicate.
- Conflict.
- Missing information.
- Rejected.
- Ready to approve.

Row layout:
- Person/draft identifier.
- Key identity fields.
- Issue badges with text.
- Sources count.
- Current decision.
- Review action.

Bulk approve only eligible records. Keep conflicted or unresolved rows out of the commit set.

### 7.5 Field source comparison

For each draft, show a comparison matrix with one row per target field and one column/card per source. Each source value must show its provenance (file, sheet/row, page, or form response reference).

Controls:
- Select this source.
- Enter corrected value.
- Mark as not provided.
- Open source preview where safe.

The selected source and actor are visibly recorded. The interface must not imply that the chosen source is automatically authentic; it is the source HR chose for the official record.

### 7.6 Duplicate resolution

Use a side-by-side comparison:

- Incoming draft.
- Possible existing employee.
- Match signals (identity reference match, phone match, email match, date of birth match, name similarity).
- Conflicting values.

Decision actions:
- This is an existing employee.
- This is a new employee.
- Not a duplicate.
- Needs investigation.

Do not present a single similarity score as a definitive identity verdict. Explain which fields match and which conflict. Mask sensitive identifiers.

### 7.7 Commit preview

Before the final HR action, show:
- New employees to create.
- Existing employee records to update.
- Fields that will change.
- Rows skipped/rejected.
- Unresolved rows excluded.
- Source batch reference.

The main action should explicitly say `Commit approved records`, not a vague `Continue`.

---

## 8. Attendance UX

### 8.1 Attendance overview

Show current selected period and status:
- Draft/imported.
- Processing.
- Needs HR review.
- Ready to finalize.
- Finalized.

Summary cards:
- Total matched events.
- Employees with complete records.
- Missing punches.
- Possible duplicates.
- Unknown employee codes.
- Exceptions awaiting review.

### 8.2 Attendance review table

Columns:
- Employee code/name.
- Work date.
- Scheduled start/end.
- First source event in.
- Last source event out.
- Calculated work duration.
- Late/early values.
- Exception status.
- Review status.

Never show raw source times as if they were verified physical presence. Include a source/device label and whether HR confirmed the result.

### 8.3 Correction interaction

When HR corrects a daily record:
- Show original source event(s).
- Show calculated result.
- Let HR enter a proposed correction.
- Require a reason.
- Preview the effect on the daily record/period.
- Save as a new adjustment event.
- Preserve the original raw attendance event.

### 8.4 Finalization

Finalization should use a confirmation dialog with period, number of employees, unresolved exceptions, and warning if unresolved items remain. Require explicit permission. Reopening a finalized period is a separate action with a reason.

---

## 9. Leave Management UX

### 9.1 HR leave dashboard

Tabs:
- All requests.
- Waiting for approval.
- Approved.
- Rejected.
- Cancelled.

Filters:
- Employee.
- Department.
- Leave type.
- Date range.
- Status.

### 9.2 Employee leave request

Mobile form fields:
- Leave type.
- Start date.
- End date.
- Partial day (if supported).
- Reason.
- Attachment (when required).

Show estimated requested units and available balance before submission, with a note that the request is not approved yet.

### 9.3 Leave status

Show a simple timeline:
- Submitted.
- Waiting for approver.
- Approved/rejected.
- Cancelled/withdrawn if applicable.

Display who acted and when, according to visibility rules.

---

## 10. Employee Mobile UX

### 10.1 Home screen

Keep it simple:
- Greeting and profile avatar/initials.
- Current leave balance summary.
- Next approved leave (if any).
- Recent attendance summary (read-only).
- Quick action: Request Leave.
- Recent notifications.

### 10.2 Profile

Display personal and employment information as read-only. Add a `Request a correction` action rather than inline editing of the official record.

### 10.3 Attendance

Show daily history with clear labels such as:
- Confirmed by HR.
- Under review.
- Missing source record.
- Adjusted by HR.

Do not include a punch button, location permission prompt, or wording that implies the app verifies physical presence.

### 10.4 Mobile navigation and gestures

- Use familiar bottom navigation.
- Support Android system back behavior.
- Avoid hidden swipe-only navigation.
- Keep forms one-column.
- Use native date pickers where practical.
- Make primary actions reachable with one hand.
- Handle poor connectivity with a clear retry state; do not claim an offline request was submitted until the server confirms it.

---

## 11. Animation and Micro-interaction Specification

Animations should provide feedback, not decoration. Keep them short and consistent. The complete timing scale, easing tokens, component-by-component animation catalogue, RTL behavior, and reduced-motion implementation are specified in `04_PeopleFlow_HR_Theme_Styles_and_Animations.md`.

| Interaction | Suggested animation | Duration |
|---|---|---:|
| Button press | Slight scale/opacity feedback | 90–130 ms |
| Card hover (Web) | Subtle elevation/border change | 120–160 ms |
| Page content arrival | Fade + 4–8 px vertical movement | 140–200 ms |
| Dialog open | Fade + slight scale from 0.98 to 1 | 150–190 ms |
| Drawer open | Short slide from correct RTL/LTR edge | 180–220 ms |
| Toast notification | Fade/slide in, then fade out | 160–220 ms |
| Accordion expand | Height + opacity transition | 160–220 ms |
| Stepper progress | Short color/fill transition | 180–240 ms |
| Skeleton loading | Low-contrast shimmer or static pulse | 900–1400 ms loop |
| Import progress | Determinate progress bar when percentage known | Continuous |
| Table row selection | Soft background transition | 100–140 ms |

### 11.1 Motion rules

- No long intro animations on dashboards.
- No parallax or decorative movement in data tables.
- Do not animate every number on every refresh.
- Do not make users wait for an animation to finish before acting.
- Use `prefers-reduced-motion` on Web and an equivalent reduced-motion behavior on mobile.
- Avoid flashing, rapidly pulsing warning badges, or infinite attention-grabbing animations.
- The animation must not hide content or change layout unexpectedly.

### 11.2 Loading behavior

Use skeletons for initial page load where layout is known. Use a small inline progress state for background actions. For long import jobs, use a persistent job-status panel with step labels; do not show a fake percentage if the worker cannot calculate it.

### 11.3 Success and error feedback

- Success toast for completed small actions.
- Persistent batch result page for imports.
- Inline validation close to the field.
- Error summary at the top of long forms.
- Actionable error message with a retry or correction route where possible.
- Do not show raw exception messages or stack traces to end users.

---

## 12. Component Design System

Build reusable components rather than reimplementing patterns on each page.

### 12.1 Common components

- AppShell, Sidebar, TopBar, Breadcrumbs.
- PageHeader, SectionHeader.
- Primary/Secondary/Tertiary buttons.
- SearchInput, FilterBar, DateRangePicker.
- DataTable, Pagination, BulkActionToolbar.
- StatusBadge, Avatar, EmptyState.
- ConfirmDialog, SideDrawer, Tooltip.
- FormField, ValidationMessage, FormSection.
- FileDropzone, FileList, ScanStatus.
- ImportStepper, MappingTable, ConflictPanel.
- FieldSourcePicker, DuplicateComparison.
- AuditTimeline, BeforeAfterDiff, ActorLabel.
- AttendanceExceptionBadge, AttendanceReviewGrid.
- LeaveStatusTimeline, BalanceCard.
- NotificationToast, NotificationCenter.
- SkeletonBlock, ErrorPanel, RetryPanel.

### 12.2 Table design

- Sticky header for long datasets.
- Sorting indicated by icon and label.
- Column visibility preferences for dense HR tables.
- Horizontal overflow is acceptable on smaller Web screens, but keep critical columns visible.
- Use server-side filtering, sorting, and pagination for large data.
- Preserve selected rows across safe filter changes only when behavior is clear.
- Bulk action bar must state the number of selected records.
- Destructive actions must display the exact affected count and scope.

### 12.3 Forms

- One clear primary action per form.
- Keep labels persistent; do not rely only on placeholders.
- Use input masks only when the expected format is stable.
- Provide helper text for sensitive or unusual fields.
- Mark optional fields explicitly where a form is long.
- Group lengthy forms into sections or steps.
- Warn before navigating away if unsaved changes exist.

---

## 13. RTL and Localization

- Set document direction based on active culture (`rtl` for Arabic, `ltr` for English).
- Use logical CSS properties (`margin-inline-start`, `padding-inline-end`) instead of hard-coded left/right rules.
- Mirror navigation, breadcrumbs, drawers, and directional arrows appropriately.
- Do not mirror icons that represent real-world objects or logos.
- Format date, time, numbers, and currency according to company/employee locale and company timezone.
- Store timestamps in UTC; render them in the appropriate company/user timezone.
- Avoid concatenating Arabic and English fragments in a single sentence when a localized resource is available.
- Use resource files for all visible text; do not hard-code strings in Razor/XAML.

---

## 14. Accessibility and Usability

- WCAG-oriented contrast and focus indicators.
- All form controls have accessible labels.
- Keyboard access for tables, menus, dialogs, and import review.
- Focus is trapped and restored correctly in dialogs.
- Error messages are announced accessibly.
- Do not rely on color alone for status.
- Support screen readers for status changes and long-running jobs.
- Ensure touch targets are comfortable on mobile.
- Test Arabic and English layouts at large text sizes.

---

## 15. Suggested Page-Level Design Priorities

### First design sprint

1. HR Dashboard.
2. Employee List.
3. Employee Profile.
4. Employee Create/Edit.
5. New Import Wizard.
6. Field Mapping.
7. Import Review Grid.
8. Duplicate Resolution.
9. Manager Audit Activity.
10. Audit Event Details.

### Second design sprint

1. Attendance Overview.
2. Attendance Import.
3. Attendance Review.
4. Attendance Adjustment.
5. Leave Request Management.
6. Leave Policy and Balance screens.
7. Employee Mobile Home.
8. Mobile Leave Request.

### Later design sprint

Performance, advanced reports, and the remaining settings screens.

---

## 16. UI Quality Checklist

Before marking a page complete, verify:

- [ ] Page title and purpose are obvious.
- [ ] Primary action is easy to find.
- [ ] All controls have labels and validation.
- [ ] Loading, empty, error, success, and permission states exist.
- [ ] Sensitive information is masked by default.
- [ ] Data source is visible where provenance matters.
- [ ] Tables support practical filtering and pagination.
- [ ] Bulk actions show exact impact before commit.
- [ ] RTL and LTR layouts both work.
- [ ] Animations are short and respect reduced-motion settings.
- [ ] Keyboard and screen reader behavior is reasonable.
- [ ] API errors are translated into clear user messages.
- [ ] No UI-only security assumptions exist.

---

## 17. Recommended Design and Prototype Deliverables

- Sitemap and role-based navigation map.
- Low-fidelity wireframes for the 10 highest-priority pages.
- High-fidelity dashboard, employee profile, import wizard, attendance review, and manager audit screens.
- Reusable color, typography, spacing, and component tokens.
- RTL/LTR prototypes.
- Mobile prototype for employee leave request and profile.
- Interaction specification for import review and audit comparison.
- Empty/loading/error/success state designs.

The most important prototype is the **Bulk Employee Import + Field Source Selection + Duplicate Resolution** flow. It represents the product's strongest differentiator and should be tested with realistic sample files before visual details are finalized.
