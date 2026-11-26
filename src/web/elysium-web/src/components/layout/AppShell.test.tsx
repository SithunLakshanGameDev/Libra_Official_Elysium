import {
  fireEvent,
  render,
  screen,
  waitFor,
  within,
} from '@testing-library/react';
import { createMemoryRouter, RouterProvider } from 'react-router-dom';
import { describe, expect, it } from 'vitest';

import { AppProviders } from '../../app/AppProviders';
import { seedMockSession } from '../../features/authentication/api/mockIdentityService';
import { navigationModeStorageKey } from '../../hooks/useNavigationMode';
import { setViewportWidth } from '../../test/setup';
import { AppShell } from './AppShell';

function renderShell(path = '/') {
  const router = createMemoryRouter(
    [
      {
        path: '/',
        element: <AppShell />,
        children: [
          { index: true, element: <div>Home content</div> },
          { path: 'news', element: <div>News content</div> },
        ],
      },
    ],
    { initialEntries: [path] },
  );

  return render(
    <AppProviders>
      <RouterProvider router={router} />
    </AppProviders>,
  );
}

const sidebar = () =>
  screen.getByRole('complementary', { name: /application navigation/i });

describe('AppShell: desktop navigation', () => {
  it('renders the expanded navigation with labels by default', () => {
    renderShell();

    expect(sidebar()).toBeInTheDocument();
    expect(
      within(sidebar()).getByText('A safer tomorrow is a kinder world.'),
    ).toBeInTheDocument();
    expect(
      within(sidebar()).getByRole('link', { name: /request support/i }),
    ).toBeInTheDocument();
    expect(
      screen.getByRole('button', { name: /collapse navigation/i }),
    ).toBeInTheDocument();
  });

  it('collapses to icons with accessible names and expands again', () => {
    renderShell();

    fireEvent.click(screen.getByRole('button', { name: /collapse navigation/i }));

    // Labels are gone visually, but every link keeps its accessible name.
    expect(
      within(sidebar()).queryByText('Request Support'),
    ).not.toBeInTheDocument();
    expect(
      within(sidebar()).getByRole('link', { name: 'Request Support' }),
    ).toBeInTheDocument();
    expect(window.localStorage.getItem(navigationModeStorageKey)).toBe('compact');

    fireEvent.click(screen.getByRole('button', { name: /expand navigation/i }));

    expect(
      within(sidebar()).getByText('Request Support'),
    ).toBeInTheDocument();
    expect(window.localStorage.getItem(navigationModeStorageKey)).toBe('expanded');
  });

  it('restores a stored compact preference', () => {
    window.localStorage.setItem(navigationModeStorageKey, 'compact');
    renderShell();

    expect(
      screen.getByRole('button', { name: /expand navigation/i }),
    ).toBeInTheDocument();
  });

  it('ignores an invalid stored preference', () => {
    window.localStorage.setItem(navigationModeStorageKey, '{"oops":true}');
    renderShell();

    expect(
      screen.getByRole('button', { name: /collapse navigation/i }),
    ).toBeInTheDocument();
  });

  it('prefers compact on medium desktops and offers no expand control there', () => {
    setViewportWidth(1200);
    renderShell();

    expect(
      within(sidebar()).queryByText('Request Support'),
    ).not.toBeInTheDocument();
    expect(
      screen.queryByRole('button', { name: /expand navigation/i }),
    ).not.toBeInTheDocument();
  });

  it('keeps the navigation outside the main scrolling region', () => {
    renderShell();

    const main = screen.getByRole('main');

    expect(main).not.toContainElement(sidebar());
    expect(within(main).queryByRole('navigation')).not.toBeInTheDocument();
  });

  it('marks the current route', () => {
    renderShell('/news');

    expect(
      within(sidebar()).getByRole('link', { name: /news & updates/i }),
    ).toHaveAttribute('aria-current', 'page');
    expect(
      within(sidebar()).getByRole('link', { name: /^home$/i }),
    ).not.toHaveAttribute('aria-current');
  });

  it('describes the unread indicator in words, not only colour', async () => {
    seedMockSession('citizen');
    renderShell();

    expect(
      within(sidebar()).getByRole('link', { name: /news & updates.*new alerts/i }),
    ).toBeInTheDocument();
    expect(
      await screen.findByRole('link', { name: /notifications: new alerts available/i }),
    ).toBeInTheDocument();
  });
});

describe('AppShell: mobile drawer', () => {
  it('has no desktop sidebar and opens and closes the drawer', async () => {
    setViewportWidth(390);
    renderShell();

    expect(
      screen.queryByRole('complementary', { name: /application navigation/i }),
    ).not.toBeInTheDocument();

    fireEvent.click(screen.getByRole('button', { name: /open navigation menu/i }));

    expect(
      await screen.findByRole('button', { name: /close navigation menu/i }),
    ).toBeInTheDocument();

    fireEvent.click(screen.getByRole('button', { name: /close navigation menu/i }));

    await waitFor(() =>
      expect(
        screen.queryByRole('button', { name: /close navigation menu/i }),
      ).not.toBeInTheDocument(),
    );
  });

  it('closes after a route is chosen', async () => {
    setViewportWidth(390);
    renderShell();

    fireEvent.click(screen.getByRole('button', { name: /open navigation menu/i }));
    fireEvent.click(await screen.findByRole('link', { name: /news & updates/i }));

    expect(await screen.findByText('News content')).toBeInTheDocument();
    await waitFor(() =>
      expect(
        screen.queryByRole('button', { name: /close navigation menu/i }),
      ).not.toBeInTheDocument(),
    );
  });

  it('closes with Escape', async () => {
    setViewportWidth(390);
    renderShell();

    fireEvent.click(screen.getByRole('button', { name: /open navigation menu/i }));
    await screen.findByRole('button', { name: /close navigation menu/i });

    fireEvent.keyDown(screen.getByRole('presentation'), { key: 'Escape' });

    await waitFor(() =>
      expect(
        screen.queryByRole('button', { name: /close navigation menu/i }),
      ).not.toBeInTheDocument(),
    );
  });
});

describe('AppShell: header', () => {
  it('has a real search form', () => {
    renderShell();

    expect(screen.getByRole('search')).toBeInTheDocument();
    expect(
      screen.getByRole('searchbox', { name: /search resources, requests or news/i }),
    ).toBeInTheDocument();
  });

  it('offers Sign in and Create account to a signed-out visitor', async () => {
    renderShell();

    expect(await screen.findByRole('link', { name: 'Sign in' })).toBeInTheDocument();
    expect(screen.getByRole('link', { name: 'Create account' })).toHaveAttribute('href', '/signup');
    expect(
      screen.queryByRole('button', { name: /open account menu/i }),
    ).not.toBeInTheDocument();
  });

  it('shows a labelled account menu, not a permanent role, once signed in', async () => {
    seedMockSession('citizen');
    renderShell();

    const account = await screen.findByRole('button', {
      name: /open account menu for jayasinghe perera\. role: citizen/i,
    });

    expect(account).toBeInTheDocument();
    expect(screen.queryByRole('link', { name: 'Sign in' })).not.toBeInTheDocument();
  });
});
