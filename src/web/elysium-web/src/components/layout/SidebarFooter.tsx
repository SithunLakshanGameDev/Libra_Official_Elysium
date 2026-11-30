import { Settings } from 'lucide-react';
import {
  Box,
  ListItemButton,
  ListItemIcon,
  ListItemText,
  Tooltip,
} from '@mui/material';
import { NavLink, useLocation } from 'react-router-dom';

import { routePaths } from '../../routes/routePaths';
import {
  NAV_ICON_SIZE,
  NAV_ICON_STROKE,
  navItemButtonSx,
  navItemLabelSx,
} from './navItemStyles';

interface SidebarFooterProps {
  compact?: boolean;
  onNavigate?: () => void;
}

/**
 * Bottom utility row: Settings only. Help lives in utilityItems above this.
 */
export function SidebarFooter({
  compact = false,
  onNavigate,
}: SidebarFooterProps) {
  const { pathname } = useLocation();
  const current =
    pathname === routePaths.settings ||
    pathname.startsWith(`${routePaths.settings}/`);

  const button = (
    <ListItemButton
      component={NavLink}
      to={routePaths.settings}
      onClick={onNavigate}
      selected={current}
      aria-current={current ? 'page' : undefined}
      aria-label={compact ? 'Settings' : undefined}
      sx={navItemButtonSx(compact)}
    >
      <ListItemIcon
        sx={{
          minWidth: compact ? 0 : 34,
          justifyContent: compact ? 'center' : 'flex-start',
          color: 'inherit',
        }}
      >
        <Settings
          size={NAV_ICON_SIZE}
          strokeWidth={current ? 2 : NAV_ICON_STROKE}
          aria-hidden="true"
        />
      </ListItemIcon>

      {!compact && (
        <ListItemText
          primary="Settings"
          sx={{ flex: '0 1 auto', m: 0 }}
          slotProps={{
            primary: {
              noWrap: true,
              sx: navItemLabelSx(current),
            },
          }}
        />
      )}
    </ListItemButton>
  );

  return compact ? (
    <Tooltip title="Settings" placement="right">
      {button}
    </Tooltip>
  ) : (
    <Box>{button}</Box>
  );
}
