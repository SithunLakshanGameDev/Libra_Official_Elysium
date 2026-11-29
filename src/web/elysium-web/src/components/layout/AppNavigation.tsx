import {
  Box,
  List,
  ListItemButton,
  ListItemIcon,
  ListItemText,
  Tooltip,
  Typography,
} from '@mui/material';
import { Link as RouterLink, useLocation } from 'react-router-dom';

import { routePaths } from '../../routes/routePaths';
import { themeTokens } from '../../theme/tokens';
import { ElysiumBrand } from '../brand/ElysiumBrand';
import { ElysiumMark } from '../brand/ElysiumMark';
import {
  isCurrentRoute,
  navigationGroups,
  utilityItems,
  type NavigationItem,
} from './navigationItems';
import {
  NAV_ICON_SIZE,
  NAV_ICON_STROKE,
  navItemButtonSx,
  navItemLabelSx,
  navSectionLabelSx,
} from './navItemStyles';
import { SidebarFooter } from './SidebarFooter';

const visuallyHidden = {
  position: 'absolute',
  width: 1,
  height: 1,
  overflow: 'hidden',
  clip: 'rect(0 0 0 0)',
  clipPath: 'inset(50%)',
  whiteSpace: 'nowrap',
} as const;

interface AppNavigationProps {
  /** `drawer` shows the full labels, like `expanded`, inside the mobile drawer. */
  variant: 'expanded' | 'compact' | 'drawer';
  unreadNews?: boolean;
  /** Called after a route link is activated, so the drawer can close. */
  onNavigate?: () => void;
}

export function AppNavigation({ variant, unreadNews = false, onNavigate }: AppNavigationProps) {
  const { pathname } = useLocation();
  const compact = variant === 'compact';

  return (
    <Box
      sx={{
        display: 'flex',
        flexDirection: 'column',
        width: '100%',
        height: '100%',
        overflowX: 'hidden',
        overflowY: 'auto',
        overscrollBehavior: 'contain',
        scrollbarWidth: 'thin',
        scrollbarColor: 'transparent transparent',
        transition: `scrollbar-color ${themeTokens.motion.standard}ms ${themeTokens.motion.easeOut}`,
        '&:hover, &:focus-within': {
          scrollbarColor: 'var(--border-color) transparent',
        },
        '&::-webkit-scrollbar': { width: 6 },
        '&::-webkit-scrollbar-thumb': {
          borderRadius: 999,
          backgroundColor: 'transparent',
        },
        '&:hover::-webkit-scrollbar-thumb': {
          backgroundColor: 'var(--border-color)',
        },
        px: compact ? 1 : 1.5,
        pt: 2.5,
        pb: 2,
      }}
    >
      <Box
        sx={{
          display: 'flex',
          alignItems: 'center',
          justifyContent: compact ? 'center' : 'flex-start',
          minHeight: 56,
          px: compact ? 0 : 0.75,
          mb: 1.5,
        }}
      >
        {compact ? (
          <Box component={RouterLink} to="/" aria-label="Elysium home">
            <ElysiumMark size={40} />
          </Box>
        ) : (
          <ElysiumBrand />
        )}
      </Box>

      <Box
        component="nav"
        aria-label="Primary navigation"
        sx={{ display: 'grid', gap: 0.25 }}
      >
        {navigationGroups.map((group) => (
          <Box key={group.id} sx={{ display: 'grid', gap: 0.25 }}>
            {!compact && (
              <Typography component="p" sx={navSectionLabelSx}>
                {group.label}
              </Typography>
            )}
            <List disablePadding sx={{ display: 'grid', gap: 0.25 }}>
              {group.items.map((item) => (
                <NavLinkItem
                  key={item.path}
                  item={item}
                  unreadNews={unreadNews}
                  pathname={pathname}
                  compact={compact}
                  onNavigate={onNavigate}
                />
              ))}
            </List>
          </Box>
        ))}
      </Box>

      <Box sx={{ flexGrow: 1, minHeight: 16 }} />

      <Box
        sx={{
          borderTop: `1px solid ${themeTokens.color.line.default}`,
          pt: 1.25,
          display: 'grid',
          gap: 0.25,
          alignSelf: compact ? 'center' : 'stretch',
          width: compact ? 'auto' : '100%',
        }}
      >
        {!compact && (
          <Typography component="p" sx={navSectionLabelSx}>
            Support
          </Typography>
        )}
        <List
          component="nav"
          aria-label="Support navigation"
          disablePadding
          sx={{ display: 'grid', gap: 0.25 }}
        >
          {utilityItems.map((item) => (
            <NavLinkItem
              key={item.path}
              item={item}
              unreadNews={unreadNews}
              pathname={pathname}
              compact={compact}
              onNavigate={onNavigate}
            />
          ))}
        </List>

        <SidebarFooter compact={compact} onNavigate={onNavigate} />
      </Box>
    </Box>
  );
}

function NavLinkItem({
  item,
  unreadNews,
  pathname,
  compact,
  onNavigate,
}: {
  item: NavigationItem;
  unreadNews: boolean;
  pathname: string;
  compact: boolean;
  onNavigate?: () => void;
}) {
  const current = isCurrentRoute(item, pathname);
  const Icon = item.icon;
  const hasNotification = item.path === routePaths.news ? unreadNews : Boolean(item.hasNotification);

  const button = (
    <ListItemButton
      component={RouterLink}
      to={item.path}
      onClick={onNavigate}
      selected={current}
      aria-current={current ? 'page' : undefined}
      aria-label={
        compact
          ? `${item.label}${hasNotification ? ', new alerts' : ''}`
          : undefined
      }
      sx={navItemButtonSx(compact)}
    >
      <ListItemIcon
        sx={{
          minWidth: compact ? 0 : 34,
          justifyContent: compact ? 'center' : 'flex-start',
          color: 'inherit',
        }}
      >
        <Icon
          size={NAV_ICON_SIZE}
          strokeWidth={current ? 2 : NAV_ICON_STROKE}
          aria-hidden="true"
        />
      </ListItemIcon>

      {!compact && (
        <ListItemText
          primary={item.label}
          sx={{ flex: '0 1 auto', m: 0 }}
          slotProps={{
            primary: {
              noWrap: true,
              sx: navItemLabelSx(current),
            },
          }}
        />
      )}

      {hasNotification && <NotificationMark compact={compact} />}
    </ListItemButton>
  );

  return compact ? (
    <Tooltip title={item.label} placement="right">
      {button}
    </Tooltip>
  ) : (
    <Box>{button}</Box>
  );
}

function NotificationMark({ compact }: { compact: boolean }) {
  return (
    <>
      <Box
        component="span"
        aria-hidden="true"
        sx={{
          ...(compact
            ? { position: 'absolute', top: 7, right: 12 }
            : { ml: 1, mt: -1 }),
          width: 8,
          height: 8,
          flexShrink: 0,
          borderRadius: '50%',
          backgroundColor: themeTokens.color.semantic.critical,
          boxShadow: '0 0 0 2px var(--app-bg), 0 0 8px rgba(225, 29, 72, 0.45)',
        }}
      />
      {!compact && (
        <Box component="span" sx={visuallyHidden}>
          (new alerts)
        </Box>
      )}
    </>
  );
}
