import { useState } from 'react';

import {
  AccessibilityNewRounded,
  LockOutlined,
  LogoutRounded,
  NotificationsNoneRounded,
  PersonOutlineRounded,
  PrivacyTipOutlined,
  SwapHorizRounded,
} from '@mui/icons-material';
import {
  Box,
  Divider,
  ListItemIcon,
  ListItemText,
  Menu,
  MenuItem,
  Typography,
} from '@mui/material';
import { Link as RouterLink, useNavigate } from 'react-router-dom';

import type { AppRole, WorkspaceKey } from '../../auth/auth.types';
import { useAuth } from '../../auth/useAuth';
import { workspaces } from '../../auth/workspaces';
import { roleLabels } from '../../types/roles';
import { themeTokens } from '../../theme/tokens';
import { ProfileIdentity } from './ProfileIdentity';

interface AccountMenuProps {
  /** Workspace currently on screen. */
  activeWorkspace: WorkspaceKey;
  /** Every workspace this person holds a role for. */
  heldWorkspaces: WorkspaceKey[];
}

const personalLinks = [
  { label: 'Profile settings', to: '/settings/profile', icon: <PersonOutlineRounded /> },
  { label: 'Notification preferences', to: '/settings/notifications', icon: <NotificationsNoneRounded /> },
  { label: 'Accessibility', to: '/settings/accessibility', icon: <AccessibilityNewRounded /> },
  { label: 'Security', to: '/settings/security', icon: <LockOutlined /> },
  { label: 'Privacy', to: '/settings/privacy', icon: <PrivacyTipOutlined /> },
];

/**
 * Personal account actions only. Administrator operations live under
 * /administration, never in this menu.
 */
export function AccountMenu({ activeWorkspace, heldWorkspaces }: AccountMenuProps) {
  const { user, logout } = useAuth();
  const navigate = useNavigate();
  const [anchor, setAnchor] = useState<HTMLElement | null>(null);

  if (!user) {
    return null;
  }

  const activeRole: AppRole = workspaces[activeWorkspace].role;
  const close = () => setAnchor(null);
  const others = heldWorkspaces.filter((key) => key !== activeWorkspace);

  const signOut = async () => {
    close();
    // Leave the (possibly protected) page first. Ending the session first would
    // make the route guard send the person to sign in for the page they just left.
    navigate('/dashboard', { replace: true });
    await logout();
  };

  return (
    <>
      <ProfileIdentity
        displayName={user.displayName}
        role={activeRole}
        expanded={Boolean(anchor)}
        onOpenAccount={(event) => setAnchor(event.currentTarget)}
      />

      <Menu
        anchorEl={anchor}
        open={Boolean(anchor)}
        onClose={close}
        anchorOrigin={{ vertical: 'bottom', horizontal: 'right' }}
        transformOrigin={{ vertical: 'top', horizontal: 'right' }}
        slotProps={{
          paper: {
            sx: { minWidth: 260, mt: 1, borderRadius: '16px' },
          },
          list: { 'aria-label': 'Account menu' },
        }}
      >
        <Box sx={{ px: 2, py: 1.25 }}>
          <Typography sx={{ fontWeight: 750, color: themeTokens.color.ink[950] }}>
            {user.displayName}
          </Typography>
          {user.email && (
            <Typography sx={{ fontSize: '0.8rem', color: themeTokens.color.ink[600], overflowWrap: 'anywhere' }}>
              {user.email}
            </Typography>
          )}
          <Typography sx={{ mt: 0.5, fontSize: '0.78rem', color: themeTokens.color.ink[700] }}>
            {workspaces[activeWorkspace].label} workspace &middot; {roleLabels[activeRole]}
          </Typography>
        </Box>

        <Divider />

        {personalLinks.map((link) => (
          <MenuItem
            key={link.to}
            component={RouterLink}
            to={link.to}
            onClick={close}
            sx={{ minHeight: 44 }}
          >
            <ListItemIcon>{link.icon}</ListItemIcon>
            <ListItemText>{link.label}</ListItemText>
          </MenuItem>
        ))}

        {others.length > 0 && <Divider />}

        {/* Only shown when the session holds several roles. Switching is a plain navigation: no new sign-in. */}
        {others.map((key) => (
          <MenuItem
            key={key}
            component={RouterLink}
            to={workspaces[key].path}
            onClick={close}
            sx={{ minHeight: 44 }}
          >
            <ListItemIcon>
              <SwapHorizRounded />
            </ListItemIcon>
            <ListItemText>Switch to {workspaces[key].label}</ListItemText>
          </MenuItem>
        ))}

        <Divider />

        <MenuItem onClick={() => void signOut()} sx={{ minHeight: 44 }}>
          <ListItemIcon>
            <LogoutRounded />
          </ListItemIcon>
          <ListItemText>Sign out</ListItemText>
        </MenuItem>
      </Menu>
    </>
  );
}
