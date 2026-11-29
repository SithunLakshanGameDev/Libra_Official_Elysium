import type { ReactNode } from 'react';

import { Boxes, Home, Hospital, Users } from 'lucide-react';

import { ICON_SIZE_MD, ICON_STROKE } from '../../../components/icons/iconDefaults';

import type { Tone } from '../../../theme/tones';
import type { Availability } from '../../shared/availability';
import { KANDY_FALLBACK, type LatLng } from '../geo';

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
    color: '#2a6f97',
    icon: <Home size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
  },
  medical: {
    label: 'Medical',
    plural: 'Medical',
    tone: 'mint',
    color: '#01497c',
    icon: <Hospital size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
  },
  resource: {
    label: 'Resource hub',
    plural: 'Resources',
    tone: 'lavender',
    color: '#468faf',
    icon: <Boxes size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
  },
  volunteer: {
    label: 'Volunteer point',
    plural: 'Volunteers',
    tone: 'gold',
    color: '#f48c06',
    icon: <Users size={ICON_SIZE_MD} strokeWidth={ICON_STROKE} aria-hidden="true" />,
  },
};

/** GIS category colours used by Situation Overview legend and filters. */
export const mapCategoryColors = {
  affected: '#d00000',
  shelter: '#2a6f97',
  medical: '#01497c',
  resource: '#468faf',
  request: '#f48c06',
} as const;

interface MapLocationTemplate {
  id: string;
  name: string;
  kind: MapKind;
  offsetLatitude: number;
  offsetLongitude: number;
  availability: Availability;
  detail: string;
  hours: string;
}

export interface MapLocation {
  id: string;
  name: string;
  kind: MapKind;
  district: string;
  latitude: number;
  longitude: number;
  availability: Availability;
  detail: string;
  hours: string;
}

export interface MapLocationWithDistance extends MapLocation {
  distanceKm: number;
}

/** Offsets relative to the layout reference origin (former Kandy centre). */
function offsetFromReference(latitude: number, longitude: number) {
  return {
    offsetLatitude: latitude - KANDY_FALLBACK.latitude,
    offsetLongitude: longitude - KANDY_FALLBACK.longitude,
  };
}

/** Digana / Kundasale corridor offsets — sample affected area for the demo. */
const affectedAreaOffsetPolygon: [number, number][] = [
  [7.305, 80.668],
  [7.318, 80.692],
  [7.302, 80.718],
  [7.278, 80.712],
  [7.272, 80.685],
  [7.286, 80.662],
].map(([latitude, longitude]) => [
  latitude - KANDY_FALLBACK.latitude,
  longitude - KANDY_FALLBACK.longitude,
]);

const mapLocationTemplates: MapLocationTemplate[] = [
  {
    id: 'kandy-central-college',
    name: 'Kandy Central College',
    kind: 'shelter',
    ...offsetFromReference(7.293, 80.635),
    availability: 'open',
    detail: 'Accepting families. Bring ID if you can; it is not required to enter.',
    hours: 'Open 24 hours',
  },
  {
    id: 'peradeniya-hall',
    name: 'Peradeniya Community Hall',
    kind: 'shelter',
    ...offsetFromReference(7.26, 80.597),
    availability: 'limited',
    detail: 'Nearly full. Priority for families with young children.',
    hours: 'Open 24 hours',
  },
  {
    id: 'katugastota-centre',
    name: 'Katugastota Relief Centre',
    kind: 'shelter',
    ...offsetFromReference(7.324, 80.622),
    availability: 'full',
    detail: 'At capacity. Staff can direct you to the nearest open shelter.',
    hours: 'Open 24 hours',
  },
  {
    id: 'district-general-hospital',
    name: 'District General Hospital',
    kind: 'medical',
    ...offsetFromReference(7.291, 80.635),
    availability: 'open',
    detail: 'Emergency and outpatient care available.',
    hours: 'Open 24 hours',
  },
  {
    id: 'mobile-medical-matale-road',
    name: 'Mobile Medical Unit, Matale Road',
    kind: 'medical',
    ...offsetFromReference(7.312, 80.635),
    availability: 'limited',
    detail: 'First aid, dressings and prescription refills. Short queues expected.',
    hours: '8:00 am to 6:00 pm',
  },
  {
    id: 'community-resource-hub',
    name: 'Community Resource Hub',
    kind: 'resource',
    ...offsetFromReference(7.294, 80.695),
    availability: 'open',
    detail: 'Food, water, hygiene kits and blankets are being distributed.',
    hours: '7:00 am to 7:00 pm',
  },
  {
    id: 'water-distribution-centre',
    name: 'Water Distribution Centre',
    kind: 'resource',
    ...offsetFromReference(7.467, 80.623),
    availability: 'open',
    detail: 'Bring clean containers. Limit of 20 litres per household.',
    hours: '6:00 am to 6:00 pm',
  },
  {
    id: 'food-point-gampola',
    name: 'Food Distribution Point',
    kind: 'resource',
    ...offsetFromReference(7.165, 80.577),
    availability: 'closed',
    detail: 'Reopens tomorrow morning with a new delivery.',
    hours: 'Reopens 7:00 am',
  },
  {
    id: 'volunteer-desk-kandy',
    name: 'Volunteer Coordination Desk',
    kind: 'volunteer',
    ...offsetFromReference(7.294, 80.64),
    availability: 'open',
    detail: 'Register for tasks such as packing, driving and welfare checks.',
    hours: '8:00 am to 5:00 pm',
  },
  {
    id: 'volunteer-staging-peradeniya',
    name: 'Volunteer Staging, Peradeniya',
    kind: 'volunteer',
    ...offsetFromReference(7.266, 80.593),
    availability: 'open',
    detail: 'Teams gather here at 8:00 am for the day’s deliveries.',
    hours: '7:30 am to 4:00 pm',
  },
];

export interface ResolvedMapScene {
  locations: MapLocation[];
  affectedAreaPolygon: [number, number][];
}

/** Place demo facilities around the user's position, preserving relative layout. */
export function resolveMapLocations(origin: LatLng): ResolvedMapScene {
  return {
    locations: mapLocationTemplates.map((template) => ({
      id: template.id,
      name: template.name,
      kind: template.kind,
      district: 'Nearby',
      latitude: origin.latitude + template.offsetLatitude,
      longitude: origin.longitude + template.offsetLongitude,
      availability: template.availability,
      detail: template.detail,
      hours: template.hours,
    })),
    affectedAreaPolygon: affectedAreaOffsetPolygon.map(
      ([offsetLatitude, offsetLongitude]) =>
        [
          origin.latitude + offsetLatitude,
          origin.longitude + offsetLongitude,
        ] as [number, number],
    ),
  };
}

/** Template count for filter chips (independent of origin). */
export const mapLocationCount = mapLocationTemplates.length;

export function countMapLocationsByKind(kind: MapKind | 'all') {
  if (kind === 'all') {
    return mapLocationTemplates.length;
  }

  return mapLocationTemplates.filter((location) => location.kind === kind).length;
}
