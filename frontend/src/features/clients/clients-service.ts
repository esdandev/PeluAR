import { apiFetch, buildQuery } from '../../lib/api';
import type { ClientSummary } from './types';

export function searchClients(search: string): Promise<ClientSummary[]> {
  return apiFetch<ClientSummary[]>(`/api/clients${buildQuery({ search })}`);
}
