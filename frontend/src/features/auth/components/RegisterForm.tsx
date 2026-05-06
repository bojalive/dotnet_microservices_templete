import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { Link } from 'react-router-dom';
import { useRegister } from '../hooks/useAuth';

const schema = z.object({
  firstName: z.string().min(1, 'First name is required').max(100),
  lastName: z.string().min(1, 'Last name is required').max(100),
  email: z.string().email('Invalid email address'),
  password: z.string().min(8, 'Password must be at least 8 characters').max(128),
});

type FormData = z.infer<typeof schema>;

export function RegisterForm() {
  const { mutate: register, isPending } = useRegister();
  const { register: formRegister, handleSubmit, formState: { errors } } = useForm<FormData>({
    resolver: zodResolver(schema),
  });

  return (
    <div className="register-form-container">
      <h1>Create Account</h1>
      <form onSubmit={handleSubmit((data) => register(data))}>
        <div className="field-row">
          <div className="field">
            <label>First Name</label>
            <input type="text" {...formRegister('firstName')} />
            {errors.firstName && <span className="error">{errors.firstName.message}</span>}
          </div>
          <div className="field">
            <label>Last Name</label>
            <input type="text" {...formRegister('lastName')} />
            {errors.lastName && <span className="error">{errors.lastName.message}</span>}
          </div>
        </div>
        <div className="field">
          <label>Email</label>
          <input type="email" {...formRegister('email')} />
          {errors.email && <span className="error">{errors.email.message}</span>}
        </div>
        <div className="field">
          <label>Password</label>
          <input type="password" {...formRegister('password')} />
          {errors.password && <span className="error">{errors.password.message}</span>}
        </div>
        <button type="submit" disabled={isPending}>
          {isPending ? 'Creating account...' : 'Create Account'}
        </button>
      </form>
      <p>Already have an account? <Link to="/login">Sign in</Link></p>
    </div>
  );
}
