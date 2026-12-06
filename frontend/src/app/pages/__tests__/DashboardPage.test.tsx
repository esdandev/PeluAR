import { beforeEach, describe, expect, it, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import { DashboardPage } from '../DashboardPage';
import { appointmentFactory } from '../../../test/factories';

const mocks = vi.hoisted(() => ({
  branches: [] as Array<{ id: string; name: string }>,
  agenda: [] as any[],
}));

vi.mock('@tanstack/react-router', () => ({
  Link: ({ children, to, params: _params, ...props }: any) => (
    <a href={typeof to === 'string' ? to : '#'} {...props}>
      {children}
    </a>
  ),
  useNavigate: () => vi.fn(),
}));

vi.mock('../../../features/appointments/use-agenda', () => ({
  useBranches: () => ({
    data: mocks.branches,
    loading: false,
    error: null,
    reload: vi.fn(),
  }),
  useAgenda: () => ({
    data: mocks.agenda,
    loading: false,
    error: null,
    reload: vi.fn(),
  }),
}));

describe('DashboardPage', () => {
  beforeEach(() => {
    mocks.branches = [{ id: 'branch-1', name: 'Casa Central' }];
    mocks.agenda = [appointmentFactory()];
  });

  it('shows the day summary and the appointment card', async () => {
    render(<DashboardPage />);

    expect(await screen.findByText('Juan Perez')).toBeInTheDocument();
    expect(screen.getByText('Corte · Ana')).toBeInTheDocument();
    expect(await screen.findByText(/Casa Central ·/)).toBeInTheDocument();
  });

  it('shows an empty state when there are no appointments', async () => {
    mocks.agenda = [];

    render(<DashboardPage />);

    expect(await screen.findByText('No hay turnos para este día')).toBeInTheDocument();
  });
});
