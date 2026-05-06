import apiClient from '@shared/utils/apiClient';
import type { PagedResult, UpdateUserRequest, UserProfileDto } from '../types';

export const usersApi = {
  getAll: (page = 1, pageSize = 20) =>
    apiClient.get<PagedResult<UserProfileDto>>('/users', { params: { page, pageSize } }).then((r) => r.data),

  getById: (id: string) =>
    apiClient.get<UserProfileDto>(`/users/${id}`).then((r) => r.data),

  update: (id: string, data: UpdateUserRequest) =>
    apiClient.put<UserProfileDto>(`/users/${id}`, data).then((r) => r.data),
};
