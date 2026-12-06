import { apiFetch } from '../../lib/api';
import type { Branch } from './types';

export function listBranches(): Promise<Branch[]> {
  return apiFetch<Branch[]>('/api/branches');
}
