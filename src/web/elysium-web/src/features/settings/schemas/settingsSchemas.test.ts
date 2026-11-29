import { describe, expect, it } from 'vitest';

import { displaySchema, passwordSchema, profileSchema } from './settingsSchemas';

const issuesFor = (result: { success: boolean; error?: { issues: { path: PropertyKey[] }[] } }) =>
  result.error?.issues.map((issue) => issue.path.join('.')) ?? [];

describe('profileSchema', () => {
  it('accepts a complete profile and empty optional fields', () => {
    expect(profileSchema.safeParse({
      fullName: 'Nimal Perera', contactEmail: 'n@example.test', phoneNumber: '+94 77 123 4567', preferredLanguage: 'si',
    }).success).toBe(true);
    expect(profileSchema.safeParse({
      fullName: 'Nimal Perera', contactEmail: '', phoneNumber: '', preferredLanguage: 'en',
    }).success).toBe(true);
  });

  it('rejects the same values the server rejects', () => {
    const result = profileSchema.safeParse({
      fullName: 'a', contactEmail: 'not-an-email', phoneNumber: 'abc', preferredLanguage: 'fr',
    });

    expect(issuesFor(result).sort()).toEqual(['contactEmail', 'fullName', 'phoneNumber', 'preferredLanguage']);
  });

  it('limits the full name to 200 characters', () => {
    const result = profileSchema.safeParse({
      fullName: 'a'.repeat(201), contactEmail: '', phoneNumber: '', preferredLanguage: 'en',
    });

    expect(issuesFor(result)).toEqual(['fullName']);
  });
});

describe('passwordSchema', () => {
  const base = { currentPassword: 'Old-Password-1', newPassword: 'New-Password-22', confirmPassword: 'New-Password-22' };

  it('accepts a strong, confirmed, different password', () => {
    expect(passwordSchema.safeParse(base).success).toBe(true);
  });

  it.each(['short1A!', 'alllowercase-123', 'ALLUPPERCASE-123', 'NoNumbersHere!!', 'NoSymbols123456'])(
    'rejects the weak password %s',
    (newPassword) => {
      const result = passwordSchema.safeParse({ ...base, newPassword, confirmPassword: newPassword });
      expect(issuesFor(result)).toContain('newPassword');
    },
  );

  it('requires the confirmation to match and the password to change', () => {
    expect(issuesFor(passwordSchema.safeParse({ ...base, confirmPassword: 'Other-Password-1' })))
      .toEqual(['confirmPassword']);
    expect(issuesFor(passwordSchema.safeParse({
      currentPassword: 'Same-Password-1', newPassword: 'Same-Password-1', confirmPassword: 'Same-Password-1',
    }))).toEqual(['newPassword']);
  });
});

describe('displaySchema', () => {
  it('accepts supported values and rejects unknown ones', () => {
    expect(displaySchema.safeParse({ theme: 'dark', timeZone: 'Asia/Colombo', dateFormat: 'yyyy-MM-dd' }).success)
      .toBe(true);
    expect(issuesFor(displaySchema.safeParse({ theme: 'neon', timeZone: '', dateFormat: 'yyyy' })).sort())
      .toEqual(['dateFormat', 'theme', 'timeZone']);
  });
});
