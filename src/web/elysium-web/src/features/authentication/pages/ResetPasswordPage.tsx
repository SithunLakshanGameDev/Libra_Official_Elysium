import { Button, Typography } from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import { themeTokens } from '../../../theme/tokens';
import { AuthLayout } from '../components/AuthLayout';

/**
 * Reserved for the token-based reset. Nothing here reads or logs a token from the
 * address: that flow is built once the Identity Service confirms its contract.
 */
export function ResetPasswordPage() {
  return (
    <AuthLayout
      headline={['New beginnings', 'are possible.']}
      subline="A little help today can make a big difference tomorrow."
      tags={['Kindness', 'Safety', 'Brighter Tomorrows']}
    >
      <Typography component="h1" sx={{ fontFamily: '"Source Serif 4", Georgia, serif', fontSize: '1.9rem', fontWeight: 650, color: themeTokens.color.ink[950] }}>
        Choose a new password
      </Typography>
      <Typography sx={{ mt: 1, mb: 3, fontSize: '0.95rem', lineHeight: 1.55, color: themeTokens.color.ink[800] }}>
        Password reset links are not available yet. To start a reset, request instructions
        by email and we will send them to you when this is ready.
      </Typography>
      <Button component={RouterLink} to="/forgot-password" variant="contained" sx={{ minHeight: 48 }}>
        Request reset instructions
      </Button>
    </AuthLayout>
  );
}
