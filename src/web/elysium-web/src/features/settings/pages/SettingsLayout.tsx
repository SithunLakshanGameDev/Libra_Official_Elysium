import { Box, List, ListItemButton, ListItemText } from '@mui/material';
import { NavLink, Outlet } from 'react-router-dom';

import { PageHeader } from '../../../components/layout/PageHeader';
import { PageLayout } from '../../../components/layout/PageLayout';
import { PageCard } from '../../../components/page/PageCard';
import { themeTokens } from '../../../theme/tokens';
import { settingsSections } from '../settingsSections';

/** Shell for /settings/*. Sections are placeholders until the Identity contract is final. */
export function SettingsLayout() {
  return (
    <PageLayout>
      <PageCard labelledBy="settings-title">
        <PageHeader id="settings-title" title="Settings" subtitle="Manage your account, privacy and how Elysium works for you." />

        <Box
          sx={{
            display: 'grid',
            gridTemplateColumns: { xs: 'minmax(0, 1fr)', md: '220px minmax(0, 1fr)' },
            gap: 3,
            mt: 3,
          }}
        >
          <List component="nav" aria-label="Settings sections" disablePadding sx={{ display: 'grid', gap: 0.5, alignContent: 'start' }}>
            {settingsSections.map((section) => (
              <ListItemButton
                key={section.key}
                component={NavLink}
                to={section.path}
                sx={{
                  minHeight: 44,
                  borderRadius: '12px',
                  '&.active': {
                    backgroundColor: themeTokens.color.surface.selected,
                    '& .MuiListItemText-primary': { fontWeight: 750 },
                  },
                }}
              >
                <ListItemText primary={section.label} />
              </ListItemButton>
            ))}
          </List>

          <Box component="section" aria-live="polite" sx={{ minWidth: 0 }}>
            <Outlet />
          </Box>
        </Box>
      </PageCard>
    </PageLayout>
  );
}
