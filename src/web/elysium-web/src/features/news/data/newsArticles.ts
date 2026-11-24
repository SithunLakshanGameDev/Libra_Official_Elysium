import type { NewsArticle } from '../types';

export const newsArticles: NewsArticle[] = [
  {
    id: 'rainfall-warning-kandy',
    category: 'alert',
    title: 'Heavy rainfall warning for Kandy District',
    summary:
      'Low-lying areas in Kandy District may experience flooding. Avoid unnecessary travel and follow official guidance.',
    body: [
      'Heavy rain is expected across Kandy District over the next 24 hours. Rivers and low-lying roads may flood quickly, including areas that did not flood earlier this week.',
      'Avoid unnecessary travel, never drive or walk through moving flood water, and move valuables and important documents to higher ground now.',
      'If you need somewhere safe to stay, open the Map to see shelters with space, or submit a request for support.',
    ],
    publishedLabel: '2 hours ago',
    source: 'official',
    affectedArea: 'Kandy District',
    effectiveLabel: 'Effective now until 6:00 pm tomorrow',
    state: 'active',
    scene: 'storm',
    coverImage: '/assets/images/news/rainfall-warning.jpg',
    coverAlt: 'Illustrative photograph: heavy rainfall over a tropical landscape',
  },
  {
    id: 'temporary-shelter-opened',
    category: 'update',
    title: 'Temporary shelter opened at Kandy Central College',
    summary:
      'Kandy Central College is now accepting families.',
    body: [
      'A temporary shelter has opened at Kandy Central College and is accepting families. Staff and volunteers are on site around the clock.',
      'Bring any essential medicine and a charger if you can. Identification is helpful but not required to enter.',
    ],
    publishedLabel: '5 hours ago',
    source: 'partner',
    affectedArea: 'Kandy District',
    state: 'active',
    scene: 'shelter',
    coverImage: '/assets/images/news/shelter-college.jpg',
    coverAlt: 'Illustrative photograph: temporary shelter tents at a community site',
  },
  {
    id: 'medical-deployment-matale',
    category: 'elysium',
    title: 'Medical deployment reaches Matale',
    summary:
      'Additional medical teams have been dispatched to support affected communities in Matale District.',
    body: [
      'Additional medical teams have reached Matale District and are setting up mobile clinics in affected communities.',
      'Teams are offering first aid, wound care, and prescription refills. Locations will appear on the Map as they open.',
    ],
    publishedLabel: '8 hours ago',
    source: 'elysium',
    affectedArea: 'Matale District',
    state: 'active',
    scene: 'medical',
    coverImage: '/assets/images/news/medical-deployment.jpg',
    coverAlt: 'Illustrative photograph: healthcare workers providing community medical support',
  },
  {
    id: 'road-closures-matale',
    category: 'alert',
    title: 'Road closures on the Kandy to Matale route',
    summary:
      'Sections of the main road are closed because of flooding. Allow extra time or use an alternative route.',
    body: [
      'Flooding has closed several sections of the main road between Kandy and Matale. Emergency vehicles have priority.',
      'If you must travel, check conditions first and avoid crossing flooded sections. Delivery teams will update this notice as roads reopen.',
    ],
    publishedLabel: '10 hours ago',
    source: 'official',
    affectedArea: 'Kandy to Matale route',
    effectiveLabel: 'In effect until further notice',
    state: 'corrected',
    stateNote:
      'Corrected 1 hour ago: the closures cover the Peradeniya to Galagedara sections, not the whole route.',
    scene: 'road',
  },
  {
    id: 'katugastota-shuttle-paused',
    category: 'update',
    title: 'Shuttle to Katugastota paused',
    summary:
      'A notice that the shuttle to Katugastota had stopped running was published in error.',
    body: [
      'An earlier notice said the shuttle to Katugastota had stopped running. That notice was published in error and has been withdrawn.',
      'The shuttle continues to run on its usual hours. Check Resources for the current times.',
    ],
    publishedLabel: '4 hours ago',
    source: 'partner',
    affectedArea: 'Kandy District',
    state: 'withdrawn',
    stateNote:
      'Withdrawn 3 hours ago: this notice was published in error. Please ignore it.',
    scene: 'road',
  },
  {
    id: 'water-schedule',
    category: 'update',
    title: 'Water distribution schedule updated',
    summary:
      'Bowser deliveries now run from 6:00 am. Bring clean containers; there is a limit per household.',
    body: [
      'The water distribution schedule has been updated. Bowsers will start from 6:00 am at the Water Distribution Centre.',
      'Please bring clean, covered containers. To make sure everyone is served, there is a limit of 20 litres per household per visit.',
    ],
    publishedLabel: '1 day ago',
    source: 'partner',
    affectedArea: 'Matale District',
    state: 'active',
    scene: 'water',
  },
  {
    id: 'footbridge-story',
    category: 'story',
    title: 'Neighbours rebuild a footbridge in Peradeniya',
    summary:
      'Within two days, residents and volunteers rebuilt a washed-out footbridge so children could reach school.',
    body: [
      'When floodwater swept away the footbridge connecting two parts of a Peradeniya village, neighbours did not wait. Within two days they had rebuilt it together.',
      '“Everyone brought what they had,” said one resident. Local volunteers supplied timber and tools, and children now cross safely on their way to school.',
    ],
    publishedLabel: '1 day ago',
    source: 'corroborated',
    affectedArea: 'Peradeniya, Kandy District',
    state: 'active',
    scene: 'community',
  },
  {
    id: 'track-requests',
    category: 'elysium',
    title: 'Follow your requests more easily',
    summary:
      'My Requests now shows what happens next and lets you cancel a request that is no longer needed.',
    body: [
      'You can now follow each request from start to finish in My Requests, with a clear timeline and a plain-language note about what happens next.',
      'If you no longer need help, you can cancel a request yourself so responders can focus on others.',
    ],
    publishedLabel: '2 days ago',
    source: 'elysium',
    affectedArea: 'All areas',
    state: 'active',
    scene: 'announce',
  },
  {
    id: 'students-supply-runs',
    category: 'story',
    title: 'Local students organise supply runs',
    summary:
      'A group of university students is delivering food and hygiene kits to families cut off by flooding.',
    body: [
      'A group of university students has organised daily supply runs to families who cannot reach distribution points.',
      'They are always looking for more drivers and packers. You can find ways to help on the Community page.',
    ],
    publishedLabel: '3 days ago',
    source: 'corroborated',
    affectedArea: 'Kandy District',
    state: 'active',
    scene: 'community',
  },
];
