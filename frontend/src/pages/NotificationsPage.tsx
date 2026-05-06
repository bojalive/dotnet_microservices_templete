import { useQuery } from '@tanstack/react-query';
import { useAuthStore } from '@features/auth/store/authStore';
import { notificationsApi } from '@features/notifications/services/notificationsApi';

export function NotificationsPage() {
  const { user } = useAuthStore();

  const { data: notifications = [], isLoading } = useQuery({
    queryKey: ['notifications', user?.id],
    queryFn: () => notificationsApi.getByUser(user!.id),
    enabled: !!user?.id,
  });

  if (isLoading) return <div className="loading">Loading notifications...</div>;

  return (
    <div className="page-notifications">
      <h1>Notifications</h1>
      {notifications.length === 0 ? (
        <p>No notifications yet.</p>
      ) : (
        <div className="notification-list">
          {notifications.map((n) => (
            <div key={n.id} className={`notification-card notification-card--${n.status.toLowerCase()}`}>
              <div className="notification-card__header">
                <strong>{n.subject}</strong>
                <span className={`badge badge--${n.status.toLowerCase()}`}>{n.status}</span>
              </div>
              <p>{n.body}</p>
              <small>{new Date(n.createdAt).toLocaleString()}</small>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
