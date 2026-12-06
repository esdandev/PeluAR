import { apiFetch, buildQuery } from '../../lib/api';
import type { Availability, AvailabilityParams } from './types';

export function getAvailability(params: AvailabilityParams): Promise<Availability> {
  return apiFetch<Availability>(`/api/availability${buildQuery(params)}`);
}

export function getRescheduleAvailability(appointmentId: string, date: string, professionalId?: string): Promise<Availability> {
  return apiFetch<Availability>(`/api/appointments/${appointmentId}/availability${buildQuery({ date, professionalId })}`);
}
