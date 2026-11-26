import { z } from 'zod';

/**
 * Accepts an email address or an approved identifier. Anything containing "@"
 * must be a valid email. The password is only checked for presence here: the
 * sign-in form must not judge or hint at password rules.
 */
export const loginSchema = z.object({
  identifier: z
    .string()
    .trim()
    .min(1, 'Enter your email address.')
    .max(254, 'That is too long to be an email address.')
    .refine(
      (value) => !value.includes('@') || z.email().safeParse(value).success,
      'Enter a valid email address, like name@example.com.',
    ),
  password: z.string().min(1, 'Enter your password.').max(256, 'That password is too long.'),
});

export type LoginFormValues = z.infer<typeof loginSchema>;
