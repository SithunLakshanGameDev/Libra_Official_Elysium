import { useEffect, useRef, useState } from 'react';

import { AlertTriangle, ChevronLeft, ChevronRight, X } from 'lucide-react';
import { Box, Drawer, IconButton, Link, Tooltip } from '@mui/material';
import { Link as RouterLink, Outlet, ScrollRestoration, useLocation } from 'react-router-dom';

import { routePaths } from '../../routes/routePaths';
import { useUnreadNotificationCount } from '../../features/notifications/api/notificationsApi';
import { markNewsAsSeen, useUnreadState } from '../../features/news/state/unreadState';
import { useAccount } from '../../hooks/useAccount';
import { useNavigationMode } from '../../hooks/useNavigationMode';
import { shellGlassSx } from '../../theme/surfaces';
import { themeTokens } from '../../theme/tokens';
import { AppHeader } from './AppHeader';
import { AppNavigation } from './AppNavigation';
import { ParticleBackground } from './ParticleBackground';

const { navigationWidth, compactNavigationWidth } = themeTokens.layout;
const SIDEBAR_INSET = 12;
const SIDEBAR_RADIUS = 24;

/**
 * Scrolling model: the document is the only page-level scroller.
 *  - The sidebar is a sticky floating glass panel and never moves with page scroll.
 *  - The main column is ordinary flow, so there is one scrollbar.
 *  - Local scroll regions exist only where a list is deliberately constrained.
 */
export function AppShell() {
  const location = useLocation();
  const navigation = useNavigationMode();
  const { hasUnreadNews } = useUnreadState();
  const { hasUnread: hasUnreadNotifications } = useUnreadNotificationCount();
  const { isSignedIn } = useAccount();
  const [drawerOpen, setDrawerOpen] = useState(false);
  const menuButtonRef = useRef<HTMLButtonElement>(null);

  const usesDrawer = navigation.resolved === 'drawer';
  const sidebarWidth =
    navigation.resolved === 'compact' ? compactNavigationWidth : navigationWidth;
  const sidebarColumnWidth = `calc(${sidebarWidth} + ${SIDEBAR_INSET * 2}px)`;

  const closeDrawer = () => setDrawerOpen(false);

  useEffect(() => {
    if (!location.pathname.startsWith(routePaths.news)) return;

    markNewsAsSeen();
  }, [location.pathname, location.search]);

  return (
    <Box
      data-navigation-mode={navigation.resolved}
      sx={{
        position: 'relative',
        minHeight: '100dvh',
        minWidth: 0,
        overflowX: 'clip',
        backgroundColor: themeTokens.color.canvas.base,
        backgroundImage: themeTokens.gradient.application,
      }}
    >
      <ParticleBackground />

      <Link
        href="#main-content"
        sx={{
          position: 'absolute',
          left: 16,
          top: 16,
          zIndex: 2000,
          px: 1.5,
          py: 1,
          borderRadius: themeTokens.radius.control,
          backgroundColor: themeTokens.color.brand.navy,
          color: 'var(--text-inverse)',
          fontWeight: 600,
          fontSize: '0.875rem',
          textDecoration: 'none',
          transform: 'translateY(-200%)',
          transition: `transform ${themeTokens.motion.immediate}ms ${themeTokens.motion.easeOut}`,

          '&:focus': {
            transform: 'translateY(0)',
            outline: `2px solid ${themeTokens.color.focus}`,
            outlineOffset: 2,
          },
        }}
      >
        Skip to main content
      </Link>

      <Box
        sx={{
          position: 'relative',
          zIndex: 1,
          display: 'grid',
          gridTemplateColumns: usesDrawer
            ? 'minmax(0, 1fr)'
            : `${sidebarColumnWidth} minmax(0, 1fr)`,
          width: '100%',
          maxWidth: themeTokens.layout.contentMaxWidth,
          minWidth: 0,
          minHeight: '100dvh',
          mx: 'auto',
          transition: `grid-template-columns ${themeTokens.motion.deliberate}ms ${themeTokens.motion.easeOut}`,
        }}
      >
        {!usesDrawer && (
          <Box
            component="aside"
            aria-label="Application navigation"
            sx={{
              position: 'sticky',
              top: `${SIDEBAR_INSET}px`,
              alignSelf: 'start',
              width: sidebarWidth,
              height: `calc(100dvh - ${SIDEBAR_INSET * 2}px)`,
              m: `${SIDEBAR_INSET}px`,
              zIndex: 3,
              overflow: 'visible',
              borderRadius: `${SIDEBAR_RADIUS}px`,
              ...shellGlassSx,
              transition: [
                `width ${themeTokens.motion.deliberate}ms ${themeTokens.motion.easeOut}`,
                `border-radius ${themeTokens.motion.deliberate}ms ${themeTokens.motion.easeOut}`,
              ].join(', '),
            }}
          >
            <Box
              sx={{
                height: '100%',
                minHeight: 0,
                overflowX: 'hidden',
                overflowY: 'hidden',
                borderRadius: 'inherit',
              }}
            >
              <AppNavigation
                variant={navigation.resolved === 'compact' ? 'compact' : 'expanded'}
                unreadNews={hasUnreadNews}
              />
            </Box>

            {navigation.canChoose && (
              <Tooltip
                title={
                  navigation.resolved === 'compact'
                    ? 'Expand navigation'
                    : 'Collapse navigation'
                }
                placement="right"
              >
                <IconButton
                  type="button"
                  onClick={navigation.toggle}
                  aria-label={
                    navigation.resolved === 'compact'
                      ? 'Expand navigation'
                      : 'Collapse navigation'
                  }
                  sx={{
                    position: 'absolute',
                    top: 28,
                    right: -12,
                    zIndex: 4,
                    width: 24,
                    height: 24,
                    color: themeTokens.color.ink[700],
                    backgroundColor: 'var(--panel-bg-strong)',
                    backdropFilter: themeTokens.glass.filter,
                    WebkitBackdropFilter: themeTokens.glass.filter,
                    border: `1px solid var(--glass-border)`,
                    boxShadow: themeTokens.shadow.surface,
                    transition: [
                      `background-color ${themeTokens.motion.standard}ms ${themeTokens.motion.easeInOut}`,
                      `color ${themeTokens.motion.standard}ms ${themeTokens.motion.easeInOut}`,
                      `border-color ${themeTokens.motion.standard}ms ${themeTokens.motion.easeInOut}`,
                      `box-shadow ${themeTokens.motion.standard}ms ${themeTokens.motion.easeOut}`,
                    ].join(', '),
                    '&:hover': {
                      backgroundColor: themeTokens.color.canvas.cool,
                      color: themeTokens.color.brand.teal,
                      borderColor: themeTokens.color.line.strong,
                    },
                    '&:active': {
                      backgroundColor: themeTokens.color.brand.tealSoft,
                      boxShadow: 'none',
                    },
                    '&:focus-visible': {
                      outline: `2px solid ${themeTokens.color.focus}`,
                      outlineOffset: 2,
                    },
                    '&::after': {
                      content: '""',
                      position: 'absolute',
                      inset: -8,
                    },
                  }}
                >
                  {navigation.resolved === 'compact' ? (
                    <ChevronRight size={16} strokeWidth={2} />
                  ) : (
                    <ChevronLeft size={16} strokeWidth={2} />
                  )}
                </IconButton>
              </Tooltip>
            )}
          </Box>
        )}

        <Box
          sx={{
            minWidth: 0,
            overflowX: 'clip',
            px: { xs: 1.5, sm: 2, lg: 2.5 },
            pb: 3,
          }}
        >
          <AppHeader
            menuButtonRef={menuButtonRef}
            onOpenMenu={usesDrawer ? () => setDrawerOpen(true) : undefined}
            hasUnreadNotifications={
              isSignedIn && hasUnreadNotifications
            }
          />

          {/* Emergency banner for guests */}
          {!isSignedIn && (
            <Box
              component={RouterLink}
              to={routePaths.emergency}
              sx={{
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
                gap: 1.5,
                px: 2,
                py: 1,
                mb: 2,
                borderRadius: themeTokens.radius.control,
                backgroundColor: 'var(--danger-bg)',
                border: '1px solid var(--danger-border)',
                color: 'var(--critical)',
                fontSize: '0.85rem',
                fontWeight: 600,
                textDecoration: 'none',
                transition: `all ${themeTokens.motion.standard}ms ${themeTokens.motion.easeOut}`,
                '&:hover': {
                  backgroundColor: 'var(--danger-bg-strong)',
                  borderColor: 'var(--critical)',
                },
              }}
            >
              <AlertTriangle size={18} strokeWidth={2} aria-hidden="true" />
              In immediate danger? Call local emergency services or submit a request here
            </Box>
          )}

          <Box component="main" id="main-content" tabIndex={-1} sx={{ minWidth: 0 }}>
            <Outlet />
          </Box>
        </Box>
      </Box>

      <ScrollRestoration />

      {usesDrawer && (
        <Drawer
          anchor="left"
          open={drawerOpen}
          onClose={closeDrawer}
          ModalProps={{ disableRestoreFocus: false }}
          transitionDuration={{ enter: themeTokens.motion.entrance, exit: themeTokens.motion.standard }}
          slotProps={{
            backdrop: {
              sx: {
                backgroundColor: '#012a4a',
              },
            },
            transition: {
              easing: { enter: themeTokens.motion.easeOut, exit: themeTokens.motion.easeOut },
            },
            paper: {
              'aria-label': 'Application navigation',
              sx: {
                width: 'min(88vw, 300px)',
                display: 'flex',
                flexDirection: 'column',
                height: '100%',
                borderRadius: `0 ${SIDEBAR_RADIUS}px ${SIDEBAR_RADIUS}px 0`,
                overflow: 'hidden',
                ...shellGlassSx,
              },
            },
          }}
          onTransitionExited={() => menuButtonRef.current?.focus()}
        >
          <Box sx={{ display: 'flex', justifyContent: 'flex-end', px: 1.5, pt: 1.5 }}>
            <IconButton
              type="button"
              aria-label="Close navigation menu"
              onClick={closeDrawer}
              sx={{ width: 44, height: 44 }}
            >
              <X size={18} strokeWidth={1.75} />
            </IconButton>
          </Box>

          <Box sx={{ flexGrow: 1, minHeight: 0 }}>
            <AppNavigation
              variant="drawer"
              unreadNews={hasUnreadNews}
              onNavigate={closeDrawer}
            />
          </Box>
        </Drawer>
      )}
    </Box>
  );
}
