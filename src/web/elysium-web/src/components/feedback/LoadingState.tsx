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
      alignItems="center"
      justifyContent="center"
      sx={{ minHeight: 240 }}
    >
      <CircularProgress aria-hidden="true" />

      <Typography color="text.secondary">
        {message}
      </Typography>
    </Stack>
  );
}