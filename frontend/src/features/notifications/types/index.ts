export type NotificationStatus = 'Pending' | 'Sent' | 'Failed';
export type NotificationType = 'Email' | 'Push' | 'Sms';

export interface Notification {
  id: string;
  userId: string;
  type: NotificationType;
  subject: string;
  body: string;
  status: NotificationStatus;
  sentAt: string | null;
  createdAt: string;
}
