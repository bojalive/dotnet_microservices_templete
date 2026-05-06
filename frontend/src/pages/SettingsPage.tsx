import { ProfileForm } from '@features/settings/components/ProfileForm';
import { ChangePasswordForm } from '@features/settings/components/ChangePasswordForm';

export function SettingsPage() {
  return (
    <div className="page">
      <div className="page__header">
        <h1 className="page__title">Settings</h1>
      </div>
      <div className="settings-layout">
        <ProfileForm />
        <ChangePasswordForm />
      </div>
    </div>
  );
}
