import { useAuthStore } from '@features/auth/store/authStore';

export function DashboardPage() {
  const { user } = useAuthStore();

  return (
    <div className="page-dashboard">
      <h1>Welcome, {user?.firstName}!</h1>
      <div className="dashboard-grid">
        <div className="dashboard-card">
          <h3>Role</h3>
          <p>{user?.role}</p>
        </div>
        <div className="dashboard-card">
          <h3>Email</h3>
          <p>{user?.email}</p>
        </div>
        <div className="dashboard-card">
          <h3>Last Login</h3>
          <p>{user?.lastLoginAt ? new Date(user.lastLoginAt).toLocaleString() : 'First visit'}</p>
        </div>
        <div className="dashboard-card">
          <h3>Member Since</h3>
          <p>{user?.createdAt ? new Date(user.createdAt).toLocaleDateString() : '—'}</p>
        </div>
      </div>
    </div>
  );
}
