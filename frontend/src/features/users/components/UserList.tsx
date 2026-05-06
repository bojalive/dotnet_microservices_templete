import { useState } from 'react';
import { useUsers } from '../hooks/useUsers';

export function UserList() {
  const [page, setPage] = useState(1);
  const { data, isLoading, isError } = useUsers(page);

  if (isLoading) return <div className="loading">Loading users...</div>;
  if (isError) return <div className="error">Failed to load users.</div>;
  if (!data) return null;

  const totalPages = Math.ceil(data.totalCount / data.pageSize);

  return (
    <div className="user-list">
      <div className="user-list__header">
        <h2>Users ({data.totalCount})</h2>
      </div>
      <table className="user-table">
        <thead>
          <tr>
            <th>Name</th>
            <th>Email</th>
            <th>Joined</th>
          </tr>
        </thead>
        <tbody>
          {data.items.map((user) => (
            <tr key={user.id}>
              <td>{user.firstName} {user.lastName}</td>
              <td>{user.email}</td>
              <td>{new Date(user.createdAt).toLocaleDateString()}</td>
            </tr>
          ))}
        </tbody>
      </table>
      {totalPages > 1 && (
        <div className="pagination">
          <button onClick={() => setPage((p) => p - 1)} disabled={page === 1}>Previous</button>
          <span>{page} / {totalPages}</span>
          <button onClick={() => setPage((p) => p + 1)} disabled={page === totalPages}>Next</button>
        </div>
      )}
    </div>
  );
}
