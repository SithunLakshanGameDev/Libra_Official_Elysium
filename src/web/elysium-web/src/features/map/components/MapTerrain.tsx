import { Box } from '@mui/material';

/**
 * Soft, hand-drawn style terrain used as the map background (rivers, roads, greenery).
 * Shared by the dashboard preview and the full map page. Swap for real map tiles
 * (e.g. Leaflet) once the map provider is confirmed.
 */

function createRandom(seed: number) {
  let state = seed;

  return () => {
    state = (state * 1664525 + 1013904223) % 4294967296;
    return state / 4294967296;
  };
}

const random = createRandom(7);

const greenPatches = Array.from({ length: 22 }, () => ({
  cx: random() * 1000,
  cy: random() * 400,
  rx: 40 + random() * 90,
  ry: 26 + random() * 50,
  rotate: random() * 180,
  dark: random() > 0.55,
}));

const minorRoads = Array.from({ length: 26 }, () => {
  const x1 = random() * 1000;
  const y1 = random() * 400;
  const x2 = x1 + (random() - 0.5) * 420;
  const y2 = y1 + (random() - 0.5) * 220;

  return `M${x1} ${y1}Q${(x1 + x2) / 2 + (random() - 0.5) * 120} ${
    (y1 + y2) / 2 + (random() - 0.5) * 120
  } ${x2} ${y2}`;
});

const majorRoads = [
  'M0 250C120 220 210 180 330 205S520 150 640 190S860 150 1000 110',
  'M120 0C170 90 260 150 330 205C380 250 420 320 440 400',
  'M470 0C500 80 560 130 640 190C700 235 760 300 800 400',
  'M0 120C140 110 240 130 330 205',
  'M640 190C740 170 820 200 1000 260',
];

const rivers = [
  'M60 0C110 80 90 160 180 220S260 330 240 400',
  'M560 0C540 70 600 120 590 190S640 290 700 400',
  'M0 330C120 300 220 330 330 300S520 330 640 300',
];

export function MapTerrain() {
  return (
    <Box
      component="svg"
      aria-hidden="true"
      viewBox="0 0 1000 400"
      preserveAspectRatio="none"
      sx={{
        position: 'absolute',
        inset: 0,
        width: '100%',
        height: '100%',
      }}
    >
      <rect width="1000" height="400" fill="#E7EEDD" />

      {greenPatches.map((patch, index) => (
        <ellipse
          key={index}
          cx={patch.cx}
          cy={patch.cy}
          rx={patch.rx}
          ry={patch.ry}
          fill={patch.dark ? '#BCD8B3' : '#D3E5C8'}
          opacity={patch.dark ? 0.75 : 0.85}
          transform={`rotate(${patch.rotate} ${patch.cx} ${patch.cy})`}
        />
      ))}

      {rivers.map((river) => (
        <path
          key={river}
          d={river}
          fill="none"
          stroke="#A6C9E9"
          strokeWidth="3"
          strokeLinecap="round"
          vectorEffect="non-scaling-stroke"
        />
      ))}

      {minorRoads.map((road) => (
        <path
          key={road}
          d={road}
          fill="none"
          stroke="#FFFFFF"
          strokeWidth="1.4"
          opacity="0.9"
          vectorEffect="non-scaling-stroke"
        />
      ))}

      {majorRoads.map((road) => (
        <g key={road}>
          <path
            d={road}
            fill="none"
            stroke="#FFFFFF"
            strokeWidth="5"
            strokeLinecap="round"
            vectorEffect="non-scaling-stroke"
          />
          <path
            d={road}
            fill="none"
            stroke="#F2C86C"
            strokeWidth="2.2"
            strokeLinecap="round"
            vectorEffect="non-scaling-stroke"
          />
        </g>
      ))}

      <rect width="1000" height="400" fill="#FFFFFF" opacity="0.1" />
    </Box>
  );
}
