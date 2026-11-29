import { useCallback, useState } from 'react';

import {
  ArrowRight,
  Clock,
  ExternalLink,
  HeartHandshake,
  Home,
  MapPin,
  Package,
  Plus,
  Radio,
  TriangleAlert,
  Users,
} from 'lucide-react';
import {
  Box,
  Button,
  Paper,
  Typography,
} from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import { ModuleBoundary } from '../../../components/feedback/ModuleBoundary';
import { PageLayout } from '../../../components/layout/PageLayout';
import { SampleDataNotice } from '../../../components/page/SampleDataNotice';
import { SectionHeader } from '../../../components/page/SectionHeader';
import { StatusBadge } from '../../../components/page/StatusBadge';
import { useAccount } from '../../../hooks/useAccount';
import { routePaths } from '../../../routes/routePaths';
import { hasAnyRole, staffRoles } from '../../../types/roles';
import { entranceSx, interactiveTransitionSx, useCountUp } from '../../../theme/motion';
import { cardSurfaceSx, softButtonSx } from '../../../theme/surfaces';
import { themeTokens } from '../../../theme/tokens';
import { YourSupportSummary } from '../../assistance/components/YourSupportSummary';
import { mapCategoryColors } from '../../map/data/mapLocations';
import { SituationBrief } from '../../news/components/SituationBrief';
import { CitizenHero } from '../components/CitizenHero';
import {
  EmergencyCoordinatorDashboard,
  ShelterAdministratorDashboard,
  StaffDashboardSummary,
  VolunteerCoordinatorDashboard,
} from '../components/RoleDashboardPanels';
import {
  SituationMap,
  type SituationMapCounts,
} from '../components/SituationMap';

const { brand, semantic } = themeTokens.color;

const EMPTY_COUNTS: SituationMapCounts = {
  affected: 0,
  shelter: 0,
  medical: 0,
  resource: 0,
  request: 0,
};

const updates = [
  {
    time: '2 hours ago',
    title: 'New shelter opened',
    detail: 'Kandy Central',
    icon: <Home size={18} strokeWidth={1.75} />,
    background: brand.blueSoft,
    color: brand.blue,
  },
  {
    time: '5 hours ago',
    title: 'Resource delivery',
    detail: 'Medical supplies',
    icon: <Package size={18} strokeWidth={1.75} />,
    background: brand.tealSoft,
    color: brand.teal,
  },
  {
    time: '8 hours ago',
    title: 'High priority request',
    detail: 'Matale District',
    icon: <TriangleAlert size={18} strokeWidth={1.75} />,
    background: 'var(--danger-bg)',
    color: semantic.critical,
  },
  {
    time: '1 day ago',
    title: 'Volunteer team deployed',
    detail: 'Kurunegala District',
    icon: <Users size={18} strokeWidth={1.75} />,
    background: brand.navySoft,
    color: brand.lavender,
  },
];

function RoleDashboardHero() {
  const { primaryRole } = useAccount();

  switch (primaryRole) {
    case 'VolunteerCoordinator':
      return <VolunteerCoordinatorDashboard />;
    case 'EmergencyCoordinator':
    case 'SystemAdministrator':
      return <EmergencyCoordinatorDashboard />;
    case 'ShelterAdministrator':
      return <ShelterAdministratorDashboard />;
    default:
      return null;
  }
}

export function DashboardPage() {
  const { isSignedIn, primaryRole, roles } = useAccount();
  const showCitizenExperience = primaryRole === 'Citizen';
  const showStaffSummary =
    !showCitizenExperience &&
    primaryRole !== 'VolunteerCoordinator' &&
    primaryRole !== 'EmergencyCoordinator' &&
    primaryRole !== 'SystemAdministrator' &&
    primaryRole !== 'ShelterAdministrator' &&
    hasAnyRole(roles, staffRoles);

  return (
    <PageLayout
      railLabel="Situation and support"
      rail={
        <>
          <Box sx={entranceSx(40)}>
            <ModuleBoundary name="Situation Brief">
              <SituationBrief />
            </ModuleBoundary>
          </Box>
          {isSignedIn && (
            <Box sx={entranceSx(80)}>
              <ModuleBoundary name="Your Support">
                <YourSupportSummary />
              </ModuleBoundary>
            </Box>
          )}
          <Box sx={entranceSx(120)}>
            <EmergencyGuidance />
          </Box>
        </>
      }
    >
      {showCitizenExperience && (
        <Box sx={entranceSx(0)}>
          <CitizenHero />
        </Box>
      )}
      {!showCitizenExperience && (
        <Box sx={entranceSx(0)}>
          <RoleDashboardHero />
        </Box>
      )}
      {showStaffSummary && (
        <Box sx={{ mt: 2, ...entranceSx(10) }}>
          <StaffDashboardSummary />
        </Box>
      )}
      {showCitizenExperience && (
        <>
          <Box sx={{ mt: 2, ...entranceSx(20) }}>
            <SampleDataNotice title="Public situation data">
              Map markers, announcements and recent updates below are demonstration
              content until live crisis and mapping services are connected.
            </SampleDataNotice>
          </Box>
          <Box sx={entranceSx(40)}>
            <ModuleBoundary name="Situation Overview">
              <SituationOverview />
            </ModuleBoundary>
          </Box>
          <Box sx={entranceSx(80)}>
            <ModuleBoundary name="Recent Updates">
              <RecentUpdates />
            </ModuleBoundary>
          </Box>
        </>
      )}
    </PageLayout>
  );
}

function LegendCount({ value }: { value: number }) {
  const display = useCountUp(value);

  return (
    <Typography
      sx={{
        color: themeTokens.color.ink[900],
        fontFamily: themeTokens.typography.mono,
        fontSize: '0.9rem',
        fontWeight: 600,
        fontVariantNumeric: 'tabular-nums',
        minWidth: '1.25ch',
        textAlign: 'right',
      }}
    >
      {display}
    </Typography>
  );
}

function SituationOverview() {
  const [counts, setCounts] = useState<SituationMapCounts>(EMPTY_COUNTS);
  const handleCountsChange = useCallback((next: SituationMapCounts) => {
    setCounts(next);
  }, []);

  const legendMetrics = [
    {
      label: 'Requests',
      value: counts.request,
      icon: <TriangleAlert size={16} strokeWidth={1.75} />,
      color: mapCategoryColors.request,
    },
    {
      label: 'Shelters',
      value: counts.shelter,
      icon: <Home size={16} strokeWidth={1.75} />,
      color: mapCategoryColors.shelter,
    },
    {
      label: 'Medical',
      value: counts.medical,
      icon: <Plus size={16} strokeWidth={1.75} />,
      color: mapCategoryColors.medical,
    },
    {
      label: 'Resources',
      value: counts.resource,
      icon: <Package size={16} strokeWidth={1.75} />,
      color: mapCategoryColors.resource,
    },
    {
      label: 'Affected',
      value: counts.affected,
      icon: <Radio size={16} strokeWidth={1.75} />,
      color: mapCategoryColors.affected,
    },
  ];

  return (
    <Paper
      component="section"
      elevation={0}
      sx={{
        ...cardSurfaceSx,
        minWidth: 0,
        p: {
          xs: 1.5,
          sm: 2,
          md: 2.5,
        },
      }}
    >
      <SectionHeader
        icon={<MapPin size={18} strokeWidth={1.75} />}
        title="Situation Overview"
        subtitle="Explore affected areas, shelters, medical sites, resources and active requests."
        badge={<StatusBadge label="Sample data" tone="neutral" />}
        action={
          <Button
            component={RouterLink}
            to={routePaths.map}
            variant="outlined"
            endIcon={<ExternalLink size={16} strokeWidth={1.75} />}
            sx={{
              ...softButtonSx,
              minHeight: 44,
            }}
          >
            Open Full Map
          </Button>
        }
      />

      <Box
        component="ul"
        aria-label="Situation counts"
        sx={{
          display: 'flex',
          flexWrap: 'wrap',
          gap: 1,
          m: 0,
          mt: 2,
          p: 0,
          listStyle: 'none',
        }}
      >
        {legendMetrics.map((metric) => (
          <Box
            component="li"
            key={metric.label}
            sx={{
              display: 'inline-flex',
              alignItems: 'center',
              gap: 0.75,
              minHeight: 36,
              px: 1.25,
              borderRadius: themeTokens.radius.control,
              border: '1px solid var(--border-color)',
              backgroundColor: 'var(--panel-bg-strong)',
            }}
          >
            <Box
              aria-hidden="true"
              sx={{
                display: 'grid',
                placeItems: 'center',
                color: metric.color,
              }}
            >
              {metric.icon}
            </Box>
            <Typography
              sx={{
                color: themeTokens.color.ink[700],
                fontSize: '0.75rem',
                fontWeight: 600,
              }}
            >
              {metric.label}
            </Typography>
            <LegendCount value={metric.value} />
          </Box>
        ))}
      </Box>

      <Box sx={{ mt: 1.75 }}>
        <SituationMap onCountsChange={handleCountsChange} />
      </Box>

      <AssistanceShortcuts />
    </Paper>
  );
}

function AssistanceShortcuts() {
  const shortcuts = [
    {
      title: 'Request Assistance',
      description: 'Tell us what you need.',
      path: routePaths.assistance.create,
      icon: <HeartHandshake size={18} strokeWidth={1.75} />,
      color: brand.teal,
      background: brand.tealSoft,
    },
    {
      title: 'Find a Shelter',
      description: 'Nearby safe locations.',
      path: `${routePaths.resources}?type=shelter`,
      icon: <Home size={18} strokeWidth={1.75} />,
      color: brand.blue,
      background: brand.blueSoft,
    },
    {
      title: 'Check Resources',
      description: 'Food, water, medical.',
      path: routePaths.resources,
      icon: <Package size={18} strokeWidth={1.75} />,
      color: brand.lavender,
      background: brand.navySoft,
    },
    {
      title: 'Volunteer',
      description: 'Be part of the change.',
      path: `${routePaths.community}?tab=volunteer`,
      icon: <Users size={18} strokeWidth={1.75} />,
      color: semantic.warning,
      background: brand.goldSoft,
    },
  ];

  return (
    <Box
      sx={{
        display: 'grid',
        gridTemplateColumns: {
          xs: 'minmax(0, 1fr)',
          sm: 'repeat(auto-fit, minmax(min(100%, 176px), 1fr))',
        },
        gap: 1.5,
        mt: 2,
        minWidth: 0,
      }}
    >
      {shortcuts.map((shortcut) => (
        <Box
          key={shortcut.title}
          component={RouterLink}
          to={shortcut.path}
          sx={{
            display: 'grid',
            gridTemplateColumns: '40px minmax(0, 1fr) auto',
            alignItems: 'center',
            gap: 1,
            minWidth: 0,
            width: '100%',
            minHeight: 72,
            px: 1.5,
            py: 1.25,
            borderRadius: themeTokens.radius.card,
            color: 'inherit',
            textDecoration: 'none',
            backgroundColor: shortcut.background,
            border: `1px solid ${themeTokens.color.line.default}`,
            ...interactiveTransitionSx,

            '&:hover': {
              borderColor: shortcut.color,
              boxShadow: themeTokens.shadow.interactive,
              backgroundColor: 'var(--text-inverse)',
            },
          }}
        >
          <Box
            aria-hidden="true"
            sx={{
              display: 'grid',
              placeItems: 'center',
              width: 40,
              height: 40,
              borderRadius: themeTokens.radius.control,
              color: shortcut.color,
              backgroundColor: 'var(--text-inverse)',
            }}
          >
            {shortcut.icon}
          </Box>

          <Box sx={{ minWidth: 0 }}>
            <Typography
              sx={{
                color: themeTokens.color.ink[900],
                fontSize: '0.8125rem',
                fontWeight: 700,
                lineHeight: 1.25,
              }}
            >
              {shortcut.title}
            </Typography>

            <Typography
              sx={{
                mt: 0.25,
                color: themeTokens.color.ink[600],
                fontSize: '0.72rem',
                lineHeight: 1.3,
              }}
            >
              {shortcut.description}
            </Typography>
          </Box>

          <ArrowRight
            size={16}
            strokeWidth={1.75}
            aria-hidden="true"
            color={shortcut.color}
          />
        </Box>
      ))}
    </Box>
  );
}

function RecentUpdates() {
  return (
    <Paper
      component="section"
      elevation={0}
      sx={{
        ...cardSurfaceSx,
        p: {
          xs: 2,
          md: 2.5,
        },
      }}
    >
      <SectionHeader
        icon={<Clock size={18} strokeWidth={1.75} />}
        title="Recent Updates"
        subtitle="Latest activity across the Elysium network."
        badge={<StatusBadge label="Sample data" tone="info" />}
        action={
          <Button
            component={RouterLink}
            to={routePaths.news}
            endIcon={<ArrowRight size={16} strokeWidth={1.75} />}
            sx={{
              minHeight: 44,
              color: themeTokens.color.brand.teal,
              fontSize: '0.84rem',
            }}
          >
            View All Updates
          </Button>
        }
      />

      <Box
        component="ul"
        sx={{
          display: 'grid',
          gridTemplateColumns:
            'repeat(auto-fit, minmax(min(100%, 190px), 1fr))',
          gap: '1px',
          m: 0,
          mt: 2,
          p: 0,
          overflow: 'hidden',
          listStyle: 'none',
          borderRadius: themeTokens.radius.card,
          border: `1px solid ${themeTokens.color.line.default}`,
          backgroundColor: themeTokens.color.line.default,
        }}
      >
        {updates.map((update) => (
          <Box
            component="li"
            key={`${update.time}-${update.title}`}
            sx={{
              display: 'flex',
              alignItems: 'center',
              gap: 1.25,
              minWidth: 0,
              px: 1.5,
              py: 1.4,
              backgroundColor: 'var(--text-inverse)',
            }}
          >
            <Box
              aria-hidden="true"
              sx={{
                display: 'grid',
                flexShrink: 0,
                placeItems: 'center',
                width: 40,
                height: 40,
                borderRadius: themeTokens.radius.control,
                color: update.color,
                backgroundColor: update.background,
              }}
            >
              {update.icon}
            </Box>

            <Box sx={{ minWidth: 0 }}>
              <Typography
                sx={{
                  color: themeTokens.color.ink[600],
                  fontSize: '0.7rem',
                }}
              >
                {update.time}
              </Typography>

              <Typography
                sx={{
                  overflow: 'hidden',
                  color: themeTokens.color.ink[900],
                  fontSize: '0.8125rem',
                  fontWeight: 700,
                  lineHeight: 1.25,
                }}
              >
                {update.title}
              </Typography>

              <Typography
                sx={{
                  color: themeTokens.color.ink[600],
                  fontSize: '0.72rem',
                }}
              >
                {update.detail}
              </Typography>
            </Box>
          </Box>
        ))}
      </Box>
    </Paper>
  );
}

function EmergencyGuidance() {
  return (
    <Box
      sx={{
        m: 0,
        p: 2.5,
        borderRadius: themeTokens.radius.card,
        border: `1px solid var(--danger-border)`,
        backgroundColor: 'var(--danger-bg)',
      }}
    >
      <Typography
        component="h2"
        sx={{
          color: themeTokens.color.ink[950],
          fontFamily: themeTokens.typography.heading,
          fontSize: '1rem',
          fontWeight: 700,
        }}
      >
        Emergency information
      </Typography>
      <Typography
        sx={{
          mt: 1,
          color: themeTokens.color.ink[800],
          fontSize: '0.85rem',
          lineHeight: 1.5,
        }}
      >
        If you are in immediate danger, contact official local emergency
        services first. Elysium coordinates community assistance and is not an
        emergency line.
      </Typography>
    </Box>
  );
}
