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
    status: 'UnderReview',
    attention: {
      reason: 'contact_attempted',
      message: 'We tried to call you. Please keep your phone nearby.',
    },
    aiRecommendation: {
      providerName: 'rule-based',
      providerVersion: '2',
      recommendedPriority: 'High',
      confidence: 0.55,
      confidenceLabel: 'Partial coverage',
      explanation:
        'Priority High. Material factors: people affected 4 (weight 0.30). Omitted factors: urgency. Score 0.6400. Confidence 0.5500.',
      factors: [
        'People affected count provided.',
        'Urgency details are still incomplete.',
      ],
      generatedLabel: '1 day ago',
      status: 'pending_review',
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
    status: 'Approved',
    aiRecommendation: {
      providerName: 'rule-based',
      providerVersion: '2',
      recommendedPriority: 'Medium',
      confidence: 0.9,
      confidenceLabel: 'High coverage',
      explanation:
        'Priority Medium. Material factors: urgency 45 (weight 0.70), people affected 5 (weight 0.30). Score 0.4200. Confidence 0.9000.',
      factors: [
        'Urgency suggests non-immediate risk.',
        'Household size increases supply impact.',
      ],
      generatedLabel: '4 days ago',
      status: 'reviewed',
    },
    humanDecision: {
      finalPriority: 'High',
      decision: 'Modified',
      reviewerLabel: 'Coordinator A. Perera',
      reviewedLabel: '3 days ago',
      overrideReason:
        'Recent flood updates increased travel and food-access risk in this area.',
    },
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
    status: 'Fulfilled',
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
    status: 'Cancelled',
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
