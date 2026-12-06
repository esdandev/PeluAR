import { apiFetch } from '../../lib/api';
import type { Service } from './types';

export function listServices(): Promise<Service[]> {
  return apiFetch<Service[]>('/api/services');
}
