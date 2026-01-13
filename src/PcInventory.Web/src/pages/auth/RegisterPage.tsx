import React, { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { InputText } from 'primereact/inputtext';
import { Password } from 'primereact/password';
import { Button } from 'primereact/button';
import { Dropdown } from 'primereact/dropdown';
import { Message } from 'primereact/message';
import { useAuth } from '../../contexts/AuthContext';

const roleOptions = [
  { label: 'User', value: 'User' },
  { label: 'Admin', value: 'Admin' },
];

export const RegisterPage: React.FC = () => {
  const navigate = useNavigate();
  const { register } = useAuth();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [role, setRole] = useState('User');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');

    if (password !== confirmPassword) {
      setError('Passwords do not match');
      return;
    }

    if (password.length < 6) {
      setError('Password must be at least 6 characters');
      return;
    }

    setLoading(true);

    try {
      await register({ email, password, role });
      navigate('/computers');
    } catch (err: unknown) {
      const errorMessage = err instanceof Error ? err.message : 'Registration failed';
      setError(errorMessage);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="login-container">
      <div className="login-card fade-in">
        <div className="login-header">
          <div className="login-logo">
            <i className="pi pi-user-plus"></i>
          </div>
          <h1>Create Account</h1>
          <p>Register to start managing your inventory</p>
        </div>

        <form onSubmit={handleSubmit} className="flex flex-column gap-3">
          {error && <Message severity="error" text={error} className="w-full" />}

          <div className="field">
            <label htmlFor="email">Email</label>
            <InputText
              id="email"
              type="email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              placeholder="Enter your email"
              required
              className="w-full"
            />
          </div>

          <div className="field">
            <label htmlFor="password">Password</label>
            <Password
              id="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              placeholder="Enter your password"
              toggleMask
              required
              className="w-full"
              inputClassName="w-full"
              pt={{
                input: { style: { width: '100%' } }
              }}
            />
          </div>

          <div className="field">
            <label htmlFor="confirmPassword">Confirm Password</label>
            <Password
              id="confirmPassword"
              value={confirmPassword}
              onChange={(e) => setConfirmPassword(e.target.value)}
              placeholder="Confirm your password"
              feedback={false}
              toggleMask
              required
              className="w-full"
              inputClassName="w-full"
              pt={{
                input: { style: { width: '100%' } }
              }}
            />
          </div>

          <div className="field">
            <label htmlFor="role">Role</label>
            <Dropdown
              id="role"
              value={role}
              onChange={(e) => setRole(e.value)}
              options={roleOptions}
              className="w-full"
            />
          </div>

          <Button
            type="submit"
            label="Create Account"
            icon="pi pi-user-plus"
            loading={loading}
            className="w-full"
          />

          <div className="text-center" style={{ marginTop: '0.5rem' }}>
            <span style={{ color: '#6b7280' }}>Already have an account? </span>
            <Link to="/login" className="text-primary font-medium">Sign In</Link>
          </div>
        </form>
      </div>
    </div>
  );
};
