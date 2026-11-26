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
  rose: { fg: '#B8335F', bg: '#FCE8EF', solid: '#EB6F98' },
  blue: { fg: '#2A66B3', bg: '#E6F1FC', solid: '#5A99DC' },
  mint: { fg: '#16765A', bg: '#E5F7F1', solid: '#2FB38A' },
  lavender: { fg: '#5B4CC9', bg: '#ECE9FF', solid: '#7C5CE6' },
  gold: { fg: '#8F5A0B', bg: '#FFF2DC', solid: '#D79C44' },
  red: { fg: '#A8202F', bg: '#FDE8EA', solid: '#D23A52' },
  slate: { fg: '#4A5572', bg: '#EEF0F6', solid: '#76809A' },
};
