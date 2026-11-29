import type { ReactNode } from 'react';

import {
  CircleCheck,
  CircleX,
  Hourglass,
  ListChecks,
} from 'lucide-react';

import { ICON_SIZE_MD, ICON_STROKE } from '../../components/icons/iconDefaults';
import type { Tone } from '../../theme/tones';
import type { RequestStatus, RequestUrgency, SpecialNeed } from './types';

export const statusMeta: Record<
  RequestStatus,
  { label: string; helper: string; tone: Tone; icon: ReactNode }
> = {
  in_review: {
    label: 'In Review',
    helper: "We're assessing your request.",
    tone: 'gold',
    icon: <Hourglass size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
  },
  approved: {
    label: 'Approved',
    helper: 'Resources are being prepared.',
    tone: 'blue',
    icon: <CircleCheck size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
  },
  completed: {
    label: 'Completed',
    helper: 'Support has been provided.',
    tone: 'mint',
    icon: <ListChecks size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
  },
  cancelled: {
    label: 'Cancelled',
    helper: 'This request was cancelled.',
    tone: 'slate',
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
