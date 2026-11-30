---
name: blazor-ui-design-system
description: Build PeopleFlow's responsive Blazor HR and manager web interface using documented design tokens, reusable components, Light/Dark themes and accessible interaction patterns.
---

# Blazor UI and Design System

When present, read:
- `Documentation/03_PeopleFlow_HR_UI_UX_Design_System.md`
- `Documentation/04_PeopleFlow_HR_Theme_Styles_and_Animations.md`

These are the source of truth for colors, typography, spacing, radii, shadows, motion and component behavior. Do not invent another palette or mix component libraries without approval.

## UX principles

- Primary user is HR. Optimize frequent tasks: bulk onboarding, import review, employee search, attendance review and audit investigation.
- Use clear hierarchy, concise labels, helpful empty states and actionable validation.
- Use filterable, sortable and paginated grids for large lists.
- Bulk actions must preview affected records and clearly confirm large/destructive changes.
- Show loading, success, error, empty and permission-denied states.
- Do not communicate status by color alone.
- Keep user filters/context when returning from details where practical.

## PeopleFlow screens

- Bulk onboarding: batch summary, files, mapping, staged rows, duplicates, conflicts and field-source selection.
- Employee profile: personal, employment, documents, history and permitted audit timeline.
- Attendance review: raw source reference, unreviewed/confirmed status and adjustment details.
- Manager oversight: actor/action/date filters, old/new diff, source and review/flag actions.
- Employee ESS is a separate mobile-first scope.

## Implementation rules

- Business rules live outside Razor components.
- Reuse shared components and tokens.
- Do not hardcode colors/spacing/radii repeatedly; use CSS variables/theme tokens or approved component library.
- Split complex pages into focused components.
- Use semantic HTML, keyboard navigation, labels, visible focus and accessible dialogs.
- Support Arabic RTL and English LTR without duplicating business logic.
- Ensure desktop/tablet/narrow-screen behavior. Avoid unusable mobile tables.
- Never expose stack traces or sensitive API errors to users.

## Theme behavior

Support Light, Dark and System as documented. Theme changes apply consistently to dialogs, popovers, charts, tables and navigation. Maintain contrast and readable layered surfaces.

## Completion checklist

Check loading/empty/error/success/disabled/unauthorized states, keyboard access, RTL/LTR, responsiveness and sensitive-data visibility. Add UI tests for critical flows where practical.
