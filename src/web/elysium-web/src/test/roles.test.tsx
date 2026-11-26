import { fireEvent, screen, waitFor, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it } from 'vitest';

import type { SessionUser } from '../auth/auth.types';
import { resolveWorkspace, workspaceForPath } from '../auth/workspaces';
import { navigationByWorkspace } from '../components/layout/navigationItems';
import { mockAccounts } from '../features/authentication/api/mockIdentityService';
import { citizenUser, renderApp, signedInAs } from './authTestUtils';

const typed = userEvent.setup();

const sidebar = () => screen.getByRole('navigation', { name: /primary navigation/i });
const linkNames = () =>
  within(sidebar())
    .getAllByRole('link')
    .map((link) => link.getAttribute('aria-label') ?? link.textContent?.replace(/\(new alerts\)/, '').trim());

async function openAs(key: keyof typeof mockAccounts, path: string) {
  const user = mockAccounts[key].user;
  const router = renderApp(path, signedInAs(user));

  await screen.findByRole('button', { name: /open account menu/i });

  return router;
}

describe('Role-aware navigation', () => {
  it('gives a citizen the citizen destinations', async () => {
    await openAs('citizen', '/dashboard');

    expect(linkNames()).toEqual([
      'Home',
      'Request Support',
      'Map',
      'My Requests',
      'News & Updates',
      'Resources',
      'Community',
      'Help & Support',
    ]);
  });

  it('gives a signed-out visitor the citizen destinations too', async () => {
    renderApp('/dashboard');

    await screen.findByRole('link', { name: 'Sign in' });

    expect(linkNames()).toContain('Request Support');
    expect(linkNames()).not.toContain('Request Queue');
  });

  it('gives a coordinator the coordinator destinations', async () => {
    await openAs('coordinator', '/coordination');

    expect(linkNames()).toEqual([
      'Overview',
      'Request Queue',
      'Assigned to Me',
      'Map',
      'Resources',
      'Intelligence',
      'News & Updates',
      'Audit',
      'Help & Support',
    ]);
    expect(linkNames()).not.toContain('Request Support');
  });

  it('gives an administrator the administrative destinations', async () => {
    await openAs('administrator', '/administration');

    expect(linkNames()).toEqual([
      'Administration',
      'Users',
      'Roles & Permissions',
      'Content Governance',
      'System Configuration',
      'Audit',
      'News Management',
      'Help & Support',
    ]);
  });

  it.each([
    ['resourceManager', '/resources/workspace', ['Overview', 'Inventory', 'Allocation Requests', 'Resource Hubs', 'Shortages', 'Map', 'Audit', 'Help & Support']],
    ['operations', '/operations', ['Overview', 'Shelters', 'Volunteers', 'Assignments', 'Map', 'Operational Updates', 'Audit', 'Help & Support']],
    ['analyst', '/intelligence', ['Overview', 'Recommendations', 'Operational Insights', 'Map', 'News & Updates', 'Notification Records', 'Audit', 'Help & Support']],
  ] as const)('gives %s their own destinations', async (key, path, expected) => {
    await openAs(key, path);

    expect(linkNames()).toEqual(expected);
  });

  it('hides an item the person has no permission for, but the page still refuses them', async () => {
    const limited: SessionUser = { ...citizenUser, roles: ['Coordinator'], permissions: [] };
    renderApp('/coordination/queue', signedInAs(limited));

    expect(await screen.findByRole('alert')).toHaveTextContent(/access denied/i);
    // Hidden from the menu...
    expect(linkNames()).not.toContain('Request Queue');
    expect(linkNames()).not.toContain('Audit');
    // ...and refused even when typed into the address bar. Hiding is not security.
    expect(screen.queryByRole('heading', { name: 'Request Queue' })).not.toBeInTheDocument();
  });

  it('keeps the highlighted item correct in a workspace', async () => {
    await openAs('coordinator', '/coordination/queue');

    expect(within(sidebar()).getByRole('link', { name: 'Request Queue' })).toHaveAttribute('aria-current', 'page');
    expect(within(sidebar()).getByRole('link', { name: 'Overview' })).not.toHaveAttribute('aria-current');
  });
});

describe('Workspace routing', () => {
  it('refuses a workspace the person has no role for', async () => {
    const router = await openAs('coordinator', '/administration');

    expect(await screen.findByRole('alert')).toHaveTextContent(/access denied/i);
    expect(router.state.location.pathname).toBe('/administration');
  });

  it('refuses a citizen in every staff workspace', async () => {
    for (const path of ['/coordination', '/resources/workspace', '/operations', '/intelligence', '/administration']) {
      document.body.innerHTML = '';
      renderApp(path, signedInAs(citizenUser));
      expect(await screen.findByRole('alert')).toHaveTextContent(/access denied/i);
    }
  });

  it('keeps /resources/workspace separate from the public resource pages', async () => {
    await openAs('resourceManager', '/resources/workspace');

    expect(await screen.findByRole('heading', { level: 1, name: /resource management workspace/i })).toBeInTheDocument();
  });

  it('resolves the workspace from path and role', () => {
    expect(workspaceForPath('/coordination/queue')).toBe('coordination');
    expect(workspaceForPath('/resources/workspace/inventory')).toBe('resources');
    expect(workspaceForPath('/resources')).toBeNull();
    expect(workspaceForPath('/map')).toBeNull();
  });

  it('uses the primary workspace when the service provides one', () => {
    expect(resolveWorkspace(mockAccounts.multiRolePrimary.user)).toBe('coordination');
  });

  it('falls back to the FIRST role, never the most powerful, with no primary workspace', () => {
    const admin: SessionUser = { ...citizenUser, roles: ['Citizen', 'Administrator'] };

    expect(resolveWorkspace(mockAccounts.multiRole.user)).toBe('citizen');
    expect(resolveWorkspace(admin)).toBe('citizen');
    expect(resolveWorkspace({ ...admin, roles: ['Administrator', 'Citizen'] })).toBe('administration');
  });

  it('ignores a primary workspace the person holds no role for', () => {
    expect(resolveWorkspace({ ...citizenUser, primaryWorkspace: 'administration' })).toBe('citizen');
  });

  it('lets someone with two roles switch workspace without signing in again', async () => {
    await openAs('multiRole', '/dashboard');

    await typed.click(screen.getByRole('button', { name: /open account menu/i }));
    fireEvent.click(await screen.findByRole('menuitem', { name: /switch to coordination/i }));

    await waitFor(() => expect(linkNames()).toContain('Request Queue'));
    expect(screen.getByRole('button', { name: /open account menu/i })).toBeInTheDocument();
  });

  it('every staff navigation entry points somewhere that exists', () => {
    const shared = new Set(['/map', '/news', '/resources', '/help', '/community', '/dashboard']);

    for (const [key, items] of Object.entries(navigationByWorkspace)) {
      if (key === 'citizen') continue;

      for (const entry of items) {
        expect(shared.has(entry.path) || workspaceForPath(entry.path) === key).toBe(true);
      }
    }
  });
});

describe('Account menu and settings', () => {
  it('shows the person, their workspace and the personal links, with no admin operations', async () => {
    await openAs('citizen', '/dashboard');

    await typed.click(screen.getByRole('button', { name: /open account menu/i }));
    const menu = await screen.findByRole('menu', { name: 'Account menu' });

    expect(within(menu).getByText('Jayasinghe Perera')).toBeInTheDocument();
    expect(within(menu).getByText(/citizen workspace/i)).toBeInTheDocument();
    for (const name of ['Profile settings', 'Notification preferences', 'Accessibility', 'Security', 'Privacy', 'Sign out']) {
      expect(within(menu).getByRole('menuitem', { name })).toBeInTheDocument();
    }
    expect(within(menu).queryByRole('menuitem', { name: /users|roles|administration/i })).not.toBeInTheDocument();
  });

  it('goes from the account menu to Settings and signs out', async () => {
    const router = await openAs('citizen', '/dashboard');

    await typed.click(screen.getByRole('button', { name: /open account menu/i }));
    fireEvent.click(await screen.findByRole('menuitem', { name: 'Profile settings' }));

    expect(await screen.findByRole('heading', { level: 1, name: 'Settings' })).toBeInTheDocument();
    expect(await screen.findByRole('heading', { level: 2, name: 'Profile' })).toBeInTheDocument();
    expect(router.state.location.pathname).toBe('/settings/profile');

    await typed.click(screen.getByRole('button', { name: /open account menu/i }));
    fireEvent.click(await screen.findByRole('menuitem', { name: 'Sign out' }));

    await waitFor(() => expect(router.state.location.pathname).toBe('/dashboard'));
    expect(await screen.findByRole('link', { name: 'Sign in' })).toBeInTheDocument();
    expect(screen.queryByRole('button', { name: /open account menu/i })).not.toBeInTheDocument();
  });

  it('opens Settings sections and redirects /settings to Profile', async () => {
    const router = renderApp('/settings', signedInAs(citizenUser));

    expect(await screen.findByRole('heading', { level: 2, name: 'Profile' })).toBeInTheDocument();
    expect(router.state.location.pathname).toBe('/settings/profile');

    for (const section of ['Notifications', 'Accessibility', 'Security', 'Privacy']) {
      fireEvent.click(within(screen.getByRole('navigation', { name: /settings sections/i })).getByRole('link', { name: section }));
      expect(await screen.findByRole('heading', { level: 2, name: section })).toBeInTheDocument();
    }
  });

  it('sends a signed-out visitor from Settings to sign in and back', async () => {
    const router = renderApp('/settings/privacy');

    await waitFor(() => expect(router.state.location.pathname).toBe('/login'));
    expect(new URLSearchParams(router.state.location.search).get('returnTo')).toBe('/settings/privacy');
  });

  it('returns to the protected page after signing in', async () => {
    const router = renderApp('/assistance');

    await screen.findByRole('heading', { level: 1, name: /welcome back/i });
    await typed.type(screen.getByLabelText('Email address'), mockAccounts.citizen.user.email!);
    await typed.type(screen.getByLabelText('Password'), mockAccounts.citizen.password);
    await typed.click(screen.getByRole('button', { name: 'Sign in' }));

    await waitFor(() => expect(router.state.location.pathname).toBe('/assistance'));
    expect(await screen.findByRole('heading', { level: 1, name: 'My Requests' })).toBeInTheDocument();
  });

  it('clears personal request data when signing out', async () => {
    const router = await openAs('citizen', '/assistance');
    await screen.findByRole('heading', { level: 1, name: 'My Requests' });

    await typed.click(screen.getByRole('button', { name: /open account menu/i }));
    fireEvent.click(await screen.findByRole('menuitem', { name: 'Sign out' }));
    await waitFor(() => expect(router.state.location.pathname).toBe('/dashboard'));

    // Home's "Your Support" no longer shows anyone's requests.
    expect(await screen.findByText(/sign in to see your support/i)).toBeInTheDocument();
  });
});
