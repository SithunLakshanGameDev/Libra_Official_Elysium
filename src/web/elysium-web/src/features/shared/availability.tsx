import type { ReactNode } from 'react';

import {
  BlockRounded,
  CheckCircleOutlineRounded,
  ErrorOutlineRounded,
  HelpOutlineRounded,
  RemoveCircleOutlineRounded,
} from '@mui/icons-material';

import type { Tone } from '../../theme/tones';

export type Availability =
  | 'open'
  | 'limited'
  | 'full'
  | 'closed'
  | 'unknown';

export const availabilityMeta: Record<
  Availability,
  { label: string; tone: Tone; icon: ReactNode }
> = {
  open: {
    label: 'Open',
    tone: 'mint',
    icon: <CheckCircleOutlineRounded />,
  },
  limited: {
    label: 'Limited',
    tone: 'gold',
    icon: <ErrorOutlineRounded />,
  },
  full: {
    label: 'Full',
    tone: 'red',
    icon: <RemoveCircleOutlineRounded />,
  },
  closed: {
    label: 'Closed',
    tone: 'slate',
    icon: <BlockRounded />,
  },
  unknown: {
    label: 'Unknown',
    tone: 'slate',
    icon: <HelpOutlineRounded />,
  },
};

/** Plain-language meaning of each state, shown in the availability guides. */
export const availabilityMeaning: Record<Availability, string> = {
  open: 'Open and able to help now.',
  limited: 'Open, but supplies or space are running low.',
  full: 'Open, but not accepting more people right now.',
  closed: 'Not open at the moment. Check the hours.',
  unknown: 'We could not confirm the current state. Contact the location first.',
};

/** Display order when sorting by how likely a place is to help right now. */
export const availabilityRank: Record<Availability, number> = {
  open: 0,
  limited: 1,
  unknown: 2,
  full: 3,
  closed: 4,
};
