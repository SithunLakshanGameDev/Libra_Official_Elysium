import { Box } from '@mui/material';

interface ElysiumMarkProps {
  size?: number;
}

export function ElysiumMark({
  size = 40,
}: ElysiumMarkProps) {
  return (
    <Box
      component="svg"
      aria-hidden="true"
      viewBox="0 0 64 64"
      sx={{
        display: 'block',
        flexShrink: 0,
        width: size,
        height: size,
        overflow: 'visible',
      }}
    >
      <defs>
        <linearGradient
          id="elysium-mark-rose"
          x1="0"
          y1="0"
          x2="1"
          y2="1"
        >
          <stop offset="0%" stopColor="#F5A8C4" />
          <stop offset="100%" stopColor="#E76F9B" />
        </linearGradient>

        <linearGradient
          id="elysium-mark-violet"
          x1="0"
          y1="0"
          x2="1"
          y2="1"
        >
          <stop offset="0%" stopColor="#A599F5" />
          <stop offset="100%" stopColor="#7469DA" />
        </linearGradient>

        <linearGradient
          id="elysium-mark-blue"
          x1="0"
          y1="0"
          x2="1"
          y2="1"
        >
          <stop offset="0%" stopColor="#94C2F4" />
          <stop offset="100%" stopColor="#648FD8" />
        </linearGradient>

        <filter
          id="elysium-mark-shadow"
          x="-30%"
          y="-30%"
          width="160%"
          height="160%"
        >
          <feDropShadow
            dx="0"
            dy="3"
            stdDeviation="3"
            floodColor="#6E5E9D"
            floodOpacity="0.16"
          />
        </filter>
      </defs>

      <g filter="url(#elysium-mark-shadow)">
        <path
          d="M31 31C18 33 9 27 7 18c12-4 23 0 29 9-1 2-3 3-5 4Z"
          fill="url(#elysium-mark-rose)"
        />

        <path
          d="M31 31C31 18 38 8 49 6c5 12 1 23-9 30-3-1-6-3-9-5Z"
          fill="url(#elysium-mark-blue)"
        />

        <path
          d="M31 31c12-3 23 1 28 11-9 9-21 10-31 3-1-5 0-10 3-14Z"
          fill="url(#elysium-mark-violet)"
          opacity="0.93"
        />

        <path
          d="M31 31c-3 11-11 19-22 20-4-10 0-20 9-27 5 0 9 2 13 7Z"
          fill="#A99BEF"
          opacity="0.72"
        />

        <circle
          cx="31"
          cy="31"
          r="4.5"
          fill="#8174E8"
          opacity="0.86"
        />
      </g>
    </Box>
  );
}