/**
 * Features that keep personal data on the client register a cleanup here, so
 * signing out (or losing the session) removes it. TanStack Query is cleared
 * separately by the AuthProvider.
 */
const cleanups = new Set<() => void>();

export function registerPrivateStateCleanup(cleanup: () => void) {
  cleanups.add(cleanup);

  return () => {
    cleanups.delete(cleanup);
  };
}

export function clearRegisteredPrivateState() {
  cleanups.forEach((cleanup) => cleanup());
}
