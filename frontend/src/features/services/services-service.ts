import { apiFetch } from '../../lib/api';
import type { CreateServiceRequest, Service, UpdateServiceRequest } from './types';

export function listServices(): Promise<Service[]> {
  return apiFetch<Service[]>('/api/services');
}

export function createService(request: CreateServiceRequest): Promise<Service> {
  return apiFetch<Service>('/api/services', { method: 'POST', body: request });
}

export function updateService(id: string, request: UpdateServiceRequest): Promise<Service> {
  return apiFetch<Service>(`/api/services/${id}`, { method: 'PUT', body: request });
}
