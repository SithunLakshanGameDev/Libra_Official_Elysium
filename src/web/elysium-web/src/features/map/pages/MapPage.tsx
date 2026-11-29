import { useEffect, useMemo, useRef, useState } from 'react';

import { Check, ChevronRight, Navigation, SlidersHorizontal } from 'lucide-react';
import {
  Box,
  Button,
  ButtonBase,
  Menu,
  MenuItem,
  Typography,
} from '@mui/material';

import {
  AccentIcon,
  StatusChip,
} from '../../../components/page/Badges';
import { FilterChips } from '../../../components/page/Controls';
import { EmptyState } from '../../../components/page/EmptyState';
import {
  PageCard,
} from '../../../components/page/PageCard';
import { PageHeader } from '../../../components/layout/PageHeader';
import { useQueryState } from '../../../hooks/useQueryState';
import { softButtonSx } from '../../../theme/surfaces';
import { themeTokens } from '../../../theme/tokens';
import {
  availabilityMeta,
  availabilityRank,
} from '../../shared/availability';
import { directionsUrl, MapCanvas } from '../components/MapCanvas';
import {
  countMapLocationsByKind,
  kindMeta,
  mapKinds,
  resolveMapLocations,
} from '../data/mapLocations';
import type { MapKind } from '../data/mapLocations';
import {
  distanceKmBetween,
  roundDistanceKm,
} from '../geo';
import { useUserLocation } from '../hooks/useUserLocation';

const filters = ['all', ...mapKinds] as const;
type Filter = (typeof filters)[number];
type Sort = 'nearest' | 'availability';
type MobileView = 'map' | 'list';

const mapDataNote =
  'Demo facilities are placed near your location. Distances use your device position when allowed.';

export function MapPage() {
  const [filter, setFilter] = useQueryState<Filter>('show', 'all', filters);
  const [selectedId, setSelectedId] = useState<string | null>(null);
  const [openOnly, setOpenOnly] = useState(false);
  const [sort, setSort] = useState<Sort>('nearest');
  const [menuAnchor, setMenuAnchor] = useState<HTMLElement | null>(null);
  const [mobileView, setMobileView] = useState<MobileView>('map');
  const userLocation = useUserLocation();

  const resolved = useMemo(
    () => resolveMapLocations(userLocation.position),
    [userLocation.position],
  );

  const visible = useMemo(() => {
    const withDistance = resolved.locations.map((location) => ({
      ...location,
      distanceKm: roundDistanceKm(
        distanceKmBetween(userLocation.position, location),
      ),
    }));

    const list = withDistance.filter(
      (location) =>
        (filter === 'all' || location.kind === filter) &&
        (!openOnly ||
          location.availability === 'open' ||
          location.availability === 'limited'),
    );

    return [...list].sort((a, b) => {
      if (sort === 'availability') {
        return (
          availabilityRank[a.availability] -
            availabilityRank[b.availability] ||
          a.distanceKm - b.distanceKm
        );
      }

      return a.distanceKm - b.distanceKm;
    });
  }, [filter, openOnly, resolved.locations, sort, userLocation.position]);

  // Drop the selection if a filter hides the selected place.
  const activeId = visible.some((l) => l.id === selectedId)
    ? selectedId
    : null;

  const countFor = (kind: Filter) => countMapLocationsByKind(kind);

  const rowRefs = useRef<Record<string, HTMLElement | null>>({});

  useEffect(() => {
    if (activeId) {
      rowRefs.current[activeId]?.scrollIntoView?.({ block: 'nearest' });
    }
  }, [activeId]);

  return (
    <PageCard labelledBy="map-title">
      <PageHeader
        id="map-title"
        title="Map"
        subtitle="Explore affected areas, shelters and available resources."
      />

      <Box
        sx={{
          display: 'flex',
          flexWrap: 'wrap',
          alignItems: 'center',
          justifyContent: 'space-between',
          gap: 1.5,
          mt: 2.5,
        }}
      >
        <FilterChips
          value={filter}
          onChange={setFilter}
          ariaLabel="Show on map"
          options={filters.map((value) => ({
            value,
            label: value === 'all' ? 'All' : kindMeta[value as MapKind].plural,
            count: countFor(value),
          }))}
        />

        <Button
          type="button"
          variant="outlined"
          startIcon={<SlidersHorizontal size={18} strokeWidth={1.75} />}
          aria-haspopup="menu"
          aria-expanded={Boolean(menuAnchor)}
          onClick={(event) => setMenuAnchor(event.currentTarget)}
          sx={softButtonSx}
        >
          Filters
        </Button>

        <Menu
          anchorEl={menuAnchor}
          open={Boolean(menuAnchor)}
          onClose={() => setMenuAnchor(null)}
        >
          <MenuItem
            role="menuitemcheckbox"
            aria-checked={openOnly}
            onClick={() => setOpenOnly((value) => !value)}
          >
            {openOnly && <Check size={16} strokeWidth={1.75} style={{ marginRight: 8 }} />}
            <Box sx={{ ml: openOnly ? 0 : 3.5 }}>Hide full and closed</Box>
          </MenuItem>

          {(
            [
              ['nearest', 'Sort by nearest'],
              ['availability', 'Sort by availability'],
            ] as const
          ).map(([value, label]) => (
            <MenuItem
              key={value}
              role="menuitemradio"
              aria-checked={sort === value}
              onClick={() => setSort(value)}
            >
              {sort === value && (
                <Check size={16} strokeWidth={1.75} style={{ marginRight: 8 }} />
              )}
              <Box sx={{ ml: sort === value ? 0 : 3.5 }}>{label}</Box>
            </MenuItem>
          ))}
        </Menu>
      </Box>

      <Box sx={{ display: { xs: 'block', lg: 'none' }, mt: 1.5 }}>
        <FilterChips
          value={mobileView}
          onChange={setMobileView}
          ariaLabel="Choose map view or list view"
          options={[
            { value: 'map', label: 'Map view' },
            { value: 'list', label: 'List view' },
          ]}
        />
      </Box>

      <Box
        sx={{
          display: 'grid',
          gridTemplateColumns: {
            xs: 'minmax(0, 1fr)',
            lg: 'minmax(0, 1fr) 340px',
          },
          gap: 2,
          mt: 2,
          alignItems: 'start',
        }}
      >
        <Box
          sx={{
            minWidth: 0,
            display: {
              xs: mobileView === 'map' ? 'block' : 'none',
              lg: 'block',
            },
          }}
        >
          <MapCanvas
            locations={visible}
            selectedId={activeId}
            onSelect={setSelectedId}
            userPosition={userLocation.position}
            isDeviceLocation={userLocation.isDeviceLocation}
            locationStatus={userLocation.status}
            affectedAreaPolygon={resolved.affectedAreaPolygon}
          />

          <Legend />

          <Typography
            sx={{
              mt: 1,
              color: themeTokens.color.ink[600],
              fontSize: '0.76rem',
            }}
          >
            {mapDataNote}
          </Typography>
        </Box>

        <Box
          component="section"
          aria-labelledby="nearby-title"
          sx={{
            display: {
              xs: mobileView === 'list' ? 'flex' : 'none',
              lg: 'flex',
            },
            flexDirection: 'column',
            minWidth: 0,
            // Deliberate local scroll region: the list can be long, the page cannot.
            maxHeight: { lg: 590 },
            borderRadius: '18px',
            border: `1px solid ${themeTokens.color.line.subtle}`,
            backgroundColor: 'var(--panel-bg)',
            backgroundImage: themeTokens.gradient.glass,
            backdropFilter: themeTokens.glass.filter,
            WebkitBackdropFilter: themeTokens.glass.filter,
            boxShadow: themeTokens.shadow.surface,
          }}
        >
          <Box
            sx={{
              display: 'flex',
              alignItems: 'baseline',
              justifyContent: 'space-between',
              gap: 1,
              px: 2,
              pt: 1.75,
              pb: 1,
            }}
          >
            <Typography
              id="nearby-title"
              component="h2"
              sx={{
                color: themeTokens.color.ink[950],
                fontSize: '1.02rem',
                fontWeight: 750,
              }}
            >
              Nearby locations
            </Typography>

            <Typography
              role="status"
              sx={{
                color: themeTokens.color.ink[600],
                fontSize: '0.76rem',
              }}
            >
              {visible.length} shown
            </Typography>
          </Box>

          {visible.length === 0 ? (
            <EmptyState
              icon={<SlidersHorizontal size={18} strokeWidth={1.75} />}
              title="Nothing matches these filters"
              message="Try showing all location types or including full and closed places."
              action={
                <Button
                  onClick={() => {
                    setFilter('all');
                    setOpenOnly(false);
                  }}
                >
                  Clear filters
                </Button>
              }
            />
          ) : (
            <Box
              component="ul"
              sx={{
                m: 0,
                p: 0.75,
                overflowY: 'auto',
                listStyle: 'none',
              }}
            >
              {visible.map((location) => {
                const meta = kindMeta[location.kind];
                const status = availabilityMeta[location.availability];
                const active = location.id === activeId;

                return (
                  <Box
                    component="li"
                    key={location.id}
                    ref={(node: HTMLElement | null) => {
                      rowRefs.current[location.id] = node;
                    }}
                  >
                    <ButtonBase
                      type="button"
                      aria-pressed={active}
                      onClick={() =>
                        setSelectedId(active ? null : location.id)
                      }
                      sx={{
                        display: 'grid',
                        gridTemplateColumns: '44px minmax(0, 1fr) 20px',
                        alignItems: 'center',
                        gap: 1.25,
                        width: '100%',
                        p: 1.25,
                        borderRadius: '14px',
                        textAlign: 'left',
                        backgroundColor: active
                          ? 'rgba(122, 105, 231, 0.1)'
                          : 'transparent',

                        '&:hover': {
                          backgroundColor: 'rgba(122, 105, 231, 0.07)',
                        },
                      }}
                    >
                      <AccentIcon tone={meta.tone}>{meta.icon}</AccentIcon>

                      <Box sx={{ minWidth: 0 }}>
                        <Typography
                          sx={{
                            color: themeTokens.color.ink[950],
                            fontSize: '0.86rem',
                            fontWeight: 700,
                            lineHeight: 1.3,
                          }}
                        >
                          {location.name}
                        </Typography>

                        <Typography
                          sx={{
                            color: themeTokens.color.ink[600],
                            fontSize: '0.74rem',
                          }}
                        >
                          {meta.label} &middot; {location.distanceKm} km
                        </Typography>

                        <Box sx={{ mt: 0.6 }}>
                          <StatusChip
                            tone={status.tone}
                            label={status.label}
                            icon={status.icon}
                          />
                        </Box>
                      </Box>

                      <Box
                        aria-hidden="true"
                        sx={{
                          display: 'inline-flex',
                          color: themeTokens.color.ink[500],
                          transform: active ? 'rotate(90deg)' : 'none',
                          transition: 'transform 160ms ease',
                        }}
                      >
                        <ChevronRight size={18} strokeWidth={1.75} />
                      </Box>
                    </ButtonBase>

                    {active && (
                      <Box
                        role="region"
                        aria-label={`Details for ${location.name}`}
                        sx={{ px: 1.5, pb: 1.5, pt: 0.5 }}
                      >
                        <Typography
                          sx={{
                            color: themeTokens.color.ink[700],
                            fontSize: '0.78rem',
                            lineHeight: 1.5,
                          }}
                        >
                          {location.detail} {location.hours}.
                        </Typography>

                        <Button
                          component="a"
                          href={directionsUrl(location)}
                          target="_blank"
                          rel="noopener noreferrer"
                          size="small"
                          startIcon={<Navigation size={16} strokeWidth={1.75} />}
                          aria-label={`Get directions to ${location.name} (opens in a new tab)`}
                          sx={{ mt: 1, color: themeTokens.color.focus }}
                        >
                          Get directions
                        </Button>
                      </Box>
                    )}
                  </Box>
                );
              })}
            </Box>
          )}
        </Box>
      </Box>
    </PageCard>
  );
}

function Legend() {
  return (
    <Box
      component="ul"
      aria-label="Map key"
      sx={{
        display: 'flex',
        flexWrap: 'wrap',
        gap: 2,
        m: 0,
        mt: 1.5,
        p: 0,
        listStyle: 'none',
      }}
    >
      {mapKinds.map((kind) => (
        <Box
          component="li"
          key={kind}
          sx={{
            display: 'inline-flex',
            alignItems: 'center',
            gap: 0.75,
            color: themeTokens.color.ink[700],
            fontSize: '0.76rem',
            fontWeight: 600,
          }}
        >
          <Box
            aria-hidden="true"
            sx={{
              display: 'grid',
              placeItems: 'center',
              width: 20,
              height: 20,
              borderRadius: '50%',
              color: 'var(--text-inverse)',
              backgroundColor: kindMeta[kind].color,

              '& svg': { fontSize: 12 },
            }}
          >
            {kindMeta[kind].icon}
          </Box>
          {kindMeta[kind].label}
        </Box>
      ))}

      <Box
        component="li"
        sx={{
          display: 'inline-flex',
          alignItems: 'center',
          gap: 0.75,
          color: themeTokens.color.ink[700],
          fontSize: '0.76rem',
          fontWeight: 600,
        }}
      >
        <Box
          aria-hidden="true"
          sx={{
            width: 20,
            height: 14,
            borderRadius: '4px',
            backgroundColor: 'rgba(236, 111, 152, 0.25)',
            border: '1.5px solid rgba(236, 111, 152, 0.7)',
          }}
        />
        Affected area
      </Box>
    </Box>
  );
}
