import { Box, useTheme } from '@mui/material';

interface ElysiumMarkProps {
  size?: number;
}

export function ElysiumMark({ size = 32 }: ElysiumMarkProps) {
  const theme = useTheme();
  const isLight = theme.palette.mode === 'light';

  return (
    <Box
      sx={{
        display: 'inline-flex',
        alignItems: 'center',
        justifyContent: 'center',
        width: size,
        height: size,
        borderRadius: '50%',
        bgcolor: isLight ? '#01497c' : '#013a63',
        border: isLight ? '1px solid #ccdbfd' : '1px solid #014f86',
        overflow: 'hidden',
        flexShrink: 0,
      }}
    >
      <Box
        component="img"
        src="/assets/brand/elysium-logo.webp"
        alt="Elysium emblem"
        aria-hidden="true"
        loading="eager"
        decoding="async"
        sx={{
          display: 'block',
          width: size * 0.88,
          height: size * 0.88,
          objectFit: 'contain',
        }}
      />
    </Box>
  );
}
