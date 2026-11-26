import type { ProblemDetails } from './apiTypes';

export class ApiError extends Error {
  public readonly status: number;
  public readonly problem: ProblemDetails;
  public readonly correlationId?: string;
  public readonly isNetworkError: boolean;

  public constructor(options: {
    status: number;
    problem: ProblemDetails;
    correlationId?: string;
    isNetworkError?: boolean;
  }) {
    super(options.problem.detail ?? options.problem.title);

    this.name = 'ApiError';
    this.status = options.status;
    this.problem = options.problem;
    this.correlationId = options.correlationId;
    this.isNetworkError = options.isNetworkError ?? false;
  }
}