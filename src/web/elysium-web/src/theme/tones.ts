/**
 * Semantic colour pairs used for icon tiles, status chips and category badges.
 * `fg` is dark enough to be used for text on top of `bg` (WCAG AA for normal text).
 * Values are CSS variables (see index.html) so each mode gets its own pair.
 */
export type Tone =
  | 'rose'
  | 'blue'
  | 'mint'
  | 'lavender'
  | 'gold'
  | 'red'
  | 'slate';

const tone = (name: string) => ({
  fg: `var(--tone-${name}-fg)`,
  bg: `var(--tone-${name}-bg)`,
  solid: `var(--tone-${name}-solid)`,
});

export const toneStyles: Record<
  Tone,
  { fg: string; bg: string; solid: string }
> = {
  /** Mist teal — primary civic accent (legacy name "rose") */
  rose: tone('teal'),
  blue: tone('blue'),
  mint: tone('teal'),
  /** Periwinkle — secondary accent (legacy name "lavender") */
  lavender: tone('periwinkle'),
  gold: tone('gold'),
  red: tone('red'),
  slate: tone('slate'),
};
