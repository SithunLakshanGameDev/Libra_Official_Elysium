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
      <ElysiumMark size={compact ? 32 : 40} />

      <Box sx={{ minWidth: 0 }}>
        <Typography
          component="span"
          sx={{
            display: 'block',
            color: themeTokens.color.ink[950],
            fontFamily: themeTokens.typography.heading,
            fontSize: compact ? '1.2rem' : '1.35rem',
            fontWeight: 700,
            lineHeight: 1,
            letterSpacing: '-0.02em',
          }}
        >
          Elysium
        </Typography>

        {!compact && (
          <Typography
            component="span"
            sx={{
              display: 'block',
              mt: 0.4,
              color: themeTokens.color.ink[600],
              fontFamily: themeTokens.typography.body,
              fontSize: '0.58rem',
              fontWeight: 500,
              letterSpacing: '0.01em',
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