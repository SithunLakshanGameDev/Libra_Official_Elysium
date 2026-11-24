import type { Tone } from '../../../theme/tones';
import type { NewsCategory } from '../types';

export const categoryMeta: Record<
  NewsCategory,
  { label: string; filterLabel: string; tone: Tone; meaning: string }
> = {
  alert: {
    label: 'Critical',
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
