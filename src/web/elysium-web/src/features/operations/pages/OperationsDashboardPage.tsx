import { Building2, Package, Users, Warehouse } from 'lucide-react';
import { Alert, Box, LinearProgress, Paper, Typography } from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import { LoadingState } from '../../../components/feedback/LoadingState';
import { PageLayout } from '../../../components/layout/PageLayout';
import { PageHeader } from '../../../components/layout/PageHeader';
import { PageCard } from '../../../components/page/PageCard';
import { SectionHeader } from '../../../components/page/SectionHeader';
import { StatCard } from '../../../components/page/StatCard';
import { useAccount } from '../../../hooks/useAccount';
import { routePaths } from '../../../routes/routePaths';
import { hasAnyRole, staffRoles, volunteerManageRoles } from '../../../types/roles';
import { themeTokens } from '../../../theme/tokens';
import {
  useInventory,
  useOrganisations,
  useShelters,
  useTasks,
  useVolunteers,
} from '../api/operationsQueries';
import { pagedTotal } from '../api/types';

export function OperationsDashboardPage() {
  const { primaryRole, roles } = useAccount();
  const shelters = useShelters();
  const inventory = useInventory(hasAnyRole(roles, staffRoles));
  const volunteers = useVolunteers(hasAnyRole(roles, volunteerManageRoles));
  const tasks = useTasks(hasAnyRole(roles, volunteerManageRoles));
  const organisations = useOrganisations(
    hasAnyRole(roles, ['PartnerOfficer', 'SystemAdministrator'] as const),
  );

  const shelterItems = shelters.data?.items ?? [];
  const openShelters = shelterItems.filter((s) =>
    s.status.toLowerCase().includes('open'),
  ).length;
  const totalCapacity = shelterItems.reduce((sum, s) => sum + s.capacity, 0);
  const totalOccupancy = shelterItems.reduce((sum, s) => sum + s.occupancy, 0);
  const occupancyPct =
    totalCapacity > 0 ? Math.round((totalOccupancy / totalCapacity) * 100) : 0;

  const inventoryItems = inventory.data?.items ?? [];
  const lowStock = inventoryItems.filter((row) => row.availableQuantity <= 0).length;

  if (shelters.isPending && inventory.isPending) {
    return <LoadingState variant="skeleton" message="Loading operations…" />;
  }

  return (
    <PageLayout>
      <PageCard>
        <PageHeader
          title="Operations dashboard"
          subtitle={`Signed in as ${primaryRole}. Live figures from Shelters, Resources and Volunteers.`}
        />

        {(shelters.isError || inventory.isError) && (
          <Alert severity="error" sx={{ mt: 2 }}>
            Some operational data could not be loaded. Confirm you are signed in
            with a role that can call those services.
          </Alert>
        )}

        <Box
          sx={{
            display: 'grid',
            gridTemplateColumns: {
              xs: '1fr',
              sm: 'repeat(2, minmax(0, 1fr))',
              lg: 'repeat(4, minmax(0, 1fr))',
            },
            gap: 1.5,
            mt: 2,
          }}
        >
          <StatCard
            label="Shelters"
            value={pagedTotal(shelters.data)}
            hint={`${openShelters} marked open`}
            icon={<Building2 size={18} />}
            tone="info"
          />
          <StatCard
            label="Shelter occupancy"
            value={`${occupancyPct}%`}
            hint={`${totalOccupancy} / ${totalCapacity}`}
            icon={<Users size={18} />}
            tone={occupancyPct > 85 ? 'warning' : 'default'}
          />
          <StatCard
            label="Inventory rows"
            value={pagedTotal(inventory.data)}
            hint={`${lowStock} at or below zero`}
            icon={<Warehouse size={18} />}
            tone={lowStock > 0 ? 'critical' : 'success'}
          />
          {hasAnyRole(roles, volunteerManageRoles) ? (
            <StatCard
              label="Volunteers"
              value={pagedTotal(volunteers.data)}
              hint={`${pagedTotal(tasks.data)} tasks`}
              icon={<Package size={18} />}
            />
          ) : (
            <StatCard
              label="Organisations"
              value={organisations.data?.total ?? organisations.data?.items.length ?? '—'}
              icon={<Building2 size={18} />}
            />
          )}
        </Box>

        <Paper
          elevation={0}
          sx={{
            mt: 3,
            p: 2,
            border: `1px solid ${themeTokens.color.line.default}`,
            borderRadius: themeTokens.radius.card,
          }}
        >
          <SectionHeader
            title="Shelter capacity"
            subtitle="Occupancy against capacity from the Operations service."
            action={
              <Typography
                component={RouterLink}
                to={routePaths.operations.shelters}
                sx={{ color: 'var(--primary)', fontWeight: 600, fontSize: '0.85rem' }}
              >
                Manage shelters
              </Typography>
            }
          />
          <Box sx={{ mt: 2 }}>
            <LinearProgress
              variant="determinate"
              value={Math.min(occupancyPct, 100)}
              sx={{
                height: 10,
                borderRadius: 999,
                backgroundColor: 'var(--surface-secondary)',
                '& .MuiLinearProgress-bar': {
                  backgroundColor:
                    occupancyPct > 85 ? 'var(--warning)' : 'var(--primary)',
                },
              }}
            />
            <Typography
              sx={{ mt: 1, color: themeTokens.color.ink[600], fontSize: '0.8rem' }}
            >
              {totalOccupancy} people housed of {totalCapacity} places
            </Typography>
          </Box>
        </Paper>
      </PageCard>
    </PageLayout>
  );
}
