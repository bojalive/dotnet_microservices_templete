import { useState } from 'react';
import { useAuthStore } from '@features/auth/store/authStore';
import { DashboardStats } from '@features/reports/components/DashboardStats';
import { UserGrowthChart } from '@features/reports/components/UserGrowthChart';
import { NotificationStatsChart } from '@features/reports/components/NotificationStatsChart';

const RANGE_OPTIONS = [
  { label: '7 days', value: 7 },
  { label: '30 days', value: 30 },
  { label: '90 days', value: 90 },
];

export function DashboardPage() {
  const { user } = useAuthStore();
  const [daysBack, setDaysBack] = useState(30);

  return (
    <div className="page">
      <div className="page__header">
        <div>
          <h1 className="page__title">Welcome back, {user?.firstName}!</h1>
          <p className="page__subtitle">Here's what's happening across your platform.</p>
        </div>
        <div className="page__actions">
          {RANGE_OPTIONS.map(opt => (
            <button
              key={opt.value}
              className={`btn btn--sm ${daysBack === opt.value ? 'btn--primary' : 'btn--ghost'}`}
              onClick={() => setDaysBack(opt.value)}
            >
              {opt.label}
            </button>
          ))}
        </div>
      </div>

      <DashboardStats daysBack={daysBack} />

      <div className="dashboard-charts">
        <UserGrowthChart daysBack={daysBack} />
        <NotificationStatsChart daysBack={daysBack} />
      </div>
    </div>
  );
}
