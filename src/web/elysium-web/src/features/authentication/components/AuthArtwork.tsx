import { Box } from '@mui/material';

/**
 * Decorative landscape for the sign-in panels. Pure SVG, a few kilobytes, no
 * network request, and hidden from assistive technology: nothing here carries
 * instructions.
 */
export function AuthArtwork() {
  return (
    <Box
      aria-hidden="true"
      focusable="false"
      component="svg"
      viewBox="0 0 400 560"
      preserveAspectRatio="xMidYMax slice"
      sx={{ position: 'absolute', inset: 0, width: '100%', height: '100%' }}
    >
      <defs>
        <linearGradient id="auth-sky" x1="0" y1="0" x2="0" y2="1">
          <stop offset="0" stopColor="#C9CFF8" />
          <stop offset="0.45" stopColor="#EBCFF0" />
          <stop offset="0.75" stopColor="#FAD9DF" />
          <stop offset="1" stopColor="#FCE6D8" />
        </linearGradient>
        <linearGradient id="auth-lake" x1="0" y1="0" x2="0" y2="1">
          <stop offset="0" stopColor="#E7B9D2" />
          <stop offset="1" stopColor="#B8A6E4" />
        </linearGradient>
        <radialGradient id="auth-sun" cx="0.5" cy="0.5" r="0.5">
          <stop offset="0" stopColor="#FFF4E6" stopOpacity="0.95" />
          <stop offset="1" stopColor="#FFF4E6" stopOpacity="0" />
        </radialGradient>
      </defs>

      <rect width="400" height="560" fill="url(#auth-sky)" />
      <circle cx="270" cy="330" r="120" fill="url(#auth-sun)" />

      <path d="M0 400 L70 330 L120 372 L190 296 L260 380 L330 340 L400 395 L400 560 L0 560Z" fill="#B5A3E3" opacity="0.75" />
      <path d="M0 430 L90 372 L160 418 L240 358 L320 416 L400 380 L400 560 L0 560Z" fill="#9C8BD6" opacity="0.8" />
      <rect y="448" width="400" height="112" fill="url(#auth-lake)" />
      <path d="M0 470 H400 M0 492 H400 M0 516 H400" stroke="#FFFFFF" strokeOpacity="0.28" strokeWidth="1.2" />

      {/* Blossoms along the lower left, drawn as simple clusters of petals. */}
      {[
        [34, 470, 1.1],
        [70, 506, 0.9],
        [22, 532, 1.2],
        [112, 528, 0.8],
        [58, 440, 0.7],
      ].map(([x, y, scale]) => (
        <g key={`${x}-${y}`} transform={`translate(${x} ${y}) scale(${scale})`}>
          {[0, 72, 144, 216, 288].map((angle) => (
            <ellipse key={angle} cx="0" cy="-8" rx="5" ry="9" fill="#F8B6CC" transform={`rotate(${angle})`} />
          ))}
          <circle r="3" fill="#FFE9A8" />
        </g>
      ))}
    </Box>
  );
}
