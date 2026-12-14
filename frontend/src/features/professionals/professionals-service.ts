import { apiFetch } from '../../lib/api';
import type { CreateProfessionalRequest, Professional, UpdateProfessionalRequest } from './types';
import type { Schedule } from '../schedules';

export function listProfessionals(): Promise<Professional[]> {
  return apiFetch<Professional[]>('/api/professionals');
}

export function createProfessional(request: CreateProfessionalRequest): Promise<Professional> {
  return apiFetch<Professional>('/api/professionals', { method: 'POST', body: request });
}

export function updateProfessional(id: string, request: UpdateProfessionalRequest): Promise<Professional> {
  return apiFetch<Professional>(`/api/professionals/${id}`, { method: 'PUT', body: request });
}

export function replaceProfessionalSchedules(id: string, schedules: { dayOfWeek: string; startTime: string; endTime: string }[]): Promise<Schedule[]> {
  return apiFetch<Schedule[]>(`/api/professionals/${id}/schedules`, { method: 'PUT', body: { schedules } });
}
