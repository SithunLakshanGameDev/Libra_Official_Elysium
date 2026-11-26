import type { ReactNode } from 'react';

import {
  DirectionsBusFilledOutlined,
  GridViewRounded,
  HomeOutlined,
  MedicalServicesOutlined,
  ShoppingBasketOutlined,
  WaterDropOutlined,
} from '@mui/icons-material';

import type { Tone } from '../../theme/tones';

export type HelpCategoryId =
  | 'food'
  | 'water'
  | 'medical'
  | 'shelter'
  | 'transport'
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
    icon: <ShoppingBasketOutlined />,
    tone: 'rose',
  },
  {
    id: 'shelter',
    label: 'Shelter',
    description: 'A safe place to stay',
    icon: <HomeOutlined />,
    tone: 'blue',
  },
  {
    id: 'medical',
    label: 'Medical Support',
    description: 'Care, medicine, first aid',
    icon: <MedicalServicesOutlined />,
    tone: 'mint',
  },
  {
    id: 'transport',
    label: 'Transportation',
    description: 'Help getting somewhere safe',
    icon: <DirectionsBusFilledOutlined />,
    tone: 'lavender',
  },
  {
    id: 'water',
    label: 'Clean Water',
    description: 'Drinking and household water',
    icon: <WaterDropOutlined />,
    tone: 'blue',
  },
  {
    id: 'other',
    label: 'Other',
    description: 'Something not listed here',
    icon: <GridViewRounded />,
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
