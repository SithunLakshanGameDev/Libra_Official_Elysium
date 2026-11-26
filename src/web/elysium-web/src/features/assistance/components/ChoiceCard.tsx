import type { ReactNode } from 'react';

import { Box } from '@mui/material';

import { themeTokens } from '../../../theme/tokens';

const hiddenInput = {
  position: 'absolute',
  width: 1,
  height: 1,
  margin: -1,
  padding: 0,
  overflow: 'hidden',
  clip: 'rect(0 0 0 0)',
  whiteSpace: 'nowrap',
  border: 0,
} as const;

interface ChoiceCardProps {
  type: 'radio' | 'checkbox';
  name: string;
  value: string;
  checked: boolean;
  onChange: () => void;
  children: ReactNode;
}

/**
 * A card that is really a native radio / checkbox underneath, so keyboard use, arrow-key
 * movement and screen-reader announcements all work without extra ARIA.
 */
export function ChoiceCard({
  type,
  name,
  value,
  checked,
  onChange,
  children,
}: ChoiceCardProps) {
  return (
    <Box
      component="label"
      sx={{
        position: 'relative',
        display: 'flex',
        cursor: 'pointer',
        borderRadius: '16px',
        border: `1.5px solid ${
          checked ? themeTokens.color.brand.rose : themeTokens.color.line.default
        }`,
        backgroundColor: checked
          ? 'rgba(252, 232, 239, 0.7)'
          : 'rgba(255,255,255,0.9)',
        boxShadow: checked ? '0 8px 20px rgba(235, 111, 152, 0.16)' : 'none',
        transition: 'border-color 160ms ease, box-shadow 160ms ease',

        '&:hover': {
          borderColor: checked
            ? themeTokens.color.brand.rose
            : themeTokens.color.line.strong,
        },

        '&:has(input:focus-visible)': {
          outline: `3px solid ${themeTokens.color.focus}`,
          outlineOffset: 2,
        },
      }}
    >
      <Box
        component="input"
        type={type}
        name={name}
        value={value}
        checked={checked}
        onChange={onChange}
        sx={hiddenInput}
      />

      {children}
    </Box>
  );
}
