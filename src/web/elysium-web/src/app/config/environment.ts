import { z } from 'zod';

const booleanStringSchema = z
  .enum(['true', 'false'])
  .transform((value) => value === 'true');

const environmentSchema = z.object({
  VITE_APP_NAME: z
    .string()
    .trim()
    .min(1)
    .default('Libra Official Elysium'),

  VITE_APP_ENVIRONMENT: z
    .enum(['development', 'test', 'production'])
    .default('development'),

  VITE_GATEWAY_BASE_URL: z
    .string()
    .trim()
    .min(1)
    .default('/api'),

  VITE_API_TIMEOUT_MS: z.coerce
    .number()
    .int()
    .positive()
    .default(15000),

  VITE_ENABLE_MOCKS: booleanStringSchema.default(false),
});

const parsedEnvironment = environmentSchema.safeParse(
  import.meta.env,
);

if (!parsedEnvironment.success) {
  console.error(
    'Invalid frontend environment configuration.',
    parsedEnvironment.error.flatten().fieldErrors,
  );

  throw new Error(
    'Invalid frontend environment configuration.',
  );
}

export const environment = {
  appName: parsedEnvironment.data.VITE_APP_NAME,
  appEnvironment:
    parsedEnvironment.data.VITE_APP_ENVIRONMENT,
  gatewayBaseUrl:
    parsedEnvironment.data.VITE_GATEWAY_BASE_URL,
  apiTimeoutMs:
    parsedEnvironment.data.VITE_API_TIMEOUT_MS,
  enableMocks:
    parsedEnvironment.data.VITE_ENABLE_MOCKS,
} as const;