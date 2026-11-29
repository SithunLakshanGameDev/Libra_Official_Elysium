import { useState } from 'react';
import type { FormEvent } from 'react';

import { Bell, Menu, Moon, Search, Sun } from 'lucide-react';
import {
  Badge,
  Box,
  IconButton,
  InputAdornment,
  OutlinedInput,
  useMediaQuery,
} from '@mui/material';
import { Link as RouterLink, useNavigate } from 'react-router-dom';

import { IdentityAccount } from '../../features/identity/IdentityAccount';
import { useThemeMode } from '../../theme/ThemeModeContext';
import { routePaths } from '../../routes/routePaths';
import { layoutBreakpoints } from '../../theme/layoutBreakpoints';
import { themeTokens } from '../../theme/tokens';

interface AppHeaderProps {
  /** Shown only when the navigation is a drawer. */
  menuButtonRef?: React.Ref<HTMLButtonElement>;
  onOpenMenu?: () => void;
  hasUnreadAlerts?: boolean;
}

export function AppHeader({
  menuButtonRef,
  onOpenMenu,
  hasUnreadAlerts = false,
}: AppHeaderProps) {
  const navigate = useNavigate();
  const { resolved, setPreference, preference } = useThemeMode();
  const [term, setTerm] = useState('');
  const isCompactHeader = !useMediaQuery(
    `(min-width:${layoutBreakpoints.drawer}px)`,
    { noSsr: true },
  );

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
        position: 'sticky',
        top: 0,
        zIndex: 10,
        display: 'grid',
        gridTemplateColumns: onOpenMenu
          ? 'auto minmax(0, 1fr) auto'
          : 'minmax(0, 1fr) auto',
        alignItems: 'center',
        gap: { xs: 1, sm: 1.5, lg: 2 },
        minHeight: themeTokens.layout.headerHeight,
        minWidth: 0,
        backgroundColor: 'var(--header-bg)',
        backgroundImage: themeTokens.gradient.glass,
        backdropFilter: themeTokens.glass.filter,
        WebkitBackdropFilter: themeTokens.glass.filter,
        borderBottom: `1px solid var(--glass-border)`,
        mx: { xs: -1.5, sm: -2, lg: -2.5 },
        px: { xs: 1.5, sm: 2, lg: 2.5 },
        mb: 2,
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
          <Menu size={18} strokeWidth={1.75} />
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
          placeholder={
            isCompactHeader
              ? 'Search…'
              : 'Search resources, requests or news'
          }
          inputProps={{
            'aria-label': 'Search resources, requests or news',
            enterKeyHint: 'search',
          }}
          startAdornment={
            <InputAdornment position="start">
              <Search size={18} strokeWidth={1.75} aria-hidden="true" />
            </InputAdornment>
          }
          sx={{
            width: '100%',
            maxWidth: { xs: '100%', md: 560 },
            minHeight: 44,
            height: 44,
            fontSize: '0.875rem',
            borderRadius: themeTokens.radius.control,
            backgroundColor: 'var(--input-bg)',

            '& .MuiOutlinedInput-notchedOutline': {
              borderColor: themeTokens.color.line.default,
            },
            '&:hover .MuiOutlinedInput-notchedOutline': {
              borderColor: themeTokens.color.line.strong,
            },
            '&.Mui-focused .MuiOutlinedInput-notchedOutline': {
              borderWidth: '1.5px',
              borderColor: themeTokens.color.brand.teal,
            },
            '& input::placeholder': {
              overflow: 'hidden',
              textOverflow: 'ellipsis',
              whiteSpace: 'nowrap',
              color: themeTokens.color.ink[500],
              opacity: 1,
            },
          }}
        />
      </Box>

      <Box
        sx={{
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'flex-end',
          gap: { xs: 0.5, sm: 1 },
          minWidth: 0,
        }}
      >
        <IconButton
          type="button"
          aria-label="Toggle color theme"
          onClick={() =>
            setPreference(
              preference === 'light'
                ? 'dark'
                : preference === 'dark'
                  ? 'system'
                  : 'light',
            )
          }
          sx={{ width: 44, height: 44, color: themeTokens.color.ink[800] }}
        >
          {resolved === 'dark' ? (
            <Sun size={18} strokeWidth={1.75} aria-hidden="true" />
          ) : (
            <Moon size={18} strokeWidth={1.75} aria-hidden="true" />
          )}
        </IconButton>

        <IconButton
          component={RouterLink}
          to={`${routePaths.news}?type=alert`}
          aria-label={
            hasUnreadAlerts
              ? 'Notifications: new alerts available'
              : 'Notifications'
          }
          sx={{
            width: 44,
            height: 44,
            color: themeTokens.color.ink[800],
            '&:hover': {
              color: themeTokens.color.brand.teal,
              backgroundColor: themeTokens.color.surface.selected,
            },
          }}
        >
          {hasUnreadAlerts ? (
            <Badge
              variant="dot"
              overlap="circular"
              sx={{
                '& .MuiBadge-badge': {
                  backgroundColor: themeTokens.color.semantic.critical,
                  boxShadow: '0 0 0 2px var(--app-bg)',
                },
              }}
            >
              <Bell size={18} strokeWidth={1.75} aria-hidden="true" />
            </Badge>
          ) : (
            <Bell size={18} strokeWidth={1.75} aria-hidden="true" />
          )}
        </IconButton>

        <IdentityAccount />
      </Box>
    </Box>
  );
}
