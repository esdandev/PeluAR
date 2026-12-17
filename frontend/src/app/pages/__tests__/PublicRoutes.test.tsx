import { createMemoryHistory, createRouter, RouterProvider } from '@tanstack/react-router';
import { render, screen } from '@testing-library/react';
import { describe, expect, it, vi } from 'vitest';
import { routeTree } from '../../../routeTree.gen';

vi.mock('../../../features/public-booking', () => ({
  getPublicCatalog: vi.fn().mockResolvedValue({ branches: [], services: [], professionals: [] }),
  createPublicBooking: vi.fn(),
  rememberBookingPhone: vi.fn(),
  saveLastBooking: vi.fn(),
  getLastBooking: vi.fn(),
  getRememberedBookingPhone: vi.fn(),
}));

function renderRoute(path: string) {
  const history = createMemoryHistory({ initialEntries: [path] });
  const router = createRouter({ routeTree, history });
  render(<RouterProvider router={router} />);
  return router;
}

describe('public routes', () => {
  it('shows the Jorge Ávalos editorial landing at / without an administrator link', async () => {
    renderRoute('/');
    expect(await screen.findByRole('heading', { name: /alta peluquería/i })).toBeInTheDocument();
    expect(screen.getAllByRole('link', { name: /reservar turno/i }).length).toBeGreaterThan(0);
    expect(screen.queryByRole('link', { name: /admin|ingresar/i })).not.toBeInTheDocument();
  });

  it('shows booking without an administrator link at /reservar', async () => {
    renderRoute('/reservar');
    expect(await screen.findByRole('heading', { name: /un momento para vos/i })).toBeInTheDocument();
    expect(screen.queryByRole('link', { name: /admin|ingresar/i })).not.toBeInTheDocument();
  });

  it('opens the administrator login directly', async () => {
    renderRoute('/login');
    expect(await screen.findByLabelText(/email/i)).toBeInTheDocument();
    expect(screen.getByLabelText(/^Contraseña\s*Obligatorio$/i)).toBeInTheDocument();
  });

  it('redirects unauthenticated dashboard visitors to login', async () => {
    const router = renderRoute('/dashboard');
    expect(await screen.findByLabelText(/email/i)).toBeInTheDocument();
    expect(router.state.location.pathname).toBe('/login');
  });
});
