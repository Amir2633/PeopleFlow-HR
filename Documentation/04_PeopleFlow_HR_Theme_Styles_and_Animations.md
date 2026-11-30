# PeopleFlow HR — Theme, Styles & Animation Design System

> **Document:** Theme, Styles & Motion Specification  
> **Version:** 1.0  
> **Status:** Proposed design tokens — implementation reference  
> **Platforms:** Blazor Web (HR, Manager, Company Admin) + .NET MAUI (Employees only)  
> **Themes:** Light, Dark, System  
> **Language direction:** Arabic RTL and English LTR  
> **Last updated:** 30 November 2026

---

## 1. Purpose and Source of Truth

This document is the canonical visual reference for PeopleFlow HR. It defines the color palettes, semantic design tokens, typography, spacing, component appearance, theme behavior, and animation rules shared by the Web and Mobile applications.

The existing `03_PeopleFlow_HR_UI_UX_Design_System.md` describes page layouts, navigation, screen behavior, and UX flows. This file defines the actual visual tokens and detailed motion behavior used to implement those screens.

**When a color or animation value conflicts with an older design note, this document takes precedence.** Do not introduce arbitrary colors, radii, shadows, or animation durations inside individual pages. Add or update a token here first, then use it consistently.

### 1.1 Product personality

PeopleFlow HR should look:

- Professional, calm, reliable, and modern.
- Data-focused rather than decorative.
- Comfortable for long HR work sessions.
- Clear about status, errors, conflicts, and approvals.
- Consistent across desktop, tablet, and mobile.
- Equally polished in Light and Dark themes.

### 1.2 Core visual principles

1. **Clarity over decoration:** the interface should make operational information easy to scan.
2. **Consistent meaning:** the same semantic color means the same thing everywhere.
3. **Theme parity:** Light and Dark modes must have equivalent contrast, hierarchy, and component states.
4. **No color-only communication:** status must also use text, an icon, or another non-color cue.
5. **Subtle motion:** animation gives feedback and explains state changes; it must not delay work.
6. **Accessible interaction:** visible keyboard focus, readable contrast, reduced-motion support, and touch-friendly controls.
7. **RTL-aware design:** directional layouts and transitions must respect Arabic reading direction.

---

## 2. Theme Modes

The system supports three user-selectable theme preferences:

| Preference | Behavior |
|---|---|
| Light | Always use the Light theme. |
| Dark | Always use the Dark theme. |
| System | Follow the operating-system/browser appearance preference. |

### 2.1 Theme selection and persistence

- Provide a theme selector in the Web user menu or Settings.
- Provide a theme selector in the Mobile app Settings/Profile area.
- Recommended choices: `System`, `Light`, `Dark`.
- Persist the user's preference per user/device. Do not change a company's theme for every user when one employee changes their own preference.
- On first launch, default to `System` unless product configuration specifies otherwise.
- Apply the theme before displaying the main content where possible to avoid a flash of the wrong theme.
- Theme changes must not reset navigation, form values, or the current task.

### 2.2 Theme transition

When switching between Light and Dark:

- Transition background, surface, border, and text colors over **160–200 ms**.
- Do not animate every child independently.
- Do not use a full-screen flash or animated theme wipe.
- Respect reduced-motion preferences; when reduced motion is active, change the theme immediately or use a very short color-only transition.

---

## 3. Brand Color Palette

PeopleFlow uses a restrained **Deep Blue + Teal** identity. Deep Blue communicates trust and structure; Teal is a secondary accent for selected states and positive emphasis. Teal must not replace semantic green for success.

### 3.1 Brand Blue scale

| Token | HEX | Intended use |
|---|---|---|
| `Brand-50` | `#EFF6FA` | Very light brand tint |
| `Brand-100` | `#DCEAF2` | Selected backgrounds in Light theme |
| `Brand-200` | `#B7D2E2` | Subtle outlines and decorative accents |
| `Brand-300` | `#8FB9D0` | Charts and secondary accents |
| `Brand-400` | `#6299B7` | Hover/secondary emphasis in Dark theme |
| `Brand-500` | `#3C7898` | Brand mid-tone |
| `Brand-600` | `#24577A` | Primary brand action in Light theme |
| `Brand-700` | `#1E4966` | Hover/pressed primary action |
| `Brand-800` | `#173A52` | Deep navigation surfaces |
| `Brand-900` | `#102B3E` | Deep brand backgrounds |
| `Brand-950` | `#0A1B28` | Very dark brand surfaces |

### 3.2 Teal accent scale

| Token | HEX | Intended use |
|---|---|---|
| `Teal-50` | `#E8F7F5` | Soft accent background in Light theme |
| `Teal-100` | `#C9ECE7` | Selected/hovered accent background |
| `Teal-200` | `#9DDDD5` | Subtle accent border |
| `Teal-300` | `#6BCBC0` | Decorative/chart accent |
| `Teal-400` | `#35B2A6` | Accent emphasis in Dark theme |
| `Teal-500` | `#0F8B83` | Brand accent |
| `Teal-600` | `#08766F` | Accessible accent action on Light surfaces |
| `Teal-700` | `#08615C` | Hover/pressed accent action |
| `Teal-800` | `#084E4A` | Deep accent surface |
| `Teal-900` | `#073D3A` | Very deep accent surface |
| `Teal-950` | `#032927` | Darkest accent surface |

### 3.3 Brand usage rules

- Primary CTA: `Brand-600` in Light theme; `Brand-400` or a carefully contrasted brand action treatment in Dark theme.
- Secondary accent: `Teal-600` in Light theme; `Teal-300`/`Teal-400` for Dark-theme emphasis.
- Do not use both Blue and Teal as competing primary buttons in the same view.
- Use brand fills for primary actions and selected navigation, not for every card or section.
- Keep large page backgrounds neutral; reserve saturated brand colors for actions, focus, and selected states.

---

## 4. Semantic Colors

Semantic colors communicate a state, not a brand decoration. Always combine semantic color with a label or icon.

### 4.1 Light theme semantic palette

| Semantic token | Foreground | Soft background | Border |
|---|---|---|---|
| Success | `#137A50` | `#EAF7F0` | `#BDE5CD` |
| Warning | `#8A5700` | `#FFF7E6` | `#F2D08A` |
| Danger | `#B42318` | `#FFF0EF` | `#F3C1BC` |
| Info | `#245EA8` | `#EEF5FF` | `#C4D8F3` |
| Neutral | `#526174` | `#F0F3F7` | `#DCE3EC` |

### 4.2 Dark theme semantic palette

| Semantic token | Foreground | Soft background | Border |
|---|---|---|---|
| Success | `#61D49A` | `#102B23` | `#245B45` |
| Warning | `#F3C969` | `#332812` | `#725321` |
| Danger | `#FF8A80` | `#351A1A` | `#733936` |
| Info | `#8ABEFF` | `#172A43` | `#34567D` |
| Neutral | `#BAC6D4` | `#202D3C` | `#35465A` |

### 4.3 Standard status mapping

| Status | Semantic treatment | Notes |
|---|---|---|
| Active / Completed / Approved | Success | Use a check icon or explicit label. |
| Pending / Not reviewed / Draft | Neutral | Pending is not an error; do not color it red. |
| Processing / In progress | Info | Show progress where measurable. |
| Needs review / Possible duplicate / Conflict | Warning | A warning is not proof of misconduct or invalid data. |
| Rejected / Failed / Blocked | Danger | Explain the reason and next action. |
| Archived | Neutral | Keep distinct from deleted. |
| Flagged for investigation | Warning or Danger based on severity | Never imply guilt from an automated flag alone. |

### 4.4 Status badge appearance

- Height: 22–26 px on Web; at least 24 px in compact mobile use.
- Horizontal padding: 8–10 px.
- Radius: pill or 6 px; choose one pattern and use it consistently.
- Font: 12–13 px, medium weight.
- Include text. Add an icon when it improves recognition.
- Avoid oversized, high-saturation badges in dense tables.

---

## 5. Light Theme Tokens

Light theme is the default reference for office environments and long-form data work.

| Token | HEX | Use |
|---|---|---|
| `Canvas` | `#F5F7FA` | Overall page background |
| `Surface` | `#FFFFFF` | Cards, panels, forms, menus |
| `Surface-Subtle` | `#F0F3F7` | Secondary panels, table headers |
| `Surface-Raised` | `#FFFFFF` | Dialogs and popovers |
| `Surface-Selected` | `#EAF1F6` | Selected row/navigation item |
| `Surface-Hover` | `#F6F9FC` | Hovered row or menu item |
| `Text-Primary` | `#17212E` | Main text and headings |
| `Text-Secondary` | `#526174` | Supporting text and labels |
| `Text-Muted` | `#657386` | Non-essential metadata only |
| `Text-Disabled` | `#9AA5B3` | Disabled text |
| `Text-On-Brand` | `#FFFFFF` | Text on dark brand buttons |
| `Border` | `#DCE3EC` | Input/card/table borders |
| `Divider` | `#E8EDF3` | Internal separators |
| `Focus-Ring` | `#2F78B7` | Keyboard focus outline |
| `Overlay` | `#101828` at 40% opacity | Modal backdrop |

### 5.1 Light theme component rules

- Main page canvas: `Canvas`.
- Cards and tables: `Surface` with a `Border` outline.
- Table header: `Surface-Subtle`.
- Selected row: `Surface-Selected` plus a narrow brand indicator where needed.
- Input background: `Surface`; border: `Border`.
- Hovered input: slightly stronger border, not a large shadow.
- Disabled controls: use `Text-Disabled` and a muted surface; do not reduce opacity so much that text becomes unreadable.
- Modal backdrop: `Overlay`; modal itself uses `Surface-Raised`.

---

## 6. Dark Theme Tokens

Dark theme is designed as a comfortable low-luminance interface, not as a simple inversion of Light mode. Avoid pure black backgrounds and avoid pure white body text.

| Token | HEX | Use |
|---|---|---|
| `Canvas` | `#0B1220` | Overall page background |
| `Surface` | `#111C2A` | Cards, panels, forms |
| `Surface-Subtle` | `#172436` | Secondary panels and table headers |
| `Surface-Raised` | `#1D2D42` | Dialogs, menus, floating panels |
| `Surface-Selected` | `#1B3448` | Selected rows/navigation |
| `Surface-Hover` | `#19283A` | Hovered row or menu item |
| `Text-Primary` | `#EDF3F8` | Main text and headings |
| `Text-Secondary` | `#BAC6D4` | Supporting text and labels |
| `Text-Muted` | `#91A0B3` | Non-essential metadata only |
| `Text-Disabled` | `#657386` | Disabled text |
| `Text-On-Brand` | `#071522` | Text on bright brand action |
| `Border` | `#2A3A4F` | Input/card/table borders |
| `Divider` | `#223247` | Internal separators |
| `Focus-Ring` | `#8ABEFF` | Keyboard focus outline |
| `Overlay` | `#000000` at 60% opacity | Modal backdrop |

### 6.1 Dark theme component rules

- Never use `#000000` as the full app background.
- Use three clear elevation levels: `Canvas`, `Surface`, `Surface-Raised`.
- Borders should remain visible without looking bright.
- Do not use large glowing shadows; use subtle contrast and borders.
- Primary text should be off-white, not pure white.
- Preserve the same semantic meaning and hierarchy as Light mode.
- Chart colors should be bright enough to distinguish but not neon.

---

## 7. CSS Theme Tokens

Implement theme colors as semantic CSS variables. Components must reference variables rather than hard-coded HEX values.

```css
:root,
[data-theme="light"] {
  color-scheme: light;
  --pf-canvas: #F5F7FA;
  --pf-surface: #FFFFFF;
  --pf-surface-subtle: #F0F3F7;
  --pf-surface-raised: #FFFFFF;
  --pf-surface-selected: #EAF1F6;
  --pf-surface-hover: #F6F9FC;

  --pf-text-primary: #17212E;
  --pf-text-secondary: #526174;
  --pf-text-muted: #657386;
  --pf-text-disabled: #9AA5B3;
  --pf-text-on-brand: #FFFFFF;

  --pf-brand: #24577A;
  --pf-brand-hover: #1E4966;
  --pf-accent: #08766F;
  --pf-accent-hover: #08615C;

  --pf-border: #DCE3EC;
  --pf-divider: #E8EDF3;
  --pf-focus: #2F78B7;
  --pf-overlay: rgb(16 24 40 / 40%);

  --pf-success: #137A50;
  --pf-success-bg: #EAF7F0;
  --pf-success-border: #BDE5CD;
  --pf-warning: #8A5700;
  --pf-warning-bg: #FFF7E6;
  --pf-warning-border: #F2D08A;
  --pf-danger: #B42318;
  --pf-danger-bg: #FFF0EF;
  --pf-danger-border: #F3C1BC;
  --pf-info: #245EA8;
  --pf-info-bg: #EEF5FF;
  --pf-info-border: #C4D8F3;
}

[data-theme="dark"] {
  color-scheme: dark;
  --pf-canvas: #0B1220;
  --pf-surface: #111C2A;
  --pf-surface-subtle: #172436;
  --pf-surface-raised: #1D2D42;
  --pf-surface-selected: #1B3448;
  --pf-surface-hover: #19283A;

  --pf-text-primary: #EDF3F8;
  --pf-text-secondary: #BAC6D4;
  --pf-text-muted: #91A0B3;
  --pf-text-disabled: #657386;
  --pf-text-on-brand: #071522;

  --pf-brand: #89C8EB;
  --pf-brand-hover: #A5D7F1;
  --pf-accent: #4FD1C5;
  --pf-accent-hover: #78E0D6;

  --pf-border: #2A3A4F;
  --pf-divider: #223247;
  --pf-focus: #8ABEFF;
  --pf-overlay: rgb(0 0 0 / 60%);

  --pf-success: #61D49A;
  --pf-success-bg: #102B23;
  --pf-success-border: #245B45;
  --pf-warning: #F3C969;
  --pf-warning-bg: #332812;
  --pf-warning-border: #725321;
  --pf-danger: #FF8A80;
  --pf-danger-bg: #351A1A;
  --pf-danger-border: #733936;
  --pf-info: #8ABEFF;
  --pf-info-bg: #172A43;
  --pf-info-border: #34567D;
}

body {
  background: var(--pf-canvas);
  color: var(--pf-text-primary);
}
```

### 7.1 System theme support

When preference is `System`, use `prefers-color-scheme` only if there is no explicit Light/Dark preference saved by the user.

```css
@media (prefers-color-scheme: dark) {
  :root[data-theme="system"] {
    color-scheme: dark;
    /* Apply the same semantic values as [data-theme="dark"]. */
  }
}
```

Implementation note: the application's theme service should resolve `System` to Light or Dark and set the effective theme attribute. Avoid maintaining two competing sources of truth.

---

## 8. Typography System

### 8.1 Font families

Preferred typography:

- Arabic: `Cairo` or `IBM Plex Sans Arabic`.
- English: `Inter`.
- Fallback: `system-ui`, `Segoe UI`, `sans-serif`.

CSS example:

```css
:root {
  --pf-font-arabic: "Cairo", "IBM Plex Sans Arabic", system-ui, sans-serif;
  --pf-font-latin: "Inter", system-ui, "Segoe UI", sans-serif;
}

html[lang="ar"] body { font-family: var(--pf-font-arabic); }
html[lang="en"] body { font-family: var(--pf-font-latin); }
```

Do not assume that a named font is installed on every device. Bundle or load licensed fonts appropriately, and preserve a system fallback.

### 8.2 Type scale

| Token | Size | Weight | Line height | Use |
|---|---:|---:|---:|---|
| `Display` | 32 px | 700 | 1.2 | Rare landing/overview headline |
| `H1` | 28 px | 700 | 1.25 | Page title |
| `H2` | 22 px | 650–700 | 1.3 | Main section heading |
| `H3` | 18 px | 600 | 1.35 | Card/section title |
| `H4` | 16 px | 600 | 1.4 | Subsection title |
| `Body-Large` | 16 px | 400 | 1.55 | Important explanatory text |
| `Body` | 14 px | 400 | 1.5 | Standard UI text |
| `Body-Medium` | 14 px | 500–600 | 1.5 | Labels and emphasis |
| `Table` | 13–14 px | 400–500 | 1.45 | Dense tables |
| `Caption` | 12 px | 400 | 1.4 | Helper text and metadata |
| `Button` | 14 px | 600 | 1 | Button labels |

### 8.3 Typography rules

- Avoid using more than three text sizes in one small card.
- Arabic line height may need to be slightly larger depending on the chosen font.
- Use tabular numerals for employee codes, IDs, dates, and numeric metrics where supported.
- Never use font size or color alone to communicate validation state.
- Use sentence case for English labels; avoid all-caps UI labels.

---

## 9. Spacing, Sizing, Radius, and Elevation

### 9.1 Spacing scale

Use a 4 px base unit.

| Token | Value | Typical use |
|---|---:|---|
| `space-1` | 4 px | Icon/text gap |
| `space-2` | 8 px | Compact control gap |
| `space-3` | 12 px | Form field inner spacing |
| `space-4` | 16 px | Standard component gap |
| `space-5` | 20 px | Related groups |
| `space-6` | 24 px | Card padding / section gap |
| `space-8` | 32 px | Large section separation |
| `space-10` | 40 px | Page group separation |
| `space-12` | 48 px | Major layout separation |
| `space-16` | 64 px | Rare page-level spacing |

### 9.2 Radius scale

| Token | Value | Use |
|---|---:|---|
| `radius-sm` | 6 px | Small tags, compact controls |
| `radius-md` | 8 px | Inputs and buttons |
| `radius-lg` | 12 px | Cards and panels |
| `radius-xl` | 16 px | Large dialogs and feature panels |
| `radius-pill` | 999 px | Pills and avatars |

### 9.3 Elevation

Use borders before shadows. Shadows should be subtle and must adapt to the theme.

| Level | Light theme | Dark theme | Use |
|---|---|---|---|
| `elevation-0` | none | none | Default surfaces |
| `elevation-1` | `0 1px 2px rgb(16 24 40 / 5%)` | `0 1px 2px rgb(0 0 0 / 18%)` | Cards/menus |
| `elevation-2` | `0 4px 12px rgb(16 24 40 / 9%)` | `0 6px 18px rgb(0 0 0 / 28%)` | Popovers/drawers |
| `elevation-3` | `0 12px 30px rgb(16 24 40 / 14%)` | `0 14px 34px rgb(0 0 0 / 36%)` | Modal/dialog only |

Avoid glow effects and large shadows on ordinary cards.

---

## 10. Component Styles

### 10.1 Buttons

| Variant | Light theme | Dark theme | Usage |
|---|---|---|---|
| Primary | Brand-600 fill, white text | Bright brand fill with dark text, or a tested high-contrast brand treatment | Main action only |
| Secondary | Surface fill, Border outline, primary text | Surface-Raised fill, Border outline, primary text | Supporting action |
| Tertiary/Ghost | Transparent, brand text | Transparent, brand text | Low-emphasis actions |
| Danger | Danger fill with white text | Danger foreground/border treatment with readable contrast | Destructive actions |
| Link | Brand text, underline on focus/hover | Brand text, underline on focus/hover | Inline navigation |

Sizes:

- Small: 32 px minimum height.
- Medium: 40 px minimum height; default.
- Large: 48 px minimum height.
- Mobile touch target: aim for 44–48 px.

States:

- Default.
- Hover (Web only): slightly darker/lighter fill or border.
- Pressed: subtle 0.98 scale or color change.
- Focus-visible: 2 px focus ring with 2 px offset.
- Disabled: muted color and disabled cursor; retain readable label.
- Loading: show spinner and preserve button width; prevent duplicate submission.

### 10.2 Inputs and form controls

- Height: 40 px standard Web; 44–48 px mobile.
- Border: `Border` token.
- Background: `Surface` token.
- Text: `Text-Primary`.
- Placeholder: `Text-Muted`.
- Focus: 2 px `Focus-Ring` outline or equivalent visible ring.
- Error: `Danger` border plus a message and icon/text.
- Success: use only when validation confirmation is useful; do not decorate every field green.
- Disabled: `Surface-Subtle` and `Text-Disabled`.
- Labels remain visible above or beside fields; placeholders are not labels.

### 10.3 Cards and panels

- Background: `Surface`.
- Border: 1 px `Border`.
- Radius: `radius-lg`.
- Padding: 16–24 px based on density.
- Shadow: normally `elevation-0` or `elevation-1`.
- Hover: only for clickable cards; non-interactive cards should not pretend to be buttons.

### 10.4 Tables

- Header background: `Surface-Subtle`.
- Row background: `Surface`.
- Hover row: `Surface-Hover`.
- Selected row: `Surface-Selected`.
- Divider: `Divider`.
- Header text: `Text-Secondary`, medium weight.
- Body text: `Text-Primary`.
- Keep row heights consistent; 44–52 px is a practical desktop range.
- Keep status badge compact.
- Use sticky headers for long tables.
- In Dark mode, avoid bright zebra striping; use subtle borders and hover states.

### 10.5 Sidebar and navigation

- Web sidebar width: approximately 248 px expanded and 72 px compact.
- Sidebar background: `Surface` or a dedicated deep Brand surface; choose one pattern and apply consistently.
- Active item: `Surface-Selected` plus brand text/indicator.
- Hover: `Surface-Hover`.
- Item height: 40–44 px.
- Icon size: 18–20 px.
- Respect RTL: sidebar on the right for Arabic if that is the chosen shell direction.
- Collapsing the sidebar must preserve the current route and not shift focus unexpectedly.

### 10.6 Dialogs and drawers

- Dialog width: 420–560 px for common confirmations; wider for complex review workflows.
- Use a side drawer for contextual detail where users should keep the table visible.
- Modal title, body, action area, and close control must be clearly separated.
- Destructive confirmation must name the exact action and affected record count.
- Close with Escape where safe; do not lose unsaved form data without warning.
- Drawer direction must respect RTL/LTR logical edges.

### 10.7 Status, alerts, and notifications

- Use semantic foreground, soft background, and border tokens.
- Include an icon and explicit status label.
- Use inline alerts for persistent issues; toast notifications for brief outcomes.
- Do not use repeated alert animations to attract attention.
- A warning is not proof of wrongdoing. Use neutral wording such as `Needs review` or `Possible duplicate`.

### 10.8 Charts and data visualization

Use a restrained, repeatable series palette.

| Series | Light HEX | Dark HEX |
|---|---|---|
| Blue | `#24577A` | `#89C8EB` |
| Teal | `#0F8B83` | `#4FD1C5` |
| Violet | `#7656A8` | `#B59AE3` |
| Orange | `#B85F2A` | `#F0A66B` |
| Sky | `#347EAE` | `#82BDEB` |
| Green | `#3E815F` | `#7DD3A7` |

Chart rules:

- Do not rely on color alone; use labels, legends, and accessible summaries.
- Keep the same series color across pages and themes, adjusting brightness only for contrast.
- Avoid 3D charts and decorative gradients.
- Use red only when the data truly represents a negative/critical state.
- Provide accessible text/table summaries for important charts.

---

## 11. Layout and Responsive Style

### 11.1 Web breakpoints

| Breakpoint | Width | Expected behavior |
|---|---:|---|
| Small mobile | `< 576 px` | Single-column content; compact navigation |
| Mobile / large phone | `576–767 px` | Single-column forms and cards |
| Tablet | `768–1023 px` | Collapsible sidebar; reduced dashboard columns |
| Laptop | `1024–1439 px` | Compact or full sidebar; standard tables |
| Large desktop | `>= 1440 px` | Full layout and wider data tables |

### 11.2 Web density

PeopleFlow has data-heavy workflows. Offer a comfortable default density, and optionally a compact table density for experienced HR users. Density preference must not shrink touch targets below accessible sizes.

### 11.3 Mobile rules

- Employee Mobile is an employee self-service app only.
- Do not display HR administrative navigation or data-import screens in the employee app.
- Use one-column forms and readable cards.
- Keep the primary action within comfortable thumb reach.
- Use a bottom navigation bar for the main employee areas.
- Tables should become cards or simplified list rows on narrow screens.

---

## 12. RTL and Localization

- Use logical CSS properties such as `margin-inline-start`, `padding-inline-end`, `inset-inline-start`, and `border-inline-start` rather than hard-coded left/right properties.
- Set document `dir="rtl"` for Arabic and `dir="ltr"` for English.
- Mirror navigation and drawer direction where appropriate.
- Do not mirror universal icons such as search, calendar, check, or user.
- Mirror directional icons such as back/forward arrows where meaning requires it.
- Keep phone numbers, email addresses, employee IDs, and codes in LTR runs inside Arabic UI.
- Test mixed Arabic/English names, dates, and tables carefully.
- Theme and layout direction are independent preferences; switching Dark mode must not affect RTL state.

---

## 13. Accessibility and Contrast

Target **WCAG 2.2 AA** for normal text and meaningful UI states where practical:

- Normal text contrast target: at least 4.5:1.
- Large text contrast target: at least 3:1.
- Meaningful control boundaries and focus indicators: at least 3:1 against adjacent colors where applicable.
- Always show keyboard focus.
- Support keyboard navigation on Web.
- Support screen-reader labels for icon-only actions.
- Do not communicate status with color alone.
- Provide reduced-motion behavior.
- Avoid tiny text for important information; prefer 12 px only for secondary metadata and never for dense essential instructions.

The palette is a design starting point. Contrast must be rechecked on actual component combinations, especially text on semantic soft backgrounds, disabled states, chart labels, and button variants. Do not assume every arbitrary pairing of tokens is accessible.

---

## 14. Animation and Motion System

**Yes, the previous UI/UX document included a short animation table. This section expands it into the complete motion specification for implementation.** All animations should explain a state change, show feedback, or orient the user. They must not become decoration that slows down HR work.

### 14.1 Motion principles

1. Fast feedback for direct user actions.
2. Consistent timing for similar components.
3. No animation that blocks another action.
4. No unnecessary movement in data-dense tables.
5. No infinite animation except a restrained loading indicator or skeleton shimmer.
6. Respect reduced-motion settings.
7. Mirror directional movement in RTL where the motion represents navigation.
8. Do not animate sensitive values or draw attention to personal data.

### 14.2 Timing scale

| Token | Duration | Use |
|---|---:|---|
| `motion-instant` | 80 ms | Tiny pressed/active feedback |
| `motion-fast` | 120 ms | Hover, focus, compact state change |
| `motion-standard` | 160 ms | Tooltips, chips, tabs, toast entry |
| `motion-emphasis` | 200 ms | Dialogs, drawers, page content entry |
| `motion-complex` | 240 ms | Multi-step wizard/accordion where height changes |
| `motion-long` | 280 ms max | Rare, larger layout transition; avoid for routine screens |

Routine UI transitions should not exceed 240 ms. Long durations are reserved for non-blocking, meaningful transitions only.

### 14.3 Easing tokens

| Token | CSS value | Use |
|---|---|---|
| `ease-standard` | `cubic-bezier(0.2, 0, 0, 1)` | Most interface transitions |
| `ease-enter` | `cubic-bezier(0, 0, 0.2, 1)` | Elements entering |
| `ease-exit` | `cubic-bezier(0.4, 0, 1, 1)` | Elements leaving |
| `ease-emphasized` | `cubic-bezier(0.2, 0, 0, 1.15)` | Very subtle emphasis only; avoid overshoot in admin UI |

Use `ease-standard` by default. Avoid bounce, elastic, and spring effects for HR tables, forms, audit records, or employee data.

### 14.4 Animation catalogue

| Component / event | Animation | Duration | Rules |
|---|---|---:|---|
| Button press | Scale to `0.98` and slight opacity change | 80–100 ms | Return immediately on release; no large movement |
| Button hover | Background/border transition | 120 ms | Web only; no scale on hover |
| Card hover | Border/elevation change | 140 ms | Only if the card is clickable |
| Focus | Immediate visible focus ring | Immediate | Never delay keyboard focus visibility |
| Page content | Fade in + translate Y by 6 px | 160–200 ms | First content area only; no cascading animation for every row |
| Tab switch | Active underline/indicator slide or color change | 160 ms | Keep content available; avoid full-page transitions |
| Dropdown/menu | Fade + scale from 0.98 to 1 | 120–160 ms | Origin from trigger; close with short fade |
| Dialog open | Backdrop fade + dialog scale 0.98 to 1 | 180–200 ms | Focus moves into dialog; restore focus on close |
| Dialog close | Fade + slight scale down | 120–160 ms | Do not delay action completion |
| Side drawer | Slide from logical inline edge + fade | 180–220 ms | Right edge for RTL when drawer is on the inline-end side; avoid layout jumps |
| Toast entry | Fade + translate 8 px | 160 ms | Exit in 120–160 ms; auto-dismiss only for non-critical messages |
| Accordion | Height + opacity | 180–220 ms | Keep focus and screen-reader state synchronized |
| Stepper | Progress line/fill transition | 180–220 ms | Do not animate validation errors as success |
| Table row selection | Background/border transition | 100–140 ms | No row slide or scale |
| Bulk action bar | Fade + translate Y by 6 px | 140–180 ms | Announce selected item count accessibly |
| Import progress | Progress width transition | 180–250 ms | Show real progress only; otherwise use indeterminate state |
| Background job state | Text/icon state transition | 120–160 ms | Persistent job status; do not fake completion |
| Skeleton shimmer | Low-contrast gradient movement | 1200–1600 ms loop | Stop when loaded; disable under reduced motion |
| Success confirmation | Small check draw/fade | 180–240 ms | Play once; do not repeat or bounce |
| Validation message | Fade in + slight vertical reveal | 120–160 ms | Pair with text and focus/field association |
| Mobile bottom sheet | Slide up + backdrop fade | 200–240 ms | Respect safe areas and system gestures |
| Mobile navigation | Indicator/color change + subtle fade | 120–160 ms | Do not animate the entire screen horizontally by default |
| Pull to refresh | Native/platform-standard indicator | Platform standard | Do not invent a custom gesture that conflicts with OS behavior |
| Theme switch | Color-only transition | 160–200 ms | No screen wipe; honor reduced motion |

### 14.5 Loading patterns

- **Initial page load:** skeletons that match the expected layout.
- **Small action:** inline spinner in the button or local section.
- **Import/large operation:** persistent job panel with named stages and a real progress value when available.
- **Unknown duration:** indeterminate progress bar/spinner plus a useful status message.
- **Retry:** clear retry button; preserve the selected files or form state where safe.
- Never display a fabricated percentage or imply the job is finished before the server confirms completion.

### 14.6 Reduced motion

Web:

```css
@media (prefers-reduced-motion: reduce) {
  *,
  *::before,
  *::after {
    scroll-behavior: auto !important;
    animation-duration: 0.01ms !important;
    animation-iteration-count: 1 !important;
    transition-duration: 0.01ms !important;
  }
}
```

For .NET MAUI:

- Check the platform accessibility/reduced-motion preference where supported.
- Disable non-essential translation, scaling, looping shimmer, and decorative animation when reduced motion is enabled.
- Keep essential feedback (such as success/error state) visible through text, icon, and color even when motion is disabled.

### 14.7 Motion anti-patterns — do not use

- Long logo intro or splash animation after the app is ready.
- Parallax backgrounds in HR dashboards.
- Floating decorative shapes behind tables.
- Animated counters on every refresh.
- Pulsing red badges for pending work.
- Bounce or elastic transitions in dialogs and forms.
- Staggering 100 employee rows into view.
- Auto-scrolling the page to surprise the user.
- A progress bar that shows made-up percentages.
- Animation that hides or delays keyboard focus.
- Any animation that changes the meaning or timing of a destructive action.

---

## 15. Blazor Theme Implementation Guidance

Recommended approach:

- Keep the active theme on a high-level element, preferably `html` or the application shell, using `data-theme="light"`, `data-theme="dark"`, or a resolved system theme.
- Define all theme values in CSS custom properties.
- Use semantic component classes rather than hard-coded colors.
- Create one theme service to resolve `System`, `Light`, and `Dark` preferences.
- Persist the preference per authenticated user, with a local fallback for pre-login screens.
- Apply the theme early to avoid a flash of the wrong appearance.

Example component style:

```css
.pf-card {
  color: var(--pf-text-primary);
  background: var(--pf-surface);
  border: 1px solid var(--pf-border);
  border-radius: 12px;
  box-shadow: 0 1px 2px rgb(16 24 40 / 5%);
}

.pf-button-primary {
  color: var(--pf-text-on-brand);
  background: var(--pf-brand);
  border: 1px solid var(--pf-brand);
  border-radius: 8px;
  min-height: 40px;
  transition: background-color 120ms ease, border-color 120ms ease,
              transform 90ms ease;
}

.pf-button-primary:focus-visible {
  outline: 2px solid var(--pf-focus);
  outline-offset: 2px;
}
```

The sample is illustrative. Validate text-on-brand contrast for both themes and choose the matching foreground token for the selected brand fill.

---

## 16. .NET MAUI Theme Implementation Guidance

Keep employee app visual tokens aligned with Web, but implement them using MAUI resource dictionaries.

Suggested structure:

```text
PeopleFlow.Mobile/
└── Resources/
    ├── Styles/
    │   ├── Colors.xaml
    │   ├── LightTheme.xaml
    │   ├── DarkTheme.xaml
    │   ├── Typography.xaml
    │   ├── Controls.xaml
    │   └── Animations.md
    └── Fonts/
```

Recommended approach:

- Define shared semantic resource keys such as `ColorCanvas`, `ColorSurface`, `ColorTextPrimary`, `ColorBrand`, and `ColorBorder`.
- Use `AppThemeBinding` or merged theme dictionaries for Light/Dark resource resolution.
- Use the platform's current system theme by default, with an app-level override for Light or Dark.
- Keep the employee app theme preference independent from HR Web users.
- Respect platform reduced-motion/accessibility behavior.

Illustrative XAML usage:

```xml
<ContentPage
    BackgroundColor="{AppThemeBinding Light={StaticResource LightCanvas}, Dark={StaticResource DarkCanvas}}">

    <Label
        Text="My Profile"
        TextColor="{AppThemeBinding Light={StaticResource LightTextPrimary}, Dark={StaticResource DarkTextPrimary}}" />

</ContentPage>
```

Do not duplicate arbitrary color literals across XAML pages. All pages must consume centralized theme resources.

### 16.1 Shared design consistency

The Web and Mobile applications should share:

- Brand and semantic color meaning.
- Typography direction and hierarchy.
- Status labels and icon meaning.
- Radius and spacing principles.
- Animation timing and reduced-motion behavior.

They do not need identical component dimensions. Web tables and mobile cards should be optimized for their platform while preserving the same design language.

---

## 17. Design QA Checklist

### Themes

- [ ] Light theme applied to every page and component.
- [ ] Dark theme applied to every page and component.
- [ ] System preference works correctly.
- [ ] User preference persists independently per user/device.
- [ ] Theme switching does not lose form state or navigation.
- [ ] No hard-coded white/black backgrounds remain in components.

### Colors and components

- [ ] Every component uses semantic tokens.
- [ ] Status colors are consistent across modules.
- [ ] Pending is not represented as an error.
- [ ] Selected, hover, focus, disabled, and error states are defined.
- [ ] Text and controls meet the intended contrast requirements.
- [ ] Charts remain understandable in both themes.

### Motion

- [ ] Button, dialog, drawer, toast, tab, accordion, and progress behavior follows the motion catalogue.
- [ ] RTL drawer and navigation transitions come from the correct logical edge.
- [ ] Reduced-motion preference is respected.
- [ ] No animation blocks a user's next action.
- [ ] No fake progress is shown.
- [ ] No distracting animation appears in employee tables or audit history.

### Platform consistency

- [ ] Blazor and MAUI use the same semantic tokens.
- [ ] Employee Mobile contains employee self-service features only.
- [ ] Keyboard focus is visible on Web.
- [ ] Touch targets are comfortable on Mobile.
- [ ] Arabic RTL and English LTR layouts are both tested.

---

## 18. Final Design Decision

The approved visual direction for PeopleFlow HR is:

- **Brand:** Deep Blue + Teal.
- **Light theme:** cool light-gray canvas, white surfaces, dark slate text, deep-blue primary actions, teal accent.
- **Dark theme:** deep navy canvas, layered blue-gray surfaces, soft off-white text, light-blue brand emphasis, teal accent.
- **Semantic colors:** success green, warning amber, danger red, info blue, neutral gray.
- **Typography:** Cairo or IBM Plex Sans Arabic for Arabic; Inter for English; system fallbacks.
- **Shape language:** 8 px control radius, 12 px card radius, restrained elevation.
- **Motion:** short, purposeful, consistent, RTL-aware, and reduced-motion compatible.
- **Implementation:** centralized CSS variables for Blazor and centralized ResourceDictionaries for MAUI.

This document is the canonical source for all theme colors, UI styles, and animations in PeopleFlow HR. Any future visual change should update this document and the corresponding implementation tokens together.
