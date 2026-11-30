import {
  fireEvent,
  render,
  screen,
  waitFor,
  within,
} from '@testing-library/react';
import { createMemoryRouter, RouterProvider } from 'react-router-dom';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';

import { AppProviders } from '../app/AppProviders';
import { queryClient } from '../app/queryClient';
import { apiClient, identitySession } from '../api/apiClient';
import { apiEndpoints } from '../api/apiEndpoints';
import { resolveMapLocations } from '../features/map/data/mapLocations';
import { appRoutes } from '../routes/AppRouter';

function renderAt(path: string) {
  const router = createMemoryRouter(appRoutes, {
    initialEntries: [path],
  });

  render(
    <AppProviders>
      <RouterProvider router={router} />
    </AppProviders>,
  );

  return router;
}

async function signInCitizen() {
  const auth = apiEndpoints.identity;
  vi.spyOn(apiClient, 'post').mockImplementation(async (path) => {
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
  vi.spyOn(apiClient, 'get').mockImplementation(async (path) => {
    if (path === auth.session) {
      return {
        userId: 'user-1',
        displayName: 'Citizen Demo',
        roles: ['Citizen'],
      };
    }
    if (path === apiEndpoints.notifications.me) {
      return [];
    }
    if (String(path).startsWith(auth.organisations)) {
      return { pageNumber: 1, pageSize: 10, total: 0, items: [] };
    }
    if (String(path).startsWith('/operations/')) {
      return { pageNumber: 1, pageSize: 10, total: 0, items: [] };
    }
    throw new Error(`Unexpected GET ${path}`);
  });
  await identitySession.signIn('citizen@example.test', 'test-input');
}

const type = (label: RegExp, value: string) =>
  fireEvent.change(screen.getByLabelText(label), { target: { value } });

beforeEach(() => {
  window.sessionStorage.clear();
  queryClient.clear();
});

afterEach(async () => {
  await identitySession.signOut().catch(() => {});
  vi.restoreAllMocks();
  window.sessionStorage.clear();
});

describe('My Requests', () => {
  it('lists requests and filters by status tab', async () => {
    await signInCitizen();
    renderAt('/assistance');

    expect(
      await screen.findByRole('heading', { name: 'My Requests' }),
    ).toBeInTheDocument();
    expect(screen.getByText('Temporary shelter support')).toBeInTheDocument();

    fireEvent.click(screen.getByRole('tab', { name: /cancelled/i }));

    expect(screen.getByText('Water supply')).toBeInTheDocument();
    expect(screen.queryByText('Temporary shelter support')).not.toBeInTheDocument();
  });
});

describe('Request Support wizard', () => {
  it('blocks progress until a category is chosen', async () => {
    // Request Support requires authentication
    await signInCitizen();
    renderAt('/assistance/new');

    fireEvent.click(await screen.findByRole('button', { name: /next/i }));

    expect(
      screen.getByText(/choose the type of help/i),
    ).toBeInTheDocument();
  });

  it('validates the details step, then submits and shows the request in My Requests', async () => {
    await signInCitizen();
    renderAt('/assistance/new');

    fireEvent.click(await screen.findByRole('checkbox', { name: /clean water/i }));
    fireEvent.click(screen.getByRole('button', { name: /next/i }));

    // Empty details: errors are shown and we stay on the step.
    fireEvent.click(await screen.findByRole('button', { name: /next/i }));
    expect(await screen.findByText(/choose your district/i)).toBeInTheDocument();
    expect(screen.getByText(/at least 10 characters/i)).toBeInTheDocument();

    type(/tell us what is happening/i, 'The well is contaminated after the flood.');
    type(/district/i, 'Kegalle');
    type(/phone number/i, '+94 77 123 4567');
    fireEvent.click(screen.getByRole('button', { name: /next/i }));

    // Review step: consent is required.
    expect(await screen.findByText(/check your request/i)).toBeInTheDocument();
    fireEvent.click(screen.getByRole('button', { name: /submit request/i }));
    expect(screen.getByText(/please confirm/i)).toBeInTheDocument();

    fireEvent.click(screen.getByRole('checkbox'));
    fireEvent.click(screen.getByRole('button', { name: /submit request/i }));

    expect(
      await screen.findByRole('heading', { name: /request has been submitted/i }, { timeout: 4000 }),
    ).toBeInTheDocument();

    fireEvent.click(screen.getByRole('link', { name: /view my requests/i }));

    const list = await screen.findByRole('heading', { name: 'My Requests' });
    expect(list).toBeInTheDocument();
    expect(screen.getAllByText('Clean Water').length).toBeGreaterThan(0);
  }, 15000);
});

describe('Request Support category selection', () => {
  it('allows selecting multiple support categories', async () => {
    await signInCitizen();
    renderAt('/assistance/new');

    fireEvent.click(await screen.findByRole('checkbox', { name: /clean water/i }));
    fireEvent.click(screen.getByRole('checkbox', { name: /^shelter/i }));
    fireEvent.click(screen.getByRole('button', { name: /next/i }));

    expect(
      await screen.findByRole('heading', { name: /step 2 of 4: details/i }),
    ).toBeInTheDocument();
  });
});

describe('Request AI review visibility', () => {
  it('shows recommendation and pending human review for in-review requests', async () => {
    await signInCitizen();
    renderAt('/assistance/REQ-2026-0148');

    expect(
      await screen.findByRole('heading', { name: /ai recommendation/i }),
    ).toBeInTheDocument();
    expect(
      screen.getByText(/suggested priority: high/i),
    ).toBeInTheDocument();
    expect(
      screen.getByText(/pending human review/i),
    ).toBeInTheDocument();
  });

  it('keeps recommendation visible after override with human-decision details', async () => {
    await signInCitizen();
    renderAt('/assistance/REQ-2026-0141');

    expect(
      await screen.findByRole('heading', { name: /ai recommendation/i }),
    ).toBeInTheDocument();
    expect(
      screen.getByRole('heading', { name: /human decision/i }),
    ).toBeInTheDocument();
    expect(screen.getByText(/final priority: high/i)).toBeInTheDocument();
    expect(screen.getByText(/decision: modified/i)).toBeInTheDocument();
    expect(screen.getByText(/override reason:/i)).toBeInTheDocument();
  });
});

describe('Resources', () => {
  it('filters by type from the URL and from the chips', async () => {
    await signInCitizen();
    renderAt('/resources?type=shelter');

    expect(await screen.findByText('Kandy Central College')).toBeInTheDocument();
    expect(screen.queryByText('Shuttle to Shelters')).not.toBeInTheDocument();

    fireEvent.click(screen.getByRole('button', { name: /^all/i }));
    expect(await screen.findByText('Shuttle to Shelters')).toBeInTheDocument();
  });

  it('opens a details dialog', async () => {
    await signInCitizen();
    renderAt('/resources');

    fireEvent.click(
      await screen.findByRole('button', { name: /view details for kandy central college/i }),
    );

    const dialog = await screen.findByRole('dialog');
    expect(within(dialog).getByText(/beds and bedding/i)).toBeInTheDocument();
  });
});

describe('News & Updates', () => {
  it('searches stories and opens an article', async () => {
    renderAt('/news');

    fireEvent.change(await screen.findByLabelText('Search news'), {
      target: { value: 'footbridge' },
    });

    expect(screen.getByText(/neighbours rebuild a footbridge/i)).toBeInTheDocument();
    expect(screen.queryByText(/heavy rainfall warning/i)).not.toBeInTheDocument();

    fireEvent.click(screen.getByRole('button', { name: /read more: neighbours/i }));
    expect(await screen.findByRole('dialog')).toBeInTheDocument();
  });
});

describe('Map', () => {
  const userOrigin = { latitude: 6.9271, longitude: 79.8612 };

  beforeEach(() => {
    Object.defineProperty(navigator, 'geolocation', {
      configurable: true,
      writable: true,
      value: {
        watchPosition: (
          success: PositionCallback,
          _error?: PositionErrorCallback | null,
        ) => {
          success({
            coords: {
              latitude: userOrigin.latitude,
              longitude: userOrigin.longitude,
              accuracy: 10,
              altitude: null,
              altitudeAccuracy: null,
              heading: null,
              speed: null,
              toJSON: () => ({}),
            },
            timestamp: Date.now(),
            toJSON: () => ({}),
          } as GeolocationPosition);
          return 1;
        },
        clearWatch: () => undefined,
        getCurrentPosition: () => undefined,
      } satisfies Geolocation,
    });
  });

  it('filters locations and shows details for a selected pin', async () => {
    renderAt('/map');

    fireEvent.click(await screen.findByRole('button', { name: /^medical/i }));
    expect(screen.getByText('2 shown')).toBeInTheDocument();

    fireEvent.click(screen.getByRole('button', { name: /^list view$/i }));
    fireEvent.click(screen.getByRole('button', { name: /district general hospital/i }));

    expect(
      await screen.findByRole('region', { name: /details for district general hospital/i }),
    ).toBeInTheDocument();
  });

  it('resolves demo facilities around a non-Kandy device location', async () => {
    const resolved = resolveMapLocations(userOrigin);
    const hospital = resolved.locations.find(
      (location) => location.id === 'district-general-hospital',
    );

    expect(hospital).toBeDefined();
    expect(hospital!.latitude).toBeCloseTo(
      userOrigin.latitude + (7.291 - 7.2906),
      4,
    );
    expect(hospital!.longitude).toBeCloseTo(
      userOrigin.longitude + (80.635 - 80.6337),
      4,
    );
    expect(hospital!.district).toBe('Nearby');

    renderAt('/map');
    expect(
      await screen.findByLabelText(
        /map of shelters, medical support, resource hubs and volunteer points near you/i,
      ),
    ).toBeInTheDocument();
    expect(await screen.findByText('Your location')).toBeInTheDocument();
  });
});

describe('Help & Support', () => {
  it('expands an FAQ answer and switches tabs', async () => {
    await signInCitizen();
    renderAt('/help');

    fireEvent.click(await screen.findByRole('button', { name: /how do i cancel a request/i }));
    expect(await screen.findByText(/select cancel this request/i)).toBeVisible();

    fireEvent.click(screen.getByRole('tab', { name: /safety information/i }));
    expect(screen.getByText(/during flooding/i)).toBeInTheDocument();
  });
});

describe('Notifications route', () => {
  it('requires sign-in before showing the inbox', async () => {
    renderAt('/notifications');

    expect(
      await screen.findByRole('heading', { name: /sign in to elysium/i }),
    ).toBeInTheDocument();
  });

  it('renders the inbox when signed in', async () => {
    await signInCitizen();
    vi.spyOn(apiClient, 'get').mockImplementation(async (path) => {
      if (path === apiEndpoints.identity.session) {
        return {
          userId: 'user-1',
          displayName: 'Citizen Demo',
          roles: ['Citizen'],
        };
      }
      if (path === apiEndpoints.notifications.me) {
        return [];
      }
      if (String(path).startsWith(apiEndpoints.identity.organisations)) {
        return { pageNumber: 1, pageSize: 10, total: 0, items: [] };
      }
      throw new Error(`Unexpected GET ${path}`);
    });

    renderAt('/notifications');

    expect(
      await screen.findByRole('heading', { name: /^notifications$/i }),
    ).toBeInTheDocument();
  });
});

describe('Guest entry routes', () => {
  it('redirects guests from / to /home', async () => {
    const router = renderAt('/');

    await waitFor(() =>
      expect(router.state.location.pathname).toBe('/home'),
    );
    expect(
      await screen.findByRole('heading', { level: 1, name: /^elysium$/i }),
    ).toBeInTheDocument();
  });

  it('keeps guests off the signed-in dashboard', async () => {
    renderAt('/dashboard');

    expect(
      await screen.findByRole('heading', { name: /sign in to elysium/i }),
    ).toBeInTheDocument();
  });
});

describe('Route smoke tests', () => {
  // Public pages that don't require authentication
  const publicPages: Array<[string, string | RegExp]> = [
    ['/home', /^elysium$/i],
    ['/map', 'Map'],
    ['/news', 'News & Updates'],
    ['/forbidden', /access denied/i],
    ['/no-such-page', /page not found/i],
  ];

  // Pages that require authentication
  const authPages: Array<[string, string | RegExp]> = [
    ['/dashboard', /you are not alone/i],
    ['/assistance/new', 'Request Support'],
    ['/assistance', 'My Requests'],
    ['/resources', 'Resources'],
    ['/community', 'Community'],
    ['/help', 'Help & Support'],
  ];

  it.each(publicPages)('renders %s', async (path, heading) => {
    renderAt(path);

    expect(
      await screen.findByRole('heading', { level: 1, name: heading }),
    ).toBeInTheDocument();
  });

  it.each(authPages)('renders %s', async (path, heading) => {
    await signInCitizen();
    renderAt(path);

    expect(
      await screen.findByRole('heading', { level: 1, name: heading }),
    ).toBeInTheDocument();
  });
});

describe('Request Support flow', () => {
  it('uses four steps and shows the danger notice before submission', async () => {
    await signInCitizen();
    renderAt('/assistance/new');

    expect(
      await screen.findByRole('heading', { name: /step 1 of 4: your need/i }),
    ).toBeInTheDocument();
    expect(
      screen.getByRole('heading', { name: /in immediate danger/i }),
    ).toBeInTheDocument();
    expect(
      screen.getByText(/is not an emergency line/i),
    ).toBeInTheDocument();
  });
});

describe('My Requests needs attention', () => {
  it('filters to requests that need the citizen to act', async () => {
    await signInCitizen();
    renderAt('/assistance?status=attention');

    expect(
      await screen.findByText(/we tried to call you/i),
    ).toBeInTheDocument();
    expect(screen.queryByText('Water supply')).not.toBeInTheDocument();
  });
});

describe('News detail route', () => {
  it('opens an article from the URL and shows its source and area', async () => {
    renderAt('/news/rainfall-warning-kandy');

    const dialog = await screen.findByRole('dialog');

    expect(within(dialog).getByText('Official authority')).toBeInTheDocument();
    expect(within(dialog).getByText('Kandy District')).toBeInTheDocument();
  });

  it('says so, without detail, when the article does not exist', async () => {
    renderAt('/news/does-not-exist');

    expect(
      await screen.findByText(/that article is not available/i),
    ).toBeInTheDocument();
    expect(screen.queryByRole('dialog')).not.toBeInTheDocument();
  });

  it('marks corrected items as corrected', async () => {
    renderAt('/news');

    expect(await screen.findAllByText('Corrected')).not.toHaveLength(0);
    expect(screen.getAllByText('Withdrawn')).not.toHaveLength(0);
  });
});

describe('Resource detail route', () => {
  it('opens a resource from the URL with accessibility and access instructions', async () => {
    await signInCitizen();
    renderAt('/resources/kandy-central-college');

    const dialog = await screen.findByRole('dialog');

    expect(within(dialog).getByText('Accessibility')).toBeInTheDocument();
    expect(within(dialog).getByText('How to get help here')).toBeInTheDocument();
  });

  it('does not show precise inventory counts', async () => {
    await signInCitizen();
    renderAt('/resources');

    await screen.findByRole('heading', { level: 1, name: 'Resources' });

    expect(screen.queryByText(/\d+ of \d+/)).not.toBeInTheDocument();
    expect(screen.getAllByText('Unknown').length).toBeGreaterThan(0);
  });
});

describe('Community', () => {
  it('offers Guides, not open discussions', async () => {
    await signInCitizen();
    renderAt('/community');

    await screen.findByRole('heading', { level: 1, name: 'Community' });

    expect(screen.getByRole('tab', { name: 'Guides' })).toBeInTheDocument();
    expect(
      screen.queryByRole('tab', { name: /discussions/i }),
    ).not.toBeInTheDocument();
  });
});

describe('Header search', () => {
  it('searches resources, requests and news from the header', async () => {
    await signInCitizen();
    renderAt('/dashboard');

    const box = await screen.findByRole('searchbox', {
      name: /search resources, requests or news/i,
    });

    fireEvent.change(box, { target: { value: 'shelter' } });
    fireEvent.submit(screen.getByRole('search'));

    expect(
      await screen.findByRole('heading', { level: 1, name: 'Search' }, { timeout: 5000 }),
    ).toBeInTheDocument();
    expect(
      screen.getByRole('heading', { level: 2, name: 'Resources' }),
    ).toBeInTheDocument();
  });

  it('shows an empty state when nothing matches', async () => {
    await signInCitizen();
    renderAt('/search?q=zzzzzz');

    expect(await screen.findByText('Nothing found')).toBeInTheDocument();
  });
});