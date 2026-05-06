import { useAuthStore } from '@features/auth/store/authStore';
import { useProfile } from '@features/auth/hooks/useAuth';
import { Skeleton } from '@shared/components/Skeleton/Skeleton';

export function ProfileForm() {
  const { user } = useAuthStore();
  const { isLoading } = useProfile();

  if (isLoading) return <Skeleton height={200} />;

  return (
    <div className="settings-section">
      <h3 className="settings-section__title">Profile Information</h3>
      <div className="profile-info">
        <div className="profile-info__avatar">
          {user?.firstName?.[0]}{user?.lastName?.[0]}
        </div>
        <div className="profile-info__details">
          <div className="form-field">
            <label>First Name</label>
            <div className="input input--readonly">{user?.firstName}</div>
          </div>
          <div className="form-field">
            <label>Last Name</label>
            <div className="input input--readonly">{user?.lastName}</div>
          </div>
          <div className="form-field">
            <label>Email</label>
            <div className="input input--readonly">{user?.email}</div>
          </div>
          <div className="form-field">
            <label>Role</label>
            <div className="input input--readonly">{user?.role}</div>
          </div>
        </div>
      </div>
    </div>
  );
}
