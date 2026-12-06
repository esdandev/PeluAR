import { apiFetch, buildQuery } from '../../lib/api';
import type { CreateTimeOffRequest, TimeOff, TimeOffListParams } from './types';

export function listTimeOffs(params: TimeOffListParams = {}): Promise<TimeOff[]> {
  return apiFetch<TimeOff[]>(`/api/time-offs${buildQuery(params)}`);
}

export function createTimeOff(request: CreateTimeOffRequest): Promise<TimeOff> {
  return apiFetch<TimeOff>('/api/time-offs', { method: 'POST', body: request });
}

export function deleteTimeOff(id: string): Promise<void> {
  return apiFetch<void>(`/api/time-offs/${id}`, { method: 'DELETE' });
}
