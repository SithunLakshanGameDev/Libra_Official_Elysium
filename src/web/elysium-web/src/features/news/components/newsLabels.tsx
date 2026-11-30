import type { ReactNode } from 'react';

import {
  BadgeCheck,
  Handshake,
  NotebookPen,
  ShieldCheck,
  TriangleAlert,
  Undo2,
  Users,
} from 'lucide-react';

import { ICON_SIZE_MD, ICON_STROKE } from '../../../components/icons/iconDefaults';
import type { Tone } from '../../../theme/tones';
import type {
  NewsCategory,
  PublicationState,
  SourceClassification,
} from '../types';

export const categoryMeta: Record<
  NewsCategory,
  { label: string; filterLabel: string; tone: Tone; meaning: string }
> = {
  alert: {
    label: 'Critical alert',
    filterLabel: 'Alerts',
    tone: 'red',
    meaning: 'Safety warnings that may need action right away.',
  },
  update: {
    label: 'Update',
    filterLabel: 'Updates',
    tone: 'gold',
    meaning: 'Changes to shelters, supplies and services.',
  },
  story: {
    label: 'Story',
    filterLabel: 'Stories',
    tone: 'rose',
    meaning: 'People helping people in our communities.',
  },
  elysium: {
    label: 'Elysium',
    filterLabel: 'Elysium',
    tone: 'lavender',
    meaning: 'News from the Elysium team and partners.',
  },
};

export const sourceMeta: Record<
  SourceClassification,
  { label: string; tone: Tone; icon: ReactNode; meaning: string }
> = {
  official: {
    label: 'Official authority',
    tone: 'blue',
    icon: <BadgeCheck size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
    meaning: 'Issued by a government or public authority.',
  },
  partner: {
    label: 'Verified partner',
    tone: 'mint',
    icon: <Handshake size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
    meaning: 'From an organisation Elysium has confirmed and works with.',
  },
  elysium: {
    label: 'Elysium report',
    tone: 'lavender',
    icon: <ShieldCheck size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
    meaning: 'Written or confirmed by the Elysium team.',
  },
  corroborated: {
    label: 'Corroborated report',
    tone: 'slate',
    icon: <Users size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
    meaning: 'Shared by the community and confirmed by more than one source.',
  },
};

export const stateMeta: Record<
  Exclude<PublicationState, 'active'>,
  { label: string; tone: Tone; icon: ReactNode }
> = {
  corrected: {
    label: 'Corrected',
    tone: 'gold',
    icon: <NotebookPen size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
  },
  withdrawn: {
    label: 'Withdrawn',
    tone: 'slate',
    icon: <Undo2 size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
  },
};

export const alertIcon = (
  <TriangleAlert size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />
);
