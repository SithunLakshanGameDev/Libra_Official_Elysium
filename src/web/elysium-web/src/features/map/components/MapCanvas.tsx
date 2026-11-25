import {
  CloseRounded,
  DirectionsOutlined,
  MyLocationRounded,
} from '@mui/icons-material';
import {
  Box,
  Button,
  IconButton,
  Typography,
} from '@mui/material';
import { useEffect, useMemo, useRef, useState } from 'react';
import {
  MapContainer,
  Marker,
  Polygon,
  TileLayer,
  useMap,
} from 'react-leaflet';
import type { LatLngBoundsExpression } from 'leaflet';

import { StatusChip } from '../../../components/page/Badges';
import { directionsToCoordsUrl } from '../../shared/directions';
import { availabilityMeta } from '../../shared/availability';
import { themeTokens } from '../../../theme/tokens';
import { kindMeta, mapCategoryColors } from '../data/mapLocations';
import type { MapLocationWithDistance } from '../data/mapLocations';
import type { LatLng } from '../geo';
import { facilityIcon, userLocationIcon } from './mapIcons';

import 'leaflet/dist/leaflet.css';

export function directionsUrl(location: MapLocationWithDistance) {
  return directionsToCoordsUrl(location.latitude, location.longitude);
}

interface MapCanvasProps {
  locations: MapLocationWithDistance[];
  selectedId: string | null;
  onSelect: (id: string | null) => void;
  userPosition: LatLng;
  isDeviceLocation: boolean;
  locationStatus: 'loading' | 'ready' | 'denied' | 'unavailable';
  affectedAreaPolygon: [number, number][];
}

function buildSceneBounds(
  userPosition: LatLng,
  locations: MapLocationWithDistance[],
): LatLngBoundsExpression {
  const points: [number, number][] = [
    [userPosition.latitude, userPosition.longitude],
    ...locations.map(
      (location) =>
        [location.latitude, location.longitude] as [number, number],
    ),
  ];

  return points;
}

function MapViewController({
  selected,
  userPosition,
  locations,
  locationStatus,
  recenterToken,
}: {
  selected: MapLocationWithDistance | undefined;
  userPosition: LatLng;
  locations: MapLocationWithDistance[];
  locationStatus: MapCanvasProps['locationStatus'];
  recenterToken: number;
}) {
  const map = useMap();
  const fittedForOrigin = useRef<string | null>(null);

  useEffect(() => {
    if (!selected) {
      return;
    }

    map.flyTo([selected.latitude, selected.longitude], Math.max(map.getZoom(), 14), {
      duration: 0.6,
    });
  }, [map, selected]);

  useEffect(() => {
    if (recenterToken === 0) {
      return;
    }

    map.flyTo([userPosition.latitude, userPosition.longitude], 14, {
      duration: 0.6,
    });
  }, [map, recenterToken, userPosition.latitude, userPosition.longitude]);

  useEffect(() => {
    // Fit once for the initial origin, then again when device GPS becomes ready.
    if (locationStatus === 'loading') {
      return;
    }

    const originKey = `${locationStatus}:${userPosition.latitude.toFixed(5)},${userPosition.longitude.toFixed(5)}`;
    if (fittedForOrigin.current === originKey) {
      return;
    }

    fittedForOrigin.current = originKey;
    map.fitBounds(buildSceneBounds(userPosition, locations), {
      padding: [48, 48],
      maxZoom: 14,
      animate: locationStatus === 'ready',
    });
  }, [
    locations,
    locationStatus,
    map,
    userPosition.latitude,
    userPosition.longitude,
  ]);

  return null;
}

export function MapCanvas({
  locations,
  selectedId,
  onSelect,
  userPosition,
  isDeviceLocation,
  locationStatus,
  affectedAreaPolygon,
}: MapCanvasProps) {
  const [recenterToken, setRecenterToken] = useState(0);
  const [locateMessage, setLocateMessage] = useState<string | null>(null);

  const selected = locations.find((location) => location.id === selectedId);

  const center = useMemo(
    () =>
      [userPosition.latitude, userPosition.longitude] as [number, number],
    [userPosition.latitude, userPosition.longitude],
  );

  // Remount when the origin identity changes (fallback → device) so MapContainer
  // is not stuck on the initial center.
  const mapKey = isDeviceLocation
    ? `device:${userPosition.latitude.toFixed(4)},${userPosition.longitude.toFixed(4)}`
    : `fallback:${locationStatus}`;

  const handleLocate = () => {
    if (!isDeviceLocation) {
      setLocateMessage(
        locationStatus === 'denied'
          ? 'Location permission is blocked. Showing an approximate area nearby.'
          : 'Device location is unavailable. Showing an approximate area nearby.',
      );
      setRecenterToken((value) => value + 1);
      return;
    }

    setLocateMessage(null);
    setRecenterToken((value) => value + 1);
  };

  return (
    <Box
      role="group"
      aria-label="Map of shelters, medical support, resource hubs and volunteer points near you"
      sx={{
        position: 'relative',
        isolation: 'isolate',
        height: { xs: 380, md: 540 },
        overflow: 'hidden',
        borderRadius: '18px',
        border: `1px solid ${themeTokens.color.line.subtle}`,

        '& .leaflet-container': {
          width: '100%',
          height: '100%',
          fontFamily: 'inherit',
          zIndex: 0,
        },

        '& .elysium-facility-marker, & .elysium-user-marker': {
          background: 'transparent',
          border: 0,
        },
      }}
    >
      <MapContainer
        key={mapKey}
        center={center}
        zoom={12}
        scrollWheelZoom
        zoomControl
        style={{ width: '100%', height: '100%' }}
      >
        <TileLayer
          attribution='&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>'
          url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
        />

        <Polygon
          positions={affectedAreaPolygon}
          pathOptions={{
            color: mapCategoryColors.affected,
            weight: 2,
            fillColor: mapCategoryColors.affected,
            fillOpacity: 0.18,
          }}
        />

        {locations.map((location) => (
          <Marker
            key={location.id}
            position={[location.latitude, location.longitude]}
            icon={facilityIcon(location.kind, location.id === selectedId)}
            eventHandlers={{
              click: () =>
                onSelect(location.id === selectedId ? null : location.id),
            }}
            opacity={location.availability === 'closed' ? 0.7 : 1}
          />
        ))}

        {isDeviceLocation ? (
          <Marker
            position={[userPosition.latitude, userPosition.longitude]}
            icon={userLocationIcon()}
            zIndexOffset={500}
          />
        ) : null}

        <MapViewController
          selected={selected}
          userPosition={userPosition}
          locations={locations}
          locationStatus={locationStatus}
          recenterToken={recenterToken}
        />
      </MapContainer>

      <Box
        sx={{
          position: 'absolute',
          zIndex: 500,
          top: 14,
          right: 14,
          display: 'grid',
          gap: 1,
        }}
      >
        <IconButton
          aria-label="Show my location"
          onClick={handleLocate}
          sx={{
            width: 38,
            height: 38,
            borderRadius: '10px',
            color: themeTokens.color.ink[800],
            backgroundColor: 'var(--panel-bg)',
            boxShadow: '0 8px 20px rgba(60,55,94,0.14)',
            '&:hover': { backgroundColor: 'var(--text-inverse)' },
          }}
        >
          <MyLocationRounded fontSize="small" />
        </IconButton>
      </Box>

      <Box
        sx={{
          position: 'absolute',
          zIndex: 500,
          top: 14,
          left: 14,
          display: 'inline-flex',
          alignItems: 'center',
          gap: 0.9,
          px: 1.4,
          py: 0.6,
          borderRadius: themeTokens.radius.pill,
          color: themeTokens.color.ink[800],
          backgroundColor: 'var(--panel-bg)',
          fontSize: '0.74rem',
          fontWeight: 700,
          boxShadow: '0 6px 16px rgba(60,55,94,0.1)',
        }}
      >
        <Box
          component="span"
          aria-hidden="true"
          sx={{
            width: 8,
            height: 8,
            borderRadius: '50%',
            backgroundColor: isDeviceLocation
              ? themeTokens.color.brand.blue
              : themeTokens.color.semantic.warning,
          }}
        />
        {isDeviceLocation ? 'Your location' : 'Approximate location'}
      </Box>

      {locateMessage ? (
        <Typography
          role="status"
          sx={{
            position: 'absolute',
            zIndex: 500,
            left: 14,
            right: 60,
            top: 52,
            px: 1.25,
            py: 0.75,
            borderRadius: '10px',
            backgroundColor: 'var(--panel-bg)',
            boxShadow: '0 6px 16px rgba(60,55,94,0.12)',
            color: themeTokens.color.ink[700],
            fontSize: '0.74rem',
          }}
        >
          {locateMessage}
        </Typography>
      ) : null}

      {selected ? (
        <Box
          role="region"
          aria-label={`Details for ${selected.name}`}
          sx={{
            position: 'absolute',
            zIndex: 500,
            left: 14,
            bottom: 14,
            width: 'min(340px, calc(100% - 28px))',
            p: 2,
            borderRadius: '16px',
            backgroundColor: 'var(--panel-bg)',
            boxShadow: themeTokens.shadow.floating,
          }}
        >
          <IconButton
            aria-label="Close details"
            size="small"
            onClick={() => onSelect(null)}
            sx={{ position: 'absolute', top: 6, right: 6 }}
          >
            <CloseRounded fontSize="small" />
          </IconButton>

          <Typography
            sx={{
              pr: 4,
              color: themeTokens.color.ink[950],
              fontSize: '0.98rem',
              fontWeight: 750,
              lineHeight: 1.3,
            }}
          >
            {selected.name}
          </Typography>

          <Typography
            sx={{
              mt: 0.25,
              color: themeTokens.color.ink[600],
              fontSize: '0.78rem',
            }}
          >
            {kindMeta[selected.kind].label} &middot; {selected.distanceKm} km
            away &middot; {selected.hours}
          </Typography>

          <Box
            sx={{
              display: 'flex',
              flexWrap: 'wrap',
              alignItems: 'center',
              gap: 1,
              mt: 1.25,
            }}
          >
            <StatusChip
              tone={availabilityMeta[selected.availability].tone}
              label={availabilityMeta[selected.availability].label}
              icon={availabilityMeta[selected.availability].icon}
            />
          </Box>

          <Typography
            sx={{
              mt: 1,
              color: themeTokens.color.ink[700],
              fontSize: '0.8rem',
              lineHeight: 1.5,
            }}
          >
            {selected.detail}
          </Typography>

          <Button
            component="a"
            href={directionsUrl(selected)}
            target="_blank"
            rel="noopener noreferrer"
            variant="contained"
            size="small"
            startIcon={<DirectionsOutlined />}
            aria-label={`Get directions to ${selected.name} (opens in a new tab)`}
            sx={{
              mt: 1.5,
              minHeight: 38,
              borderRadius: themeTokens.radius.control,
              backgroundColor: themeTokens.color.brand.navy,
              backgroundImage: 'none',
              '&:hover': {
                backgroundColor: '#0E1F33',
                backgroundImage: 'none',
              },
            }}
          >
            Get directions
          </Button>
        </Box>
      ) : null}
    </Box>
  );
}
