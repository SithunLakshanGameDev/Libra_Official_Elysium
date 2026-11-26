import type { ReactNode } from 'react';

import {
  EditNoteRounded,
  GppGoodOutlined,
  GroupsOutlined,
  HandshakeOutlined,
  ReportProblemRounded,
  UndoRounded,
  VerifiedOutlined,
} from '@mui/icons-material';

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
    icon: <VerifiedOutlined />,
    meaning: 'Issued by a government or public authority.',
  },
  partner: {
    label: 'Verified partner',
    tone: 'mint',
    icon: <HandshakeOutlined />,
    meaning: 'From an organisation Elysium has confirmed and works with.',
  },
  elysium: {
    label: 'Elysium report',
    tone: 'lavender',
    icon: <GppGoodOutlined />,
    meaning: 'Written or confirmed by the Elysium team.',
  },
  corroborated: {
    label: 'Corroborated report',
    tone: 'slate',
    icon: <GroupsOutlined />,
    meaning: 'Shared by the community and confirmed by more than one source.',
  },
};

export const stateMeta: Record<
  Exclude<PublicationState, 'active'>,
  { label: string; tone: Tone; icon: ReactNode }
> = {
  corrected: { label: 'Corrected', tone: 'gold', icon: <EditNoteRounded /> },
  withdrawn: { label: 'Withdrawn', tone: 'slate', icon: <UndoRounded /> },
};

export const alertIcon = <ReportProblemRounded />;
