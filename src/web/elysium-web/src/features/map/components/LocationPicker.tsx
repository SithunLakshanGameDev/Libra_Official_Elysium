import { useEffect, useMemo, useState } from 'react';

import { useQuery } from '@tanstack/react-query';
import { Autocomplete, Box, TextField, Typography } from '@mui/material';
import L from 'leaflet';
import {
  MapContainer,
  Marker,
  TileLayer,
  useMap,
  useMapEvents,
} from 'react-leaflet';

import { apiClient } from '../../../api/apiClient';
import { apiEndpoints } from '../../../api/apiEndpoints';
import { themeTokens } from '../../../theme/tokens';
import { KANDY_FALLBACK } from '../geo';

import 'leaflet/dist/leaflet.css';

export interface PickedLocation {
  lat: number;
  lng: number;
  label?: string;
}

interface LocationSearchResult {
  label: string;
  latitude: number | null;
  longitude: number | null;
  placeType: string | null;
}

interface LocationPickerProps {
  value: PickedLocation | null;
  onChange: (value: PickedLocation) => void;
  height?: number;
  label?: string;
}

function pickerPinIcon() {
  return L.divIcon({
    className: 'elysium-location-picker-pin',
    iconSize: [28, 28],
    iconAnchor: [14, 28],
    html: `<div style="
      width:20px;height:20px;border-radius:50%;
      background:var(--primary);border:3px solid var(--panel-bg);
      box-shadow:0 2px 8px color-mix(in srgb, var(--text-primary) 25%, transparent);
    "></div>`,
  });
}

function MapRecenter({ lat, lng }: { lat: number; lng: number }) {
  const map = useMap();

  useEffect(() => {
    map.flyTo([lat, lng], Math.max(map.getZoom(), 13), { duration: 0.35 });
  }, [lat, lng, map]);

  return null;
}

function MapClickHandler({
  onPick,
}: {
  onPick: (lat: number, lng: number) => void;
}) {
  useMapEvents({
    click(event) {
      onPick(event.latlng.lat, event.latlng.lng);
    },
  });
  return null;
}

export function LocationPicker({
  value,
  onChange,
  height = 240,
  label = 'Search for a place',
}: LocationPickerProps) {
  const [query, setQuery] = useState(value?.label ?? '');
  const [debounced, setDebounced] = useState(query);

  useEffect(() => {
    const handle = window.setTimeout(() => setDebounced(query), 350);
    return () => window.clearTimeout(handle);
  }, [query]);

  const search = useQuery({
    queryKey: ['intelligence', 'locations', debounced],
    enabled: debounced.trim().length >= 2,
    retry: false,
    queryFn: ({ signal }) =>
      apiClient.get<LocationSearchResult[]>(
        `${apiEndpoints.intelligence.locationSearch}?q=${encodeURIComponent(debounced.trim())}`,
        { signal },
      ),
  });

  const center = useMemo((): [number, number] => {
    if (value) {
      return [value.lat, value.lng];
    }
    return [KANDY_FALLBACK.latitude, KANDY_FALLBACK.longitude];
  }, [value]);

  const pickAt = (lat: number, lng: number, nextLabel?: string) => {
    onChange({
      lat,
      lng,
      label: nextLabel ?? value?.label ?? query,
    });
  };

  return (
    <Box sx={{ display: 'grid', gap: 1.25 }}>
      <Autocomplete
        freeSolo
        options={(search.data ?? []).filter(
          (option) =>
            typeof option.latitude === 'number' &&
            typeof option.longitude === 'number',
        )}
        getOptionLabel={(option) =>
          typeof option === 'string' ? option : option.label
        }
        inputValue={query}
        onInputChange={(_event, next) => setQuery(next)}
        onChange={(_event, option) => {
          if (!option || typeof option === 'string') {
            return;
          }
          setQuery(option.label);
          pickAt(option.latitude as number, option.longitude as number, option.label);
        }}
        renderInput={(params) => (
          <TextField
            {...params}
            size="small"
            label={label}
            placeholder="Street, town, landmark…"
          />
        )}
        loading={search.isFetching}
        noOptionsText={
          debounced.trim().length < 2
            ? 'Type at least 2 characters'
            : search.isError
              ? 'Location search is unavailable'
              : 'No results'
        }
      />

      {value?.label ? (
        <Typography sx={{ fontSize: '0.76rem', color: themeTokens.color.ink[600] }}>
          Selected: {value.label}
        </Typography>
      ) : null}

      <Box
        sx={{
          height,
          borderRadius: '14px',
          overflow: 'hidden',
          border: `1px solid ${themeTokens.color.line.subtle}`,
          '& .leaflet-container': { width: '100%', height: '100%', fontFamily: 'inherit' },
          '& .elysium-location-picker-pin': { background: 'transparent', border: 0 },
        }}
      >
        <MapContainer
          center={center}
          zoom={value ? 13 : 7}
          scrollWheelZoom
          style={{ width: '100%', height: '100%' }}
        >
          <TileLayer
            attribution='&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>'
            url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
          />
          {value ? <MapRecenter lat={value.lat} lng={value.lng} /> : null}
          <MapClickHandler onPick={(lat, lng) => pickAt(lat, lng)} />
          {value ? (
            <Marker
              position={[value.lat, value.lng]}
              icon={pickerPinIcon()}
              draggable
              eventHandlers={{
                dragend: (event) => {
                  const latLng = event.target.getLatLng();
                  pickAt(latLng.lat, latLng.lng);
                },
              }}
            />
          ) : null}
        </MapContainer>
      </Box>

      <Typography sx={{ fontSize: '0.72rem', color: themeTokens.color.ink[600] }}>
        Click the map or drag the marker to set the centre point.
      </Typography>
    </Box>
  );
}