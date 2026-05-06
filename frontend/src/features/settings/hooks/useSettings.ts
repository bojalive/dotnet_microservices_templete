import { useMutation } from '@tanstack/react-query';
import { settingsApi } from '../services/settingsApi';
import toast from 'react-hot-toast';

export function useChangePassword() {
  return useMutation({
    mutationFn: settingsApi.changePassword,
    onSuccess: () => toast.success('Password changed successfully'),
    onError: () => toast.error('Failed to change password'),
  });
}
