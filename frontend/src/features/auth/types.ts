export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  expiresAt: string;
  email: string;
  tenantId: string;
}

export interface AdminSession {
  email: string;
  tenantId: string;
}
