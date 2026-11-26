import axios, {
  AxiosError,
  type AxiosInstance,
  type AxiosRequestConfig,
  type InternalAxiosRequestConfig,
} from 'axios';

import { authStorage } from '../auth/authStorage';
import { refreshSessionOnce } from '../auth/sessionRefresh';
import { environment } from '../app/config/environment';
import { ApiError } from './apiError';
import type {
  ApiRequestOptions,
  ProblemDetails,
} from './apiTypes';

declare module 'axios' {
  interface AxiosRequestConfig {
    skipAuthRefresh?: boolean;
    idempotent?: boolean;
    /** Internal: this request has already been replayed once after a renewal. */
    retriedAfterRefresh?: boolean;
  }
}

const safeMethods = new Set(['get', 'head', 'options']);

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

class ApiClient {
  private readonly client: AxiosInstance;

  public constructor() {
    this.client = axios.create({
      baseURL: environment.gatewayBaseUrl,
      timeout: environment.apiTimeoutMs,
      withCredentials: true,
      headers: {
        Accept: 'application/json',
      },
    });

    // The access token comes from memory on every request. It is never logged.
    this.client.interceptors.request.use(
      (config: InternalAxiosRequestConfig) => {
        const token = authStorage.getAccessToken();

        if (token && !config.skipAuthRefresh) {
          config.headers.set('Authorization', `Bearer ${token}`);
        }

        return config;
      },
    );

    this.client.interceptors.response.use(
      (response) => response,
      async (error: unknown) => {
        if (!axios.isAxiosError(error)) {
          return Promise.reject(error);
        }

        const config = error.config;

        // One controlled renewal for a 401 on an ordinary protected request.
        // Never for identity calls, never twice for the same request, and never
        // for 403, 409 or 422, which are answers rather than expired sessions.
        if (
          error.response?.status === 401 &&
          config &&
          !config.skipAuthRefresh &&
          !config.retriedAfterRefresh
        ) {
          const renewed = await refreshSessionOnce();

          const replayable =
            safeMethods.has((config.method ?? 'get').toLowerCase()) ||
            config.idempotent === true;

          // Mutations are not replayed unless the endpoint is approved as
          // idempotent. The session is renewed, so the person can simply retry.
          if (renewed && replayable) {
            config.retriedAfterRefresh = true;

            return this.client.request(config);
          }
        }

        return Promise.reject(convertAxiosError(error));
      },
    );
  }

  public async get<TResponse>(
    path: string,
    options: ApiRequestOptions = {},
  ): Promise<TResponse> {
    const response = await this.client.get<TResponse>(
      path,
      this.createConfig(options),
    );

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

  private createConfig(
    options: ApiRequestOptions,
  ): AxiosRequestConfig {
    return {
      signal: options.signal,
      headers: options.headers,
      skipAuthRefresh: options.skipAuthRefresh,
      idempotent: options.idempotent,
    };
  }
}

export const apiClient = new ApiClient();