export interface SettingsSection {
  key: string;
  label: string;
  path: string;
  description: string;
}

/**
 * Personal settings only. Administrator functions belong under /administration,
 * and dynamic assignments (crisis, district, request) are never stored here.
 */
export const settingsSections: SettingsSection[] = [
  {
    key: 'profile',
    label: 'Profile',
    path: '/settings/profile',
    description: 'Your name and contact details.',
  },
  {
    key: 'notifications',
    label: 'Notifications',
    path: '/settings/notifications',
    description: 'How and when Elysium contacts you.',
  },
  {
    key: 'accessibility',
    label: 'Accessibility',
    path: '/settings/accessibility',
    description: 'Display, motion and language preferences.',
  },
  {
    key: 'security',
    label: 'Security',
    path: '/settings/security',
    description: 'Password, sign-in and sessions.',
  },
  {
    key: 'privacy',
    label: 'Privacy',
    path: '/settings/privacy',
    description: 'What is shared, and your request history.',
  },
];
