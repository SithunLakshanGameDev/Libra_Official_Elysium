import {
  Navigate,
  RouterProvider,
  createBrowserRouter,
} from 'react-router-dom';

import { AppShell } from '../components/layout/AppShell';
import { DashboardPage } from '../features/dashboard/pages/DashboardPage';
import { NotFoundPage } from './pages/NotFoundPage';
import { routePaths } from './routePaths';

const router = createBrowserRouter([
  {
    path: routePaths.root,
    element: <AppShell />,
    children: [
      {
        index: true,
        element: (
          <Navigate
            to={routePaths.dashboard}
            replace
          />
        ),
      },
      {
        path: routePaths.dashboard,
        element: <DashboardPage />,
      },
      {
        path: '*',
        element: <NotFoundPage />,
      },
    ],
  },
]);

export function AppRouter() {
  return <RouterProvider router={router} />;
}