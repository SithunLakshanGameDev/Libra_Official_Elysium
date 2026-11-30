import { KeyRound, LogIn, MonitorSmartphone, Palette, UserRound } from 'lucide-react';
import { Box, Typography } from '@mui/material';

import { PageHeader } from '../../../components/layout/PageHeader';
import { PageLayout } from '../../../components/layout/PageLayout';
import { PillTabs } from '../../../components/page/Controls';
import { EmptyState } from '../../../components/page/EmptyState';
import { PageCard } from '../../../components/page/PageCard';
import { useQueryState } from '../../../hooks/useQueryState';
import { themeTokens } from '../../../theme/tokens';
import { useSignedInAccount } from '../api/settingsQueries';
import { DisplaySettingsForm } from '../components/DisplaySettingsForm';
import { ProfileSettingsForm } from '../components/ProfileSettingsForm';
import { SecuritySettingsForm } from '../components/SecuritySettingsForm';
import { SessionsPanel } from '../components/SessionsPanel';

const tabs = ['profile', 'security', 'sessions', 'display'] as const;
type Tab = (typeof tabs)[number];

const iconProps = { size: 16, strokeWidth: 1.75, 'aria-hidden': true } as const;

const tabOptions = [
  { value: 'profile' as const, label: 'Profile', icon: <UserRound {...iconProps} /> },
  { value: 'security' as const, label: 'Security', icon: <KeyRound {...iconProps} /> },
  { value: 'sessions' as const, label: 'Sessions', icon: <MonitorSmartphone {...iconProps} /> },
  { value: 'display' as const, label: 'Display', icon: <Palette {...iconProps} /> },
];

const panelTitles: Record<Tab, { title: string; description: string }> = {
  profile: { title: 'Profile', description: 'How responders and coordinators see and contact you.' },
  security: { title: 'Password', description: 'Change the password you use to sign in.' },
  sessions: { title: 'Sessions', description: 'Devices currently signed in to your account.' },
  display: { title: 'Display', description: 'Theme, time zone and how dates are shown.' },
};

const accountTabs: readonly Tab[] = ['profile', 'security', 'sessions'];

export function SettingsPage() {
  const [tab, setTab] = useQueryState<Tab>('tab', 'profile', tabs);
  const account = useSignedInAccount();
  const needsSignIn = account === null && accountTabs.includes(tab);

  return (
    <PageLayout>
      <PageHeader title="Settings" subtitle="Manage your account, security and display preferences." />

      <PillTabs value={tab} onChange={setTab} options={tabOptions} ariaLabel="Settings sections" idPrefix="settings" />

      <PageCard labelledBy="settings-panel-title">
        <Box id="settings-panel" role="tabpanel" aria-labelledby={`settings-tab-${tab}`}>
          <Typography
            id="settings-panel-title"
            component="h2"
            sx={{
              color: themeTokens.color.ink[900],
              fontFamily: themeTokens.typography.heading,
              fontSize: '1.18rem',
              fontWeight: 700,
            }}
          >
            {panelTitles[tab].title}
          </Typography>
          <Typography sx={{ mt: 0.5, mb: 3, color: themeTokens.color.ink[600], fontSize: '0.9rem' }}>
            {panelTitles[tab].description}
          </Typography>

          {needsSignIn ? (
            <EmptyState
              icon={<LogIn size={26} strokeWidth={1.75} aria-hidden="true" />}
              title="Sign in to manage your account"
              message="Use Sign in at the top of the page. Your profile, password and sessions appear here once you are signed in."
            />
          ) : (
            <>
              {tab === 'profile' && <ProfileSettingsForm />}
              {tab === 'security' && <SecuritySettingsForm />}
              {tab === 'sessions' && <SessionsPanel />}
              {tab === 'display' && <DisplaySettingsForm />}
            </>
          )}
        </Box>
      </PageCard>
    </PageLayout>
  );
}
