import { z } from 'zod';

/**
 * Validation for step 2 of the request form. Messages are written to be read aloud
 * by a screen reader and to tell the person how to fix the problem.
 */
const detailsSchema = z.object({
  description: z
    .string()
    .trim()
    .min(10, 'Please tell us a little more (at least 10 characters).')
    .max(600, 'Please keep this under 600 characters.'),

  people: z
    .string()
    .trim()
    .regex(/^\d+$/, 'Enter a whole number.')
    .refine(
      (value) => Number(value) >= 1 && Number(value) <= 500,
      'Enter a number between 1 and 500.',
    ),

  district: z.string().min(1, 'Choose your district.'),

  locationNote: z
    .string()
    .trim()
    .max(200, 'Please keep this under 200 characters.'),

  phone: z
    .string()
    .trim()
    .regex(
      /^\+?[\d\s-]{7,16}$/,
      'Enter a phone number we can reach you on.',
    ),
});

export type DetailsFields = z.input<typeof detailsSchema>;

export function validateDetails(
  values: DetailsFields,
): Record<string, string> {
  const result = detailsSchema.safeParse(values);

  if (result.success) {
    return {};
  }

  const errors: Record<string, string> = {};

  for (const issue of result.error.issues) {
    const field = String(issue.path[0]);

    if (!errors[field]) {
      errors[field] = issue.message;
    }
  }

  return errors;
}
