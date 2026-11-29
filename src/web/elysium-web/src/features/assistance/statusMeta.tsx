import type { ReactNode } from 'react';

import {
  CircleCheck,
  CircleX,
  Hourglass,
  ListChecks,
  UserCheck,
  Ban,
} from 'lucide-react';

import { ICON_SIZE_MD, ICON_STROKE } from '../../components/icons/iconDefaults';
import type { Tone } from '../../theme/tones';
import type { StatusTone } from '../../components/page/StatusBadge';
import type { RequestStatus, RequestUrgency, SpecialNeed } from './types';

export const statusMeta: Record<
  RequestStatus,
  {
    label: string;
    helper: string;
    tone: Tone;
    badgeTone: StatusTone;
    icon: ReactNode;
  }
> = {
  Submitted: {
    label: 'Submitted',
    helper: 'Your request was received.',
    tone: 'blue',
    badgeTone: 'info',
    icon: <Hourglass size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
  },
  UnderReview: {
    label: 'Under review',
    helper: "We're assessing your request.",
    tone: 'gold',
    badgeTone: 'warning',
    icon: <Hourglass size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
  },
  AwaitingHumanDecision: {
    label: 'Under review',
    helper: 'A coordinator is making a decision.',
    tone: 'gold',
    badgeTone: 'warning',
    icon: <Hourglass size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
  },
  Approved: {
    label: 'Verified',
    helper: 'Your request was approved.',
    tone: 'blue',
    badgeTone: 'verified',
    icon: <CircleCheck size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
  },
  Assigned: {
    label: 'Assigned',
    helper: 'A responder has been assigned.',
    tone: 'lavender',
    badgeTone: 'info',
    icon: <UserCheck size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
  },
  InProgress: {
    label: 'In progress',
    helper: 'Support is being delivered.',
    tone: 'blue',
    badgeTone: 'info',
    icon: <ListChecks size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
  },
  Fulfilled: {
    label: 'Completed',
    helper: 'Support has been provided.',
    tone: 'mint',
    badgeTone: 'operational',
    icon: <CircleCheck size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
  },
  Closed: {
    label: 'Completed',
    helper: 'This request is closed.',
    tone: 'mint',
    badgeTone: 'operational',
    icon: <CircleCheck size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
  },
  Rejected: {
    label: 'Not approved',
    helper: 'This request was not approved.',
    tone: 'rose',
    badgeTone: 'critical',
    icon: <Ban size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
  },
  Cancelled: {
    label: 'Cancelled',
    helper: 'This request was cancelled.',
    tone: 'slate',
    badgeTone: 'neutral',
    icon: <CircleX size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
  },
};

export const urgencyMeta: Record<
  RequestUrgency,
  { label: string; description: string }
> = {
  routine: {
    label: 'Routine',
    description: 'I can wait a few days.',
  },
  urgent: {
    label: 'Urgent',
    description: 'I need help within a day.',
  },
  emergency: {
    label: 'Emergency',
    description: 'Someone is in immediate danger.',
  },
};

export const needLabels: Record<SpecialNeed, string> = {
  children: 'Children with me',
  elderly: 'Older adults',
  disability: 'Person with a disability',
  pregnant: 'Pregnant',
  pets: 'Pets',
};
