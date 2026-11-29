import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import { createMemoryRouter, RouterProvider } from 'react-router-dom';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';

import { AppProviders } from '../../../app/AppProviders';
import { apiClient, identitySession } from '../../../api/apiClient';
import { apiEndpoints } from '../../../api/apiEndpoints';
import { AssignmentsPage } from './AssignmentsPage';

const assignmentId = '33333333-3333-3333-3333-333333333333';

function renderPage() {
  const router = createMemoryRouter(
    [{ path: '/', element: <AssignmentsPage /> }],
    { initialEntries: ['/'] },
  );
  return render(
    <AppProviders>
      <RouterProvider router={router} />
    </AppProviders>,
  );
}

beforeEach(() => {
  window.sessionStorage.clear();
});

afterEach(async () => {
  await identitySession.signOut().catch(() => {});
  vi.restoreAllMocks();
});

describe('AssignmentsPage', () => {
  it('requires a reason before cancelling', async () => {
    const auth = apiEndpoints.identity;
    const future = new Date(Date.now() + 86_400_000).toISOString();

    vi.spyOn(apiClient, 'post').mockImplementation(async (path) => {
      if (path === auth.login) {
        return {
          accessToken: 'token',
          refreshToken: 'refresh',
          accessTokenExpiresAtUtc: new Date(Date.now() + 300_000).toISOString(),
          refreshTokenExpiresAtUtc: new Date(Date.now() + 86_400_000).toISOString(),
        };
      }
      return undefined;
    });

    vi.spyOn(apiClient, 'get').mockImplementation(async (path) => {
      if (path === auth.session) {
        return { userId: 'u1', displayName: 'Volunteer', roles: ['Citizen'] };
      }
      if (path === apiEndpoints.notifications.me) return [];
      if (path === apiEndpoints.operations.assignmentsMe) {
        return [
          {
            assignment: {
              id: assignmentId,
              taskId: 't1',
              volunteerId: 'v1',
              status: 'Confirmed',
              assignedByUserId: 'c1',
              assignedAtUtc: future,
              respondedAtUtc: null,
              declineReason: null,
              completedAtUtc: null,
              completedByUserId: null,
              completionNotes: null,
              completionEvidenceReference: null,
              reference: 'OPP-1',
            },
            taskTitle: 'Meal distribution',
            startUtc: future,
            endUtc: future,
            category: 'Logistics',
            reference: 'OPP-1',
          },
        ];
      }
      return [];
    });

    await identitySession.signIn('vol@test', 'pwd');
    renderPage();

    await waitFor(() => {
      expect(
        screen.getByRole('heading', { name: /my assignments/i }),
      ).toBeInTheDocument();
    });

    fireEvent.click(screen.getByRole('tab', { name: /confirmed/i }));

    await waitFor(() => {
      expect(screen.getByText('Meal distribution')).toBeInTheDocument();
    });
    fireEvent.click(screen.getByRole('button', { name: /cancel assignment/i }));

    const confirm = await screen.findByRole('button', { name: /confirm cancel/i });
    expect(confirm).toBeDisabled();

    fireEvent.change(screen.getByLabelText(/reason/i), {
      target: { value: 'Family emergency' },
    });

    expect(confirm).not.toBeDisabled();
  });
});