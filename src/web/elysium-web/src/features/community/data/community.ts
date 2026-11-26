import type { CoverScene } from '../../news/types';

export interface Story {
  id: string;
  title: string;
  excerpt: string;
  author: string;
  postedLabel: string;
  scene: CoverScene;
}

export interface VolunteerOpportunity {
  id: string;
  title: string;
  district: string;
  when: string;
  description: string;
  skills: string;
  needed: number;
  filled: number;
}

export interface CommunityEvent {
  id: string;
  month: string;
  day: string;
  title: string;
  place: string;
  time: string;
}

export interface Guide {
  id: string;
  title: string;
  topic: string;
  summary: string;
  updatedLabel: string;
}

export const stories: Story[] = [
  {
    id: 'community-spirit-kandy',
    title: 'Community Spirit in Kandy',
    excerpt:
      'How neighbours helped one another through the floods, sharing food, boats and a place to sleep.',
    author: 'Elysium Team',
    postedLabel: '1 day ago',
    scene: 'community',
  },
  {
    id: 'volunteer-spotlight',
    title: 'Volunteer Spotlight: Students Organise Distribution',
    excerpt:
      'Local students are coordinating supply drops for families who cannot reach distribution points.',
    author: 'Community',
    postedLabel: '2 days ago',
    scene: 'water',
  },
  {
    id: 'ways-to-help',
    title: 'Ways to Help: Simple actions that make a difference',
    excerpt:
      'You do not need special skills. Check on a neighbour, share accurate information, or donate a few hours.',
    author: 'Elysium',
    postedLabel: '4 days ago',
    scene: 'announce',
  },
];

export const opportunities: VolunteerOpportunity[] = [
  {
    id: 'pack-rations',
    title: 'Pack dry rations',
    district: 'Kandy',
    when: 'Daily, 8:00 am to 12:00 pm',
    description: 'Sort and pack food parcels at the Community Resource Hub.',
    skills: 'No experience needed',
    needed: 20,
    filled: 14,
  },
  {
    id: 'delivery-drivers',
    title: 'Delivery drivers',
    district: 'Matale',
    when: 'Daily, 1:00 pm to 5:00 pm',
    description: 'Deliver parcels to families cut off by flooding. Own vehicle preferred.',
    skills: 'Driving licence',
    needed: 8,
    filled: 7,
  },
  {
    id: 'welfare-checks',
    title: 'Welfare check calls',
    district: 'Remote',
    when: 'Flexible, 1 to 2 hours',
    description: 'Phone older residents to check they are safe and have what they need.',
    skills: 'Sinhala or Tamil',
    needed: 12,
    filled: 5,
  },
  {
    id: 'first-aid-support',
    title: 'First aid support',
    district: 'Kandy',
    when: 'Weekends, 9:00 am to 3:00 pm',
    description: 'Assist trained medics at the mobile clinic.',
    skills: 'First aid certificate',
    needed: 6,
    filled: 6,
  },
];

export const events: CommunityEvent[] = [
  {
    id: 'cleanup',
    month: 'Nov',
    day: '22',
    title: 'Neighbourhood clean-up',
    place: 'Peradeniya Community Hall',
    time: '8:00 am to 12:00 pm',
  },
  {
    id: 'first-aid-training',
    month: 'Nov',
    day: '25',
    title: 'Free first aid workshop',
    place: 'Kandy Central College',
    time: '2:00 pm to 4:30 pm',
  },
  {
    id: 'listening-circle',
    month: 'Nov',
    day: '28',
    title: 'Community listening circle',
    place: 'Katugastota Community Centre',
    time: '5:00 pm to 6:30 pm',
  },
];

export const guides: Guide[] = [
  {
    id: 'flood-safety',
    title: 'Staying safe during and after flooding',
    topic: 'Safety',
    summary:
      'Practical steps for moving to higher ground, avoiding flood water and checking your home before returning.',
    updatedLabel: '2 days ago',
  },
  {
    id: 'donating-well',
    title: 'How to donate clothes, food and blankets',
    topic: 'Donations',
    summary:
      'What drop-off points need most, what to leave at home and how to package items so they can be shared quickly.',
    updatedLabel: '4 days ago',
  },
  {
    id: 'wellbeing-after-disaster',
    title: 'Looking after your wellbeing after a disaster',
    topic: 'Wellbeing',
    summary:
      'Gentle ways to look after yourself and your family, and where to find trained support if you need it.',
    updatedLabel: '1 week ago',
  },
];
