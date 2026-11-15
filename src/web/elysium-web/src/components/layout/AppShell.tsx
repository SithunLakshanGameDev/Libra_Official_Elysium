import { Outlet } from 'react-router-dom';

import {
  AppBar,
  Box,
  Container,
  Toolbar,
  Typography,
} from '@mui/material';

import { environment } from '../../app/config/environment';
import { themeTokens } from '../../theme/tokens';

export function AppShell() {
  return (
    <Box
      sx={{
        minHeight: '100vh',
        backgroundColor: 'background.default',
      }}
    >
      <AppBar
        position="sticky"
        color="inherit"
        elevation={0}
        sx={{
          borderBottom: 1,
          borderColor: 'divider',
        }}
      >
        <Toolbar
          sx={{
            minHeight: `${themeTokens.layout.appBarHeight}px`,
          }}
        >
          <Typography
            component="span"
            variant="h6"
            fontWeight={700}
          >
            {environment.appName}
          </Typography>
        </Toolbar>
      </AppBar>

      <Box component="main">
        <Container
          maxWidth={false}
          sx={{
            maxWidth: themeTokens.layout.contentMaxWidth,
            py: {
              xs: 3,
              md: 4,
            },
          }}
        >
          <Outlet />
        </Container>
      </Box>
    </Box>
  );
}