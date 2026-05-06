import { Link } from 'react-router-dom';
import { NotificationBell } from '@features/notifications/components/NotificationBell';
import { useAuthStore } from '@features/auth/store/authStore';
import { useLogout } from '@features/auth/hooks/useAuth';

export function Navbar() {
  const { user } = useAuthStore();
  const logout = useLogout();

  return (
    <nav className="navbar">
      <div className="navbar__brand">
        <Link to="/dashboard">Microservices Template</Link>
      </div>
      <div className="navbar__links">
        <Link to="/dashboard">Dashboard</Link>
        <Link to="/users">Users</Link>
        <Link to="/notifications">Notifications</Link>
      </div>
      <div className="navbar__actions">
        <NotificationBell />
        <span className="navbar__user">{user?.firstName} {user?.lastName}</span>
        <button onClick={logout} className="btn-logout">Logout</button>
      </div>
    </nav>
  );
}
