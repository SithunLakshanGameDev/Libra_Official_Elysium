import { Box, Button, Typography } from '@mui/material';

import { themeTokens } from '../../../theme/tokens';
import { demoAccountList, mockAccounts } from '../api/mockIdentityService';

/**
 * Mock mode only. Lets anyone try each role before the Identity Service exists.
 * Loaded lazily, so it never reaches a production build that has mocks off.
 */
export default function DemoAccounts({ onPick }: { onPick: (identifier: string, password: string) => void }) {
  return (
    <Box
      component="details"
      sx={{ mt: 2.5, p: 1.5, borderRadius: '12px', border: `1px dashed ${themeTokens.color.line.strong}`, fontSize: '0.84rem' }}
    >
      <Box component="summary" sx={{ cursor: 'pointer', fontWeight: 700, minHeight: 32, display: 'flex', alignItems: 'center' }}>
        Sample accounts (development only)
      </Box>
      <Typography sx={{ mt: 0.75, color: themeTokens.color.ink[700], fontSize: '0.8rem' }}>
        These fill the form for you. They are not real accounts.
      </Typography>
      <Box sx={{ mt: 1, display: 'flex', flexWrap: 'wrap', gap: 0.75 }}>
        {demoAccountList.map(({ key, label }) => (
          <Button
            key={key}
            type="button"
            size="small"
            variant="outlined"
            sx={{ minHeight: 36 }}
            onClick={() => onPick(mockAccounts[key].user.email ?? '', mockAccounts[key].password)}
          >
            {label}
          </Button>
        ))}
      </Box>
    </Box>
  );
}
