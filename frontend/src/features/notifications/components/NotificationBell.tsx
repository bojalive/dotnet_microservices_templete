import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { useAuthStore } from '@features/auth/store/authStore';
import { notificationsApi } from '../services/notificationsApi';

export function NotificationBell() {
  const [open, setOpen] = useState(false);
  const { user } = useAuthStore();

  const { data: notifications = [] } = useQuery({
    queryKey: ['notifications', user?.id],
    queryFn: () => notificationsApi.getByUser(user!.id),
    enabled: !!user?.id,
    refetchInterval: 30_000,
  });

  const unreadCount = notifications.filter((n) => n.status === 'Pending').length;

  return (
    <div className="notification-bell">
      <button onClick={() => setOpen((o) => !o)} aria-label="Notifications">
        🔔
        {unreadCount > 0 && <span className="badge">{unreadCount}</span>}
      </button>
      {open && (
        <div className="notification-dropdown">
          <h4>Notifications</h4>
          {notifications.length === 0 ? (
            <p>No notifications.</p>
          ) : (
            notifications.slice(0, 5).map((n) => (
              <div key={n.id} className={`notification-item notification-item--${n.status.toLowerCase()}`}>
                <strong>{n.subject}</strong>
                <span>{new Date(n.createdAt).toLocaleDateString()}</span>
              </div>
            ))
          )}
        </div>
      )}
    </div>
  );
}
