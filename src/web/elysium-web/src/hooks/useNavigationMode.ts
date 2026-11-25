import { useCallback, useState } from 'react';

import { useMediaQuery } from '@mui/material';

import {
  choiceFromWidth,
  drawerBelowWidth,
} from '../theme/layoutBreakpoints';

export type NavigationMode = 'expanded' | 'compact';

/** What the shell actually renders once screen size has been taken into account. */
export type ResolvedNavigation = 'expanded' | 'compact' | 'drawer';

/** Interface preference only. Never store tokens, permissions or request data here. */
export const navigationModeStorageKey = 'elysium.navigation.mode';

export { choiceFromWidth, drawerBelowWidth };

export function readStoredNavigationMode(): NavigationMode {
  try {
    const stored = window.localStorage.getItem(navigationModeStorageKey);

    return stored === 'compact' ? 'compact' : 'expanded';
  } catch {
    // Storage can be blocked or full. The default is always safe.
    return 'expanded';
  }
}

function storeNavigationMode(mode: NavigationMode) {
  try {
    window.localStorage.setItem(navigationModeStorageKey, mode);
  } catch {
    // The preference simply will not persist.
  }
}

export interface NavigationState {
  resolved: ResolvedNavigation;
  /** The person's own choice, which may be overridden by available space. */
  preference: NavigationMode;
  /** True only where the expand/collapse control can actually change the layout. */
  canChoose: boolean;
  toggle: () => void;
}

/**
 * Space always wins over the stored preference:
 *   narrow            -> drawer
 *   medium desktop    -> compact
 *   wide desktop      -> the person's expanded or compact choice
 */
export function useNavigationMode(): NavigationState {
  const showsDrawer = !useMediaQuery(`(min-width:${drawerBelowWidth}px)`, {
    noSsr: true,
  });
  const canChoose = useMediaQuery(`(min-width:${choiceFromWidth}px)`, {
    noSsr: true,
  });

  const [preference, setPreference] = useState<NavigationMode>(
    readStoredNavigationMode,
  );

  const toggle = useCallback(() => {
    setPreference((current) => {
      const next = current === 'expanded' ? 'compact' : 'expanded';
      storeNavigationMode(next);

      return next;
    });
  }, []);

  let resolved: ResolvedNavigation;

  if (showsDrawer) {
    resolved = 'drawer';
  } else if (!canChoose) {
    resolved = 'compact';
  } else {
    resolved = preference;
  }

  return { resolved, preference, canChoose, toggle };
}
