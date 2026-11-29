import { useState } from 'react';
import type { FormEvent } from 'react';

import { Bell, Menu, Moon, Phone, Search, Sun } from 'lucide-react';
import {
  Badge,
  Box,
  Button,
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

const emergencyCallButtonSx = {
  minWidth: 0,
  minHeight: 40,
  px: { xs: 1, sm: 1.25 },
  gap: 0.5,
  borderRadius: themeTokens.radius.pill,
  border: '1px solid var(--danger-border)',
  backgroundColor: 'var(--danger-bg)',
  color: 'var(--critical)',
  fontSize: '0.78rem',
  fontWeight: 700,
  lineHeight: 1,
  whiteSpace: 'nowrap',
  textDecoration: 'none',
  backdropFilter: themeTokens.glass.filter,
  WebkitBackdropFilter: themeTokens.glass.filter,
  '[data-theme="dark"] &': {
    color: '#ffffff',
  },
  '&:hover': {
    backgroundColor: 'var(--danger-bg-strong)',
    borderColor: 'var(--critical)',
  },
  '&:focus-visible': {
    outline: `2px solid ${themeTokens.color.focus}`,
    outlineOffset: 2,
  },
} as const;

interface AppHeaderProps {
  /** Shown only when the navigation is a drawer. */
  menuButtonRef?: React.Ref<HTMLButtonElement>;
  onOpenMenu?: () => void;
  hasUnreadNotifications?: boolean;
}

export function AppHeader({
  menuButtonRef,
  onOpenMenu,
  hasUnreadNotifications = false,
}: AppHeaderProps) {
  const navigate = useNavigate();
  const { resolved, setPreference } = useThemeMode();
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
        backgroundColor: 'transparent',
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
          gap: { xs: 0.75, sm: 1 },
          minWidth: 0,
        }}
      >
        <Box
          sx={{
            display: 'flex',
            alignItems: 'center',
            gap: 0.75,
            flexShrink: 0,
          }}
        >
          <Button
            component="a"
            href="tel:119"
            aria-label="Call emergency police 119"
            startIcon={
              <Phone size={14} strokeWidth={2} aria-hidden="true" />
            }
            sx={emergencyCallButtonSx}
          >
            Call 119
          </Button>
          <Button
            component="a"
            href="tel:1990"
            aria-label="Call emergency ambulance 1990"
            startIcon={
              <Phone size={14} strokeWidth={2} aria-hidden="true" />
            }
            sx={emergencyCallButtonSx}
          >
            1990
          </Button>
        </Box>

        <Box
          component="nav"
          aria-label="Account controls"
          sx={{
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'flex-end',
            gap: { xs: 0.25, sm: 0.5 },
            minWidth: 0,
            px: { xs: 0.5, sm: 0.75 },
            py: 0.35,
            borderRadius: themeTokens.radius.pill,
            border: '1px solid var(--glass-border)',
            backgroundColor: 'transparent',
            backdropFilter: themeTokens.glass.filter,
            WebkitBackdropFilter: themeTokens.glass.filter,
            boxShadow: 'var(--glass-shadow)',
          }}
        >
          <IconButton
            type="button"
            aria-label="Toggle color theme"
            onClick={() =>
              setPreference(resolved === 'dark' ? 'light' : 'dark')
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
            to={routePaths.notifications}
            aria-label={
              hasUnreadNotifications
                ? 'Notifications: unread items'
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
            {hasUnreadNotifications ? (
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
    </Box>
  );
}
