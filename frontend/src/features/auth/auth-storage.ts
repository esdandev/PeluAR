import { AUTH_USER_KEY, clearAuthToken, getAuthToken, setAuthToken } from '../../lib/auth-token';
import type { AdminSession } from './types';

export function getStoredSession(): AdminSession | null {
  if (!getAuthToken()) return null;

  const raw = localStorage.getItem(AUTH_USER_KEY);
  if (!raw) return null;

  try {
    return JSON.parse(raw) as AdminSession;
  } catch {
    return null;
  }
}

export function storeSession(session: AdminSession, token: string): void {
  setAuthToken(token);
  localStorage.setItem(AUTH_USER_KEY, JSON.stringify(session));
}

export function clearSession(): void {
  clearAuthToken();
  localStorage.removeItem(AUTH_USER_KEY);
}
