import { beforeEach, describe, expect, it, vi } from 'vitest';
import { render, screen, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { DashboardPage } from '../DashboardPage';
import { appointmentFactory } from '../../../test/factories';

const mocks = vi.hoisted(() => ({
  branches: [] as Array<{ id: string; name: string }>,
  agenda: [] as any[],
  summary: null as any,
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
  useAgendaSummary: () => ({
    data: mocks.summary,
    loading: false,
    error: null,
    reload: vi.fn(),
  }),
}));

describe('DashboardPage', () => {
  beforeEach(() => {
    localStorage.clear();
    mocks.branches = [{ id: 'branch-1', name: 'Casa Central' }];
    mocks.agenda = [appointmentFactory()];
    mocks.summary = null;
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

  it('counts unique attended clients and sums only attended prices', async () => {
    mocks.agenda = [
      appointmentFactory({ id: 'a', status: 'attended', clientId: 'one', price: 1500 }),
      appointmentFactory({ id: 'b', status: 'attended', clientId: 'one', price: 2000 }),
      appointmentFactory({ id: 'c', status: 'cancelled', clientId: 'two', price: 9000 }),
    ];
    render(<DashboardPage />);
    const summary = await screen.findByRole('region', { name: 'Resumen del día seleccionado' });
    expect(within(summary).getByText('Clientes atendidos').parentElement).toHaveTextContent('1');
    expect(within(summary).getByText('Servicios atendidos').parentElement).toHaveTextContent('3.500');
  });

  it('restores the last selected available branch', async () => {
    mocks.branches = [{ id: 'branch-1', name: 'Casa Central' }, { id: 'branch-2', name: 'Casa anexo' }];
    const view = render(<DashboardPage />);
    await userEvent.selectOptions(await screen.findByRole('combobox', { name: 'Sucursal' }), 'branch-2');
    view.unmount();
    render(<DashboardPage />);
    expect(await screen.findByRole('combobox', { name: 'Sucursal' })).toHaveValue('branch-2');
  });
});
