import { useRef, useState } from 'react';

import { ChevronDown, Settings, UserRound } from 'lucide-react';
import {
  Avatar,
  Box,
  ButtonBase,
  ListItemIcon,
  ListItemText,
  Menu,
  MenuItem,
  Typography,
} from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import { roleLabels, type AppRole } from '../../types/roles';
import { roleAccents } from '../../theme/roleAccents';
import { themeTokens } from '../../theme/tokens';
import { routePaths } from '../../routes/routePaths';

interface ProfileIdentityProps {
  displayName: string;
  role: AppRole;
  avatarUrl?: string;
  /** Opens the identity account dialog (sign-in / profile). */
  onOpenAccount?: () => void;
}

export function ProfileIdentity({
  displayName,
  role,
  avatarUrl,
  onOpenAccount,
}: ProfileIdentityProps) {
  const accent = roleAccents[role];
  const roleLabel = roleLabels[role];
  const [menuOpen, setMenuOpen] = useState(false);
  const anchorRef = useRef<HTMLButtonElement>(null);

  const closeMenu = () => setMenuOpen(false);

  return (
    <>
      <ButtonBase
        ref={anchorRef}
        type="button"
        onClick={() => setMenuOpen(true)}
        aria-haspopup="menu"
        aria-expanded={menuOpen}
        aria-label={`Open account menu for ${displayName}. Role: ${roleLabel}.`}
        sx={{
          display: 'flex',
          alignItems: 'center',
          gap: 1.25,
          minHeight: 44,
          px: 0.75,
          py: 0.25,
          borderRadius: themeTokens.radius.control,
          transition: `background-color ${themeTokens.motion.standard}ms ease`,
          '&:hover': {
            backgroundColor: themeTokens.color.canvas.cool,
          },
        }}
      >
        <Avatar
          src={avatarUrl}
          alt=""
          sx={{
            width: 36,
            height: 36,
            border: `1.5px solid ${accent.main}`,
            backgroundColor: accent.soft,
            color: themeTokens.color.ink[900],
            fontSize: '0.8125rem',
            fontWeight: 700,
          }}
        >
          {getInitials(displayName)}
        </Avatar>

        <Box
          sx={{
            display: {
              xs: 'none',
              sm: 'block',
            },
            minWidth: 0,
            textAlign: 'left',
          }}
        >
          <Typography
            component="span"
            sx={{
              display: 'block',
              maxWidth: 160,
              overflow: 'hidden',
              color: themeTokens.color.ink[900],
              fontSize: '0.875rem',
              fontWeight: 600,
              lineHeight: 1.25,
              textOverflow: 'ellipsis',
              whiteSpace: 'nowrap',
            }}
          >
            {displayName}
          </Typography>

          <Typography
            component="span"
            aria-hidden="true"
            sx={{
              display: 'block',
              color: themeTokens.color.ink[600],
              fontSize: '0.72rem',
              lineHeight: 1.25,
            }}
          >
            {roleLabel}
          </Typography>
        </Box>

        <ChevronDown
          size={16}
          strokeWidth={1.75}
          aria-hidden="true"
          color={themeTokens.color.ink[600]}
        />
      </ButtonBase>

      <Menu
        anchorEl={anchorRef.current}
        open={menuOpen}
        onClose={closeMenu}
        anchorOrigin={{ vertical: 'bottom', horizontal: 'right' }}
        transformOrigin={{ vertical: 'top', horizontal: 'right' }}
        slotProps={{
          paper: {
            sx: {
              mt: 1,
              minWidth: 200,
              border: `1px solid ${themeTokens.color.line.default}`,
              borderRadius: themeTokens.radius.control,
              boxShadow: themeTokens.shadow.surface,
            },
          },
        }}
      >
        <MenuItem
          onClick={() => {
            closeMenu();
            onOpenAccount?.();
          }}
          sx={{ minHeight: 44, gap: 1 }}
        >
          <ListItemIcon sx={{ minWidth: 36, color: themeTokens.color.ink[700] }}>
            <UserRound size={18} strokeWidth={1.75} />
          </ListItemIcon>
          <ListItemText
            primary="Account"
            slotProps={{
              primary: {
                sx: { fontSize: '0.875rem', fontWeight: 500 },
              },
            }}
          />
        </MenuItem>

        <MenuItem
          component={RouterLink}
          to={routePaths.settings}
          onClick={closeMenu}
          sx={{ minHeight: 44, gap: 1 }}
        >
          <ListItemIcon sx={{ minWidth: 36, color: themeTokens.color.ink[700] }}>
            <Settings size={18} strokeWidth={1.75} />
          </ListItemIcon>
          <ListItemText
            primary="Settings"
            slotProps={{
              primary: {
                sx: { fontSize: '0.875rem', fontWeight: 500 },
              },
            }}
          />
        </MenuItem>
      </Menu>
    </>
  );
}

function getInitials(displayName: string): string {
  const initials = displayName
    .trim()
    .split(/\s+/)
    .filter(Boolean)
    .slice(0, 2)
    .map((part) => part[0]?.toUpperCase())
    .join('');

  return initials || '?';
}
