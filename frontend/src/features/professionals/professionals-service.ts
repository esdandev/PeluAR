import { apiFetch } from '../../lib/api';
import type { CreateProfessionalRequest, Professional, UpdateProfessionalRequest } from './types';

export function listProfessionals(): Promise<Professional[]> {
  return apiFetch<Professional[]>('/api/professionals');
}

export function createProfessional(request: CreateProfessionalRequest): Promise<Professional> {
  return apiFetch<Professional>('/api/professionals', { method: 'POST', body: request });
}

export function updateProfessional(id: string, request: UpdateProfessionalRequest): Promise<Professional> {
  return apiFetch<Professional>(`/api/professionals/${id}`, { method: 'PUT', body: request });
}
