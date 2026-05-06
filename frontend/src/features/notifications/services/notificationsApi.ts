import apiClient from '@shared/utils/apiClient';
import type { Notification } from '../types';

export const notificationsApi = {
  getByUser: (userId: string) =>
    apiClient.get<Notification[]>(`/notifications/user/${userId}`).then((r) => r.data),
};
