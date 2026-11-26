import { Button } from '@mui/material';

import { ResultState } from './ResultState';
import { resultKindForError } from './resultPresentation';

interface ApiErrorStateProps {
  error: unknown;
  /** Offered for failures where trying again can help (not for 401, 403 or 404). */
  onRetry?: () => void;
  headingLevel?: 'h1' | 'h2';
}

/**
 * Turns any failed request into the right presentation without the page knowing
 * about status codes. Pages keep their own form state, so a 409 never loses input.
 */
export function ApiErrorState({
  error,
  onRetry,
  headingLevel,
}: ApiErrorStateProps) {
  const kind = resultKindForError(error);
  const retryable = kind === 'error' || kind === 'conflict';

  return (
    <ResultState
      kind={kind}
      headingLevel={headingLevel}
      actions={
        retryable && onRetry ? (
          <Button type="button" variant="outlined" onClick={onRetry}>
            Try again
          </Button>
        ) : undefined
      }
    />
  );
}
