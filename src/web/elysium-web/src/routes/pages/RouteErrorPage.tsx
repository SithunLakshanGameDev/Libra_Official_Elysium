import { Button } from '@mui/material';
import {
  isRouteErrorResponse,
  Link as RouterLink,
  useRouteError,
} from 'react-router-dom';

import { ApiErrorState } from '../../components/feedback/ApiErrorState';
import { ResultState } from '../../components/feedback/ResultState';
import { ApiError } from '../../api/apiError';
import { routePaths } from '../routePaths';

/** Last line of defence for a route that throws while loading or rendering. */
export function RouteErrorPage() {
  const error = useRouteError();

  if (error instanceof ApiError) {
    return <ApiErrorState error={error} headingLevel="h1" />;
  }

  return (
    <ResultState
      kind={isRouteErrorResponse(error) && error.status === 404 ? 'not-found' : 'error'}
      headingLevel="h1"
      actions={
        <>
          <Button type="button" variant="outlined" onClick={() => window.location.reload()}>
            Reload page
          </Button>
          <Button component={RouterLink} to={routePaths.dashboard} variant="contained">
            Back to Home
          </Button>
        </>
      }
    />
  );
}
