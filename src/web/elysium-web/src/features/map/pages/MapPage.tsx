import { useEffect, useMemo, useRef, useState } from 'react';

import { useQuery } from '@tanstack/react-query';
import {
  AlertTriangle,
  Check,
  ChevronRight,
  CloudRain,
  Navigation,
  RefreshCw,
  SlidersHorizontal,
} from 'lucide-react';
import {
  Box,
  Button,
  ButtonBase,
  FormControlLabel,
  Menu,
  MenuItem,
  Switch,
  Typography,
} from '@mui/material';

import { apiClient } from '../../../api/apiClient';
import { apiEndpoints } from '../../../api/apiEndpoints';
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
import { useAccount } from '../../../hooks/useAccount';
import { useQueryState } from '../../../hooks/useQueryState';
import { softButtonSx } from '../../../theme/surfaces';
import { themeTokens } from '../../../theme/tokens';
import {
  availabilityMeta,
  availabilityRank,
  type Availability,
} from '../../shared/availability';
import { directionsUrl, MapCanvas } from '../components/MapCanvas';
import type { RiskArea } from '../api/weatherApi';
import {
  countMapLocationsByKind,
  kindMeta,
  mapKinds,
  resolveMapLocations,
  type MapLocation,
} from '../data/mapLocations';
import type { MapKind } from '../data/mapLocations';
import {
  distanceKmBetween,
  roundDistanceKm,
  type LatLng,
} from '../geo';
import { useUserLocation } from '../hooks/useUserLocation';
import { useWeatherRisk } from '../hooks/useWeatherRisk';
import {
  affectedAreaSeverityColors,
  affectedAreaSeverityLabels,
  affectedAreaSeverityOptions,
} from '../affectedAreaStyles';
import type { PublicAffectedArea } from '../types/publicAffectedArea';
import {
  hazardLabels,
  riskLevelColors,
  riskLevelLabels,
  riskLevelRank,
} from '../weatherStyles';

const filters = ['all', ...mapKinds] as const;
type Filter = (typeof filters)[number];
type Sort = 'nearest' | 'availability';
type MobileView = 'map' | 'list';

const mapDataNote =
  'Live public shelters appear when available. Demo facilities fill gaps near your location.';

interface PublicShelterDto {
  id: string;
  name: string;
  address: string;
  latitude?: number | null;
  longitude?: number | null;
  capacity: number;
  occupancy: number;
  availableSpaces: number;
  status: string;
  hasAccessibleFacilities: boolean;
}

function shelterAvailability(status: string, availableSpaces: number): Availability {
  const normalized = status.toLowerCase();
  if (normalized.includes('close')) return 'closed';
  if (availableSpaces <= 0) return 'full';
  if (availableSpaces <= 10) return 'limited';
  return 'open';
}

export function MapPage() {
  const { isSignedIn } = useAccount();
  const [filter, setFilter] = useQueryState<Filter>('show', 'all', filters);
  const [selectedId, setSelectedId] = useState<string | null>(null);
  const [openOnly, setOpenOnly] = useState(false);
  const [sort, setSort] = useState<Sort>('nearest');
  const [menuAnchor, setMenuAnchor] = useState<HTMLElement | null>(null);
  const [mobileView, setMobileView] = useState<MobileView>('map');
  const [showRiskOverlay, setShowRiskOverlay] = useState(true);
  const [showShelters, setShowShelters] = useState(true);
  const [showAffectedZones, setShowAffectedZones] = useState(true);
  const userLocation = useUserLocation();
  const weatherRisk = useWeatherRisk(userLocation.position);

  const publicSheltersQuery = useQuery({
    queryKey: ['public', 'shelters'],
    queryFn: async () => {
      const page = await apiClient.get<{
        items: PublicShelterDto[];
      }>(`${apiEndpoints.public.shelters}?page=1&pageSize=100`);
      return page.items ?? [];
    },
    staleTime: 60_000,
    retry: false,
  });

  const publicAffectedAreasQuery = useQuery({
    queryKey: ['public', 'affected-areas'],
    queryFn: async () => {
      const items = await apiClient.get<PublicAffectedAreaApiDto[]>(
        apiEndpoints.public.affectedAreas,
      );
      return (items ?? []).map(normalizePublicAffectedArea);
    },
    staleTime: 60_000,
    retry: false,
  });

  const resolved = useMemo(
    () => resolveMapLocations(userLocation.position),
    [userLocation.position],
  );

  const liveShelterLocations = useMemo<MapLocation[]>(() => {
    const shelters = publicSheltersQuery.data ?? [];
    return shelters
      .filter(
        (shelter) =>
          typeof shelter.latitude === 'number' &&
          typeof shelter.longitude === 'number',
      )
      .map((shelter) => ({
        id: `live-shelter-${shelter.id}`,
        name: shelter.name,
        kind: 'shelter' as const,
        district: shelter.address,
        latitude: shelter.latitude as number,
        longitude: shelter.longitude as number,
        availability: shelterAvailability(
          shelter.status,
          shelter.availableSpaces,
        ),
        detail: `${shelter.availableSpaces} spaces available of ${shelter.capacity}.${
          shelter.hasAccessibleFacilities ? ' Accessible facilities.' : ''
        }`,
        hours: shelter.status,
      }));
  }, [publicSheltersQuery.data]);

  const visible = useMemo(() => {
    const demoWithoutSheltersWhenLive =
      liveShelterLocations.length > 0
        ? resolved.locations.filter((location) => location.kind !== 'shelter')
        : resolved.locations;
    // Guests and signed-in users both see public shelters; demo points remain as fallback.
    const combined = [
      ...liveShelterLocations,
      ...(isSignedIn ? demoWithoutSheltersWhenLive : demoWithoutSheltersWhenLive),
    ];

    const withDistance = combined.map((location) => ({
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
  }, [
    filter,
    isSignedIn,
    liveShelterLocations,
    openOnly,
    resolved.locations,
    sort,
    userLocation.position,
  ]);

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
          <MapLayerToggles
            showShelters={showShelters}
            onShowShelters={setShowShelters}
            showAffectedZones={showAffectedZones}
            onShowAffectedZones={setShowAffectedZones}
            showRiskOverlay={showRiskOverlay}
            onShowRiskOverlay={setShowRiskOverlay}
          />

          <MapCanvas
            locations={visible}
            selectedId={activeId}
            onSelect={setSelectedId}
            userPosition={userLocation.position}
            isDeviceLocation={userLocation.isDeviceLocation}
            locationStatus={userLocation.status}
            affectedAreaPolygon={resolved.affectedAreaPolygon}
            publicAffectedAreas={publicAffectedAreasQuery.data ?? []}
            riskAreas={weatherRisk.data?.areas ?? []}
            weatherPoints={weatherRisk.data?.snapshot.points ?? []}
            showShelters={showShelters}
            showAffectedZones={showAffectedZones}
            showRiskOverlay={showRiskOverlay}
          />

          <Legend
            hasLiveAffectedZones={
              (publicAffectedAreasQuery.data?.length ?? 0) > 0
            }
          />

          <Typography
            sx={{
              mt: 1,
              color: themeTokens.color.ink[600],
              fontSize: '0.76rem',
            }}
          >
            {mapDataNote}
          </Typography>

          <WeatherRiskPanel
            position={userLocation.position}
            weatherRisk={weatherRisk}
            showRiskOverlay={showRiskOverlay}
            onToggleOverlay={setShowRiskOverlay}
          />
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
                          ? 'var(--nav-active-bg)'
                          : 'transparent',

                        '&:hover': {
                          backgroundColor: 'var(--surface-hover)',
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

interface PublicAffectedAreaApiDto {
  id: string;
  incidentId?: string;
  crisisId?: string;
  title: string;
  description: string;
  severity: string;
  latitude: number;
  longitude: number;
  radiusMetres: number;
}

function normalizePublicAffectedArea(dto: PublicAffectedAreaApiDto): PublicAffectedArea {
  return {
    id: dto.id,
    incidentId: dto.incidentId ?? dto.crisisId ?? dto.id,
    title: dto.title,
    description: dto.description,
    severity: dto.severity,
    latitude: Number(dto.latitude),
    longitude: Number(dto.longitude),
    radiusMetres: dto.radiusMetres,
  };
}

function MapLayerToggles({
  showShelters,
  onShowShelters,
  showAffectedZones,
  onShowAffectedZones,
  showRiskOverlay,
  onShowRiskOverlay,
}: {
  showShelters: boolean;
  onShowShelters: (value: boolean) => void;
  showAffectedZones: boolean;
  onShowAffectedZones: (value: boolean) => void;
  showRiskOverlay: boolean;
  onShowRiskOverlay: (value: boolean) => void;
}) {
  return (
    <Box
      sx={{
        display: 'flex',
        flexWrap: 'wrap',
        gap: { xs: 1, sm: 2 },
        mb: 1.25,
        px: 0.25,
      }}
    >
      <FormControlLabel
        label="Shelters & facilities"
        control={
          <Switch
            checked={showShelters}
            onChange={(_, checked) => onShowShelters(checked)}
            size="small"
          />
        }
        sx={{
          m: 0,
          '& .MuiFormControlLabel-label': {
            fontSize: '0.8rem',
            color: themeTokens.color.ink[700],
          },
        }}
      />
      <FormControlLabel
        label="Affected zones"
        control={
          <Switch
            checked={showAffectedZones}
            onChange={(_, checked) => onShowAffectedZones(checked)}
            size="small"
          />
        }
        sx={{
          m: 0,
          '& .MuiFormControlLabel-label': {
            fontSize: '0.8rem',
            color: themeTokens.color.ink[700],
          },
        }}
      />
      <FormControlLabel
        label="Weather risk"
        control={
          <Switch
            checked={showRiskOverlay}
            onChange={(_, checked) => onShowRiskOverlay(checked)}
            size="small"
          />
        }
        sx={{
          m: 0,
          '& .MuiFormControlLabel-label': {
            fontSize: '0.8rem',
            color: themeTokens.color.ink[700],
          },
        }}
      />
    </Box>
  );
}

function Legend({ hasLiveAffectedZones }: { hasLiveAffectedZones: boolean }) {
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

      {hasLiveAffectedZones
        ? affectedAreaSeverityOptions.map((severity) => (
            <Box
              component="li"
              key={severity}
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
                  width: 16,
                  height: 16,
                  borderRadius: '50%',
                  backgroundColor: affectedAreaSeverityColors[severity],
                  border: '1px solid var(--border-color)',
                  opacity: 0.85,
                }}
              />
              {affectedAreaSeverityLabels[severity]} zone
            </Box>
          ))
        : (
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
                  backgroundColor: 'var(--danger-bg)',
                  border: '1.5px solid var(--critical)',
                }}
              />
              Affected area
            </Box>
          )}

      {(Object.keys(riskLevelColors) as Array<keyof typeof riskLevelColors>).map(
        (level) => (
          <Box
            component="li"
            key={level}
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
                width: 14,
                height: 14,
                borderRadius: '50%',
                backgroundColor: riskLevelColors[level],
                border: '1px solid var(--border-color)',
              }}
            />
            {riskLevelLabels[level]} risk
          </Box>
        ),
      )}
    </Box>
  );
}

function WeatherRiskPanel({
  position,
  weatherRisk,
  showRiskOverlay,
  onToggleOverlay,
}: {
  position: LatLng;
  weatherRisk: ReturnType<typeof useWeatherRisk>;
  showRiskOverlay: boolean;
  onToggleOverlay: (value: boolean) => void;
}) {
  const centerPoint = weatherRisk.data?.snapshot.points.find(
    (point) =>
      Math.abs(point.latitude - weatherRisk.data!.snapshot.centerLatitude) <
        0.01 &&
      Math.abs(point.longitude - weatherRisk.data!.snapshot.centerLongitude) <
        0.01,
  ) ?? weatherRisk.data?.snapshot.points[0];

  const sortedAreas = useMemo(() => {
    const areas = weatherRisk.data?.areas ?? [];
    return [...areas].sort((a, b) => {
      const levelDiff = riskLevelRank(b.level) - riskLevelRank(a.level);
      if (levelDiff !== 0) {
        return levelDiff;
      }

      return (
        distanceKmBetween(position, {
          latitude: a.latitude,
          longitude: a.longitude,
        }) -
        distanceKmBetween(position, {
          latitude: b.latitude,
          longitude: b.longitude,
        })
      );
    });
  }, [weatherRisk.data?.areas, position]);

  const updatedLabel = weatherRisk.data
    ? new Date(weatherRisk.data.generatedAt).toLocaleTimeString([], {
        hour: '2-digit',
        minute: '2-digit',
      })
    : null;

  const sourceLabel =
    weatherRisk.data?.source === 'gemini'
      ? 'Gemini AI'
      : weatherRisk.data?.source === 'rules'
        ? 'Rule-based'
        : weatherRisk.data?.source ?? '—';

  return (
    <PageCard sx={{ mt: 2 }} labelledBy="weather-now-title">
      <Box
        sx={{
          display: 'flex',
          flexWrap: 'wrap',
          alignItems: 'center',
          justifyContent: 'space-between',
          gap: 1,
        }}
      >
        <Typography
          id="weather-now-title"
          component="h2"
          sx={{
            color: themeTokens.color.ink[950],
            fontSize: '1.02rem',
            fontWeight: 750,
            display: 'inline-flex',
            alignItems: 'center',
            gap: 1,
          }}
        >
          <CloudRain size={18} strokeWidth={1.75} aria-hidden="true" />
          Weather now
        </Typography>

        <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
          <FormControlLabel
            control={
              <Switch
                checked={showRiskOverlay}
                onChange={(_, checked) => onToggleOverlay(checked)}
                size="small"
                slotProps={{ input: { 'aria-label': 'Show weather risk overlay' } }}
              />
            }
            label="Risk overlay"
            sx={{
              m: 0,
              '& .MuiFormControlLabel-label': {
                fontSize: '0.8rem',
                color: themeTokens.color.ink[700],
              },
            }}
          />
          <Button
            type="button"
            onClick={weatherRisk.refresh}
            startIcon={<RefreshCw size={14} strokeWidth={1.75} />}
            sx={{ ...softButtonSx, minHeight: 36 }}
          >
            Refresh
          </Button>
        </Box>
      </Box>

      {centerPoint ? (
        <Box
          sx={{
            mt: 1.5,
            display: 'grid',
            gridTemplateColumns: {
              xs: 'repeat(2, minmax(0, 1fr))',
              sm: 'repeat(5, minmax(0, 1fr))',
            },
            gap: 1,
          }}
        >
          <WeatherMetric
            label="Temp"
            value={`${centerPoint.current.temperatureC.toFixed(1)}°C`}
          />
          <WeatherMetric
            label="Humidity"
            value={`${centerPoint.current.relativeHumidityPct.toFixed(0)}%`}
          />
          <WeatherMetric
            label="Wind"
            value={`${centerPoint.current.windSpeedKmh.toFixed(0)} km/h`}
          />
          <WeatherMetric
            label="Gusts"
            value={`${centerPoint.current.windGustsKmh.toFixed(0)} km/h`}
          />
          <WeatherMetric
            label="Rain 24h"
            value={`${centerPoint.next24Hours.totalPrecipitationMm.toFixed(0)} mm`}
          />
        </Box>
      ) : (
        <Typography
          sx={{ mt: 1.25, color: themeTokens.color.ink[600], fontSize: '0.84rem' }}
        >
          {weatherRisk.status === 'loading'
            ? 'Loading live weather…'
            : weatherRisk.error ?? 'Weather data is not available yet.'}
        </Typography>
      )}

      <Typography
        sx={{
          mt: 1.25,
          color: themeTokens.color.ink[600],
          fontSize: '0.76rem',
        }}
        role="status"
      >
        {updatedLabel
          ? `Updated ${updatedLabel}, source: ${sourceLabel}`
          : weatherRisk.status === 'loading'
            ? 'Fetching risk analysis…'
            : 'Waiting for weather risk analysis.'}
      </Typography>

      <Typography
        component="h3"
        sx={{
          mt: 2,
          mb: 1,
          color: themeTokens.color.ink[950],
          fontSize: '0.95rem',
          fontWeight: 750,
          display: 'inline-flex',
          alignItems: 'center',
          gap: 0.75,
        }}
      >
        <AlertTriangle size={16} strokeWidth={1.75} aria-hidden="true" />
        High-risk areas near you
      </Typography>

      {sortedAreas.length === 0 ? (
        <Typography
          sx={{ color: themeTokens.color.ink[600], fontSize: '0.84rem' }}
        >
          No elevated weather risks detected for this location right now.
        </Typography>
      ) : (
        <Box component="ul" sx={{ m: 0, p: 0, listStyle: 'none', display: 'grid', gap: 1 }}>
          {sortedAreas.map((area, index) => (
            <RiskAreaRow
              key={`${area.hazard}-${area.latitude}-${area.longitude}-${index}`}
              area={area}
              position={position}
            />
          ))}
        </Box>
      )}
    </PageCard>
  );
}

function WeatherMetric({ label, value }: { label: string; value: string }) {
  return (
    <Box
      sx={{
        p: 1.1,
        borderRadius: '10px',
        border: `1px solid ${themeTokens.color.line.subtle}`,
        backgroundColor: 'var(--surface-secondary)',
      }}
    >
      <Typography
        sx={{
          color: themeTokens.color.ink[600],
          fontSize: '0.68rem',
          fontWeight: 650,
          textTransform: 'uppercase',
          letterSpacing: '0.04em',
        }}
      >
        {label}
      </Typography>
      <Typography
        sx={{
          mt: 0.35,
          color: themeTokens.color.ink[950],
          fontSize: '0.95rem',
          fontWeight: 750,
        }}
      >
        {value}
      </Typography>
    </Box>
  );
}

function RiskAreaRow({
  area,
  position,
}: {
  area: RiskArea;
  position: LatLng;
}) {
  const distance = roundDistanceKm(
    distanceKmBetween(position, {
      latitude: area.latitude,
      longitude: area.longitude,
    }),
  );

  return (
    <Box
      component="li"
      sx={{
        p: 1.25,
        borderRadius: '12px',
        border: `1px solid ${themeTokens.color.line.subtle}`,
        borderLeft: `4px solid ${riskLevelColors[area.level]}`,
        backgroundColor: 'var(--panel-bg)',
      }}
    >
      <Typography
        sx={{
          color: themeTokens.color.ink[950],
          fontSize: '0.88rem',
          fontWeight: 750,
        }}
      >
        {riskLevelLabels[area.level]} · {hazardLabels[area.hazard]} · {distance}{' '}
        km
      </Typography>
      <Typography
        sx={{
          mt: 0.35,
          color: themeTokens.color.ink[700],
          fontSize: '0.8rem',
          lineHeight: 1.45,
        }}
      >
        {area.reason}
      </Typography>
      <Typography
        sx={{
          mt: 0.35,
          color: themeTokens.color.ink[600],
          fontSize: '0.78rem',
          lineHeight: 1.45,
        }}
      >
        {area.advice}
      </Typography>
    </Box>
  );
}
