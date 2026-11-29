import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router-dom';
import { afterEach, describe, expect, it, vi } from 'vitest';
import { AppProviders } from '../../app/AppProviders';
import { apiClient, identitySession } from '../../api/apiClient';
import { apiEndpoints } from '../../api/apiEndpoints';
import { IdentityAccount } from './IdentityAccount';

/**
 * Note: Sign-in now navigates to /sign-in page instead of opening a modal dialog.
 * The sign-in page tests are covered separately. This test suite covers:
 * 1. Guest users seeing a "Sign in" button that navigates to the sign-in page
 * 2. Signed-in users seeing their profile and being able to sign out via the account dialog
 */
describe('Identity account control', () => {
  afterEach(async () => {
    await identitySession.signOut();
    vi.restoreAllMocks();
  });

  it('shows sign in button for guests that links to sign-in page', () => {
    render(
      <MemoryRouter>
        <AppProviders>
          <IdentityAccount />
        </AppProviders>
      </MemoryRouter>,
    );
    // Guest sees Sign in button (no dialog, navigation happens on click)
    expect(screen.getByRole('button', { name: 'Sign in' })).toBeInTheDocument();
  });

  it('shows profile and account dialog for signed-in users, allows sign out', async () => {
    const auth = apiEndpoints.identity;

    // Mock sign-in flow
    const post = vi.spyOn(apiClient, 'post').mockImplementation(async (path) => {
      if (path === auth.logout) return undefined;
      return {
        accessToken: 'test-access',
        refreshToken: 'test-refresh',
        accessTokenExpiresAtUtc: new Date(Date.now() + 300_000).toISOString(),
        refreshTokenExpiresAtUtc: new Date(Date.now() + 86_400_000).toISOString(),
      };
    });
    vi.spyOn(apiClient, 'get').mockImplementation(async (path) =>
      path === auth.session
        ? { userId: 'test-id', displayName: 'Demo Partner', roles: ['PartnerOfficer'] }
        : { pageNumber: 1, pageSize: 10, total: 1, items: [{ id: 'org', name: 'Demo relief team' }] });

    // Sign in programmatically to simulate authenticated state
    await identitySession.signIn('partner@example.test', 'test-input');

    const user = userEvent.setup();
    render(
      <MemoryRouter>
        <AppProviders>
          <IdentityAccount />
        </AppProviders>
      </MemoryRouter>,
    );

    // Signed-in user sees their profile identity
    await user.click(screen.getByRole('button', { name: /open account menu for demo partner/i }));
    await user.click(await screen.findByRole('menuitem', { name: /^account$/i }));

    // Account dialog opens showing organisations
    expect(await screen.findByText('Demo relief team')).toBeInTheDocument();

    // User can sign out
    await user.click(screen.getByRole('button', { name: 'Sign out' }));
    await waitFor(() => expect(screen.queryByRole('dialog')).toBeNull());
    expect(post).toHaveBeenCalledWith(auth.logout, { refreshToken: 'test-refresh' });

    // After signing out, should show Sign in button again
    expect(screen.getByRole('button', { name: 'Sign in' })).toBeInTheDocument();
  });
});
