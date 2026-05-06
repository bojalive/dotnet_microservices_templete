import {
  AreaChart, Area, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer
} from 'recharts';
import { useDashboardStats } from '../hooks/useReports';
import { Skeleton } from '@shared/components/Skeleton/Skeleton';

interface Props {
  daysBack?: number;
}

export function UserGrowthChart({ daysBack = 30 }: Props) {
  const { data, isLoading } = useDashboardStats(daysBack);

  if (isLoading) return <Skeleton height={300} />;
  if (!data) return null;

  return (
    <div className="chart-card">
      <h3 className="chart-card__title">User Registrations — Last {daysBack} Days</h3>
      <ResponsiveContainer width="100%" height={280}>
        <AreaChart data={data.usersByDay} margin={{ top: 10, right: 20, left: 0, bottom: 0 }}>
          <defs>
            <linearGradient id="userGradient" x1="0" y1="0" x2="0" y2="1">
              <stop offset="5%" stopColor="#6366f1" stopOpacity={0.3} />
              <stop offset="95%" stopColor="#6366f1" stopOpacity={0} />
            </linearGradient>
          </defs>
          <CartesianGrid strokeDasharray="3 3" stroke="#f0f0f0" />
          <XAxis
            dataKey="date"
            tickFormatter={d => d.slice(5)}
            tick={{ fontSize: 11 }}
            interval={Math.floor(data.usersByDay.length / 6)}
          />
          <YAxis allowDecimals={false} tick={{ fontSize: 11 }} />
          <Tooltip
            labelFormatter={l => `Date: ${l}`}
            formatter={(v: number) => [v, 'Registrations']}
          />
          <Area
            type="monotone"
            dataKey="count"
            stroke="#6366f1"
            strokeWidth={2}
            fill="url(#userGradient)"
          />
        </AreaChart>
      </ResponsiveContainer>
    </div>
  );
}
