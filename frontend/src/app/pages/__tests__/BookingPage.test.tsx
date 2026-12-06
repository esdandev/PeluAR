import { beforeEach, describe, expect, it, vi } from 'vitest';
import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { BookingPage } from '../BookingPage';
import { appointmentFactory } from '../../../test/factories';

const mocks = vi.hoisted(() => ({
  navigate: vi.fn(),
  create: vi.fn(),
  availability: vi.fn(),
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

vi.mock('../../../features/public-booking', () => ({
  getPublicCatalog: vi.fn().mockResolvedValue(mocks.catalog),
  createPublicBooking: mocks.create,
  rememberBookingPhone: vi.fn(),
  saveLastBooking: vi.fn(),
}));

vi.mock('../../../features/availability', () => ({
  getAvailability: mocks.availability,
}));

describe('BookingPage', () => {
  beforeEach(() => {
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

    const slot = await screen.findByRole('button', { name: '09:00' });
    await user.click(slot);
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
});
