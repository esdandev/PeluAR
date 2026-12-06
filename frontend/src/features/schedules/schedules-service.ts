import { apiFetch, buildQuery } from '../../lib/api';
import type { CreateScheduleRequest, Schedule, ScheduleListParams } from './types';

export function listSchedules(params: ScheduleListParams = {}): Promise<Schedule[]> {
  return apiFetch<Schedule[]>(`/api/schedules${buildQuery(params)}`);
}

export function createSchedule(request: CreateScheduleRequest): Promise<Schedule> {
  return apiFetch<Schedule>('/api/schedules', { method: 'POST', body: request });
}

export function deleteSchedule(id: string): Promise<void> {
  return apiFetch<void>(`/api/schedules/${id}`, { method: 'DELETE' });
}
