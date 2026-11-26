export interface ProblemDetails {
  type?: string;
  title: string;
  status: number;
  detail?: string;
  instance?: string;
  traceId?: string;
  errors?: Record<string, string[]>;
}

export interface PagedResponse<TItem> {
  items: TItem[];
  page: number;
  pageSize: number;
  totalItems: number;
  totalPages: number;
}

export interface ApiRequestOptions {
  signal?: AbortSignal;
  headers?: Record<string, string>;
  /**
   * Set on the identity calls themselves (login, refresh, logout) so a 401 from
   * them is never answered with another refresh.
   */
  skipAuthRefresh?: boolean;
  /**
   * Allows a mutation to be replayed after a session renewal. Only set it for
   * endpoints with approved idempotency behaviour.
   */
  idempotent?: boolean;
}