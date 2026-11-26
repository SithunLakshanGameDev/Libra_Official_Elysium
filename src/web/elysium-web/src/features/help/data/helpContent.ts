export interface Faq {
  id: string;
  question: string;
  answer: string;
}

export interface SafetySection {
  id: string;
  title: string;
  points: string[];
}

export const faqs: Faq[] = [
  {
    id: 'request',
    question: 'How do I request assistance?',
    answer:
      'Choose Request Support from the menu or the home page. Pick the type of help you need, add a few details, review your request and submit it. You can follow its progress in My Requests.',
  },
  {
    id: 'types',
    question: 'What types of support are available?',
    answer:
      'You can ask for food and essentials, shelter, medical support, transportation, clean water, or something else. The Resources page and the Map show what is available near you right now.',
  },
  {
    id: 'response',
    question: 'How long will it take to get a response?',
    answer:
      'It depends on demand and how urgent your situation is. Urgent requests are reviewed first. We will contact you on the phone number you provide, and you can see the latest status in My Requests.',
  },
  {
    id: 'privacy',
    question: 'Is my information kept private?',
    answer:
      'Your phone number and details are only shared with verified responders who need them to help you. Please never include personal details in a community story.',
  },
  {
    id: 'emergency',
    question: 'What should I do in an emergency?',
    answer:
      'If anyone is in immediate danger, contact your local emergency services first. Elysium coordinates community support and is not an emergency line.',
  },
  {
    id: 'others',
    question: 'Can I request help for someone else?',
    answer:
      'Yes. Describe their situation and location, and give a phone number where they or you can be reached. Tell us if they are an older adult, a child, or have a disability, so responders can prepare.',
  },
  {
    id: 'cancel',
    question: 'How do I cancel a request?',
    answer:
      'Open My Requests, choose the request, and select Cancel this request. You can submit a new request at any time.',
  },
  {
    id: 'sign-in',
    question: 'I cannot sign in. What can I do?',
    answer:
      'Check that your details are typed correctly and try again. If it still does not work, use Contact Us and tell us which part failed. Never share your password with anyone, including Elysium staff.',
  },
  {
    id: 'incorrect-information',
    question: 'How do I report incorrect information?',
    answer:
      'If a resource, alert or story looks wrong or out of date, use Contact Us and choose the topic “Report incorrect information”. Tell us which page it is on and what is wrong. Corrected or withdrawn items stay visible with a note explaining the change.',
  },
  {
    id: 'language',
    question: 'Is help available in my language?',
    answer:
      'Language support is being added. For now, the app is in English. When you contact us, tell us your preferred language and we will do our best to reply in it.',
  },
  {
    id: 'volunteer',
    question: 'How can I volunteer?',
    answer:
      'Go to Community and open the Volunteer tab to see tasks that need people, then sign up for the ones that suit you.',
  },
];

export const safetySections: SafetySection[] = [
  {
    id: 'before',
    title: 'Before heavy rain or flooding',
    points: [
      'Charge your phone and any power banks.',
      'Keep ID, medicine and key documents together in a waterproof bag.',
      'Find your nearest shelter on the Map and plan a route that avoids low-lying roads.',
      'Agree on a meeting place with your family.',
    ],
  },
  {
    id: 'during',
    title: 'During flooding',
    points: [
      'Move to higher ground. Do not wait for water to enter your home.',
      'Never walk, swim or drive through moving flood water. It can be deeper and faster than it looks.',
      'Stay away from fallen power lines and switch off electricity if it is safe to do so.',
      'Only drink water you know is safe. Boil or treat water if you are unsure.',
    ],
  },
  {
    id: 'after',
    title: 'After the water goes down',
    points: [
      'Return home only when local authorities say it is safe.',
      'Take photos of damage before cleaning up.',
      'Wash your hands often and throw away food that touched flood water.',
      'Check on neighbours, especially older people living alone.',
    ],
  },
];

export const accessibilityPoints: string[] = [
  'You can use Elysium with a keyboard, a screen reader, or by zooming in up to 200%.',
  'Status is always shown in words or icons as well as colour.',
  'Animations are reduced if your device is set to reduce motion.',
  'Buttons and links are sized to be easy to tap on a phone.',
  'If something is hard to use, tell us through Contact Us so we can fix it.',
];

export const privacySummary: Array<{ title: string; text: string }> = [
  {
    title: 'How we use your information',
    text: 'We use the details you provide to connect you with support. Your contact details are only shared with verified responders who need them to help you.',
  },
  {
    title: 'Using Elysium responsibly',
    text: 'Please give accurate information and use the service only to ask for or offer genuine help. Misuse may lead to requests being declined.',
  },
  {
    title: 'Community stories',
    text: 'Stories are reviewed before they are published. Do not share anyone’s telephone number, address or identity number. Content may be corrected or declined.',
  },
];
