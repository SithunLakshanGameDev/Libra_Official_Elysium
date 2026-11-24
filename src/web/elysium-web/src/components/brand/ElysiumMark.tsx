import { Box } from '@mui/material';

interface ElysiumMarkProps {
  size?: number;
}

export function ElysiumMark({ size = 32 }: ElysiumMarkProps) {
  return (
    <Box
      component="img"
      src="/assets/brand/elysium-emblem.png"
      alt="Elysium emblem"
      aria-hidden="true"
      loading="eager"
      decoding="async"
      sx={{
        display: 'block',
        width: size,
        height: size,
        objectFit: 'contain',
      }}
    />
  );
}