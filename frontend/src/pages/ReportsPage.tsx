import { useState } from 'react';
import { useGenerateReport } from '@features/reports/hooks/useReports';
import { ReportsTable } from '@features/reports/components/ReportsTable';
import { useAuthStore } from '@features/auth/store/authStore';
import toast from 'react-hot-toast';
import type { ReportType } from '@features/reports/types';

export function ReportsPage() {
  const { user } = useAuthStore();
  const isAdmin = user?.role === 'Admin';
  const generateReport = useGenerateReport();
  const [selectedType, setSelectedType] = useState<ReportType>('UserActivity');

  const handleGenerate = async () => {
    if (!user) return;
    try {
      await generateReport.mutateAsync({ type: selectedType, requestedBy: user.email ?? user.id });
      toast.success('Report generation started');
    } catch {
      toast.error('Failed to generate report');
    }
  };

  return (
    <div className="page">
      <div className="page__header">
        <h1 className="page__title">Reports</h1>
        {isAdmin && (
          <div className="page__actions">
            <select
              value={selectedType}
              onChange={e => setSelectedType(e.target.value as ReportType)}
              className="input input--sm"
            >
              <option value="UserActivity">User Activity</option>
              <option value="NotificationStats">Notification Stats</option>
              <option value="SystemOverview">System Overview</option>
            </select>
            <button
              className="btn btn--primary"
              onClick={handleGenerate}
              disabled={generateReport.isPending}
            >
              {generateReport.isPending ? 'Generating...' : 'Generate Report'}
            </button>
          </div>
        )}
      </div>
      <ReportsTable />
    </div>
  );
}
