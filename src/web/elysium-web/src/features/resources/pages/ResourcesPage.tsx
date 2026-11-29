import { useMemo, useState } from 'react';

import { ArrowRight, Navigation, Search, SearchX } from 'lucide-react';
import {
  Alert,
  Box,
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  InputAdornment,
  OutlinedInput,
  TextField,
  Typography,
} from '@mui/material';
import {
  Link as RouterLink,
  useNavigate,
  useParams,
  useSearchParams,
} from 'react-router-dom';

import {
  AccentIcon,
  StatusChip,
} from '../../../components/page/Badges';
import { FilterChips } from '../../../components/page/Controls';
import { EmptyState } from '../../../components/page/EmptyState';
import {
  PageCard,
  RailTitle,
} from '../../../components/page/PageCard';
import { PageHeader } from '../../../components/layout/PageHeader';
import { PageLayout } from '../../../components/layout/PageLayout';
import { useQueryState } from '../../../hooks/useQueryState';
import {
  resourceDetailsPath,
  routePaths,
} from '../../../routes/routePaths';
import { roseButtonSx } from '../../../theme/surfaces';
import { themeTokens } from '../../../theme/tokens';
import {
  availabilityMeaning,
  availabilityMeta,
  availabilityRank,
} from '../../shared/availability';
import type { Availability } from '../../shared/availability';
import {
  helpCategories,
  helpCategoryById,
} from '../../shared/categories';
import type { HelpCategoryId } from '../../shared/categories';
import { placeSearchUrl } from '../../shared/directions';
import { resources } from '../data/resources';
import type { ResourceItem } from '../data/resources';

const filters = ['all', ...helpCategories.map((c) => c.id)] as [
  'all',
  ...HelpCategoryId[],
];
type Filter = (typeof filters)[number];
type Sort = 'nearest' | 'available' | 'name';

const availabilityStates = Object.keys(
  availabilityMeta,
) as Availability[];

export function ResourcesPage() {
  const [filter, setFilter] = useQueryState<Filter>('type', 'all', filters);
  const [query, setQuery] = useState('');
  const [sort, setSort] = useState<Sort>('nearest');
  const { resourceId } = useParams();
  const navigate = useNavigate();
  const [searchParams] = useSearchParams();
  const search = searchParams.toString() ? `?${searchParams.toString()}` : '';

  // The open resource lives in the URL (/resources/:resourceId) so it can be
  // linked to, reloaded and closed with the browser Back button.
  const selected = resources.find((item) => item.id === resourceId) ?? null;
  const unavailable = Boolean(resourceId) && !selected;

  const openResource = (item: ResourceItem) =>
    navigate(`${resourceDetailsPath(item.id)}${search}`);
  const closeResource = () => navigate(`${routePaths.resources}${search}`);

  const results = useMemo(() => {
    const needle = query.trim().toLowerCase();

    const list = resources.filter(
      (item) =>
        (filter === 'all' || item.category === filter) &&
        (!needle ||
          `${item.name} ${item.district} ${item.description}`
            .toLowerCase()
            .includes(needle)),
    );

    return [...list].sort((a, b) => {
      if (sort === 'name') return a.name.localeCompare(b.name);
      if (sort === 'available')
        return availabilityRank[a.availability] - availabilityRank[b.availability] || a.distanceKm - b.distanceKm;

      return a.distanceKm - b.distanceKm;
    });
  }, [filter, query, sort]);

  const countFor = (value: Filter) =>
    resources.filter((r) => value === 'all' || r.category === value).length;

  return (
    <PageLayout
      rail={
        <>
          <PageCard>
            <RailTitle id="availability-title">How availability works</RailTitle>

            <Box
              component="ul"
              aria-labelledby="availability-title"
              sx={{ display: 'grid', gap: 1.5, m: 0, mt: 1.5, p: 0, listStyle: 'none' }}
            >
              {availabilityStates.map((key) => (
                <Box component="li" key={key} sx={{ display: 'grid', gap: 0.5 }}>
                  <Box>
                    <StatusChip
                      tone={availabilityMeta[key].tone}
                      label={availabilityMeta[key].label}
                      icon={availabilityMeta[key].icon}
                    />
                  </Box>
                  <Typography
                    sx={{ color: themeTokens.color.ink[600], fontSize: '0.8rem', lineHeight: 1.45 }}
                  >
                    {availabilityMeaning[key]}
                  </Typography>
                </Box>
              ))}
            </Box>
          </PageCard>

          <PageCard>
            <RailTitle id="cant-find-title">Can’t find what you need?</RailTitle>

            <Typography
              sx={{ mt: 0.75, color: themeTokens.color.ink[600], fontSize: '0.84rem', lineHeight: 1.5 }}
            >
              Tell us what you need and a coordinator will help match you
              with support.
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
      <PageCard labelledBy="resources-title">
        <PageHeader
          id="resources-title"
          title="Resources"
          subtitle="Find and learn about available resources in your area."
        />

        <Box sx={{ mt: 2.5 }}>
          <FilterChips
            value={filter}
            onChange={setFilter}
            ariaLabel="Filter resources by type"
            options={filters.map((value) => ({
              value,
              label:
                value === 'all'
                  ? 'All'
                  : value === 'transport'
                    ? 'Transportation'
                    : helpCategoryById[value].label.replace(' & Essentials', '').replace(' Support', ''),
              count: countFor(value),
            }))}
          />
        </Box>

        <Box
          sx={{
            display: 'flex',
            flexWrap: 'wrap',
            alignItems: 'center',
            gap: 1.5,
            mt: 2,
          }}
        >
          <OutlinedInput
            type="search"
            value={query}
            onChange={(event) => setQuery(event.target.value)}
            placeholder="Search resources"
            inputProps={{ 'aria-label': 'Search resources' }}
            startAdornment={
              <InputAdornment position="start">
                <Search size={16} strokeWidth={1.75} aria-hidden="true" />
              </InputAdornment>
            }
            sx={{
              flex: '1 1 240px',
              maxWidth: 420,
              height: 42,
              borderRadius: themeTokens.radius.pill,
              backgroundColor: 'var(--panel-bg)',
              fontSize: '0.86rem',
            }}
          />

          <TextField
            select
            size="small"
            label="Sort by"
            value={sort}
            onChange={(event) => setSort(event.target.value as Sort)}
            slotProps={{ select: { native: true } }}
            sx={{ minWidth: 190 }}
          >
            <option value="nearest">Nearest first</option>
            <option value="available">Most available</option>
            <option value="name">Name (A to Z)</option>
          </TextField>

          <Typography
            role="status"
            sx={{ ml: 'auto', color: themeTokens.color.ink[600], fontSize: '0.78rem' }}
          >
            {results.length === 1 ? '1 resource' : `${results.length} resources`}
          </Typography>
        </Box>

        {unavailable && (
          <Alert
            severity="info"
            sx={{ mt: 2 }}
            action={
              <Button color="inherit" size="small" onClick={closeResource}>
                Dismiss
              </Button>
            }
          >
            That resource is not available. It may have moved or closed.
          </Alert>
        )}

        {results.length === 0 ? (
          <EmptyState
            icon={<SearchX size={18} strokeWidth={1.75} />}
            title="No resources found"
            message="Try a different search, or show all types of resources."
            action={
              <Button
                onClick={() => {
                  setQuery('');
                  setFilter('all');
                }}
              >
                Clear search and filters
              </Button>
            }
          />
        ) : (
          <Box
            component="ul"
            sx={{ display: 'grid', gap: 1.25, m: 0, mt: 2, p: 0, listStyle: 'none' }}
          >
            {results.map((item) => (
              <ResourceRow
                key={item.id}
                item={item}
                onOpen={() => openResource(item)}
              />
            ))}
          </Box>
        )}
      </PageCard>

      <ResourceDialog item={selected} onClose={closeResource} />
    </PageLayout>
  );
}

function ResourceRow({
  item,
  onOpen,
}: {
  item: ResourceItem;
  onOpen: () => void;
}) {
  const category = helpCategoryById[item.category];
  const status = availabilityMeta[item.availability];

  return (
    <Box
      component="li"
      sx={{
        display: 'grid',
        gridTemplateColumns: {
          xs: '44px minmax(0, 1fr)',
          md: '44px minmax(0, 1.3fr) minmax(0, 1fr) auto',
        },
        alignItems: 'center',
        columnGap: 1.75,
        rowGap: 1.25,
        p: 1.75,
        borderRadius: '16px',
        backgroundColor: 'var(--panel-bg)',
        border: `1px solid ${themeTokens.color.line.subtle}`,
        transition: 'box-shadow 160ms ease',

        '&:hover': { boxShadow: themeTokens.shadow.interactive },
      }}
    >
      <AccentIcon tone={category.tone}>{category.icon}</AccentIcon>

      <Box sx={{ minWidth: 0 }}>
        <Typography
          component="h3"
          sx={{
            color: themeTokens.color.ink[950],
            fontSize: '0.95rem',
            fontWeight: 750,
            lineHeight: 1.3,
          }}
        >
          {item.name}
        </Typography>

        <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.78rem' }}>
          {item.type} &middot; {item.district} District &middot; {item.distanceKm} km
        </Typography>
      </Box>

      <Box
        sx={{
          gridColumn: { xs: '2', md: 'auto' },
          display: 'grid',
          justifyItems: 'start',
          gap: 0.6,
        }}
      >
        <StatusChip tone={status.tone} label={status.label} icon={status.icon} />

        <Typography sx={{ color: themeTokens.color.ink[700], fontSize: '0.76rem' }}>
          {item.hours}
        </Typography>

        <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.72rem' }}>
          Verified {item.lastVerifiedLabel}
        </Typography>
      </Box>

      <Button
        type="button"
        variant="outlined"
        onClick={onOpen}
        aria-label={`View details for ${item.name}`}
        sx={{
          gridColumn: { xs: '2', md: 'auto' },
          justifySelf: { xs: 'start', md: 'end' },
          minHeight: 38,
          px: 2.25,
          color: themeTokens.color.focus,
          backgroundColor: 'rgba(67, 88, 201, 0.07)',
          border: 0,

          '&:hover': { border: 0, backgroundColor: 'rgba(67, 88, 201, 0.13)' },
        }}
      >
        View Details
      </Button>
    </Box>
  );
}

function ResourceDialog({
  item,
  onClose,
}: {
  item: ResourceItem | null;
  onClose: () => void;
}) {
  return (
    <Dialog
      open={Boolean(item)}
      onClose={onClose}
      fullWidth
      maxWidth="sm"
      aria-labelledby="resource-dialog-title"
    >
      {item && (
        <>
          <DialogContent sx={{ px: { xs: 2.5, sm: 3.5 }, pt: 3 }}>
            <Box
              component="img"
              src={
                item.category === 'shelter'
                  ? '/assets/images/shelters/shelter-main.jpg'
                  : item.category === 'medical'
                    ? '/assets/images/medical/medical-team.jpg'
                    : item.category === 'water'
                      ? '/assets/images/news/water.jpg'
                      : '/assets/images/community/community-support.jpg'
              }
              alt={
                item.category === 'shelter'
                  ? 'Illustrative photograph: temporary shelter facilities'
                  : item.category === 'medical'
                    ? 'Illustrative photograph: medical support facilities'
                    : item.category === 'water'
                      ? 'Illustrative photograph: water support facilities'
                      : 'Illustrative photograph: community support facilities'
              }
              loading="lazy"
              decoding="async"
              onError={(event) => {
                const target = event.currentTarget as HTMLImageElement;
                target.src = '/assets/images/fallback.jpg';
              }}
              sx={{
                display: 'block',
                width: '100%',
                height: 140,
                objectFit: 'cover',
                borderRadius: '12px',
                mb: 2,
              }}
            />
            <Box sx={{ display: 'flex', alignItems: 'center', gap: 1.5 }}>
              <AccentIcon tone={helpCategoryById[item.category].tone} size={52}>
                {helpCategoryById[item.category].icon}
              </AccentIcon>

              <Box sx={{ minWidth: 0 }}>
                <Typography
                  id="resource-dialog-title"
                  component="h2"
                  sx={{
                    color: themeTokens.color.ink[950],
                    fontSize: '1.25rem',
                    fontWeight: 750,
                    lineHeight: 1.25,
                  }}
                >
                  {item.name}
                </Typography>
                <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.8rem' }}>
                  {item.type} &middot; {item.district} District
                  &middot; {item.distanceKm} km away
                </Typography>
              </Box>
            </Box>

            <Box sx={{ display: 'flex', flexWrap: 'wrap', alignItems: 'center', gap: 1.25, mt: 2 }}>
              <StatusChip
                tone={availabilityMeta[item.availability].tone}
                label={availabilityMeta[item.availability].label}
                icon={availabilityMeta[item.availability].icon}
              />
              <Typography sx={{ color: themeTokens.color.ink[700], fontSize: '0.82rem' }}>
                {availabilityMeaning[item.availability]} Verified {item.lastVerifiedLabel}.
              </Typography>
            </Box>

            <Typography sx={{ mt: 2, color: themeTokens.color.ink[800], fontSize: '0.92rem', lineHeight: 1.6 }}>
              {item.description}
            </Typography>

            <Typography
              component="h3"
              sx={{ mt: 2.5, color: themeTokens.color.ink[950], fontSize: '0.9rem', fontWeight: 750 }}
            >
              Hours
            </Typography>
            <Typography sx={{ color: themeTokens.color.ink[700], fontSize: '0.88rem' }}>
              {item.hours}
            </Typography>

            <Typography
              component="h3"
              sx={{ mt: 2, color: themeTokens.color.ink[950], fontSize: '0.9rem', fontWeight: 750 }}
            >
              Accessibility
            </Typography>
            <Typography sx={{ color: themeTokens.color.ink[700], fontSize: '0.88rem' }}>
              {item.accessibility}
            </Typography>

            <Typography
              component="h3"
              sx={{ mt: 2, color: themeTokens.color.ink[950], fontSize: '0.9rem', fontWeight: 750 }}
            >
              How to get help here
            </Typography>
            <Typography sx={{ color: themeTokens.color.ink[700], fontSize: '0.88rem' }}>
              {item.accessInstructions}
            </Typography>

            <Typography
              component="h3"
              sx={{ mt: 2, color: themeTokens.color.ink[950], fontSize: '0.9rem', fontWeight: 750 }}
            >
              Available here
            </Typography>
            <Box
              component="ul"
              sx={{ m: 0, mt: 0.5, pl: 2.5, color: themeTokens.color.ink[700], fontSize: '0.88rem', lineHeight: 1.7 }}
            >
              {item.services.map((service) => (
                <li key={service}>{service}</li>
              ))}
            </Box>
          </DialogContent>

          <DialogActions sx={{ flexWrap: 'wrap', gap: 1, px: 3, pb: 2.5 }}>
            <Button onClick={onClose}>Close</Button>

            <Button
              component="a"
              href={placeSearchUrl(item.name, item.district)}
              target="_blank"
              rel="noopener noreferrer"
              variant="contained"
              startIcon={<Navigation size={16} strokeWidth={1.75} />}
              aria-label={`Get directions to ${item.name} (opens in a new tab)`}
              sx={roseButtonSx}
            >
              Get directions
            </Button>
          </DialogActions>
        </>
      )}
    </Dialog>
  );
}
