import axios, {
  AxiosError,
  type AxiosInstance,
  type AxiosRequestConfig,
} from 'axios';

import { environment } from '../app/config/environment';
import { IdentitySession } from '../features/identity/IdentitySession';
import { ApiError } from './apiError';
import { apiEndpoints } from './apiEndpoints';
import type {
  ApiRequestOptions,
  ProblemDetails,
} from './apiTypes';

function isProblemDetails(value: unknown): value is ProblemDetails {
  if (typeof value !== 'object' || value === null) {
    return false;
  }

  const candidate = value as Partial<ProblemDetails>;

  return (
    typeof candidate.title === 'string' &&
    typeof candidate.status === 'number'
  );
}

function createFallbackProblem(
  status: number,
  detail: string,
): ProblemDetails {
  return {
    title:
      status === 0
        ? 'Unable to reach the service'
        : 'The request could not be completed',
    status,
    detail,
  };
}

function convertAxiosError(error: AxiosError): ApiError {
  const status = error.response?.status ?? 0;
  const responseData = error.response?.data;

  const problem = isProblemDetails(responseData)
    ? responseData
    : createFallbackProblem(
        status,
        error.message || 'An unexpected network error occurred.',
      );

  const correlationHeader =
    error.response?.headers['x-correlation-id'];

  const correlationId =
    typeof correlationHeader === 'string'
      ? correlationHeader
      : undefined;

  return new ApiError({
    status,
    problem,
    correlationId,
    isNetworkError: !error.response,
  });
}

const anonymousIdentityPaths = [
  '/identity/auth/login',
  '/identity/auth/refresh',
  '/identity/auth/logout',
];

class ApiClient {
  private readonly client: AxiosInstance;
  private accessTokenProvider: (() => Promise<string | null>) | null = null;

  public constructor() {
    this.client = axios.create({
      baseURL: environment.gatewayBaseUrl,
      timeout: environment.apiTimeoutMs,
      withCredentials: true,
      headers: {
        Accept: 'application/json',
      },
    });

    this.client.interceptors.request.use(async (config) => {
      const requestUrl = config.url ?? '';
      const skipAuth = anonymousIdentityPaths.some((path) =>
        requestUrl.includes(path),
      );

      if (skipAuth || config.headers?.Authorization || !this.accessTokenProvider) {
        return config;
      }

      const token = await this.accessTokenProvider();
      if (token) {
        config.headers = config.headers ?? {};
        config.headers.Authorization = `Bearer ${token}`;
      }

      return config;
    });

    this.client.interceptors.response.use(
      (response) => response,
      (error: unknown) => {
        if (axios.isAxiosError(error)) {
          return Promise.reject(convertAxiosError(error));
        }

        return Promise.reject(error);
      },
    );
  }

  public async get<TResponse>(
    path: string,
    options: ApiRequestOptions = {},
  ): Promise<TResponse> {
    const response = await this.client.get<TResponse>(path, {
      signal: options.signal,
      headers: options.headers,
    });

    return response.data;
  }

  public async post<TRequest, TResponse>(
    path: string,
    body: TRequest,
    options: ApiRequestOptions = {},
  ): Promise<TResponse> {
    const response = await this.client.post<TResponse>(
      path,
      body,
      this.createConfig(options),
    );

    return response.data;
  }

  public async put<TRequest, TResponse>(
    path: string,
    body: TRequest,
    options: ApiRequestOptions = {},
  ): Promise<TResponse> {
    const response = await this.client.put<TResponse>(
      path,
      body,
      this.createConfig(options),
    );

    return response.data;
  }

  public async patch<TRequest, TResponse>(
    path: string,
    body: TRequest,
    options: ApiRequestOptions = {},
  ): Promise<TResponse> {
    const response = await this.client.patch<TResponse>(
      path,
      body,
      this.createConfig(options),
    );

    return response.data;
  }

  public async delete<TResponse>(
    path: string,
    options: ApiRequestOptions = {},
  ): Promise<TResponse> {
    const response = await this.client.delete<TResponse>(
      path,
      this.createConfig(options),
    );

    return response.data;
  }

  public bindAccessToken(provider: () => Promise<string | null>) {
    this.accessTokenProvider = provider;
  }

  private createConfig(
    options: ApiRequestOptions,
  ): AxiosRequestConfig {
    return {
      signal: options.signal,
      headers: options.headers,
    };
  }
}

export const apiClient = new ApiClient();

/** In-memory citizen session used by the header account control. */
export const identitySession = new IdentitySession({
  login: (email, password) =>
    apiClient.post(apiEndpoints.identity.login, { email, password }),
  profile: (accessToken) =>
    apiClient.get(apiEndpoints.identity.session, {
      headers: { Authorization: `Bearer ${accessToken}` },
    }),
  refresh: (refreshToken) =>
    apiClient.post(apiEndpoints.identity.refresh, { refreshToken }),
  logout: async (refreshToken) => {
    await apiClient.post(apiEndpoints.identity.logout, { refreshToken });
  },
});

apiClient.bindAccessToken(() => identitySession.accessToken());
