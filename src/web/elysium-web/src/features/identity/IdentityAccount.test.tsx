import { render, screen, within, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router-dom';
import { afterEach, describe, expect, it, vi } from 'vitest';
import { AppProviders } from '../../app/AppProviders';
import { apiClient, identitySession } from '../../api/apiClient';
import { apiEndpoints } from '../../api/apiEndpoints';
import { ApiError } from '../../api/apiError';
import { IdentityAccount } from './IdentityAccount';

describe('Identity account control', () => {
  afterEach(async () => {
    await identitySession.signOut();
    vi.restoreAllMocks();
  });

  it('submits the form, shows the backend profile and organisations, then signs out', async () => {
    const auth = apiEndpoints.identity;
    const post = vi.spyOn(apiClient, 'post').mockImplementation(async (path) => {
      if (path === auth.logout) return undefined;
      return {
        accessToken: 'test-access',
        refreshToken: 'test-refresh',
        accessTokenExpiresAtUtc: new Date(Date.now() + 300_000).toISOString(),
        refreshTokenExpiresAtUtc: new Date(Date.now() + 86_400_000).toISOString(),
      };
    });
    const get = vi.spyOn(apiClient, 'get').mockImplementation(async (path) =>
      path === auth.session
        ? { userId: 'test-id', displayName: 'Demo Partner', roles: ['PartnerOfficer'] }
        : { pageNumber: 1, pageSize: 10, total: 1, items: [{ id: 'org', name: 'Demo relief team' }] });
    const user = userEvent.setup();
    render(
      <MemoryRouter>
        <AppProviders>
          <IdentityAccount />
        </AppProviders>
      </MemoryRouter>,
    );
    await user.click(screen.getByRole('button', { name: 'Sign in' }));
    const dialog = within(screen.getByRole('dialog'));
    await user.type(dialog.getByLabelText(/email/i), 'partner@example.test');
    await user.type(dialog.getByLabelText(/password/i), 'test-input');
    await user.click(dialog.getByRole('button', { name: 'Sign in' }));
    await waitFor(() => expect(screen.queryByRole('dialog')).toBeNull());
    expect(post).toHaveBeenCalledWith(auth.login, { email: 'partner@example.test', password: 'test-input' });
    expect(get).toHaveBeenCalledWith(auth.session, { headers: { Authorization: 'Bearer test-access' } });
    await user.click(screen.getByRole('button', { name: /open account menu for demo partner/i }));
    await user.click(await screen.findByRole('menuitem', { name: /^account$/i }));
    expect(await screen.findByText('Demo relief team')).toBeInTheDocument();
    await user.click(screen.getByRole('button', { name: 'Sign out' }));
    await waitFor(() => expect(screen.queryByRole('dialog')).toBeNull());
    expect(post).toHaveBeenCalledWith(auth.logout, { refreshToken: 'test-refresh' });
    expect(screen.getByRole('button', { name: 'Sign in' })).toBeInTheDocument();
  });

  it('explains a network failure separately from invalid credentials', async () => {
    vi.spyOn(apiClient, 'post').mockRejectedValue(
      new ApiError({
        status: 0,
        isNetworkError: true,
        problem: { title: 'Unable to reach the service', status: 0, detail: 'Network Error' },
      }),
    );
    const user = userEvent.setup();
    render(
      <MemoryRouter>
        <AppProviders>
          <IdentityAccount />
        </AppProviders>
      </MemoryRouter>,
    );
    await user.click(screen.getByRole('button', { name: 'Sign in' }));
    const dialog = within(screen.getByRole('dialog'));
    await user.type(dialog.getByLabelText(/email/i), 'citizen@example.test');
    await user.type(dialog.getByLabelText(/password/i), 'test-input');
    await user.click(dialog.getByRole('button', { name: 'Sign in' }));
    expect(
      await screen.findByText(/cannot reach the identity service/i),
    ).toBeInTheDocument();
  });
});
