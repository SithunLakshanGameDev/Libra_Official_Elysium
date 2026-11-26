import { useRef, useState } from 'react';

import ChevronLeftRoundedIcon from '@mui/icons-material/ChevronLeftRounded';
import ChevronRightRoundedIcon from '@mui/icons-material/ChevronRightRounded';
import CloseRoundedIcon from '@mui/icons-material/CloseRounded';
import { Box, Drawer, IconButton, Tooltip } from '@mui/material';
import { Outlet, ScrollRestoration } from 'react-router-dom';

import { useNavigationMode } from '../../hooks/useNavigationMode';
import { themeTokens } from '../../theme/tokens';
import { AppHeader } from './AppHeader';
import { AppNavigation } from './AppNavigation';
import { useActiveWorkspace } from './useActiveWorkspace';

const { navigationWidth, compactNavigationWidth } = themeTokens.layout;

/**
 * Scrolling model: the document is the only page-level scroller.
 *  - The sidebar is sticky at the full viewport height and never moves.
 *  - The main column is ordinary flow, so there is one scrollbar.
 *  - Local scroll regions exist only where a list is deliberately constrained.
 */
export function AppShell() {
  const navigation = useNavigationMode();
  const workspace = useActiveWorkspace();
  const [drawerOpen, setDrawerOpen] = useState(false);
  const menuButtonRef = useRef<HTMLButtonElement>(null);

  const usesDrawer = navigation.resolved === 'drawer';
  const sidebarWidth =
    navigation.resolved === 'compact' ? compactNavigationWidth : navigationWidth;

  const closeDrawer = () => setDrawerOpen(false);

  return (
    <Box
      data-navigation-mode={navigation.resolved}
      sx={{
        minHeight: '100dvh',
        backgroundColor: themeTokens.color.canvas.base,
        backgroundImage: [
          themeTokens.gradient.atmospheric,
          themeTokens.gradient.application,
        ].join(','),
      }}
    >
      <Box
        sx={{
          display: 'grid',
          gridTemplateColumns: usesDrawer
            ? 'minmax(0, 1fr)'
            : `${sidebarWidth} minmax(0, 1fr)`,
          width: '100%',
          maxWidth: themeTokens.layout.contentMaxWidth,
          minHeight: '100dvh',
          mx: 'auto',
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
              height: '100dvh',
              zIndex: 3,
              // Glass panel that fades towards the bottom so the artwork
              // behind it shows through, instead of a hard white column.
              background:
                'linear-gradient(180deg, rgba(255,255,255,0.78) 0%, rgba(255,255,255,0.46) 55%, rgba(255,255,255,0.14) 100%)',
              backdropFilter: 'blur(18px)',
              borderRight: '1px solid rgba(255, 255, 255, 0.65)',
            }}
          >
            <Box sx={{ height: '100%', overflow: 'hidden' }}>
              <AppNavigation
                items={workspace.items}
                variant={navigation.resolved === 'compact' ? 'compact' : 'expanded'}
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
                    top: 34,
                    right: -13,
                    width: 28,
                    height: 28,
                    color: themeTokens.color.ink[800],
                    backgroundColor: 'rgba(255,255,255,0.92)',
                    border: '1px solid rgba(255,255,255,0.9)',
                    boxShadow: '0 4px 12px rgba(60, 55, 94, 0.16)',
                    '&:hover': { backgroundColor: '#FFFFFF' },
                    // Larger invisible target so the small button is still easy to hit.
                    '&::after': {
                      content: '""',
                      position: 'absolute',
                      inset: -8,
                    },
                    '& svg': { fontSize: 18 },
                  }}
                >
                  {navigation.resolved === 'compact' ? (
                    <ChevronRightRoundedIcon />
                  ) : (
                    <ChevronLeftRoundedIcon />
                  )}
                </IconButton>
              </Tooltip>
            )}
          </Box>
        )}

        <Box
          sx={{
            minWidth: 0,
            px: { xs: 1.5, sm: 2 },
            pb: 3,
          }}
        >
          <AppHeader
            menuButtonRef={menuButtonRef}
            onOpenMenu={usesDrawer ? () => setDrawerOpen(true) : undefined}
            activeWorkspace={workspace.active}
            heldWorkspaces={workspace.held}
          />

          <Box component="main" id="main-content" sx={{ minWidth: 0 }}>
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
          // Returns focus to the menu button when the drawer closes.
          ModalProps={{ disableRestoreFocus: false }}
          slotProps={{
            paper: {
              'aria-label': 'Application navigation',
              sx: {
                width: 'min(88vw, 320px)',
                border: 0,
                background: themeTokens.gradient.navigation,
                boxShadow: themeTokens.shadow.floating,
              },
            },
          }}
          // Restore focus to the opener explicitly: it is outside the drawer's tree.
          onTransitionExited={() => menuButtonRef.current?.focus()}
        >
          <Box sx={{ display: 'flex', justifyContent: 'flex-end', px: 1.5, pt: 1.5 }}>
            <IconButton
              type="button"
              aria-label="Close navigation menu"
              onClick={closeDrawer}
              sx={{ width: 44, height: 44 }}
            >
              <CloseRoundedIcon />
            </IconButton>
          </Box>

          <Box sx={{ flexGrow: 1, minHeight: 0 }}>
            <AppNavigation
              items={workspace.items}
              variant="drawer"
              onNavigate={closeDrawer}
            />
          </Box>
        </Drawer>
      )}
    </Box>
  );
}
