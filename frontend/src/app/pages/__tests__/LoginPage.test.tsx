import { beforeEach, describe, expect, it, vi } from 'vitest';
import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { AuthProvider } from '../../../features/auth';
import { LoginPage } from '../LoginPage';

const mocks = vi.hoisted(() => ({
  navigate: vi.fn(),
  apiFetch: vi.fn(),
}));

vi.mock('@tanstack/react-router', () => ({
  Link: ({ children, to, params: _params, ...props }: any) => (
    <a href={typeof to === 'string' ? to : '#'} {...props}>
      {children}
    </a>
  ),
  useNavigate: () => mocks.navigate,
}));

vi.mock('../../../lib/api', () => ({
  apiFetch: mocks.apiFetch,
}));

describe('LoginPage', () => {
  beforeEach(() => {
    mocks.apiFetch.mockResolvedValue({
      token: 'token-1',
      expiresAt: '2026-12-07T00:00:00Z',
      email: 'admin@peluar.local',
      tenantId: 'tenant-1',
    });
  });

  it('shows validation errors when credentials are missing', async () => {
    const user = userEvent.setup();
    render(
      <AuthProvider>
        <LoginPage />
      </AuthProvider>,
    );

    await user.click(screen.getByRole('button', { name: /ingresar/i }));

    expect(await screen.findByText('Ingresá tu email.')).toBeInTheDocument();
    expect(await screen.findByText('Ingresá tu contraseña.')).toBeInTheDocument();
    expect(mocks.apiFetch).not.toHaveBeenCalled();
  });

  it('shows and hides the password without clearing it', async () => {
    const user = userEvent.setup();
    render(
      <AuthProvider>
        <LoginPage />
      </AuthProvider>,
    );

    const password = screen.getByLabelText(/^Contraseña\s*Obligatorio$/i);
    await user.type(password, 'Admin123!');
    expect(password).toHaveAttribute('type', 'password');

    await user.click(screen.getByRole('button', { name: 'Mostrar contraseña' }));
    expect(password).toHaveAttribute('type', 'text');
    expect(password).toHaveValue('Admin123!');
    expect(screen.getByRole('button', { name: 'Ocultar contraseña' })).toHaveAttribute('aria-pressed', 'true');

    await user.click(screen.getByRole('button', { name: 'Ocultar contraseña' }));
    expect(password).toHaveAttribute('type', 'password');
    expect(password).toHaveValue('Admin123!');
  });

  it('logs in and redirects to the dashboard', async () => {
    const user = userEvent.setup();
    render(
      <AuthProvider>
        <LoginPage />
      </AuthProvider>,
    );

    await user.type(screen.getByLabelText(/email/i), 'admin@peluar.local');
    await user.type(screen.getByLabelText(/^Contraseña\s*Obligatorio$/i), 'Admin123!');
    await user.click(screen.getByRole('button', { name: /ingresar/i }));

    await waitFor(() => expect(mocks.apiFetch).toHaveBeenCalledTimes(1));
    expect(mocks.apiFetch).toHaveBeenCalledWith(
      '/api/auth/login',
      expect.objectContaining({ method: 'POST', auth: false }),
    );
    await waitFor(() => expect(mocks.navigate).toHaveBeenCalledWith({ to: '/dashboard' }));
  });
});
