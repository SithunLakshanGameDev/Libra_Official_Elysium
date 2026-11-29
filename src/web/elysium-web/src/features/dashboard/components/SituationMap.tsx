import {
  Crosshair,
  Expand,
  Search,
  X,
} from 'lucide-react';
import {
  Box,
  Chip,
  Dialog,
  DialogContent,
  IconButton,
  InputAdornment,
  OutlinedInput,
  Typography,
} from '@mui/material';
import {
  useEffect,
  useMemo,
  useRef,
  useState,
} from 'react';
import {
  MapContainer,
  Marker,
  Polygon,
  Popup,
  TileLayer,
  ZoomControl,
  useMap,
} from 'react-leaflet';
import { Link as RouterLink } from 'react-router-dom';
import type { Marker as LeafletMarker } from 'leaflet';

import { assistanceDetailsPath, routePaths } from '../../../routes/routePaths';
import { themeTokens } from '../../../theme/tokens';
import { useRequests } from '../../assistance/state/requestsStore';
import { statusMeta } from '../../assistance/statusMeta';
import { MarkerClusterGroup } from '../../map/components/MarkerClusterGroup';
import {
  facilityIcon,
  requestIcon,
  userLocationIcon,
} from '../../map/components/mapIcons';
import {
  kindMeta,
  mapCategoryColors,
  resolveMapLocations,
  type MapKind,
  type MapLocation,
} from '../../map/data/mapLocations';
import {
  resolveSupportRequestMarkers,
  type SupportRequestMarker,
} from '../../map/data/mapRequests';
import { useUserLocation } from '../../map/hooks/useUserLocation';

import 'leaflet/dist/leaflet.css';

export type SituationCategory =
  | 'affected'
  | 'shelter'
  | 'medical'
  | 'resource'
  | 'request';

const FACILITY_KINDS: MapKind[] = ['shelter', 'medical', 'resource'];

const CATEGORY_META: Record<
  SituationCategory,
  { label: string; color: string }
> = {
  affected: {
    label: 'Affected',
    color: mapCategoryColors.affected,
  },
  shelter: {
    label: 'Shelters',
    color: mapCategoryColors.shelter,
  },
  medical: {
    label: 'Medical',
    color: mapCategoryColors.medical,
  },
  resource: {
    label: 'Resources',
    color: mapCategoryColors.resource,
  },
  request: {
    label: 'Requests',
    color: mapCategoryColors.request,
  },
};

const ALL_CATEGORIES: SituationCategory[] = [
  'affected',
  'shelter',
  'medical',
  'resource',
  'request',
];

function MapController({
  center,
  fitPoints,
  flyTarget,
  recenterToken,
  locationStatus,
}: {
  center: [number, number];
  fitPoints: [number, number][];
  flyTarget: [number, number] | null;
  recenterToken: number;
  locationStatus: string;
}) {
  const map = useMap();
  const fittedForOrigin = useRef<string | null>(null);

  useEffect(() => {
    if (locationStatus === 'loading' || fitPoints.length === 0) {
      return;
    }

    const originKey = `${locationStatus}:${center[0].toFixed(5)},${center[1].toFixed(5)}`;
    if (fittedForOrigin.current === originKey) {
      return;
    }

    fittedForOrigin.current = originKey;
    map.fitBounds(fitPoints, {
      padding: [48, 48],
      maxZoom: 13,
      animate: locationStatus === 'ready',
    });
  }, [center, fitPoints, locationStatus, map]);

  useEffect(() => {
    if (recenterToken === 0) {
      return;
    }

    map.flyTo(center, Math.max(map.getZoom(), 13), { duration: 0.55 });
  }, [center, map, recenterToken]);

  useEffect(() => {
    if (!flyTarget) {
      return;
    }

    map.flyTo(flyTarget, Math.max(map.getZoom(), 14), { duration: 0.55 });
  }, [flyTarget, map]);

  return null;
}

function MapShell({
  mapKey,
  center,
  fitPoints,
  flyTarget,
  recenterToken,
  locationStatus,
  showAffected,
  facilities,
  requests,
  isDeviceLocation,
  height,
}: {
  mapKey: string;
  center: [number, number];
  fitPoints: [number, number][];
  flyTarget: [number, number] | null;
  recenterToken: number;
  locationStatus: string;
  showAffected: boolean;
  facilities: MapLocation[];
  requests: SupportRequestMarker[];
  isDeviceLocation: boolean;
  height: number | string;
}) {
  const markerRefs = useRef<Record<string, LeafletMarker | null>>({});
  const resolved = useMemo(
    () =>
      resolveMapLocations({
        latitude: center[0],
        longitude: center[1],
      }),
    [center],
  );

  useEffect(() => {
    if (!flyTarget) {
      return;
    }

    const matchId =
      facilities.find(
        (facility) =>
          facility.latitude === flyTarget[0] &&
          facility.longitude === flyTarget[1],
      )?.id ??
      requests.find(
        (request) =>
          request.latitude === flyTarget[0] &&
          request.longitude === flyTarget[1],
      )?.id;

    if (!matchId) {
      return;
    }

    const marker = markerRefs.current[matchId];
    if (marker) {
      marker.openPopup();
    }
  }, [facilities, flyTarget, requests]);

  return (
    <MapContainer
      key={mapKey}
      center={center}
      zoom={12}
      scrollWheelZoom
      zoomControl={false}
      attributionControl
      style={{ width: '100%', height }}
    >
      <TileLayer
        attribution='&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>'
        url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
      />

      <ZoomControl position="bottomright" />

      <MapController
        center={center}
        fitPoints={fitPoints}
        flyTarget={flyTarget}
        recenterToken={recenterToken}
        locationStatus={locationStatus}
      />

      {showAffected ? (
        <Polygon
          positions={resolved.affectedAreaPolygon}
          pathOptions={{
            color: mapCategoryColors.affected,
            weight: 2,
            fillColor: mapCategoryColors.affected,
            fillOpacity: 0.18,
          }}
        >
          <Popup>
            <Typography sx={{ fontWeight: 700, fontSize: '0.85rem' }}>
              Affected area
            </Typography>
            <Typography sx={{ fontSize: '0.75rem', color: '#5B6B7C' }}>
              Sample corridor near your location.
            </Typography>
          </Popup>
        </Polygon>
      ) : null}

      {isDeviceLocation ? (
        <Marker position={center} icon={userLocationIcon()} interactive={false} />
      ) : null}

      <MarkerClusterGroup>
        {facilities.map((facility) => (
          <Marker
            key={facility.id}
            position={[facility.latitude, facility.longitude]}
            icon={facilityIcon(facility.kind, false)}
            ref={(marker) => {
              markerRefs.current[facility.id] = marker;
            }}
          >
            <Popup>
              <Typography sx={{ fontWeight: 700, fontSize: '0.85rem' }}>
                {facility.name}
              </Typography>
              <Typography
                sx={{
                  mt: 0.25,
                  fontSize: '0.72rem',
                  fontWeight: 600,
                  color: kindMeta[facility.kind].color,
                }}
              >
                {kindMeta[facility.kind].label}
              </Typography>
              <Typography sx={{ mt: 0.5, fontSize: '0.75rem', color: '#5B6B7C' }}>
                {facility.detail}
              </Typography>
              <Typography
                component={RouterLink}
                to={routePaths.map}
                sx={{
                  display: 'inline-block',
                  mt: 0.75,
                  fontSize: '0.75rem',
                  fontWeight: 600,
                  color: themeTokens.color.brand.teal,
                }}
              >
                Open full map
              </Typography>
            </Popup>
          </Marker>
        ))}

        {requests.map((request) => (
          <Marker
            key={request.id}
            position={[request.latitude, request.longitude]}
            icon={requestIcon(false)}
            ref={(marker) => {
              markerRefs.current[request.id] = marker;
            }}
          >
            <Popup>
              <Typography sx={{ fontWeight: 700, fontSize: '0.85rem' }}>
                {request.title}
              </Typography>
              <Typography
                sx={{
                  mt: 0.25,
                  fontSize: '0.72rem',
                  fontWeight: 600,
                  color: mapCategoryColors.request,
                }}
              >
                Support request · {statusMeta[request.status].label}
              </Typography>
              <Typography sx={{ mt: 0.5, fontSize: '0.75rem', color: '#5B6B7C' }}>
                {request.detail}
              </Typography>
              <Typography
                component={RouterLink}
                to={assistanceDetailsPath(request.id)}
                sx={{
                  display: 'inline-block',
                  mt: 0.75,
                  fontSize: '0.75rem',
                  fontWeight: 600,
                  color: themeTokens.color.brand.teal,
                }}
              >
                View request
              </Typography>
            </Popup>
          </Marker>
        ))}
      </MarkerClusterGroup>
    </MapContainer>
  );
}

export interface SituationMapCounts {
  affected: number;
  shelter: number;
  medical: number;
  resource: number;
  request: number;
}

interface SituationMapProps {
  onCountsChange?: (counts: SituationMapCounts) => void;
}

/**
 * Interactive Situation Overview map: category filters, search, clustering,
 * recenter, and fullscreen — same origin resolver as the Map page.
 */
export function SituationMap({ onCountsChange }: SituationMapProps) {
  const userLocation = useUserLocation();
  const assistanceRequests = useRequests();

  const [enabled, setEnabled] = useState<Record<SituationCategory, boolean>>({
    affected: true,
    shelter: true,
    medical: true,
    resource: true,
    request: true,
  });
  const [search, setSearch] = useState('');
  const [flyTarget, setFlyTarget] = useState<[number, number] | null>(null);
  const [recenterToken, setRecenterToken] = useState(0);
  const [fullscreen, setFullscreen] = useState(false);

  const resolved = useMemo(
    () => resolveMapLocations(userLocation.position),
    [userLocation.position],
  );

  const requestMarkers = useMemo(
    () =>
      resolveSupportRequestMarkers(userLocation.position, assistanceRequests),
    [assistanceRequests, userLocation.position],
  );

  const facilities = useMemo(
    () => resolved.locations.filter((location) => FACILITY_KINDS.includes(location.kind)),
    [resolved.locations],
  );

  const counts = useMemo<SituationMapCounts>(
    () => ({
      affected: 1,
      shelter: facilities.filter((item) => item.kind === 'shelter').length,
      medical: facilities.filter((item) => item.kind === 'medical').length,
      resource: facilities.filter((item) => item.kind === 'resource').length,
      request: requestMarkers.length,
    }),
    [facilities, requestMarkers.length],
  );

  useEffect(() => {
    onCountsChange?.(counts);
  }, [counts, onCountsChange]);

  const query = search.trim().toLowerCase();

  const visibleFacilities = useMemo(() => {
    return facilities.filter((facility) => {
      if (!enabled[facility.kind as SituationCategory]) {
        return false;
      }

      if (!query) {
        return true;
      }

      return (
        facility.name.toLowerCase().includes(query) ||
        kindMeta[facility.kind].label.toLowerCase().includes(query)
      );
    });
  }, [enabled, facilities, query]);

  const visibleRequests = useMemo(() => {
    if (!enabled.request) {
      return [];
    }

    if (!query) {
      return requestMarkers;
    }

    return requestMarkers.filter(
      (request) =>
        request.title.toLowerCase().includes(query) ||
        request.detail.toLowerCase().includes(query) ||
        statusMeta[request.status].label.toLowerCase().includes(query),
    );
  }, [enabled.request, query, requestMarkers]);

  const center = useMemo(
    () =>
      [userLocation.position.latitude, userLocation.position.longitude] as [
        number,
        number,
      ],
    [userLocation.position.latitude, userLocation.position.longitude],
  );

  const fitPoints = useMemo(() => {
    const points: [number, number][] = [center];
    if (enabled.affected) {
      points.push(...resolved.affectedAreaPolygon);
    }
    visibleFacilities.forEach((facility) => {
      points.push([facility.latitude, facility.longitude]);
    });
    visibleRequests.forEach((request) => {
      points.push([request.latitude, request.longitude]);
    });
    return points;
  }, [
    center,
    enabled.affected,
    resolved.affectedAreaPolygon,
    visibleFacilities,
    visibleRequests,
  ]);

  const mapKey = userLocation.isDeviceLocation
    ? `device:${userLocation.position.latitude.toFixed(4)},${userLocation.position.longitude.toFixed(4)}`
    : `fallback:${userLocation.status}`;

  const handleSearchSubmit = () => {
    if (!query) {
      setFlyTarget(null);
      return;
    }

    const facilityHit = visibleFacilities.find(
      (facility) =>
        facility.name.toLowerCase().includes(query) ||
        kindMeta[facility.kind].label.toLowerCase().includes(query),
    );
    if (facilityHit) {
      setFlyTarget([facilityHit.latitude, facilityHit.longitude]);
      return;
    }

    const requestHit = visibleRequests.find(
      (request) =>
        request.title.toLowerCase().includes(query) ||
        request.detail.toLowerCase().includes(query),
    );
    if (requestHit) {
      setFlyTarget([requestHit.latitude, requestHit.longitude]);
    }
  };

  const toggleCategory = (category: SituationCategory) => {
    setEnabled((current) => ({
      ...current,
      [category]: !current[category],
    }));
  };

  const chrome = (
    <>
      <Box
        sx={{
          display: 'flex',
          flexWrap: 'wrap',
          gap: 1,
          alignItems: 'center',
        }}
      >
        <OutlinedInput
          size="small"
          value={search}
          onChange={(event) => setSearch(event.target.value)}
          onKeyDown={(event) => {
            if (event.key === 'Enter') {
              handleSearchSubmit();
            }
          }}
          placeholder="Search shelters, medical, requests…"
          inputProps={{ 'aria-label': 'Search map markers' }}
          startAdornment={
            <InputAdornment position="start">
              <Search size={16} strokeWidth={1.75} aria-hidden="true" />
            </InputAdornment>
          }
          sx={{
            flex: '1 1 160px',
            minWidth: 0,
            minHeight: 44,
            height: 44,
            backgroundColor: 'var(--input-bg)',
            backgroundImage: themeTokens.gradient.glass,
            backdropFilter: themeTokens.glass.filter,
            WebkitBackdropFilter: themeTokens.glass.filter,
            borderRadius: themeTokens.radius.control,
            fontSize: '0.8125rem',
          }}
        />

        <IconButton
          aria-label="Recenter on my location"
          onClick={() => setRecenterToken((token) => token + 1)}
          sx={{
            width: 44,
            height: 44,
            border: `1px solid ${themeTokens.color.line.default}`,
            borderRadius: themeTokens.radius.control,
            backgroundColor: 'var(--text-inverse)',
          }}
        >
          <Crosshair size={18} strokeWidth={1.75} aria-hidden="true" />
        </IconButton>

        <IconButton
          aria-label={fullscreen ? 'Exit fullscreen map' : 'Open fullscreen map'}
          onClick={() => setFullscreen((open) => !open)}
          sx={{
            width: 44,
            height: 44,
            border: `1px solid ${themeTokens.color.line.default}`,
            borderRadius: themeTokens.radius.control,
            backgroundColor: 'var(--text-inverse)',
          }}
        >
          {fullscreen ? (
            <X size={18} strokeWidth={1.75} aria-hidden="true" />
          ) : (
            <Expand size={18} strokeWidth={1.75} aria-hidden="true" />
          )}
        </IconButton>
      </Box>

      <Box
        role="group"
        aria-label="Map category filters"
        sx={{
          display: 'flex',
          flexWrap: 'wrap',
          gap: 0.75,
          mt: 1.25,
        }}
      >
        {ALL_CATEGORIES.map((category) => {
          const meta = CATEGORY_META[category];
          const active = enabled[category];
          const count = counts[category];

          return (
            <Chip
              key={category}
              clickable
              onClick={() => toggleCategory(category)}
              aria-pressed={active}
              label={`${meta.label} ${count}`}
              sx={{
                minHeight: 44,
                height: 44,
                fontWeight: 600,
                fontSize: '0.75rem',
                color: active ? themeTokens.color.ink[900] : themeTokens.color.ink[700],
                backgroundColor: active
                  ? 'var(--glass-fill-strong)'
                  : 'var(--glass-fill)',
                backdropFilter: themeTokens.glass.filter,
                WebkitBackdropFilter: themeTokens.glass.filter,
                border: `1px solid ${
                  active ? meta.color : themeTokens.color.line.default
                }`,
                boxShadow: active
                  ? `0 6px 18px color-mix(in srgb, ${meta.color} 18%, transparent)`
                  : 'none',
                transition: `background-color ${themeTokens.motion.standard}ms ${themeTokens.motion.easeOut}, border-color ${themeTokens.motion.standard}ms ${themeTokens.motion.easeOut}, box-shadow ${themeTokens.motion.deliberate}ms ${themeTokens.motion.easeOut}, transform ${themeTokens.motion.immediate}ms ${themeTokens.motion.easeOut}`,
                '&:hover': {
                  backgroundColor: 'var(--surface-hover)',
                },
                '&:focus-visible': {
                  outline: `2px solid ${themeTokens.color.focus}`,
                  outlineOffset: 2,
                },
              }}
            />
          );
        })}
      </Box>
    </>
  );

  const mapBoxSx = {
    position: 'relative' as const,
    isolation: 'isolate' as const,
    overflow: 'hidden',
    borderRadius: themeTokens.radius.card,
    border: `1px solid ${themeTokens.color.line.default}`,
    backgroundColor: 'var(--text-inverse)',
    boxShadow: '0 8px 24px rgba(20, 43, 69, 0.06)',
    minWidth: 0,
    width: '100%',
    height: {
      xs: 300,
      sm: 360,
      md: 420,
      lg: 480,
    },
    touchAction: 'pan-x pan-y',

    '& .leaflet-container': {
      width: '100%',
      height: '100%',
      fontFamily: 'inherit',
      zIndex: 0,
      touchAction: 'pan-x pan-y',
    },

    '& .elysium-facility-marker': {
      background: 'transparent',
      border: 0,
    },

    '& .leaflet-control-attribution': {
      fontSize: '0.65rem',
      maxWidth: '70%',
    },

    '& .leaflet-popup-content-wrapper': {
      borderRadius: 10,
      boxShadow: '0 8px 24px rgba(20, 43, 69, 0.12)',
      maxWidth: 'min(280px, 85vw)',
    },

    '& .leaflet-popup-content': {
      margin: '10px 12px',
      maxWidth: 'min(256px, 80vw)',
      overflowWrap: 'anywhere',
    },
  };

  const mapProps = {
    mapKey,
    center,
    fitPoints,
    flyTarget,
    recenterToken,
    locationStatus: userLocation.status,
    showAffected: enabled.affected,
    facilities: visibleFacilities,
    requests: visibleRequests,
    isDeviceLocation: userLocation.isDeviceLocation,
  };

  return (
    <Box>
      {chrome}

      <Box
        role="region"
        aria-label="Interactive situation map with shelters, medical support, resources, requests and affected areas"
        sx={{
          ...mapBoxSx,
          mt: 1.5,
        }}
      >
        <MapShell {...mapProps} height="100%" />
      </Box>

      <Dialog
        fullScreen
        open={fullscreen}
        onClose={() => setFullscreen(false)}
        aria-label="Fullscreen situation map"
      >
        <DialogContent
          sx={{
            display: 'flex',
            flexDirection: 'column',
            gap: 1.5,
            height: '100dvh',
            maxHeight: '100dvh',
            overflow: 'hidden',
            p: {
              xs: 1.5,
              md: 2,
            },
            backgroundColor: themeTokens.color.canvas.cool,
          }}
        >
          {chrome}
          <Box
            sx={{
              ...mapBoxSx,
              flex: 1,
              minHeight: 0,
              height: 'auto',
            }}
          >
            <MapShell {...mapProps} height="100%" />
          </Box>
        </DialogContent>
      </Dialog>
    </Box>
  );
}
