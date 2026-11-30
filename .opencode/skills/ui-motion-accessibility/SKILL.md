---
name: ui-motion-accessibility
description: Apply PeopleFlow Light/Dark themes, design tokens, animation, responsive behavior, RTL/LTR and accessibility rules across Blazor and MAUI.
---

# PeopleFlow UI Motion and Accessibility

Read `Documentation/04_PeopleFlow_HR_Theme_Styles_and_Animations.md` and `Documentation/03_PeopleFlow_HR_UI_UX_Design_System.md` first when present. They are the source of truth; do not invent arbitrary values.

## Themes

- Support Light, Dark and System modes.
- Use semantic tokens for backgrounds, surfaces, text, borders, primary/secondary and success/warning/danger/info.
- Maintain contrast for page, cards, overlays, inputs, tables and navigation.
- Never communicate status through color alone.
- Apply themes consistently to dialogs, popovers, charts, tables and mobile controls.
- Persist preference using the approved settings mechanism.

## Animation rules

- Motion explains hierarchy, state change or feedback; it is not decoration.
- Use durations/easing from the design specification.
- Implement documented patterns such as button press/hover, dialog entry/exit, drawer/sidebar, toast, accordion, tabs/stepper and loading skeleton.
- Theme switching is subtle; avoid flashes or large jumps.
- Do not animate every row in large tables on refresh.
- Long import operations use progress states, not blocking animations.
- Respect reduced-motion preferences with instant/fade-only alternatives.
- Avoid parallax, continuous loops and attention-grabbing motion in business dashboards.

## Accessibility

- Keyboard access for every interactive control.
- Visible focus indicators and accessible labels.
- Dialog focus management and Escape behavior.
- Sufficient text/component contrast and mobile touch targets.
- Screen-reader-friendly loading, status and validation announcements.
- Never rely on hover for essential information.

## Layout and localization

- Support Arabic RTL and English LTR using logical start/end properties, not hardcoded left/right assumptions.
- Test long Arabic labels and mixed Arabic/Latin values.
- Use responsive breakpoints; keep tables/forms usable on narrow screens.

## Verification

Check each component in Light/Dark, Arabic RTL/English LTR, keyboard navigation, reduced-motion and narrow viewport.
