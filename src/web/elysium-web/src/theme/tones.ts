/**
 * Semantic colour pairs used for icon tiles, status chips and category badges.
 * `fg` is dark enough to be used for text on top of `bg` (WCAG AA for normal text).
 */
export type Tone =
  | 'rose'
  | 'blue'
  | 'mint'
  | 'lavender'
  | 'gold'
  | 'red'
  | 'slate';

export const toneStyles: Record<
  Tone,
  { fg: string; bg: string; solid: string }
> = {
  /** Teal — primary civic accent (legacy name "rose") */
  rose: { fg: '#145A58', bg: '#EAF2F1', solid: '#176B68' },
  blue: { fg: '#1F5FA0', bg: '#E8F1FA', solid: '#347CC7' },
  mint: { fg: '#145A58', bg: '#EAF2F1', solid: '#176B68' },
  /** Navy — secondary civic accent (legacy name "lavender") */
  lavender: { fg: '#142B45', bg: '#E8EEF4', solid: '#142B45' },
  gold: { fg: '#7A5010', bg: '#FBF3E6', solid: '#D99024' },
  red: { fg: '#8E2A33', bg: '#FBEAED', solid: '#C83F4B' },
  slate: { fg: '#3F4B5A', bg: '#EEF2F6', solid: '#64748B' },
};
