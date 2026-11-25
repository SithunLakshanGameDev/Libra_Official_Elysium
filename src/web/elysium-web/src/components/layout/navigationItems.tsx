import type { LucideIcon } from 'lucide-react';
import {
  CircleHelp,
  FileText,
  HeartHandshake,
  Home,
  Map,
  Newspaper,
  Package,
  Users,
} from 'lucide-react';

import { routePaths } from '../../routes/routePaths';

export interface NavigationItem {
  label: string;
  path: string;
  icon: LucideIcon;
  /** Shows an unread indicator. Replace with real state when notifications exist. */
  hasNotification?: boolean;
  /** Overrides the default "is this the current page?" test for routes that share a prefix. */
  isCurrent?: (pathname: string) => boolean;
}

export interface NavigationGroup {
  id: string;
  label: string;
  items: NavigationItem[];
}

/** Core citizen actions. */
export const primaryItems: NavigationItem[] = [
  {
    label: 'Home',
    path: routePaths.dashboard,
    icon: Home,
  },
  {
    label: 'Request Support',
    path: routePaths.assistance.create,
    icon: HeartHandshake,
  },
  {
    label: 'My Requests',
    path: routePaths.assistance.root,
    icon: FileText,
    // /assistance and /assistance/:requestId, but not /assistance/new
    isCurrent: (pathname) =>
      pathname.startsWith(routePaths.assistance.root) &&
      pathname !== routePaths.assistance.create,
  },
];

/** Discovery and public information. */
export const exploreItems: NavigationItem[] = [
  {
    label: 'Map',
    path: routePaths.map,
    icon: Map,
  },
  {
    label: 'News & Updates',
    path: routePaths.news,
    icon: Newspaper,
    hasNotification: true,
  },
  {
    label: 'Resources',
    path: routePaths.resources,
    icon: Package,
  },
  {
    label: 'Community',
    path: routePaths.community,
    icon: Users,
  },
];

/** Bottom utility links (Settings is rendered separately in the footer). */
export const utilityItems: NavigationItem[] = [
  {
    label: 'Help & Support',
    path: routePaths.help,
    icon: CircleHelp,
  },
];

export const navigationGroups: NavigationGroup[] = [
  { id: 'primary', label: 'Main', items: primaryItems },
  { id: 'explore', label: 'Explore', items: exploreItems },
];

/** Flat list of every primary + explore + utility item (not Settings). */
export const navigationItems: NavigationItem[] = [
  ...primaryItems,
  ...exploreItems,
  ...utilityItems,
];

export function isCurrentRoute(item: NavigationItem, pathname: string) {
  if (item.isCurrent) {
    return item.isCurrent(pathname);
  }

  return pathname === item.path || pathname.startsWith(`${item.path}/`);
}
