import { describe, expect, it } from 'vitest';

import { loginPathFor, sanitizeReturnTo } from './returnTo';

const fallback = '/dashboard';

describe('sanitizeReturnTo', () => {
  it('keeps internal paths, with their query and hash', () => {
    expect(sanitizeReturnTo('/assistance/new', fallback)).toBe('/assistance/new');
    expect(sanitizeReturnTo('/news?type=alert#top', fallback)).toBe('/news?type=alert#top');
  });

  it.each([
    'https://evil.example/steal',
    'http://evil.example',
    '//evil.example',
    '///evil.example',
    '/\\evil.example',
    '\\\\evil.example',
    'javascript:alert(1)',
    'data:text/html,hi',
    '/%2f/evil.example',
    '/%5cevil.example',
    'evil.example',
    '/path\nwith-newline',
    '',
  ])('rejects %j', (value) => {
    expect(sanitizeReturnTo(value, fallback)).toBe(fallback);
  });

  it('falls back for missing values', () => {
    expect(sanitizeReturnTo(null, fallback)).toBe(fallback);
    expect(sanitizeReturnTo(undefined, fallback)).toBe(fallback);
  });

  it('never sends someone back to a sign-in page', () => {
    expect(sanitizeReturnTo('/login', fallback)).toBe(fallback);
    expect(sanitizeReturnTo('/signup?x=1', fallback)).toBe(fallback);
  });
});

describe('loginPathFor', () => {
  it('encodes the return path and never puts anything else in the address', () => {
    expect(loginPathFor('/assistance?a=1')).toBe('/login?returnTo=%2Fassistance%3Fa%3D1');
    expect(loginPathFor('/x', 'expired')).toBe('/login?returnTo=%2Fx&reason=expired');
    expect(loginPathFor()).toBe('/login');
  });
});
