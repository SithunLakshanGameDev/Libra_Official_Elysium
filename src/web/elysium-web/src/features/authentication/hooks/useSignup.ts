import { useMutation } from '@tanstack/react-query';

import { describeAuthError } from '../authErrors';
import { useIdentityService } from '../../../auth/IdentityServiceContext';
import type { CitizenSignupRequest } from '../api/identityContracts';

export function useSignup() {
  const identity = useIdentityService();

  const mutation = useMutation({
    mutationFn: (request: CitizenSignupRequest) => identity.signup(request),
  });

  return {
    signup: mutation.mutateAsync,
    result: mutation.data ?? null,
    isPending: mutation.isPending,
    error: mutation.error ? describeAuthError(mutation.error, 'signup') : null,
    reset: mutation.reset,
  };
}
