import {
  AddRounded,
  CloseRounded,
  DirectionsOutlined,
  MyLocationRounded,
  RemoveRounded,
} from '@mui/icons-material';
import {
  Box,
  Button,
  ButtonBase,
  IconButton,
  Typography,
} from '@mui/material';
import { useState } from 'react';

import { StatusChip } from '../../../components/page/Badges';
import { themeTokens } from '../../../theme/tokens';
import { availabilityMeta } from '../../shared/availability';
import { kindMeta } from '../data/mapLocations';
import type { MapLocation } from '../data/mapLocations';
import { MapTerrain } from './MapTerrain';

export function directionsUrl(location: MapLocation) {
  const query = `${location.name}, ${location.district} District, Sri Lanka`;

  return `https://www.google.com/maps/search/?api=1&query=${encodeURIComponent(query)}`;
}

const MIN_ZOOM = 1;
const MAX_ZOOM = 2.2;
const ZOOM_STEP = 0.4;

const controlSx = {
  width: 38,
  height: 38,
  borderRadius: '10px',
  color: themeTokens.color.ink[800],
  '&:hover': { backgroundColor: 'rgba(31,40,75,0.05)' },
} as const;

interface MapCanvasProps {
  locations: MapLocation[];
  selectedId: string | null;
  onSelect: (id: string | null) => void;
}

export function MapCanvas({
  locations,
  selectedId,
  onSelect,
}: MapCanvasProps) {
  const [zoom, setZoom] = useState(1);
  const selected = locations.find((location) => location.id === selectedId);

  // Pins keep a constant size, so zooming moves them instead of scaling them.
  const place = (value: number) => 50 + (value - 50) * zoom;

  return (
    <Box
      role="group"
      aria-label="Map of shelters, medical support, resource hubs and volunteer points around Kandy"
      sx={{
        position: 'relative',
        isolation: 'isolate',
        height: { xs: 380, md: 540 },
        overflow: 'hidden',
        borderRadius: '18px',
        backgroundColor: '#E5EDDB',
        border: `1px solid ${themeTokens.color.line.subtle}`,
      }}
    >
      <Box
        aria-hidden="true"
        onClick={() => onSelect(null)}
        sx={{
          position: 'absolute',
          inset: 0,
          transform: `scale(${zoom})`,
          transformOrigin: 'center',
          transition: 'transform 220ms ease',
        }}
      >
        <MapTerrain />

        <Box
          component="svg"
          viewBox="0 0 100 100"
          preserveAspectRatio="none"
          sx={{
            position: 'absolute',
            inset: 0,
            width: '100%',
            height: '100%',
          }}
        >
          <polygon
            points="71.2,15 80.8,43.6 75.7,72 66.2,73.6 57.2,49.8 62.3,28.6"
            fill="rgba(236, 111, 152, 0.2)"
            stroke="rgba(236, 111, 152, 0.65)"
            strokeWidth="1.4"
            vectorEffect="non-scaling-stroke"
          />
        </Box>
      </Box>

      <Box
        sx={{
          position: 'absolute',
          zIndex: 1,
          left: `${place(48)}%`,
          top: `${place(41)}%`,
          display: 'inline-flex',
          alignItems: 'center',
          gap: 1,
          px: 2,
          py: 0.85,
          borderRadius: themeTokens.radius.pill,
          color: '#fff',
          backgroundColor: themeTokens.color.ink[900],
          fontSize: '0.84rem',
          fontWeight: 650,
          boxShadow: themeTokens.shadow.interactive,
          transform: 'translate(-50%, -50%)',
          pointerEvents: 'none',
          transition: 'left 220ms ease, top 220ms ease',
        }}
      >
        <Box
          component="span"
          aria-hidden="true"
          sx={{
            width: 8,
            height: 8,
            borderRadius: '50%',
            backgroundColor: themeTokens.color.brand.rose,
          }}
        />
        Kandy
      </Box>

      {locations.map((location) => {
        const left = place(location.left);
        const top = place(location.top);
        const meta = kindMeta[location.kind];
        const active = location.id === selectedId;

        if (left < 3 || left > 97 || top < 5 || top > 95) {
          return null;
        }

        return (
          <ButtonBase
            key={location.id}
            type="button"
            aria-label={`${location.name}, ${meta.label}, ${availabilityMeta[location.availability].label}`}
            aria-pressed={active}
            onClick={() => onSelect(active ? null : location.id)}
            sx={{
              position: 'absolute',
              zIndex: active ? 3 : 2,
              left: `${left}%`,
              top: `${top}%`,
              display: 'grid',
              placeItems: 'center',
              width: active ? 42 : 34,
              height: active ? 42 : 34,
              borderRadius: '50%',
              color: '#fff',
              backgroundColor: meta.color,
              border: '3px solid rgba(255,255,255,0.96)',
              boxShadow: active
                ? `0 0 0 4px ${meta.color}55, 0 10px 22px rgba(51,45,88,0.3)`
                : '0 8px 18px rgba(51,45,88,0.22)',
              opacity: location.availability === 'closed' ? 0.7 : 1,
              transform: 'translate(-50%, -62%)',
              transition:
                'left 220ms ease, top 220ms ease, width 160ms ease, height 160ms ease',

              '&::after': {
                content: '""',
                position: 'absolute',
                bottom: -7,
                left: '50%',
                width: 9,
                height: 9,
                backgroundColor: meta.color,
                borderRight: '2px solid rgba(255,255,255,0.96)',
                borderBottom: '2px solid rgba(255,255,255,0.96)',
                transform: 'translateX(-50%) rotate(45deg)',
                zIndex: -1,
              },

              '& svg': { fontSize: active ? 21 : 17 },
            }}
          >
            {meta.icon}
          </ButtonBase>
        );
      })}

      <Box
        sx={{
          position: 'absolute',
          zIndex: 4,
          top: 14,
          right: 14,
          display: 'grid',
          gap: 1,
        }}
      >
        <Box
          sx={{
            display: 'grid',
            borderRadius: '12px',
            backgroundColor: 'rgba(255,255,255,0.96)',
            boxShadow: '0 8px 20px rgba(60,55,94,0.14)',
          }}
        >
          <IconButton
            aria-label="Zoom in"
            disabled={zoom >= MAX_ZOOM}
            onClick={() =>
              setZoom((value) => Math.min(MAX_ZOOM, value + ZOOM_STEP))
            }
            sx={controlSx}
          >
            <AddRounded fontSize="small" />
          </IconButton>

          <Box
            sx={{
              mx: 0.75,
              height: '1px',
              backgroundColor: themeTokens.color.line.subtle,
            }}
          />

          <IconButton
            aria-label="Zoom out"
            disabled={zoom <= MIN_ZOOM}
            onClick={() =>
              setZoom((value) => Math.max(MIN_ZOOM, value - ZOOM_STEP))
            }
            sx={controlSx}
          >
            <RemoveRounded fontSize="small" />
          </IconButton>
        </Box>

        <IconButton
          aria-label="Reset map view"
          onClick={() => {
            setZoom(1);
            onSelect(null);
          }}
          sx={{
            ...controlSx,
            backgroundColor: 'rgba(255,255,255,0.96)',
            boxShadow: '0 8px 20px rgba(60,55,94,0.14)',
            '&:hover': { backgroundColor: '#fff' },
          }}
        >
          <MyLocationRounded fontSize="small" />
        </IconButton>
      </Box>

      <Box
        sx={{
          position: 'absolute',
          zIndex: 4,
          top: 14,
          left: 14,
          display: 'inline-flex',
          alignItems: 'center',
          gap: 0.9,
          px: 1.4,
          py: 0.6,
          borderRadius: themeTokens.radius.pill,
          color: themeTokens.color.ink[800],
          backgroundColor: 'rgba(255,255,255,0.94)',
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
            backgroundColor: 'currentColor',
          }}
        />
        Sample data
      </Box>

      {selected ? (
        <Box
          role="region"
          aria-label={`Details for ${selected.name}`}
          sx={{
            position: 'absolute',
            zIndex: 5,
            left: 14,
            bottom: 14,
            width: 'min(340px, calc(100% - 28px))',
            p: 2,
            borderRadius: '16px',
            backgroundColor: 'rgba(255,255,255,0.97)',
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
              background: themeTokens.gradient.roseAction,
            }}
          >
            Get directions
          </Button>
        </Box>
      ) : null}
    </Box>
  );
}
