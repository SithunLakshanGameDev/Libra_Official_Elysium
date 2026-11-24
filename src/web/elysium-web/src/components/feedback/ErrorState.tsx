import {
  Alert,
  Button,
  Stack,
  Typography,
} from '@mui/material';

interface ErrorStateProps {
  title?: string;
  message: string;
  onRetry?: () => void;
}

export function ErrorState({
  title = 'Something went wrong',
  message,
  onRetry,
}: ErrorStateProps) {
  return (
    <Alert severity="error" role="alert">
      <Stack spacing={1.5}>
        <Typography component="h2" sx={{ fontWeight: 700 }}>
          {title}
        </Typography>

        <Typography>{message}</Typography>

        {onRetry && (
          <Button
            type="button"
            variant="outlined"
            color="error"
            onClick={onRetry}
            sx={{ alignSelf: 'flex-start' }}
          >
            Try again
          </Button>
        )}
      </Stack>
    </Alert>
  );
}