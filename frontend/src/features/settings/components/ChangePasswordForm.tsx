import { useForm } from 'react-hook-form';
import { z } from 'zod';
import { zodResolver } from '@hookform/resolvers/zod';
import { useChangePassword } from '../hooks/useSettings';

const schema = z.object({
  currentPassword: z.string().min(1, 'Required'),
  newPassword: z.string().min(8, 'Minimum 8 characters'),
  confirmPassword: z.string().min(1, 'Required'),
}).refine(d => d.newPassword === d.confirmPassword, {
  message: 'Passwords do not match',
  path: ['confirmPassword'],
});

type FormData = z.infer<typeof schema>;

export function ChangePasswordForm() {
  const changePassword = useChangePassword();
  const { register, handleSubmit, reset, formState: { errors } } = useForm<FormData>({
    resolver: zodResolver(schema),
  });

  const onSubmit = async (data: FormData) => {
    await changePassword.mutateAsync({
      currentPassword: data.currentPassword,
      newPassword: data.newPassword,
    });
    reset();
  };

  return (
    <div className="settings-section">
      <h3 className="settings-section__title">Change Password</h3>
      <form onSubmit={handleSubmit(onSubmit)} className="form">
        <div className="form-field">
          <label>Current Password</label>
          <input type="password" {...register('currentPassword')} className="input" />
          {errors.currentPassword && <span className="form-error">{errors.currentPassword.message}</span>}
        </div>
        <div className="form-field">
          <label>New Password</label>
          <input type="password" {...register('newPassword')} className="input" />
          {errors.newPassword && <span className="form-error">{errors.newPassword.message}</span>}
        </div>
        <div className="form-field">
          <label>Confirm New Password</label>
          <input type="password" {...register('confirmPassword')} className="input" />
          {errors.confirmPassword && <span className="form-error">{errors.confirmPassword.message}</span>}
        </div>
        <button
          type="submit"
          className="btn btn--primary"
          disabled={changePassword.isPending}
        >
          {changePassword.isPending ? 'Updating...' : 'Update Password'}
        </button>
      </form>
    </div>
  );
}
