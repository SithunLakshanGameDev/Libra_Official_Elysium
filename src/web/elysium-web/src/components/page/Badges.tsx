import type { ReactNode } from 'react';

import { Box } from '@mui/material';

import { toneStyles } from '../../theme/tones';
import type { Tone } from '../../theme/tones';
import { themeTokens } from '../../theme/tokens';

interface StatusChipProps {
  tone: Tone;
  label: string;
  /** Icon or dot. Colour is never the only signal, so a label is always required. */
  icon?: ReactNode;
}

export function StatusChip({ tone, label, icon }: StatusChipProps) {
  const style = toneStyles[tone];

  return (
    <Box
      component="span"
      sx={{
        display: 'inline-flex',
        alignItems: 'center',
        gap: 0.6,
        height: 24,
        px: 1.1,
        borderRadius: themeTokens.radius.pill,
        color: style.fg,
        backgroundColor: style.bg,
        border: `1px solid color-mix(in srgb, ${style.fg} 18%, transparent)`,
        fontSize: '0.72rem',
        fontWeight: 600,
        letterSpacing: '0.01em',
        lineHeight: 1,
        whiteSpace: 'nowrap',

        '& svg': { width: 14, height: 14, flexShrink: 0 },
      }}
    >
      {icon ?? (
        <Box
          component="span"
          aria-hidden="true"
          sx={{
            width: 6,
            height: 6,
            borderRadius: '50%',
            backgroundColor: 'currentColor',
            opacity: 0.9,
          }}
        />
      )}
      {label}
    </Box>
  );
}

interface AccentIconProps {
  tone: Tone;
  children: ReactNode;
  size?: number;
  round?: boolean;
}

/** Tinted tile that holds a category / status icon. Decorative: the text beside it carries meaning. */
export function AccentIcon({
  tone,
  children,
  size = 44,
  round = false,
}: AccentIconProps) {
  const style = toneStyles[tone];

  return (
    <Box
      aria-hidden="true"
      sx={{
        display: 'grid',
        flexShrink: 0,
        placeItems: 'center',
        width: size,
        height: size,
        borderRadius: round ? '50%' : themeTokens.radius.control,
        color: style.fg,
        backgroundColor: style.bg,

        '& svg': { fontSize: size * 0.5, width: size * 0.45, height: size * 0.45 },
      }}
    >
      {children}
    </Box>
  );
}
