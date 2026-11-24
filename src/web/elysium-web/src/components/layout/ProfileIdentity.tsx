import KeyboardArrowDownRoundedIcon from '@mui/icons-material/KeyboardArrowDownRounded';
import {
  Avatar,
  Box,
  ButtonBase,
  Tooltip,
  Typography,
} from '@mui/material';

import { roleLabels, type AppRole } from '../../types/roles';
import { roleAccents } from '../../theme/roleAccents';
import { themeTokens } from '../../theme/tokens';

interface ProfileIdentityProps {
  displayName: string;
  role: AppRole;
  avatarUrl?: string;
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

  return (
    <Tooltip title={`Signed in as ${roleLabel}`}>
      <ButtonBase
        type="button"
        onClick={onOpenAccount}
        aria-label={`Open account menu for ${displayName}. Role: ${roleLabel}.`}
        sx={{
          display: 'flex',
          alignItems: 'center',
          gap: 1.25,
          minHeight: 48,
          px: 0.75,
          borderRadius: themeTokens.radius.pill,
        }}
      >
        <Avatar
          src={avatarUrl}
          alt=""
          sx={{
            width: 40,
            height: 40,
            border: `2px solid ${accent.main}`,
            backgroundColor: accent.soft,
            color: themeTokens.color.ink[950],
            boxShadow: `0 0 12px ${accent.glow}`,
            fontSize: '0.875rem',
            fontWeight: 750,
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
              maxWidth: 170,
              overflow: 'hidden',
              color: 'text.primary',
              fontSize: '0.92rem',
              fontWeight: 650,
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
              color: 'text.secondary',
              fontSize: '0.74rem',
              lineHeight: 1.25,
            }}
          >
            {roleLabel}
          </Typography>
        </Box>

        <KeyboardArrowDownRoundedIcon
          aria-hidden="true"
          sx={{
            color: 'text.secondary',
            fontSize: 19,
          }}
        />
      </ButtonBase>
    </Tooltip>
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
