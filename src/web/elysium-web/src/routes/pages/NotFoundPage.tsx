import { Button } from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import { ResultState } from '../../components/feedback/ResultState';
import { routePaths } from '../routePaths';

export function NotFoundPage() {
  return (
    <ResultState
      kind="not-found"
      headingLevel="h1"
      title="Page not found"
      message="The Elysium page you asked for does not exist or has moved."
      actions={
        <Button
          component={RouterLink}
          to={routePaths.dashboard}
          variant="contained"
        >
          Back to Home
        </Button>
      }
    />
  );
}
