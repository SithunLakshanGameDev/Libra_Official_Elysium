import { render, screen, waitFor, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { createMemoryRouter, RouterProvider } from 'react-router-dom';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';

import { AppProviders } from '../../../app/AppProviders';
import { queryClient } from '../../../app/queryClient';
import { apiClient, identitySession } from '../../../api/apiClient';
import { apiEndpoints } from '../../../api/apiEndpoints';
import { ApiError } from '../../../api/apiError';
import { appRoutes } from '../../../routes/AppRouter';
import { settingsEndpoints } from '../api/settingsEndpoints';
import type { DisplayPreferences, UserProfile, UserSession } from '../api/settingsTypes';

const profile: UserProfile = {
  userId: 'user-1',
  fullName: 'Demo Coordinator',
  loginEmail: 'coordinator@example.test',
  contactEmail: null,
  phoneNumber: null,
  preferredLanguage: 'en',
  updatedAtUtc: null,
};

const preferences: DisplayPreferences = {
  theme: 'system',
  timeZone: 'Asia/Colombo',
  dateFormat: 'yyyy-MM-dd',
  updatedAtUtc: null,
};

const sessions: UserSession[] = [
  {
    sessionId: 'current',
    startedAtUtc: '2026-11-29T03:00:00Z',
    lastRefreshedAtUtc: '2026-11-29T04:00:00Z',
    expiresAtUtc: '2026-12-06T04:00:00Z',
    isCurrent: true,
  },
  {
    sessionId: 'other',
    startedAtUtc: '2026-11-28T03:00:00Z',
    lastRefreshedAtUtc: '2026-11-28T03:00:00Z',
    expiresAtUtc: '2026-12-05T03:00:00Z',
    isCurrent: false,
  },
];

function badRequest(errors: Record<string, string[]>) {
  return new ApiError({ status: 400, problem: { title: 'One or more validation errors occurred.', status: 400, errors } });
}

function renderSettings(tab?: string) {
  const router = createMemoryRouter(appRoutes, { initialEntries: [tab ? `/settings?tab=${tab}` : '/settings'] });
  render(
    <AppProviders>
      <RouterProvider router={router} />
    </AppProviders>,
  );
}

async function signIn() {
  const auth = apiEndpoints.identity;
  const post = vi.spyOn(apiClient, 'post').mockImplementation(async (path) => {
    if (path === auth.login) {
      return {
        accessToken: 'test-access',
        refreshToken: 'test-refresh',
        accessTokenExpiresAtUtc: new Date(Date.now() + 300_000).toISOString(),
        refreshTokenExpiresAtUtc: new Date(Date.now() + 86_400_000).toISOString(),
      };
    }
    if (String(path).startsWith('/notifications/')) {
      return undefined;
    }
    return undefined;
  });
  const get = vi.spyOn(apiClient, 'get').mockImplementation(async (path) => {
    if (path === auth.session) return { userId: 'user-1', displayName: 'Demo Coordinator', roles: ['EmergencyCoordinator'] };
    if (path === apiEndpoints.notifications.me) return [];
    if (path === settingsEndpoints.profile) return profile;
    if (path === settingsEndpoints.preferences) return preferences;
    if (path === settingsEndpoints.sessions) return sessions;
    if (String(path).startsWith(auth.organisations)) {
      return { pageNumber: 1, pageSize: 10, total: 0, items: [] };
    }
    if (String(path).startsWith('/operations/')) {
      return { pageNumber: 1, pageSize: 10, total: 0, items: [] };
    }
    throw new Error(`Unexpected GET ${path}`);
  });
  const put = vi.spyOn(apiClient, 'put');

  await identitySession.signIn('coordinator@example.test', 'test-input');
  return { post, get, put };
}

describe('Settings page', () => {
  beforeEach(() => {
    queryClient.clear();
  });

  afterEach(async () => {
    await identitySession.signOut().catch(() => {});
    vi.restoreAllMocks();
    queryClient.clear();
  });

  it('redirects signed-out visitors to sign-in page', async () => {
    await identitySession.signOut().catch(() => {});
    window.sessionStorage.clear();
    queryClient.clear();
    renderSettings();

    expect(
      await screen.findByRole(
        'heading',
        { name: /sign in to elysium/i },
        { timeout: 5000 },
      ),
    ).toBeInTheDocument();
  });

  it('lets signed-in users change the theme', async () => {
    const user = userEvent.setup();
    await signIn();
    renderSettings('display');

    // Switch to Light to prove the control writes preference.
    await user.click(await screen.findByRole('radio', { name: 'Light' }));

    expect(document.documentElement.dataset.theme).toBe('light');
    expect(window.localStorage.getItem('elysium-theme-preference')).toBe('light');
  });

  it('loads the profile, blocks invalid input client-side and saves valid changes', async () => {
    const { put } = await signIn();
    put.mockResolvedValue({ ...profile, fullName: 'Coordinator Silva', preferredLanguage: 'si' });
    const user = userEvent.setup();
    renderSettings();

    const fullName = await screen.findByLabelText(/full name/i);
    expect(fullName).toHaveValue('Demo Coordinator');
    expect(screen.getByLabelText(/sign-in email/i)).toBeDisabled();

    await user.type(screen.getByLabelText(/contact email/i), 'not-an-email');
    await user.click(screen.getByRole('button', { name: 'Save profile' }));
    expect(await screen.findByText('Enter a valid contact email address.')).toBeInTheDocument();
    expect(put).not.toHaveBeenCalled();

    await user.clear(screen.getByLabelText(/contact email/i));
    await user.clear(fullName);
    await user.type(fullName, 'Coordinator Silva');
    await user.selectOptions(screen.getByLabelText(/preferred language/i), 'si');
    await user.click(screen.getByRole('button', { name: 'Save profile' }));

    await waitFor(() => expect(put).toHaveBeenCalledWith(settingsEndpoints.profile, {
      fullName: 'Coordinator Silva',
      contactEmail: null,
      phoneNumber: null,
      preferredLanguage: 'si',
    }));
    expect(await screen.findByText('Profile saved.')).toBeInTheDocument();
  });

  it('shows server field errors from a 400 problem on the matching field', async () => {
    const { put } = await signIn();
    put.mockRejectedValue(badRequest({ phoneNumber: ['Enter a valid phone number, for example +94 77 123 4567.'] }));
    const user = userEvent.setup();
    renderSettings();

    await user.type(await screen.findByLabelText(/phone number/i), '+94 77 123 4567');
    await user.click(screen.getByRole('button', { name: 'Save profile' }));

    expect(await screen.findByText(/enter a valid phone number/i)).toBeInTheDocument();
  });

  it('shows the 422 message when the current password is wrong', async () => {
    const { post } = await signIn();
    post.mockImplementation(async (path) => {
      if (path === settingsEndpoints.passwordChanges) {
        throw new ApiError({
          status: 422,
          problem: { title: 'The request could not be completed.', status: 422, detail: 'The current password is incorrect.' },
        });
      }
      return undefined;
    });
    const user = userEvent.setup();
    renderSettings('security');

    await user.type(await screen.findByLabelText(/^current password/i), 'Wrong-Password-1');
    await user.type(screen.getByLabelText(/^new password/i), 'Brand-New-Pass-2');
    await user.type(screen.getByLabelText(/confirm new password/i), 'Brand-New-Pass-2');
    await user.click(screen.getByRole('button', { name: 'Change password' }));

    expect(await screen.findByText('The current password is incorrect.')).toBeInTheDocument();
    expect(identitySession.getSnapshot()).not.toBeNull();
  });

  it('signs the user out locally after a successful password change', async () => {
    const { post } = await signIn();
    const user = userEvent.setup();
    renderSettings('security');

    await user.type(await screen.findByLabelText(/^current password/i), 'Old-Password-1');
    await user.type(screen.getByLabelText(/^new password/i), 'Brand-New-Pass-2');
    await user.type(screen.getByLabelText(/confirm new password/i), 'Brand-New-Pass-2');
    await user.click(screen.getByRole('button', { name: 'Change password' }));

    await waitFor(() => expect(post).toHaveBeenCalledWith(settingsEndpoints.passwordChanges, {
      currentPassword: 'Old-Password-1',
      newPassword: 'Brand-New-Pass-2',
    }));
    await waitFor(() => expect(identitySession.getSnapshot()).toBeNull());
    expect(await screen.findByText(/password changed/i)).toBeInTheDocument();
  });

  it('lists sessions in the saved date format and signs out everywhere after confirmation', async () => {
    const { post } = await signIn();
    const user = userEvent.setup();
    renderSettings('sessions');

    const list = await screen.findByRole('list', { name: 'Active sessions' });
    expect(within(list).getAllByRole('listitem')).toHaveLength(2);
    expect(within(list).getByText('This device')).toBeInTheDocument();
    expect(await within(list).findByText(/Signed in 2026-11-29, 08:30/)).toBeInTheDocument();

    await user.click(screen.getByRole('button', { name: 'Sign out everywhere' }));
    const dialog = within(await screen.findByRole('dialog'));
    await user.click(dialog.getByRole('button', { name: 'Sign out everywhere' }));

    await waitFor(() => expect(post).toHaveBeenCalledWith(settingsEndpoints.sessionRevocations, {}));
    await waitFor(() => expect(identitySession.getSnapshot()).toBeNull());
  });

  it('saves display preferences to the account when signed in', async () => {
    const { put } = await signIn();
    put.mockResolvedValue({ ...preferences, theme: 'dark', dateFormat: 'dd/MM/yyyy' });
    const user = userEvent.setup();
    renderSettings('display');

    const format = await screen.findByLabelText(/date format/i);
    await waitFor(() => expect(format).toHaveValue('yyyy-MM-dd'));
    await user.click(screen.getByRole('radio', { name: 'Dark' }));
    await user.selectOptions(format, 'dd/MM/yyyy');
    await user.click(screen.getByRole('button', { name: /save to my account/i }));

    await waitFor(() => expect(put).toHaveBeenCalledWith(settingsEndpoints.preferences, {
      theme: 'dark',
      timeZone: 'Asia/Colombo',
      dateFormat: 'dd/MM/yyyy',
    }));
  });
});
