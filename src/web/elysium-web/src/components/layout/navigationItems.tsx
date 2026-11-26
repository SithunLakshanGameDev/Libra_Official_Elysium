import type { ReactNode } from 'react';

import {
  DescriptionOutlined,
  DescriptionRounded,
  FavoriteBorderRounded,
  FavoriteRounded,
  Groups2Outlined,
  Groups2Rounded,
  HelpOutlineRounded,
  HelpRounded,
  HomeOutlined,
  HomeRounded,
  Inventory2Outlined,
  Inventory2Rounded,
  MapOutlined,
  MapRounded,
  NewspaperOutlined,
  NewspaperRounded,
} from '@mui/icons-material';

import { routePaths } from '../../routes/routePaths';

export interface NavigationItem {
  label: string;
  path: string;
  icon: ReactNode;
  /** Filled version shown while this is the current page. */
  activeIcon: ReactNode;
  /** Shows an unread indicator. Replace with real state when notifications exist. */
  hasNotification?: boolean;
  /** Overrides the default "is this the current page?" test for routes that share a prefix. */
  isCurrent?: (pathname: string) => boolean;
}

/** The single definition used by the desktop sidebar, compact rail and mobile drawer. */
export const navigationItems: NavigationItem[] = [
  {
    label: 'Home',
    path: routePaths.dashboard,
    icon: <HomeOutlined />,
    activeIcon: <HomeRounded />,
  },
  {
    label: 'Request Support',
    path: routePaths.assistance.create,
    icon: <FavoriteBorderRounded />,
    activeIcon: <FavoriteRounded />,
  },
  {
    label: 'Map',
    path: routePaths.map,
    icon: <MapOutlined />,
    activeIcon: <MapRounded />,
  },
  {
    label: 'My Requests',
    path: routePaths.assistance.root,
    icon: <DescriptionOutlined />,
    activeIcon: <DescriptionRounded />,
    // /assistance and /assistance/:requestId, but not /assistance/new
    isCurrent: (pathname) =>
      pathname.startsWith(routePaths.assistance.root) &&
      pathname !== routePaths.assistance.create,
  },
  {
    label: 'News & Updates',
    path: routePaths.news,
    icon: <NewspaperOutlined />,
    activeIcon: <NewspaperRounded />,
    hasNotification: true,
  },
  {
    label: 'Resources',
    path: routePaths.resources,
    icon: <Inventory2Outlined />,
    activeIcon: <Inventory2Rounded />,
  },
  {
    label: 'Community',
    path: routePaths.community,
    icon: <Groups2Outlined />,
    activeIcon: <Groups2Rounded />,
  },
  {
    label: 'Help & Support',
    path: routePaths.help,
    icon: <HelpOutlineRounded />,
    activeIcon: <HelpRounded />,
  },
];

export function isCurrentRoute(item: NavigationItem, pathname: string) {
  if (item.isCurrent) {
    return item.isCurrent(pathname);
  }

  return pathname === item.path || pathname.startsWith(`${item.path}/`);
}
