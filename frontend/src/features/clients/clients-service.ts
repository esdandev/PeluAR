import { apiFetch, buildQuery } from '../../lib/api';
import type { ClientDetail, ClientSummary, UpdateClientRequest } from './types';

export function searchClients(search: string): Promise<ClientSummary[]> {
  return apiFetch<ClientSummary[]>(`/api/clients${buildQuery({ search })}`);
}

export function getClient(id: string): Promise<ClientDetail> {
  return apiFetch<ClientDetail>(`/api/clients/${id}`);
}

export function updateClient(id: string, request: UpdateClientRequest): Promise<ClientDetail> {
  return apiFetch<ClientDetail>(`/api/clients/${id}`, { method: 'PUT', body: request });
}
