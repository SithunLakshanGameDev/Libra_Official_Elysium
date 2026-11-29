import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import { createMemoryRouter, RouterProvider } from 'react-router-dom';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';

import { AppProviders } from '../../../app/AppProviders';
import { apiClient, identitySession } from '../../../api/apiClient';
import { apiEndpoints } from '../../../api/apiEndpoints';
import { NotificationsPage } from './NotificationsPage';

const sampleNotifications = [
  {
    id: '11111111-1111-1111-1111-111111111111',
    type: 'volunteer',
    title: 'Assignment reminder',
    body: 'You are scheduled for Kandy Central.',
    link: '/assignments',
    createdAtUtc: '2026-11-29T10:00:00.000Z',
    isRead: false,
  },
  {
    id: '22222222-2222-2222-2222-222222222222',
    type: 'system',
    title: 'Welcome',
    body: 'Thanks for joining Elysium.',
    link: null,
    createdAtUtc: '2026-11-28T10:00:00.000Z',
    isRead: true,
  },
];

function renderPage() {
  const router = createMemoryRouter(
    [{ path: '/', element: <NotificationsPage /> }],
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

describe('NotificationsPage', () => {
  it('renders inbox items from the API', async () => {
    const auth = apiEndpoints.identity;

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
        return { userId: 'u1', displayName: 'Demo', roles: ['Citizen'] };
      }
      if (path === apiEndpoints.notifications.me) {
        return sampleNotifications;
      }
      return { pageNumber: 1, pageSize: 10, total: 0, items: [] };
    });

    await identitySession.signIn('demo@test', 'pwd');
    renderPage();

    expect(
      await screen.findByRole('heading', { name: /notifications/i }),
    ).toBeInTheDocument();
    expect(screen.getByText('Assignment reminder')).toBeInTheDocument();
    expect(screen.getByText('Welcome')).toBeInTheDocument();
    expect(screen.getByRole('link', { name: /open/i })).toHaveAttribute(
      'href',
      '/assignments',
    );
  });

  it('marks a notification read', async () => {
    const auth = apiEndpoints.identity;
    let inbox = [...sampleNotifications];

    vi.spyOn(apiClient, 'post').mockImplementation(async (path) => {
      if (path === auth.login) {
        return {
          accessToken: 'token',
          refreshToken: 'refresh',
          accessTokenExpiresAtUtc: new Date(Date.now() + 300_000).toISOString(),
          refreshTokenExpiresAtUtc: new Date(Date.now() + 86_400_000).toISOString(),
        };
      }
      if (path === apiEndpoints.notifications.read(sampleNotifications[0].id)) {
        inbox = inbox.map((item) =>
          item.id === sampleNotifications[0].id
            ? { ...item, isRead: true }
            : item,
        );
        return undefined;
      }
      return undefined;
    });

    vi.spyOn(apiClient, 'get').mockImplementation(async (path) => {
      if (path === auth.session) {
        return { userId: 'u1', displayName: 'Demo', roles: ['Citizen'] };
      }
      if (path === apiEndpoints.notifications.me) {
        return inbox;
      }
      return { pageNumber: 1, pageSize: 10, total: 0, items: [] };
    });

    await identitySession.signIn('demo@test', 'pwd');
    renderPage();

    fireEvent.click(
      await screen.findByRole('button', { name: /mark read/i }),
    );

    await waitFor(() =>
      expect(
        screen.queryByRole('button', { name: /mark read/i }),
      ).not.toBeInTheDocument(),
    );
  });
});