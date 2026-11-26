import type { ReactNode } from 'react';

import {
  AdminPanelSettingsOutlined,
  AdminPanelSettingsRounded,
  AssignmentIndOutlined,
  AssignmentIndRounded,
  AssignmentOutlined,
  AssignmentRounded,
  BoltOutlined,
  BoltRounded,
  CampaignOutlined,
  CampaignRounded,
  DescriptionOutlined,
  DescriptionRounded,
  DashboardOutlined,
  DashboardRounded,
  FactCheckOutlined,
  FactCheckRounded,
  FavoriteBorderRounded,
  FavoriteRounded,
  Groups2Outlined,
  Groups2Rounded,
  HelpOutlineRounded,
  HelpRounded,
  HistoryRounded,
  HomeOutlined,
  HomeRounded,
  HubOutlined,
  HubRounded,
  Inventory2Outlined,
  Inventory2Rounded,
  InsightsOutlined,
  InsightsRounded,
  LocalShippingOutlined,
  LocalShippingRounded,
  MapOutlined,
  MapRounded,
  MarkEmailReadOutlined,
  MarkEmailReadRounded,
  NewspaperOutlined,
  NewspaperRounded,
  OtherHousesOutlined,
  OtherHousesRounded,
  PeopleAltOutlined,
  PeopleAltRounded,
  PlaylistAddCheckOutlined,
  PlaylistAddCheckRounded,
  ReportProblemOutlined,
  ReportProblemRounded,
  SettingsSuggestOutlined,
  SettingsSuggestRounded,
  SecurityOutlined,
  SecurityRounded,
  TipsAndUpdatesOutlined,
  TipsAndUpdatesRounded,
} from '@mui/icons-material';

import { permissions as p } from '../../auth/permissions';
import type { AppPermission, WorkspaceKey } from '../../auth/auth.types';
import { workspaces } from '../../auth/workspaces';
import { routePaths } from '../../routes/routePaths';

export interface NavigationItem {
  label: string;
  path: string;
  icon: ReactNode;
  /** Filled version shown while this is the current page. */
  activeIcon: ReactNode;
  /**
   * Shown only to someone holding EVERY one of these permissions. Hiding an item
   * is a courtesy: the route and the backend still enforce access.
   */
  permissions?: AppPermission[];
  /** Shows an unread indicator. Replace with real state when notifications exist. */
  hasNotification?: boolean;
  /** Match this exact path only, not paths beneath it (workspace overview pages). */
  end?: boolean;
  /** Paths under this item that belong to a different item (e.g. /assistance/new). */
  excludePaths?: string[];
}

function item(
  label: string,
  path: string,
  icon: ReactNode,
  activeIcon: ReactNode,
  options: Partial<Omit<NavigationItem, 'label' | 'path' | 'icon' | 'activeIcon'>> = {},
): NavigationItem {
  return { label, path, icon, activeIcon, ...options };
}

// Items shared by several workspaces keep one definition.
const map = item('Map', routePaths.map, <MapOutlined />, <MapRounded />);
const help = item('Help & Support', routePaths.help, <HelpOutlineRounded />, <HelpRounded />);
const news = item('News & Updates', routePaths.news, <NewspaperOutlined />, <NewspaperRounded />);
const resourcesPublic = item(
  'Resources',
  routePaths.resources,
  <Inventory2Outlined />,
  <Inventory2Rounded />,
);

const citizenNavigation: NavigationItem[] = [
  item('Home', routePaths.dashboard, <HomeOutlined />, <HomeRounded />),
  item(
    'Request Support',
    routePaths.assistance.create,
    <FavoriteBorderRounded />,
    <FavoriteRounded />,
  ),
  map,
  item('My Requests', routePaths.assistance.root, <DescriptionOutlined />, <DescriptionRounded />, {
    excludePaths: [routePaths.assistance.create],
  }),
  { ...news, hasNotification: true },
  resourcesPublic,
  item('Community', routePaths.community, <Groups2Outlined />, <Groups2Rounded />),
  help,
];

const base = (key: WorkspaceKey) => workspaces[key].path;

const coordinationNavigation: NavigationItem[] = [
  item('Overview', base('coordination'), <DashboardOutlined />, <DashboardRounded />, {
    end: true,
  }),
  item('Request Queue', `${base('coordination')}/queue`, <PlaylistAddCheckOutlined />, <PlaylistAddCheckRounded />, {
    permissions: [p.assistanceReadQueue],
  }),
  item('Assigned to Me', `${base('coordination')}/assigned`, <AssignmentIndOutlined />, <AssignmentIndRounded />, {
    permissions: [p.assistanceReadQueue],
  }),
  map,
  resourcesPublic,
  item('Intelligence', `${base('coordination')}/intelligence`, <TipsAndUpdatesOutlined />, <TipsAndUpdatesRounded />, {
    permissions: [p.intelligenceRecommendationsRead],
  }),
  news,
  item('Audit', `${base('coordination')}/audit`, <FactCheckOutlined />, <FactCheckRounded />, {
    permissions: [p.auditRead],
  }),
  help,
];

const resourceNavigation: NavigationItem[] = [
  item('Overview', base('resources'), <DashboardOutlined />, <DashboardRounded />, { end: true }),
  item('Inventory', `${base('resources')}/inventory`, <Inventory2Outlined />, <Inventory2Rounded />, {
    permissions: [p.resourcesInventoryRead],
  }),
  item('Allocation Requests', `${base('resources')}/allocations`, <LocalShippingOutlined />, <LocalShippingRounded />, {
    permissions: [p.resourcesAllocationsReview],
  }),
  item('Resource Hubs', `${base('resources')}/hubs`, <HubOutlined />, <HubRounded />, {
    permissions: [p.resourcesInventoryRead],
  }),
  item('Shortages', `${base('resources')}/shortages`, <ReportProblemOutlined />, <ReportProblemRounded />, {
    permissions: [p.resourcesShortagesManage],
  }),
  map,
  item('Audit', `${base('resources')}/audit`, <FactCheckOutlined />, <FactCheckRounded />, {
    permissions: [p.auditRead],
  }),
  help,
];

const operationsNavigation: NavigationItem[] = [
  item('Overview', base('operations'), <DashboardOutlined />, <DashboardRounded />, { end: true }),
  item('Shelters', `${base('operations')}/shelters`, <OtherHousesOutlined />, <OtherHousesRounded />, {
    permissions: [p.operationsSheltersManage],
  }),
  item('Volunteers', `${base('operations')}/volunteers`, <PeopleAltOutlined />, <PeopleAltRounded />, {
    permissions: [p.operationsVolunteersManage],
  }),
  item('Assignments', `${base('operations')}/assignments`, <AssignmentOutlined />, <AssignmentRounded />, {
    permissions: [p.operationsAssignmentsManage],
  }),
  map,
  item('Operational Updates', `${base('operations')}/updates`, <CampaignOutlined />, <CampaignRounded />, {
    permissions: [p.operationsUpdatesPublish],
  }),
  item('Audit', `${base('operations')}/audit`, <FactCheckOutlined />, <FactCheckRounded />, {
    permissions: [p.auditRead],
  }),
  help,
];

const intelligenceNavigation: NavigationItem[] = [
  item('Overview', base('intelligence'), <DashboardOutlined />, <DashboardRounded />, { end: true }),
  item('Recommendations', `${base('intelligence')}/recommendations`, <BoltOutlined />, <BoltRounded />, {
    permissions: [p.intelligenceRecommendationsRead],
  }),
  item('Operational Insights', `${base('intelligence')}/insights`, <InsightsOutlined />, <InsightsRounded />, {
    permissions: [p.intelligenceInsightsRead],
  }),
  map,
  news,
  item('Notification Records', `${base('intelligence')}/notifications`, <MarkEmailReadOutlined />, <MarkEmailReadRounded />, {
    permissions: [p.intelligenceNotificationsRead],
  }),
  item('Audit', `${base('intelligence')}/audit`, <FactCheckOutlined />, <FactCheckRounded />, {
    permissions: [p.auditRead],
  }),
  help,
];

const administrationNavigation: NavigationItem[] = [
  item('Administration', base('administration'), <AdminPanelSettingsOutlined />, <AdminPanelSettingsRounded />, {
    end: true,
  }),
  item('Users', `${base('administration')}/users`, <PeopleAltOutlined />, <PeopleAltRounded />, {
    permissions: [p.adminUsersManage],
  }),
  item('Roles & Permissions', `${base('administration')}/roles`, <SecurityOutlined />, <SecurityRounded />, {
    permissions: [p.adminRolesManage],
  }),
  item('Content Governance', `${base('administration')}/content`, <HistoryRounded />, <HistoryRounded />, {
    permissions: [p.adminContentGovern],
  }),
  item('System Configuration', `${base('administration')}/system`, <SettingsSuggestOutlined />, <SettingsSuggestRounded />, {
    permissions: [p.adminSystemConfigure],
  }),
  item('Audit', `${base('administration')}/audit`, <FactCheckOutlined />, <FactCheckRounded />, {
    permissions: [p.auditRead],
  }),
  item('News Management', `${base('administration')}/news`, <NewspaperOutlined />, <NewspaperRounded />, {
    permissions: [p.newsManage],
  }),
  help,
];

/** One definition per workspace, used by the sidebar, the compact rail and the mobile drawer. */
export const navigationByWorkspace: Record<WorkspaceKey, NavigationItem[]> = {
  citizen: citizenNavigation,
  coordination: coordinationNavigation,
  resources: resourceNavigation,
  operations: operationsNavigation,
  intelligence: intelligenceNavigation,
  administration: administrationNavigation,
};

/**
 * Items a person should see in a workspace.
 *
 * Signed-out visitors see the full citizen navigation: links to pages that need
 * an account lead to sign-in and then straight back, which is how people
 * discover them. Staff items are hidden unless the person holds every listed
 * permission. This hides links; it never grants or removes access.
 */
export function visibleNavigation(
  workspace: WorkspaceKey,
  options: {
    isAuthenticated: boolean;
    hasEveryPermission: (list: AppPermission[]) => boolean;
  },
): NavigationItem[] {
  if (!options.isAuthenticated) {
    return navigationByWorkspace.citizen;
  }

  return navigationByWorkspace[workspace].filter(
    (entry) => !entry.permissions || options.hasEveryPermission(entry.permissions),
  );
}

export function isCurrentRoute(entry: NavigationItem, pathname: string) {
  if (entry.excludePaths?.some((path) => pathname === path || pathname.startsWith(`${path}/`))) {
    return false;
  }

  if (entry.end) {
    return pathname === entry.path;
  }

  return pathname === entry.path || pathname.startsWith(`${entry.path}/`);
}
