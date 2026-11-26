import { Box, Button, Typography } from '@mui/material';
import { Link as RouterLink, useLocation } from 'react-router-dom';

import { PermissionGuard } from '../../auth/PermissionGuard';
import { workspaceForPath, workspaces } from '../../auth/workspaces';
import { PageHeader } from '../../components/layout/PageHeader';
import { PageLayout } from '../../components/layout/PageLayout';
import { navigationByWorkspace, isCurrentRoute } from '../../components/layout/navigationItems';
import { PageCard } from '../../components/page/PageCard';
import { themeTokens } from '../../theme/tokens';

/**
 * Placeholder for every staff workspace page. The real screens belong to later
 * issues; this keeps the routes, role checks and navigation in place so they
 * can be replaced one page at a time.
 */
export function WorkspacePage() {
  const { pathname } = useLocation();
  const key = workspaceForPath(pathname);

  if (!key) {
    return null;
  }

  const workspace = workspaces[key];
  const items = navigationByWorkspace[key];
  const current = items.find((entry) => isCurrentRoute(entry, pathname));
  const isOverview = current?.end === true;
  const title = isOverview ? `${workspace.label} workspace` : (current?.label ?? workspace.label);

  // A page inside the workspace can need its own permission on top of the role.
  const page = (
    <PageLayout>
      <PageCard labelledBy="workspace-title">
        <PageHeader
          id="workspace-title"
          title={title}
          subtitle={
            isOverview
              ? 'This workspace is being built. The sections below are reserved.'
              : 'This page is reserved. Its functions arrive in a later release.'
          }
        />

        {isOverview ? (
          <Box
            component="ul"
            sx={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(min(100%, 220px), 1fr))', gap: 1.5, m: 0, mt: 2.5, p: 0, listStyle: 'none' }}
          >
            {items
              .filter((entry) => !entry.end && entry.path.startsWith(workspace.path))
              .map((entry) => (
                <Box component="li" key={entry.path}>
                  <Button
                    component={RouterLink}
                    to={entry.path}
                    fullWidth
                    variant="outlined"
                    sx={{ minHeight: 56, justifyContent: 'flex-start', px: 2 }}
                  >
                    {entry.label}
                  </Button>
                </Box>
              ))}
          </Box>
        ) : (
          <Typography sx={{ mt: 2, color: themeTokens.color.ink[700], fontSize: '0.92rem' }}>
            Nothing to show yet.
          </Typography>
        )}
      </PageCard>
    </PageLayout>
  );

  return current?.permissions ? (
    <PermissionGuard requireAll={current.permissions}>{page}</PermissionGuard>
  ) : (
    page
  );
}
