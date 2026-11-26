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
        fontSize: '0.72rem',
        fontWeight: 700,
        lineHeight: 1,
        whiteSpace: 'nowrap',

        '& svg': { fontSize: 14 },
      }}
    >
      {icon ?? (
        <Box
          component="span"
          aria-hidden="true"
          sx={{
            width: 7,
            height: 7,
            borderRadius: '50%',
            backgroundColor: 'currentColor',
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
        borderRadius: round ? '50%' : '14px',
        color: style.fg,
        backgroundColor: style.bg,

        '& svg': { fontSize: size * 0.5 },
      }}
    >
      {children}
    </Box>
  );
}
