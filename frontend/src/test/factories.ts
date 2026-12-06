import type { Appointment } from '../features/appointments';

export function appointmentFactory(overrides: Partial<Appointment> = {}): Appointment {
  return {
    id: 'appointment-1',
    branchId: 'branch-1',
    clientId: 'client-1',
    clientName: 'Juan Perez',
    clientPhone: '1155551234',
    serviceId: 'service-1',
    serviceName: 'Corte',
    professionalId: 'professional-1',
    professionalName: 'Ana',
    startAt: '2026-12-07T12:00:00+00:00',
    endAt: '2026-12-07T12:30:00+00:00',
    durationMinutes: 30,
    bufferMinutes: 5,
    price: 1500,
    status: 'confirmed',
    ...overrides,
  };
}
