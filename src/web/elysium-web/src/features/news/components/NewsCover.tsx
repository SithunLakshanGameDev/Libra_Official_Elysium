import { Box } from '@mui/material';

import type { CoverScene } from '../types';

/**
 * Real-world photographic cover for a news/community item. Replaces the
 * previous synthetic SVG scenes. Images are illustrative thematic
 * photographs, not documentation of a specific Elysium event.
 */

const sceneImage: Record<CoverScene, string> = {
  storm: '/assets/images/news/storm.jpg',
  shelter: '/assets/images/shelters/shelter-main.jpg',
  medical: '/assets/images/medical/medical-team.jpg',
  community: '/assets/images/community/community-support.jpg',
  water: '/assets/images/news/water.jpg',
  announce: '/assets/images/news/announce.jpg',
  road: '/assets/images/news/road.jpg',
};

const sceneAlt: Record<CoverScene, string> = {
  storm: 'Illustrative photograph: storm clouds and heavy rain',
  shelter: 'Illustrative photograph: temporary shelter tents',
  medical: 'Illustrative photograph: medical support and healthcare workers',
  community: 'Illustrative photograph: community volunteers assisting neighbours',
  water: 'Illustrative photograph: clean water distribution',
  announce: 'Illustrative photograph: community announcement and support',
  road: 'Illustrative photograph: flooded road and transport disruption',
};

export function NewsCover({
  scene,
  height = 160,
  src,
  alt,
  loading = 'lazy',
}: {
  scene: CoverScene;
  height?: number | string;
  src?: string;
  alt?: string;
  loading?: 'lazy' | 'eager';
}) {
  const resolvedSrc = src ?? sceneImage[scene];
  const resolvedAlt = alt ?? sceneAlt[scene];

  return (
    <Box
      component="img"
      src={resolvedSrc}
      alt={resolvedAlt}
      loading={loading}
      decoding="async"
      onError={(event) => {
        const target = event.currentTarget as HTMLImageElement;
        target.src = '/assets/images/fallback.jpg';
      }}
      sx={{
        display: 'block',
        width: '100%',
        height,
        objectFit: 'cover',
      }}
    />
  );
}