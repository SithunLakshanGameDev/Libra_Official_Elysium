import type { ComponentType } from 'react';

import {
  Navigate,
  RouterProvider,
  createBrowserRouter,
} from 'react-router-dom';
import type { RouteObject } from 'react-router-dom';

import { LoadingState } from '../components/feedback/LoadingState';
import { AppShell } from '../components/layout/AppShell';
import { DashboardPage } from '../features/dashboard/pages/DashboardPage';
import { useAccount } from '../hooks/useAccount';
import {
  logisticsRoles,
  shelterManageRoles,
  staffRoles,
  volunteerManageRoles,
  type AppRole,
} from '../types/roles';
import { ForbiddenPage } from './pages/ForbiddenPage';
import { NotFoundPage } from './pages/NotFoundPage';
import { RouteErrorPage } from './pages/RouteErrorPage';
import { RequireAuth } from './RequireAuth';
import { RequireRole } from './RequireRole';
import { routePaths } from './routePaths';

function withRole(
  Page: ComponentType,
  roles: readonly AppRole[],
  anyAuthenticated = false,
) {
  return function GatedPage() {
    return (
      <RequireRole roles={roles} anyAuthenticated={anyAuthenticated}>
        <Page />
      </RequireRole>
    );
  };
}

function withAuth(Page: ComponentType) {
  return function AuthenticatedPage() {
    return (
      <RequireAuth>
        <Page />
      </RequireAuth>
    );
  };
}

/**
 * Index redirect: guests go to public home, signed-in users go to /dashboard.
 */
function IndexRedirect() {
  const { isSignedIn } = useAccount();
  return <Navigate to={isSignedIn ? routePaths.dashboard : routePaths.home} replace />;
}

/**
 * Pages other than Home load on demand, so the first screen downloads only
 * what it needs. Each loader returns a named page component.
 */
const page = {
  // Auth pages (outside AppShell)
  signIn: async () => ({
    Component: (await import('../features/identity/pages/SignInPage')).SignInPage,
  }),
  signUp: async () => ({
    Component: (await import('../features/identity/pages/SignUpPage')).SignUpPage,
  }),
  acceptInvitation: async () => ({
    Component: (await import('../features/identity/pages/AcceptInvitationPage')).AcceptInvitationPage,
  }),

  // Public emergency pages
  emergency: async () => ({
    Component: (await import('../features/emergency/pages/EmergencyRequestPage')).EmergencyRequestPage,
  }),
  track: async () => ({
    Component: (await import('../features/emergency/pages/TrackRequestPage')).TrackRequestPage,
  }),

  // Assistance (requires auth)
  myRequests: async () => ({
    Component: withRole(
      (await import('../features/assistance/pages/MyRequestsPage')).MyRequestsPage,
      [],
      true,
    ),
  }),
  requestSupport: async () => ({
    Component: withAuth(
      (await import('../features/assistance/pages/RequestSupportPage'))
        .RequestSupportPage,
    ),
  }),
  requestDetails: async () => ({
    Component: withRole(
      (await import('../features/assistance/pages/RequestDetailsPage'))
        .RequestDetailsPage,
      [],
      true,
    ),
  }),

  // Public pages
  home: async () => ({
    Component: (await import('../features/public/pages/PublicHomePage')).PublicHomePage,
  }),
  map: async () => ({
    Component: (await import('../features/map/pages/MapPage')).MapPage,
  }),
  news: async () => ({
    Component: (await import('../features/news/pages/NewsPage')).NewsPage,
  }),

  // Auth-required pages
  resources: async () => ({
    Component: withAuth(
      (await import('../features/resources/pages/ResourcesPage')).ResourcesPage,
    ),
  }),
  community: async () => ({
    Component: withAuth(
      (await import('../features/community/pages/CommunityPage')).CommunityPage,
    ),
  }),
  help: async () => ({
    Component: withAuth(
      (await import('../features/help/pages/HelpPage')).HelpPage,
    ),
  }),
  search: async () => ({
    Component: withAuth(
      (await import('../features/search/pages/SearchPage')).SearchPage,
    ),
  }),
  settings: async () => ({
    Component: withAuth(
      (await import('../features/settings/pages/SettingsPage')).SettingsPage,
    ),
  }),
  volunteering: async () => ({
    Component: withRole(
      (await import('../features/operations/pages/VolunteeringPage'))
        .VolunteeringPage,
      [],
      true,
    ),
  }),
  notifications: async () => ({
    Component: withAuth(
      (await import('../features/notifications/pages/NotificationsPage'))
        .NotificationsPage,
    ),
  }),
  opportunities: async () => ({
    Component: withAuth(
      (await import('../features/volunteer/pages/OpportunitiesPage'))
        .OpportunitiesPage,
    ),
  }),
  assignments: async () => ({
    Component: withAuth(
      (await import('../features/volunteer/pages/AssignmentsPage'))
        .AssignmentsPage,
    ),
  }),
  incidents: async () => ({
    Component: withRole(
      (await import('../features/incidents/pages/IncidentsPage'))
        .IncidentsPage,
      ['EmergencyCoordinator', 'SystemAdministrator'] as const,
    ),
  }),
  alertsManage: async () => ({
    Component: withRole(
      (await import('../features/alerts/pages/AlertsManagePage'))
        .AlertsManagePage,
      ['EmergencyCoordinator', 'SystemAdministrator'] as const,
    ),
  }),
  affectedAreas: async () => ({
    Component: withRole(
      (await import('../features/map/pages/AffectedAreasPage'))
        .AffectedAreasPage,
      ['EmergencyCoordinator', 'SystemAdministrator'] as const,
    ),
  }),
  sheltersMine: async () => ({
    Component: withRole(
      (await import('../features/operations/pages/MySheltersPage'))
        .MySheltersPage,
      shelterManageRoles,
    ),
  }),

  // Staff operations (requires specific roles)
  operationsDashboard: async () => ({
    Component: withRole(
      (await import('../features/operations/pages/OperationsDashboardPage'))
        .OperationsDashboardPage,
      staffRoles,
    ),
  }),
  shelters: async () => ({
    Component: withRole(
      (await import('../features/operations/pages/SheltersPage')).SheltersPage,
      [
        'EmergencyCoordinator',
        'CaseManager',
        'ShelterAdministrator',
        'SystemAdministrator',
      ] as const,
    ),
  }),
  shelterDetails: async () => ({
    Component: withRole(
      (await import('../features/operations/pages/ShelterDetailsPage'))
        .ShelterDetailsPage,
      [
        'EmergencyCoordinator',
        'CaseManager',
        'ShelterAdministrator',
        'SystemAdministrator',
      ] as const,
    ),
  }),
  inventory: async () => ({
    Component: withRole(
      (await import('../features/operations/pages/InventoryPage')).InventoryPage,
      logisticsRoles,
    ),
  }),
  stock: async () => ({
    Component: withRole(
      (await import('../features/operations/pages/StockMovementsPage'))
        .StockMovementsPage,
      ['LogisticsManager', 'SystemAdministrator'] as const,
    ),
  }),
  volunteers: async () => ({
    Component: withRole(
      (await import('../features/operations/pages/VolunteersPage')).VolunteersPage,
      volunteerManageRoles,
    ),
  }),
  tasks: async () => ({
    Component: withRole(
      (await import('../features/operations/pages/TasksPage')).TasksPage,
      volunteerManageRoles,
    ),
  }),
  organisations: async () => ({
    Component: withRole(
      (await import('../features/operations/pages/OrganisationsPage'))
        .OrganisationsPage,
      ['PartnerOfficer', 'SystemAdministrator'] as const,
    ),
  }),
};

/** Exported so tests can mount the real routes in a memory router. */
export const appRoutes: RouteObject[] = [
  // Auth pages outside AppShell
  { path: routePaths.signIn, lazy: page.signIn, errorElement: <RouteErrorPage /> },
  { path: routePaths.signUp, lazy: page.signUp, errorElement: <RouteErrorPage /> },
  { path: routePaths.acceptInvitation, lazy: page.acceptInvitation, errorElement: <RouteErrorPage /> },

  // Main app routes inside AppShell
  {
    path: routePaths.root,
    element: <AppShell />,
    errorElement: <RouteErrorPage />,
    HydrateFallback: () => (
      <LoadingState variant="skeleton" message="Loading Elysium…" />
    ),
    children: [
      // Index redirect based on auth state
      { index: true, element: <IndexRedirect /> },

      // Dashboard (requires auth)
      {
        path: routePaths.dashboard,
        element: (
          <RequireAuth>
            <DashboardPage />
          </RequireAuth>
        ),
      },

      // Public portal
      { path: routePaths.home, lazy: page.home },
      { path: routePaths.emergency, lazy: page.emergency },
      { path: routePaths.track, lazy: page.track },
      { path: routePaths.map, lazy: page.map },
      { path: `${routePaths.news}/:articleId?`, lazy: page.news },

      // Assistance pages
      { path: routePaths.assistance.root, lazy: page.myRequests },
      { path: routePaths.assistance.create, lazy: page.requestSupport },
      { path: routePaths.assistance.details, lazy: page.requestDetails },

      // Auth-required pages
      { path: `${routePaths.resources}/:resourceId?`, lazy: page.resources },
      { path: routePaths.community, lazy: page.community },
      { path: routePaths.help, lazy: page.help },
      { path: routePaths.search, lazy: page.search },
      { path: routePaths.settings, lazy: page.settings },
      { path: routePaths.volunteering, lazy: page.volunteering },
      { path: routePaths.notifications, lazy: page.notifications },
      { path: routePaths.opportunities, lazy: page.opportunities },
      { path: routePaths.assignments, lazy: page.assignments },
      { path: routePaths.incidents, lazy: page.incidents },
      { path: routePaths.alertsManage, lazy: page.alertsManage },
      { path: routePaths.affectedAreas, lazy: page.affectedAreas },
      { path: routePaths.sheltersMine, lazy: page.sheltersMine },

      // Staff operations pages
      { path: routePaths.operations.dashboard, lazy: page.operationsDashboard },
      { path: routePaths.operations.shelters, lazy: page.shelters },
      { path: routePaths.operations.shelterDetails, lazy: page.shelterDetails },
      { path: routePaths.operations.inventory, lazy: page.inventory },
      { path: routePaths.operations.stock, lazy: page.stock },
      { path: routePaths.operations.volunteers, lazy: page.volunteers },
      { path: routePaths.operations.tasks, lazy: page.tasks },
      { path: routePaths.operations.organisations, lazy: page.organisations },

      { path: routePaths.forbidden, element: <ForbiddenPage /> },
      { path: '*', element: <NotFoundPage /> },
    ],
  },
];

const router = createBrowserRouter(appRoutes);

export function AppRouter() {
  return <RouterProvider router={router} />;
}

export { shelterManageRoles };
