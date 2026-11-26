import {
  Box,
  List,
  ListItemButton,
  ListItemIcon,
  ListItemText,
  Tooltip,
} from '@mui/material';
import { Link as RouterLink, useLocation } from 'react-router-dom';

import { themeTokens } from '../../theme/tokens';
import { ElysiumBrand } from '../brand/ElysiumBrand';
import { ElysiumMark } from '../brand/ElysiumMark';
import { isCurrentRoute } from './navigationItems';
import type { NavigationItem } from './navigationItems';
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
  items: NavigationItem[];
  /** `drawer` shows the full labels, like `expanded`, inside the mobile drawer. */
  variant: 'expanded' | 'compact' | 'drawer';
  /** Called after a route link is activated, so the drawer can close. */
  onNavigate?: () => void;
}

export function AppNavigation({
  items,
  variant,
  onNavigate,
}: AppNavigationProps) {
  const { pathname } = useLocation();
  const compact = variant === 'compact';

  return (
    <Box
      sx={{
        display: 'flex',
        flexDirection: 'column',
        width: '100%',
        // Fills the sidebar exactly. On a very short viewport the list can still
        // scroll, but the scrollbar is hidden so the panel stays clean.
        height: '100%',
        overflowX: 'hidden',
        overflowY: 'auto',
        scrollbarWidth: 'none',
        '&::-webkit-scrollbar': { display: 'none' },
        px: compact ? 1.25 : 1.75,
        pt: 2.5,
        pb: 2.5,
      }}
    >
      <Box
        sx={{
          display: 'flex',
          alignItems: 'center',
          justifyContent: compact ? 'center' : 'flex-start',
          minHeight: 58,
          px: compact ? 0 : 0.75,
          mb: 2.25,
        }}
      >
        {compact ? (
          <Box component={RouterLink} to="/" aria-label="Elysium home">
            <ElysiumMark size={36} />
          </Box>
        ) : (
          <ElysiumBrand />
        )}
      </Box>

      <List
        component="nav"
        aria-label="Primary navigation"
        disablePadding
        sx={{
          display: 'grid',
          gap: 0.5,
          '@media (max-height: 720px)': { gap: 0 },
        }}
      >
        {items.map((item) => {
          const current = isCurrentRoute(item, pathname);

          const button = (
            <ListItemButton
              component={RouterLink}
              to={item.path}
              onClick={onNavigate}
              selected={current}
              aria-current={current ? 'page' : undefined}
              // In compact mode the visible label is gone, so name the link.
              aria-label={
                compact
                  ? `${item.label}${item.hasNotification ? ', new alerts' : ''}`
                  : undefined
              }
              sx={{
                justifyContent: compact ? 'center' : 'flex-start',
                minHeight: 46,
                px: compact ? 0 : 1.75,
                borderRadius: '16px',
                color: themeTokens.color.ink[800],
                transition: 'background-color 140ms ease',

                '& .MuiListItemIcon-root': { color: 'inherit' },

                // Current page: soft glass pill, filled icon and heavier label.
                // Shape, weight and icon change, so it never relies on colour alone.
                '&.Mui-selected': {
                  color: themeTokens.color.ink[950],
                  background:
                    'linear-gradient(90deg, rgba(122, 105, 231, 0.17), rgba(235, 111, 152, 0.10))',
                  boxShadow:
                    'inset 0 0 0 1px rgba(255,255,255,0.7), 0 8px 20px rgba(122, 105, 231, 0.10)',
                },

                '&.Mui-selected .MuiListItemIcon-root': {
                  color: '#B8335F',
                },

                '&:hover': {
                  backgroundColor: 'rgba(255, 255, 255, 0.55)',
                },
                '&.Mui-selected:hover': {
                  background:
                    'linear-gradient(90deg, rgba(122, 105, 231, 0.22), rgba(235, 111, 152, 0.14))',
                },
              }}
            >
              <ListItemIcon
                sx={{
                  minWidth: compact ? 0 : 40,
                  justifyContent: 'center',
                  color: 'inherit',
                  '& svg': { fontSize: 23 },
                }}
              >
                {current ? item.activeIcon : item.icon}
              </ListItemIcon>

              {!compact && (
                <ListItemText
                  primary={item.label}
                  sx={{ flex: '0 1 auto', m: 0 }}
                  slotProps={{
                    primary: {
                      noWrap: true,
                      sx: {
                        fontSize: '0.93rem',
                        fontWeight: current ? 650 : 500,
                        letterSpacing: '0.005em',
                        lineHeight: 1.2,
                      },
                    },
                  }}
                />
              )}

              {item.hasNotification && (
                <NotificationMark compact={compact} />
              )}
            </ListItemButton>
          );

          return compact ? (
            <Tooltip key={item.label} title={item.label} placement="right">
              {button}
            </Tooltip>
          ) : (
            <Box key={item.label}>{button}</Box>
          );
        })}
      </List>

      <Box sx={{ flexGrow: 1, minHeight: 12 }} />

      <Box sx={{ alignSelf: compact ? 'center' : 'stretch' }}>
        <SidebarFooter compact={compact} />
      </Box>
    </Box>
  );
}

/** Unread dot. The text is what assistive technology reads; the dot is for sighted users. */
function NotificationMark({ compact }: { compact: boolean }) {
  return (
    <>
      <Box
        component="span"
        aria-hidden="true"
        sx={{
          ...(compact
            ? { position: 'absolute', top: 9, right: 14 }
            : { ml: 1.25, mt: -1.25 }),
          width: 9,
          height: 9,
          flexShrink: 0,
          borderRadius: '50%',
          backgroundColor: themeTokens.color.brand.rose,
          boxShadow: '0 0 0 2px rgba(255,255,255,0.95)',
        }}
      />
      {!compact && <Box component="span" sx={visuallyHidden}>(new alerts)</Box>}
    </>
  );
}
