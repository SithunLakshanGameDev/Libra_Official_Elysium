import { useEffect, useRef, useState } from 'react';

import { ChevronLeft, ChevronRight, X } from 'lucide-react';
import { Box, Drawer, IconButton, Link, Tooltip } from '@mui/material';
import { Outlet, ScrollRestoration, useLocation } from 'react-router-dom';

import { routePaths } from '../../routes/routePaths';
import { markAlertsAsSeen, markNewsAsSeen, useUnreadState } from '../../features/news/state/unreadState';
import { useNavigationMode } from '../../hooks/useNavigationMode';
import { shellGlassSx } from '../../theme/surfaces';
import { themeTokens } from '../../theme/tokens';
import { AppHeader } from './AppHeader';
import { AppNavigation } from './AppNavigation';

const { navigationWidth, compactNavigationWidth } = themeTokens.layout;

const ambientOrbs = [
  { color: 'var(--shader-1)', size: '58vmax', duration: 22, keyframes: 'elysium-drift-a', position: { top: '-22vmax', left: '-14vmax' } },
  { color: 'var(--shader-2)', size: '52vmax', duration: 25, keyframes: 'elysium-drift-b', position: { top: '-18vmax', right: '-16vmax' } },
  { color: 'var(--shader-3)', size: '46vmax', duration: 19, keyframes: 'elysium-drift-c', position: { bottom: '-20vmax', left: '24vw' } },
  { color: 'var(--shader-4)', size: '38vmax', duration: 17, keyframes: 'elysium-drift-a', position: { top: '30vh', right: '-12vmax' } },
];

const ambientKeyframes = {
  '@keyframes elysium-drift-a': {
    from: { transform: 'translate3d(0, 0, 0) scale(1)' },
    to: { transform: 'translate3d(4vmax, 3vmax, 0) scale(1.08)' },
  },
  '@keyframes elysium-drift-b': {
    from: { transform: 'translate3d(0, 0, 0) scale(1.04)' },
    to: { transform: 'translate3d(-5vmax, 4vmax, 0) scale(0.96)' },
  },
  '@keyframes elysium-drift-c': {
    from: { transform: 'translate3d(0, 0, 0) scale(0.98)' },
    to: { transform: 'translate3d(3vmax, -4vmax, 0) scale(1.06)' },
  },
} as const;

/**
 * Scrolling model: the document is the only page-level scroller.
 *  - The sidebar is sticky at the full viewport height and never moves.
 *  - The main column is ordinary flow, so there is one scrollbar.
 *  - Local scroll regions exist only where a list is deliberately constrained.
 */
export function AppShell() {
  const location = useLocation();
  const navigation = useNavigationMode();
  const { hasUnreadAlerts, hasUnreadNews } = useUnreadState();
  const [drawerOpen, setDrawerOpen] = useState(false);
  const menuButtonRef = useRef<HTMLButtonElement>(null);

  const usesDrawer = navigation.resolved === 'drawer';
  const sidebarWidth =
    navigation.resolved === 'compact' ? compactNavigationWidth : navigationWidth;

  const closeDrawer = () => setDrawerOpen(false);

  useEffect(() => {
    if (!location.pathname.startsWith(routePaths.news)) return;

    markNewsAsSeen();
    const type = new URLSearchParams(location.search).get('type');
    if (type === 'alert') {
      markAlertsAsSeen();
    }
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
      }}
    >
      <Box
        aria-hidden="true"
        sx={{
          position: 'fixed',
          inset: 0,
          zIndex: 0,
          overflow: 'hidden',
          pointerEvents: 'none',
          backgroundImage: [
            'radial-gradient(ellipse 70% 50% at 50% 120%, var(--shader-5), transparent 70%)',
            'url(/assets/patterns/topo.svg)',
          ].join(', '),
          backgroundRepeat: 'no-repeat, repeat',
          backgroundSize: 'cover, 240px 240px',
        }}
      >
        {ambientOrbs.map((orb) => (
          <Box
            key={orb.color}
            sx={{
              position: 'absolute',
              ...orb.position,
              width: orb.size,
              height: orb.size,
              borderRadius: '50%',
              background: `radial-gradient(circle at 50% 50%, ${orb.color}, transparent 68%)`,
              filter: 'blur(24px)',
              willChange: 'transform',
              animation: `${orb.keyframes} ${orb.duration}s ease-in-out infinite alternate`,
              ...ambientKeyframes,
            }}
          />
        ))}
      </Box>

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
            : `${sidebarWidth} minmax(0, 1fr)`,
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
              top: 0,
              alignSelf: 'start',
              width: sidebarWidth,
              height: '100dvh',
              zIndex: 3,
              overflow: 'visible',
              ...shellGlassSx,
              boxShadow: 'none',
              borderRight: `1px solid var(--glass-border)`,
              transition: `width ${themeTokens.motion.deliberate}ms ${themeTokens.motion.easeOut}`,
            }}
          >
            <Box
              sx={{
                height: '100%',
                minHeight: 0,
                overflowX: 'hidden',
                overflowY: 'hidden',
                borderRadius: 0,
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
                    backgroundColor: 'var(--glass-fill-strong)',
                    border: `1px solid var(--glass-border)`,
                    boxShadow: themeTokens.shadow.surface,
                    backdropFilter: themeTokens.glass.filter,
                    WebkitBackdropFilter: themeTokens.glass.filter,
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
            hasUnreadAlerts={hasUnreadAlerts}
          />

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
                backgroundColor: 'rgba(2, 6, 23, 0.38)',
                backdropFilter: 'blur(6px)',
                WebkitBackdropFilter: 'blur(6px)',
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
                border: 0,
                borderRight: `1px solid var(--glass-border)`,
                ...shellGlassSx,
                backgroundColor: 'var(--sidebar-bg)',
                boxShadow: themeTokens.shadow.floating,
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
