import {
  Navigate,
  RouterProvider,
  createBrowserRouter,
} from 'react-router-dom';
import type { RouteObject } from 'react-router-dom';

import { LoadingState } from '../components/feedback/LoadingState';
import { AppShell } from '../components/layout/AppShell';
import { DashboardPage } from '../features/dashboard/pages/DashboardPage';
import { workspaces } from '../auth/workspaces';
import { ForbiddenPage } from './pages/ForbiddenPage';
import { NotFoundPage } from './pages/NotFoundPage';
import { RouteErrorPage } from './pages/RouteErrorPage';
import { ProtectedRoute } from './ProtectedRoute';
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
  login: async () => ({
    Component: (await import('../features/authentication/pages/LoginPage')).LoginPage,
  }),
  signup: async () => ({
    Component: (await import('../features/authentication/pages/SignupPage')).SignupPage,
  }),
  forgotPassword: async () => ({
    Component: (await import('../features/authentication/pages/ForgotPasswordPage'))
      .ForgotPasswordPage,
  }),
  resetPassword: async () => ({
    Component: (await import('../features/authentication/pages/ResetPasswordPage'))
      .ResetPasswordPage,
  }),
  settings: async () => ({
    Component: (await import('../features/settings/pages/SettingsLayout')).SettingsLayout,
  }),
  profileSettings: async () => ({
    Component: (await import('../features/settings/pages/SettingsSections')).ProfileSettings,
  }),
  notificationSettings: async () => ({
    Component: (await import('../features/settings/pages/SettingsSections'))
      .NotificationSettings,
  }),
  accessibilitySettings: async () => ({
    Component: (await import('../features/settings/pages/SettingsSections'))
      .AccessibilitySettings,
  }),
  securitySettings: async () => ({
    Component: (await import('../features/settings/pages/SettingsSections')).SecuritySettings,
  }),
  privacySettings: async () => ({
    Component: (await import('../features/settings/pages/SettingsSections')).PrivacySettings,
  }),
  workspace: async () => ({
    Component: (await import('../features/workspaces/WorkspacePage')).WorkspacePage,
  }),
  search: async () => ({
    Component: (await import('../features/search/pages/SearchPage'))
      .SearchPage,
  }),
};

const staffWorkspaces = [
  workspaces.coordination,
  workspaces.resources,
  workspaces.operations,
  workspaces.intelligence,
  workspaces.administration,
];

/** Exported so tests can mount the real routes in a memory router. */
export const appRoutes: RouteObject[] = [
  // Sign-in pages stand alone: no application navigation.
  {
    errorElement: <RouteErrorPage />,
    HydrateFallback: () => <LoadingState message="Loading Elysium..." />,
    children: [
      { path: routePaths.login, lazy: page.login },
      { path: routePaths.signup, lazy: page.signup },
      { path: routePaths.forgotPassword, lazy: page.forgotPassword },
      { path: routePaths.resetPassword, lazy: page.resetPassword },
    ],
  },

  {
    path: routePaths.root,
    element: <AppShell />,
    errorElement: <RouteErrorPage />,
    HydrateFallback: () => <LoadingState message="Loading Elysium..." />,
    children: [
      {
        index: true,
        element: <Navigate to={routePaths.dashboard} replace />,
      },

      // Public: never wrapped, never waiting for the session.
      { path: routePaths.dashboard, element: <DashboardPage /> },
      { path: routePaths.map, lazy: page.map },
      // One route each, with an optional id, so opening an item never remounts the page.
      { path: `${routePaths.news}/:articleId?`, lazy: page.news },
      { path: routePaths.community, lazy: page.community },
      { path: routePaths.help, lazy: page.help },
      { path: routePaths.search, lazy: page.search },
      { path: routePaths.forbidden, element: <ForbiddenPage /> },

      // Protected citizen routes.
      {
        element: <ProtectedRoute />,
        children: [
          { path: routePaths.assistance.root, lazy: page.myRequests },
          { path: routePaths.assistance.create, lazy: page.requestSupport },
          { path: routePaths.assistance.details, lazy: page.requestDetails },
          {
            path: routePaths.settings,
            lazy: page.settings,
            children: [
              { index: true, element: <Navigate to={routePaths.settingsProfile} replace /> },
              { path: 'profile', lazy: page.profileSettings },
              { path: 'notifications', lazy: page.notificationSettings },
              { path: 'accessibility', lazy: page.accessibilitySettings },
              { path: 'security', lazy: page.securitySettings },
              { path: 'privacy', lazy: page.privacySettings },
            ],
          },
        ],
      },

      // Staff workspaces: placeholders behind a broad role check. Every staff
      // route is lazy, so citizens never download them.
      ...staffWorkspaces.map((workspace) => ({
        element: <ProtectedRoute roles={[workspace.role]} />,
        children: [
          { path: workspace.path, lazy: page.workspace },
          { path: `${workspace.path}/*`, lazy: page.workspace },
        ],
      })),

      // Registered after the staff routes: /resources/workspace is a more specific
      // match than this optional-id route, so it wins regardless of order.
      { path: `${routePaths.resources}/:resourceId?`, lazy: page.resources },

      { path: '*', element: <NotFoundPage /> },
    ],
  },
];

const router = createBrowserRouter(appRoutes);

export function AppRouter() {
  return <RouterProvider router={router} />;
}
