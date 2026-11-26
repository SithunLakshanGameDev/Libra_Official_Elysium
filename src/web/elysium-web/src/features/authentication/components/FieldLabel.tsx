import type { ReactNode } from 'react';

import { Box } from '@mui/material';

import { themeTokens } from '../../../theme/tokens';

/** A label that is always visible above its field and tied to it by `htmlFor`. */
export function FieldLabel({ htmlFor, children }: { htmlFor: string; children: ReactNode }) {
  return (
    <Box
      component="label"
      htmlFor={htmlFor}
      sx={{
        display: 'block',
        mb: 0.75,
        fontSize: '0.86rem',
        fontWeight: 650,
        color: themeTokens.color.ink[950],
      }}
    >
      {children}
    </Box>
  );
}
