import apiClient from '@shared/utils/apiClient';
import type { AuthResponse, LoginRequest, RegisterRequest, UserProfile } from '../types';

export const authApi = {
  login: (data: LoginRequest) =>
    apiClient.post<AuthResponse>('/auth/login', data).then((r) => r.data),

  register: (data: RegisterRequest) =>
    apiClient.post<AuthResponse>('/auth/register', data).then((r) => r.data),

  getProfile: () =>
    apiClient.get<UserProfile>('/auth/profile').then((r) => r.data),

  refreshToken: (refreshToken: string) =>
    apiClient.post<AuthResponse>('/auth/refresh', { refreshToken }).then((r) => r.data),
};
