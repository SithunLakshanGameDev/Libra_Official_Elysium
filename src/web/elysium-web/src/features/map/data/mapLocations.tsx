import type { ReactNode } from 'react';

import {
  GroupsOutlined,
  HomeRounded,
  LocalHospitalRounded,
  ViewInArRounded,
} from '@mui/icons-material';

import type { Tone } from '../../../theme/tones';
import type { Availability } from '../../shared/availability';

export type MapKind = 'shelter' | 'medical' | 'resource' | 'volunteer';

export const mapKinds: MapKind[] = [
  'shelter',
  'medical',
  'resource',
  'volunteer',
];

export const kindMeta: Record<
  MapKind,
  {
    label: string;
    plural: string;
    tone: Tone;
    color: string;
    icon: ReactNode;
  }
> = {
  shelter: {
    label: 'Shelter',
    plural: 'Shelters',
    tone: 'blue',
    color: '#4A8AD4',
    icon: <HomeRounded />,
  },
  medical: {
    label: 'Medical',
    plural: 'Medical',
    tone: 'mint',
    color: '#1EA064',
    icon: <LocalHospitalRounded />,
  },
  resource: {
    label: 'Resource hub',
    plural: 'Resources',
    tone: 'lavender',
    color: '#7C5CE6',
    icon: <ViewInArRounded />,
  },
  volunteer: {
    label: 'Volunteer point',
    plural: 'Volunteers',
    tone: 'gold',
    color: '#C98A2B',
    icon: <GroupsOutlined />,
  },
};

export interface MapLocation {
  id: string;
  name: string;
  kind: MapKind;
  district: string;
  distanceKm: number;
  /** Position on the illustrated map, in percent. Replace with lat/lng for a real map. */
  left: number;
  top: number;
  availability: Availability;
  detail: string;
  hours: string;
}

export const mapLocations: MapLocation[] = [
  {
    id: 'kandy-central-college',
    name: 'Kandy Central College',
    kind: 'shelter',
    district: 'Kandy',
    distanceKm: 2.1,
    left: 29,
    top: 53,
    availability: 'open',
    detail: 'Accepting families. Bring ID if you can; it is not required to enter.',
    hours: 'Open 24 hours',
  },
  {
    id: 'peradeniya-hall',
    name: 'Peradeniya Community Hall',
    kind: 'shelter',
    district: 'Kandy',
    distanceKm: 3.8,
    left: 16,
    top: 30,
    availability: 'limited',
    detail: 'Nearly full. Priority for families with young children.',
    hours: 'Open 24 hours',
  },
  {
    id: 'katugastota-centre',
    name: 'Katugastota Relief Centre',
    kind: 'shelter',
    district: 'Kandy',
    distanceKm: 5.6,
    left: 53,
    top: 74,
    availability: 'full',
    detail: 'At capacity. Staff can direct you to the nearest open shelter.',
    hours: 'Open 24 hours',
  },
  {
    id: 'district-general-hospital',
    name: 'District General Hospital',
    kind: 'medical',
    district: 'Kandy',
    distanceKm: 3.4,
    left: 40,
    top: 20,
    availability: 'open',
    detail: 'Emergency and outpatient care available.',
    hours: 'Open 24 hours',
  },
  {
    id: 'mobile-medical-matale-road',
    name: 'Mobile Medical Unit, Matale Road',
    kind: 'medical',
    district: 'Kandy',
    distanceKm: 6.2,
    left: 58,
    top: 62,
    availability: 'limited',
    detail: 'First aid, dressings and prescription refills. Short queues expected.',
    hours: '8:00 am to 6:00 pm',
  },
  {
    id: 'community-resource-hub',
    name: 'Community Resource Hub',
    kind: 'resource',
    district: 'Kandy',
    distanceKm: 4.2,
    left: 68,
    top: 66,
    availability: 'open',
    detail: 'Food, water, hygiene kits and blankets are being distributed.',
    hours: '7:00 am to 7:00 pm',
  },
  {
    id: 'water-distribution-centre',
    name: 'Water Distribution Centre',
    kind: 'resource',
    district: 'Matale',
    distanceKm: 9.5,
    left: 82,
    top: 18,
    availability: 'open',
    detail: 'Bring clean containers. Limit of 20 litres per household.',
    hours: '6:00 am to 6:00 pm',
  },
  {
    id: 'food-point-gampola',
    name: 'Food Distribution Point',
    kind: 'resource',
    district: 'Kandy',
    distanceKm: 7.4,
    left: 12,
    top: 80,
    availability: 'closed',
    detail: 'Reopens tomorrow morning with a new delivery.',
    hours: 'Reopens 7:00 am',
  },
  {
    id: 'volunteer-desk-kandy',
    name: 'Volunteer Coordination Desk',
    kind: 'volunteer',
    district: 'Kandy',
    distanceKm: 1.6,
    left: 36,
    top: 68,
    availability: 'open',
    detail: 'Register for tasks such as packing, driving and welfare checks.',
    hours: '8:00 am to 5:00 pm',
  },
  {
    id: 'volunteer-staging-peradeniya',
    name: 'Volunteer Staging, Peradeniya',
    kind: 'volunteer',
    district: 'Kandy',
    distanceKm: 4.9,
    left: 24,
    top: 42,
    availability: 'open',
    detail: 'Teams gather here at 8:00 am for the day’s deliveries.',
    hours: '7:30 am to 4:00 pm',
  },
];
