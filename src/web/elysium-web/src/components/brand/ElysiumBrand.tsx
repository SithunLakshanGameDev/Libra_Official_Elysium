import {
  Box,
  Stack,
  Typography,
} from '@mui/material';

import { themeTokens } from '../../theme/tokens';
import { ElysiumMark } from './ElysiumMark';

interface ElysiumBrandProps {
  compact?: boolean;
}

export function ElysiumBrand({
  compact = false,
}: ElysiumBrandProps) {
  return (
    <Stack
      direction="row"
      spacing={1}
      sx={{ alignItems: 'center' }}
      aria-label="Elysium. People, Support, Brighter Tomorrows."
    >
      <ElysiumMark size={compact ? 30 : 34} />

      <Box sx={{ minWidth: 0 }}>
        <Typography
          component="span"
          sx={{
            display: 'block',
            color: themeTokens.color.ink[950],
            fontFamily:
              '"Source Serif 4", Georgia, "Times New Roman", serif',
            fontSize: compact ? '1.35rem' : '1.7rem',
            fontWeight: 500,
            lineHeight: 0.96,
            letterSpacing: '-0.025em',
          }}
        >
          Elysium
        </Typography>

        {!compact && (
          <Typography
            component="span"
            sx={{
              display: 'block',
              mt: 0.5,
              color: themeTokens.color.ink[600],
              fontSize: '0.52rem',
              fontWeight: 500,
              letterSpacing: '-0.005em',
              lineHeight: 1.2,
              whiteSpace: 'nowrap',
            }}
          >
            People. Support. Brighter Tomorrows.
          </Typography>
        )}
      </Box>
    </Stack>
  );
}