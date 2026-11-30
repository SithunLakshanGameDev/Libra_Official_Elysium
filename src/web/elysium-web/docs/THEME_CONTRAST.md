# Theme contrast notes (Phase A)

Approved palettes only: light surfaces (`--light-1` … `--light-7`), dark blues (`--dark-1` … `--dark-10`), alert (`--alert-1` … `--alert-10`). Semantic tokens in `index.html` map UI roles to these hues.

## Known edge cases

### Light-on-light surfaces

- **`--light-7` on `--light-1`**: Active nav uses `--nav-active-bg` (`#b6ccfe`) on `--app-bg` (`#edf2fb`). Both are light blues; contrast for small labels is acceptable but below WCAG AAA for body text. Prefer `--text-primary` (`#012a4a`) for labels on active nav items.
- **`--light-3` chips on `--light-1` panels**: Legend and metric chips use `--panel-bg-strong` / `--surface-secondary` with `--text-secondary`. Fine for UI chrome; avoid long paragraphs on these backgrounds without stepping up to `--text-primary`.

### Dark hero (Citizen dashboard)

- Hero overlay uses solid dark-blue gradients (`--dark-1` … `--dark-5`). Headings use `--text-inverse` (`#edf2fb`); supporting copy uses `--dark-9` / `--dark-10`. Meets large-text contrast; verify if subtitle size is reduced below `0.875rem`.

### Alert tones on light danger panels

- Emergency callouts: `--tone-red-fg` (`#9d0208`) on `--danger-bg` (`#e2eafc`). Good contrast for warnings.
- **Gold urgency**: `--tone-gold-fg` (`#6a040f`) on `--tone-gold-bg` (`#e2eafc`) for “High” urgency; `--critical` (`#d00000`) on light surfaces for “Critical”.

### Information / success remapping

- `--success` in light mode is `#01497c` (dark blue), not green. Success badges read as “confirmed” rather than “go”. Pair with `--tone-teal-bg` for backgrounds.
- `--information` is `#ffba08` (alert-10). On `--tone-periwinkle-bg` (`#ccdbfd`), use `--text-primary` for readable body text; reserve `--information` for icons and borders.

### Dark mode (when `data-theme="dark"`)

- `--text-primary` becomes `#a9d6e5` on `--app-bg` `#012a4a`. Secondary text `#89c2d9` on `#013a63` panels is slightly softer; use for captions only.
- Alert reds and oranges remain vivid; avoid stacking `--warning` text on `#01497c` panels without a lighter foreground token.

### Map popups and markers

- Marker glyph color uses approved light `#edf2fb` on saturated category dots. Popup secondary lines use `--text-muted`.

## Follow-ups (later phases)

- Deep redesign of staff ops dashboards (token consumption only in Phase A).
- Re-run automated contrast checks after any new component surfaces.