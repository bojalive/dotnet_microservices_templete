import { UsersTable } from '@features/admin/components/UsersTable';

export function AdminPage() {
  return (
    <div className="page">
      <div className="page__header">
        <h1 className="page__title">Admin — User Management</h1>
      </div>
      <UsersTable />
    </div>
  );
}
