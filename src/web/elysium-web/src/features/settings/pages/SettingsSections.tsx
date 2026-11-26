import type { ReactNode } from 'react';

import { Box, Button, Typography } from '@mui/material';
import { useNavigate } from 'react-router-dom';

import { useAuth } from '../../../auth/useAuth';
import { workspaces, workspacesForUser } from '../../../auth/workspaces';
import { roleLabels } from '../../../types/roles';
import { themeTokens } from '../../../theme/tokens';
import { settingsSections } from '../settingsSections';

function Section({ sectionKey, children, note }: { sectionKey: string; children?: ReactNode; note?: string }) {
  const section = settingsSections.find((entry) => entry.key === sectionKey);

  return (
    <Box sx={{ display: 'grid', gap: 1.5, maxWidth: 560 }}>
      <Box>
        <Typography component="h2" sx={{ fontSize: '1.2rem', fontWeight: 750, color: themeTokens.color.ink[950] }}>
          {section?.label}
        </Typography>
        <Typography sx={{ mt: 0.5, color: themeTokens.color.ink[700], fontSize: '0.9rem' }}>
          {section?.description}
        </Typography>
      </Box>

      {children}

      {note && (
        <Typography sx={{ fontSize: '0.84rem', color: themeTokens.color.ink[600] }}>{note}</Typography>
      )}
    </Box>
  );
}

function Fact({ label, value }: { label: string; value: string }) {
  return (
    <Box sx={{ display: 'grid', gridTemplateColumns: { xs: '1fr', sm: '160px 1fr' }, gap: { xs: 0, sm: 2 }, py: 1, borderBottom: `1px solid ${themeTokens.color.line.subtle}` }}>
      <Typography sx={{ fontSize: '0.84rem', color: themeTokens.color.ink[600] }}>{label}</Typography>
      <Typography sx={{ fontSize: '0.92rem', fontWeight: 650, overflowWrap: 'anywhere' }}>{value}</Typography>
    </Box>
  );
}

export function ProfileSettings() {
  const { user } = useAuth();
  const held = workspacesForUser(user);

  return (
    <Section sectionKey="profile" note="Editing your profile arrives with the Identity Service. Contact support if something here is wrong.">
      <Box>
        <Fact label="Display name" value={user?.displayName ?? ''} />
        <Fact label="Email address" value={user?.email ?? 'Not provided'} />
        <Fact
          label={held.length > 1 ? 'Roles' : 'Role'}
          value={user?.roles.map((role) => roleLabels[role]).join(', ') ?? ''}
        />
        {held.length > 1 && (
          <Fact
            label="Workspaces"
            value={held.map((key) => workspaces[key].label).join(', ')}
          />
        )}
      </Box>
    </Section>
  );
}

export function NotificationSettings() {
  return (
    <Section sectionKey="notifications" note="Preferred contact method and request updates will be set here once notification preferences are available." />
  );
}

export function AccessibilitySettings() {
  return (
    <Section sectionKey="accessibility" note="Elysium follows your device's reduced-motion setting. Language and region options will appear here when they are available." />
  );
}

export function SecuritySettings() {
  const { logout } = useAuth();
  const navigate = useNavigate();

  return (
    <Section sectionKey="security" note="Changing your password and reviewing active sessions arrives with the Identity Service.">
      <Box>
        <Button
          type="button"
          variant="outlined"
          sx={{ minHeight: 44 }}
          onClick={async () => {
            // Leave the protected page first, then end the session.
            navigate('/dashboard', { replace: true });
            await logout();
          }}
        >
          Sign out
        </Button>
      </Box>
    </Section>
  );
}

export function PrivacySettings() {
  return (
    <Section sectionKey="privacy" note="Location-sharing choices and access to your request history will be managed here." />
  );
}
