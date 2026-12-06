import { apiFetch } from '../../lib/api';
import type { Professional } from './types';

export function listProfessionals(): Promise<Professional[]> {
  return apiFetch<Professional[]>('/api/professionals');
}
