import '@testing-library/jest-dom/vitest';
import { beforeEach } from 'vitest';

/**
 * jsdom has no layout, so media queries are answered from a width the test
 * chooses. Tests default to a wide desktop; call `setViewportWidth` to change it.
 */
let viewportWidth = 1600;

export function setViewportWidth(width: number) {
  viewportWidth = width;
}

function evaluate(query: string) {
  const min = /min-width:\s*(\d+)px/.exec(query);
  const max = /max-width:\s*(\d+)px/.exec(query);

  return (
    (!min || viewportWidth >= Number(min[1])) &&
    (!max || viewportWidth <= Number(max[1]))
  );
}

Object.defineProperty(window, 'matchMedia', {
  writable: true,
  value: (query: string) => ({
    matches: evaluate(query),
    media: query,
    onchange: null,
    addEventListener: () => {},
    removeEventListener: () => {},
    addListener: () => {},
    removeListener: () => {},
    dispatchEvent: () => false,
  }),
});

// jsdom does not implement scrolling; ScrollRestoration calls it on every navigation.
window.scrollTo = () => {};

const deniedGeolocation: Geolocation = {
  watchPosition: (
    _success: PositionCallback,
    error?: PositionErrorCallback | null,
  ) => {
    error?.({
      code: 1,
      PERMISSION_DENIED: 1,
      POSITION_UNAVAILABLE: 2,
      TIMEOUT: 3,
      message: 'User denied geolocation',
    } as GeolocationPositionError);
    return 0;
  },
  clearWatch: () => {},
  getCurrentPosition: (
    _success: PositionCallback,
    error?: PositionErrorCallback | null,
  ) => {
    error?.({
      code: 1,
      PERMISSION_DENIED: 1,
      POSITION_UNAVAILABLE: 2,
      TIMEOUT: 3,
      message: 'User denied geolocation',
    } as GeolocationPositionError);
  },
};

// jsdom has no Geolocation API; provide a stable denied stub so map pages render.
Object.defineProperty(navigator, 'geolocation', {
  configurable: true,
  writable: true,
  value: deniedGeolocation,
});

beforeEach(() => {
  viewportWidth = 1600;
  window.localStorage.clear();
  Object.defineProperty(navigator, 'geolocation', {
    configurable: true,
    writable: true,
    value: deniedGeolocation,
  });
});