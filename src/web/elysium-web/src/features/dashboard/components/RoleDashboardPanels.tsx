import type { ReactNode } from 'react';

import {
  AlertTriangle,
  ArrowRight,
  Building2,
  ClipboardList,
  LayoutDashboard,
  Map,
  MapPinned,
  Megaphone,
  Users,
} from 'lucide-react';
import { Box, Button, Paper, Typography } from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import { PageHeader } from '../../../components/layout/PageHeader';
import { SampleDataNotice } from '../../../components/page/SampleDataNotice';
import { SectionHeader } from '../../../components/page/SectionHeader';
import { StatCard } from '../../../components/page/StatCard';
import { routePaths } from '../../../routes/routePaths';
import { cardSurfaceSx } from '../../../theme/surfaces';
import { themeTokens } from '../../../theme/tokens';
import {
  useShelters,
  useTasks,
  useVolunteers,
} from '../../operations/api/operationsQueries';
import { pagedTotal } from '../../operations/api/types';

function DashboardLinkGrid({
  links,
}: {
  links: Array<{
    title: string;
    description: string;
    path: string;
    icon: ReactNode;
  }>;
}) {
  return (
    <Box
      sx={{
        display: 'grid',
        gridTemplateColumns: {
          xs: 'minmax(0, 1fr)',
          sm: 'repeat(auto-fit, minmax(min(100%, 220px), 1fr))',
        },
        gap: 1.5,
        mt: 2,
      }}
    >
      {links.map((link) => (
        <Paper
          key={link.path}
          component={RouterLink}
          to={link.path}
          elevation={0}
          sx={{
            ...cardSurfaceSx,
            display: 'grid',
            gap: 0.75,
            p: 2,
            minHeight: 120,
            color: 'inherit',
            textDecoration: 'none',
            '&:hover': {
              borderColor: themeTokens.color.brand.teal,
              boxShadow: themeTokens.shadow.interactive,
            },
          }}
        >
          <Box sx={{ color: themeTokens.color.brand.teal }}>{link.icon}</Box>
          <Typography sx={{ fontWeight: 700, fontSize: '0.92rem' }}>
            {link.title}
          </Typography>
          <Typography
            sx={{ color: themeTokens.color.ink[600], fontSize: '0.78rem' }}
          >
            {link.description}
          </Typography>
        </Paper>
      ))}
    </Box>
  );
}

export function VolunteerCoordinatorDashboard() {
  const volunteers = useVolunteers(true);
  const tasks = useTasks(true);

  return (
    <Paper component="section" elevation={0} sx={{ ...cardSurfaceSx, p: 2.5 }}>
      <PageHeader
        title="Volunteer coordination"
        subtitle="Overview for volunteer programmes, tasks and published opportunities."
      />
      <SampleDataNotice title="Coordinator dashboard">
        Counts reflect live Operations API data where your role has access.
      </SampleDataNotice>
      <Box
        sx={{
          display: 'grid',
          gridTemplateColumns: {
            xs: '1fr',
            sm: 'repeat(2, minmax(0, 1fr))',
          },
          gap: 1.5,
          mt: 2,
        }}
      >
        <StatCard
          label="Volunteers"
          value={pagedTotal(volunteers.data)}
          hint="Registered in Operations"
        />
        <StatCard
          label="Tasks"
          value={pagedTotal(tasks.data)}
          hint="Open volunteer tasks"
        />
      </Box>
      <DashboardLinkGrid
        links={[
          {
            title: 'Volunteers',
            description: 'Verify applications and manage roster.',
            path: routePaths.operations.volunteers,
            icon: <Users size={20} strokeWidth={1.75} />,
          },
          {
            title: 'Tasks',
            description: 'Assign and track volunteer work.',
            path: routePaths.operations.tasks,
            icon: <ClipboardList size={20} strokeWidth={1.75} />,
          },
          {
            title: 'Opportunities',
            description: 'Publish shifts citizens can accept.',
            path: routePaths.opportunities,
            icon: <Megaphone size={20} strokeWidth={1.75} />,
          },
        ]}
      />
    </Paper>
  );
}

export function EmergencyCoordinatorDashboard() {
  const shelters = useShelters(true);
  const openShelters =
    shelters.data?.items?.filter((s) =>
      s.status.toLowerCase().includes('open'),
    ).length ?? 0;

  return (
    <Paper component="section" elevation={0} sx={{ ...cardSurfaceSx, p: 2.5 }}>
      <PageHeader
        title="Emergency coordination"
        subtitle="Jump to incidents, public alerts, shelters and the situation map."
      />
      <Box
        sx={{
          display: 'grid',
          gridTemplateColumns: {
            xs: '1fr',
            sm: 'repeat(2, minmax(0, 1fr))',
          },
          gap: 1.5,
          mt: 2,
        }}
      >
        <StatCard
          label="Shelters tracked"
          value={pagedTotal(shelters.data)}
          hint={`${openShelters} marked open`}
        />
      </Box>
      <DashboardLinkGrid
        links={[
          {
            title: 'Incidents',
            description: 'Incident board and linked assistance.',
            path: routePaths.incidents,
            icon: <AlertTriangle size={20} strokeWidth={1.75} />,
          },
          {
            title: 'Manage alerts',
            description: 'Verified public alert publishing.',
            path: routePaths.alertsManage,
            icon: <Megaphone size={20} strokeWidth={1.75} />,
          },
          {
            title: 'Shelters',
            description: 'Capacity and status across sites.',
            path: routePaths.operations.shelters,
            icon: <Building2 size={20} strokeWidth={1.75} />,
          },
          {
            title: 'Situation map',
            description: 'Geographic view of the response.',
            path: routePaths.map,
            icon: <Map size={20} strokeWidth={1.75} />,
          },
          {
            title: 'Affected areas',
            description: 'District boundaries for map layers.',
            path: routePaths.affectedAreas,
            icon: <MapPinned size={20} strokeWidth={1.75} />,
          },
        ]}
      />
    </Paper>
  );
}

export function ShelterAdministratorDashboard() {
  const shelters = useShelters(true);
  const managed = pagedTotal(shelters.data);

  return (
    <Paper component="section" elevation={0} sx={{ ...cardSurfaceSx, p: 2.5 }}>
      <PageHeader
        title="Shelter administration"
        subtitle="Sites you manage and quick actions for capacity."
      />
      <Box sx={{ mt: 2 }}>
        <StatCard
          label="Shelters in scope"
          value={managed}
          hint="From Operations shelters API"
        />
      </Box>
      <SectionHeader
        title="Quick links"
        subtitle="Open the dedicated shelter admin views."
        icon={<Building2 size={18} strokeWidth={1.75} />}
      />
      <DashboardLinkGrid
        links={[
          {
            title: 'My shelters',
            description: 'Your assigned shelter portfolio.',
            path: routePaths.sheltersMine,
            icon: <Building2 size={20} strokeWidth={1.75} />,
          },
          {
            title: 'All shelters',
            description: 'Organisation-wide shelter list.',
            path: routePaths.operations.shelters,
            icon: <LayoutDashboard size={20} strokeWidth={1.75} />,
          },
        ]}
      />
    </Paper>
  );
}

export function StaffDashboardSummary() {
  return (
    <Paper component="section" elevation={0} sx={{ ...cardSurfaceSx, p: 2.5 }}>
      <PageHeader
        title="Staff overview"
        subtitle="Operational metrics and tools live on the Operations dashboard."
      />
      <Typography
        sx={{
          mt: 1.5,
          color: themeTokens.color.ink[700],
          fontSize: '0.88rem',
          lineHeight: 1.5,
        }}
      >
        Use Operations for shelters, inventory, volunteers and partner
        organisations according to your role.
      </Typography>
      <Button
        component={RouterLink}
        to={routePaths.operations.dashboard}
        variant="contained"
        endIcon={<ArrowRight size={16} strokeWidth={1.75} />}
        sx={{ mt: 2, minHeight: 44 }}
      >
        Open Operations dashboard
      </Button>
    </Paper>
  );
}