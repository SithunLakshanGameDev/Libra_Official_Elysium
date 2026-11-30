import type { ReactNode } from 'react';

import {
  Bus,
  Droplets,
  Grid2x2,
  Home,
  Shirt,
  ShoppingBasket,
  Stethoscope,
} from 'lucide-react';

import { ICON_SIZE_MD, ICON_STROKE } from '../../components/icons/iconDefaults';
import type { Tone } from '../../theme/tones';

export type HelpCategoryId =
  | 'food'
  | 'water'
  | 'medical'
  | 'shelter'
  | 'transport'
  | 'clothing'
  | 'other';

export interface HelpCategory {
  id: HelpCategoryId;
  label: string;
  description: string;
  icon: ReactNode;
  tone: Tone;
}

/** One list of support categories shared by requests, resources and the map filters. */
export const helpCategories: HelpCategory[] = [
  {
    id: 'food',
    label: 'Food & Essentials',
    description: 'Meals, groceries, hygiene items',
    icon: <ShoppingBasket size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
    tone: 'rose',
  },
  {
    id: 'shelter',
    label: 'Shelter',
    description: 'A safe place to stay',
    icon: <Home size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
    tone: 'blue',
  },
  {
    id: 'medical',
    label: 'Medical Support',
    description: 'Care, medicine, first aid',
    icon: <Stethoscope size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
    tone: 'mint',
  },
  {
    id: 'transport',
    label: 'Transportation',
    description: 'Help getting somewhere safe',
    icon: <Bus size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
    tone: 'lavender',
  },
  {
    id: 'water',
    label: 'Clean Water',
    description: 'Drinking and household water',
    icon: <Droplets size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
    tone: 'blue',
  },
  {
    id: 'clothing',
    label: 'Clothing',
    description: 'Clothes, shoes, blankets',
    icon: <Shirt size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
    tone: 'lavender',
  },
  {
    id: 'other',
    label: 'Other',
    description: 'Something not listed here',
    icon: <Grid2x2 size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
    tone: 'slate',
  },
];

export const helpCategoryById = Object.fromEntries(
  helpCategories.map((category) => [category.id, category]),
) as Record<HelpCategoryId, HelpCategory>;

export const districts = [
  'Badulla',
  'Colombo',
  'Galle',
  'Gampaha',
  'Kalutara',
  'Kandy',
  'Kegalle',
  'Kurunegala',
  'Matale',
  'Matara',
  'Nuwara Eliya',
  'Ratnapura',
] as const;
