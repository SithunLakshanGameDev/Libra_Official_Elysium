import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import { createMemoryRouter, RouterProvider } from 'react-router-dom';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';

import { AppProviders } from '../../../app/AppProviders';
import { apiClient, identitySession } from '../../../api/apiClient';
import { apiEndpoints } from '../../../api/apiEndpoints';
import { OpportunitiesPage } from './OpportunitiesPage';

const opportunityId = '22222222-2222-2222-2222-222222222222';

function renderPage() {
  const router = createMemoryRouter(
    [{ path: '/', element: <OpportunitiesPage /> }],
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

describe('OpportunitiesPage', () => {
  it('disables accept for unverified volunteers with a reason', async () => {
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
      if (path === apiEndpoints.operations.volunteerMeStatus) {
        return { hasProfile: true, verificationStatus: 'Pending' };
      }
      if (String(path).startsWith(apiEndpoints.operations.opportunities)) {
        return {
          items: [
            {
              id: opportunityId,
              title: 'Sandbagging',
              category: 'Flood',
              priority: 'High',
              capacity: 10,
              heldCount: 2,
              availableSeats: 8,
              startUtc: future,
              endUtc: future,
              publishStatus: 'Published',
              locationName: 'Colombo',
              shelterId: null,
              requiredSkillId: null,
            },
          ],
          page: 1,
          pageSize: 50,
        };
      }
      if (path === apiEndpoints.operations.opportunity(opportunityId)) {
        return {
          id: opportunityId,
          title: 'Sandbagging',
          description: 'Help fill sandbags.',
          category: 'Flood',
          priority: 'High',
          capacity: 10,
          heldCount: 2,
          startUtc: future,
          endUtc: future,
          publishStatus: 'Published',
          source: 'Coordinator',
          locationName: 'Colombo',
          latitude: null,
          longitude: null,
          reportingInstructions: null,
          requiredSkillId: null,
          requiredSkillIds: [],
          shelterId: null,
          organisationId: null,
          crisisId: null,
          coordinatorUserId: null,
          legacyStatus: null,
        };
      }
      return { items: [], page: 1, pageSize: 10 };
    });

    await identitySession.signIn('vol@test', 'pwd');
    renderPage();

    await waitFor(() => {
      expect(screen.getByText('Sandbagging')).toBeInTheDocument();
    });

    fireEvent.click(screen.getByText('Sandbagging'));

    await waitFor(() => {
      const accept = screen.getByRole('button', { name: /accept opportunity/i });
      expect(accept).toBeDisabled();
      expect(screen.getByText(/only verified volunteers/i)).toBeInTheDocument();
    });
  });
});