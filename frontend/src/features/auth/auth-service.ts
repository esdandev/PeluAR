import { apiFetch } from '../../lib/api';
import type { LoginRequest, LoginResponse } from './types';

export function login(credentials: LoginRequest): Promise<LoginResponse> {
  return apiFetch<LoginResponse>('/api/auth/login', {
    method: 'POST',
    body: credentials,
    auth: false,
  });
}
