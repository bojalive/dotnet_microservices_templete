import { useState } from 'react';
import { Badge } from '@shared/components/Badge/Badge';
import { Skeleton, SkeletonTable } from '@shared/components/Skeleton/Skeleton';
import { Modal } from '@shared/components/Modal/Modal';
import { useReports } from '../hooks/useReports';
import type { Report, ReportStatus, ReportType } from '../types';

function statusVariant(status: ReportStatus) {
  if (status === 'Completed') return 'success';
  if (status === 'Failed') return 'error';
  return 'warning';
}

interface Props {
  filterType?: ReportType;
}

export function ReportsTable({ filterType }: Props) {
  const [page, setPage] = useState(1);
  const [selectedReport, setSelectedReport] = useState<Report | null>(null);
  const { data, isLoading } = useReports(page, 20, filterType);

  if (isLoading) return <SkeletonTable rows={5} cols={5} />;
  if (!data) return null;

  const totalPages = Math.ceil(data.totalCount / data.pageSize);

  return (
    <div className="table-wrapper">
      <table className="table">
        <thead>
          <tr>
            <th>Type</th>
            <th>Status</th>
            <th>Requested By</th>
            <th>Created At</th>
            <th>Completed At</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          {data.items.map(report => (
            <tr key={report.id}>
              <td><Badge variant="info">{report.type}</Badge></td>
              <td><Badge variant={statusVariant(report.status)}>{report.status}</Badge></td>
              <td>{report.requestedBy}</td>
              <td>{new Date(report.createdAt).toLocaleString()}</td>
              <td>{report.completedAt ? new Date(report.completedAt).toLocaleString() : '—'}</td>
              <td>
                <button
                  className="btn btn--sm btn--ghost"
                  onClick={() => setSelectedReport(report)}
                  disabled={report.status !== 'Completed'}
                >
                  View Data
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>

      {totalPages > 1 && (
        <div className="pagination">
          <button disabled={page <= 1} onClick={() => setPage(p => p - 1)} className="btn btn--sm">
            ← Prev
          </button>
          <span className="pagination__info">Page {page} of {totalPages}</span>
          <button disabled={page >= totalPages} onClick={() => setPage(p => p + 1)} className="btn btn--sm">
            Next →
          </button>
        </div>
      )}

      <Modal
        isOpen={!!selectedReport}
        onClose={() => setSelectedReport(null)}
        title={`Report: ${selectedReport?.type}`}
        size="lg"
      >
        {selectedReport?.data && (
          <pre className="report-data">
            {JSON.stringify(JSON.parse(selectedReport.data), null, 2)}
          </pre>
        )}
      </Modal>
    </div>
  );
}
