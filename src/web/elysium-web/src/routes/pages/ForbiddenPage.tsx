import { Button } from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import { ResultState } from '../../components/feedback/ResultState';
import { routePaths } from '../routePaths';

/** Destination for any 403. Does not say which permission was missing. */
export function ForbiddenPage() {
  return (
    <ResultState
      kind="forbidden"
      headingLevel="h1"
      actions={
        <>
          <Button
            component={RouterLink}
            to={routePaths.dashboard}
            variant="contained"
          >
            Back to Home
          </Button>
          <Button component={RouterLink} to={routePaths.help} variant="outlined">
            Help & Support
          </Button>
        </>
      }
    />
  );
}
