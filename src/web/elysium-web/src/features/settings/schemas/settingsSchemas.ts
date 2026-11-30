import { z } from 'zod';

/**
 * Mirrors the Identity service rules in
 * Elysium.Identity.Application/Features/Settings/SettingsRules.cs and SettingsValidators.cs.
 * Change both together.
 */
export const settingsRules = {
  fullNameMin: 2,
  fullNameMax: 200,
  emailMax: 256,
  phoneMax: 20,
  phonePattern: /^\+?[0-9][0-9 ()-]{6,19}$/,
  passwordMin: 12,
  passwordMax: 128,
  languages: ['en', 'si', 'ta'] as const,
  themes: ['light', 'dark', 'system'] as const,
  dateFormats: ['d MMM yyyy', 'yyyy-MM-dd', 'dd/MM/yyyy', 'MM/dd/yyyy'] as const,
};

export const languageLabels: Record<(typeof settingsRules.languages)[number], string> = {
  en: 'English',
  si: 'සිංහල (Sinhala)',
  ta: 'தமிழ் (Tamil)',
};

export const timeZoneOptions = [
  'Asia/Colombo',
  'UTC',
  'Asia/Kolkata',
  'Asia/Dubai',
  'Asia/Singapore',
  'Europe/London',
  'Australia/Sydney',
  'America/New_York',
] as const;

const optionalText = (max: number, message: string) =>
  z.string().trim().max(max, message);

export const profileSchema = z.object({
  fullName: z
    .string()
    .trim()
    .min(1, 'Full name is required.')
    .min(settingsRules.fullNameMin, `Full name must be at least ${settingsRules.fullNameMin} characters.`)
    .max(settingsRules.fullNameMax, `Full name must be ${settingsRules.fullNameMax} characters or fewer.`),
  contactEmail: optionalText(
    settingsRules.emailMax,
    `Contact email must be ${settingsRules.emailMax} characters or fewer.`,
  ).refine((value) => value === '' || z.email().safeParse(value).success, 'Enter a valid contact email address.'),
  phoneNumber: optionalText(
    settingsRules.phoneMax,
    `Phone number must be ${settingsRules.phoneMax} characters or fewer.`,
  ).refine(
    (value) => value === '' || settingsRules.phonePattern.test(value),
    'Enter a valid phone number, for example +94 77 123 4567.',
  ),
  preferredLanguage: z.enum(settingsRules.languages, 'Choose a supported language.'),
});

export type ProfileFormValues = z.infer<typeof profileSchema>;

export const passwordSchema = z
  .object({
    currentPassword: z
      .string()
      .min(1, 'Current password is required.')
      .max(settingsRules.passwordMax, `Password must be ${settingsRules.passwordMax} characters or fewer.`),
    newPassword: z
      .string()
      .min(1, 'New password is required.')
      .min(settingsRules.passwordMin, `New password must be at least ${settingsRules.passwordMin} characters.`)
      .max(settingsRules.passwordMax, `New password must be ${settingsRules.passwordMax} characters or fewer.`)
      .regex(/[A-Z]/, 'New password needs an uppercase letter.')
      .regex(/[a-z]/, 'New password needs a lowercase letter.')
      .regex(/[0-9]/, 'New password needs a number.')
      .regex(/[^A-Za-z0-9]/, 'New password needs a symbol.'),
    confirmPassword: z.string(),
  })
  .refine((values) => values.newPassword !== values.currentPassword, {
    path: ['newPassword'],
    message: 'New password must be different from the current password.',
  })
  .refine((values) => values.confirmPassword === values.newPassword, {
    path: ['confirmPassword'],
    message: 'The passwords do not match.',
  });

export type PasswordFormValues = z.infer<typeof passwordSchema>;

export const displaySchema = z.object({
  theme: z.enum(settingsRules.themes, 'Choose light, dark or system.'),
  timeZone: z.string().min(1, 'Time zone is required.').max(64),
  dateFormat: z.enum(settingsRules.dateFormats, 'Choose a supported date format.'),
});

export type DisplayFormValues = z.infer<typeof displaySchema>;
