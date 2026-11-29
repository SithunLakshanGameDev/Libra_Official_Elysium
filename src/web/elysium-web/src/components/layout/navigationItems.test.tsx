import { describe, expect, it } from 'vitest';

import { routePaths } from '../../routes/routePaths';
import { getNavigationItems } from './navigationItems';

describe('navigationItems', () => {
  it('shows Incidents for Emergency Coordinator demo role', () => {
    const items = getNavigationItems({
      isSignedIn: true,
      roles: ['EmergencyCoordinator'],
    });

    expect(
      items.some(
        (item) =>
          item.label === 'Incidents' && item.path === routePaths.incidents,
      ),
    ).toBe(true);
  });

  it('shows volunteer opportunities for citizens', () => {
    const items = getNavigationItems({
      isSignedIn: true,
      roles: ['Citizen'],
    });

    expect(
      items.some((item) => item.path === routePaths.opportunities),
    ).toBe(true);
    expect(items.some((item) => item.path === routePaths.assignments)).toBe(
      true,
    );
  });
});