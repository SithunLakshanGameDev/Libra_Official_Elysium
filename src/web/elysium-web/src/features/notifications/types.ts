export interface UserNotification {
  id: string;
  type: string;
  title: string;
  body: string;
  link: string | null;
  createdAtUtc: string;
  isRead: boolean;
}