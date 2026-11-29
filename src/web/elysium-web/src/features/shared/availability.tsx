import type { ReactNode } from 'react';

import {
  Ban,
  CircleAlert,
  CircleCheck,
  CircleHelp,
  CircleMinus,
} from 'lucide-react';

import { ICON_SIZE_MD, ICON_STROKE } from '../../components/icons/iconDefaults';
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
    icon: <CircleCheck size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
  },
  limited: {
    label: 'Limited',
    tone: 'gold',
    icon: <CircleAlert size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
  },
  full: {
    label: 'Full',
    tone: 'red',
    icon: <CircleMinus size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
  },
  closed: {
    label: 'Closed',
    tone: 'slate',
    icon: <Ban size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
  },
  unknown: {
    label: 'Unknown',
    tone: 'slate',
    icon: <CircleHelp size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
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
