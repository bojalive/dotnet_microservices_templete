import { StatCard } from '@shared/components/StatCard/StatCard';
import { Skeleton } from '@shared/components/Skeleton/Skeleton';
import { useDashboardStats } from '../hooks/useReports';

interface Props {
  daysBack?: number;
}

export function DashboardStats({ daysBack = 30 }: Props) {
  const { data, isLoading } = useDashboardStats(daysBack);

  if (isLoading) {
    return (
      <div className="stats-grid">
        {Array.from({ length: 4 }).map((_, i) => (
          <Skeleton key={i} height={120} />
        ))}
      </div>
    );
  }

  if (!data) return null;

  return (
    <div className="stats-grid">
      <StatCard
        title="Total Users"
        value={data.totalUsers.toLocaleString()}
        subtitle="All time registrations"
        icon="👥"
      />
      <StatCard
        title="Active Users"
        value={data.activeUsers.toLocaleString()}
        subtitle="Estimated active accounts"
        icon="✅"
      />
      <StatCard
        title="Total Notifications"
        value={data.totalNotifications.toLocaleString()}
        subtitle="All time"
        icon="🔔"
      />
      <StatCard
        title="Reports Generated"
        value={data.totalReports.toLocaleString()}
        subtitle="All time"
        icon="📋"
      />
    </div>
  );
}
