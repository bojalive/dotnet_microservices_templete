import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { reportsApi } from '../services/reportsApi';
import type { ReportType } from '../types';

export function useDashboardStats(daysBack = 30) {
  return useQuery({
    queryKey: ['dashboard-stats', daysBack],
    queryFn: () => reportsApi.getDashboardStats(daysBack),
    staleTime: 60_000,
  });
}

export function useReports(page = 1, pageSize = 20, type?: ReportType) {
  return useQuery({
    queryKey: ['reports', page, pageSize, type],
    queryFn: () => reportsApi.getReports(page, pageSize, type),
    placeholderData: prev => prev,
  });
}

export function useReport(id: string) {
  return useQuery({
    queryKey: ['report', id],
    queryFn: () => reportsApi.getReportById(id),
    enabled: !!id,
  });
}

export function useGenerateReport() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: ({ type, requestedBy }: { type: ReportType; requestedBy: string }) =>
      reportsApi.generateReport(type, requestedBy),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['reports'] }),
  });
}
