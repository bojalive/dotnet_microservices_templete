import { apiClient } from '@shared/utils/apiClient';
import type { PagedUsers } from '../types';

export const adminApi = {
  getUsers: (page = 1, pageSize = 20, search?: string) => {
    const params = new URLSearchParams({ page: String(page), pageSize: String(pageSize) });
    if (search) params.set('search', search);
    return apiClient.get<PagedUsers>(`/auth/admin/users?${params}`).then(r => r.data);
  },

  deactivateUser: (userId: string) =>
    apiClient.post(`/auth/admin/users/${userId}/deactivate`).then(r => r.data),

  promoteToAdmin: (userId: string) =>
    apiClient.post(`/auth/admin/users/${userId}/promote`).then(r => r.data),
};
