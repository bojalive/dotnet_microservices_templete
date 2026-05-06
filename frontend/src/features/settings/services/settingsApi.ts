import { apiClient } from '@shared/utils/apiClient';
import type { ChangePasswordPayload } from '../types';

export const settingsApi = {
  changePassword: (payload: ChangePasswordPayload) =>
    apiClient.post('/auth/change-password', payload).then(r => r.data),
};
