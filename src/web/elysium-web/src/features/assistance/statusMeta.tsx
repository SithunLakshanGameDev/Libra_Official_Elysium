import type { ReactNode } from 'react';

import {
  CancelOutlined,
  CheckCircleOutlineRounded,
  HourglassTopRounded,
  TaskAltRounded,
} from '@mui/icons-material';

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
    icon: <HourglassTopRounded />,
  },
  approved: {
    label: 'Approved',
    helper: 'Resources are being prepared.',
    tone: 'blue',
    icon: <CheckCircleOutlineRounded />,
  },
  completed: {
    label: 'Completed',
    helper: 'Support has been provided.',
    tone: 'mint',
    icon: <TaskAltRounded />,
  },
  cancelled: {
    label: 'Cancelled',
    helper: 'This request was cancelled.',
    tone: 'slate',
    icon: <CancelOutlined />,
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
