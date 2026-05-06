import { apiClient } from '@shared/utils/apiClient';
import type { DashboardStats, PagedReports, Report, ReportType } from '../types';

export const reportsApi = {
  getDashboardStats: (daysBack = 30) =>
    apiClient.get<DashboardStats>(`/dashboard/stats?daysBack=${daysBack}`).then(r => r.data),

  getReports: (page = 1, pageSize = 20, type?: ReportType) => {
    const params = new URLSearchParams({ page: String(page), pageSize: String(pageSize) });
    if (type) params.set('type', type);
    return apiClient.get<PagedReports>(`/reports?${params}`).then(r => r.data);
  },

  getReportById: (id: string) =>
    apiClient.get<Report>(`/reports/${id}`).then(r => r.data),

  generateReport: (type: ReportType, requestedBy: string) =>
    apiClient.post<Report>('/reports/generate', { type, requestedBy }).then(r => r.data),
};
