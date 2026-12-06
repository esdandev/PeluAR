import { apiFetch } from '../../lib/api';
import type { Branch, BranchRequest } from './types';

export function listBranches(): Promise<Branch[]> {
  return apiFetch<Branch[]>('/api/branches');
}

export function createBranch(request: BranchRequest): Promise<Branch> {
  return apiFetch<Branch>('/api/branches', { method: 'POST', body: request });
}

export function updateBranch(id: string, request: BranchRequest): Promise<Branch> {
  return apiFetch<Branch>(`/api/branches/${id}`, { method: 'PUT', body: request });
}
