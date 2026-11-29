import { Box } from '@mui/material';
import { useEffect, useMemo } from 'react';
import {
  MapContainer,
  Marker,
  Polygon,
  TileLayer,
  useMap,
} from 'react-leaflet';

import { themeTokens } from '../../../theme/tokens';
import { facilityIcon } from '../../map/components/mapIcons';
import { mapCategoryColors, resolveMapLocations } from '../../map/data/mapLocations';
import { useUserLocation } from '../../map/hooks/useUserLocation';

import 'leaflet/dist/leaflet.css';

const PREVIEW_IDS = [
  'kandy-central-college',
  'peradeniya-hall',
  'katugastota-centre',
  'district-general-hospital',
  'community-resource-hub',
] as const;

function PreviewFitBounds({
  points,
}: {
  points: [number, number][];
}) {
  const map = useMap();

  useEffect(() => {
    if (points.length === 0) {
      return;
    }

    map.fitBounds(points, {
      padding: [28, 28],
      maxZoom: 13,
      animate: false,
    });
  }, [map, points]);

  return null;
}

/**
 * Compact read-only Leaflet preview of the same demo facilities shown on the
 * full Map page. Interaction lives on the Map route.
 */
export function MapPreview() {
  const userLocation = useUserLocation();

  const resolved = useMemo(
    () => resolveMapLocations(userLocation.position),
    [userLocation.position],
  );

  const previewPins = resolved.locations.filter((location) =>
    (PREVIEW_IDS as readonly string[]).includes(location.id),
  );

  const center = useMemo(
    () =>
      [userLocation.position.latitude, userLocation.position.longitude] as [
        number,
        number,
      ],
    [userLocation.position.latitude, userLocation.position.longitude],
  );

  const fitPoints = useMemo(
    () => [
      center,
      ...previewPins.map(
        (location) =>
          [location.latitude, location.longitude] as [number, number],
      ),
    ],
    [center, previewPins],
  );

  const mapKey = userLocation.isDeviceLocation
    ? `device:${userLocation.position.latitude.toFixed(4)},${userLocation.position.longitude.toFixed(4)}`
    : `fallback:${userLocation.status}`;

  return (
    <Box
      role="img"
      aria-label="Map preview of shelters, medical support, resource hubs and an affected area near you. Open the full map for details."
      sx={{
        position: 'relative',
        isolation: 'isolate',
        minHeight: {
          xs: 320,
          md: 280,
        },
        overflow: 'hidden',
        borderRadius: themeTokens.radius.card,
        border: `1px solid ${themeTokens.color.line.default}`,

        '& .leaflet-container': {
          width: '100%',
          height: '100%',
          minHeight: 'inherit',
          fontFamily: 'inherit',
          zIndex: 0,
        },

        '& .elysium-facility-marker': {
          background: 'transparent',
          border: 0,
        },

        '& .leaflet-control-attribution': {
          fontSize: '0.65rem',
        },
      }}
    >
      <MapContainer
        key={mapKey}
        center={center}
        zoom={11}
        scrollWheelZoom={false}
        dragging={false}
        doubleClickZoom={false}
        zoomControl={false}
        attributionControl
        style={{ width: '100%', height: '100%', minHeight: 280 }}
      >
        <TileLayer
          attribution='&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>'
          url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
        />

        <Polygon
          positions={resolved.affectedAreaPolygon}
          pathOptions={{
            color: mapCategoryColors.affected,
            weight: 2,
            fillColor: mapCategoryColors.affected,
            fillOpacity: 0.18,
          }}
        />

        {previewPins.map((location) => (
          <Marker
            key={location.id}
            position={[location.latitude, location.longitude]}
            icon={facilityIcon(location.kind, false)}
            interactive={false}
          />
        ))}

        <PreviewFitBounds points={fitPoints} />
      </MapContainer>

      <Box
        sx={{
          position: 'absolute',
          zIndex: 500,
          right: 14,
          bottom: 12,
          display: 'inline-flex',
          alignItems: 'center',
          gap: 0.9,
          px: 1.5,
          py: 0.7,
          borderRadius: themeTokens.radius.pill,
          color: themeTokens.color.ink[800],
          backgroundColor: 'var(--panel-bg)',
          fontSize: '0.74rem',
          fontWeight: 600,
          boxShadow: 'none',
          border: '1px solid var(--border-color)',
          pointerEvents: 'none',
        }}
      >
        Live map preview
      </Box>
    </Box>
  );
}
