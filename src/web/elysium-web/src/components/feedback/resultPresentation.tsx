import type { ReactNode } from 'react';

import {
  BlockRounded,
  CheckCircleOutlineRounded,
  ErrorOutlineRounded,
  LockOutlined,
  SearchOffRounded,
  SyncProblemRounded,
} from '@mui/icons-material';

import { ApiError } from '../../api/apiError';
import type { Tone } from '../../theme/tones';

export type ResultKind =
  | 'success'
  | 'unauthorized'
  | 'forbidden'
  | 'not-found'
  | 'conflict'
  | 'invalid-transition'
  | 'error';

export interface ResultPresentation {
  title: string;
  message: string;
  tone: Tone;
  icon: ReactNode;
  /** Whether assistive technology should announce it immediately. */
  urgent: boolean;
}

export const resultPresentation: Record<ResultKind, ResultPresentation> = {
  success: {
    title: 'All done',
    message: 'Your changes were saved.',
    tone: 'mint',
    icon: <CheckCircleOutlineRounded />,
    urgent: false,
  },
  unauthorized: {
    title: 'Your session is not active',
    message:
      'Sign in again to continue. Anything you have typed on this page has been kept.',
    tone: 'gold',
    icon: <LockOutlined />,
    urgent: false,
  },
  forbidden: {
    title: 'Access denied',
    message: 'Your account does not have permission to open this page.',
    tone: 'red',
    icon: <BlockRounded />,
    urgent: true,
  },
  'not-found': {
    // Deliberately says nothing about whether a protected record exists.
    title: 'This page is not available',
    message:
      'It may have moved, been removed, or you may not be able to view it.',
    tone: 'slate',
    icon: <SearchOffRounded />,
    urgent: false,
  },
  conflict: {
    title: 'This changed while you were working',
    message:
      'Someone else updated it first. What you entered has been kept. Review it and try again.',
    tone: 'gold',
    icon: <SyncProblemRounded />,
    urgent: true,
  },
  'invalid-transition': {
    title: 'That step is not available right now',
    message:
      'The request cannot move to that state from where it is. Refresh to see what you can do next.',
    tone: 'gold',
    icon: <ErrorOutlineRounded />,
    urgent: true,
  },
  error: {
    title: 'Something went wrong',
    message: 'We could not load this. Please try again in a moment.',
    tone: 'red',
    icon: <ErrorOutlineRounded />,
    urgent: true,
  },
};

/**
 * Maps an HTTP status to how the interface presents it.
 *  401 never triggers renewal from here: session handling belongs to LEAD-007.
 */
export function resultKindForStatus(status: number): ResultKind {
  switch (status) {
    case 401:
      return 'unauthorized';
    case 403:
      return 'forbidden';
    case 404:
      return 'not-found';
    case 409:
      return 'conflict';
    case 422:
      return 'invalid-transition';
    default:
      return 'error';
  }
}

export function resultKindForError(error: unknown): ResultKind {
  return error instanceof ApiError
    ? resultKindForStatus(error.status)
    : 'error';
}
