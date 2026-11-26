import { Box } from '@mui/material';

/**
 * Painted-style sunrise landscape for the citizen hero.
 *
 * It is generated as inline SVG so it scales crisply on every display and costs no
 * extra request. The artwork is anchored to the right/bottom and is allowed to crop
 * on narrow screens, so the headline always sits on the calmer left side.
 */

// Small deterministic PRNG so the skyline and blossoms never change between renders.
function createRandom(seed: number) {
  let state = seed;

  return () => {
    state = (state * 1664525 + 1013904223) % 4294967296;
    return state / 4294967296;
  };
}

const random = createRandom(24);

const skyline = Array.from({ length: 46 }, (_, index) => {
  const x = 452 + index * 6.9;
  const height = 5 + random() * 20 + (index > 12 && index < 30 ? 9 : 0);

  return { x, width: 3 + random() * 4, height };
});

const forest = Array.from({ length: 26 }, (_, index) => ({
  x: 372 + index * 11 + random() * 6,
  y: 218 + random() * 14,
  rx: 8 + random() * 9,
  ry: 12 + random() * 14,
}));

const branchBlossoms = Array.from({ length: 46 }, () => ({
  x: 770 + random() * 150,
  y: 38 + random() * 118,
  r: 3.5 + random() * 6,
  tone: Math.floor(random() * 4),
}));

const blossomTones = ['#F7A9C9', '#FFD1E2', '#F27FAB', '#FFF0F6'];

const shimmer = Array.from({ length: 12 }, (_, index) => ({
  x: 612 + index * 7 + random() * 6,
  y: 233 + random() * 26,
  width: 8 + random() * 20,
}));

const groundFlowers = [
  { x: 868, y: 254, scale: 0.9 },
  { x: 902, y: 242, scale: 0.7 },
  { x: 838, y: 268, scale: 0.6 },
  { x: 896, y: 272, scale: 1 },
  { x: 770, y: 150, scale: 0.8 },
  { x: 826, y: 96, scale: 0.7 },
  { x: 884, y: 64, scale: 0.95 },
];

export function HeroLandscape() {
  return (
    <Box
      component="svg"
      aria-hidden="true"
      focusable="false"
      viewBox="0 0 920 280"
      preserveAspectRatio="xMaxYMax slice"
      sx={{
        position: 'absolute',
        inset: 0,
        display: 'block',
        width: '100%',
        height: '100%',
      }}
    >
      <defs>
        <linearGradient id="hero-sky" x1="0" y1="0" x2="0" y2="1">
          <stop offset="0%" stopColor="#C9C8F3" />
          <stop offset="34%" stopColor="#E4C9EF" />
          <stop offset="62%" stopColor="#F8CADC" />
          <stop offset="82%" stopColor="#FFDDCB" />
          <stop offset="100%" stopColor="#FFEBD7" />
        </linearGradient>

        <radialGradient id="hero-sun" cx="0.5" cy="0.5" r="0.5">
          <stop offset="0%" stopColor="#FFF6D2" stopOpacity="1" />
          <stop offset="22%" stopColor="#FFE5C6" stopOpacity="0.8" />
          <stop offset="100%" stopColor="#FFD9D9" stopOpacity="0" />
        </radialGradient>

        <linearGradient id="hero-haze" x1="0" y1="0" x2="0" y2="1">
          <stop offset="0%" stopColor="#FBD7E6" stopOpacity="0" />
          <stop offset="100%" stopColor="#FBD7E6" stopOpacity="0.75" />
        </linearGradient>

        <linearGradient id="hero-lake" x1="0" y1="0" x2="0" y2="1">
          <stop offset="0%" stopColor="#F2CBE0" />
          <stop offset="45%" stopColor="#D5BCEA" />
          <stop offset="100%" stopColor="#A9A7E3" />
        </linearGradient>

        <filter id="hero-blur" x="-20%" y="-60%" width="140%" height="220%">
          <feGaussianBlur stdDeviation="5" />
        </filter>

        <g id="hero-flower">
          {[0, 72, 144, 216, 288].map((angle) => (
            <ellipse
              key={angle}
              cx="0"
              cy="-7"
              rx="4.6"
              ry="7.2"
              fill="#F9B6D0"
              stroke="rgba(236,110,160,0.35)"
              strokeWidth="0.5"
              transform={`rotate(${angle})`}
            />
          ))}
          <circle r="3" fill="#F06C9C" />
          <circle r="1.1" cy="-1" fill="#F6C65E" />
        </g>
      </defs>

      <rect width="920" height="280" fill="url(#hero-sky)" />

      <circle cx="640" cy="176" r="200" fill="url(#hero-sun)" />
      <circle cx="640" cy="180" r="13" fill="#FFF7DC" opacity="0.95" />

      <g filter="url(#hero-blur)" fill="#FFFFFF">
        <ellipse cx="230" cy="64" rx="170" ry="13" opacity="0.5" />
        <ellipse cx="470" cy="46" rx="130" ry="10" opacity="0.55" />
        <ellipse cx="760" cy="84" rx="170" ry="12" opacity="0.5" />
        <ellipse cx="560" cy="104" rx="120" ry="9" opacity="0.45" />
        <ellipse cx="300" cy="124" rx="150" ry="9" fill="#FBD2E5" opacity="0.5" />
      </g>

      <path
        d="M200 196L268 152L330 172L420 120L500 166L560 140L650 176L742 134L822 160L920 118V228H200Z"
        fill="#CDC7F0"
        opacity="0.75"
      />
      <path
        d="M330 204L420 150L482 178L560 128L640 180L702 150L782 184L862 140L920 170V232H330Z"
        fill="#B0ACE4"
        opacity="0.8"
      />
      <path
        d="M560 128L586 156L560 150L540 160ZM862 140L884 160L862 154L842 164Z"
        fill="#FFFFFF"
        opacity="0.28"
      />
      <rect x="200" y="140" width="720" height="92" fill="url(#hero-haze)" />

      <path
        d="M400 218C480 192 560 202 620 206C700 196 800 202 920 186V236H400Z"
        fill="#9A9AD8"
        opacity="0.8"
      />

      <g fill="#A5A4DA" opacity="0.9">
        {skyline.map((building) => (
          <rect
            key={building.x}
            x={building.x}
            y={224 - building.height}
            width={building.width}
            height={building.height + 6}
            rx="0.6"
          />
        ))}
      </g>

      <g fill="#6C74BC" opacity="0.85">
        {forest.map((tree) => (
          <ellipse
            key={tree.x}
            cx={tree.x}
            cy={tree.y}
            rx={tree.rx}
            ry={tree.ry}
          />
        ))}
      </g>

      <path
        d="M330 280V230C440 224 520 228 640 232C760 228 840 232 920 230V280Z"
        fill="url(#hero-lake)"
      />

      <g stroke="#FFF2CE" strokeLinecap="round" opacity="0.75">
        {shimmer.map((streak) => (
          <line
            key={streak.x}
            x1={streak.x}
            y1={streak.y}
            x2={streak.x + streak.width}
            y2={streak.y}
            strokeWidth="1.6"
          />
        ))}
      </g>

      <g transform="translate(646 246)">
        <path d="M0 6H26L22 11H4Z" fill="#FFFFFF" opacity="0.92" />
        <path d="M13 5V-8L22 5Z" fill="#FFFFFF" opacity="0.9" />
        <path d="M11 5V-4L4 5Z" fill="#F6E5F5" opacity="0.9" />
      </g>

      <path
        d="M330 280C380 246 440 240 500 252C560 244 600 256 640 280Z"
        fill="#5B66AE"
        opacity="0.85"
      />
      <path
        d="M740 280C770 254 826 248 920 254V280Z"
        fill="#6471B6"
        opacity="0.8"
      />

      <path
        d="M922 62C880 82 836 104 796 134C780 146 770 160 764 176"
        stroke="#6E4F87"
        strokeWidth="5"
        strokeLinecap="round"
        fill="none"
      />
      <path
        d="M850 100C842 126 826 142 806 154M896 78C884 96 872 106 856 114"
        stroke="#6E4F87"
        strokeWidth="2.4"
        strokeLinecap="round"
        fill="none"
      />

      <g>
        {branchBlossoms.map((blossom, index) => (
          <circle
            key={index}
            cx={blossom.x}
            cy={blossom.y}
            r={blossom.r}
            fill={blossomTones[blossom.tone]}
            opacity="0.88"
          />
        ))}
      </g>

      {groundFlowers.map((flower) => (
        <use
          key={`${flower.x}-${flower.y}`}
          href="#hero-flower"
          transform={`translate(${flower.x} ${flower.y}) scale(${flower.scale * 1.5})`}
        />
      ))}
    </Box>
  );
}
