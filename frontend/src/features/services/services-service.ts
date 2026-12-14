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

export async function uploadServicePhoto(id: string, file: File): Promise<Service> {
  const formData = new FormData();
  formData.append('file', file);

  const response = await fetch(`/api/services/${id}/photo`, {
    method: 'POST',
    credentials: 'include',
    body: formData,
  });

  if (!response.ok) {
    throw new Error('No se pudo subir la foto del servicio.');
  }

  return (await response.json()) as Service;
}
