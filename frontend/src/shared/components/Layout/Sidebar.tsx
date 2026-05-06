import { NavLink } from 'react-router-dom';
import { useAuthStore } from '@features/auth/store/authStore';
import { clsx } from 'clsx';

interface NavItem {
  to: string;
  label: string;
  icon: string;
  adminOnly?: boolean;
}

const navItems: NavItem[] = [
  { to: '/dashboard', label: 'Dashboard', icon: '📊' },
  { to: '/reports', label: 'Reports', icon: '📋' },
  { to: '/users', label: 'Users', icon: '👥' },
  { to: '/notifications', label: 'Notifications', icon: '🔔' },
  { to: '/settings', label: 'Settings', icon: '⚙️' },
  { to: '/admin', label: 'Admin', icon: '🛡️', adminOnly: true },
];

export function Sidebar() {
  const { user } = useAuthStore();
  const isAdmin = user?.role === 'Admin';

  return (
    <aside className="sidebar">
      <div className="sidebar__brand">
        <span className="sidebar__logo">🚀</span>
        <span className="sidebar__title">MS Template</span>
      </div>
      <nav className="sidebar__nav">
        {navItems
          .filter(item => !item.adminOnly || isAdmin)
          .map(item => (
            <NavLink
              key={item.to}
              to={item.to}
              className={({ isActive }) => clsx('sidebar__link', isActive && 'sidebar__link--active')}
            >
              <span className="sidebar__link-icon">{item.icon}</span>
              <span className="sidebar__link-label">{item.label}</span>
            </NavLink>
          ))}
      </nav>
      <div className="sidebar__footer">
        <div className="sidebar__user">
          <div className="sidebar__user-avatar">
            {user?.firstName?.[0]}{user?.lastName?.[0]}
          </div>
          <div className="sidebar__user-info">
            <span className="sidebar__user-name">{user?.firstName} {user?.lastName}</span>
            <span className="sidebar__user-role">{user?.role}</span>
          </div>
        </div>
      </div>
    </aside>
  );
}
