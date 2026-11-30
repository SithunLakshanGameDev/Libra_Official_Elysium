/**
 * Shared layout breakpoints (px). Keep in sync with useNavigationMode /
 * PageLayout — do not invent a second competing system.
 *
 * Desktop ≥1440 | Laptop 1024–1439 | Tablet 768–1023 | Mobile 320–767
 */
export const layoutBreakpoints = {
  /** Absolute minimum supported width. */
  minimum: 320,
  /** Mobile / tablet upper bound for “touch-first” tweaks. */
  tablet: 768,
  /** Below this: drawer navigation. */
  drawer: 1024,
  /** At/above this: content + context rail side by side. */
  rail: 1220,
  /** At/above this: user may choose expanded vs compact sidebar. */
  choice: 1440,
} as const;

export const drawerBelowWidth = layoutBreakpoints.drawer;
export const choiceFromWidth = layoutBreakpoints.choice;
export const railFromWidth = layoutBreakpoints.rail;
