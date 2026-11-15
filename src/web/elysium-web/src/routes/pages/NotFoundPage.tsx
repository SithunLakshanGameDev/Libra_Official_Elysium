import {
  Button,
  Stack,
  Typography,
} from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import { routePaths } from '../routePaths';

export function NotFoundPage() {
  return (
    <Stack
      spacing={2}
      alignItems="flex-start"
      sx={{ py: 6 }}
    >
      <Typography component="h1" variant="h1">
        Page not found
      </Typography>

      <Typography color="text.secondary">
        The requested Elysium page does not exist or has moved.
      </Typography>

      <Button
        component={RouterLink}
        to={routePaths.dashboard}
        variant="contained"
      >
        Return to dashboard
      </Button>
    </Stack>
  );
}