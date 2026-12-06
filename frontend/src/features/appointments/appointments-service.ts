import { apiFetch, buildQuery } from '../../lib/api';
import type { Appointment, AppointmentListParams } from './types';

export function listAppointments(params: AppointmentListParams): Promise<Appointment[]> {
  return apiFetch<Appointment[]>(`/api/appointments${buildQuery(params)}`);
}
