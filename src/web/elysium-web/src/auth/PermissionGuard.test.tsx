import { screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';

import { citizenUser, renderRoutes, signedInAs } from '../test/authTestUtils';
import type { SessionUser } from './auth.types';
import { PermissionGuard } from './PermissionGuard';
import { useAuth } from './useAuth';
import type { AppPermission } from './auth.types';

const reviewer: SessionUser = {
  ...citizenUser,
  roles: ['Coordinator'],
  permissions: ['assistance.requests.review', 'assistance.requests.read.queue'],
};

/** Marks the moment the session has been restored, so tests judge the settled result. */
function SessionReady() {
  const { isAuthenticated } = useAuth();

  return isAuthenticated ? <p>session ready</p> : null;
}

type GuardProps = Omit<React.ComponentProps<typeof PermissionGuard>, 'children'>;

async function show(props: GuardProps, user: SessionUser = reviewer) {
  renderRoutes(
    [
      {
        path: '/',
        element: (
          <>
            <SessionReady />
            <PermissionGuard {...props}>
              <button type="button">Review request</button>
            </PermissionGuard>
          </>
        ),
      },
    ],
    '/',
    signedInAs(user),
  );

  await screen.findByText('session ready');
}

describe('PermissionGuard', () => {
  it('allows a single permission that is held', async () => {
    await show({ require: 'assistance.requests.review' });

    expect(screen.getByRole('button', { name: 'Review request' })).toBeInTheDocument();
  });

  it('rejects a permission that is missing, with an accessible Access Denied message', async () => {
    await show({ require: 'audit.read' });

    expect(screen.queryByRole('button', { name: 'Review request' })).not.toBeInTheDocument();
    expect(await screen.findByRole('alert')).toHaveTextContent(/access denied/i);
    expect(screen.getByRole('link', { name: /back to home/i })).toBeInTheDocument();
  });

  it('supports "any of" logic', async () => {
    await show({ requireAny: ['audit.read', 'assistance.requests.review'] });

    expect(screen.getByRole('button', { name: 'Review request' })).toBeInTheDocument();
  });

  it('rejects "any of" when none are held', async () => {
    await show({ requireAny: ['audit.read', 'admin.users.manage'] });

    expect(screen.queryByRole('button', { name: 'Review request' })).not.toBeInTheDocument();
  });

  it('supports "every" logic, and fails if one is missing', async () => {
    const all: AppPermission[] = ['assistance.requests.review', 'assistance.requests.read.queue'];

    await show({ requireAll: all });
    expect(screen.getByRole('button', { name: 'Review request' })).toBeInTheDocument();
  });

  it('fails "every" logic when any one permission is missing', async () => {
    await show({ requireAll: ['assistance.requests.review', 'audit.read'] });

    expect(screen.queryByRole('button', { name: 'Review request' })).not.toBeInTheDocument();
  });

  it('uses a custom fallback when given one', async () => {
    await show({ require: 'audit.read', fallback: <p>Ask an administrator for access.</p> });

    expect(await screen.findByText('Ask an administrator for access.')).toBeInTheDocument();
    expect(screen.queryByRole('alert')).not.toBeInTheDocument();
  });

  it('can hide small pieces of UI quietly', async () => {
    await show({ require: 'audit.read', hideWhenDenied: true });

    expect(screen.queryByRole('button', { name: 'Review request' })).not.toBeInTheDocument();
    expect(screen.queryByRole('alert')).not.toBeInTheDocument();
  });
});
