import { useEffect, useRef, useState } from 'react';

import { MarkEmailReadOutlined, CheckCircleOutline } from '@mui/icons-material';
import { Box, Button, Typography } from '@mui/material';
import { Link as RouterLink, Navigate } from 'react-router-dom';

import { useAuth } from '../../../auth/useAuth';
import { defaultPathFor } from '../../../auth/workspaces';
import { themeTokens } from '../../../theme/tokens';
import type { SignupResult } from '../api/identityContracts';
import { AuthLayout } from '../components/AuthLayout';
import { SignupForm } from '../components/SignupForm';

export function SignupPage() {
  const auth = useAuth();
  const [result, setResult] = useState<SignupResult | null>(null);

  if (auth.isAuthenticated) {
    return <Navigate to={defaultPathFor(auth.user)} replace />;
  }

  return (
    <AuthLayout
      headline={['You are', 'not alone.']}
      subline="Support today. A brighter tomorrow, together."
      tags={['People', 'Support', 'Stronger Communities']}
    >
      {result ? <SignupComplete result={result} /> : <SignupForm onCreated={setResult} />}
    </AuthLayout>
  );
}

/** Only shown after the identity adapter has actually returned success. */
function SignupComplete({ result }: { result: SignupResult }) {
  const headingRef = useRef<HTMLHeadingElement>(null);

  useEffect(() => {
    headingRef.current?.focus();
  }, []);

  const Icon = result.requiresEmailVerification ? MarkEmailReadOutlined : CheckCircleOutline;

  return (
    <Box role="status" sx={{ textAlign: 'center' }}>
      <Icon aria-hidden="true" sx={{ fontSize: 44, color: '#13795B' }} />

      <Typography
        ref={headingRef}
        tabIndex={-1}
        component="h1"
        sx={{ mt: 1, fontFamily: '"Source Serif 4", Georgia, serif', fontSize: '1.7rem', fontWeight: 650, color: themeTokens.color.ink[950], '&:focus-visible': { outlineOffset: 4 } }}
      >
        {result.requiresEmailVerification ? 'Check your email' : 'Your account is ready'}
      </Typography>

      <Typography sx={{ mt: 1, mb: 3, fontSize: '0.95rem', lineHeight: 1.55, color: themeTokens.color.ink[800] }}>
        {result.requiresEmailVerification
          ? 'We have sent a message to confirm your address. Open it to finish setting up your citizen account, then sign in.'
          : 'You can now sign in with your email address and password.'}
      </Typography>

      <Button component={RouterLink} to="/login" variant="contained" sx={{ minHeight: 48, px: 4 }}>
        Go to sign in
      </Button>
    </Box>
  );
}
