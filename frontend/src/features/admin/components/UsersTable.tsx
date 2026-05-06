import { useState } from 'react';
import { Badge } from '@shared/components/Badge/Badge';
import { SearchInput } from '@shared/components/SearchInput/SearchInput';
import { SkeletonTable } from '@shared/components/Skeleton/Skeleton';
import { useAdminUsers, useDeactivateUser, usePromoteToAdmin } from '../hooks/useAdmin';
import { UserActionsMenu } from './UserActionsMenu';

export function UsersTable() {
  const [page, setPage] = useState(1);
  const [search, setSearch] = useState('');
  const { data, isLoading } = useAdminUsers(page, 20, search || undefined);
  const deactivate = useDeactivateUser();
  const promote = usePromoteToAdmin();

  const handleSearch = (value: string) => {
    setSearch(value);
    setPage(1);
  };

  return (
    <div>
      <div className="table-toolbar">
        <SearchInput
          value={search}
          onChange={handleSearch}
          placeholder="Search by name or email..."
        />
        <span className="table-toolbar__count">
          {data ? `${data.totalCount} users` : ''}
        </span>
      </div>

      {isLoading ? (
        <SkeletonTable rows={8} cols={6} />
      ) : (
        <div className="table-wrapper">
          <table className="table">
            <thead>
              <tr>
                <th>Name</th>
                <th>Email</th>
                <th>Role</th>
                <th>Status</th>
                <th>Last Login</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              {data?.items.map(user => (
                <tr key={user.id}>
                  <td>{user.firstName} {user.lastName}</td>
                  <td>{user.email}</td>
                  <td>
                    <Badge variant={user.role === 'Admin' ? 'warning' : 'info'}>{user.role}</Badge>
                  </td>
                  <td>
                    <Badge variant={user.isActive ? 'success' : 'error'}>
                      {user.isActive ? 'Active' : 'Inactive'}
                    </Badge>
                  </td>
                  <td>
                    {user.lastLoginAt ? new Date(user.lastLoginAt).toLocaleDateString() : 'Never'}
                  </td>
                  <td>
                    <UserActionsMenu
                      user={user}
                      onDeactivate={() => deactivate.mutate(user.id)}
                      onPromote={() => promote.mutate(user.id)}
                    />
                  </td>
                </tr>
              ))}
            </tbody>
          </table>

          {data && Math.ceil(data.totalCount / data.pageSize) > 1 && (
            <div className="pagination">
              <button disabled={page <= 1} onClick={() => setPage(p => p - 1)} className="btn btn--sm">
                ← Prev
              </button>
              <span className="pagination__info">
                Page {page} of {Math.ceil(data.totalCount / data.pageSize)}
              </span>
              <button
                disabled={page >= Math.ceil(data.totalCount / data.pageSize)}
                onClick={() => setPage(p => p + 1)}
                className="btn btn--sm"
              >
                Next →
              </button>
            </div>
          )}
        </div>
      )}
    </div>
  );
}
