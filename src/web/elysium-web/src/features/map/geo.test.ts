import { describe, expect, it } from 'vitest';

import { metresToRadiusValue, radiusToMetres } from './geo';

describe('radius conversion helpers', () => {
  it('converts kilometres to metres', () => {
    expect(radiusToMetres(2.5, 'km')).toBe(2500);
  });

  it('passes through metre values', () => {
    expect(radiusToMetres(750, 'm')).toBe(750);
  });

  it('converts metres to kilometres for display', () => {
    expect(metresToRadiusValue(1500, 'km')).toBe(1.5);
  });

  it('returns zero for invalid input', () => {
    expect(radiusToMetres(Number.NaN, 'm')).toBe(0);
    expect(metresToRadiusValue(-1, 'm')).toBe(0);
  });
});