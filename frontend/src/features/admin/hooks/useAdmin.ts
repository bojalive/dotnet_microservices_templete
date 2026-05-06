import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { adminApi } from '../services/adminApi';
import toast from 'react-hot-toast';

export function useAdminUsers(page = 1, pageSize = 20, search?: string) {
  return useQuery({
    queryKey: ['admin-users', page, pageSize, search],
    queryFn: () => adminApi.getUsers(page, pageSize, search),
    placeholderData: prev => prev,
  });
}

export function useDeactivateUser() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: adminApi.deactivateUser,
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['admin-users'] });
      toast.success('User deactivated');
    },
    onError: () => toast.error('Failed to deactivate user'),
  });
}

export function usePromoteToAdmin() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: adminApi.promoteToAdmin,
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['admin-users'] });
      toast.success('User promoted to Admin');
    },
    onError: () => toast.error('Failed to promote user'),
  });
}
