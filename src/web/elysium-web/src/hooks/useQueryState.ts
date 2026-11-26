import { useCallback } from 'react';

import { useSearchParams } from 'react-router-dom';

/**
 * Keeps a single string option (tab, filter...) in the URL query string so that the
 * state survives refresh and can be deep-linked, e.g. /resources?type=shelter.
 * Unknown values fall back to the default so bad links never break a page.
 */
export function useQueryState<T extends string>(
  key: string,
  fallback: T,
  allowed: readonly T[],
): [T, (next: T) => void] {
  const [params, setParams] = useSearchParams();
  const raw = params.get(key);

  const value = (allowed as readonly string[]).includes(raw ?? '')
    ? (raw as T)
    : fallback;

  const setValue = useCallback(
    (next: T) => {
      setParams(
        (previous) => {
          const updated = new URLSearchParams(previous);

          if (next === fallback) {
            updated.delete(key);
          } else {
            updated.set(key, next);
          }

          return updated;
        },
        { replace: true },
      );
    },
    [fallback, key, setParams],
  );

  return [value, setValue];
}
