import {
  HomeRounded,
  LocalHospitalRounded,
  ViewInArRounded,
} from '@mui/icons-material';
import { Box } from '@mui/material';

import { themeTokens } from '../../../theme/tokens';
import { MapTerrain } from '../../map/components/MapTerrain';

/**
 * Lightweight, static picture of the area. It has no controls because it is not
 * a map: the interactive map lives on its own route, which keeps this page light.
 * It shows public places and the affected area only, never citizen requests.
 */

interface PinProps {
  left: string;
  top: string;
  color: string;
  icon: React.ReactNode;
}

function MapPin({ left, top, color, icon }: PinProps) {
  return (
    <Box
      aria-hidden="true"
      sx={{
        position: 'absolute',
        zIndex: 2,
        left,
        top,
        display: 'grid',
        placeItems: 'center',
        width: 34,
        height: 34,
        borderRadius: '50%',
        color: themeTokens.color.white,
        backgroundColor: color,
        border: '3px solid rgba(255,255,255,0.95)',
        boxShadow: '0 8px 18px rgba(51, 45, 88, 0.22)',
        transform: 'translate(-50%, -62%)',
        '& svg': { fontSize: 17 },
      }}
    >
      {icon}
    </Box>
  );
}

export function MapPreview() {
  return (
    <Box
      role="img"
      aria-label="Sample preview of shelters, medical support, resource hubs and an affected area around Kandy. Open the full map for details."
      sx={{
        position: 'relative',
        isolation: 'isolate',
        minHeight: {
          xs: 300,
          md: 232,
        },
        overflow: 'hidden',
        borderRadius: '16px',
        backgroundColor: '#E5EDDB',
        border: `1px solid ${themeTokens.color.line.subtle}`,
      }}
    >
      <MapTerrain />

      <Box
        component="svg"
        aria-hidden="true"
        viewBox="0 0 100 100"
        preserveAspectRatio="none"
        sx={{
          position: 'absolute',
          inset: 0,
          zIndex: 1,
          width: '100%',
          height: '100%',
        }}
      >
        <polygon
          points="71.2,15 80.8,43.6 75.7,72 66.2,73.6 57.2,49.8 62.3,28.6"
          fill="rgba(236, 111, 152, 0.2)"
          stroke="rgba(236, 111, 152, 0.6)"
          strokeWidth="1.2"
          vectorEffect="non-scaling-stroke"
        />
      </Box>

      <MapPin left="50%" top="19%" color="#1EA064" icon={<LocalHospitalRounded />} />
      <MapPin left="17%" top="30%" color={themeTokens.color.brand.blue} icon={<HomeRounded />} />
      <MapPin left="29%" top="52%" color={themeTokens.color.brand.blue} icon={<HomeRounded />} />
      <MapPin left="52%" top="73%" color={themeTokens.color.brand.blue} icon={<HomeRounded />} />
      <MapPin left="68%" top="65%" color="#7C5CE6" icon={<ViewInArRounded />} />

      <Box
        aria-hidden="true"
        sx={{
          position: 'absolute',
          zIndex: 2,
          left: '48%',
          top: '40%',
          display: 'inline-flex',
          alignItems: 'center',
          gap: 1,
          px: 2,
          py: 0.85,
          borderRadius: themeTokens.radius.pill,
          color: themeTokens.color.white,
          backgroundColor: themeTokens.color.ink[900],
          fontSize: '0.84rem',
          fontWeight: 650,
          boxShadow: themeTokens.shadow.interactive,
          transform: 'translate(-50%, -50%)',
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

      <Box
        sx={{
          position: 'absolute',
          zIndex: 3,
          right: 14,
          bottom: 12,
          display: 'inline-flex',
          alignItems: 'center',
          gap: 0.9,
          px: 1.5,
          py: 0.7,
          borderRadius: themeTokens.radius.pill,
          color: themeTokens.color.ink[800],
          backgroundColor: 'rgba(255,255,255,0.94)',
          fontSize: '0.74rem',
          fontWeight: 600,
          boxShadow: '0 6px 16px rgba(60,55,94,0.1)',
        }}
      >
        Sample data
      </Box>
    </Box>
  );
}
