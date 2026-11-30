import { Box } from '@mui/material';

/**
 * Real-world photographic hero background. Decorative (aria-hidden) and
 * optimized for fast loading: eager, no video, single image.
 */
export function HeroImage() {
  return (
    <Box
      component="img"
      src="/assets/images/hero/ems-background.webp"
      alt=""
      aria-hidden="true"
      loading="eager"
      decoding="async"
      onError={(event) => {
        const target = event.currentTarget as HTMLImageElement;
        target.src = '/assets/images/fallback.jpg';
      }}
      sx={{
        position: 'absolute',
        inset: 0,
        display: 'block',
        width: '100%',
        height: '100%',
        objectFit: 'cover',
        objectPosition: 'right center',
      }}
    />
  );
}