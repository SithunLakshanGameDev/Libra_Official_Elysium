import {
  render,
  screen,
  within,
} from '@testing-library/react';
import { createMemoryRouter, RouterProvider } from 'react-router-dom';
import {
  describe,
  expect,
  it,
} from 'vitest';

import { AppProviders } from '../app/AppProviders';
import { appRoutes } from '../routes/AppRouter';
import { mockSignedInUser } from './setup';

// A memory router per test: the app's real browser router is created once at import
// time, so changing window.history inside a test would not affect it.
function renderAt(path: string) {
  const router = createMemoryRouter(appRoutes, { initialEntries: [path] });

  render(
    <AppProviders>
      <RouterProvider router={router} />
    </AppProviders>,
  );
}

describe('Elysium application foundation', () => {
  it('renders the approved citizen home composition', async () => {
    // Dashboard requires authentication
    await mockSignedInUser();
    renderAt('/dashboard');

    expect(
      await screen.findByRole('heading', {
        name: /you are not alone/i,
      }),
    ).toBeInTheDocument();

    expect(
      screen.getByRole('heading', {
        name: /situation overview/i,
      }),
    ).toBeInTheDocument();

    expect(
      screen.getByRole('heading', {
        name: /situation brief/i,
      }),
    ).toBeInTheDocument();

    expect(
      screen.getByRole('heading', {
        name: /emergency information/i,
      }),
    ).toBeInTheDocument();

    expect(
      screen.getByRole('heading', {
        name: /recent updates/i,
      }),
    ).toBeInTheDocument();
  });

  it('exposes the primary navigation', async () => {
    // Navigation test requires authentication to see full nav
    await mockSignedInUser();
    renderAt('/dashboard');

    // jsdom does not evaluate media queries, so the desktop sidebar counts as hidden there.
    const navigation = await screen.findByRole('navigation', {
      name: /primary navigation/i,
      hidden: true,
    });

    // Request Support also appears as a button on the page, so look inside the nav.
    expect(
      within(navigation).getByRole('link', {
        name: /request support/i,
        hidden: true,
      }),
    ).toBeInTheDocument();

    expect(
      within(navigation).getByRole('link', {
        name: /news & updates/i,
        hidden: true,
      }),
    ).toBeInTheDocument();

    // The Notifications page was replaced by News & Updates.
    expect(
      within(navigation).queryByRole('link', {
        name: /notifications/i,
        hidden: true,
      }),
    ).not.toBeInTheDocument();
  });

  it('renders the not found page for an unknown route', async () => {
    renderAt('/unknown-page');

    expect(
      await screen.findByRole('heading', {
        name: /page not found/i,
      }),
    ).toBeInTheDocument();
  });
});
