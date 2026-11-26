import type { Availability } from '../../shared/availability';
import type { HelpCategoryId } from '../../shared/categories';

export interface ResourceItem {
  id: string;
  name: string;
  category: HelpCategoryId;
  district: string;
  distanceKm: number;
  /** What kind of place or service this is, e.g. "Temporary shelter". */
  type: string;
  availability: Availability;
  hours: string;
  /** When staff or a partner last confirmed this entry, as shown to people. */
  lastVerifiedLabel: string;
  accessibility: string;
  /** How to get help here: walk in, bring something, call first, and so on. */
  accessInstructions: string;
  description: string;
  services: string[];
}
// Precise inventory counts are intentionally absent: they stay out of public
// views until the Resource Service contract approves exposing them.

export const resources: ResourceItem[] = [
  {
    id: 'kandy-central-college',
    type: 'Temporary shelter',
    name: 'Kandy Central College',
    category: 'shelter',
    district: 'Kandy',
    distanceKm: 2.1,
    availability: 'open',
    hours: 'Open 24 hours',
    lastVerifiedLabel: '10 minutes ago',
    accessibility: 'Step-free entrance and accessible toilets.',
    accessInstructions: 'Walk in at the main gate. Identification is helpful but not required.',
    description:
      'Temporary shelter for families, with staff and volunteers on site around the clock.',
    services: ['Beds and bedding', 'Meals', 'Charging points', 'First aid'],
  },
  {
    id: 'district-general-hospital',
    type: 'Hospital',
    name: 'District General Hospital',
    category: 'medical',
    district: 'Kandy',
    distanceKm: 3.4,
    availability: 'open',
    hours: 'Open 24 hours',
    lastVerifiedLabel: '25 minutes ago',
    accessibility: 'Step-free entrance, wheelchairs available at reception.',
    accessInstructions: 'Go to the main reception. Call local emergency services first if life is at risk.',
    description: 'Emergency and outpatient care, including maternity and paediatrics.',
    services: ['Emergency care', 'Outpatients', 'Pharmacy'],
  },
  {
    id: 'community-resource-hub',
    type: 'Distribution hub',
    name: 'Community Resource Hub',
    category: 'food',
    district: 'Kandy',
    distanceKm: 4.2,
    availability: 'open',
    hours: '7:00 am to 7:00 pm',
    lastVerifiedLabel: '1 hour ago',
    accessibility: 'Ground-floor counter; staff can bring items to the car.',
    accessInstructions: 'Join the queue at the front gate. Bring a bag if you can.',
    description:
      'Distribution of dry rations, hygiene kits and blankets. Distribution is ongoing.',
    services: ['Dry rations', 'Hygiene kits', 'Blankets'],
  },
  {
    id: 'water-distribution-centre',
    type: 'Water point',
    name: 'Water Distribution Centre',
    category: 'water',
    district: 'Matale',
    distanceKm: 9.5,
    availability: 'open',
    hours: '6:00 am to 6:00 pm',
    lastVerifiedLabel: '40 minutes ago',
    accessibility: 'Level ground, but containers must be carried by hand.',
    accessInstructions: 'Bring clean, covered containers. One visit per household per day.',
    description:
      'Clean drinking water by bowser. Bring clean, covered containers. Limit of 20 litres per household.',
    services: ['Drinking water', 'Water purification tablets'],
  },
  {
    id: 'peradeniya-hall',
    type: 'Temporary shelter',
    name: 'Peradeniya Community Hall',
    category: 'shelter',
    district: 'Kandy',
    distanceKm: 3.8,
    availability: 'limited',
    hours: 'Open 24 hours',
    lastVerifiedLabel: '30 minutes ago',
    accessibility: 'Step-free entrance. Accessible toilets are not confirmed.',
    accessInstructions: 'Walk in. Families with young children are seated first.',
    description: 'Nearly full. Priority is given to families with young children.',
    services: ['Beds and bedding', 'Meals'],
  },
  {
    id: 'mobile-medical-unit',
    type: 'Mobile clinic',
    name: 'Mobile Medical Unit, Matale Road',
    category: 'medical',
    district: 'Kandy',
    distanceKm: 6.2,
    availability: 'limited',
    hours: '8:00 am to 6:00 pm',
    lastVerifiedLabel: '2 hours ago',
    accessibility: 'Located on level ground. Seating provided in the queue.',
    accessInstructions: 'Register at the white tent. Bring any current medicine.',
    description:
      'First aid, wound care and prescription refills. Short queues are expected.',
    services: ['First aid', 'Wound care', 'Prescription refills'],
  },
  {
    id: 'shelter-shuttle',
    type: 'Transport service',
    name: 'Shuttle to Shelters',
    category: 'transport',
    district: 'Kandy',
    distanceKm: 1.2,
    availability: 'open',
    hours: '7:00 am to 8:00 pm',
    lastVerifiedLabel: '1 hour ago',
    accessibility: 'Wheelchair access on request.',
    accessInstructions: 'Wait at the town centre stop. Ask the driver for priority seating.',
    description:
      'Free minibus runs between the town centre and open shelters. Priority seating for older adults and families.',
    services: ['Free transport', 'Wheelchair access on request'],
  },
  {
    id: 'katugastota-centre',
    type: 'Relief centre',
    name: 'Katugastota Relief Centre',
    category: 'shelter',
    district: 'Kandy',
    distanceKm: 5.6,
    availability: 'full',
    hours: 'Open 24 hours',
    lastVerifiedLabel: '15 minutes ago',
    accessibility: 'Step-free entrance.',
    accessInstructions: 'Ask at the gate. Staff will direct you to a nearby shelter with space.',
    description:
      'At capacity. Staff can direct you to the nearest shelter with space.',
    services: ['Referral to nearby shelters'],
  },
  {
    id: 'food-point',
    type: 'Distribution point',
    name: 'Food Distribution Point',
    category: 'food',
    district: 'Kandy',
    distanceKm: 7.4,
    availability: 'closed',
    hours: 'Reopens 7:00 am tomorrow',
    lastVerifiedLabel: '3 hours ago',
    accessibility: 'Step-free access to the serving counter.',
    accessInstructions: 'Do not travel until it reopens. Check this page for the next opening.',
    description: 'Closed until a new delivery arrives.',
    services: ['Cooked meals', 'Dry rations'],
  },
  {
    id: 'clothing-collection',
    type: 'Collection point',
    name: 'Clothing and Blanket Collection',
    category: 'other',
    district: 'Kandy',
    distanceKm: 4.9,
    availability: 'unknown',
    hours: '9:00 am to 5:00 pm',
    lastVerifiedLabel: '3 days ago',
    accessibility: 'Not confirmed.',
    accessInstructions: 'Walk in during opening hours. Call first if you need help carrying items.',
    description: 'Free clothing, blankets and footwear. Donations also accepted.',
    services: ['Clothing', 'Blankets', 'Footwear'],
  },
];
