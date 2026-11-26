import {
  AccessTimeRounded,
  AddRounded,
  ArrowForwardRounded,
  FavoriteBorderRounded,
  GroupsOutlined,
  HomeOutlined,
  HomeRounded,
  OpenInNewRounded,
  PlaceOutlined,
  SensorsRounded,
  ViewInArRounded,
  WarningAmberRounded,
} from '@mui/icons-material';
import {
  Box,
  Button,
  Paper,
  Typography,
} from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import { CornerBlossoms } from '../../../components/brand/BlossomArt';
import { ModuleBoundary } from '../../../components/feedback/ModuleBoundary';
import { PageLayout } from '../../../components/layout/PageLayout';
import { StatusChip } from '../../../components/page/Badges';
import { routePaths } from '../../../routes/routePaths';
import { cardSurfaceSx, sectionIconSx } from '../../../theme/surfaces';
import { themeTokens } from '../../../theme/tokens';
import { YourSupportSummary } from '../../assistance/components/YourSupportSummary';
import { SituationBrief } from '../../news/components/SituationBrief';
import { CitizenHero } from '../components/CitizenHero';
import { MapPreview } from '../components/MapPreview';

const { brand } = themeTokens.color;

const situationMetrics = [
  {
    label: 'Active Requests',
    value: 24,
    icon: <WarningAmberRounded />,
    color: brand.rose,
    background: brand.roseSoft,
  },
  {
    label: 'Available Shelters',
    value: 12,
    icon: <HomeOutlined />,
    color: brand.blue,
    background: brand.blueSoft,
  },
  {
    label: 'Medical Support',
    value: 8,
    icon: <AddRounded />,
    color: themeTokens.color.white,
    background: '#2F80E4',
  },
  {
    label: 'Resource Hubs',
    value: 10,
    icon: <ViewInArRounded />,
    color: themeTokens.color.white,
    background: '#7C5CE6',
  },
  {
    label: 'Affected Areas',
    value: 6,
    icon: <SensorsRounded />,
    color: brand.rose,
    background: brand.roseSoft,
  },
];

const updates = [
  {
    time: '2 hours ago',
    title: 'New shelter opened',
    detail: 'Kandy Central',
    icon: <HomeRounded />,
    background: brand.blueSoft,
    color: brand.blue,
  },
  {
    time: '5 hours ago',
    title: 'Resource delivery',
    detail: 'Medical supplies',
    icon: <ViewInArRounded />,
    background: brand.mintSoft,
    color: brand.mint,
  },
  {
    time: '8 hours ago',
    title: 'High priority request',
    detail: 'Matale District',
    icon: <WarningAmberRounded />,
    background: brand.roseSoft,
    color: brand.rose,
  },
  {
    time: '1 day ago',
    title: 'Volunteer team deployed',
    detail: 'Kurunegala District',
    icon: <GroupsOutlined />,
    background: brand.lavenderSoft,
    color: brand.lavender,
  },
];

export function DashboardPage() {
  return (
    <PageLayout
      railLabel="Situation and support"
      rail={
        <>
          <ModuleBoundary name="Situation Brief">
            <SituationBrief />
          </ModuleBoundary>
          <ModuleBoundary name="Your Support">
            <YourSupportSummary />
          </ModuleBoundary>
          <HopeQuote />
        </>
      }
    >
      <CitizenHero />
      <ModuleBoundary name="Situation Overview">
        <SituationOverview />
      </ModuleBoundary>
      <ModuleBoundary name="Recent Updates">
        <RecentUpdates />
      </ModuleBoundary>
    </PageLayout>
  );
}

/** Title row used by the large dashboard cards: icon badge, heading, subtitle and a trailing action. */
function CardHeader({
  icon,
  title,
  subtitle,
  badge,
  action,
}: {
  icon: React.ReactNode;
  title: string;
  subtitle: string;
  badge?: React.ReactNode;
  action: React.ReactNode;
}) {
  return (
    <Box
      sx={{
        display: 'flex',
        flexWrap: 'wrap',
        alignItems: 'center',
        justifyContent: 'space-between',
        gap: 1.5,
      }}
    >
      <Box
        sx={{
          display: 'flex',
          alignItems: 'center',
          gap: 1.5,
          minWidth: 0,
        }}
      >
        <Box aria-hidden="true" sx={sectionIconSx}>
          {icon}
        </Box>

        <Box sx={{ minWidth: 0 }}>
          <Box
            sx={{
              display: 'flex',
              alignItems: 'center',
              gap: 1.25,
            }}
          >
            <Typography
              component="h2"
              sx={{
                color: themeTokens.color.ink[950],
                fontSize: '1.12rem',
                fontWeight: 750,
                lineHeight: 1.25,
              }}
            >
              {title}
            </Typography>

            {badge}
          </Box>

          <Typography
            sx={{
              mt: 0.25,
              color: themeTokens.color.ink[600],
              fontSize: '0.76rem',
            }}
          >
            {subtitle}
          </Typography>
        </Box>
      </Box>

      {action}
    </Box>
  );
}

/** The figures below are mock data until the Resource Service is connected, so say so. */
function SampleDataBadge() {
  return <StatusChip tone="slate" label="Sample data" />;
}

function SituationOverview() {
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
      <CardHeader
        icon={<PlaceOutlined />}
        title="Situation Overview"
        subtitle="View affected areas, shelters and available resources."
        badge={<SampleDataBadge />}
        action={
          <Button
            component={RouterLink}
            to={routePaths.map}
            variant="outlined"
            endIcon={<OpenInNewRounded />}
            sx={{
              minHeight: 44,
              color: themeTokens.color.ink[950],
              border: 0,
              backgroundColor: 'rgba(255,255,255,0.95)',
              boxShadow: '0 8px 22px rgba(80, 61, 105, 0.12)',
              '&:hover': { border: 0, backgroundColor: '#FFFFFF' },
            }}
          >
            Open Full Map
          </Button>
        }
      />

      <Box
        sx={{
          display: 'grid',
          gridTemplateColumns: {
            xs: 'minmax(0, 1fr)',
            md: '210px minmax(0, 1fr)',
          },
          gap: 1.75,
          mt: 2,
        }}
      >
        <Box
          component="ul"
          sx={{
            display: 'grid',
            alignContent: 'space-between',
            gap: 0.25,
            m: 0,
            p: 1.25,
            listStyle: 'none',
            borderRadius: '16px',
            backgroundColor: 'rgba(255,255,255,0.78)',
            border: `1px solid ${themeTokens.color.line.subtle}`,
          }}
        >
          {situationMetrics.map((metric) => (
            <Box
              component="li"
              key={metric.label}
              sx={{
                display: 'flex',
                alignItems: 'center',
                gap: 1.25,
                minHeight: 40,
              }}
            >
              <Box
                aria-hidden="true"
                sx={{
                  display: 'grid',
                  flexShrink: 0,
                  placeItems: 'center',
                  width: 32,
                  height: 32,
                  borderRadius: '50%',
                  color: metric.color,
                  backgroundColor: metric.background,

                  '& svg': {
                    fontSize: 19,
                  },
                }}
              >
                {metric.icon}
              </Box>

              <Typography
                sx={{
                  flexGrow: 1,
                  minWidth: 0,
                  color: themeTokens.color.ink[900],
                  fontSize: '0.8rem',
                  fontWeight: 650,
                  lineHeight: 1.2,
                }}
              >
                {metric.label}
              </Typography>

              <Typography
                sx={{
                  color: themeTokens.color.ink[800],
                  fontSize: '0.84rem',
                  fontWeight: 700,
                  textDecoration: 'underline',
                  textDecorationColor: themeTokens.color.line.strong,
                  textUnderlineOffset: '5px',
                }}
              >
                {metric.value}
              </Typography>
            </Box>
          ))}
        </Box>

        <MapPreview />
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
      icon: <FavoriteBorderRounded />,
      color: brand.rose,
      background: 'linear-gradient(135deg, #FDE7EF, #FCDDE8)',
      badge: 'rgba(246, 160, 190, 0.35)',
    },
    {
      title: 'Find a Shelter',
      description: 'Nearby safe locations.',
      path: `${routePaths.resources}?type=shelter`,
      icon: <HomeOutlined />,
      color: '#2F80E4',
      background: 'linear-gradient(135deg, #E9F2FD, #E1EDFB)',
      badge: 'rgba(120, 170, 235, 0.3)',
    },
    {
      title: 'Check Resources',
      description: 'Food, water, medical.',
      path: routePaths.resources,
      icon: <ViewInArRounded />,
      color: '#1EA980',
      background: 'linear-gradient(135deg, #E6F7F0, #DEF3EA)',
      badge: 'rgba(90, 200, 160, 0.3)',
    },
    {
      title: 'Volunteer',
      description: 'Be part of the change.',
      path: `${routePaths.community}?tab=volunteer`,
      icon: <GroupsOutlined />,
      color: '#6C55DD',
      background: 'linear-gradient(135deg, #EFEBFF, #E8E3FB)',
      badge: 'rgba(150, 130, 235, 0.3)',
    },
  ];

  return (
    <Box
      sx={{
        display: 'grid',
        gridTemplateColumns:
          'repeat(auto-fit, minmax(min(100%, 176px), 1fr))',
        gap: 1.5,
        mt: 1.75,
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
            minHeight: 72,
            px: 1.25,
            py: 1.25,
            borderRadius: '16px',
            color: 'inherit',
            textDecoration: 'none',
            background: shortcut.background,
            border: `1px solid ${themeTokens.color.line.subtle}`,
            transition: 'transform 160ms ease, box-shadow 160ms ease',

            '&:hover': {
              transform: 'translateY(-2px)',
              boxShadow: themeTokens.shadow.interactive,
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
              borderRadius: '50%',
              color: shortcut.color,
              backgroundColor: shortcut.badge,

              '& svg': {
                fontSize: 22,
              },
            }}
          >
            {shortcut.icon}
          </Box>

          <Box sx={{ minWidth: 0 }}>
            <Typography
              sx={{
                color: themeTokens.color.ink[950],
                fontSize: '0.8rem',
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

          <ArrowForwardRounded
            aria-hidden="true"
            sx={{
              color: shortcut.color,
              fontSize: 17,
            }}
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
      <CardHeader
        icon={<AccessTimeRounded />}
        title="Recent Updates"
        subtitle="Latest activity across the Elysium network."
        action={
          <Button
            component={RouterLink}
            to={routePaths.news}
            endIcon={<ArrowForwardRounded />}
            sx={{
              minHeight: 44,
              color: themeTokens.color.focus,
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
          // 1px gap over a tinted background draws the dividers, even when the row wraps
          gap: '1px',
          m: 0,
          mt: 2,
          p: 0,
          overflow: 'hidden',
          listStyle: 'none',
          borderRadius: '16px',
          border: `1px solid ${themeTokens.color.line.subtle}`,
          backgroundColor: themeTokens.color.line.subtle,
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
              backgroundColor: '#FCFBFF',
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
                borderRadius: '13px',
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
                  color: themeTokens.color.ink[950],
                  fontSize: '0.78rem',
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

function HopeQuote() {
  return (
    <Box
      component="figure"
      sx={{
        position: 'relative',
        m: 0,
        minHeight: 230,
        px: 3,
        pt: 5,
      }}
    >
      <CornerBlossoms
        sx={{
          right: { xs: -14, xl: -24 },
          bottom: -34,
        }}
      />

      <Box
        component="blockquote"
        sx={{
          position: 'relative',
          zIndex: 1,
          maxWidth: 250,
          m: 0,
          color: themeTokens.color.ink[700],
          fontFamily:
            '"Source Serif 4", "Newsreader", Georgia, "Times New Roman", serif',
          fontSize: '1.08rem',
          fontStyle: 'italic',
          lineHeight: 1.5,
        }}
      >
        &ldquo;Even in the hardest times, kindness finds a way.&rdquo;
      </Box>

      <Box
        component="figcaption"
        sx={{
          position: 'relative',
          zIndex: 1,
          mt: 1.5,
          color: themeTokens.color.ink[600],
          fontFamily:
            '"Source Serif 4", "Newsreader", Georgia, "Times New Roman", serif',
          fontSize: '0.95rem',
          fontStyle: 'italic',
        }}
      >
        &mdash; Elysium
      </Box>
    </Box>
  );
}
