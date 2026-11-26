import { useState } from 'react';
import type { FormEvent } from 'react';

import MenuRoundedIcon from '@mui/icons-material/MenuRounded';
import NotificationsNoneRoundedIcon from '@mui/icons-material/NotificationsNoneRounded';
import SearchRoundedIcon from '@mui/icons-material/SearchRounded';
import {
  Badge,
  Box,
  Button,
  IconButton,
  InputAdornment,
  OutlinedInput,
} from '@mui/material';
import { Link as RouterLink, useLocation, useNavigate } from 'react-router-dom';

import type { WorkspaceKey } from '../../auth/auth.types';
import { loginPathFor } from '../../auth/returnTo';
import { useAuth } from '../../auth/useAuth';
import { routePaths } from '../../routes/routePaths';
import { themeTokens } from '../../theme/tokens';
import { AccountMenu } from './AccountMenu';

interface AppHeaderProps {
  /** Shown only when the navigation is a drawer. */
  menuButtonRef?: React.Ref<HTMLButtonElement>;
  onOpenMenu?: () => void;
  activeWorkspace: WorkspaceKey;
  heldWorkspaces: WorkspaceKey[];
}

export function AppHeader({
  menuButtonRef,
  onOpenMenu,
  activeWorkspace,
  heldWorkspaces,
}: AppHeaderProps) {
  const navigate = useNavigate();
  const location = useLocation();
  const { isAuthenticated, status } = useAuth();
  // While the session is being restored, show neither set of buttons, so the
  // header does not flicker from "Sign in" to the account menu.
  const restoring = status === 'initializing';
  const here = `${location.pathname}${location.search}`;
  const [term, setTerm] = useState('');

  const submitSearch = (event: FormEvent) => {
    event.preventDefault();

    const trimmed = term.trim();

    if (trimmed) {
      navigate(`${routePaths.search}?q=${encodeURIComponent(trimmed)}`);
    }
  };

  return (
    <Box
      component="header"
      sx={{
        position: { xs: 'sticky', lg: 'static' },
        top: 0,
        zIndex: 10,
        display: 'grid',
        gridTemplateColumns: onOpenMenu
          ? 'auto minmax(0, 1fr) auto'
          : 'minmax(0, 1fr) auto',
        alignItems: 'center',
        gap: { xs: 1, sm: 1.5, lg: 2 },
        minHeight: themeTokens.layout.headerHeight,
        // Keeps headings and focused elements from sliding under the sticky bar.
        backgroundColor: 'rgba(247, 246, 252, 0.94)',
        '@media (min-width: 1024px)': {
          position: 'static',
          backgroundColor: 'transparent',
        },
      }}
    >
      {onOpenMenu && (
        <IconButton
          ref={menuButtonRef}
          type="button"
          aria-label="Open navigation menu"
          onClick={onOpenMenu}
          sx={{
            width: 44,
            height: 44,
            color: themeTokens.color.ink[900],
          }}
        >
          <MenuRoundedIcon />
        </IconButton>
      )}

      <Box
        component="form"
        role="search"
        onSubmit={submitSearch}
        sx={{ minWidth: 0 }}
      >
        <OutlinedInput
          type="search"
          value={term}
          onChange={(event) => setTerm(event.target.value)}
          placeholder="Search resources, requests or news"
          inputProps={{
            'aria-label': 'Search resources, requests or news',
            enterKeyHint: 'search',
          }}
          startAdornment={
            <InputAdornment position="start">
              <SearchRoundedIcon aria-hidden="true" />
            </InputAdornment>
          }
          sx={{
            width: '100%',
            maxWidth: 656,
            height: 44,
            fontSize: '0.9rem',
            borderRadius: themeTokens.radius.pill,
            backgroundColor: 'rgba(255, 255, 255, 0.9)',
            boxShadow: '0 8px 24px rgba(72, 62, 104, 0.06)',

            '& .MuiOutlinedInput-notchedOutline': {
              borderColor: themeTokens.color.line.default,
            },
            '&:hover .MuiOutlinedInput-notchedOutline': {
              borderColor: themeTokens.color.line.strong,
            },
            '&.Mui-focused .MuiOutlinedInput-notchedOutline': {
              borderWidth: '2px',
              borderColor: themeTokens.color.focus,
            },
            '& input::placeholder': {
              overflow: 'hidden',
              textOverflow: 'ellipsis',
              whiteSpace: 'nowrap',
            },
          }}
        />
      </Box>

      <Box
        sx={{
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'flex-end',
          gap: { xs: 0, sm: 1.5 },
        }}
      >
        {isAuthenticated && (
          <IconButton
            component={RouterLink}
            to={`${routePaths.news}?type=alert`}
            aria-label="Notifications: new alerts available"
            sx={{
              width: 44,
              height: 44,
              color: themeTokens.color.ink[900],
            }}
          >
            <Badge
              variant="dot"
              overlap="circular"
              sx={{
                '& .MuiBadge-badge': {
                  backgroundColor: themeTokens.color.brand.rose,
                  boxShadow: '0 0 0 2px #FFFFFF',
                },
              }}
            >
              <NotificationsNoneRoundedIcon />
            </Badge>
          </IconButton>
        )}

        {isAuthenticated && (
          <AccountMenu
            activeWorkspace={activeWorkspace}
            heldWorkspaces={heldWorkspaces}
          />
        )}

        {!isAuthenticated && !restoring && (
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
            <Button
              component={RouterLink}
              to={loginPathFor(here)}
              variant="outlined"
              sx={{ minHeight: 44, px: { xs: 1.75, sm: 2.5 }, whiteSpace: 'nowrap' }}
            >
              Sign in
            </Button>
            <Button
              component={RouterLink}
              to="/signup"
              variant="contained"
              sx={{
                display: { xs: 'none', sm: 'inline-flex' },
                minHeight: 44,
                px: 2.5,
                whiteSpace: 'nowrap',
                background: themeTokens.gradient.roseAction,
                '&:hover': { background: themeTokens.gradient.roseAction, filter: 'brightness(0.96)' },
              }}
            >
              Create account
            </Button>
          </Box>
        )}
      </Box>
    </Box>
  );
}
