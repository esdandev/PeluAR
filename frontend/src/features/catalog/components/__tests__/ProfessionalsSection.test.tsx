import { beforeEach, describe, expect, it, vi } from 'vitest';
import { render, screen, waitFor, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { ProfessionalsSection } from '../ProfessionalsSection';

const mocks = vi.hoisted(() => ({ create: vi.fn(), update: vi.fn(), replace: vi.fn(), list: vi.fn() }));

vi.mock('../../../professionals', () => ({
  createProfessional: mocks.create,
  updateProfessional: mocks.update,
  replaceProfessionalSchedules: mocks.replace,
}));
vi.mock('../../../schedules', async (importOriginal) => ({
  ...(await importOriginal<typeof import('../../../schedules')>()),
  listSchedules: mocks.list,
}));

const professional = { id: 'professional-1', branchId: 'branch-1', fullName: 'Ana', isActive: true, serviceIds: ['service-1'] };
const props = {
  branches: [{ id: 'branch-1', name: 'Centro' }],
  services: [{ id: 'service-1', branchId: 'branch-1', name: 'Corte', durationMinutes: 30, bufferMinutes: 5, price: 1500, photoUrl: null, isActive: true }],
  loading: false,
  error: null,
  reload: vi.fn(),
};

describe('professional schedules', () => {
  beforeEach(() => {
    vi.resetAllMocks();
    mocks.create.mockResolvedValue(professional);
    mocks.update.mockResolvedValue(professional);
    mocks.replace.mockResolvedValue(undefined);
    mocks.list.mockResolvedValue([]);
  });

  it('creates schedules for several days and retries a partial save without creating a duplicate', async () => {
    const user = userEvent.setup();
    mocks.replace.mockRejectedValueOnce(new Error('Error de conexión'));
    render(<ProfessionalsSection {...props} professionals={[]} />);

    await user.click(screen.getByRole('button', { name: 'Agregar' }));
    await user.type(screen.getByLabelText(/nombre/i), 'Ana');
    await user.click(screen.getByLabelText('Corte'));
    const days = screen.getByRole('group', { name: /agregar horario para varios días/i });
    await user.click(within(days).getByLabelText('Lunes'));
    await user.click(within(days).getByLabelText('Miércoles'));
    await user.click(within(days).getByRole('button', { name: /agregar horario/i }));
    await user.click(within(days).getByLabelText('Lunes'));
    await user.click(within(days).getByRole('button', { name: /agregar horario/i }));
    expect(screen.getByText(/se superpone con un horario ya cargado/i)).toBeVisible();
    await user.click(within(days).getByLabelText('Lunes'));
    await user.click(screen.getByRole('button', { name: 'Guardar' }));

    expect(await screen.findByText(/el profesional se guardó, pero no se pudieron guardar los horarios/i)).toBeVisible();
    expect(mocks.create).toHaveBeenCalledTimes(1);
    const expected = [
      { dayOfWeek: 'Monday', startTime: '09:00', endTime: '18:00' },
      { dayOfWeek: 'Wednesday', startTime: '09:00', endTime: '18:00' },
    ];
    expect(mocks.replace).toHaveBeenLastCalledWith('professional-1', expected);
    await user.click(screen.getByRole('button', { name: 'Guardar' }));
    await waitFor(() => expect(mocks.replace).toHaveBeenCalledTimes(2));
    expect(mocks.create).toHaveBeenCalledTimes(1);
    expect(mocks.update).toHaveBeenCalledTimes(1);
    expect(mocks.replace).toHaveBeenLastCalledWith('professional-1', expected);
  });

  it('loads and replaces an existing professional schedule', async () => {
    const user = userEvent.setup();
    mocks.list.mockResolvedValue([{ id: 'schedule-1', professionalId: 'professional-1', dayOfWeek: 'Tuesday', startTime: '10:00:00', endTime: '17:00:00' }]);
    render(<ProfessionalsSection {...props} professionals={[professional]} />);

    await user.click(screen.getByRole('button', { name: 'Editar' }));
    expect(await screen.findByDisplayValue('10:00')).toBeInTheDocument();
    expect(screen.getByDisplayValue('17:00')).toBeInTheDocument();
    await user.click(screen.getByRole('button', { name: 'Guardar' }));
    await waitFor(() => expect(mocks.replace).toHaveBeenCalledWith('professional-1', [
      { dayOfWeek: 'Tuesday', startTime: '10:00', endTime: '17:00' },
    ]));
    expect(mocks.update).toHaveBeenCalledTimes(1);
  });
});
