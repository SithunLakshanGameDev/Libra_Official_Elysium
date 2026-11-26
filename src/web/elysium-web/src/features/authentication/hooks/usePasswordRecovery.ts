import { useMutation } from '@tanstack/react-query';

import { ApiError } from '../../../api/apiError';
import { describeAuthError } from '../authErrors';
import { useIdentityService } from '../../../auth/IdentityServiceContext';
import type { PasswordResetRequest } from '../api/identityContracts';

/** Failures that say nothing about the address (so the neutral message is still honest). */
function isAddressSpecific(error: unknown): boolean {
  return (
    error instanceof ApiError &&
    !error.isNetworkError &&
    [404, 409, 422].includes(error.status)
  );
}

export function usePasswordRecovery() {
  const identity = useIdentityService();

  const mutation = useMutation({
    mutationFn: async (request: PasswordResetRequest) => {
      try {
        await identity.requestPasswordReset(request);
      } catch (error) {
        // "No such account", "already pending" and similar are swallowed: the
        // person always sees the same neutral message, so nothing is revealed.
        if (!isAddressSpecific(error)) {
          throw error;
        }
      }
    },
  });

  return {
    requestReset: mutation.mutateAsync,
    isPending: mutation.isPending,
    isDone: mutation.isSuccess,
    error: mutation.error ? describeAuthError(mutation.error, 'recovery') : null,
    reset: mutation.reset,
  };
}
