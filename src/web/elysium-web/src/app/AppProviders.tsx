import type { PropsWithChildren } from 'react';

import { CssBaseline } from '@mui/material';
import { ThemeProvider } from '@mui/material/styles';
import {
  QueryClientProvider,
} from '@tanstack/react-query';
import { ReactQueryDevtools } from '@tanstack/react-query-devtools';
import { SnackbarProvider } from 'notistack';

import { SignInDialogProvider } from '../features/identity/context/SignInDialogContext';
import { createAppTheme } from '../theme/createAppTheme';
import { ThemeModeProvider, useThemeMode } from '../theme/ThemeModeContext';
import { environment } from './config/environment';
import { queryClient } from './queryClient';

const themes = {
  light: createAppTheme('light'),
  dark: createAppTheme('dark'),
} as const;

function ThemedProviders({ children }: PropsWithChildren) {
  const { resolved } = useThemeMode();
  const theme = themes[resolved];

  return (
    <ThemeProvider theme={theme}>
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
          <SignInDialogProvider>{children}</SignInDialogProvider>
        </SnackbarProvider>
        {environment.appEnvironment === 'development' && (
          <ReactQueryDevtools initialIsOpen={false} />
        )}
      </QueryClientProvider>
    </ThemeProvider>
  );
}

export function AppProviders({ children }: PropsWithChildren) {
  return (
    <ThemeModeProvider>
      <ThemedProviders>{children}</ThemedProviders>
    </ThemeModeProvider>
  );
}
