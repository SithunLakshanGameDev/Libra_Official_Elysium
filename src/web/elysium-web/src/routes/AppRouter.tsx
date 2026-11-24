import {
  Navigate,
  RouterProvider,
  createBrowserRouter,
} from 'react-router-dom';
import type { RouteObject } from 'react-router-dom';

import { LoadingState } from '../components/feedback/LoadingState';
import { AppShell } from '../components/layout/AppShell';
import { DashboardPage } from '../features/dashboard/pages/DashboardPage';
import { ForbiddenPage } from './pages/ForbiddenPage';
import { NotFoundPage } from './pages/NotFoundPage';
import { PlaceholderPage } from './pages/PlaceholderPage';
import { RouteErrorPage } from './pages/RouteErrorPage';
import { routePaths } from './routePaths';

/**
 * Pages other than Home load on demand, so the first screen downloads only
 * what it needs. Each loader returns a named page component.
 */
const page = {
  myRequests: async () => ({
    Component: (await import('../features/assistance/pages/MyRequestsPage'))
      .MyRequestsPage,
  }),
  requestSupport: async () => ({
    Component: (await import('../features/assistance/pages/RequestSupportPage'))
      .RequestSupportPage,
  }),
  requestDetails: async () => ({
    Component: (await import('../features/assistance/pages/RequestDetailsPage'))
      .RequestDetailsPage,
  }),
  map: async () => ({
    Component: (await import('../features/map/pages/MapPage')).MapPage,
  }),
  news: async () => ({
    Component: (await import('../features/news/pages/NewsPage')).NewsPage,
  }),
  resources: async () => ({
    Component: (await import('../features/resources/pages/ResourcesPage'))
      .ResourcesPage,
  }),
  community: async () => ({
    Component: (await import('../features/community/pages/CommunityPage'))
      .CommunityPage,
  }),
  help: async () => ({
    Component: (await import('../features/help/pages/HelpPage')).HelpPage,
  }),
  search: async () => ({
    Component: (await import('../features/search/pages/SearchPage'))
      .SearchPage,
  }),
};

/** Exported so tests can mount the real routes in a memory router. */
export const appRoutes: RouteObject[] = [
  {
    path: routePaths.root,
    element: <AppShell />,
    errorElement: <RouteErrorPage />,
    HydrateFallback: () => (
      <LoadingState variant="skeleton" message="Loading Elysium…" />
    ),
    children: [
      {
        index: true,
        element: <Navigate to={routePaths.dashboard} replace />,
      },
      { path: routePaths.dashboard, element: <DashboardPage /> },

      // Assistance
      { path: routePaths.assistance.root, lazy: page.myRequests },
      { path: routePaths.assistance.create, lazy: page.requestSupport },
      { path: routePaths.assistance.details, lazy: page.requestDetails },

      // Public information. The details routes open the same page with the item shown.
      { path: routePaths.map, lazy: page.map },
      // One route each, with an optional id, so opening an item never remounts the page.
      { path: `${routePaths.news}/:articleId?`, lazy: page.news },
      { path: `${routePaths.resources}/:resourceId?`, lazy: page.resources },
      { path: routePaths.community, lazy: page.community },
      { path: routePaths.help, lazy: page.help },
      { path: routePaths.search, lazy: page.search },

      {
        path: routePaths.settings,
        element: (
          <PlaceholderPage
            title="Settings"
            description="Account and accessibility preferences will follow the approved Identity Service contract."
            issue="LEAD-007"
          />
        ),
      },

      { path: routePaths.forbidden, element: <ForbiddenPage /> },
      { path: '*', element: <NotFoundPage /> },
    ],
  },
];

const router = createBrowserRouter(appRoutes);

export function AppRouter() {
  return <RouterProvider router={router} />;
}
