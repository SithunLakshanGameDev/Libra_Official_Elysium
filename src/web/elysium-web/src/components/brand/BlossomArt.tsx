import { Box } from '@mui/material';
import type { SxProps, Theme } from '@mui/material/styles';

/**
 * Small decorative SVGs used to recreate the soft cherry-blossom atmosphere of the
 * approved design. Everything here is purely decorative (aria-hidden) and has no
 * runtime dependencies, so it adds no network requests.
 */

interface ArtProps {
  size?: number;
  rotation?: number;
  opacity?: number;
  sx?: SxProps<Theme>;
}

function mergeSx(
  base: Record<string, unknown>,
  sx?: SxProps<Theme>,
): SxProps<Theme> {
  return [base, ...(Array.isArray(sx) ? sx : [sx])] as SxProps<Theme>;
}

/** A five-petal cherry blossom. */
export function Blossom({
  size = 40,
  rotation = 0,
  opacity = 1,
  sx,
}: ArtProps) {
  const petal =
    'M0 0C-17-9-24-37-9-47L0-40L9-47C24-37 17-9 0 0Z';

  return (
    <Box
      component="svg"
      aria-hidden="true"
      viewBox="-50 -50 100 100"
      sx={mergeSx(
        {
          display: 'block',
          flexShrink: 0,
          width: size,
          height: size,
          opacity,
          transform: `rotate(${rotation}deg)`,
          pointerEvents: 'none',
        },
        sx,
      )}
    >
      <defs>
        <linearGradient
          id="blossom-petal"
          gradientUnits="userSpaceOnUse"
          x1="0"
          y1="0"
          x2="0"
          y2="-47"
        >
          <stop offset="0%" stopColor="#F27FAB" />
          <stop offset="55%" stopColor="#F8B3CE" />
          <stop offset="100%" stopColor="#FFE9F1" />
        </linearGradient>
      </defs>

      {[0, 72, 144, 216, 288].map((angle) => (
        <path
          key={angle}
          d={petal}
          fill="url(#blossom-petal)"
          stroke="rgba(236,110,160,0.35)"
          strokeWidth="0.8"
          transform={`rotate(${angle})`}
        />
      ))}

      <circle r="7" fill="#F6A3C3" opacity="0.9" />

      {[0, 45, 90, 135, 180, 225, 270, 315].map((angle) => (
        <g key={angle} transform={`rotate(${angle})`}>
          <line
            x1="0"
            y1="-5"
            x2="0"
            y2="-15"
            stroke="#E9709B"
            strokeWidth="0.9"
          />
          <circle cy="-16" r="1.8" fill="#F4C25B" />
        </g>
      ))}
    </Box>
  );
}

/** A single drifting petal. */
export function FallingPetal({
  size = 28,
  rotation = 0,
  opacity = 0.7,
  sx,
}: ArtProps) {
  return (
    <Box
      component="svg"
      aria-hidden="true"
      viewBox="0 0 40 24"
      sx={mergeSx(
        {
          position: 'absolute',
          display: 'block',
          width: size,
          height: size * 0.6,
          opacity,
          transform: `rotate(${rotation}deg)`,
          pointerEvents: 'none',
        },
        sx,
      )}
    >
      <defs>
        <linearGradient
          id="falling-petal"
          x1="0"
          y1="0"
          x2="1"
          y2="1"
        >
          <stop offset="0%" stopColor="#FFD3E4" />
          <stop offset="100%" stopColor="#F28FB6" />
        </linearGradient>
      </defs>

      <path
        d="M1 14C6 2 24-3 39 6C32 19 14 25 1 14Z"
        fill="url(#falling-petal)"
      />
      <path
        d="M4 13C14 9 26 8 36 7"
        stroke="rgba(255,255,255,0.6)"
        strokeWidth="0.8"
        fill="none"
      />
    </Box>
  );
}

/** Tall lily-style bloom with soft blue leaves, used at the foot of the sidebar. */
export function SidebarBloom({ sx }: { sx?: SxProps<Theme> }) {
  return (
    <Box
      component="svg"
      aria-hidden="true"
      viewBox="0 0 220 250"
      sx={mergeSx(
        {
          display: 'block',
          width: '100%',
          height: 'auto',
          pointerEvents: 'none',
        },
        sx,
      )}
    >
      <defs>
        <linearGradient
          id="bloom-leaf"
          x1="0"
          y1="0"
          x2="1"
          y2="1"
        >
          <stop offset="0%" stopColor="#C4D0F6" stopOpacity="0.55" />
          <stop offset="100%" stopColor="#A6A4E8" stopOpacity="0.22" />
        </linearGradient>

        <linearGradient
          id="bloom-petal-long"
          gradientUnits="userSpaceOnUse"
          x1="110"
          y1="150"
          x2="110"
          y2="40"
        >
          <stop offset="0%" stopColor="#EE86B0" />
          <stop offset="60%" stopColor="#F7B7D2" />
          <stop offset="100%" stopColor="#FFF0F6" />
        </linearGradient>
      </defs>

      <path
        d="M30 250C-6 190 2 120 40 78C62 120 58 190 30 250Z"
        fill="url(#bloom-leaf)"
      />
      <path
        d="M90 250C40 215 38 165 78 130C102 168 108 214 90 250Z"
        fill="url(#bloom-leaf)"
        opacity="0.8"
      />
      <path
        d="M190 250C170 205 182 160 214 132C226 176 214 220 190 250Z"
        fill="url(#bloom-leaf)"
        opacity="0.7"
      />

      <path
        d="M98 170C92 186 86 196 82 206"
        stroke="#6A5CC4"
        strokeWidth="4"
        strokeLinecap="round"
        fill="none"
      />

      <g transform="translate(110 150)">
        {[-62, -34, -8, 20, 48, 76].map((angle, index) => (
          <path
            key={angle}
            d="M0 0C-16-18-14-62 0-98C14-62 16-18 0 0Z"
            fill="url(#bloom-petal-long)"
            stroke="rgba(236,110,160,0.35)"
            strokeWidth="0.8"
            opacity={0.78 + (index % 2) * 0.16}
            transform={`rotate(${angle}) scale(${0.62 + (index % 3) * 0.1})`}
          />
        ))}

        {[-30, -12, 6, 22, 40].map((angle) => (
          <g key={angle} transform={`rotate(${angle})`}>
            <line
              x1="0"
              y1="-6"
              x2="0"
              y2="-34"
              stroke="#E9709B"
              strokeWidth="1"
            />
            <circle cy="-35" r="2.4" fill="#F4B646" />
          </g>
        ))}
      </g>
    </Box>
  );
}

/** Cluster of blossoms and leaves tucked into the bottom-right corner of the page. */
export function CornerBlossoms({ sx }: { sx?: SxProps<Theme> }) {
  return (
    <Box
      aria-hidden="true"
      sx={mergeSx(
        {
          position: 'absolute',
          width: 250,
          height: 260,
          pointerEvents: 'none',
        },
        sx,
      )}
    >
      <Box
        component="svg"
        viewBox="0 0 250 260"
        sx={{
          position: 'absolute',
          inset: 0,
          width: '100%',
          height: '100%',
        }}
      >
        <defs>
          <linearGradient
            id="corner-leaf"
            x1="0"
            y1="0"
            x2="1"
            y2="1"
          >
            <stop offset="0%" stopColor="#B9C6F4" stopOpacity="0.8" />
            <stop offset="100%" stopColor="#8F8EE2" stopOpacity="0.38" />
          </linearGradient>
        </defs>

        <path
          d="M250 260C200 236 170 190 176 136C214 150 244 196 250 260Z"
          fill="url(#corner-leaf)"
        />
        <path
          d="M210 260C170 244 140 214 134 176C170 180 204 214 210 260Z"
          fill="url(#corner-leaf)"
          opacity="0.75"
        />
        <path
          d="M250 190C226 168 218 140 224 108C244 124 252 152 250 190Z"
          fill="url(#corner-leaf)"
          opacity="0.7"
        />
        <path
          d="M236 150C200 130 176 118 150 112"
          stroke="rgba(120,96,170,0.55)"
          strokeWidth="2"
          strokeLinecap="round"
          fill="none"
        />
      </Box>

      <Blossom size={78} rotation={-12} sx={{ position: 'absolute', left: 72, top: 70 }} />
      <Blossom size={52} rotation={28} sx={{ position: 'absolute', left: 154, top: 36 }} />
      <Blossom size={44} rotation={-30} sx={{ position: 'absolute', left: 190, top: 112 }} />
      <Blossom size={34} rotation={14} sx={{ position: 'absolute', left: 120, top: 18 }} opacity={0.8} />
    </Box>
  );
}
