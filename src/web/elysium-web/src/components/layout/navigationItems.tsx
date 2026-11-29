import type { LucideIcon } from 'lucide-react';
import {
  AlertTriangle,
  Building2,
  CircleHelp,
  ClipboardList,
  FileText,
  HandHelping,
  HeartHandshake,
  Home,
  LayoutDashboard,
  Map,
  MapPinned,
  Megaphone,
  Newspaper,
  Package,
  Settings,
  Sparkles,
  Truck,
  Users,
  Warehouse,
} from 'lucide-react';

import { routePaths } from '../../routes/routePaths';
import {
  emergencyCoordinationRoles,
  hasAnyRole,
  hasOnlyStaffRoles,
  logisticsRoles,
  shelterManageRoles,
  staffRoles,
  volunteerManageRoles,
  type AppRole,
} from '../../types/roles';

export interface NavigationItem {
  label: string;
  path: string;
  icon: LucideIcon;
  /** Shows an unread indicator. */
  hasNotification?: boolean;
  /** Overrides the default "is this the current page?" test for routes that share a prefix. */
  isCurrent?: (pathname: string) => boolean;
}

export interface NavigationGroup {
  id: string;
  label: string;
  items: NavigationItem[];
}

function item(
  label: string,
  path: string,
  icon: LucideIcon,
  isCurrent?: (pathname: string) => boolean,
): NavigationItem {
  return { label, path, icon, isCurrent };
}

/**
 * Role-aware navigation. Backend authorization remains the source of truth;
 * this only controls what the UI offers.
 *
 * Guests see: Situation Map, News & Updates, Emergency Request
 * Signed-in citizens see: Overview, Request Support, My Requests, Map, News, Resources, Help, Settings, Volunteering
 * Staff see additional operations items based on roles.
 */
export function getNavigationGroups(options: {
  isSignedIn: boolean;
  roles: string[];
  unreadNews?: boolean;
}): NavigationGroup[] {
  const { isSignedIn, roles, unreadNews } = options;
  const groups: NavigationGroup[] = [];

  if (!isSignedIn) {
    // Guest navigation: limited public access
    const guestItems: NavigationItem[] = [
      item('Home', routePaths.home, Home),
      item('Situation Map', routePaths.map, Map),
      {
        ...item('News & Updates', routePaths.news, Newspaper, (pathname) =>
          pathname.startsWith(routePaths.news),
        ),
        hasNotification: Boolean(unreadNews),
      },
      item('Emergency Request', routePaths.emergency, AlertTriangle),
    ];

    groups.push({ id: 'public', label: 'Main', items: guestItems });
    return groups;
  }

  // Signed-in user navigation
  const primary: NavigationItem[] = [
    item('Overview', routePaths.dashboard, Home),
    item('Request Support', routePaths.assistance.create, HeartHandshake),
    item('My Requests', routePaths.assistance.root, FileText, (pathname) =>
      pathname.startsWith(routePaths.assistance.root) &&
      pathname !== routePaths.assistance.create,
    ),
  ];

  groups.push({ id: 'primary', label: 'Main', items: primary });

  const explore: NavigationItem[] = [
    item('Situation Map', routePaths.map, Map),
    {
      ...item('News & Updates', routePaths.news, Newspaper, (pathname) =>
        pathname.startsWith(routePaths.news),
      ),
      hasNotification: Boolean(unreadNews),
    },
    item('Resources', routePaths.resources, Package, (pathname) =>
      pathname.startsWith(routePaths.resources),
    ),
    item('Help & Support', routePaths.help, CircleHelp),
  ];

  groups.push({ id: 'explore', label: 'Explore', items: explore });

  const showCitizenVolunteerNav =
    isSignedIn &&
    (roles.includes('Citizen') || !hasOnlyStaffRoles(roles));

  if (showCitizenVolunteerNav) {
    groups.push({
      id: 'volunteer',
      label: 'Volunteer',
      items: [
        item('Volunteer Opportunities', routePaths.opportunities, Sparkles),
        item('My Assignments', routePaths.assignments, ClipboardList),
        item('Volunteering', routePaths.volunteering, HandHelping),
      ],
    });
  } else if (isSignedIn) {
    groups.push({
      id: 'volunteer',
      label: 'Volunteer',
      items: [item('Volunteering', routePaths.volunteering, HandHelping)],
    });
  }

  if (hasAnyRole(roles, emergencyCoordinationRoles)) {
    groups.push({
      id: 'crisis',
      label: 'Crisis coordination',
      items: [
        item('Incidents', routePaths.incidents, AlertTriangle),
        item('Manage alerts', routePaths.alertsManage, Megaphone),
        item('Affected areas', routePaths.affectedAreas, MapPinned),
      ],
    });
  }

  if (hasAnyRole(roles, shelterManageRoles)) {
    groups.push({
      id: 'shelter-admin',
      label: 'Shelter admin',
      items: [item('My Shelters', routePaths.sheltersMine, Building2)],
    });
  }

  // Staff operations section
  if (hasAnyRole(roles, staffRoles)) {
    const ops: NavigationItem[] = [
      item('Operations', routePaths.operations.dashboard, LayoutDashboard),
    ];

    if (
      hasAnyRole(roles, [
        'EmergencyCoordinator',
        'CaseManager',
        'ShelterAdministrator',
        'SystemAdministrator',
      ] as const)
    ) {
      ops.push(
        item('Shelters', routePaths.operations.shelters, Building2, (pathname) =>
          pathname.startsWith(routePaths.operations.shelters),
        ),
      );
    }

    if (hasAnyRole(roles, logisticsRoles)) {
      ops.push(item('Inventory', routePaths.operations.inventory, Warehouse));
    }

    if (hasAnyRole(roles, ['LogisticsManager', 'SystemAdministrator'] as const)) {
      ops.push(item('Stock movements', routePaths.operations.stock, Truck));
    }

    if (hasAnyRole(roles, volunteerManageRoles)) {
      ops.push(
        item('Volunteers', routePaths.operations.volunteers, Users),
        item('Tasks', routePaths.operations.tasks, ClipboardList),
      );
    }

    if (
      hasAnyRole(roles, ['PartnerOfficer', 'SystemAdministrator'] as const)
    ) {
      ops.push(item('Organisations', routePaths.operations.organisations, Building2));
    }

    groups.push({ id: 'operations', label: 'Operations', items: ops });
  }

  // Account section for signed-in users
  groups.push({
    id: 'account',
    label: 'Account',
    items: [item('Settings', routePaths.settings, Settings)],
  });

  return groups;
}

/** Flat list used by search / tests that expect a single array. */
export function getNavigationItems(options: {
  isSignedIn: boolean;
  roles: string[];
  unreadNews?: boolean;
}): NavigationItem[] {
  return getNavigationGroups(options).flatMap((group) => group.items);
}

/** @deprecated Prefer getNavigationGroups — kept for existing imports during migration. */
export const primaryItems: NavigationItem[] = [
  item('Overview', routePaths.dashboard, Home),
  item('Request Support', routePaths.assistance.create, HeartHandshake),
  item('My Requests', routePaths.assistance.root, FileText),
];

/** @deprecated Use getNavigationGroups instead. */
export const exploreItems: NavigationItem[] = [
  item('Situation Map', routePaths.map, Map),
  item('News & Updates', routePaths.news, Newspaper, (pathname) =>
    pathname.startsWith(routePaths.news),
  ),
  item('Resources', routePaths.resources, Package, (pathname) =>
    pathname.startsWith(routePaths.resources),
  ),
  item('Help & Support', routePaths.help, CircleHelp),
];

/** @deprecated Use getNavigationGroups instead. */
export const utilityItems: NavigationItem[] = [
  item('Help & Support', routePaths.help, CircleHelp),
];

/** @deprecated Use getNavigationGroups instead. */
export const navigationGroups: NavigationGroup[] = [
  { id: 'primary', label: 'Main', items: primaryItems },
  { id: 'explore', label: 'Explore', items: exploreItems },
];

/** @deprecated Use getNavigationItems instead. */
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

export type { AppRole };
export { shelterManageRoles, volunteerManageRoles };
