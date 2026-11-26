import { z } from 'zod';

/**
 * Shown to the person and checked on submit. TEMPORARY: the Identity Service
 * owns the real password policy and will reject what it does not accept.
 */
export const passwordRules = [
  {
    id: 'length',
    label: 'At least 10 characters',
    test: (value: string) => value.length >= 10,
  },
  {
    id: 'case',
    label: 'Both upper and lower case letters',
    test: (value: string) => /[a-z]/.test(value) && /[A-Z]/.test(value),
  },
  {
    id: 'number',
    label: 'At least one number',
    test: (value: string) => /\d/.test(value),
  },
] as const;

export const signupSchema = z
  .object({
    displayName: z
      .string()
      .trim()
      .min(2, 'Enter the name you would like us to use (at least 2 characters).')
      .max(80, 'Please use 80 characters or fewer.'),
    email: z
      .string()
      .trim()
      .min(1, 'Enter your email address.')
      .pipe(z.email('Enter a valid email address, like name@example.com.')),
    password: z
      .string()
      .min(1, 'Create a password.')
      .refine(
        (value) => passwordRules.every((rule) => rule.test(value)),
        'Your password does not meet all the requirements below.',
      ),
    confirmPassword: z.string().min(1, 'Type your password again to confirm it.'),
    acceptedTerms: z.boolean().refine((value) => value, {
      message: 'Please agree to the Terms and Privacy Notice to continue.',
    }),
  })
  .refine((values) => values.password === values.confirmPassword, {
    path: ['confirmPassword'],
    message: 'The two passwords do not match.',
  });

export type SignupFormValues = z.infer<typeof signupSchema>;
