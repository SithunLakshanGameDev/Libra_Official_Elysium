import { useMutation } from '@tanstack/react-query';

import { useAuth } from '../../../auth/useAuth';
import { describeAuthError } from '../authErrors';
import type { LoginRequest } from '../api/identityContracts';

export function useLogin() {
  const auth = useAuth();

  const mutation = useMutation({
    mutationFn: (request: LoginRequest) => auth.login(request),
  });

  return {
    login: mutation.mutateAsync,
    isPending: mutation.isPending,
    error: mutation.error ? describeAuthError(mutation.error, 'login') : null,
    reset: mutation.reset,
  };
}
