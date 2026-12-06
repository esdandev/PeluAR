import { apiFetch, buildQuery } from '../../lib/api';
import type { Appointment, AppointmentListParams, CreateAppointmentRequest, RescheduleAppointmentRequest } from './types';

export function listAppointments(params: AppointmentListParams): Promise<Appointment[]> {
  return apiFetch<Appointment[]>(`/api/appointments${buildQuery(params)}`);
}

export function getAppointment(id: string): Promise<Appointment> {
  return apiFetch<Appointment>(`/api/appointments/${id}`);
}

export function markAppointmentAttended(id: string): Promise<Appointment> {
  return apiFetch<Appointment>(`/api/appointments/${id}/attended`, { method: 'POST' });
}

export function cancelAppointment(id: string): Promise<Appointment> {
  return apiFetch<Appointment>(`/api/appointments/${id}/cancel`, { method: 'POST' });
}

export function rescheduleAppointment(id: string, request: RescheduleAppointmentRequest): Promise<Appointment> {
  return apiFetch<Appointment>(`/api/appointments/${id}/reschedule`, { method: 'POST', body: request });
}

export function createAppointment(request: CreateAppointmentRequest): Promise<Appointment> {
  return apiFetch<Appointment>('/api/appointments', { method: 'POST', body: request });
}
