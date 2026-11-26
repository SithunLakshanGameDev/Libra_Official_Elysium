import type { AssistanceRequest } from '../types';

export const seedRequests: AssistanceRequest[] = [
  {
    id: 'REQ-2026-0148',
    category: 'shelter',
    title: 'Temporary shelter support',
    district: 'Kandy',
    locationNote: 'Near the Peradeniya road junction',
    description:
      'Our house is flooded to the first floor. We need somewhere safe to stay for a few nights.',
    urgency: 'urgent',
    people: 4,
    needs: ['children', 'elderly'],
    phone: '+94 77 000 0148',
    status: 'in_review',
    attention: {
      reason: 'contact_attempted',
      message: 'We tried to call you. Please keep your phone nearby.',
    },
    submittedLabel: '2 days ago',
    nextStep:
      'A coordinator is checking shelter availability close to you. You will be contacted on the number you gave.',
    timeline: [
      {
        label: 'Request submitted',
        detail: 'Your request was received.',
        whenLabel: '2 days ago',
      },
      {
        label: 'In review',
        detail: 'A coordinator started assessing your request.',
        whenLabel: '1 day ago',
      },
    ],
  },
  {
    id: 'REQ-2026-0141',
    category: 'food',
    title: 'Food assistance',
    district: 'Matale',
    locationNote: 'Village hall, main road',
    description:
      'Food stores were lost in the flood. Need dry rations for about a week.',
    urgency: 'routine',
    people: 5,
    needs: ['children'],
    phone: '+94 77 000 0141',
    status: 'approved',
    submittedLabel: '5 days ago',
    nextStep:
      'Dry rations are being packed. A volunteer team will confirm a delivery time with you.',
    timeline: [
      {
        label: 'Request submitted',
        detail: 'Your request was received.',
        whenLabel: '5 days ago',
      },
      {
        label: 'In review',
        detail: 'Your request was assessed.',
        whenLabel: '4 days ago',
      },
      {
        label: 'Approved',
        detail: 'Resources were allocated to your request.',
        whenLabel: '3 days ago',
      },
    ],
  },
  {
    id: 'REQ-2026-0129',
    category: 'medical',
    title: 'Medical support',
    district: 'Kandy',
    locationNote: '',
    description: 'Needed a repeat prescription collected after the clinic closed.',
    urgency: 'urgent',
    people: 1,
    needs: ['elderly'],
    phone: '+94 77 000 0129',
    status: 'completed',
    submittedLabel: '12 days ago',
    nextStep: 'Nothing more is needed. Thank you for letting us know.',
    timeline: [
      {
        label: 'Request submitted',
        detail: 'Your request was received.',
        whenLabel: '12 days ago',
      },
      {
        label: 'Approved',
        detail: 'A medical volunteer was assigned.',
        whenLabel: '12 days ago',
      },
      {
        label: 'Completed',
        detail: 'Support has been provided.',
        whenLabel: '11 days ago',
      },
    ],
  },
  {
    id: 'REQ-2026-0120',
    category: 'water',
    title: 'Water supply',
    district: 'Kegalle',
    locationNote: '',
    description: 'Well water was contaminated; needed drinking water.',
    urgency: 'routine',
    people: 3,
    needs: [],
    phone: '+94 77 000 0120',
    status: 'cancelled',
    submittedLabel: '18 days ago',
    nextStep: 'You cancelled this request. You can submit a new one at any time.',
    timeline: [
      {
        label: 'Request submitted',
        detail: 'Your request was received.',
        whenLabel: '18 days ago',
      },
      {
        label: 'Cancelled',
        detail: 'You cancelled this request.',
        whenLabel: '17 days ago',
      },
    ],
  },
];
