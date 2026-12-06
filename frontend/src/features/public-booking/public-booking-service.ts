import { apiFetch, buildQuery } from '../../lib/api';
import type { Appointment } from '../appointments';
import type { Availability } from '../availability';
import type { CreatePublicBookingRequest, PublicCatalog } from './types';

export function getPublicCatalog(): Promise<PublicCatalog> {
  return apiFetch<PublicCatalog>('/api/public/catalog', { auth: false });
}

export function createPublicBooking(request: CreatePublicBookingRequest): Promise<Appointment> {
  return apiFetch<Appointment>('/api/bookings', { method: 'POST', body: request, auth: false });
}

export function getPublicAppointment(id: string, phone: string): Promise<Appointment> {
  return apiFetch<Appointment>(`/api/bookings/${id}${buildQuery({ phone })}`, { auth: false });
}

export function getPublicRescheduleAvailability(
  id: string,
  phone: string,
  date: string,
  professionalId?: string,
): Promise<Availability> {
  return apiFetch<Availability>(`/api/bookings/${id}/availability${buildQuery({ phone, date, professionalId })}`, {
    auth: false,
  });
}

export function cancelPublicAppointment(id: string, phone: string): Promise<Appointment> {
  return apiFetch<Appointment>(`/api/bookings/${id}/cancel`, { method: 'POST', body: { phone }, auth: false });
}

export function reschedulePublicAppointment(
  id: string,
  phone: string,
  startAt: string,
  professionalId?: string,
): Promise<Appointment> {
  return apiFetch<Appointment>(`/api/bookings/${id}/reschedule`, {
    method: 'POST',
    body: { phone, startAt, professionalId },
    auth: false,
  });
}
