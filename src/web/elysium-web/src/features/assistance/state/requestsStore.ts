import { useSyncExternalStore } from 'react';

import { registerPrivateStateCleanup } from '../../../auth/privateState';
import { seedRequests } from '../data/mockRequests';
import type { AssistanceRequest } from '../types';

/**
 * Tiny in-memory store so a request submitted in the wizard immediately appears in
 * "My Requests". Replace the bodies of these functions with Gateway calls (and
 * `useRequests` with a React Query hook) once the Assistance API contract is final.
 */
let requests: AssistanceRequest[] = seedRequests;
let counter = 149;

const listeners = new Set<() => void>();

// Requests are personal. Signing out returns the store to its starting state so
// the next person never sees them.
registerPrivateStateCleanup(() => {
  requests = seedRequests;
  counter = 149;
  emit();
});

function emit() {
  listeners.forEach((listener) => listener());
}

function subscribe(listener: () => void) {
  listeners.add(listener);

  return () => {
    listeners.delete(listener);
  };
}

function getSnapshot() {
  return requests;
}

export function createRequestId() {
  const id = `REQ-2026-${String(counter).padStart(4, '0')}`;
  counter += 1;

  return id;
}

export function addRequest(request: AssistanceRequest) {
  requests = [request, ...requests];
  emit();
}

export function cancelRequest(requestId: string) {
  requests = requests.map((request) =>
    request.id === requestId
      ? {
          ...request,
          status: 'cancelled',
          nextStep:
            'You cancelled this request. You can submit a new one at any time.',
          timeline: [
            ...request.timeline,
            {
              label: 'Cancelled',
              detail: 'You cancelled this request.',
              whenLabel: 'Just now',
            },
          ],
        }
      : request,
  );

  emit();
}

export function useRequests() {
  return useSyncExternalStore(subscribe, getSnapshot);
}
