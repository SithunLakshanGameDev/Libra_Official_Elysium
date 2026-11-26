import { Suspense, lazy } from 'react';

import { Alert } from '@mui/material';
import { Navigate, useSearchParams } from 'react-router-dom';

import { environment } from '../../../app/config/environment';
import { sanitizeReturnTo } from '../../../auth/returnTo';
import { useAuth } from '../../../auth/useAuth';
import { defaultPathFor } from '../../../auth/workspaces';
import { AuthLayout } from '../components/AuthLayout';
import { LoginForm } from '../components/LoginForm';

// Sample accounts exist only in mock mode, and arrive as their own chunk.
const DemoAccounts = environment.enableMocks
  ? lazy(() => import('../components/DemoAccounts'))
  : null;

export function LoginPage() {
  const auth = useAuth();
  const [params] = useSearchParams();

  // Anyone who is signed in (just now, or already) is sent on. A `returnTo`
  // is honoured only if it is an internal path; otherwise the primary workspace.
  if (auth.isAuthenticated) {
    const destination = sanitizeReturnTo(params.get('returnTo'), defaultPathFor(auth.user));

    return <Navigate to={destination} replace />;
  }

  return (
    <AuthLayout
      headline={['A little support.', 'A brighter', 'tomorrow.']}
      subline="Communities are stronger together."
      tags={['Care', 'Community', 'Hope']}
    >
      {params.get('reason') === 'expired' && (
        <Alert severity="info" role="status" sx={{ mb: 2 }}>
          Your session ended for your safety. Please sign in again.
        </Alert>
      )}

      <LoginForm
        renderExtras={({ fill }) =>
          DemoAccounts ? (
            <Suspense fallback={null}>
              <DemoAccounts onPick={fill} />
            </Suspense>
          ) : null
        }
      />
    </AuthLayout>
  );
}
