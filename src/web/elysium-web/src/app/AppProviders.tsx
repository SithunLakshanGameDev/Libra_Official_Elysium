import type { PropsWithChildren } from 'react';

import { CssBaseline } from '@mui/material';
import { ThemeProvider } from '@mui/material/styles';
import {
  QueryClientProvider,
} from '@tanstack/react-query';
import { ReactQueryDevtools } from '@tanstack/react-query-devtools';
import { SnackbarProvider } from 'notistack';

import { AuthProvider } from '../auth/AuthProvider';
import type { IdentityService } from '../features/authentication/api/identityService';
import { appTheme } from '../theme/createAppTheme';
import { environment } from './config/environment';
import { queryClient } from './queryClient';

interface AppProvidersProps extends PropsWithChildren {
  /** Replaces the configured identity adapter. Used by tests. */
  identityService?: IdentityService;
}

export function AppProviders({
  children,
  identityService,
}: AppProvidersProps) {
  return (
    <ThemeProvider theme={appTheme}>
      <CssBaseline />

      <QueryClientProvider client={queryClient}>
        <SnackbarProvider
          maxSnack={3}
          autoHideDuration={5000}
          anchorOrigin={{
            vertical: 'bottom',
            horizontal: 'right',
          }}
        >
          <AuthProvider service={identityService}>{children}</AuthProvider>
        </SnackbarProvider>

        {environment.appEnvironment === 'development' && (
          <ReactQueryDevtools initialIsOpen={false} />
        )}
      </QueryClientProvider>
    </ThemeProvider>
  );
}