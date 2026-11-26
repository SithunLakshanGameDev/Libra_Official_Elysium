import { Box } from '@mui/material';

import { Blossom } from '../../../components/brand/BlossomArt';
import type { CoverScene } from '../types';

/**
 * Illustrated placeholder artwork, one scene per story type. Used instead of stock
 * photos so articles always have a calm, consistent header. If an article gets a real
 * image from the news service, render that instead of this component.
 */

const gradients: Record<CoverScene, [string, string]> = {
  storm: ['#3B4A78', '#8C9BC7'],
  shelter: ['#F7C8B5', '#C9C2F0'],
  medical: ['#BFE6E1', '#CBD8F6'],
  community: ['#FADDB8', '#F6BFD6'],
  water: ['#A9D1F3', '#D6E6FA'],
  announce: ['#D9D2FA', '#F9CFE1'],
  road: ['#B8BCD8', '#E3D7EE'],
};

export function NewsCover({
  scene,
  height = 160,
}: {
  scene: CoverScene;
  height?: number | string;
}) {
  const [top, bottom] = gradients[scene];
  const id = `cover-${scene}`;

  return (
    <Box
      component="svg"
      aria-hidden="true"
      focusable="false"
      viewBox="0 0 400 200"
      preserveAspectRatio="xMidYMid slice"
      sx={{ display: 'block', width: '100%', height }}
    >
      <defs>
        <linearGradient id={id} x1="0" y1="0" x2="0" y2="1">
          <stop offset="0%" stopColor={top} />
          <stop offset="100%" stopColor={bottom} />
        </linearGradient>
      </defs>

      <rect width="400" height="200" fill={`url(#${id})`} />

      {scene === 'storm' && (
        <>
          <g fill="#1F2A50" opacity="0.65">
            <ellipse cx="90" cy="50" rx="110" ry="34" />
            <ellipse cx="250" cy="36" rx="130" ry="38" />
            <ellipse cx="350" cy="70" rx="90" ry="30" />
          </g>
          <g stroke="#DCE5FF" strokeWidth="1.6" opacity="0.55" strokeLinecap="round">
            {Array.from({ length: 26 }, (_, i) => (
              <line
                key={i}
                x1={14 + i * 15}
                y1={78 + (i % 4) * 14}
                x2={4 + i * 15}
                y2={104 + (i % 4) * 14}
              />
            ))}
          </g>
          <path d="M0 170C80 158 150 176 230 164S350 160 400 168V200H0Z" fill="#2B3763" opacity="0.8" />
        </>
      )}

      {scene === 'shelter' && (
        <>
          <circle cx="300" cy="62" r="26" fill="#FFF3D6" opacity="0.9" />
          <path d="M0 160C90 148 170 162 260 154S360 150 400 156V200H0Z" fill="#B6A9E3" />
          <path d="M70 160L150 86L230 160Z" fill="#FFFFFF" />
          <path d="M150 86L230 160H150Z" fill="#E7E2F7" />
          <rect x="132" y="128" width="36" height="32" rx="3" fill="#7C6FC2" />
          <path d="M250 160L300 112L350 160Z" fill="#F8F4FF" />
        </>
      )}

      {scene === 'medical' && (
        <>
          <circle cx="90" cy="150" r="90" fill="#FFFFFF" opacity="0.28" />
          <circle cx="340" cy="40" r="60" fill="#FFFFFF" opacity="0.28" />
          <rect x="168" y="50" width="64" height="100" rx="14" fill="#FFFFFF" />
          <rect x="150" y="68" width="100" height="64" rx="14" fill="#FFFFFF" />
          <rect x="190" y="62" width="20" height="76" rx="4" fill="#2FB38A" />
          <rect x="162" y="90" width="76" height="20" rx="4" fill="#2FB38A" />
        </>
      )}

      {scene === 'community' && (
        <>
          <circle cx="320" cy="48" r="24" fill="#FFF3D6" opacity="0.9" />
          {[110, 200, 290].map((x, i) => (
            <g key={x}>
              <circle cx={x} cy={96 + (i === 1 ? -8 : 0)} r="22" fill={['#E86F9C', '#7C6FD0', '#F2B24D'][i]} />
              <path
                d={`M${x - 38} 190C${x - 38} 140 ${x + 38} 140 ${x + 38} 190Z`}
                fill={['#E86F9C', '#7C6FD0', '#F2B24D'][i]}
                opacity="0.85"
              />
            </g>
          ))}
        </>
      )}

      {scene === 'water' && (
        <>
          <path
            d="M200 30C200 30 150 96 150 128a50 50 0 0 0 100 0C250 96 200 30 200 30Z"
            fill="#FFFFFF"
            opacity="0.92"
          />
          <path d="M0 160C60 148 100 172 160 160S270 150 330 162 380 156 400 160V200H0Z" fill="#6FA8E0" opacity="0.7" />
          <path d="M0 178C70 168 120 188 190 178S300 170 400 180V200H0Z" fill="#4F8FD2" opacity="0.7" />
        </>
      )}

      {scene === 'road' && (
        <>
          <path d="M120 200L190 60H210L280 200Z" fill="#7C84A8" />
          <path d="M200 70V190" stroke="#F8E7A8" strokeWidth="5" strokeDasharray="14 12" />
          <path d="M0 176C70 168 130 184 200 176S330 168 400 178V200H0Z" fill="#6FA8E0" opacity="0.6" />
          <path d="M150 112L250 112L238 134L162 134Z" fill="#E8A13A" />
        </>
      )}

      {scene === 'announce' && (
        <foreignObject x="0" y="0" width="400" height="200">
          <Box
            sx={{
              position: 'relative',
              width: '100%',
              height: '100%',
              display: 'grid',
              placeItems: 'center',
            }}
          >
            <Blossom size={110} rotation={-10} />
            <Blossom size={54} rotation={20} sx={{ position: 'absolute', left: '16%', top: '14%' }} opacity={0.8} />
            <Blossom size={40} rotation={-30} sx={{ position: 'absolute', right: '14%', bottom: '12%' }} opacity={0.8} />
          </Box>
        </foreignObject>
      )}
    </Box>
  );
}
