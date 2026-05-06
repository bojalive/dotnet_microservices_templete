import {
  BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer,
  PieChart, Pie, Cell, Legend
} from 'recharts';
import { useDashboardStats } from '../hooks/useReports';
import { Skeleton } from '@shared/components/Skeleton/Skeleton';

const COLORS = ['#6366f1', '#22c55e', '#f59e0b', '#ef4444', '#3b82f6', '#8b5cf6'];

interface Props {
  daysBack?: number;
}

export function NotificationStatsChart({ daysBack = 30 }: Props) {
  const { data, isLoading } = useDashboardStats(daysBack);

  if (isLoading) return <Skeleton height={300} />;
  if (!data) return null;

  return (
    <div className="charts-row">
      <div className="chart-card">
        <h3 className="chart-card__title">Notifications Per Day</h3>
        <ResponsiveContainer width="100%" height={250}>
          <BarChart data={data.notificationsByDay} margin={{ top: 10, right: 20, left: 0, bottom: 0 }}>
            <CartesianGrid strokeDasharray="3 3" stroke="#f0f0f0" />
            <XAxis
              dataKey="date"
              tickFormatter={d => d.slice(5)}
              tick={{ fontSize: 11 }}
              interval={Math.floor(data.notificationsByDay.length / 6)}
            />
            <YAxis allowDecimals={false} tick={{ fontSize: 11 }} />
            <Tooltip labelFormatter={l => `Date: ${l}`} formatter={(v: number) => [v, 'Sent']} />
            <Bar dataKey="count" fill="#6366f1" radius={[3, 3, 0, 0]} />
          </BarChart>
        </ResponsiveContainer>
      </div>

      {data.notificationsByType.length > 0 && (
        <div className="chart-card">
          <h3 className="chart-card__title">Notifications by Type</h3>
          <ResponsiveContainer width="100%" height={250}>
            <PieChart>
              <Pie
                data={data.notificationsByType}
                dataKey="count"
                nameKey="type"
                cx="50%"
                cy="50%"
                outerRadius={90}
                label={({ type, percent }) => `${type} ${(percent * 100).toFixed(0)}%`}
              >
                {data.notificationsByType.map((_, i) => (
                  <Cell key={i} fill={COLORS[i % COLORS.length]} />
                ))}
              </Pie>
              <Tooltip formatter={(v: number) => [v, 'Count']} />
              <Legend />
            </PieChart>
          </ResponsiveContainer>
        </div>
      )}
    </div>
  );
}
