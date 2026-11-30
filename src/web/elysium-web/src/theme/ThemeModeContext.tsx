import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useMemo,
  useRef,
  useState,
  type PropsWithChildren,
} from 'react';

export type ThemePreference = 'light' | 'dark' | 'system';
export type ResolvedTheme = 'light' | 'dark';

const STORAGE_KEY = 'elysium-theme-preference';

interface ThemeModeContextValue {
  preference: ThemePreference;
  resolved: ResolvedTheme;
  setPreference: (value: ThemePreference) => void;
}

const ThemeModeContext = createContext<ThemeModeContextValue | null>(null);

function getSystemTheme(): ResolvedTheme {
  if (typeof window === 'undefined') {
    return 'dark';
  }

  return window.matchMedia('(prefers-color-scheme: dark)').matches
    ? 'dark'
    : 'light';
}

function resolvePreference(
  preference: ThemePreference,
  systemTheme: ResolvedTheme,
): ResolvedTheme {
  return preference === 'system' ? systemTheme : preference;
}

function applyResolvedTheme(resolved: ResolvedTheme) {
  const root = document.documentElement;
  root.dataset.theme = resolved;
  root.style.colorScheme = resolved;
}

/** Suppress color/background transitions for one paint cycle after a theme flip. */
function beginThemeSwitch() {
  const root = document.documentElement;
  root.classList.add('theme-switching');

  window.requestAnimationFrame(() => {
    window.requestAnimationFrame(() => {
      root.classList.remove('theme-switching');
    });
  });
}

export function ThemeModeProvider({ children }: PropsWithChildren) {
  const [preference, setPreferenceState] =
    useState<ThemePreference>(() => {
      if (typeof window === 'undefined') {
        return 'dark';
      }

      const stored = window.localStorage.getItem(STORAGE_KEY);
      return stored === 'light' || stored === 'dark' || stored === 'system'
        ? stored
        : 'dark';
    });

  const [systemTheme, setSystemTheme] = useState<ResolvedTheme>(getSystemTheme);
  const appliedRef = useRef<ResolvedTheme | null>(null);

  const resolved: ResolvedTheme = resolvePreference(preference, systemTheme);

  useEffect(() => {
    const mediaQuery = window.matchMedia('(prefers-color-scheme: dark)');
    const handler = (event: MediaQueryListEvent) => {
      setSystemTheme(event.matches ? 'dark' : 'light');
    };

    mediaQuery.addEventListener('change', handler);
    return () => mediaQuery.removeEventListener('change', handler);
  }, []);

  // Keep DOM in sync for system preference changes and initial mount.
  useEffect(() => {
    if (appliedRef.current === resolved) {
      return;
    }

    beginThemeSwitch();
    applyResolvedTheme(resolved);
    appliedRef.current = resolved;
  }, [resolved]);

  const setPreference = useCallback(
    (value: ThemePreference) => {
      const nextResolved = resolvePreference(value, getSystemTheme());

      if (appliedRef.current !== nextResolved) {
        beginThemeSwitch();
        applyResolvedTheme(nextResolved);
        appliedRef.current = nextResolved;
      }

      setPreferenceState(value);
      window.localStorage.setItem(STORAGE_KEY, value);
    },
    [],
  );

  const value = useMemo(
    () => ({ preference, resolved, setPreference }),
    [preference, resolved, setPreference],
  );

  return (
    <ThemeModeContext.Provider value={value}>
      {children}
    </ThemeModeContext.Provider>
  );
}

export function useThemeMode() {
  const context = useContext(ThemeModeContext);

  if (!context) {
    throw new Error('useThemeMode must be used within ThemeModeProvider.');
  }

  return context;
}
