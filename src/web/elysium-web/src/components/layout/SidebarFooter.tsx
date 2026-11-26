import { useState } from 'react';
import type { ReactNode } from 'react';

import {
  DarkModeRounded,
  LightModeOutlined,
  SettingsOutlined,
} from '@mui/icons-material';
import {
  Box,
  ButtonBase,
  IconButton,
  Tooltip,
  Typography,
} from '@mui/material';
import { NavLink } from 'react-router-dom';

import { routePaths } from '../../routes/routePaths';
import { themeTokens } from '../../theme/tokens';
import { SidebarBloom } from '../brand/BlossomArt';

const chromeSx = {
  backgroundColor: 'rgba(255,255,255,0.6)',
  boxShadow:
    'inset 0 0 0 1px rgba(255,255,255,0.75), 0 6px 16px rgba(60, 55, 94, 0.07)',
} as const;

interface SidebarFooterProps {
  compact?: boolean;
}

/**
 * Footer of the sidebar. The expanded form carries the statement and theme
 * controls; the compact form keeps only settings so it never crowds the rail.
 */
export function SidebarFooter({ compact = false }: SidebarFooterProps) {
  if (compact) {
    return <SettingsLink />;
  }

  return (
    <Box sx={{ position: 'relative' }}>
      {/* Decorative bloom. Hidden from assistive technology and from short screens. */}
      <Box
        aria-hidden="true"
        sx={{
          mx: -1.5,
          mb: 0.5,
          opacity: 0.9,
          '@media (max-height: 800px)': {
            display: 'none',
          },
        }}
      >
        <SidebarBloom />
      </Box>

      <Typography
        sx={{
          maxWidth: 150,
          mt: 0.5,
          mb: 2,
          ml: 0.75,
          pl: 1.5,
          borderLeft: `1px solid ${themeTokens.color.line.strong}`,
          color: themeTokens.color.ink[800],
          fontFamily:
            '"Source Serif 4", "Newsreader", Georgia, "Times New Roman", serif',
          fontSize: '1.02rem',
          fontStyle: 'italic',
          letterSpacing: '0.005em',
          lineHeight: 1.4,
          // Short screens keep the controls and drop the sentence.
          '@media (max-height: 700px)': { display: 'none' },
        }}
      >
        A safer tomorrow is a kinder world.
      </Typography>

      <Box sx={{ display: 'flex', alignItems: 'center', gap: 1.5, pl: 0.5 }}>
        <ThemeControls />
        <SettingsLink />
      </Box>
    </Box>
  );
}

/**
 * Visual placeholder: only the light theme exists, so the selection is kept
 * locally and changes nothing. The dark theme will be wired in once it has been
 * designed and checked for contrast, rather than shipped half finished.
 */
function ThemeControls() {
  const [themeMode, setThemeMode] = useState<'light' | 'dark'>('light');

  return (
    <Box
      role="group"
      aria-label="Theme preference"
      sx={{
        display: 'inline-flex',
        p: 0.5,
        borderRadius: themeTokens.radius.pill,
        ...chromeSx,
      }}
    >
      <ThemeOption
        label="Use dark theme"
        selected={themeMode === 'dark'}
        onSelect={() => setThemeMode('dark')}
        icon={<DarkModeRounded />}
        color="#6C55DD"
      />

      <ThemeOption
        label="Use light theme"
        selected={themeMode === 'light'}
        onSelect={() => setThemeMode('light')}
        icon={<LightModeOutlined />}
        color="#9A6508"
      />
    </Box>
  );
}

function SettingsLink() {
  return (
    <Tooltip title="Settings" placement="right">
      <IconButton
        component={NavLink}
        to={routePaths.settings}
        aria-label="Open settings"
        sx={{
          width: 44,
          height: 44,
          color: themeTokens.color.ink[800],
          ...chromeSx,
          '&:hover': { backgroundColor: 'rgba(255,255,255,0.9)' },
        }}
      >
        <SettingsOutlined />
      </IconButton>
    </Tooltip>
  );
}

function ThemeOption({
  label,
  selected,
  onSelect,
  icon,
  color,
}: {
  label: string;
  selected: boolean;
  onSelect: () => void;
  icon: ReactNode;
  color: string;
}) {
  return (
    <ButtonBase
      type="button"
      aria-label={label}
      aria-pressed={selected}
      onClick={onSelect}
      sx={{
        display: 'grid',
        placeItems: 'center',
        width: 44,
        height: 44,
        borderRadius: themeTokens.radius.pill,
        color,
        backgroundColor: selected ? '#FFFFFF' : 'transparent',
        boxShadow: selected ? '0 4px 12px rgba(60, 55, 94, 0.14)' : 'none',
        '& svg': { fontSize: 21 },
      }}
    >
      {icon}
    </ButtonBase>
  );
}
