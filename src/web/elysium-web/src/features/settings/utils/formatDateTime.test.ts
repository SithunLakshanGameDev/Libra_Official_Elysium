import { describe, expect, it } from 'vitest';

import { formatDate, formatDateTime } from './formatDateTime';

const instant = '2026-11-29T20:15:00Z';

describe('formatDate', () => {
  it.each([
    ['d MMM yyyy', '30 Nov 2026'],
    ['yyyy-MM-dd', '2026-11-30'],
    ['dd/MM/yyyy', '30/11/2026'],
    ['MM/dd/yyyy', '11/30/2026'],
  ])('formats %s in the chosen time zone', (format, expected) => {
    expect(formatDate(instant, format, 'Asia/Colombo')).toBe(expected);
  });

  it('keeps the UTC date when the zone is UTC', () => {
    expect(formatDate(instant, 'yyyy-MM-dd', 'UTC')).toBe('2026-11-29');
  });

  it('falls back to UTC for an unknown zone and to empty for an invalid date', () => {
    expect(formatDate(instant, 'yyyy-MM-dd', 'Mars/Olympus')).toBe('2026-11-29');
    expect(formatDate('not a date', 'yyyy-MM-dd', 'UTC')).toBe('');
  });
});

describe('formatDateTime', () => {
  it('adds a 24-hour time in the chosen zone', () => {
    expect(formatDateTime(instant, 'd MMM yyyy', 'Asia/Colombo')).toBe('30 Nov 2026, 01:45');
  });
});
