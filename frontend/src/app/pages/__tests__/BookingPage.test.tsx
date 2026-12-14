import { beforeEach, describe, expect, it, vi } from 'vitest';
import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { BookingPage } from '../BookingPage';
import { appointmentFactory } from '../../../test/factories';
import { addDays, toSalonDateInput } from '../../../lib/dates';

const mocks = vi.hoisted(() => ({
  navigate: vi.fn(),
  create: vi.fn(),
  availability: vi.fn(),
  holidays: vi.fn(),
  catalog: {
    branches: [{ id: 'branch-1', name: 'Casa Central' }],
    services: [
      {
        id: 'service-1',
        branchId: 'branch-1',
        name: 'Corte',
        durationMinutes: 30,
        bufferMinutes: 5,
        price: 1500,
        isActive: true,
      },
    ],
    professionals: [
      {
        id: 'professional-1',
        branchId: 'branch-1',
        fullName: 'Ana',
        isActive: true,
        serviceIds: ['service-1'],
      },
    ],
  },
}));

vi.mock('@tanstack/react-router', () => ({
  Link: ({ children, to, params: _params, ...props }: any) => (
    <a href={typeof to === 'string' ? to : '#'} {...props}>
      {children}
    </a>
  ),
  useNavigate: () => mocks.navigate,
}));

vi.mock('../../../features/public-booking', async (importOriginal) => ({
  ...(await importOriginal<typeof import('../../../features/public-booking')>()),
  getPublicCatalog: vi.fn().mockResolvedValue(mocks.catalog),
  createPublicBooking: mocks.create,
  rememberBookingPhone: vi.fn(),
  saveLastBooking: vi.fn(),
}));

vi.mock('../../../features/availability', () => ({
  getAvailability: mocks.availability,
}));

vi.mock('../../../features/holidays', async (importOriginal) => ({
  ...(await importOriginal<typeof import('../../../features/holidays')>()),
  getNationalHolidays: mocks.holidays,
}));

describe('BookingPage', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    mocks.holidays.mockResolvedValue([]);
    mocks.availability.mockImplementation((params: any) =>
      Promise.resolve({
        branchId: params.branchId,
        serviceId: params.serviceId,
        professionalId: params.professionalId,
        date: params.date,
        durationMinutes: 30,
        bufferMinutes: 5,
        startTimes: ['2026-12-08T12:00:00+00:00'],
      }),
    );
    mocks.create.mockResolvedValue(
      appointmentFactory({
        id: 'created-1',
        clientName: 'QA Test',
        clientPhone: '1177776666',
        startAt: '2026-12-08T12:00:00+00:00',
      }),
    );
  });

  it('books the selected slot with the client data', async () => {
    const user = userEvent.setup();
    render(<BookingPage />);

    await screen.findByRole('button', { name: /corte/i });
    await waitFor(() => expect(screen.getByRole('button', { name: /ana/i })).toHaveAttribute('aria-pressed', 'true'));
    expect(screen.getByText('Paso 1 de 3')).toBeVisible();
    await user.click(screen.getByRole('button', { name: /continuar/i }));
    expect(screen.getByText('Paso 2 de 3')).toBeVisible();
    await user.click(screen.getByRole('button', { name: /continuar/i }));
    expect(await screen.findByText('Elegí un horario disponible.')).toBeVisible();
    const slot = await screen.findByRole('button', { name: '09:00' });
    await user.click(slot);
    await user.click(screen.getByRole('button', { name: /continuar/i }));
    expect(screen.getByText('Paso 3 de 3')).toBeVisible();
    await user.click(screen.getByRole('button', { name: /confirmar turno/i }));
    expect(await screen.findByText('Ingresá tu nombre.')).toBeVisible();
    expect(screen.getByText('Ingresá tu teléfono.')).toBeVisible();
    expect(mocks.create).not.toHaveBeenCalled();
    await user.click(screen.getByRole('button', { name: /atrás/i }));
    expect(screen.getByText('Paso 2 de 3')).toBeVisible();
    expect(screen.getByRole('button', { name: '09:00' })).toHaveAttribute('aria-pressed', 'true');
    await user.click(screen.getByRole('button', { name: /continuar/i }));
    await user.type(screen.getByLabelText(/nombre/i), 'QA Test');
    await user.type(screen.getByLabelText(/teléfono/i), '1177776666');
    await user.click(screen.getByRole('button', { name: /confirmar turno/i }));

    await waitFor(() => expect(mocks.create).toHaveBeenCalledTimes(1));
    expect(mocks.create).toHaveBeenCalledWith({
      branchId: 'branch-1',
      serviceId: 'service-1',
      professionalId: 'professional-1',
      startAt: '2026-12-08T12:00:00+00:00',
      clientName: 'QA Test',
      clientPhone: '1177776666',
    });
    await waitFor(() =>
      expect(mocks.navigate).toHaveBeenCalledWith({
        to: '/mi-turno/$appointmentId',
        params: { appointmentId: 'created-1' },
      }),
    );
  });

  it('rejects a national holiday entered in the date field', async () => {
    const user = userEvent.setup();
    const holiday = addDays(toSalonDateInput(), 1);
    mocks.holidays.mockResolvedValue([{ date: holiday, name: 'Feriado nacional', type: 'inamovible' }]);
    render(<BookingPage />);
    await screen.findByRole('button', { name: /corte/i });
    await waitFor(() => expect(screen.getByRole('button', { name: /ana/i })).toHaveAttribute('aria-pressed', 'true'));
    await user.click(screen.getByRole('button', { name: /continuar/i }));
    await waitFor(() => expect(mocks.holidays).toHaveBeenCalled());
    fireEvent.change(screen.getByLabelText(/^fecha/i), { target: { value: holiday } });
    await user.click(await screen.findByRole('button', { name: '09:00' }));
    await user.click(screen.getByRole('button', { name: /continuar/i }));
    expect(await screen.findByText('No se pueden reservar turnos en feriados nacionales.')).toBeVisible();
    expect(screen.getByText('Paso 2 de 3')).toBeVisible();
    expect(mocks.create).not.toHaveBeenCalled();
  });
});
