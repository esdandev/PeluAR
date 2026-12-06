export const AUTH_TOKEN_KEY = 'peluar.auth.token';
export const AUTH_USER_KEY = 'peluar.auth.user';
export const UNAUTHORIZED_EVENT = 'peluar:unauthorized';

export function getAuthToken(): string | null {
  return localStorage.getItem(AUTH_TOKEN_KEY);
}

export function setAuthToken(token: string): void {
  localStorage.setItem(AUTH_TOKEN_KEY, token);
}

export function clearAuthToken(): void {
  localStorage.removeItem(AUTH_TOKEN_KEY);
}
