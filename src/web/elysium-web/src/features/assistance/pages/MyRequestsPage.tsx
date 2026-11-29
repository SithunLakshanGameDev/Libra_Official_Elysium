import { useMemo, useState } from 'react';

import { ArrowRight, BellRing, FileText, Plus } from 'lucide-react';
import {
  Box,
  Button,
  MenuItem,
  OutlinedInput,
  TextField,
  Typography,
} from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import { AccentIcon } from '../../../components/page/Badges';
import { PillTabs } from '../../../components/page/Controls';
import { EmptyState } from '../../../components/page/EmptyState';
import {
  PageCard,
  RailTitle,
} from '../../../components/page/PageCard';
import { PageHeader } from '../../../components/layout/PageHeader';
import { PageLayout } from '../../../components/layout/PageLayout';
import { useQueryState } from '../../../hooks/useQueryState';
import { assistanceDetailsPath, routePaths } from '../../../routes/routePaths';
import { roseButtonSx } from '../../../theme/surfaces';
import { themeTokens } from '../../../theme/tokens';
import { helpCategoryById } from '../../shared/categories';
import { RequestStatusChip } from '../components/RequestStatusChip';
import { useRequests } from '../state/requestsStore';
import { statusMeta } from '../statusMeta';
import { ongoingStatuses } from '../types';
import type { AssistanceRequest } from '../types';

const tabs = [
  'all',
  'ongoing',
  'attention',
  'completed',
  'cancelled',
] as const;
type Tab = (typeof tabs)[number];

const emptyCopy: Record<Tab, { title: string; message: string }> = {
  all: {
    title: 'No requests yet',
    message:
      'When you ask for help, your requests and their progress will appear here.',
  },
  ongoing: {
    title: 'Nothing in progress',
    message: 'You have no requests waiting for a response.',
  },
  attention: {
    title: 'Nothing needs your attention',
    message: 'If a request needs something from you, it will appear here.',
  },
  completed: {
    title: 'No completed requests',
    message: 'Requests that have been fulfilled will be listed here.',
  },
  cancelled: {
    title: 'No cancelled requests',
    message: 'Requests you cancel will be kept here for your records.',
  },
};

function matchesTab(request: AssistanceRequest, tab: Tab) {
  if (tab === 'all') return true;
  if (tab === 'ongoing') return ongoingStatuses.includes(request.status);
  if (tab === 'attention') return Boolean(request.attention);
  if (tab === 'completed') {
    return request.status === 'Fulfilled' || request.status === 'Closed';
  }
  if (tab === 'cancelled') {
    return request.status === 'Cancelled' || request.status === 'Rejected';
  }

  return false;
}

export function MyRequestsPage() {
  const requests = useRequests();
  const [tab, setTab] = useQueryState<Tab>('status', 'all', tabs);
  const [query, setQuery] = useState('');
  const [sortBy, setSortBy] = useState<'newest' | 'status' | 'urgency'>('newest');

  const counts = useMemo(
    () => ({
      all: requests.length,
      ongoing: requests.filter((r) => matchesTab(r, 'ongoing')).length,
      attention: requests.filter((r) => matchesTab(r, 'attention')).length,
      completed: requests.filter((r) => matchesTab(r, 'completed')).length,
      cancelled: requests.filter((r) => matchesTab(r, 'cancelled')).length,
    }),
    [requests],
  );

  const visible = useMemo(() => {
    const q = query.trim().toLowerCase();
    let next = requests.filter((request) => matchesTab(request, tab));
    if (q) {
      next = next.filter(
        (request) =>
          request.id.toLowerCase().includes(q) ||
          request.title.toLowerCase().includes(q) ||
          request.district.toLowerCase().includes(q) ||
          request.description.toLowerCase().includes(q),
      );
    }
    next = [...next].sort((a, b) => {
      if (sortBy === 'status') return a.status.localeCompare(b.status);
      if (sortBy === 'urgency') return a.urgency.localeCompare(b.urgency);
      return b.id.localeCompare(a.id);
    });
    return next;
  }, [requests, tab, query, sortBy]);

  return (
    <PageLayout
      rail={
        <>
          <PageCard>
            <RailTitle id="requests-glance">At a glance</RailTitle>

            <Box
              role="list"
              aria-labelledby="requests-glance"
              sx={{
                display: 'grid',
                gridTemplateColumns: '1fr 1fr',
                gap: 1.25,
                mt: 1.5,
              }}
            >
              {(
                [
                  ['In progress', counts.ongoing],
                  ['Completed', counts.completed],
                ] as const
              ).map(([label, value]) => (
                <Box
                  key={label}
                  role="listitem"
                  sx={{
                    p: 1.5,
                    borderRadius: '14px',
                    backgroundColor: 'var(--panel-bg)',
                    border: `1px solid ${themeTokens.color.line.subtle}`,
                  }}
                >
                  <Typography
                    sx={{
                      color: themeTokens.color.ink[950],
                      fontSize: '1.6rem',
                      fontWeight: 750,
                      lineHeight: 1.1,
                    }}
                  >
                    {value}
                  </Typography>
                  <Typography
                    sx={{
                      mt: 0.25,
                      color: themeTokens.color.ink[600],
                      fontSize: '0.76rem',
                    }}
                  >
                    {label}
                  </Typography>
                </Box>
              ))}
            </Box>
          </PageCard>

          <PageCard>
            <RailTitle id="requests-help">Need something else?</RailTitle>

            <Typography
              sx={{
                mt: 0.75,
                color: themeTokens.color.ink[600],
                fontSize: '0.84rem',
                lineHeight: 1.5,
              }}
            >
              You can have more than one request open. Keep your
              phone nearby so responders can reach you.
            </Typography>

            <Button
              component={RouterLink}
              to={routePaths.assistance.create}
              variant="contained"
              endIcon={<ArrowRight size={16} strokeWidth={1.75} />}
              sx={{ ...roseButtonSx, mt: 2 }}
            >
              Request Support
            </Button>
          </PageCard>
        </>
      }
    >
      <PageCard labelledBy="my-requests-title">
        <PageHeader
          id="my-requests-title"
          title="My Requests"
          subtitle="Track the status of your assistance requests."
          actions={
            <Button
              component={RouterLink}
              to={routePaths.assistance.create}
              variant="contained"
              startIcon={<Plus size={18} strokeWidth={1.75} />}
              sx={roseButtonSx}
            >
              New Request
            </Button>
          }
        />

        <Box
          sx={{
            mt: 2,
            display: 'flex',
            flexWrap: 'wrap',
            gap: 1.5,
          }}
        >
          <OutlinedInput
            value={query}
            onChange={(e) => setQuery(e.target.value)}
            placeholder="Search by reference, title, or district…"
            size="small"
            sx={{ flex: '1 1 220px', minWidth: 0 }}
          />
          <TextField
            select
            size="small"
            label="Sort"
            value={sortBy}
            onChange={(e) =>
              setSortBy(e.target.value as 'newest' | 'status' | 'urgency')
            }
            sx={{ minWidth: 140 }}
          >
            <MenuItem value="newest">Newest</MenuItem>
            <MenuItem value="status">Status</MenuItem>
            <MenuItem value="urgency">Urgency</MenuItem>
          </TextField>
        </Box>

        <Box sx={{ mt: 2.5 }}>
          <PillTabs
            value={tab}
            onChange={setTab}
            ariaLabel="Filter requests by status"
            idPrefix="requests"
            options={[
              { value: 'all', label: 'All', count: counts.all },
              { value: 'ongoing', label: 'Ongoing', count: counts.ongoing },
              {
                value: 'attention',
                label: 'Needs Attention',
                count: counts.attention,
              },
              {
                value: 'completed',
                label: 'Completed',
                count: counts.completed,
              },
              {
                value: 'cancelled',
                label: 'Cancelled',
                count: counts.cancelled,
              },
            ]}
          />
        </Box>

        <Box
          role="tabpanel"
          id="requests-panel"
          aria-labelledby={`requests-tab-${tab}`}
          sx={{ mt: 2 }}
        >
          {visible.length === 0 ? (
            <EmptyState
              icon={<FileText size={18} strokeWidth={1.75} />}
              title={emptyCopy[tab].title}
              message={emptyCopy[tab].message}
            />
          ) : (
            <Box
              component="ul"
              sx={{
                display: 'grid',
                gap: 1.25,
                m: 0,
                p: 0,
                listStyle: 'none',
              }}
            >
              {visible.map((request) => (
                <RequestRow key={request.id} request={request} />
              ))}
            </Box>
          )}
        </Box>
      </PageCard>
    </PageLayout>
  );
}

function RequestRow({ request }: { request: AssistanceRequest }) {
  const category = helpCategoryById[request.category];
  const status = statusMeta[request.status];

  return (
    <Box
      component="li"
      sx={{
        display: 'grid',
        gridTemplateColumns: {
          xs: '44px minmax(0, 1fr)',
          md: '44px minmax(0, 1.4fr) minmax(0, 1fr) auto',
        },
        alignItems: 'center',
        columnGap: 1.75,
        rowGap: 1.25,
        p: 1.75,
        borderRadius: '16px',
        backgroundColor: 'var(--panel-bg)',
        border: `1px solid ${themeTokens.color.line.subtle}`,
        transition: 'box-shadow 160ms ease',

        '&:hover': {
          boxShadow: themeTokens.shadow.interactive,
        },
      }}
    >
      <AccentIcon tone={category.tone}>{category.icon}</AccentIcon>

      <Box sx={{ minWidth: 0 }}>
        <Typography
          sx={{
            color: themeTokens.color.ink[600],
            fontSize: '0.7rem',
            fontWeight: 650,
            letterSpacing: '0.03em',
          }}
        >
          {request.id}
        </Typography>

        <Typography
          component="h3"
          sx={{
            color: themeTokens.color.ink[950],
            fontSize: '0.95rem',
            fontWeight: 750,
            lineHeight: 1.3,
          }}
        >
          {request.title}
        </Typography>

        <Typography
          sx={{
            color: themeTokens.color.ink[600],
            fontSize: '0.78rem',
          }}
        >
          {category.label} &middot; {request.district} District &middot; {request.submittedLabel}
        </Typography>
      </Box>

      <Box
        sx={{
          gridColumn: { xs: '2', md: 'auto' },
          display: 'grid',
          justifyItems: 'start',
          gap: 0.5,
        }}
      >
        <RequestStatusChip status={request.status} />

        <Typography
          sx={{
            color: themeTokens.color.ink[600],
            fontSize: '0.76rem',
          }}
        >
          {status.helper}
        </Typography>

        {request.aiRecommendation?.status === 'pending_review' && (
          <Typography
            sx={{
              color: themeTokens.color.ink[700],
              fontSize: '0.76rem',
              fontWeight: 650,
            }}
          >
            AI recommendation pending human review
          </Typography>
        )}

        {request.attention && (
          <Typography
            sx={{
              display: 'flex',
              alignItems: 'center',
              gap: 0.5,
              color: themeTokens.color.ink[900],
              fontSize: '0.78rem',
              fontWeight: 700,
              '& svg': { fontSize: 18 },
            }}
          >
            <BellRing size={16} strokeWidth={1.75} aria-hidden="true" />
            Needs attention: {request.attention.message}
          </Typography>
        )}
      </Box>

      <Button
        component={RouterLink}
        to={assistanceDetailsPath(request.id)}
        aria-label={`View ${request.title}, ${request.id}`}
        variant="outlined"
        sx={{
          gridColumn: { xs: '2', md: 'auto' },
          justifySelf: { xs: 'start', md: 'end' },
          minHeight: 44,
          px: 2.5,
          color: themeTokens.color.focus,
          backgroundColor: 'var(--surface-hover)',
          border: 0,

          '&:hover': {
            border: 0,
            backgroundColor: 'var(--nav-active-bg)',
          },
        }}
      >
        View
      </Button>
    </Box>
  );
}
