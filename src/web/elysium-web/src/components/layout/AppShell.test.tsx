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
      within(sidebar()).getByRole('link', { name: /request support/i }),
    ).toBeInTheDocument();
    expect(
      within(sidebar()).getByRole('navigation', { name: /support navigation/i }),
    ).toBeInTheDocument();
    expect(
      within(sidebar()).getByRole('link', { name: /help & support/i }),
    ).toBeInTheDocument();
    expect(
      within(sidebar()).getByRole('link', { name: /^settings$/i }),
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

  it('describes the unread indicator in words, not only colour', () => {
    renderShell();

    expect(
      within(sidebar()).getByRole('link', { name: /news & updates.*new alerts/i }),
    ).toBeInTheDocument();
    expect(
      screen.getByRole('link', { name: /notifications: new alerts available/i }),
    ).toBeInTheDocument();
  });

  it('clears unread dots after checking news alerts', async () => {
    renderShell('/news?type=alert');

    await waitFor(() =>
      expect(
        within(sidebar()).getByRole('link', { name: /^news & updates$/i }),
      ).toBeInTheDocument(),
    );
    await waitFor(() =>
      expect(
        screen.getByRole('link', { name: /^notifications$/i }),
      ).toBeInTheDocument(),
    );
    expect(
      within(sidebar()).queryByRole('link', { name: /news & updates.*new alerts/i }),
    ).not.toBeInTheDocument();
    expect(
      screen.queryByRole('link', { name: /notifications: new alerts available/i }),
    ).not.toBeInTheDocument();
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
  it('has a real search form and a sign-in control', () => {
    renderShell();

    expect(screen.getByRole('search')).toBeInTheDocument();
    expect(
      screen.getByRole('searchbox', { name: /search resources, requests or news/i }),
    ).toBeInTheDocument();
    expect(
      screen.getByRole('button', { name: /^sign in$/i }),
    ).toBeInTheDocument();
    expect(
      screen.getByRole('link', { name: /notifications: new alerts available/i }),
    ).toBeInTheDocument();
  });

  it('exposes a skip link to main content', () => {
    renderShell();

    expect(
      screen.getByRole('link', { name: /skip to main content/i }),
    ).toHaveAttribute('href', '#main-content');
    expect(document.getElementById('main-content')).toBeTruthy();
  });
});

describe('AppShell: responsive breakpoints', () => {
  it('uses a drawer at 320px and 768px', () => {
    for (const width of [320, 768]) {
      setViewportWidth(width);
      const { unmount } = renderShell();

      expect(
        screen.queryByRole('complementary', { name: /application navigation/i }),
      ).not.toBeInTheDocument();
      expect(
        screen.getByRole('button', { name: /open navigation menu/i }),
      ).toBeInTheDocument();
      expect(document.documentElement.scrollWidth).toBeLessThanOrEqual(
        Math.max(width, document.documentElement.clientWidth || width),
      );

      unmount();
    }
  });

  it('forces compact sidebar at 1024px without an expand control', () => {
    setViewportWidth(1024);
    renderShell();

    expect(sidebar()).toBeInTheDocument();
    expect(
      within(sidebar()).queryByText('Request Support'),
    ).not.toBeInTheDocument();
    expect(
      screen.queryByRole('button', { name: /expand navigation/i }),
    ).not.toBeInTheDocument();
  });

  it('allows expand/collapse choice at 1440px', () => {
    setViewportWidth(1440);
    renderShell();

    expect(sidebar()).toBeInTheDocument();
    expect(
      screen.getByRole('button', { name: /collapse navigation/i }),
    ).toBeInTheDocument();
  });
});
