import {
  CircularProgress,
  Stack,
  Typography,
} from '@mui/material';

interface LoadingStateProps {
  message?: string;
}

export function LoadingState({
  message = 'Loading...',
}: LoadingStateProps) {
  return (
    <Stack
      role="status"
      aria-live="polite"
      spacing={2}
      sx={{
        minHeight: 240,
        alignItems: 'center',
        justifyContent: 'center',
      }}
    >
      <CircularProgress aria-hidden="true" />

      <Typography sx={{ color: 'text.secondary' }}>
        {message}
      </Typography>
    </Stack>
  );
}