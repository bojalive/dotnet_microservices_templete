export type ReportType = 'UserActivity' | 'NotificationStats' | 'SystemOverview';
export type ReportStatus = 'Pending' | 'Completed' | 'Failed';

export interface Report {
  id: string;
  type: ReportType;
  status: ReportStatus;
  requestedBy: string;
  data: string | null;
  errorMessage: string | null;
  completedAt: string | null;
  createdAt: string;
}

export interface PagedReports {
  items: Report[];
  totalCount: number;
  page: number;
  pageSize: number;
}

export interface DailyStat {
  date: string;
  count: number;
}

export interface TypeStat {
  type: string;
  count: number;
}

export interface DashboardStats {
  totalUsers: number;
  totalNotifications: number;
  totalReports: number;
  activeUsers: number;
  usersByDay: DailyStat[];
  notificationsByDay: DailyStat[];
  notificationsByType: TypeStat[];
}
