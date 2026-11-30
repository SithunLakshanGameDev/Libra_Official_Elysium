export interface UserProfile {
  userId: string;
  fullName: string;
  loginEmail: string;
  contactEmail: string | null;
  phoneNumber: string | null;
  preferredLanguage: string;
  updatedAtUtc: string | null;
}

export interface UpdateUserProfileRequest {
  fullName: string;
  contactEmail: string | null;
  phoneNumber: string | null;
  preferredLanguage: string;
}

export interface DisplayPreferences {
  theme: 'light' | 'dark' | 'system';
  timeZone: string;
  dateFormat: string;
  updatedAtUtc: string | null;
}

export type UpdateDisplayPreferencesRequest = Omit<DisplayPreferences, 'updatedAtUtc'>;

export interface ChangePasswordRequest {
  currentPassword: string;
  newPassword: string;
}

export interface UserSession {
  sessionId: string;
  startedAtUtc: string;
  lastRefreshedAtUtc: string;
  expiresAtUtc: string;
  isCurrent: boolean;
}
